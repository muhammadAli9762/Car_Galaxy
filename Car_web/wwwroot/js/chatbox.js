async function sendMessage() {
    const input = document.getElementById("userInput");
    const message = input.value;
    input.value = "";

    const chatbox = document.getElementById("chatbox");
    chatbox.innerHTML += `<div><b>You:</b> ${message}</div>`;

    const response = await fetch("/Chat/Ask", {
        method: "POST",
        headers: { "Content-Type": "application/x-www-form-urlencoded" },
        body: `message=${encodeURIComponent(message)}`
    });

    const data = await response.json();
    chatbox.innerHTML += `<div><b>Gemini:</b> ${data.response}</div>`;
    chatbox.scrollTop = chatbox.scrollHeight;
}
