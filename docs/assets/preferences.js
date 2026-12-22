/* Unity Access website — small, dependency-free accessibility preferences.
   This file loads before the stylesheet so saved choices apply before painting. */
(() => {
  "use strict";
  const KEY = "unity-access.website.preferences.v1";
  // "system" means the CSS media queries follow the device live.
  // 100% means the browser’s default text size, not a fixed pixel size.
  const DEFAULTS = { theme: "system", contrast: "system", textSize: "100" };
  const root = document.documentElement;
  const allowed = {
    theme: ["system", "light", "dark"],
    contrast: ["system", "standard", "high"],
    textSize: ["100", "125", "150", "175", "200"]
  };

  function normalise(value) {
    const result = { ...DEFAULTS };
    if (value && typeof value === "object") {
      for (const key of Object.keys(allowed)) {
        if (allowed[key].includes(value[key])) result[key] = value[key];
      }
    }
    return result;
  }

  function read() {
    try {
      return normalise(JSON.parse(localStorage.getItem(KEY)));
    } catch {
      return { ...DEFAULTS };
    }
  }

  let current = read();

  function apply() {
    root.dataset.theme = current.theme;
    root.dataset.contrast = current.contrast;
    root.dataset.textSize = current.textSize;
  }

  function save(next) {
    current = normalise(next);
    apply();
    try {
      localStorage.setItem(KEY, JSON.stringify(current));
      return true;
    } catch {
      return false;
    }
  }

  apply();

  document.addEventListener("DOMContentLoaded", () => {
    const form = document.getElementById("preferences");
    if (!form) return;
    const status = document.getElementById("settings-status");
    const reset = document.getElementById("reset-settings");
    const show = () => {
      for (const field of Object.keys(allowed)) {
        for (const control of form.querySelectorAll(`[name="${field}"]`)) {
          control.checked = control.value === current[field];
        }
      }
    };
    const announce = (message, stored) => {
      status.textContent = stored
        ? message + " Your preferences have been saved."
        : message + " Browser storage is unavailable, so changes may not persist.";
    };
    show();
    form.hidden = false;

    form.addEventListener("change", event => {
      const control = event.target;
      if (!Object.prototype.hasOwnProperty.call(allowed, control.name) ||
          !allowed[control.name].includes(control.value)) return;
      const stored = save({ ...current, [control.name]: control.value });
      const descriptions = {
        theme: { system: "Device colour theme", light: "Light theme", dark: "Dark theme" },
        contrast: { system: "Device contrast preference", standard: "Standard contrast", high: "High contrast" },
        textSize: { "100": "Browser default text size", "125": "125% text size", "150": "150% text size", "175": "175% text size", "200": "200% text size" }
      };
      announce(descriptions[control.name][control.value] + " selected.", stored);
    });

    form.addEventListener("submit", event => event.preventDefault());

    reset.addEventListener("click", () => {
      const stored = save(DEFAULTS);
      show();
      announce("Device and browser display preferences restored.", stored);
    });

    // Keep open settings tabs in sync without moving keyboard focus.
    window.addEventListener("storage", event => {
      if (event.key === KEY || event.key === null) {
        show();
      }
    });
  });

  // Also apply changes from another site tab on non-settings pages.
  window.addEventListener("storage", event => {
    if (event.key === KEY || event.key === null) {
      current = read();
      apply();
    }
  });
})();
