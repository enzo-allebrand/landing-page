(() => {
    const root = document.documentElement;
    const reduceMotion = window.matchMedia('(prefers-reduced-motion: reduce)');

    /* ---------- Dados dos projetos (gerados pelo servidor em PortfolioData.cs) ---------- */
    let projectsData = {};
    const dataEl = document.getElementById('portfolio-projects-data');
    if (dataEl && dataEl.textContent) {
        try {
            projectsData = JSON.parse(dataEl.textContent);
        } catch {
            projectsData = {};
        }
    }

    /* ---------- Tema ---------- */
    const themeBtn = document.getElementById('theme-toggle');
    const syncThemeLabel = () => {
        if (!themeBtn) return;
        const dark = root.getAttribute('data-theme') === 'dark';
        themeBtn.setAttribute('aria-label', dark ? 'Usar tema claro' : 'Usar tema escuro');
        themeBtn.title = dark ? 'Usar tema claro' : 'Usar tema escuro';
    };
    if (themeBtn) {
        themeBtn.addEventListener('click', () => {
            const dark = root.getAttribute('data-theme') === 'dark';
            if (dark) root.removeAttribute('data-theme');
            else root.setAttribute('data-theme', 'dark');
            try {
                localStorage.setItem('theme', dark ? 'light' : 'dark');
            } catch {
                // Ignore storage restrictions
            }
            syncThemeLabel();
        });
        syncThemeLabel();
    }

    /* ---------- Cursor Spotlight Azul ---------- */
    if (!reduceMotion.matches && window.matchMedia('(pointer: fine)').matches) {
        document.querySelectorAll('.bento-card.has-glow').forEach((card) => {
            card.addEventListener('pointermove', (e) => {
                const r = card.getBoundingClientRect();
                card.style.setProperty('--mx', `${e.clientX - r.left}px`);
                card.style.setProperty('--my', `${e.clientY - r.top}px`);
            });
        });
    }

    /* ---------- Norte: Comparador Claro/Escuro & Switcher ---------- */
    const norteRange = document.getElementById('norte-range');
    const norteClip = document.getElementById('norte-clip');
    const norteDivider = document.getElementById('norte-divider');
    if (norteRange && norteClip && norteDivider) {
        norteRange.addEventListener('input', () => {
            const val = norteRange.value;
            norteClip.style.clipPath = `inset(0 0 0 ${val}%)`;
            norteDivider.style.left = `${val}%`;
        });
    }

    const norteStage = document.getElementById('norte-stage');
    if (norteStage) {
        document.querySelectorAll('[data-norte-view]').forEach((btn) => {
            btn.addEventListener('click', () => {
                const view = btn.getAttribute('data-norte-view');
                document.querySelectorAll('[data-norte-view]').forEach((b) => {
                    b.setAttribute('aria-pressed', b === btn ? 'true' : 'false');
                });
                norteStage.querySelectorAll('[data-view]').forEach((el) => {
                    el.classList.toggle('is-active', el.getAttribute('data-view') === view);
                });
            });
        });
    }

    /* ---------- Switcher CREPOP & BarberShop ---------- */
    document.querySelectorAll('[data-pair-btn]').forEach((btn) => {
        btn.addEventListener('click', () => {
            const key = btn.getAttribute('data-pair-btn');
            const idx = btn.getAttribute('data-index');
            document.querySelectorAll(`[data-pair-btn="${key}"]`).forEach((b) => {
                b.setAttribute('aria-pressed', b === btn ? 'true' : 'false');
            });
            const stage = document.querySelector(`[data-pair-stage="${key}"]`);
            if (!stage) return;
            stage.querySelectorAll('.stage-img').forEach((img) => {
                img.classList.toggle('is-active', img.getAttribute('data-shot') === idx);
            });
        });
    });

    /* ---------- Mobile Sticky CTA (declarado antes para drawer/modal usarem) ---------- */
    const mobileCta = document.getElementById('mobile-cta');
    const heroEl = document.getElementById('topo');
    const contactEl = document.getElementById('contato');
    const drawer = document.getElementById('mobile-drawer');
    const dialog = document.getElementById('project-dialog');

    const updateMobileCta = () => {
        if (!mobileCta || !heroEl || !contactEl) return;
        const show =
            heroEl.getBoundingClientRect().bottom < 80 &&
            contactEl.getBoundingClientRect().top > window.innerHeight * 0.85 &&
            !(drawer && drawer.classList.contains('is-open')) &&
            !(dialog && dialog.open);
        mobileCta.classList.toggle('is-visible', show);
    };

    /* ---------- Modal Galeria ---------- */
    if (dialog) {
        const pd = {
            kind: document.getElementById('pd-kind'),
            title: document.getElementById('pd-title'),
            desc: document.getElementById('pd-desc'),
            highlights: document.getElementById('pd-highlights'),
            stack: document.getElementById('pd-stack'),
            domain: document.getElementById('pd-domain'),
            link: document.getElementById('pd-link'),
            stage: document.getElementById('pd-stage'),
            img: document.getElementById('pd-img'),
            caption: document.getElementById('pd-caption'),
            count: document.getElementById('pd-count'),
            thumbs: document.getElementById('pd-thumbs'),
            prev: document.getElementById('pd-prev'),
            next: document.getElementById('pd-next')
        };

        let modalState = { key: null, idx: 0, trigger: null };

        const renderModalShot = () => {
            const p = projectsData[modalState.key];
            if (!p || !p.shots || !p.shots.length) return;
            const s = p.shots[modalState.idx];
            pd.stage.classList.toggle('is-portrait', Boolean(s.portrait));
            pd.img.src = s.src;
            pd.img.alt = s.alt;
            pd.caption.textContent = s.label;
            pd.count.textContent = `${modalState.idx + 1} de ${p.shots.length}`;
            pd.thumbs.querySelectorAll('button').forEach((b, i) => {
                b.setAttribute('aria-pressed', i === modalState.idx ? 'true' : 'false');
            });
        };

        const openModal = (key, trigger) => {
            const p = projectsData[key];
            if (!p) return;
            modalState = { key, idx: 0, trigger };
            pd.kind.textContent = p.kind;
            pd.title.textContent = p.title;
            pd.desc.textContent = p.desc;
            pd.domain.textContent = p.domain;
            pd.link.href = p.url;

            pd.highlights.textContent = '';
            (p.highlights || []).forEach((h) => {
                const li = document.createElement('li');
                li.textContent = h;
                pd.highlights.appendChild(li);
            });

            pd.stack.textContent = '';
            (p.stack || []).forEach((t) => {
                const li = document.createElement('li');
                li.className = 'tag';
                li.textContent = t;
                pd.stack.appendChild(li);
            });

            pd.thumbs.textContent = '';
            (p.shots || []).forEach((s, i) => {
                const b = document.createElement('button');
                b.type = 'button';
                b.className = 'dialog-thumb';
                b.textContent = s.label;
                b.addEventListener('click', () => {
                    modalState.idx = i;
                    renderModalShot();
                });
                pd.thumbs.appendChild(b);
            });

            renderModalShot();
            dialog.showModal();
            root.classList.add('is-locked');
            updateMobileCta();
        };

        const closeBtn = document.getElementById('pd-close');
        if (closeBtn) closeBtn.addEventListener('click', () => dialog.close());

        dialog.addEventListener('click', (e) => {
            if (e.target === dialog) dialog.close();
        });

        dialog.addEventListener('close', () => {
            root.classList.remove('is-locked');
            updateMobileCta();
            if (modalState.trigger) modalState.trigger.focus();
        });

        dialog.addEventListener('keydown', (e) => {
            if (!modalState.key || !projectsData[modalState.key]) return;
            const len = projectsData[modalState.key].shots.length;
            if (e.key === 'ArrowRight') {
                modalState.idx = (modalState.idx + 1) % len;
                renderModalShot();
            } else if (e.key === 'ArrowLeft') {
                modalState.idx = (modalState.idx - 1 + len) % len;
                renderModalShot();
            }
        });

        if (pd.prev) {
            pd.prev.addEventListener('click', () => {
                const len = projectsData[modalState.key].shots.length;
                modalState.idx = (modalState.idx - 1 + len) % len;
                renderModalShot();
            });
        }
        if (pd.next) {
            pd.next.addEventListener('click', () => {
                const len = projectsData[modalState.key].shots.length;
                modalState.idx = (modalState.idx + 1) % len;
                renderModalShot();
            });
        }

        document.querySelectorAll('.open-modal-btn').forEach((btn) => {
            btn.addEventListener('click', () => {
                openModal(btn.getAttribute('data-project'), btn);
            });
        });
    }

    /* ---------- Drawer Mobile ---------- */
    const backdrop = document.getElementById('nav-backdrop');
    const menuBtn = document.getElementById('menu-toggle');
    const drawerClose = document.getElementById('drawer-close');

    if (drawer && menuBtn && backdrop) {
        const openDrawer = () => {
            drawer.removeAttribute('inert');
            drawer.classList.add('is-open');
            backdrop.classList.add('is-open');
            menuBtn.setAttribute('aria-expanded', 'true');
            root.classList.add('is-locked');
            updateMobileCta();
            setTimeout(() => {
                const firstLink = drawer.querySelector('.drawer-nav a');
                if (firstLink) firstLink.focus();
            }, 30);
        };

        const closeDrawer = (returnFocus) => {
            if (!drawer.classList.contains('is-open')) return;
            drawer.classList.remove('is-open');
            backdrop.classList.remove('is-open');
            drawer.setAttribute('inert', '');
            menuBtn.setAttribute('aria-expanded', 'false');
            root.classList.remove('is-locked');
            updateMobileCta();
            if (returnFocus) menuBtn.focus();
        };

        menuBtn.addEventListener('click', openDrawer);
        if (drawerClose) drawerClose.addEventListener('click', () => closeDrawer(true));
        backdrop.addEventListener('click', () => closeDrawer(true));

        drawer.addEventListener('keydown', (e) => {
            if (e.key === 'Escape') {
                closeDrawer(true);
                return;
            }
            if (e.key === 'Tab') {
                const items = drawer.querySelectorAll('a[href], button:not([disabled])');
                if (!items.length) return;
                const first = items[0];
                const last = items[items.length - 1];
                if (e.shiftKey && document.activeElement === first) {
                    e.preventDefault();
                    last.focus();
                } else if (!e.shiftKey && document.activeElement === last) {
                    e.preventDefault();
                    first.focus();
                }
            }
        });

        drawer.querySelectorAll('a[href^="#"]').forEach((a) => {
            a.addEventListener('click', () => closeDrawer(false));
        });

        window.addEventListener('resize', () => {
            if (window.innerWidth > 820 && drawer.classList.contains('is-open')) {
                closeDrawer(false);
            }
        });
    }

    /* ---------- Nav Sliding Pill + Scroll Spy + Progress ---------- */
    const nav = document.getElementById('desktop-nav');
    const navPill = document.getElementById('nav-pill');
    const allNavLinks = Array.from(document.querySelectorAll('.desktop-nav a, .drawer-nav a'));
    const sections = Array.from(document.querySelectorAll('main > section[id]'));
    const progressBar = document.getElementById('scroll-progress');
    let currentId = null;

    const moveNavPill = (link) => {
        if (!navPill) return;
        if (!link || window.innerWidth <= 820) {
            navPill.style.opacity = '0';
            return;
        }
        navPill.style.opacity = '1';
        navPill.style.width = `${link.offsetWidth}px`;
        navPill.style.transform = `translateX(${link.offsetLeft}px)`;
    };

    const updateScroll = () => {
        if (sections.length) {
            const line = window.innerHeight * 0.34;
            let active = sections[0].id;
            for (let i = 0; i < sections.length; i++) {
                if (sections[i].getBoundingClientRect().top <= line) {
                    active = sections[i].id;
                }
            }
            if (window.innerHeight + window.scrollY >= document.documentElement.scrollHeight - 4) {
                active = sections[sections.length - 1].id;
            }

            if (active !== currentId) {
                currentId = active;
                let activeDesktop = null;
                allNavLinks.forEach((a) => {
                    if (a.getAttribute('href') === `#${active}`) {
                        a.setAttribute('aria-current', 'location');
                        if (nav && a.parentElement === nav) activeDesktop = a;
                    } else {
                        a.removeAttribute('aria-current');
                    }
                });
                moveNavPill(activeDesktop);
            }
        }

        if (progressBar) {
            const max = document.documentElement.scrollHeight - window.innerHeight;
            const ratio = max > 0 ? Math.min(1, Math.max(0, window.scrollY / max)) : 0;
            progressBar.style.transform = `scaleX(${ratio})`;
        }

        updateMobileCta();
    };

    let ticking = false;
    const onScroll = () => {
        if (ticking) return;
        ticking = true;
        requestAnimationFrame(() => {
            updateScroll();
            ticking = false;
        });
    };

    window.addEventListener('scroll', onScroll, { passive: true });
    window.addEventListener('resize', () => {
        updateScroll();
        if (nav) moveNavPill(nav.querySelector('a[aria-current="location"]'));
    });
    updateScroll();

    /* ---------- Reveal ---------- */
    const reveals = document.querySelectorAll('.reveal');
    if (reduceMotion.matches || !('IntersectionObserver' in window)) {
        reveals.forEach((el) => el.classList.add('is-visible'));
    } else {
        const io = new IntersectionObserver(
            (entries) => {
                entries.forEach((en) => {
                    if (en.isIntersecting) {
                        en.target.classList.add('is-visible');
                        io.unobserve(en.target);
                    }
                });
            },
            { rootMargin: '0px 0px -6% 0px', threshold: 0.05 }
        );
        reveals.forEach((el) => io.observe(el));
    }

    /* ---------- Copiar E-mail ---------- */
    const liveStatus = document.getElementById('live-status');
    const fallbackCopy = (text) => {
        const ta = document.createElement('textarea');
        ta.value = text;
        ta.setAttribute('readonly', '');
        ta.style.position = 'fixed';
        ta.style.opacity = '0';
        document.body.appendChild(ta);
        ta.select();
        let ok = false;
        try {
            ok = document.execCommand('copy');
        } catch {
            ok = false;
        }
        document.body.removeChild(ta);
        return ok;
    };

    document.querySelectorAll('.copy-btn').forEach((btn) => {
        btn.addEventListener('click', () => {
            const text = btn.getAttribute('data-copy');
            if (!text) return;
            const target = btn.querySelector('span') || btn;
            const originalLabel = btn.getAttribute('data-label') || target.textContent;
            const done = () => {
                target.textContent = 'E-mail copiado';
                btn.setAttribute('data-copied', 'true');
                if (liveStatus) liveStatus.textContent = `E-mail ${text} copiado.`;
                clearTimeout(btn._copyTimer);
                btn._copyTimer = setTimeout(() => {
                    target.textContent = originalLabel;
                    btn.removeAttribute('data-copied');
                    if (liveStatus) liveStatus.textContent = '';
                }, 2200);
            };
            if (navigator.clipboard && window.isSecureContext) {
                navigator.clipboard.writeText(text).then(done, () => {
                    if (fallbackCopy(text)) done();
                });
            } else if (fallbackCopy(text)) {
                done();
            }
        });
    });

    /* ---------- Posição inicial após post com erro de validação ou fragmento na URL ---------- */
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
            if (target) {
                target.scrollIntoView({ behavior: 'auto', block: 'start' });
            }
        });
    });
})();
