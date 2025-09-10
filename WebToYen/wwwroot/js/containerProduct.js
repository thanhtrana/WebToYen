const menuToggle = document.getElementById("menuToggle");
const sideMenu = document.getElementById("sideMenu");
const overlay = document.getElementById("overlay");
const closeBtn = document.querySelector(".close");

menuToggle.addEventListener("click", () => {
  sideMenu.classList.toggle("open");
  overlay.classList.toggle("show");
});

overlay.addEventListener("click", () => {
  sideMenu.classList.remove("open");
  overlay.classList.remove("show");
});

// Xử lý khi nhấn nút X
closeBtn.addEventListener("click", () => {
  sideMenu.classList.remove("open");
  overlay.classList.remove("show");
});








// Lấy tất cả các mũi tên và menu con
const arrows = document.querySelectorAll('.hd-top-mb-right');
const menuItems = document.querySelectorAll('.hd-top-mb-ul');

arrows.forEach((arrow, index) => {
  // Khi click vào mũi tên, thực hiện việc hiển thị/ẩn menu
  arrow.addEventListener('click', function() {
    // Lấy phần menu tương ứng với mũi tên
    const subMenu = menuItems[index];

    // Nếu menu đang mở thì đóng nó, nếu không thì mở nó
    if (subMenu.classList.contains('open')) {
      subMenu.classList.remove('open'); // Ẩn menu
      arrow.classList.remove('rotate'); // Xoay mũi tên về hướng phải
    } else {
      subMenu.classList.add('open'); // Hiển thị menu
      arrow.classList.add('rotate'); // Xoay mũi tên xuống
    }
  });
});

const btn = document.querySelector(".header-btn-categories");
const list = document.getElementById("dropdownList");

btn.addEventListener("click", function () {
    list.classList.toggle("show");
});
document.addEventListener("click", function (e) {
    if (!btn.contains(e.target) && !list.contains(e.target)) {
        list.classList.remove("show");
    }
});





document.addEventListener("DOMContentLoaded", function () {
  const btnBestSeller = document.getElementById("hd-btn-1");
  const btnFeatured = document.getElementById("hd-btn-2");

  const tabBestSeller = document.getElementById("tab-best-seller");
  const tabFeatured = document.getElementById("tab-featured");

  btnBestSeller.addEventListener("click", function () {
    // Hiện Bán Chạy, Ẩn Nổi Bật
    tabBestSeller.style.display = "block";
    tabFeatured.style.display = "none";

    // Active button
    btnBestSeller.classList.add("active");
    btnFeatured.classList.remove("active");
  });

  btnFeatured.addEventListener("click", function () {
    // Hiện Nổi Bật, Ẩn Bán Chạy
    tabBestSeller.style.display = "none";
    tabFeatured.style.display = "block";

    // Active button
    btnBestSeller.classList.remove("active");
    btnFeatured.classList.add("active");
  });
});


// product img










// trong product, khi click vao them gio hang thi hien AddToCart Default.cshtml

function addToCart(productId) {
    var quantity = document.getElementById('quantity').value;

    fetch(`/Cart/Add?Id=${productId}&quantity=${quantity}`, {
        method: 'GET' // hoặc POST nếu bạn sửa lại controller
    })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                // Update nội dung modal với dữ liệu CartViewModel trả về
                updateModalContent(data.cartViewModel);

                // Hiển thị modal
                document.getElementById('modalAddComplete').classList.remove('d-none');
                document.getElementById('modalAddComplete').classList.add('d-block');
            } else {
                alert('Thêm vào giỏ hàng thất bại!');
            }
        });
}

// Đóng modal khi nhấn nút x
document.getElementById('modalAddComplete-close').onclick = function () {
    document.getElementById('modalAddComplete').classList.remove('d-block');
    document.getElementById('modalAddComplete').classList.add('d-none');
};

// Hàm update nội dung modal (ví dụ cơ bản)
function updateModalContent(cart) {
    // Ví dụ bạn có thể rebuild bảng giỏ hàng trong modal bằng JS hoặc
    // bạn có thể dùng partial view, template engine client hoặc
    // đơn giản là reload trang hoặc render phần modal server trả về html
    // Dưới đây là mẫu đơn giản:

    document.querySelector('#modalAddComplete .count').textContent = cart.count;

    // Và bạn làm tương tự để update danh sách sản phẩm, tổng tiền...
    // Tùy theo cấu trúc bạn muốn render lại modal
}



