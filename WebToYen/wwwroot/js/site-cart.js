
//document.addEventListener("DOMContentLoaded", function () {
//    const addToCartBtns = document.querySelectorAll(".cn-btn-buy");
//    const modal = document.getElementById("modalAddComplete");
//    const closeBtn = document.getElementById("modalAddComplete-close");

//    addToCartBtns.forEach((btn) => {
//        btn.addEventListener("click", function (e) {
//            e.preventDefault();
//            modal.classList.add("show");
//        });
//    });

//    closeBtn.addEventListener("click", function () {
//        modal.classList.remove("show");
//    });

//    window.addEventListener("click", function (event) {
//        if (event.target === modal) {
//            modal.classList.remove("show");
//        }
//    });
//});




//document.addEventListener("DOMContentLoaded", function () {
//    const modal = document.getElementById("modalAddComplete");
//    const closeBtn = document.getElementById("modalAddComplete-close");

//    // Nếu TempData báo thêm giỏ hàng => show modal
//    if (modal && modal.dataset.show === "true") {
//        modal.classList.add("show");
//    }

//    // Đóng modal khi nhấn nút X
//    if (closeBtn) {
//        closeBtn.addEventListener("click", function () {
//            modal.classList.remove("show");
//        });
//    }

//    // Đóng modal khi click ra ngoài
//    window.addEventListener("click", function (event) {
//        if (event.target === modal) {
//            modal.classList.remove("show");
//        }
//    });
//});



