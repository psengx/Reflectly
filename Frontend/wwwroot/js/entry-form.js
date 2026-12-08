
document.addEventListener("DOMContentLoaded", () => {
    // Checklist
    document.querySelectorAll("[data-checklist]").forEach(container => {
        const target = document.getElementById(container.dataset.target);

        if (!target) return;

        let initialValues = [];

        try {
            initialValues = JSON.parse(target.value || "[]");
        } catch {
            initialValues = [];
        }

        // Восстанавливаем ранее выбранные пункты.
        container.querySelectorAll("[data-checklist-item]")
            .forEach(input => {
                input.checked = initialValues.includes(input.value);
            });

        const update = () => {
            const selected = Array.from(
                container.querySelectorAll("[data-checklist-item]:checked")
            ).map(input => input.value);

            target.value = JSON.stringify(selected);
        };

        container.querySelectorAll("[data-checklist-item]")
            .forEach(input => input.addEventListener("change", update));
    });

    // Toggle
    document.querySelectorAll("[data-toggle]").forEach(toggle => {
        const target = document.getElementById(toggle.dataset.target);

        if (!target) return;

        // Восстанавливаем предыдущее значение.
        toggle.checked = target.value.toLowerCase() === "true";

        toggle.addEventListener("change", () => {
            target.value = toggle.checked ? "true" : "false";
        });
    });
});
