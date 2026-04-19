const API_URL = "http://localhost:5015/api";

// --- Authentication ---
function checkAuth() {
  const user = localStorage.getItem("boltUser");
  if (!user) {
    window.location.href = "login.html";
  }
  return true;
}

function isAdmin() {
  return localStorage.getItem("boltUser") === "admin@gmail.com";
}

function handleLogout() {
  localStorage.removeItem("boltUser");
  window.location.href = "login.html";
}

// --- API Helpers ---
async function fetchCategories() {
  try {
    const res = await fetch(`${API_URL}/Categories`);
    return await res.json();
  } catch (err) {
    console.error(err);
    return [];
  }
}

async function fetchFoods(categoryId = null) {
  try {
    const url = categoryId ? `${API_URL}/Foods?categoryId=${categoryId}` : `${API_URL}/Foods`;
    const res = await fetch(url);
    return await res.json();
  } catch (err) {
    console.error(err);
    return [];
  }
}

async function addCategory(data) {
  await fetch(`${API_URL}/Categories`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(data)
  });
}

async function addFood(data) {
  await fetch(`${API_URL}/Foods`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(data)
  });
}

async function deleteCategory(id) {
  await fetch(`${API_URL}/Categories/${id}`, { method: "DELETE" });
}

async function deleteFood(id) {
  await fetch(`${API_URL}/Foods/${id}`, { method: "DELETE" });
}

// Ensure navbar elements display properly
function setupNavbar() {
  const userEmail = localStorage.getItem("boltUser");
  const navContainer = document.getElementById("navbar-auth");
  
  if (navContainer) {
    if (userEmail) {
      let adminHTML = isAdmin() ? `<a href="admin.html" class="btn btn-admin">Admin Panel</a>` : '';
      navContainer.innerHTML = `
        ${adminHTML}
        <span style="font-size:13px; font-weight:bold;">${userEmail.split('@')[0]}</span>
        <button onclick="handleLogout()" style="background:none; border:none; color:red; cursor:pointer;" title="Logout">⏻</button>
      `;
    } else {
      navContainer.innerHTML = `<a href="login.html" class="btn btn-primary">Login</a>`;
    }
  }
}

