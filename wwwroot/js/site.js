(() => {
    const root = document.documentElement;
    const themeToggle = document.getElementById('theme-toggle');
    const menuToggle = document.getElementById('menu-toggle');
    const nav = document.getElementById('site-nav');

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

    // Mobile menu
    if (menuToggle && nav) {
        const closeMenu = () => {
            menuToggle.setAttribute('aria-expanded', 'false');
            nav.classList.remove('is-open');
        };

        menuToggle.addEventListener('click', (event) => {
            event.stopPropagation();
            const expanded = menuToggle.getAttribute('aria-expanded') === 'true';
            menuToggle.setAttribute('aria-expanded', String(!expanded));
            nav.classList.toggle('is-open', !expanded);
        });

        nav.querySelectorAll('a').forEach((link) => {
            link.addEventListener('click', closeMenu);
        });

        document.addEventListener('click', (event) => {
            if (!nav.classList.contains('is-open')) return;
            if (!nav.contains(event.target) && !menuToggle.contains(event.target)) {
                closeMenu();
            }
        });

        document.addEventListener('keydown', (event) => {
            if (event.key === 'Escape' && nav.classList.contains('is-open')) {
                closeMenu();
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

    // Subtle active nav highlight on scroll
    const navLinks = Array.from(document.querySelectorAll('.site-nav a[href^="#"]'));
    const sections = navLinks
        .map((link) => document.querySelector(link.getAttribute('href')))
        .filter(Boolean);

    if (sections.length > 0 && 'IntersectionObserver' in window) {
        const observer = new IntersectionObserver(
            (entries) => {
                entries.forEach((entry) => {
                    if (!entry.isIntersecting) return;
                    const id = `#${entry.target.id}`;
                    navLinks.forEach((link) => {
                        link.classList.toggle('is-active', link.getAttribute('href') === id);
                    });
                });
            },
            { rootMargin: '-30% 0px -55% 0px', threshold: 0.01 }
        );

        sections.forEach((section) => observer.observe(section));
    }

    // Scroll to contact form when server-side validation fails
    const formCard = document.querySelector('.contact-form-card[data-has-errors="true"]');
    if (formCard) {
        formCard.scrollIntoView({ behavior: 'smooth', block: 'center' });
    }
})();
