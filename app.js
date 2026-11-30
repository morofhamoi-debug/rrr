(() => {
  "use strict";

  const workspace = document.getElementById("workspace");
  const windows = Array.from(document.querySelectorAll(".floating-window"));
  const storageKey = "twitch-control-layout-v2";

  const defaultLayout = {
    stream:    { x: 1.5,  y: 1.5,  w: 63, h: 48, hidden: false },
    chat:      { x: 66,   y: 1.5,  w: 32, h: 48, hidden: false },
    donations: { x: 1.5,  y: 52,   w: 48, h: 46, hidden: false },
    stats:     { x: 51,   y: 52,   w: 47, h: 46, hidden: false }
  };

  let layout = readLayout();
  let mouseDrag = null;
  const touchPointers = new WeakMap();
  const touchGestures = new WeakMap();

  function copyDefaults() {
    return JSON.parse(JSON.stringify(defaultLayout));
  }

  function readLayout() {
    try {
      const saved = JSON.parse(localStorage.getItem(storageKey) || "null");
      if (!saved || typeof saved !== "object") return copyDefaults();
      const next = copyDefaults();
      Object.keys(next).forEach((id) => {
        const item = saved[id];
        if (!item || typeof item !== "object") return;
        ["x", "y", "w", "h"].forEach((key) => {
          const value = Number(item[key]);
          if (Number.isFinite(value)) next[id][key] = value;
        });
      });
      return next;
    } catch (error) {
      return copyDefaults();
    }
  }

  function saveLayout() {
    try {
      localStorage.setItem(storageKey, JSON.stringify(layout));
    } catch (error) {
      // The current layout remains usable even if storage is unavailable.
    }
  }

  function clamp(value, min, max) {
    return Math.max(min, Math.min(max, value));
  }

  function applyLayout() {
    const bounds = workspace.getBoundingClientRect();
    windows.forEach((element) => {
      const item = layout[element.dataset.window];
      if (!item) return;
      element.style.left = (item.x / 100 * bounds.width) + "px";
      element.style.top = (item.y / 100 * bounds.height) + "px";
      element.style.width = (item.w / 100 * bounds.width) + "px";
      element.style.height = (item.h / 100 * bounds.height) + "px";
      element.classList.remove("is-hidden", "is-collapsed", "is-maximized");
    });
  }

  function saveRect(element) {
    const area = workspace.getBoundingClientRect();
    const rect = element.getBoundingClientRect();
    if (!area.width || !area.height) return;
    const id = element.dataset.window;
    layout[id] = {
      x: clamp((rect.left - area.left) / area.width * 100, 0, 100),
      y: clamp((rect.top - area.top) / area.height * 100, 0, 100),
      w: clamp(rect.width / area.width * 100, 0, 100),
      h: clamp(rect.height / area.height * 100, 0, 100),
      hidden: false
    };
    saveLayout();
  }

  function selectWindow(element) {
    windows.forEach((item) => item.classList.toggle("is-selected", item === element));
    const maxZ = windows.reduce((max, item) => {
      return Math.max(max, Number(getComputedStyle(item).zIndex) || 1);
    }, 1);
    element.style.zIndex = String(maxZ + 1);
  }

  function getPointers(element) {
    let points = touchPointers.get(element);
    if (!points) {
      points = new Map();
      touchPointers.set(element, points);
    }
    return points;
  }

  function distance(a, b) {
    return Math.hypot(b.x - a.x, b.y - a.y);
  }

  function centerOf(a, b) {
    return { x: (a.x + b.x) / 2, y: (a.y + b.y) / 2 };
  }

  function beginTwoFingerGesture(element, points) {
    const pair = Array.from(points.values()).slice(0, 2);
    const first = pair[0];
    const second = pair[1];
    const center = centerOf(first, second);
    const area = workspace.getBoundingClientRect();
    const rect = element.getBoundingClientRect();
    const left = rect.left - area.left;
    const top = rect.top - area.top;

    touchGestures.set(element, {
      area,
      left,
      top,
      width: rect.width,
      height: rect.height,
      startDistance: Math.max(1, distance(first, second)),
      focusX: center.x - rect.left,
      focusY: center.y - rect.top
    });

    element.classList.add("is-gesture");
    selectWindow(element);
  }

  function updateTwoFingerGesture(element, points) {
    const gesture = touchGestures.get(element);
    if (!gesture || points.size < 2) return;

    const pair = Array.from(points.values()).slice(0, 2);
    const center = centerOf(pair[0], pair[1]);
    const currentDistance = distance(pair[0], pair[1]);
    const minScale = Math.max(120 / gesture.width, 90 / gesture.height);
    const maxScale = Math.max(
      minScale,
      Math.min(gesture.area.width / gesture.width, gesture.area.height / gesture.height)
    );
    const scale = clamp(currentDistance / gesture.startDistance, minScale, maxScale);
    const width = gesture.width * scale;
    const height = gesture.height * scale;

    const areaX = center.x - gesture.area.left;
    const areaY = center.y - gesture.area.top;
    const left = clamp(
      areaX - gesture.focusX * scale,
      0,
      Math.max(0, gesture.area.width - width)
    );
    const top = clamp(
      areaY - gesture.focusY * scale,
      0,
      Math.max(0, gesture.area.height - height)
    );

    element.style.left = left + "px";
    element.style.top = top + "px";
    element.style.width = width + "px";
    element.style.height = height + "px";
  }

  function onPointerDown(event, element) {
    if (event.target.closest("button, input, a")) return;

    if (event.pointerType === "touch") {
      const points = getPointers(element);
      if (points.size >= 2) return;

      points.set(event.pointerId, { x: event.clientX, y: event.clientY });
      try {
        element.setPointerCapture(event.pointerId);
      } catch (error) {
        // Pointer capture is optional; the global listeners also track the gesture.
      }

      if (points.size === 2) beginTwoFingerGesture(element, points);
      event.preventDefault();
      return;
    }

    if (event.pointerType === "mouse" && event.button === 0 &&
        event.target.closest(".window-header")) {
      const rect = element.getBoundingClientRect();
      selectWindow(element);
      mouseDrag = {
        element,
        pointerId: event.pointerId,
        offsetX: event.clientX - rect.left,
        offsetY: event.clientY - rect.top
      };
      element.classList.add("is-dragging");
      try {
        element.setPointerCapture(event.pointerId);
      } catch (error) {}
      event.preventDefault();
    }
  }

  function onPointerMove(event) {
    if (mouseDrag && event.pointerId === mouseDrag.pointerId) {
      const item = mouseDrag;
      const area = workspace.getBoundingClientRect();
      const rect = item.element.getBoundingClientRect();
      const left = clamp(event.clientX - area.left - item.offsetX, 0, area.width - rect.width);
      const top = clamp(event.clientY - area.top - item.offsetY, 0, area.height - rect.height);
      item.element.style.left = left + "px";
      item.element.style.top = top + "px";
      event.preventDefault();
      return;
    }

    for (const element of windows) {
      const points = touchPointers.get(element);
      if (!points || !points.has(event.pointerId)) continue;
      points.set(event.pointerId, { x: event.clientX, y: event.clientY });
      updateTwoFingerGesture(element, points);
      event.preventDefault();
      break;
    }
  }

  function onPointerEnd(event) {
    if (mouseDrag && event.pointerId === mouseDrag.pointerId) {
      const element = mouseDrag.element;
      element.classList.remove("is-dragging");
      mouseDrag = null;
      saveRect(element);
    }

    for (const element of windows) {
      const points = touchPointers.get(element);
      if (!points || !points.has(event.pointerId)) continue;
      points.delete(event.pointerId);

      if (touchGestures.has(element)) {
        touchGestures.delete(element);
        element.classList.remove("is-gesture");
        saveRect(element);
      }
      break;
    }
  }

  windows.forEach((element) => {
    element.addEventListener("pointerdown", (event) => onPointerDown(event, element));
  });

  document.addEventListener("pointermove", onPointerMove, { passive: false });
  document.addEventListener("pointerup", onPointerEnd);
  document.addEventListener("pointercancel", onPointerEnd);

  document.addEventListener("selectstart", (event) => event.preventDefault());
  document.addEventListener("copy", (event) => event.preventDefault());
  document.addEventListener("cut", (event) => event.preventDefault());
  document.addEventListener("contextmenu", (event) => event.preventDefault());

  ["gesturestart", "gesturechange", "gestureend"].forEach((type) => {
    document.addEventListener(type, (event) => event.preventDefault(), { passive: false });
  });

  applyLayout();
  window.addEventListener("resize", applyLayout);
})();
