// Hiển thị modal giỏ hàng
function showCartModal(items, total) {
    let modalBody = $("#cart-modal-body");
    modalBody.empty();

    items.forEach(function (item) {
        modalBody.append(`
            <div class="cart-item d-flex align-items-center mb-2">
                <img src="/media/products/${item.productImage}" width="50" class="me-2" />
                <div>
                    <span>${item.productName}</span><br/>
                    <small>${item.quantity} x ${item.unitPrice} = <b>${item.totalPrice} đ</b></small>
                </div>
            </div>
        `);
    });

    $("#cart-modal-total").text(total + " đ");

    // ✅ Show modal bằng CSS class
    $("#modalAddComplete").addClass("show");
}

// Xử lý click nút thêm vào giỏ
$(document).on("click", ".btn-add-to-cart", function (e) {
    e.preventDefault();
    let productId = $(this).data("id");

    $.ajax({
        url: "/Cart/AddAjax",
        type: "POST",
        data: { id: productId },
        success: function (html) {
            // Chèn HTML vào container
            $("#modal-container").html(html);

            // Mở modal
            $("#modalAddComplete").fadeIn();

            // Cập nhật số lượng giỏ hàng ở header
            let count = $("#modalAddComplete .count").text();
            $("#cart-count").text(count);

            // Nút đóng modal
            $("#modalAddComplete-close").click(function () {
                $("#modalAddComplete").fadeOut();
            });
        },
        error: function () {
            alert("Lỗi khi thêm vào giỏ hàng!");
        }
    });
});

