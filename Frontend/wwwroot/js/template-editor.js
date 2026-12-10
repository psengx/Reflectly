
document.addEventListener("DOMContentLoaded", () => {
    const container = document.getElementById("fields-container");
    const addButton = document.getElementById("add-field");
    const form = container?.closest("form");

    if (!container || !addButton || !form) return;

    function updateIndexes() {
        const fields = container.querySelectorAll(".field-editor");

        fields.forEach((field, index) => {
            field.querySelector(".field-number").textContent =
                `Поле ${index + 1}`;

            field.querySelectorAll("input, select, textarea").forEach(input => {
                if (!input.name) return;

                input.name = input.name.replace(
                    /Fields\[\d+\]/g,
                    `Fields[${index}]`
                );
            });

            const orderInput = field.querySelector('input[name$=".Order"]');

            if (orderInput) orderInput.value = index + 1;
        });
    }

    function updateSettings(field) {
        const select = field.querySelector(".field-type");
        const settings = field.querySelector(".settings-group");

        if (select && settings) {
            settings.style.display = select.value === "4" ? "block" : "none";
        }
    }

    function decodeSettings() {
        container.querySelectorAll(".field-settings").forEach(textarea => {
            if (!textarea.value.trim()) return;

            try {
                const settings = JSON.parse(textarea.value);

                if (Array.isArray(settings.options)) {
                    textarea.value = settings.options.join("\n");
                }
            } catch {}
        });
    }

    function encodeSettings() {
        container.querySelectorAll(".field-editor").forEach(field => {
            const type = field.querySelector(".field-type")?.value;
            const textarea = field.querySelector(".field-settings");

            if (!textarea || type !== "4") return;

            const options = textarea.value
                .split("\n")
                .map(option => option.trim())
                .filter(option => option.length > 0);

            textarea.value = JSON.stringify({ options });
        });
    }

    async function createField() {
        const field = document.createElement("div");
        field.className = "field-editor";
        
        const response = await fetch('/html/field-editor.html');
        if (response.ok) {
            field.innerHTML = await response.text();
        }

        field.querySelectorAll("[data-name]").forEach(input => {
            input.name = `Fields[0].${input.dataset.name}`;
        });

        container.appendChild(field);

        updateIndexes();
        updateSettings(field);
    }

    addButton.addEventListener("click", createField);

    container.addEventListener("click", event => {
        if (!event.target.classList.contains("remove-field")) return;

        if (container.querySelectorAll(".field-editor").length <= 1) {
            alert("В шаблоне должно остаться хотя бы одно поле.");
            return;
        }

        event.target.closest(".field-editor").remove();
        updateIndexes();
    });

    container.addEventListener("change", event => {
        if (!event.target.classList.contains("field-type")) return;

        updateSettings(event.target.closest(".field-editor"));
    });

    container.querySelectorAll(".field-editor").forEach(updateSettings);

    decodeSettings();
    updateIndexes();

    form.addEventListener("submit", () => {
        updateIndexes();
        encodeSettings();
    });
    document.addEventListener('change', function (e) {
        // Проверяем, что изменился именно наш select с классом field-type
        if (e.target && e.target.classList.contains('field-type')) {
            const select = e.target;

            // Ищем ближайший блок .settings-group в рамках текущего поля
            // (предполагается, что оба form-group лежат в общем родителе, например .field-item)
            const fieldContainer = select.closest('.form-group').parentElement;
            const settingsGroup = fieldContainer.querySelector('.settings-group');

            if (settingsGroup) {
                // Если выбрано значение "4", убираем hidden, иначе — ставим
                settingsGroup.hidden = (select.value !== '4');
            }
        }
    });
});