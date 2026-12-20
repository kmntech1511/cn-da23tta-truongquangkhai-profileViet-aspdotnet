(() => {
    const carousel = document.querySelector('[data-hero-carousel]');
    if (!carousel) {
        return;
    }

    const slides = [...carousel.querySelectorAll('[data-hero-slide]')];
    const dots = [...carousel.querySelectorAll('[data-hero-dot]')];
    const announcement = carousel.querySelector('[data-hero-announcement]');
    const motion = window.matchMedia('(prefers-reduced-motion: reduce)');
    const duration = 7000;
    let index = 0;
    let timer;
    let startedAt = 0;
    let remaining = duration;
    let hovered = false;
    let focused = false;
    let visible = true;

    const animations = slides.map((slide) => {
        const animation = slide.querySelector('img').animate(
            [{ transform: 'scale(1.08)' }, { transform: 'scale(1)' }],
            { duration, fill: 'both', easing: 'linear' }
        );
        animation.pause();
        animation.currentTime = motion.matches ? duration : 0;
        return animation;
    });

    function updatePlayback() {
        clearTimeout(timer);
        if (startedAt) {
            remaining = Math.max(0, remaining - (performance.now() - startedAt));
            startedAt = 0;
        }

        animations[index].pause();
        if (!motion.matches && !hovered && !focused && !document.hidden && visible) {
            startedAt = performance.now();
            timer = setTimeout(() => showSlide(index + 1), remaining);
            animations[index].play();
        }
    }

    function showSlide(nextIndex, announce = false) {
        clearTimeout(timer);
        animations[index].pause();
        slides[index].classList.remove('is-active');
        slides[index].setAttribute('aria-hidden', 'true');
        slides[index].inert = true;
        dots[index].setAttribute('aria-current', 'false');

        index = (nextIndex + slides.length) % slides.length;
        slides[index].classList.add('is-active');
        slides[index].removeAttribute('aria-hidden');
        slides[index].inert = false;
        dots[index].setAttribute('aria-current', 'true');
        animations[index].currentTime = motion.matches ? duration : 0;
        remaining = duration;
        startedAt = 0;
        if (announce) {
            announcement.textContent = 'Banner ' + (index + 1) + ' / ' + slides.length;
        }
        updatePlayback();
    }

    dots.forEach((dot, slideIndex) => {
        dot.addEventListener('click', () => showSlide(slideIndex, true));
    });
    carousel.querySelector('[data-hero-previous]').addEventListener('click', () => showSlide(index - 1, true));
    carousel.querySelector('[data-hero-next]').addEventListener('click', () => showSlide(index + 1, true));
    carousel.addEventListener('pointerenter', (event) => {
        if (event.pointerType === 'mouse') {
            hovered = true;
            updatePlayback();
        }
    });
    carousel.addEventListener('pointerleave', (event) => {
        if (event.pointerType === 'mouse') {
            hovered = false;
            updatePlayback();
        }
    });
    carousel.addEventListener('focusin', () => {
        focused = true;
        updatePlayback();
    });
    carousel.addEventListener('focusout', (event) => {
        focused = carousel.contains(event.relatedTarget);
        updatePlayback();
    });
    document.addEventListener('visibilitychange', updatePlayback);
    motion.addEventListener('change', () => {
        animations[index].currentTime = motion.matches ? duration : duration - remaining;
        updatePlayback();
    });

    if ('IntersectionObserver' in window) {
        const observer = new IntersectionObserver(([entry]) => {
            visible = entry.isIntersecting;
            updatePlayback();
        });
        observer.observe(carousel);
    }

    carousel.querySelector('.hero-controls').hidden = false;
    updatePlayback();
})();
