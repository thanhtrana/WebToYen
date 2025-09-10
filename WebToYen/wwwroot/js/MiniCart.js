document.addEventListener('DOMContentLoaded', function () {
    console.log("MiniCart script loaded");  // ✅ Kiểm tra JS load

    const headerShop = document.querySelector('.header-shop');
    const toggleBtn = document.querySelector('.header-shop-toggle');

    if (toggleBtn && headerShop) {
        toggleBtn.addEventListener('click', function (event) {
            event.preventDefault();
            event.stopPropagation();
            headerShop.classList.toggle('active');
            console.log('MiniCart toggled');
        });

        document.addEventListener('click', function (event) {
            if (!headerShop.contains(event.target)) {
                headerShop.classList.remove('active');
            }
        });
    }
});


