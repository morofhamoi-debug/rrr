(() => {
  "use strict";

  const workspace = document.getElementById("workspace");
  const windows = Array.from(document.querySelectorAll(".floating-window"));
  const storageKey = "twitch-control-layout-v1";
  const defaultLayout = {
    stream: { x: 1.7, y: 2.5, w: 64.5, h: 61.5, hidden: false },
    chat: { x: 67.7, y: 2.5, w: 30.5, h: 61.5, hidden: false },
    donations: { x: 1.7, y: 66, w: 47.5, h: 31.5, hidden: false },
    stats: { x: 50.8, y: 66, w: 47.4, h: 31.5, hidden: false }
  };

  let toastTimer;
  let lastTouchTap = 0;
  let activeDrag = null;
  let activeResize = null;

  function cloneDefaults() {
    return JSON.parse(JSON.stringify(defaultLayout));
  }

  function readLayout() {
    try {
      const saved = JSON.parse(localStorage.getItem(storageKey) || "null");
      if (!saved || typeof saved !== "object") return cloneDefaults();
      const result = cloneDefaults();
      Object.keys(result).forEach((key) => {
        if (saved[key] && typeof saved[key] === "object") {
          ["x", "y", "w", "h"].forEach((part) => {
            const value = Number(saved[key][part]);
            if (Number.isFinite(value)) result[key][part] = value;
          });
          result[key].hidden = Boolean(saved[key].hidden);
        }
      });
      return result;
    } catch (error) {
      return cloneDefaults();
    }
  }

  let layout = readLayout();

  function saveLayout() {
    try {
      localStorage.setItem(storageKey, JSON.stringify(layout));
    } catch (error) {
      showToast("Не удалось сохранить расположение в этом браузере");
    }
  }

  function applyLayout() {
    const bounds = workspace.getBoundingClientRect();
    windows.forEach((element) => {
      const id = element.dataset.window;
      const item = layout[id];
      if (!item) return;
      element.style.left = (item.x / 100 * bounds.width) + "px";
      element.style.top = (item.y / 100 * bounds.height) + "px";
      element.style.width = (item.w / 100 * bounds.width) + "px";
      element.style.height = (item.h / 100 * bounds.height) + "px";
      element.classList.toggle("is-hidden", item.hidden);
    });
  }

  function storeRect(element) {
    const id = element.dataset.window;
    const bounds = workspace.getBoundingClientRect();
    const rect = element.getBoundingClientRect();
    if (!bounds.width || !bounds.height) return;
    layout[id] = layout[id] || {};
    layout[id].x = Math.max(0, (rect.left - bounds.left) / bounds.width * 100);
    layout[id].y = Math.max(0, (rect.top - bounds.top) / bounds.height * 100);
    layout[id].w = Math.min(100 - layout[id].x, rect.width / bounds.width * 100);
    layout[id].h = Math.min(100 - layout[id].y, rect.height / bounds.height * 100);
    layout[id].hidden = element.classList.contains("is-hidden");
    saveLayout();
  }

  function showToast(message) {
    const toast = document.getElementById("toast");
    toast.textContent = message;
    toast.classList.add("show");
    window.clearTimeout(toastTimer);
    toastTimer = window.setTimeout(() => toast.classList.remove("show"), 2300);
  }

  function selectWindow(element) {
    windows.forEach((item) => item.classList.toggle("is-selected", item === element));
    const maxZ = windows.reduce((max, item) => Math.max(max, Number(getComputedStyle(item).zIndex) || 1), 1);
    element.style.zIndex = String(maxZ + 1);
  }

  function startDrag(event, element, handle) {
    const bounds = workspace.getBoundingClientRect();
    const rect = element.getBoundingClientRect();
    activeDrag = {
      element,
      handle,
      pointerId: event.pointerId,
      offsetX: event.clientX - rect.left,
      offsetY: event.clientY - rect.top,
      bounds,
      width: rect.width,
      height: rect.height
    };
    element.classList.add("is-dragging");
    if (handle.setPointerCapture) handle.setPointerCapture(event.pointerId);
    event.preventDefault();
  }

  function moveDrag(event) {
    if (!activeDrag || event.pointerId !== activeDrag.pointerId) return;
    const item = activeDrag;
    const maxLeft = item.bounds.width - Math.min(item.width, item.bounds.width);
    const maxTop = item.bounds.height - Math.min(item.height, item.bounds.height);
    const left = Math.max(0, Math.min(maxLeft, event.clientX - item.bounds.left - item.offsetX));
    const top = Math.max(0, Math.min(maxTop, event.clientY - item.bounds.top - item.offsetY));
    item.element.style.left = left + "px";
    item.element.style.top = top + "px";
    event.preventDefault();
  }

  function finishDrag(event) {
    if (!activeDrag || (event && event.pointerId !== activeDrag.pointerId)) return;
    const element = activeDrag.element;
    element.classList.remove("is-dragging");
    storeRect(element);
    activeDrag = null;
  }

  function startResize(event, handle, element) {
    const bounds = workspace.getBoundingClientRect();
    const rect = element.getBoundingClientRect();
    activeResize = {
      element,
      handle,
      pointerId: event.pointerId,
      startX: event.clientX,
      startY: event.clientY,
      width: rect.width,
      height: rect.height,
      left: rect.left - bounds.left,
      top: rect.top - bounds.top,
      bounds
    };
    if (handle.setPointerCapture) handle.setPointerCapture(event.pointerId);
    selectWindow(element);
    event.preventDefault();
    event.stopPropagation();
  }

  function moveResize(event) {
    if (!activeResize || event.pointerId !== activeResize.pointerId) return;
    const item = activeResize;
    const nextWidth = Math.max(245, Math.min(item.bounds.width - item.left, item.width + event.clientX - item.startX));
    const nextHeight = Math.max(160, Math.min(item.bounds.height - item.top, item.height + event.clientY - item.startY));
    item.element.style.width = nextWidth + "px";
    item.element.style.height = nextHeight + "px";
    event.preventDefault();
  }

  function finishResize(event) {
    if (!activeResize || (event && event.pointerId !== activeResize.pointerId)) return;
    storeRect(activeResize.element);
    activeResize = null;
  }

  windows.forEach((element) => {
    const handle = element.querySelector(".drag-handle");
    const resizeHandle = element.querySelector(".resize-handle");

    handle.addEventListener("pointerdown", (event) => {
      if (event.target.closest("button")) return;
      selectWindow(element);
      if (element.classList.contains("is-maximized") || element.classList.contains("is-collapsed")) return;
      const now = Date.now();
      if (event.pointerType === "mouse" || (now - lastTouchTap < 430)) {
        startDrag(event, element, handle);
      }
    });

    handle.addEventListener("pointerup", (event) => {
      if (activeDrag && activeDrag.element === element) {
        finishDrag(event);
        lastTouchTap = 0;
      } else if (event.pointerType !== "mouse") {
        lastTouchTap = Date.now();
      }
    });
    handle.addEventListener("pointermove", moveDrag);
    handle.addEventListener("pointercancel", finishDrag);

    resizeHandle.addEventListener("pointerdown", (event) => startResize(event, resizeHandle, element));
    resizeHandle.addEventListener("pointermove", moveResize);
    resizeHandle.addEventListener("pointerup", finishResize);
    resizeHandle.addEventListener("pointercancel", finishResize);

    element.querySelectorAll("[data-action]").forEach((button) => {
      button.addEventListener("click", () => {
        const action = button.dataset.action;
        if (action === "close") {
          element.classList.add("is-hidden");
          layout[element.dataset.window].hidden = true;
          saveLayout();
          showToast("Окно скрыто. Его можно вернуть через «Окна».");
        }
        if (action === "minimize") {
          element.classList.toggle("is-collapsed");
          button.setAttribute("aria-label", element.classList.contains("is-collapsed") ? "Развернуть содержимое" : "Свернуть окно");
        }
        if (action === "maximize") {
          element.classList.toggle("is-maximized");
          button.setAttribute("aria-label", element.classList.contains("is-maximized") ? "Вернуть размер окна" : "Развернуть окно");
        }
        selectWindow(element);
      });
    });
  });

  document.getElementById("resetLayout").addEventListener("click", () => {
    layout = cloneDefaults();
    windows.forEach((element) => element.classList.remove("is-collapsed", "is-maximized", "is-hidden"));
    applyLayout();
    saveLayout();
    showToast("Расположение окон сброшено");
  });

  const windowsButton = document.getElementById("windowsButton");
  const windowsMenu = document.getElementById("windowsMenu");
  windowsButton.addEventListener("click", () => {
    const isOpen = !windowsMenu.hidden;
    windowsMenu.hidden = isOpen;
    windowsButton.setAttribute("aria-expanded", String(!isOpen));
  });

  windowsMenu.querySelectorAll("[data-show-window]").forEach((button) => {
    button.addEventListener("click", () => {
      const id = button.dataset.showWindow;
      const element = windows.find((item) => item.dataset.window === id);
      if (element) {
        element.classList.remove("is-hidden");
        layout[id].hidden = false;
        saveLayout();
        selectWindow(element);
        showToast("Окно «" + button.textContent + "» показано");
      }
      windowsMenu.hidden = true;
      windowsButton.setAttribute("aria-expanded", "false");
    });
  });

  document.addEventListener("pointerdown", (event) => {
    if (!event.target.closest(".menu-wrap")) {
      windowsMenu.hidden = true;
      windowsButton.setAttribute("aria-expanded", "false");
    }
  });

  const overlayDialog = document.getElementById("overlayDialog");
  document.getElementById("openOverlaySettings").addEventListener("click", () => {
    if (typeof overlayDialog.showModal === "function") overlayDialog.showModal();
    else showToast("Откройте настройки элементов эфира в современном браузере");
  });

  document.getElementById("saveOverlay").addEventListener("click", () => {
    const enabled = Array.from(overlayDialog.querySelectorAll('input[type="checkbox"]')).filter((item) => item.checked).length;
    document.getElementById("overlayStatus").textContent = "Выбрано элементов: " + enabled + ". Публикация появится после подключения.";
    showToast("Настройки макета сохранены для просмотра");
  });

  document.getElementById("helpButton").addEventListener("click", () => {
    showToast("Касание — выбрать. Второе касание с удержанием — переместить. Потяни за угол — изменить размер.");
  });

  applyLayout();
  window.addEventListener("resize", applyLayout);
})();