document.addEventListener("DOMContentLoaded", function () {
    const buttons = document.querySelectorAll(".module-card");
    const panels = document.querySelectorAll(".module-panel");

    buttons.forEach(button => {
        button.addEventListener("click", function () {
            const target = this.dataset.target;

            buttons.forEach(x => x.classList.remove("active"));
            panels.forEach(x => x.classList.remove("active"));

            this.classList.add("active");
            document.getElementById(target)?.classList.add("active");
        });
    });
});
