import { callApi } from "./api.js";

const form = document.getElementById("login-form");
const password = document.getElementById("password");
const submitButton = document.getElementById("submit-button");
const message = document.getElementById("message");

form.addEventListener("submit", async (event) => {
  event.preventDefault();
  message.textContent = "";
  submitButton.disabled = true;

  const { error } = await callApi("POST", "/api/login", {
    loginName: form.elements.loginName.value,
    password: password.value
  });

  if (!error) {
    location.replace("/");
    return;
  }

  message.textContent = error.title;
  submitButton.disabled = false;
  password.value = "";
  password.focus();
});
