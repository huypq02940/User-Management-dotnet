const TOKEN_KEY = "token";
const ROLE_KEY = "roleName";

export function setToken(token) {
  localStorage.setItem(TOKEN_KEY, token);
}
export function getToken() {
  return localStorage.getItem(TOKEN_KEY);
}
export function clearAuth() {
  localStorage.removeItem(TOKEN_KEY);
  localStorage.removeItem(ROLE_KEY);
}
export function setRoleName(roleName) {
  localStorage.setItem(ROLE_KEY, roleName || "");
}
export function getRoleName() {
  return localStorage.getItem(ROLE_KEY) || "";
}

async function readError(res) {
  try {
    const data = await res.json(); 
    return data?.message || data?.details || JSON.stringify(data);
  } catch {
    return res.statusText || "Request failed";
  }
}

export async function apiFetch(path, { method = "GET", body, auth = true } = {}) {
  const headers = { "Content-Type": "application/json" };

  if (auth) {
    const token = getToken();
    if (token) headers["Authorization"] = "Bearer " + token;
  }

  const res = await fetch(path, {
    method,
    headers,
    body: body ? JSON.stringify(body) : undefined
  });

  if (!res.ok) {
    const message = await readError(res);
    const err = new Error(message);
    err.status = res.status;
    throw err;
  }

  if (res.status === 204) return null;

  return await res.json();
}

export async function login(username, password) {
  return apiFetch("/api/auth/login", { method: "POST", body: { username, password }, auth: false });
}

export async function getMe() {
  return apiFetch("/api/users/me");
}

export async function getUsers() {
  return apiFetch("/api/users");
}

export async function addUser(payload) {
  return apiFetch("/api/users", { method: "POST", body: payload });
}

export async function updateUser(id, payload) {
  return apiFetch(`/api/users/${id}`, { method: "PUT", body: payload });
}

export async function deleteUser(id) {
  return apiFetch(`/api/users/${id}`, { method: "DELETE" });
}
