
        // link JSON toàn bộ Tỉnh/Quận/Phường VN
    const apiUrl = "https://raw.githubusercontent.com/madnh/hanhchinhvn/master/dist/tinh_tp.json";
    const quanUrl = "https://raw.githubusercontent.com/madnh/hanhchinhvn/master/dist/quan_huyen.json";
    const phuongUrl = "https://raw.githubusercontent.com/madnh/hanhchinhvn/master/dist/xa_phuong.json";

    let tinhSelect = document.getElementById("tinh");
    let quanSelect = document.getElementById("quan");
    let phuongSelect = document.getElementById("phuong");

    let tinhData = { }, quanData = { }, phuongData = { };

    // Load dữ liệu
    Promise.all([
            fetch(apiUrl).then(res => res.json()),
            fetch(quanUrl).then(res => res.json()),
            fetch(phuongUrl).then(res => res.json())
        ]).then(([tinh, quan, phuong]) => {
        tinhData = tinh;
    quanData = quan;
    phuongData = phuong;

    // Load tỉnh
    for (const [code, item] of Object.entries(tinhData)) {
        tinhSelect.innerHTML += `<option value="${code}">${item.name}</option>`;
            }
        });

    // Khi chọn tỉnh
    tinhSelect.addEventListener("change", function () {
        quanSelect.innerHTML = `<option value="">-- Chọn Quận/Huyện --</option>`;
    phuongSelect.innerHTML = `<option value="">-- Chọn Phường/Xã --</option>`;

    if (!this.value) return;
    for (const [code, item] of Object.entries(quanData)) {
                if (item.parent_code === this.value) {
        quanSelect.innerHTML += `<option value="${code}">${item.name}</option>`;
                }
            }
        });

    // Khi chọn quận
    quanSelect.addEventListener("change", function () {
        phuongSelect.innerHTML = `<option value="">-- Chọn Phường/Xã --</option>`;
    if (!this.value) return;
    for (const [code, item] of Object.entries(phuongData)) {
                if (item.parent_code === this.value) {
        phuongSelect.innerHTML += `<option value="${code}">${item.name}</option>`;
                }
            }
        });
