document.addEventListener("DOMContentLoaded", function () {
    const accordionButtons = document.querySelectorAll(".accordion-btn");

    accordionButtons.forEach(button => {
        button.addEventListener("click", function () {
            const panel = this.nextElementSibling;

            // Toggle active state for clicked item
            const isOpen = panel.classList.contains("show");

            // Close all panels
            document.querySelectorAll(".accordion-panel").forEach(p => p.classList.remove("show"));

            // Only open this one if it wasn’t already open
            if (!isOpen) {
                panel.classList.add("show");
            }
        });
    });
});
