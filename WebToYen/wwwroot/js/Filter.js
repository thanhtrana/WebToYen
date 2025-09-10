// Toggle hiển thị toàn bộ khu vực filter-wrap khi bấm "Bộ Lọc"
document.querySelectorAll('.filter-link').forEach(function (filter) {
    filter.addEventListener('click', function (e) {
        e.preventDefault();
        const parent = filter.closest('.clt-flex-reverse');
        const content = parent.querySelector('.filter-wrap');
        if (content) {
            content.classList.toggle('open');
        }
    });
});

// Toggle từng phần trong filter (Thương hiệu, Giá, Dịch vụ...)
document.querySelectorAll('.sidebar-subtitle').forEach(function (subtitle) {
    subtitle.addEventListener('click', function () {
        const parent = subtitle.closest('.sidebar-group');
        const content = parent.querySelector('.sidebar-content');
        const icon = subtitle.querySelector('.icon-control i');

        if (content.classList.contains('open')) {
            content.classList.remove('open');
            content.style.display = 'none';
            icon.classList.remove('rotate');
        } else {
            content.classList.add('open');
            content.style.display = 'block';
            icon.classList.add('rotate');
        }
    });
});