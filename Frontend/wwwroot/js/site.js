function showConfirm(message, title = "Подтверждение действия") {
    const dialog = document.getElementById("confirm-dialog");

    document.getElementById("confirm-title").textContent = title;
    document.getElementById("confirm-message").textContent = message;

    return new Promise(resolve => {
        dialog.addEventListener("close", () => {
            resolve(dialog.returnValue === "confirm");
        }, { once: true });

        document.getElementById("confirm-cancel").onclick = () => {
            dialog.close("cancel");
        };

        document.getElementById("confirm-ok").onclick = () => {
            dialog.close("confirm");
        };

        dialog.showModal();
    });
}
async function confirmAction(event, form, message, title) {
    event.preventDefault();

    if (await showConfirm(message, title)) {
        form.submit();
    }

    return false;
}

function confirmDelete(event, form) {
    return confirmAction(
        event,
        form,
        "Точно удалить эту запись?",
        "Удаление записи"
    );
}

function confirmArchive(event, form) {
    return confirmAction(
        event,
        form,
        "Точно архивировать?",
        "Архивирование шаблона"
    );
}

document.addEventListener('DOMContentLoaded', function () {
    const checkbox = document.getElementById('isToday');
    const beforeInput = document.getElementById('before');
    const afterInput = document.getElementById('after');
    if (checkbox && beforeInput && afterInput) {
        checkbox.addEventListener('change', function () {
            if (this.checked) {
                const now = new Date();
                const year = now.getFullYear();
                const month = String(now.getMonth() + 1).padStart(2, '0');
                const day = String(now.getDate()).padStart(2, '0');
                const today = `${year}-${month}-${day}`;

                beforeInput.value = today;
                afterInput.value = today;
            } else {
                document.getElementById("before").value = null;
                document.getElementById("after").value = null;
            }
        });
    }
});