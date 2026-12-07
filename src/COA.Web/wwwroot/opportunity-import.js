export function open(dialog, header, trigger) {
    if (dialog.open) {
        return;
    }

    const top = Math.max(0, header.getBoundingClientRect().bottom);
    dialog.style.setProperty("--import-top", `${top}px`);
    dialog.oncancel = (event) => {
        if (dialog.querySelector("[data-import-cancel]").disabled) {
            event.preventDefault();
        }
    };

    trigger.focus({ preventScroll: true });
    dialog.showModal();
}

export function close(dialog) {
    dialog.close();
}
