"use strict";

const status = document.getElementById("status");
const sendButton = document.getElementById("send-button");

sendButton.addEventListener("click", () => {
  window.chrome.webview.postMessage("Hello from JavaScript!");
  status.textContent = "Message sent to C#.";
});

window.chrome.webview.addEventListener("message", (event) => {
  status.textContent = String(event.data);
});
