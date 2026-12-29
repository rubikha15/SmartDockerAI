const pdfFileInput = document.getElementById("pdfFile");
const uploadBtn = document.getElementById("uploadBtn");
const uploadStatus = document.getElementById("uploadStatus");
const documentList = document.getElementById("documentList");
const chatMessages = document.getElementById("chatMessages");
const questionInput = document.getElementById("question");
const sendBtn = document.getElementById("sendBtn");

async function parseJsonSafe(response) {
    const text = await response.text();
    let data = null;

    if (text) {
        try {
            data = JSON.parse(text);
        } catch {
            data = null;
        }
    }

    if (!response.ok) {
        const message =
            data?.message ||
            data?.Message ||
            data?.title ||
            text ||
            `Request failed (HTTP ${response.status})`;
        throw new Error(message);
    }

    if (data === null) {
        throw new Error(`Server returned an empty or non-JSON response (HTTP ${response.status}).`);
    }

    return data;
}

function addMessage(text, sender) {
    const div = document.createElement("div");
    div.className = `message ${sender}`;
    div.textContent = text;
    chatMessages.appendChild(div);
    chatMessages.scrollTop = chatMessages.scrollHeight;
}

async function loadDocuments() {
    try {
        const response = await fetch("/api/document/list");
        const docs = await parseJsonSafe(response);

        documentList.innerHTML = "";

        if (!Array.isArray(docs) || docs.length === 0) {
            const li = document.createElement("li");
            li.textContent = "No documents uploaded yet";
            documentList.appendChild(li);
            return;
        }

        for (const doc of docs) {
            const li = document.createElement("li");
            const fileName = doc.fileName ?? doc.FileName ?? "Document";
            const chunkCount = doc.chunkCount ?? doc.ChunkCount ?? 0;
            li.textContent = `${fileName} (${chunkCount} chunks)`;
            documentList.appendChild(li);
        }
    } catch (error) {
        console.error("Failed to load documents:", error);
    }
}

async function uploadPdf() {
    const file = pdfFileInput.files?.[0];
    if (!file) {
        uploadStatus.textContent = "Please select a PDF file.";
        return;
    }

    if (file.size > 10_000_000) {
        uploadStatus.textContent = "Maximum file size is 10 MB.";
        return;
    }

    const formData = new FormData();
    formData.append("file", file);

    uploadBtn.disabled = true;
    uploadStatus.textContent = "Uploading and processing PDF...";

    try {
        // Do NOT set Content-Type header manually when sending FormData
        const response = await fetch("/api/document/upload", {
            method: "POST",
            body: formData
        });

        const data = await parseJsonSafe(response);
        const fileName = data.fileName ?? data.FileName ?? file.name;
        const pages = data.pages ?? data.Pages ?? 0;
        const chunks = data.chunks ?? data.Chunks ?? 0;
        const semantic = data.semanticSearchEnabled ?? data.SemanticSearchEnabled ?? false;

        uploadStatus.textContent =
            `Uploaded ${fileName} (${pages} pages, ${chunks} chunks` +
            `${semantic ? ", semantic search active" : ", BM25 mode"}).`;

        pdfFileInput.value = "";
        await loadDocuments();
    } catch (error) {
        uploadStatus.textContent = `Upload error: ${error.message}`;
    } finally {
        uploadBtn.disabled = false;
    }
}

async function askQuestion() {
    const question = questionInput.value.trim();
    if (!question) {
        return;
    }

    addMessage(question, "user");
    questionInput.value = "";
    sendBtn.disabled = true;

    try {
        const response = await fetch("/api/chat/ask", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({ question })
        });

        const data = await parseJsonSafe(response);
        const answer = data.answer ?? data.Answer ?? "No answer returned.";
        addMessage(answer, "bot");
    } catch (error) {
        addMessage(`Error: ${error.message}`, "bot");
    } finally {
        sendBtn.disabled = false;
        questionInput.focus();
    }
}

uploadBtn.addEventListener("click", uploadPdf);
sendBtn.addEventListener("click", askQuestion);
questionInput.addEventListener("keydown", (event) => {
    if (event.key === "Enter") {
        event.preventDefault();
        askQuestion();
    }
});

document.addEventListener("DOMContentLoaded", loadDocuments);