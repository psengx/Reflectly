function showConfirm(message, title = "Подтверждение действия") {
    return new Promise((resolve) => {
        const dialog = document.getElementById("confirm-dialog");
        const messageElement = document.getElementById("confirm-message");
        const titleElement = document.getElementById("confirm-title");

        const cancelButton = document.getElementById("confirm-cancel");
        const confirmButton = document.getElementById("confirm-ok");

        titleElement.textContent = title;
        messageElement.textContent = message;

        dialog.showModal();

        cancelButton.onclick = () => dialog.close("cancel");
        confirmButton.onclick = () => dialog.close("confirm");

        dialog.addEventListener("close", () => {
            resolve(dialog.returnValue === "confirm");
        }, { once: true });
    });
}
async function confirmDelete(event, form) {
    event.preventDefault();

    const confirmed = await showConfirm(
        "Точно удалить эту запись?",
        "Удаление записи"
    );

    if (confirmed) {
        form.submit();
    }
}
async function confirmArchive(event, form) {
    event.preventDefault();

    const confirmed = await showConfirm(
        "Точно архивировать?",
        "Архивирование шаблона"
    );

    if (confirmed) {
        form.submit();
    }
}