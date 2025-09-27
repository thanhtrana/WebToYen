// ================== Carousel intro ảnh nhỏ ==================
const track1 = document.querySelector(".carousel-track");
const prevBtn1 = document.querySelector(".carousel-btn.prev");
const nextBtn1 = document.querySelector(".carousel-btn.next");
const images1 = document.querySelectorAll(".carousel-track img");

let index1 = 0;

function getVisibleSlides1() {
  const w = window.innerWidth;
  if (w <= 576) return 1;
  if (w <= 992) return 2;
  return 3;
}

function updateCarousel1() {
  const visibleSlides = getVisibleSlides1();
  const gap = 10;
  const containerWidth = document.querySelector(
    ".carousel-container"
  ).clientWidth;
  const slideWidth =
    (containerWidth - gap * (visibleSlides - 1)) / visibleSlides;

  images1.forEach((img) => (img.style.width = `${slideWidth}px`));

  track1.style.transform = `translateX(-${index1 * (slideWidth + gap)}px)`;
}

nextBtn1.addEventListener("click", () => {
  const visibleSlides = getVisibleSlides1();
  if (index1 < images1.length - visibleSlides) {
    index1++;
  } else {
    index1 = 0;
  }
  updateCarousel1();
});

prevBtn1.addEventListener("click", () => {
  const visibleSlides = getVisibleSlides1();
  if (index1 > 0) {
    index1--;
  } else {
    index1 = images1.length - visibleSlides;
  }
  updateCarousel1();
});

window.addEventListener("resize", () => {
  const visibleSlides = getVisibleSlides1();
  if (index1 > images1.length - visibleSlides)
    index1 = images1.length - visibleSlides;
  updateCarousel1();
});

updateCarousel1();

// ================== Carousel background ảnh lớn ==================
(function () {
  const track = document.querySelector(".bg-track");
  const container = document.querySelector(".bg-img");
  const prevBtn = document.querySelector(".bg-img-btn.prev");
  const nextBtn = document.querySelector(".bg-img-btn.next");

  const originalSlides = Array.from(track.children);
  let slides = [];
  let index = 0;
  let slideWidth = 0;
  let visible = 3;
  let autoTimer;

  function getVisible() {
    const w = window.innerWidth;
    if (w < 768) return 1;
    if (w < 1200) return 2;
    return 3;
  }

  function buildSlides() {
    visible = getVisible();
    track.innerHTML = "";

    // thêm clone cuối -> đầu
    for (
      let i = originalSlides.length - visible;
      i < originalSlides.length;
      i++
    ) {
      const clone = originalSlides[i].cloneNode(true);
      clone.classList.add("clone");
      track.appendChild(clone);
    }

    // thêm originals
    originalSlides.forEach((s) => track.appendChild(s.cloneNode(true)));

    // thêm clone đầu -> cuối
    for (let i = 0; i < visible; i++) {
      const clone = originalSlides[i].cloneNode(true);
      clone.classList.add("clone");
      track.appendChild(clone);
    }

    slides = Array.from(track.children);
    index = visible; // bắt đầu ngay tại slide đầu tiên thật
    setSizes();
    jumpTo(index);
  }

  function setSizes() {
    slideWidth = container.clientWidth / visible;
    slides.forEach((s) => {
      s.style.flex = `0 0 ${slideWidth}px`;
    });
  }

  function jumpTo(i) {
    track.style.transition = "none";
    track.style.transform = `translateX(-${i * slideWidth}px)`;
    requestAnimationFrame(
      () => (track.style.transition = "transform 0.6s ease")
    );
  }

  function moveTo(i) {
    track.style.transform = `translateX(-${i * slideWidth}px)`;
  }

  function nextSlide() {
    index++;
    moveTo(index);
  }

  function prevSlide() {
    index--;
    moveTo(index);
  }

  track.addEventListener("transitionend", () => {
    if (index >= slides.length - visible) {
      index = visible;
      jumpTo(index);
    }
    if (index < visible) {
      index = slides.length - visible * 2;
      jumpTo(index);
    }
  });

  // btn
  nextBtn.addEventListener("click", nextSlide);
  prevBtn.addEventListener("click", prevSlide);

  // auto
  function startAuto() {
    autoTimer = setInterval(nextSlide, 3000);
  }
  function stopAuto() {
    clearInterval(autoTimer);
  }
  container.addEventListener("mouseenter", stopAuto);
  container.addEventListener("mouseleave", startAuto);

  window.addEventListener("resize", () => {
    const newVisible = getVisible();
    if (newVisible !== visible) {
      buildSlides();
    } else {
      setSizes();
      jumpTo(index);
    }
  });

  // init
  buildSlides();
  startAuto();
})();

// section 5
// ================== Carousel background ảnh lớn ==================

const track = document.querySelector(".review-track");
const items = Array.from(track.children);
const nextBtn = document.querySelector(".review-img-btn.next");
const prevBtn = document.querySelector(".review-img-btn.prev");

let index = 0;
const visibleCount = 3;
const totalItems = items.length;

// clone để chạy vòng tròn
for (let i = 0; i < visibleCount; i++) {
  const cloneFirst = items[i].cloneNode(true);
  cloneFirst.classList.add("clone");
  track.appendChild(cloneFirst);
}

function moveCarousel() {
  const itemWidth = items[0].offsetWidth + 20; // width + margin
  track.style.transform = `translateX(${-index * itemWidth}px)`;
}

function next() {
  index++;
  moveCarousel();
  if (index >= totalItems) {
    setTimeout(() => {
      track.style.transition = "none";
      index = 0;
      moveCarousel();
      setTimeout(() => {
        track.style.transition = "transform 0.5s linear";
      }, 50);
    }, 500);
  }
}

function prev() {
  index--;
  if (index < 0) {
    index = totalItems - 1;
    track.style.transition = "none";
    moveCarousel();
    setTimeout(() => {
      track.style.transition = "transform 0.5s linear";
    }, 50);
  } else {
    moveCarousel();
  }
}

nextBtn.addEventListener("click", next);
prevBtn.addEventListener("click", prev);

// tự động chạy
setInterval(next, 3000);
