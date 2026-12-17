window.inventoryDialog = {
    show(dialog) {
        dialog.showModal();
        dialog.addEventListener("click", event => {
            if (event.target !== dialog) return;
            const r = dialog.getBoundingClientRect();
            if (event.clientX < r.left || event.clientX > r.right ||
                event.clientY < r.top || event.clientY > r.bottom) dialog.close();
        });
    }
};
