import { escapeHtml, formatDateTime, formatNumber, readJsonOrThrow } from "./travel-shared.js";

document.addEventListener("DOMContentLoaded", async () => {
  const historyContainer = document.getElementById("archive-history-list");
  if (!historyContainer) {
    return;
  }

  await loadHistory(historyContainer);
});

async function loadHistory(container) {
  try {
    const response = await fetch("/api/travel/history");
    const history = await readJsonOrThrow(response);

    if (!Array.isArray(history) || history.length === 0) {
      container.innerHTML = "<article class='result-card'>Archive is empty.</article>";
      return;
    }

    container.innerHTML = "";
    history.forEach((item) => {
      const card = document.createElement("article");
      card.className = "result-card";
      const budgetText = item.budget ? `${formatNumber(item.budget)} KZT` : "-";
      const durationText = item.durationHours ? `${item.durationHours} h` : "-";
      card.innerHTML = `
        <div class="result-head">
          <h4>${escapeHtml(item.placeName || "Place")}</h4>
          <strong>${formatDateTime(item.visitedAt)}</strong>
        </div>
        <p>${escapeHtml(item.country || "")}${item.city ? ", " + escapeHtml(item.city) : ""}</p>
        <p>Transport: ${escapeHtml((item.transportType || "").toUpperCase())} · Route: ${escapeHtml(item.routeMode || "direct")}</p>
        <p>Budget: ${budgetText} · Duration: ${durationText}</p>
        ${item.notes ? `<p>${escapeHtml(item.notes)}</p>` : ""}
      `;
      container.appendChild(card);
    });
  } catch (error) {
    container.innerHTML = "<article class='result-card'>Error: " + escapeHtml(error.message || "error") + "</article>";
  }
}
