/* Portfolio (Blazor WASM): small JS helpers called from MainLayout via JS interop.
   Blazor owns the DOM, so we only touch static attributes/classes (reveal hooks, navbar state). */
window.portfolio = (function () {
    var reduceMotion = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    var io = null;
    var particlesStarted = false;

    function finish(el) {
        var delay = parseFloat(getComputedStyle(el).getPropertyValue('--d')) || 0;
        setTimeout(function () { el.removeAttribute('data-reveal'); el.classList.remove('in'); }, (delay + 0.7) * 1000);
    }

    function getObserver() {
        if (io || !('IntersectionObserver' in window)) return io;
        io = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (!entry.isIntersecting) return;
                var el = entry.target;
                el.classList.add('in');
                io.unobserve(el);
                finish(el);
            });
        }, { threshold: 0.1, rootMargin: '0px 0px -40px 0px' });
        return io;
    }

    function startParticles() {
        if (particlesStarted || reduceMotion || !window.tsParticles) return;
        particlesStarted = true;
        window.tsParticles.load({
            id: 'tsparticles',
            options: {
                background: { color: { value: 'transparent' } },
                fpsLimit: 120,
                interactivity: {
                    events: { onClick: { enable: true, mode: 'push' }, onHover: { enable: true, mode: 'repulse' }, resize: { enable: true } },
                    modes: { push: { quantity: 4 }, repulse: { distance: 200, duration: 0.4 } }
                },
                particles: {
                    color: { value: ['#9b87f5', '#14b8a6', '#f59e0b', '#ef4444'] },
                    links: { color: '#9b87f5', distance: 150, enable: true, opacity: 0.3, width: 1 },
                    move: { direction: 'none', enable: true, outModes: { default: 'bounce' }, random: false, speed: 2, straight: false },
                    number: { density: { enable: true }, value: 80 },
                    opacity: { value: 0.5 },
                    shape: { type: 'circle' },
                    size: { value: { min: 1, max: 5 } }
                },
                detectRetina: true
            }
        });
    }

    function refresh() {
        var els = document.querySelectorAll('[data-reveal]:not([data-watched])');
        var obs = getObserver();
        els.forEach(function (el) {
            el.setAttribute('data-watched', '1');
            if (!obs || reduceMotion) { el.classList.add('in'); } else { obs.observe(el); }
        });
    }

    // Blazor re-renders single components (filters, tabs) without re-rendering the layout,
    // so watch the DOM and reveal any newly added [data-reveal] element.
    var pending = false;
    function watchDom() {
        new MutationObserver(function () {
            if (pending) return;
            pending = true;
            requestAnimationFrame(function () { pending = false; refresh(); });
        }).observe(document.getElementById('app') || document.body, { childList: true, subtree: true });
    }

    return {
        initChrome: function () {
            watchDom();
            refresh();
            var navbar = document.getElementById('navbar');
            var top = document.getElementById('scroll-top');
            function onScroll() {
                if (navbar) navbar.classList.toggle('scrolled', window.scrollY > 10);
                if (top) top.classList.toggle('visible', window.scrollY > 300);
            }
            window.addEventListener('scroll', onScroll, { passive: true });
            onScroll();
            if (top) top.addEventListener('click', function () { window.scrollTo({ top: 0, behavior: 'smooth' }); });
            startParticles();
        },

        refresh: refresh,

        scrollTop: function () { window.scrollTo(0, 0); },

        openMail: function (url) { window.location.href = url; }
    };
})();
