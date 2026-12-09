
document.addEventListener("DOMContentLoaded", () => {

    // Checklist
    document.querySelectorAll("[data-checklist]").forEach(container => {
        const target = document.getElementById(container.dataset.target);
        const input = container.querySelector("[data-checklist-input]");
        const addButton = container.querySelector("[data-checklist-add]");

        if (!target || !input || !addButton) return;

        let items = [];

        try {
            const parsed = JSON.parse(target.value || "[]");

            // Поддержка старого формата: ["Задача 1", "Задача 2"]
            items = parsed.map(item => {
                if (typeof item === "string") {
                    return { text: item, done: false };
                }

                return {
                    text: item.text || "",
                    done: Boolean(item.done)
                };
            });
        } catch {
            items = [];
        }

        const list = container.querySelector("[data-checklist-list]");

        function save() {
            target.value = JSON.stringify(items);
        }

        function render() {
            list.innerHTML = "";

            items.forEach((item, index) => {
                const row = document.createElement("div");
                row.className = "checklist-item";

                const checkbox = document.createElement("input");
                checkbox.type = "checkbox";
                checkbox.checked = item.done;

                checkbox.addEventListener("change", () => {
                    items[index].done = checkbox.checked;
                    save();
                    render();
                });

                const text = document.createElement("span");
                text.textContent = item.text;

                if (item.done) {
                    text.classList.add("checklist-item-done");
                }

                const removeButton = document.createElement("button");
                removeButton.type = "button";
                removeButton.className = "checklist-remove";
                removeButton.textContent = "×";
                removeButton.setAttribute("aria-label", "Удалить задачу");

                removeButton.addEventListener("click", () => {
                    items.splice(index, 1);
                    save();
                    render();
                });

                row.append(checkbox, text, removeButton);
                list.appendChild(row);
            });

            const counter = container.querySelector("[data-checklist-counter]");
        }

        function addItem(keepFocus = true) {
            const text = input.value.trim();
            if (!text) return;
            items.push({ text, done: false });
            input.value = '';
            save();
            render();
            if (keepFocus) {
                input.focus();
            }
        }

        addButton.addEventListener('click', () => addItem(true));

        input.addEventListener('keydown', event => {
            if (event.key === 'Enter') {
                event.preventDefault();
                addItem(true);
            }
        });

        input.addEventListener('blur', () => {
            addItem(false);
        });

        addButton.addEventListener("click", addItem);

        input.addEventListener("keydown", event => {
            if (event.key === "Enter") {
                event.preventDefault();
                addItem();
            }
        });

        render();
        save();
    });

    // Toggle
    document.querySelectorAll("[data-toggle]").forEach(toggle => {
        const target = document.getElementById(toggle.dataset.target);

        if (!target) return;

        toggle.checked = target.value.toLowerCase() === "true";

        toggle.addEventListener("change", () => {
            target.value = toggle.checked ? "true" : "false";
        });
    });
});
