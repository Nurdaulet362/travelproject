import {
  escapeAttr,
  escapeHtml,
  formatNumber,
  getInputValue,
  readJsonOrThrow,
  setElementTextOrValue,
  toNullableInt,
  toNullableNumber
} from "./travel-shared.js";

const scenicPois = [
  { name: "Sharyn Canyon", lat: 43.35, lon: 79.06 },
  { name: "Kolsai", lat: 42.98, lon: 78.33 },
  { name: "Burabay", lat: 53.08, lon: 70.31 },
  { name: "Turkistan", lat: 43.3, lon: 68.27 },
  { name: "Mangystau", lat: 44.59, lon: 52.61 }
];

const mapState = {
  map: null,
  locationMarker: null,
  routeLayer: null,
  poiMarkers: []
};

let isAuthenticated = false;
let currentUserName = "";
let lastSearch = {
  transportType: "rail",
  routeMode: "direct",
  fromCity: "",
  toCity: "",
  budget: null,
  durationHours: null
};

document.addEventListener("DOMContentLoaded", () => {
  const root = document.getElementById("travel-tools");
  if (!root) {
    return;
  }

  isAuthenticated = root.dataset.authenticated === "true";
  currentUserName = root.dataset.userName || "";

  initMap();
  bindEvents();

  if (!isAuthenticated) {
    setElementTextOrValue("location-status", "Geolocation tools are available after login.");
  }

  if (currentUserName && isAuthenticated) {
    const output = document.getElementById("ai-output");
    if (output) {
      output.textContent = `${currentUserName}, AI agent can build a route based on your budget and time.`;
    }
  }
});

function bindEvents() {
  const requestBtn = document.getElementById("request-location-btn");
  const searchForm = document.getElementById("travel-search-form");
  const historyForm = document.getElementById("history-form");
  const aiForm = document.getElementById("ai-plan-form");
  const transportSelect = document.getElementById("transport-type");

  requestBtn?.addEventListener("click", requestGeolocation);
  searchForm?.addEventListener("submit", onSearchSubmit);
  historyForm?.addEventListener("submit", onHistorySubmit);
  aiForm?.addEventListener("submit", onAiSubmit);

  transportSelect?.addEventListener("change", () => {
    lastSearch.transportType = transportSelect.value;
  });
}

function initMap() {
  const mapEl = document.getElementById("kz-map");
  if (!mapEl || typeof window.L === "undefined") {
    return;
  }

  const map = window.L.map(mapEl).setView([48.2, 66.9], 5);
  window.L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
    maxZoom: 18,
    attribution: "&copy; OpenStreetMap"
  }).addTo(map);

  mapState.map = map;
}

async function requestGeolocation() {
  if (!isAuthenticated) {
    setElementTextOrValue("location-status", "Please login first.");
    return;
  }

  if (!navigator.geolocation) {
    setElementTextOrValue("location-status", "Geolocation is not available in this browser.");
    return;
  }

  setElementTextOrValue("location-status", "Reading your location...");

  navigator.geolocation.getCurrentPosition(
    async (position) => {
      const lat = position.coords.latitude;
      const lon = position.coords.longitude;

      try {
        const place = await reverseGeocode(lat, lon);
        const country = place?.address?.country || "Unknown";
        const city = place?.address?.city || place?.address?.town || place?.address?.village || "";

        setMapLocation(lat, lon, `${city || country}`);
        setElementTextOrValue("location-status", `Location found: ${country}${city ? ", " + city : ""}.`);
        setElementTextOrValue("history-country", country);
        if (city) {
          setElementTextOrValue("history-city", city);
        }
      } catch (error) {
        setElementTextOrValue("location-status", "Location read failed: " + (error.message || "error"));
      }
    },
    (error) => {
      setElementTextOrValue("location-status", "Location permission denied: " + error.message);
    },
    {
      enableHighAccuracy: true,
      timeout: 10000,
      maximumAge: 0
    }
  );
}

async function onSearchSubmit(event) {
  event.preventDefault();

  const fromCity = getInputValue("from-city");
  const toCity = getInputValue("to-city");
  const transportType = getInputValue("transport-type") || "rail";
  const budgetValue = Number(getInputValue("budget-limit"));
  const routeMode = getInputValue("route-mode") || "direct";

  if (!fromCity || !toCity) {
    renderSearchResults("Please fill from/to fields.", true);
    return;
  }

  lastSearch = {
    ...lastSearch,
    fromCity,
    toCity,
    transportType,
    routeMode,
    budget: Number.isFinite(budgetValue) && budgetValue > 0 ? budgetValue : null
  };

  if (transportType === "car") {
    await buildCarRoute(fromCity, toCity, routeMode);
    return;
  }

  await searchTourOffers(fromCity, toCity, transportType, lastSearch.budget);
}

async function searchTourOffers(fromCity, toCity, transportType, budget) {
  renderSearchResults("Searching offers...");

  const params = new URLSearchParams();
  params.set("fromCity", fromCity);
  params.set("toCity", toCity);
  params.set("transport", transportType);
  if (budget) {
    params.set("maxPrice", String(budget));
  }

  try {
    const response = await fetch(`/api/travel/tours?${params.toString()}`);
    const offers = await readJsonOrThrow(response);

    if (!Array.isArray(offers) || offers.length === 0) {
      renderSearchResults("No offers found. Add offers in Tour Admin page.");
      return;
    }

    const container = document.createElement("div");
    container.className = "result-list";

    offers.slice(0, 8).forEach((offer, index) => {
      const card = document.createElement("article");
      card.className = "result-card";
      const budgetText = offer.price ? `${formatNumber(offer.price)} KZT` : "-";
      const durationText = offer.durationHours ? `${offer.durationHours} h` : "-";
      card.innerHTML = `
        <div class="result-head">
          <h4>${escapeHtml(offer.title || "Offer")}</h4>
          <strong>${budgetText}</strong>
        </div>
        <p>${escapeHtml(offer.fromCity || "")} -> ${escapeHtml(offer.toCity || "")} · ${escapeHtml((offer.transportType || "").toUpperCase())}</p>
        <p>Duration: ${durationText}</p>
        <p>${escapeHtml(offer.description || "")}</p>
        <div class="result-actions">
          ${offer.bookingUrl ? `<a class="btn btn-ghost" target="_blank" rel="noopener noreferrer" href="${escapeAttr(offer.bookingUrl)}">Open</a>` : ""}
          <button type="button" class="btn btn-primary" data-save-offer="${index}">Save to Archive</button>
        </div>
      `;
      container.appendChild(card);
    });

    renderSearchResults(container);

    document.querySelectorAll("[data-save-offer]").forEach((button, index) => {
      button.addEventListener("click", () => {
        const offer = offers[index];
        prefillHistoryForm({
          placeName: `${offer.toCity || "Trip"}`,
          country: offer.country || "Kazakhstan",
          city: offer.toCity || "",
          budget: offer.price || null,
          durationHours: offer.durationHours || null,
          notes: `${offer.title || ""} (${offer.fromCity || ""} -> ${offer.toCity || ""}, ${(offer.transportType || "").toUpperCase()})`,
          transportType: offer.transportType || transportType,
          routeMode: "direct"
        });
      });
    });
  } catch (error) {
    renderSearchResults("Search error: " + (error.message || "error"), true);
  }
}

async function buildCarRoute(fromCity, toCity, routeMode) {
  renderSearchResults("Building route...");

  try {
    const start = await geocodePlace(fromCity);
    const end = await geocodePlace(toCity);

    if (!start || !end) {
      renderSearchResults("Could not find one of the cities.", true);
      return;
    }

    const waypoints = [];
    if (routeMode === "scenic") {
      const scenicPoint = pickScenicPoint(start, end);
      if (scenicPoint) {
        waypoints.push(scenicPoint);
      }
    }

    const routePoints = [start, ...waypoints, end];
    const routeData = await fetchRoute(routePoints);
    if (!routeData) {
      renderSearchResults("Route was not calculated.", true);
      return;
    }

    drawRouteOnMap(routeData, routePoints);

    const distanceKmValue = routeData.distance / 1000;
    const durationHours = routeData.duration / 3600;

    const result = document.createElement("article");
    result.className = "result-card";
    result.innerHTML = `
      <div class="result-head">
        <h4>${escapeHtml(fromCity)} -> ${escapeHtml(toCity)}</h4>
        <strong>${distanceKmValue.toFixed(1)} km</strong>
      </div>
      <p>Mode: ${routeMode === "scenic" ? "Scenic" : "Direct"}</p>
      <p>Drive time: ${durationHours.toFixed(1)} h</p>
      <p>${waypoints.length > 0 ? "POI: " + escapeHtml(waypoints.map((p) => p.name).join(", ")) : "No POI stop"}</p>
      <button type="button" class="btn btn-primary" id="save-car-route-btn">Save to Archive</button>
    `;

    renderSearchResults(result);

    const saveButton = document.getElementById("save-car-route-btn");
    saveButton?.addEventListener("click", () => {
      const estimatedBudget = Math.round(distanceKmValue * 45);
      prefillHistoryForm({
        placeName: toCity,
        country: "Kazakhstan",
        city: toCity,
        budget: estimatedBudget,
        durationHours: Math.max(1, Math.round(durationHours)),
        notes: `${fromCity} -> ${toCity}. Mode: ${routeMode}. POI: ${waypoints.map((p) => p.name).join(", ") || "none"}`,
        transportType: "car",
        routeMode
      });
    });
  } catch (error) {
    renderSearchResults("Route error: " + (error.message || "error"), true);
  }
}

function pickScenicPoint(start, end) {
  let best = null;
  let bestDetour = Number.POSITIVE_INFINITY;

  for (const poi of scenicPois) {
    const startDist = distanceKm(start.lat, start.lon, poi.lat, poi.lon);
    const endDist = distanceKm(poi.lat, poi.lon, end.lat, end.lon);
    const direct = distanceKm(start.lat, start.lon, end.lat, end.lon);
    const detour = startDist + endDist - direct;

    if (detour > 0 && detour < bestDetour && detour < 350) {
      bestDetour = detour;
      best = poi;
    }
  }

  return best;
}

async function fetchRoute(points) {
  const path = points.map((point) => `${point.lon},${point.lat}`).join(";");
  const url = `https://router.project-osrm.org/route/v1/driving/${path}?overview=full&geometries=geojson`;
  const response = await fetch(url);
  if (!response.ok) {
    return null;
  }

  const payload = await response.json();
  if (!payload.routes || payload.routes.length === 0) {
    return null;
  }

  return payload.routes[0];
}

function drawRouteOnMap(routeData, points) {
  const map = mapState.map;
  if (!map || typeof window.L === "undefined") {
    return;
  }

  if (mapState.routeLayer) {
    map.removeLayer(mapState.routeLayer);
  }

  mapState.poiMarkers.forEach((marker) => map.removeLayer(marker));
  mapState.poiMarkers = [];

  mapState.routeLayer = window.L.geoJSON(routeData.geometry, {
    style: { color: "#b5553e", weight: 5, opacity: 0.9 }
  }).addTo(map);

  points.forEach((point, index) => {
    const marker = window.L.marker([point.lat, point.lon]).addTo(map);
    const type = index === 0 ? "Start" : index === points.length - 1 ? "Finish" : "POI";
    marker.bindPopup(`${type}: ${escapeHtml(point.name || "")}`);
    mapState.poiMarkers.push(marker);
  });

  const bounds = mapState.routeLayer.getBounds();
  if (bounds.isValid()) {
    map.fitBounds(bounds.pad(0.2));
  }

  setElementTextOrValue("map-note", "Route rendered on the map.");
}

async function geocodePlace(placeName) {
  const query = placeName.includes("Kazakhstan") ? placeName : `${placeName}, Kazakhstan`;
  const url = `https://nominatim.openstreetmap.org/search?format=jsonv2&limit=1&accept-language=ru,en&q=${encodeURIComponent(query)}`;
  const response = await fetch(url);
  if (!response.ok) {
    throw new Error("Geocoding failed");
  }

  const payload = await response.json();
  if (!Array.isArray(payload) || payload.length === 0) {
    return null;
  }

  return {
    lat: Number(payload[0].lat),
    lon: Number(payload[0].lon),
    name: payload[0].display_name || placeName
  };
}

async function reverseGeocode(lat, lon) {
  const url = `https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=${encodeURIComponent(lat)}&lon=${encodeURIComponent(lon)}&accept-language=ru,en`;
  const response = await fetch(url);
  if (!response.ok) {
    throw new Error("Reverse geocoding failed");
  }

  return response.json();
}

function setMapLocation(lat, lon, popupText) {
  const map = mapState.map;
  if (!map || typeof window.L === "undefined") {
    return;
  }

  if (mapState.locationMarker) {
    map.removeLayer(mapState.locationMarker);
  }

  mapState.locationMarker = window.L.marker([lat, lon]).addTo(map);
  if (popupText) {
    mapState.locationMarker.bindPopup(escapeHtml(popupText)).openPopup();
  }

  map.setView([lat, lon], 8);
}

async function onHistorySubmit(event) {
  event.preventDefault();

  if (!isAuthenticated) {
    setElementTextOrValue("history-status", "Login is required to save history.");
    return;
  }

  const placeName = getInputValue("history-place");
  if (!placeName) {
    setElementTextOrValue("history-status", "Enter destination name.");
    return;
  }

  const payload = {
    placeName,
    country: getInputValue("history-country") || "Kazakhstan",
    city: getInputValue("history-city"),
    budget: toNullableNumber(getInputValue("history-budget")),
    durationHours: toNullableInt(getInputValue("history-duration")),
    transportType: lastSearch.transportType || "mixed",
    routeMode: lastSearch.routeMode || "direct",
    notes: getInputValue("history-notes")
  };

  setElementTextOrValue("history-status", "Saving...");

  try {
    const response = await fetch("/api/travel/history", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload)
    });
    await readJsonOrThrow(response);

    setElementTextOrValue("history-status", "Saved successfully. You can view it on Archive page.");
  } catch (error) {
    setElementTextOrValue("history-status", "Save error: " + (error.message || "error"));
  }
}

async function onAiSubmit(event) {
  event.preventDefault();

  if (!isAuthenticated) {
    setElementTextOrValue("ai-output", "Login is required for AI route planning.");
    return;
  }

  const destination = getInputValue("ai-destination");
  if (!destination) {
    setElementTextOrValue("ai-output", "Enter destination.");
    return;
  }

  const payload = {
    destination,
    budget: Number(getInputValue("ai-budget")) || 0,
    availableHours: Number(getInputValue("ai-hours")) || 0,
    transportType: getInputValue("ai-transport") || "mixed",
    preferScenicRoute: Boolean(document.getElementById("ai-scenic")?.checked),
    preferences: getInputValue("ai-preferences")
  };

  setElementTextOrValue("ai-output", "AI planner is preparing your route...");

  try {
    const response = await fetch("/api/travel/ai-plan", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload)
    });
    const result = await readJsonOrThrow(response);

    const sourceText = result.source === "ai" ? "AI mode" : "Local planner";
    const text = `${sourceText}\n\n${result.plan || "No plan"}`;
    setElementTextOrValue("ai-output", text);
  } catch (error) {
    setElementTextOrValue("ai-output", "AI error: " + (error.message || "error"));
  }
}

function prefillHistoryForm(data) {
  setElementTextOrValue("history-place", data.placeName || "");
  setElementTextOrValue("history-country", data.country || "Kazakhstan");
  setElementTextOrValue("history-city", data.city || "");
  setElementTextOrValue("history-budget", data.budget != null ? String(Math.round(data.budget)) : "");
  setElementTextOrValue("history-duration", data.durationHours != null ? String(data.durationHours) : "");
  setElementTextOrValue("history-notes", data.notes || "");

  lastSearch.transportType = data.transportType || lastSearch.transportType;
  lastSearch.routeMode = data.routeMode || lastSearch.routeMode;

  setElementTextOrValue("history-status", "Form prepared. Press save.");
}

function renderSearchResults(content, isError = false) {
  const container = document.getElementById("search-results");
  if (!container) {
    return;
  }

  container.classList.toggle("search-results-error", Boolean(isError));

  if (typeof content === "string") {
    container.textContent = content;
    return;
  }

  container.innerHTML = "";
  container.appendChild(content);
}

function distanceKm(lat1, lon1, lat2, lon2) {
  const toRad = (degrees) => (degrees * Math.PI) / 180;
  const dLat = toRad(lat2 - lat1);
  const dLon = toRad(lon2 - lon1);
  const a =
    Math.sin(dLat / 2) * Math.sin(dLat / 2) +
    Math.cos(toRad(lat1)) * Math.cos(toRad(lat2)) * Math.sin(dLon / 2) * Math.sin(dLon / 2);
  const c = 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));
  return 6371 * c;
}
