

(function () {
    let currentSlide = 0;
    const track = document.getElementById('productTrack');
    const cards = document.querySelectorAll('.cn-home-top-pdt-card');
    const totalCards = cards.length;

    function getItemsToShow() {
        const w = window.innerWidth;

        if (w >= 992) return 4;
        if (w >= 768) return 3;
        if (w >= 576) return 2;
        return 1;
    }

    function updateSlidePosition() {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        // cardWidth tính cả margin-right 16px
        const cardWidth = cards[0].offsetWidth + 16;
        // giới hạn currentSlide để không vượt maxSlide
        if (currentSlide > maxSlide) currentSlide = maxSlide < 0 ? 0 : maxSlide;
        const translateX = currentSlide * cardWidth;
        track.style.transform = `translateX(-${translateX}px)`;
    }

    window.nextSlide = function () {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        currentSlide = currentSlide + 1;
        if (currentSlide > maxSlide) currentSlide = 0;
        updateSlidePosition();
    };

    window.prevSlide = function () {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        currentSlide = currentSlide - 1;
        if (currentSlide < 0) currentSlide = maxSlide < 0 ? 0 : maxSlide;
        updateSlidePosition();
    };

    window.addEventListener('resize', updateSlidePosition);

    // Khởi tạo vị trí slide ban đầu
    updateSlidePosition();
})();




(function () {
    let currentSlide = 0;
    const track = document.getElementById('containerProduct');
    const cards = document.querySelectorAll('.container-home-pdt');
    const totalCards = cards.length;

    function getItemsToShow() {
        const w = window.innerWidth;

        if (w >= 992) return 4;
        if (w >= 768) return 3;
        if (w >= 576) return 2;
        return 1;
    }

    function updateSlidePosition() {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        // cardWidth tính cả margin-right 16px
        const cardWidth = cards[0].offsetWidth + 16;
        // giới hạn currentSlide để không vượt maxSlide
        if (currentSlide > maxSlide) currentSlide = maxSlide < 0 ? 0 : maxSlide;
        const translateX = currentSlide * cardWidth;
        track.style.transform = `translateX(-${translateX}px)`;
    }

    window.nextSlideContainer = function () {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        currentSlide = currentSlide + 1;
        if (currentSlide > maxSlide) currentSlide = 0;
        updateSlidePosition();
    };

    window.prevSlideContainer = function () {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        currentSlide = currentSlide - 1;
        if (currentSlide < 0) currentSlide = maxSlide < 0 ? 0 : maxSlide;
        updateSlidePosition();
    };

    window.addEventListener('resize', updateSlidePosition);

    // Khởi tạo vị trí slide ban đầu
    updateSlidePosition();
})();






(function () {
    let currentSlide = 0;
    const track = document.getElementById('containerProductGratitude');
    const cards = document.querySelectorAll('.container-home-pdt-gratitude');
    const totalCards = cards.length;

    function getItemsToShow() {
        const w = window.innerWidth;

        if (w >= 992) return 4;
        if (w >= 768) return 3;
        if (w >= 576) return 2;
        return 1;
    }

    function updateSlidePosition() {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        // cardWidth tính cả margin-right 16px
        const cardWidth = cards[0].offsetWidth + 16;
        // giới hạn currentSlide để không vượt maxSlide
        if (currentSlide > maxSlide) currentSlide = maxSlide < 0 ? 0 : maxSlide;
        const translateX = currentSlide * cardWidth;
        track.style.transform = `translateX(-${translateX}px)`;
    }

    window.nextSlideContainerGratitude = function () {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        currentSlide = currentSlide + 1;
        if (currentSlide > maxSlide) currentSlide = 0;
        updateSlidePosition();
    };

    window.prevSlideContainerGratitude = function () {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        currentSlide = currentSlide - 1;
        if (currentSlide < 0) currentSlide = maxSlide < 0 ? 0 : maxSlide;
        updateSlidePosition();
    };

    window.addEventListener('resize', updateSlidePosition);

    // Khởi tạo vị trí slide ban đầu
    updateSlidePosition();
})();




(function () {
    let currentSlide = 0;
    const track = document.getElementById('containerProductGift');
    const cards = document.querySelectorAll('.container-home-pdt-gift');
    const totalCards = cards.length;

    function getItemsToShow() {
        const w = window.innerWidth;

        if (w >= 992) return 4;
        if (w >= 768) return 3;
        if (w >= 576) return 2;
        return 1;
    }

    function updateSlidePosition() {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        // cardWidth tính cả margin-right 16px
        const cardWidth = cards[0].offsetWidth + 16;
        // giới hạn currentSlide để không vượt maxSlide
        if (currentSlide > maxSlide) currentSlide = maxSlide < 0 ? 0 : maxSlide;
        const translateX = currentSlide * cardWidth;
        track.style.transform = `translateX(-${translateX}px)`;
    }

    window.nextSlideContainerGift = function () {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        currentSlide = currentSlide + 1;
        if (currentSlide > maxSlide) currentSlide = 0;
        updateSlidePosition();
    };

    window.prevSlideContainerGift = function () {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        currentSlide = currentSlide - 1;
        if (currentSlide < 0) currentSlide = maxSlide < 0 ? 0 : maxSlide;
        updateSlidePosition();
    };

    window.addEventListener('resize', updateSlidePosition);

    // Khởi tạo vị trí slide ban đầu
    updateSlidePosition();
})();







(function () {
    let currentSlide = 0;
    const track = document.getElementById('containerProductBtn');
    const cards = document.querySelectorAll('.container-home-pdt-btn');
    const totalCards = cards.length;

    function getItemsToShow() {
        const w = window.innerWidth;

        if (w >= 992) return 4;
        if (w >= 768) return 3;
        if (w >= 576) return 2;
        return 1;
    }

    function updateSlidePosition() {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        // cardWidth tính cả margin-right 16px
        const cardWidth = cards[0].offsetWidth + 16;
        // giới hạn currentSlide để không vượt maxSlide
        if (currentSlide > maxSlide) currentSlide = maxSlide < 0 ? 0 : maxSlide;
        const translateX = currentSlide * cardWidth;
        track.style.transform = `translateX(-${translateX}px)`;
    }

    window.nextSlideContainerBtn = function () {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        currentSlide = currentSlide + 1;
        if (currentSlide > maxSlide) currentSlide = 0;
        updateSlidePosition();
    };

    window.prevSlideContainerBtn = function () {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        currentSlide = currentSlide - 1;
        if (currentSlide < 0) currentSlide = maxSlide < 0 ? 0 : maxSlide;
        updateSlidePosition();
    };

    window.addEventListener('resize', updateSlidePosition);

    // Khởi tạo vị trí slide ban đầu
    updateSlidePosition();
})();





(function () {
    let currentSlide = 0;
    const track = document.getElementById('containerProductOther');
    const cards = document.querySelectorAll('.container-home-pdt-other');
    const totalCards = cards.length;

    function getItemsToShow() {
        const w = window.innerWidth;

        if (w >= 992) return 4;
        if (w >= 768) return 3;
        if (w >= 576) return 2;
        return 1;
    }

    function updateSlidePosition() {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        // cardWidth tính cả margin-right 16px
        const cardWidth = cards[0].offsetWidth + 16;
        // giới hạn currentSlide để không vượt maxSlide
        if (currentSlide > maxSlide) currentSlide = maxSlide < 0 ? 0 : maxSlide;
        const translateX = currentSlide * cardWidth;
        track.style.transform = `translateX(-${translateX}px)`;
    }

    window.nextSlideContainerOther = function () {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        currentSlide = currentSlide + 1;
        if (currentSlide > maxSlide) currentSlide = 0;
        updateSlidePosition();
    };

    window.prevSlideContainerOther = function () {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        currentSlide = currentSlide - 1;
        if (currentSlide < 0) currentSlide = maxSlide < 0 ? 0 : maxSlide;
        updateSlidePosition();
    };

    window.addEventListener('resize', updateSlidePosition);

    // Khởi tạo vị trí slide ban đầu
    updateSlidePosition();
})();





(function () {
    let currentSlide = 0;
    const track = document.getElementById('containerProductNews');
    const cards = document.querySelectorAll('.container-home-pdt-news');
    const totalCards = cards.length;

    function getItemsToShow() {
        const w = window.innerWidth;

        if (w >= 992) return 4;
        if (w >= 768) return 3;
        if (w >= 576) return 2;
        return 1;
    }

    function updateSlidePosition() {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        // cardWidth tính cả margin-right 16px
        const cardWidth = cards[0].offsetWidth + 16;
        // giới hạn currentSlide để không vượt maxSlide
        if (currentSlide > maxSlide) currentSlide = maxSlide < 0 ? 0 : maxSlide;
        const translateX = currentSlide * cardWidth;
        track.style.transform = `translateX(-${translateX}px)`;
    }

    window.nextSlideContainerNews = function () {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        currentSlide = currentSlide + 1;
        if (currentSlide > maxSlide) currentSlide = 0;
        updateSlidePosition();
    };

    window.prevSlideContainerNews = function () {
        const itemsToShow = getItemsToShow();
        const maxSlide = totalCards - itemsToShow;
        currentSlide = currentSlide - 1;
        if (currentSlide < 0) currentSlide = maxSlide < 0 ? 0 : maxSlide;
        updateSlidePosition();
    };

    window.addEventListener('resize', updateSlidePosition);

    // Khởi tạo vị trí slide ban đầu
    updateSlidePosition();
})();


