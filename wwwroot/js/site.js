(() => {
    const root = document.documentElement;
    const themeToggle = document.getElementById('theme-toggle');
    const menuToggle = document.getElementById('menu-toggle');
    const drawerClose = document.getElementById('drawer-close');
    const drawer = document.getElementById('mobile-drawer');
    const backdrop = document.getElementById('nav-backdrop');
    const progressBar = document.getElementById('scroll-progress-bar');
    const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)');

    // Theme switcher
    if (themeToggle) {
        themeToggle.addEventListener('click', () => {
            const isDark = root.getAttribute('data-theme') === 'dark';
            const nextTheme = isDark ? 'light' : 'dark';
            if (nextTheme === 'dark') {
                root.setAttribute('data-theme', 'dark');
            } else {
                root.removeAttribute('data-theme');
            }
            try {
                localStorage.setItem('theme', nextTheme);
            } catch {
                // Ignore storage restrictions
            }
        });
    }

    // Mobile left side drawer
    const isDrawerOpen = () => Boolean(drawer && drawer.classList.contains('is-open'));

    const openDrawer = () => {
        if (!drawer || !menuToggle) return;
        drawer.classList.add('is-open');
        drawer.setAttribute('aria-hidden', 'false');
        if (backdrop) backdrop.classList.add('is-open');
        document.body.classList.add('drawer-open');
        menuToggle.setAttribute('aria-expanded', 'true');
    };

    const closeDrawer = () => {
        if (!drawer || !menuToggle) return;
        drawer.classList.remove('is-open');
        drawer.setAttribute('aria-hidden', 'true');
        if (backdrop) backdrop.classList.remove('is-open');
        document.body.classList.remove('drawer-open');
        menuToggle.setAttribute('aria-expanded', 'false');
    };

    if (menuToggle && drawer) {
        menuToggle.addEventListener('click', (event) => {
            event.stopPropagation();
            if (isDrawerOpen()) {
                closeDrawer();
            } else {
                openDrawer();
            }
        });

        if (drawerClose) {
            drawerClose.addEventListener('click', closeDrawer);
        }

        if (backdrop) {
            backdrop.addEventListener('click', closeDrawer);
        }

        drawer.querySelectorAll('a').forEach((link) => {
            link.addEventListener('click', closeDrawer);
        });

        document.addEventListener('keydown', (event) => {
            if (event.key === 'Escape' && isDrawerOpen()) {
                closeDrawer();
            }
        });

        window.addEventListener('resize', () => {
            if (window.innerWidth > 768 && isDrawerOpen()) {
                closeDrawer();
            }
        });
    }

    // Copy email button
    document.querySelectorAll('.copy-btn').forEach((button) => {
        button.addEventListener('click', async () => {
            const value = button.getAttribute('data-copy');
            if (!value) return;

            const originalText = button.textContent;
            try {
                await navigator.clipboard.writeText(value);
                button.textContent = 'Copiado';
                setTimeout(() => {
                    button.textContent = originalText;
                }, 1800);
            } catch {
                window.location.href = `mailto:${value}`;
            }
        });
    });

    // Reveal on enter (scroll nativo; o snap fica a cargo do CSS)
    const revealItems = document.querySelectorAll('.reveal');
    if ('IntersectionObserver' in window && !reducedMotion.matches) {
        const revealObserver = new IntersectionObserver(
            (entries) => {
                entries.forEach((entry) => {
                    if (entry.isIntersecting) {
                        entry.target.classList.add('is-visible');
                        revealObserver.unobserve(entry.target);
                    }
                });
            },
            { rootMargin: '0px 0px -8% 0px', threshold: 0.12 }
        );
        revealItems.forEach((item) => revealObserver.observe(item));
    } else {
        revealItems.forEach((item) => item.classList.add('is-visible'));
    }

    // Active section (header nav, drawer and side rail) + scroll progress
    const sections = Array.from(document.querySelectorAll('main section[id]'));
    const navLinks = Array.from(document.querySelectorAll('.desktop-nav a, .drawer-nav a, .section-rail a'));

    const setActive = (id) => {
        navLinks.forEach((link) => {
            const isActive = link.getAttribute('href') === `#${id}`;
            link.classList.toggle('is-active', isActive);
            if (isActive) {
                link.setAttribute('aria-current', 'true');
            } else {
                link.removeAttribute('aria-current');
            }
        });
    };

    const update = () => {
        const marker = window.innerHeight * 0.35;
        let current = sections[0];
        for (const section of sections) {
            if (section.getBoundingClientRect().top <= marker) {
                current = section;
            }
        }
        const atBottom = window.innerHeight + window.scrollY >= document.documentElement.scrollHeight - 2;
        if (atBottom && sections.length) {
            current = sections[sections.length - 1];
        }
        if (current) setActive(current.id);

        if (progressBar) {
            const max = document.documentElement.scrollHeight - window.innerHeight;
            const ratio = max > 0 ? Math.min(1, Math.max(0, window.scrollY / max)) : 0;
            progressBar.style.transform = `scaleX(${ratio})`;
        }
    };

    let ticking = false;
    const onScroll = () => {
        if (ticking) return;
        ticking = true;
        requestAnimationFrame(() => {
            update();
            ticking = false;
        });
    };

    window.addEventListener('scroll', onScroll, { passive: true });
    window.addEventListener('resize', onScroll, { passive: true });
    update();

    // Posição inicial, aplicada após o load (depois do scroll nativo para o fragmento da URL):
    // 1) erro de validação no formulário: centraliza o formulário;
    // 2) URL com âncora (ex.: redirect para #contato): reposiciona, pois o scroll-snap pode devolver a página ao topo.
    const formCard = document.querySelector('.contact-form-card[data-has-errors="true"]');
    if (formCard) {
        formCard.classList.add('is-visible');
    }

    window.addEventListener('load', () => {
        requestAnimationFrame(() => {
            if (formCard) {
                formCard.scrollIntoView({ behavior: 'auto', block: 'center' });
                return;
            }

            if (!location.hash || location.hash.length < 2) return;
            const target = document.getElementById(decodeURIComponent(location.hash.slice(1)));
            if (!target) return;
            const headerHeight = document.querySelector('.site-header')?.offsetHeight ?? 0;
            if (Math.abs(target.getBoundingClientRect().top - headerHeight) > 4) {
                target.scrollIntoView({ behavior: 'auto', block: 'start' });
            }
        });
    });
})();
