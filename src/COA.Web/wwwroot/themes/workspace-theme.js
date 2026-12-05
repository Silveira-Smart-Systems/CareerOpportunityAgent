(() => {
    const key = "coa.workspace.theme";
    const themes = new Set(["cobalt", "light", "dark"]);
    const selector = "[data-coa-theme-picker]";
    const root = document.documentElement;
    let selected = "cobalt";

    try {
        const saved = localStorage.getItem(key);
        if (themes.has(saved)) {
            selected = saved;
        }
    } catch {
        // A blocked storage backend still allows a theme for the current page.
    }

    root.dataset.coaTheme = selected;

    function syncPicker() {
        const picker = document.querySelector(selector);
        if (picker) {
            picker.value = selected;
        }
    }

    document.addEventListener("DOMContentLoaded", () => {
        syncPicker();
        window.Blazor?.addEventListener("enhancedload", syncPicker);
    });

    document.addEventListener("change", event => {
        const picker = event.target;
        if (!(picker instanceof HTMLSelectElement) || !picker.matches(selector) || !themes.has(picker.value)) {
            return;
        }

        selected = picker.value;
        root.dataset.coaTheme = selected;
        try {
            localStorage.setItem(key, selected);
        } catch {
            // Theme changes still apply when storage is disabled.
        }
    });
})();
