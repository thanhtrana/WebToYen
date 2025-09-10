document.addEventListener("DOMContentLoaded", function () {
    const toggle = document.getElementById("accountToggle");
    const menu = document.getElementById("accountMenu");

    if (!toggle || !menu) return;

    // Toggle menu
    toggle.addEventListener("click", function (e) {
        e.stopPropagation();
        if (menu.style.display === "block") {
            menu.style.display = "none";
        } else {
            menu.style.display = "block";
        }
    });

    // Ẩn menu khi click ra ngoài
    document.addEventListener("click", function (e) {
        if (!toggle.contains(e.target) && !menu.contains(e.target)) {
            menu.style.display = "none";
        }
    });
});
