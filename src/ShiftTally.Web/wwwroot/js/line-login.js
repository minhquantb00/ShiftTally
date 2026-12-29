import { callApi } from "./api.js";
import { rememberLinePath } from "./last-line.js";

const PIN_LENGTH = 6;
const ERASE_KEY = "Xóa";

const apiPath = `/api/line-login/${encodeURIComponent(location.pathname.split("/")[2])}`;
const lineName = document.getElementById("line-name");
const userStep = document.getElementById("user-step");
const userList = document.getElementById("user-list");
const pinStep = document.getElementById("pin-step");
const pinHeading = document.getElementById("pin-heading");
const pinDots = document.getElementById("pin-dots");
const pinPad = document.getElementById("pin-pad");
const message = document.getElementById("message");
const retryButton = document.getElementById("retry-button");

let selectedUser = null;
let pin = "";
let isSending = false;

async function loadLine() {
  message.textContent = "";
  retryButton.hidden = true;

  const { data, error } = await callApi("GET", apiPath);

  if (error) {
    lineName.textContent = "Chưa vào được line";
    message.textContent = error.title;
    retryButton.hidden = error.code === "QR_NOT_VALID";
    return;
  }

  rememberLinePath(location.pathname);
  lineName.textContent = data.lineName;
  document.title = `${data.lineName} · Đăng nhập`;
  userList.replaceChildren(...data.users.map(createUserButton));

  if (data.users.length === 0) {
    message.textContent = "Line này chưa có người dùng. Báo quản lý xưởng.";
    return;
  }

  showUserStep();
}

function createUserButton(user) {
  const button = document.createElement("button");
  button.type = "button";
  button.textContent = user.name;
  button.addEventListener("click", () => showPinStep(user));
  return button;
}

function showUserStep() {
  selectedUser = null;
  message.textContent = "";
  pinStep.hidden = true;
  userStep.hidden = false;
}

function showPinStep(user) {
  selectedUser = user;
  message.textContent = "";
  pinHeading.textContent = `${user.name}, nhập PIN`;
  setPin("");
  userStep.hidden = true;
  pinStep.hidden = false;
  pinHeading.focus();
}

function setPin(value) {
  pin = value;
  pinDots.setAttribute("aria-label", `Đã nhập ${pin.length} trên ${PIN_LENGTH} số`);
  pinDots.replaceChildren(...Array.from({ length: PIN_LENGTH }, (_, index) => {
    const dot = document.createElement("span");
    dot.className = index < pin.length ? "filled" : "";
    return dot;
  }));
}

function pressKey(key) {
  if (isSending || selectedUser === null) {
    return;
  }

  if (key === ERASE_KEY) {
    setPin(pin.slice(0, -1));
    return;
  }

  if (pin.length === PIN_LENGTH) {
    return;
  }

  message.textContent = "";
  setPin(pin + key);

  if (pin.length === PIN_LENGTH) {
    sendPin();
  }
}

async function sendPin() {
  setSending(true);
  const { error } = await callApi("POST", apiPath, { userId: selectedUser.userId, pin });

  if (!error) {
    location.replace("/");
    return;
  }

  setPin("");
  message.textContent = error.title;
  setSending(false);
}

function setSending(value) {
  isSending = value;

  for (const button of pinStep.querySelectorAll("button")) {
    button.disabled = value;
  }
}

function createPinPad() {
  for (const key of ["1", "2", "3", "4", "5", "6", "7", "8", "9", "", "0", ERASE_KEY]) {
    if (key === "") {
      pinPad.append(document.createElement("span"));
      continue;
    }

    const button = document.createElement("button");
    button.type = "button";
    button.textContent = key;
    button.className = key === ERASE_KEY ? "erase-button" : "";
    button.addEventListener("click", () => pressKey(key));
    pinPad.append(button);
  }
}

document.addEventListener("keydown", (event) => {
  if (event.ctrlKey || event.altKey || event.metaKey) {
    return;
  }

  if (/^[0-9]$/.test(event.key)) {
    pressKey(event.key);
  } else if (event.key === "Backspace") {
    pressKey(ERASE_KEY);
  }
});

document.getElementById("back-button").addEventListener("click", showUserStep);
retryButton.addEventListener("click", loadLine);

createPinPad();
loadLine();
