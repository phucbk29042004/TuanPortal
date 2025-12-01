// Simple front-end helper for CarStore portal

const API_BASE = "https://localhost:7007/api";
const STORAGE_KEY = "carstore_jwt";

let currentUserCache = null;
let cartCountCache = null;

export function getToken() {
  return localStorage.getItem(STORAGE_KEY);
}

export function setToken(token) {
  if (!token) {
    localStorage.removeItem(STORAGE_KEY);
  } else {
    localStorage.setItem(STORAGE_KEY, token);
  }
  currentUserCache = null;
}

export async function apiFetch(path, options = {}) {
  const headers = options.headers ? { ...options.headers } : {};
  headers["Content-Type"] = headers["Content-Type"] || "application/json";

  const token = getToken();
  if (token) {
    headers["Authorization"] = `Bearer ${token}`;
  }

  const res = await fetch(API_BASE + path, {
    ...options,
    headers,
  });

  if (res.status === 401) {
    setToken(null);
    showToast("Vui lòng đăng nhập lại.", true);
    window.location.href = "login.html";
    throw new Error("Unauthorized");
  }

  if (!res.ok) {
    let msg = `Request failed (${res.status})`;
    try {
      const text = await res.text();
      msg = text || msg;
    } catch {
      // ignore
    }
    throw new Error(msg);
  }

  try {
    return await res.json();
  } catch {
    return null;
  }
}

async function fetchCurrentUser() {
  if (currentUserCache) return currentUserCache;
  const token = getToken();
  if (!token) return null;
  try {
    const me = await apiFetch("/auth/me", { method: "GET" });
    currentUserCache = me;
    return me;
  } catch {
    return null;
  }
}

export function formatCurrencyVnd(value) {
  return new Intl.NumberFormat("vi-VN", {
    style: "currency",
    currency: "VND",
    maximumFractionDigits: 0,
  }).format(value);
}

export function formatKm(km) {
  return `${km.toLocaleString("vi-VN")} km`;
}

export function setupNav(active) {
  const token = getToken();
  const loginBtn = document.querySelector("[data-nav-login]");
  const registerBtn = document.querySelector("[data-nav-register]");
  const userBtn = document.querySelector("[data-nav-user]");
  const cartBtn = document.querySelector("[data-nav-cart]");

  if (loginBtn && registerBtn && userBtn) {
    if (token) {
      loginBtn.style.display = "none";
      registerBtn.style.display = "none";
      userBtn.style.display = "inline-flex";
      initAccountDropdown(userBtn);
    } else {
      loginBtn.style.display = "inline-flex";
      registerBtn.style.display = "inline-flex";
      userBtn.style.display = "none";
    }
  }

  if (cartBtn) {
    cartBtn.addEventListener("click", () => {
      window.location.href = "cart.html";
    });
    updateCartCount(cartBtn);
  }

  if (active) {
    const el = document.querySelector(`[data-nav="${active}"]`);
    if (el) {
      el.classList.add("nav-link-active");
    }
  }
}

async function updateCartCount(cartBtn) {
  const token = getToken();
  let badge = cartBtn.querySelector(".cart-badge");
  if (!badge) {
    badge = document.createElement("span");
    badge.className = "cart-badge";
    cartBtn.style.position = "relative";
    cartBtn.appendChild(badge);
  }

  if (!token) {
    badge.style.display = "none";
    cartCountCache = null;
    return;
  }

  try {
    const cart = await apiFetch("/cart");
    const items = cart.items || cart.Items || [];
    const count = items.reduce((sum, i) => sum + (i.quantity || 0), 0);
    cartCountCache = count;
    if (count > 0) {
      badge.textContent = String(count);
      badge.style.display = "flex";
    } else {
      badge.style.display = "none";
    }
  } catch {
    badge.style.display = "none";
  }
}

export async function refreshCartCount() {
  const cartBtn = document.querySelector("[data-nav-cart]");
  if (!cartBtn) return;
  await updateCartCount(cartBtn);
}

function initAccountDropdown(userBtn) {
  let dropdown = document.querySelector(".nav-account-dropdown");
  if (!dropdown) {
    dropdown = document.createElement("div");
    dropdown.className = "nav-account-dropdown";
    dropdown.innerHTML = `
      <div class="nav-account-header">
        <div class="nav-account-name" id="nav-account-fullname">Tài khoản</div>
        <div class="nav-account-email" id="nav-account-email"></div>
      </div>
      <div class="nav-account-menu">
        <div class="nav-account-item" data-action="profile">Thông tin tài khoản</div>
        <div class="nav-account-item" data-action="orders">Lịch sử đơn hàng</div>
        <div class="nav-account-item danger" data-action="logout">Đăng xuất</div>
      </div>
    `;
    const navCta = userBtn.parentElement;
    navCta.appendChild(dropdown);

    dropdown.addEventListener("click", (e) => {
      const item = e.target.closest(".nav-account-item");
      if (!item) return;
      const action = item.getAttribute("data-action");
      if (action === "orders") {
        window.location.href = "my-orders.html";
      } else if (action === "logout") {
        logout();
      } else if (action === "profile") {
        window.location.href = "profile.html";
      }
    });
  }

  let hideTimeout = null;

  function show() {
    clearTimeout(hideTimeout);
    dropdown.classList.add("show");
  }

  function hide() {
    hideTimeout = setTimeout(() => dropdown.classList.remove("show"), 160);
  }

  userBtn.addEventListener("mouseenter", show);
  userBtn.addEventListener("mouseleave", hide);
  dropdown.addEventListener("mouseenter", show);
  dropdown.addEventListener("mouseleave", hide);

  updateAccountInfo(userBtn, dropdown);
}

async function updateAccountInfo(userBtn, dropdown) {
  const me = await fetchCurrentUser();
  if (!me) return;
  const firstName = me.fullName?.split(" ")?.slice(-1)[0] || me.fullName || "User";
  userBtn.textContent = `Xin chào, ${firstName}`;
  const nameEl = dropdown.querySelector("#nav-account-fullname");
  const emailEl = dropdown.querySelector("#nav-account-email");
  if (nameEl) nameEl.textContent = me.fullName;
  if (emailEl) emailEl.textContent = me.email;
}

export function showToast(message, isError = false) {
  let toast = document.getElementById("toast");
  if (!toast) {
    toast = document.createElement("div");
    toast.id = "toast";
    toast.className = "toast";
    toast.innerHTML = `
      <div class="toast-badge">✓</div>
      <span id="toast-text"></span>
    `;
    document.body.appendChild(toast);
  }
  const textEl = document.getElementById("toast-text");
  textEl.textContent = message;
  toast.classList.toggle("error", !!isError);
  toast.classList.add("show");
  setTimeout(() => toast.classList.remove("show"), 3000);
}

export function logout() {
  setToken(null);
  window.location.href = "index.html";
}

// Parse query string
export function getQueryParam(name) {
  const params = new URLSearchParams(window.location.search);
  return params.get(name);
}


