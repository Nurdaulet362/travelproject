export function getInputValue(id) {
  const element = document.getElementById(id);
  return (element?.value || "").trim();
}

export function setElementTextOrValue(id, value) {
  const element = document.getElementById(id);
  if (!element) {
    return;
  }

  if ("value" in element) {
    element.value = value;
  } else {
    element.textContent = value;
  }
}

export function toNullableNumber(value) {
  const parsed = Number(value);
  return Number.isFinite(parsed) && parsed > 0 ? parsed : null;
}

export function toNullableInt(value) {
  const parsed = Number.parseInt(value, 10);
  return Number.isFinite(parsed) && parsed > 0 ? parsed : null;
}

export function formatNumber(value, maximumFractionDigits = 2) {
  const number = Number(value || 0);
  if (!Number.isFinite(number)) {
    return "0";
  }

  return new Intl.NumberFormat("ru-RU", { maximumFractionDigits }).format(number);
}

export function formatDateTime(value) {
  if (!value) {
    return "-";
  }

  const date = new Date(value);
  if (Number.isNaN(date.getTime())) {
    return "-";
  }

  return new Intl.DateTimeFormat("ru-RU", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
    hour: "2-digit",
    minute: "2-digit"
  }).format(date);
}

export function escapeHtml(value) {
  return String(value || "")
    .replaceAll("&", "&amp;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;")
    .replaceAll('"', "&quot;")
    .replaceAll("'", "&#039;");
}

export function escapeAttr(value) {
  return escapeHtml(value);
}

export async function readJsonOrThrow(response) {
  if (response.ok) {
    return await response.json();
  }

  const errorPayload = await response.json().catch(() => ({}));
  throw new Error(errorPayload.error || ("HTTP " + response.status));
}
