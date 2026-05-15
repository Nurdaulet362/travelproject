import { escapeAttr, escapeHtml, formatNumber, getInputValue, readJsonOrThrow, setElementTextOrValue } from "./travel-shared.js";

document.addEventListener("DOMContentLoaded", () => {
  const form = document.getElementById("tour-form");
  const list = document.getElementById("my-tours-list");
  if (!form || !list) {
    return;
  }

  form.addEventListener("submit", submitTourForm);
  loadMyTours();
});

async function submitTourForm(event) {
  event.preventDefault();

  const payload = {
    title: getInputValue("tour-title"),
    country: getInputValue("tour-country") || "Kazakhstan",
    fromCity: getInputValue("tour-from"),
    toCity: getInputValue("tour-to"),
    transportType: getInputValue("tour-transport") || "mixed",
    price: Number(getInputValue("tour-price")),
    durationHours: Number(getInputValue("tour-duration")),
    description: getInputValue("tour-description"),
    bookingUrl: getInputValue("tour-link")
  };

  if (!payload.title || !payload.fromCity || !payload.toCity || !(payload.price > 0) || !(payload.durationHours > 0)) {
    setElementTextOrValue("tour-form-status", "Fill required fields correctly.");
    return;
  }

  setElementTextOrValue("tour-form-status", "Saving...");

  try {
    const response = await fetch("/api/travel/tours", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload)
    });
    await readJsonOrThrow(response);

    setElementTextOrValue("tour-form-status", "Added successfully.");
    clearForm();
    await loadMyTours();
  } catch (error) {
    setElementTextOrValue("tour-form-status", "Error: " + (error.message || "error"));
  }
}

async function loadMyTours() {
  const container = document.getElementById("my-tours-list");
  if (!container) {
    return;
  }

  container.innerHTML = "<article class='result-card'>Loading...</article>";

  try {
    const response = await fetch("/api/travel/tours/mine");
    const tours = await readJsonOrThrow(response);

    if (!Array.isArray(tours) || tours.length === 0) {
      container.innerHTML = "<article class='result-card'>No tours added yet.</article>";
      return;
    }

    container.innerHTML = "";
    tours.forEach((tour) => {
      const card = document.createElement("article");
      card.className = "result-card";
      card.innerHTML = `
        <div class="result-head">
          <h4>${escapeHtml(tour.title || "Tour")}</h4>
          <strong>${formatNumber(tour.price)} KZT</strong>
        </div>
        <p>${escapeHtml(tour.fromCity || "")} -> ${escapeHtml(tour.toCity || "")}</p>
        <p>${escapeHtml((tour.transportType || "").toUpperCase())} · ${tour.durationHours || "-"} h</p>
        ${tour.description ? `<p>${escapeHtml(tour.description)}</p>` : ""}
        <div class="result-actions">
          ${tour.bookingUrl ? `<a class="btn btn-ghost" href="${escapeAttr(tour.bookingUrl)}" target="_blank" rel="noopener noreferrer">Open</a>` : ""}
          <button type="button" class="btn btn-primary" data-tour-delete="${tour.id}">Delete</button>
        </div>
      `;
      container.appendChild(card);
    });

    container.querySelectorAll("[data-tour-delete]").forEach((button) => {
      button.addEventListener("click", async () => {
        const id = Number(button.getAttribute("data-tour-delete"));
        if (!Number.isFinite(id) || !confirm("Delete this tour?")) {
          return;
        }

        await deleteTour(id);
      });
    });
  } catch (error) {
    container.innerHTML = "<article class='result-card'>Error: " + escapeHtml(error.message || "error") + "</article>";
  }
}

async function deleteTour(id) {
  try {
    const response = await fetch(`/api/travel/tours/${id}`, { method: "DELETE" });
    await readJsonOrThrow(response);
    await loadMyTours();
  } catch (error) {
    alert("Delete error: " + (error.message || "error"));
  }
}

function clearForm() {
  ["tour-title", "tour-from", "tour-to", "tour-price", "tour-duration", "tour-description", "tour-link"].forEach((id) => {
    const element = document.getElementById(id);
    if (element) {
      element.value = "";
    }
  });

  setElementTextOrValue("tour-country", "Kazakhstan");
}
