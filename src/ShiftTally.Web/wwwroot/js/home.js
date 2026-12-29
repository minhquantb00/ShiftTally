import { callApi } from "./api.js";
import { getLastLinePath } from "./last-line.js";

const ROLE_NAMES = {
  TeamLeader: "Tổ trưởng",
  QualityController: "QC",
  Supervisor: "Quản đốc",
  FactoryManager: "Quản lý xưởng"
};

const userName = document.getElementById("user-name");
const message = document.getElementById("message");
const logoutButton = document.getElementById("logout-button");

let isAtLine = false;

async function loadSession() {
  const { data, error } = await callApi("GET", "/api/session");

  if (error) {
    userName.textContent = "Chưa tải được";
    message.textContent = error.title;
    return;
  }

  isAtLine = data.lineName !== null;
  userName.textContent = data.name;
  document.getElementById("user-role").textContent = [ROLE_NAMES[data.role], data.lineName]
    .filter(Boolean)
    .join(" · ");
  document.getElementById("admin-link").hidden = !data.canManageFactory;
  logoutButton.textContent = isAtLine ? "Đổi người" : "Đăng xuất";
}

logoutButton.addEventListener("click", async () => {
  logoutButton.disabled = true;
  const { error } = await callApi("POST", "/api/logout");

  // Phiên đã hết hạn từ trước thì cũng coi như đã đăng xuất.
  if (error && error.code !== "NOT_AUTHENTICATED") {
    message.textContent = error.title;
    logoutButton.disabled = false;
    return;
  }

  location.replace((isAtLine && getLastLinePath()) || "/login");
});

loadSession();
