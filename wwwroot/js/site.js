(() => {
    const root = document.documentElement;
    const header = document.querySelector('.site-header');
    const themeToggle = document.getElementById('theme-toggle');
    const menuToggle = document.getElementById('menu-toggle');
    const drawerClose = document.getElementById('drawer-close');
    const drawer = document.getElementById('mobile-drawer');
    const backdrop = document.getElementById('nav-backdrop');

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

    // Step-based section navigation (1 wheel gesture = 1 step on desktop)
    const stepSections = Array.from(document.querySelectorAll('.step-section'));
    const allNavLinks = Array.from(document.querySelectorAll('.desktop-nav a[href^="#"], .drawer-nav a[href^="#"]'));
    const getHeaderHeight = () => (header ? header.offsetHeight : 68);

    const getStepTargetTop = (index) => {
        if (index <= 0) return 0;
        return Math.max(0, Math.round(stepSections[index].offsetTop - getHeaderHeight()));
    };

    const setActiveNav = (sectionId) => {
        allNavLinks.forEach((link) => {
            link.classList.toggle('is-active', link.getAttribute('href') === `#${sectionId}`);
        });
    };

    const getCurrentStepIndex = () => {
        if (stepSections.length === 0) return -1;
        const currentY = window.scrollY;
        let closestIndex = 0;
        let closestDist = Infinity;

        for (let i = 0; i < stepSections.length; i++) {
            const dist = Math.abs(getStepTargetTop(i) - currentY);
            if (dist < closestDist) {
                closestDist = dist;
                closestIndex = i;
            }
        }
        return closestIndex;
    };

    let isStepping = false;
    let stepUnlockTimer = null;

    const scrollToStep = (index) => {
        if (index < 0 || index >= stepSections.length) return;
        const target = stepSections[index];
        const top = getStepTargetTop(index);

        isStepping = true;
        if (stepUnlockTimer) clearTimeout(stepUnlockTimer);

        setActiveNav(target.id);
        window.scrollTo({ top, behavior: 'smooth' });

        stepUnlockTimer = setTimeout(() => {
            isStepping = false;
        }, 680);
    };

    const desktopWheelQuery = window.matchMedia('(min-width: 961px) and (pointer: fine)');
    const reducedMotionQuery = window.matchMedia('(prefers-reduced-motion: reduce)');

    const canScrollInsideTarget = (target, deltaY) => {
        if (!(target instanceof Element)) return false;
        const scrollable = target.closest('textarea, [data-allow-scroll]');
        if (!scrollable) return false;
        if (deltaY > 0) {
            return scrollable.scrollTop + scrollable.clientHeight < scrollable.scrollHeight - 1;
        }
        return scrollable.scrollTop > 0;
    };

    window.addEventListener(
        'wheel',
        (event) => {
            if (!desktopWheelQuery.matches || reducedMotionQuery.matches) return;
            if (stepSections.length < 2 || isDrawerOpen() || event.ctrlKey) return;
            if (Math.abs(event.deltaY) <= Math.abs(event.deltaX) || Math.abs(event.deltaY) < 8) return;
            if (canScrollInsideTarget(event.target, event.deltaY)) return;

            if (isStepping) {
                event.preventDefault();
                return;
            }

            const currentIndex = getCurrentStepIndex();
            if (currentIndex < 0) return;

            const currentSection = stepSections[currentIndex];
            const rect = currentSection.getBoundingClientRect();
            const headerH = getHeaderHeight();
            const availableH = window.innerHeight - headerH;
            const direction = event.deltaY > 0 ? 1 : -1;

            // Only allow internal scrolling when a section genuinely overflows the viewport significantly
            const overflowsViewport = rect.height > availableH + 140;
            if (overflowsViewport) {
                if (direction > 0 && rect.bottom > window.innerHeight + 60) {
                    return;
                }
                if (direction < 0 && rect.top < headerH - 60) {
                    return;
                }
            }

            const nextIndex = currentIndex + direction;
            if (nextIndex < 0) return;

            // Allow scrolling naturally into footer at the end of the last section
            if (nextIndex >= stepSections.length) {
                return;
            }

            event.preventDefault();
            scrollToStep(nextIndex);
        },
        { passive: false }
    );

    // Smooth aligned anchor navigation for internal section links
    document.querySelectorAll('a[href^="#"]').forEach((anchor) => {
        anchor.addEventListener('click', (event) => {
            const hash = anchor.getAttribute('href');
            if (!hash || hash === '#') return;
            const targetIdx = stepSections.findIndex((section) => `#${section.id}` === hash);
            if (targetIdx === -1) return;

            event.preventDefault();
            scrollToStep(targetIdx);
            if (history.replaceState) {
                history.replaceState(null, '', hash);
            }
        });
    });

    // Keyboard PageDown / PageUp support on desktop
    document.addEventListener('keydown', (event) => {
        if (!desktopWheelQuery.matches || isDrawerOpen()) return;
        const tag = event.target instanceof Element ? event.target.tagName : '';
        if (tag === 'INPUT' || tag === 'TEXTAREA' || tag === 'SELECT') return;

        if (event.key === 'PageDown' || event.key === 'PageUp') {
            const currentIndex = getCurrentStepIndex();
            const nextIndex = currentIndex + (event.key === 'PageDown' ? 1 : -1);
            if (nextIndex >= 0 && nextIndex < stepSections.length) {
                event.preventDefault();
                if (!isStepping) scrollToStep(nextIndex);
            }
        }
    });

    // Keep active nav link synced during manual / mobile scroll
    let scrollTick = false;
    window.addEventListener(
        'scroll',
        () => {
            if (scrollTick) return;
            scrollTick = true;
            requestAnimationFrame(() => {
                const idx = getCurrentStepIndex();
                if (idx >= 0 && stepSections[idx]) {
                    setActiveNav(stepSections[idx].id);
                }
                scrollTick = false;
            });
        },
        { passive: true }
    );

    // Initial active nav sync
    const initialIdx = getCurrentStepIndex();
    if (initialIdx >= 0 && stepSections[initialIdx]) {
        setActiveNav(stepSections[initialIdx].id);
    }

    // Scroll to contact form when server-side validation fails
    const formCard = document.querySelector('.contact-form-card[data-has-errors="true"]');
    if (formCard) {
        formCard.scrollIntoView({ behavior: 'smooth', block: 'center' });
    }
})();
