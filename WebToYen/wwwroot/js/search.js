document.addEventListener("DOMContentLoaded", function () {
    const searchBtn = document.getElementById("searchBtn");
    const searchInput = document.getElementById("searchInput");
    const searchError = document.getElementById("searchError");

    searchBtn.addEventListener("click", function (e) {
        const value = searchInput.value.trim();

        if (value === "") {
            e.preventDefault(); // ❗ Chỉ chặn khi không có nội dung
            searchError.style.display = "block";
        } else {
            searchError.style.display = "none";
            // 👉 Form sẽ tự động submit
        }
    });

    // Ẩn lỗi khi click ra ngoài
    document.addEventListener("click", function (e) {
        const isClickInside =
            searchInput.contains(e.target) || searchBtn.contains(e.target);

        if (!isClickInside) {
            searchError.style.display = "none";
        }
    });
});
