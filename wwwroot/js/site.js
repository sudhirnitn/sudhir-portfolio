(() => {
    "use strict";

    // ---------- Toast Helper ----------
    const toastRegion = document.getElementById("toastRegion");
    function showToast(message, type = "info") {
        if (!toastRegion) return;
        const el = document.createElement("div");
        el.className = `toast ${type}`;
        el.textContent = message;
        toastRegion.appendChild(el);
        setTimeout(() => {
            el.style.opacity = "0";
            el.style.transform = "translateY(8px)";
            el.style.transition = "opacity 0.25s ease, transform 0.25s ease";
            setTimeout(() => el.remove(), 260);
        }, 3400);
    }

    // ---------- Theme Toggle ----------
    const themeToggle = document.getElementById("themeToggle");
    if (themeToggle) {
        themeToggle.addEventListener("click", () => {
            const root = document.documentElement;
            const current = root.getAttribute("data-theme") === "light" ? "light" : "dark";
            const next = current === "dark" ? "light" : "dark";
            root.setAttribute("data-theme", next);
            try {
                localStorage.setItem("portfolio-theme", next);
            } catch {
                // Ignore storage errors in private mode
            }
        });
    }

    // ---------- Mobile Menu ----------
    const mobileMenuBtn = document.getElementById("mobileMenuBtn");
    const navLinks = document.getElementById("navLinks");
    if (mobileMenuBtn && navLinks) {
        const closeMenu = () => {
            navLinks.classList.remove("open");
            mobileMenuBtn.classList.remove("open");
            mobileMenuBtn.setAttribute("aria-expanded", "false");
        };

        mobileMenuBtn.addEventListener("click", () => {
            const isOpen = navLinks.classList.toggle("open");
            mobileMenuBtn.classList.toggle("open", isOpen);
            mobileMenuBtn.setAttribute("aria-expanded", String(isOpen));
        });

        navLinks.querySelectorAll("a").forEach((link) => {
            link.addEventListener("click", closeMenu);
        });

        document.addEventListener("keydown", (e) => {
            if (e.key === "Escape") closeMenu();
        });
    }

    // ---------- Sticky Header & Scroll Spy ----------
    const header = document.getElementById("siteHeader");
    const navItems = Array.from(document.querySelectorAll(".nav-link"));
    const sectionTargets = navItems
        .map((a) => {
            const hash = a.getAttribute("href")?.split("#")[1];
            return hash ? { link: a, el: document.getElementById(hash) } : null;
        })
        .filter((item) => item && item.el);

    const handleScroll = () => {
        if (header) {
            header.classList.toggle("scrolled", window.scrollY > 18);
        }

        if (sectionTargets.length > 0) {
            const scrollPos = window.scrollY + 140;
            let activeItem = null;
            for (const item of sectionTargets) {
                if (item.el.offsetTop <= scrollPos) {
                    activeItem = item;
                }
            }
            navItems.forEach((a) => a.classList.remove("active"));
            if (activeItem) {
                activeItem.link.classList.add("active");
            }
        }
    };

    window.addEventListener("scroll", handleScroll, { passive: true });
    handleScroll();

    // ---------- Rotating Role Typewriter ----------
    const roleEl = document.getElementById("rotatingRole");
    if (roleEl && roleEl.dataset.roles) {
        try {
            const roles = JSON.parse(roleEl.dataset.roles);
            if (Array.isArray(roles) && roles.length > 1) {
                let roleIndex = 0;
                let charIndex = roles[0].length;
                let deleting = true;

                const tick = () => {
                    const word = roles[roleIndex];
                    if (deleting) {
                        charIndex--;
                        roleEl.textContent = word.slice(0, charIndex);
                        if (charIndex === 0) {
                            deleting = false;
                            roleIndex = (roleIndex + 1) % roles.length;
                            setTimeout(tick, 340);
                            return;
                        }
                        setTimeout(tick, 34);
                    } else {
                        charIndex++;
                        roleEl.textContent = word.slice(0, charIndex);
                        if (charIndex === word.length) {
                            deleting = true;
                            setTimeout(tick, 1900);
                            return;
                        }
                        setTimeout(tick, 62);
                    }
                };

                setTimeout(tick, 2000);
            }
        } catch {
            // Keep static initial text
        }
    }

    // ---------- Reveal Animations ----------
    const revealEls = document.querySelectorAll(".reveal");
    if ("IntersectionObserver" in window) {
        const revealObserver = new IntersectionObserver(
            (entries, obs) => {
                entries.forEach((entry) => {
                    if (!entry.isIntersecting) return;
                    const delay = Number(entry.target.dataset.delay || 0);
                    setTimeout(() => entry.target.classList.add("visible"), delay);
                    obs.unobserve(entry.target);
                });
            },
            { threshold: 0.12, rootMargin: "0px 0px -36px 0px" }
        );
        revealEls.forEach((el) => revealObserver.observe(el));
    } else {
        revealEls.forEach((el) => el.classList.add("visible"));
    }

    // ---------- Stat Counters ----------
    const counters = document.querySelectorAll(".counter");
    if (counters.length > 0 && "IntersectionObserver" in window) {
        const animateCounter = (el) => {
            const target = Number(el.dataset.target || 0);
            const duration = 1100;
            const start = performance.now();
            const step = (now) => {
                const progress = Math.min((now - start) / duration, 1);
                const eased = 1 - Math.pow(1 - progress, 3);
                el.textContent = Math.round(eased * target).toString();
                if (progress < 1) {
                    requestAnimationFrame(step);
                } else {
                    el.textContent = target.toString();
                }
            };
            requestAnimationFrame(step);
        };

        const counterObs = new IntersectionObserver(
            (entries, obs) => {
                entries.forEach((entry) => {
                    if (!entry.isIntersecting) return;
                    animateCounter(entry.target);
                    obs.unobserve(entry.target);
                });
            },
            { threshold: 0.4 }
        );
        counters.forEach((c) => counterObs.observe(c));
    }

    // ---------- Skill Progress Bars ----------
    const skillFills = document.querySelectorAll(".skill-fill");
    if (skillFills.length > 0 && "IntersectionObserver" in window) {
        const skillObs = new IntersectionObserver(
            (entries, obs) => {
                entries.forEach((entry) => {
                    if (!entry.isIntersecting) return;
                    const level = Math.max(0, Math.min(100, Number(entry.target.dataset.level || 0)));
                    entry.target.style.width = `${level}%`;
                    obs.unobserve(entry.target);
                });
            },
            { threshold: 0.25 }
        );
        skillFills.forEach((bar) => skillObs.observe(bar));
    }

    // ---------- Project Filter Pills ----------
    const filterPills = document.querySelectorAll(".filter-pill");
    const projectCards = document.querySelectorAll("#projectsGrid .project-card");
    filterPills.forEach((pill) => {
        pill.addEventListener("click", () => {
            const filter = pill.dataset.filter || "all";
            filterPills.forEach((p) => {
                p.classList.toggle("active", p === pill);
                p.setAttribute("aria-selected", String(p === pill));
            });

            projectCards.forEach((card) => {
                const match = filter === "all" || card.dataset.category === filter;
                card.classList.toggle("hidden-by-filter", !match);
                if (match) {
                    card.classList.add("visible");
                }
            });
        });
    });

    // ---------- Copy Email ----------
    document.querySelectorAll(".copy-btn").forEach((btn) => {
        btn.addEventListener("click", async () => {
            const value = btn.dataset.copy;
            if (!value) return;
            try {
                await navigator.clipboard.writeText(value);
                showToast(`Copied: ${value}`, "success");
            } catch {
                showToast("Could not copy automatically.", "error");
            }
        });
    });

    // ---------- Quick Search (Command Palette) ----------
    const searchModal = document.getElementById("searchModal");
    const searchTrigger = document.getElementById("searchTrigger");
    const searchInput = document.getElementById("searchInput");
    const searchResults = document.getElementById("searchResults");
    const searchDialog = searchModal?.querySelector(".search-dialog");

    if (searchModal && searchInput && searchResults && searchDialog) {
        let searchIndex = null;
        let isLoading = false;
        let activeIndex = -1;
        let currentItems = [];
        let lastFocused = null;

        const escapeHtml = (str) =>
            String(str ?? "")
                .replace(/&/g, "&amp;")
                .replace(/</g, "&lt;")
                .replace(/>/g, "&gt;")
                .replace(/"/g, "&quot;")
                .replace(/'/g, "&#39;");

        const highlight = (text, tokens) => {
            let safe = escapeHtml(text);
            if (!tokens.length) return safe;
            const pattern = tokens
                .map((t) => t.replace(/[.*+?^${}()|[\]\\]/g, "\\$&"))
                .sort((a, b) => b.length - a.length)
                .join("|");
            if (!pattern) return safe;
            return safe.replace(new RegExp(`(${pattern})`, "gi"), "<mark>$1</mark>");
        };

        const loadIndex = async () => {
            if (searchIndex || isLoading) return;
            isLoading = true;
            try {
                const url = searchDialog.dataset.searchUrl || "/Home/SearchIndex";
                const resp = await fetch(url, { headers: { Accept: "application/json" } });
                if (resp.ok) {
                    searchIndex = await resp.json();
                } else {
                    searchIndex = [];
                }
            } catch {
                searchIndex = [];
            } finally {
                isLoading = false;
            }
        };

        const scoreItem = (item, tokens) => {
            const title = (item.title || "").toLowerCase();
            const sub = (item.subtitle || "").toLowerCase();
            const kw = (item.keywords || "").toLowerCase();
            const type = (item.type || "").toLowerCase();
            const haystack = `${title} ${sub} ${kw} ${type}`;

            let score = 0;
            for (const token of tokens) {
                if (!haystack.includes(token)) return 0;
                if (title.startsWith(token)) score += 8;
                else if (title.includes(token)) score += 5;
                else if (type.includes(token)) score += 4;
                else if (sub.includes(token)) score += 3;
                else score += 1;
            }
            if (item.type === "Project") score += 2;
            return score;
        };

        const setActive = (idx) => {
            const nodes = searchResults.querySelectorAll(".search-item");
            if (!nodes.length) {
                activeIndex = -1;
                return;
            }
            activeIndex = (idx + nodes.length) % nodes.length;
            nodes.forEach((n, i) => {
                n.classList.toggle("active", i === activeIndex);
                n.setAttribute("aria-selected", String(i === activeIndex));
            });
            nodes[activeIndex].scrollIntoView({ block: "nearest" });
        };

        const activateItem = (item) => {
            if (!item) return;
            closeSearch();
            if (item.external) {
                window.open(item.url, "_blank", "noopener,noreferrer");
                return;
            }
            if (item.url.startsWith("mailto:") || item.url.startsWith("tel:")) {
                window.location.href = item.url;
                return;
            }
            const [pathPart, hashPart] = item.url.split("#");
            const currentPath = window.location.pathname.replace(/\/+$/, "") || "/";
            const targetPath = (pathPart || "/").replace(/\/+$/, "") || "/";
            if (hashPart && (targetPath === currentPath || targetPath === "/Home/Index" && currentPath === "/")) {
                const target = document.getElementById(hashPart);
                if (target) {
                    target.scrollIntoView({ behavior: "smooth" });
                    target.classList.remove("search-flash");
                    void target.offsetWidth;
                    target.classList.add("search-flash");
                    return;
                }
            }
            window.location.href = item.url;
        };

        const renderResults = (query) => {
            const trimmed = query.trim();
            const tokens = trimmed.toLowerCase().split(/\s+/).filter(Boolean);

            if (!searchIndex) {
                searchResults.innerHTML = `<div class="search-empty">Loading search index...</div>`;
                return;
            }

            if (!tokens.length) {
                const sections = searchIndex.filter((i) => i.type === "Section");
                const topProjects = searchIndex.filter((i) => i.type === "Project").slice(0, 4);
                currentItems = [...topProjects, ...sections];

                const renderRow = (item, idx) => `
                    <a class="search-item" href="${escapeHtml(item.url)}" data-idx="${idx}" role="option" aria-selected="false">
                        <div class="search-item-main">
                            <div class="search-item-title">${escapeHtml(item.title)}</div>
                            <div class="search-item-sub">${escapeHtml(item.subtitle)}</div>
                        </div>
                        <span class="search-badge">${escapeHtml(item.type)}</span>
                    </a>`;

                let html = "";
                let idx = 0;
                if (topProjects.length) {
                    html += `<div class="search-group-label">Featured Projects</div>`;
                    html += topProjects.map((it) => renderRow(it, idx++)).join("");
                }
                if (sections.length) {
                    html += `<div class="search-group-label">Jump To Section</div>`;
                    html += sections.map((it) => renderRow(it, idx++)).join("");
                }
                searchResults.innerHTML = html;
            } else {
                const matches = searchIndex
                    .map((item) => ({ item, score: scoreItem(item, tokens) }))
                    .filter((m) => m.score > 0)
                    .sort((a, b) => b.score - a.score)
                    .slice(0, 14)
                    .map((m) => m.item);

                currentItems = matches;

                if (!matches.length) {
                    searchResults.innerHTML = `<div class="search-empty">No results found for <strong>${escapeHtml(trimmed)}</strong>. Try "GST", "SQL", "Warehouse", "Trip", or "NIT".</div>`;
                    activeIndex = -1;
                    return;
                }

                searchResults.innerHTML =
                    `<div class="search-group-label">${matches.length} Result${matches.length === 1 ? "" : "s"}</div>` +
                    matches
                        .map(
                            (item, idx) => `
                        <a class="search-item" href="${escapeHtml(item.url)}" data-idx="${idx}" role="option" aria-selected="false">
                            <div class="search-item-main">
                                <div class="search-item-title">${highlight(item.title, tokens)}</div>
                                <div class="search-item-sub">${highlight(item.subtitle, tokens)}</div>
                            </div>
                            <span class="search-badge">${escapeHtml(item.type)}</span>
                        </a>`
                        )
                        .join("");
            }

            searchResults.querySelectorAll(".search-item").forEach((el) => {
                el.addEventListener("click", (e) => {
                    e.preventDefault();
                    const idx = Number(el.dataset.idx);
                    activateItem(currentItems[idx]);
                });
                el.addEventListener("mouseenter", () => {
                    setActive(Number(el.dataset.idx));
                });
            });

            setActive(0);
        };

        const openSearch = async () => {
            lastFocused = document.activeElement;
            searchModal.hidden = false;
            document.body.style.overflow = "hidden";
            searchInput.focus();
            renderResults(searchInput.value);
            if (!searchIndex) {
                await loadIndex();
                renderResults(searchInput.value);
            }
        };

        const closeSearch = () => {
            if (searchModal.hidden) return;
            searchModal.hidden = true;
            document.body.style.overflow = "";
            if (lastFocused && typeof lastFocused.focus === "function") {
                lastFocused.focus();
            }
        };

        searchTrigger?.addEventListener("click", openSearch);
        searchModal.querySelectorAll("[data-search-close]").forEach((el) => {
            el.addEventListener("click", closeSearch);
        });

        searchInput.addEventListener("input", () => renderResults(searchInput.value));

        searchInput.addEventListener("keydown", (e) => {
            if (e.key === "ArrowDown") {
                e.preventDefault();
                setActive(activeIndex + 1);
            } else if (e.key === "ArrowUp") {
                e.preventDefault();
                setActive(activeIndex - 1);
            } else if (e.key === "Enter" && activeIndex >= 0 && currentItems[activeIndex]) {
                e.preventDefault();
                activateItem(currentItems[activeIndex]);
            }
        });

        document.addEventListener("keydown", (e) => {
            const isModK = (e.ctrlKey || e.metaKey) && e.key.toLowerCase() === "k";
            if (isModK) {
                e.preventDefault();
                if (searchModal.hidden) openSearch();
                else closeSearch();
                return;
            }
            if (e.key === "Escape" && !searchModal.hidden) {
                e.preventDefault();
                closeSearch();
                return;
            }
            if (
                e.key === "/" &&
                searchModal.hidden &&
                !e.ctrlKey &&
                !e.metaKey &&
                !e.altKey &&
                !["INPUT", "TEXTAREA", "SELECT"].includes((document.activeElement?.tagName || "").toUpperCase())
            ) {
                e.preventDefault();
                openSearch();
            }
        });
    }

    // ---------- AJAX Contact Form ----------
    const contactForm = document.getElementById("contactForm");
    if (contactForm) {
        const submitBtn = document.getElementById("contactSubmitBtn");
        const statusEl = document.getElementById("formStatus");

        const clearErrors = () => {
            contactForm.querySelectorAll(".invalid").forEach((i) => i.classList.remove("invalid"));
            contactForm.querySelectorAll(".field-error").forEach((s) => (s.textContent = ""));
            if (statusEl) {
                statusEl.className = "form-status";
                statusEl.textContent = "";
            }
        };

        contactForm.addEventListener("submit", async (e) => {
            e.preventDefault();
            clearErrors();

            const btnLabel = submitBtn?.querySelector(".btn-label");
            const originalText = btnLabel?.textContent || "Send Message";
            if (submitBtn) submitBtn.disabled = true;
            if (btnLabel) btnLabel.textContent = "Sending...";

            try {
                const response = await fetch(contactForm.action, {
                    method: "POST",
                    body: new FormData(contactForm),
                    headers: {
                        "X-Requested-With": "XMLHttpRequest",
                        Accept: "application/json"
                    }
                });

                const payload = await response.json().catch(() => null);

                if (response.ok && payload?.success) {
                    contactForm.reset();
                    if (statusEl) {
                        statusEl.className = "form-status success";
                        statusEl.textContent = payload.message || "Message sent successfully!";
                    }
                    showToast("Message sent successfully!", "success");
                } else {
                    const errors = payload?.errors || {};
                    Object.keys(errors).forEach((key) => {
                        const input = contactForm.querySelector(`[name="${key}"]`);
                        const errSpan = contactForm.querySelector(`[data-error-for="${key}"]`);
                        if (input) input.classList.add("invalid");
                        if (errSpan) errSpan.textContent = errors[key];
                    });

                    const msg = payload?.message || "Please check your details and try again.";
                    if (statusEl) {
                        statusEl.className = "form-status error";
                        statusEl.textContent = msg;
                    }
                    showToast(msg, "error");
                }
            } catch {
                const msg = "Network error while sending message. Please try again.";
                if (statusEl) {
                    statusEl.className = "form-status error";
                    statusEl.textContent = msg;
                }
                showToast(msg, "error");
            } finally {
                if (submitBtn) submitBtn.disabled = false;
                if (btnLabel) btnLabel.textContent = originalText;
            }
        });
    }
})();
