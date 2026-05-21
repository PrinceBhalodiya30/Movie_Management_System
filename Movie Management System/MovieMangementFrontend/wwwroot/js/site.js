/* =========================================================
   CINEMANAGE – site.js | Vanilla JS Only
   ========================================================= */

// ─── PAGE LOADER ────────────────────────────────────────────
function hideLoader() {
    const loader = document.getElementById('ag-loader');
    if (loader && !loader.classList.contains('hidden')) {
        loader.classList.add('hidden');
        setTimeout(() => loader.remove(), 600);
    }
}
window.addEventListener('load', hideLoader);
// Fallback to hide loader if images take too long to load
setTimeout(hideLoader, 1500);

// ─── SCROLL REVEAL ──────────────────────────────────────────
(function initScrollReveal() {
    const observer = new IntersectionObserver((entries) => {
        entries.forEach(e => {
            if (e.isIntersecting) {
                e.target.classList.add('visible');
                observer.unobserve(e.target);
            }
        });
    }, { threshold: 0.12 });

    document.querySelectorAll('.reveal, .reveal-left').forEach(el => observer.observe(el));
})();

// ─── TOAST SYSTEM ──────────────────────────────────────────
window.CineToast = {
    container: null,
    init() {
        this.container = document.getElementById('toast-container');
        if (!this.container) {
            this.container = document.createElement('div');
            this.container.id = 'toast-container';
            document.body.appendChild(this.container);
        }
        // Read TempData injected as data attrs on body
        const success = document.body.dataset.toastSuccess;
        const error = document.body.dataset.toastError;
        if (success) this.show(success, 'success');
        if (error)   this.show(error, 'error');
    },
    show(message, type = 'success') {
        if (!this.container) this.init();
        const toast = document.createElement('div');
        toast.className = `cine-toast toast-${type}`;
        const icon = type === 'success' ? 'bi-check-circle-fill' : 'bi-exclamation-circle-fill';
        toast.innerHTML = `
            <div class="cine-toast-body">
                <i class="bi ${icon} cine-toast-icon"></i>
                <div>
                    <div style="font-weight:600;font-size:0.88rem;color:var(--text-bright);margin-bottom:2px;">${type === 'success' ? 'Success' : 'Error'}</div>
                    <div style="font-size:0.84rem;color:var(--text-dim);">${message}</div>
                </div>
                <button onclick="this.closest('.cine-toast').remove()" style="margin-left:auto;background:none;border:none;color:var(--text-dim);cursor:pointer;font-size:1.1rem;line-height:1;padding:0;align-self:flex-start;">×</button>
            </div>
            <div class="cine-toast-progress"></div>`;
        this.container.appendChild(toast);
        setTimeout(() => {
            toast.classList.add('hiding');
            setTimeout(() => toast.remove(), 400);
        }, 4000);
    }
};
document.addEventListener('DOMContentLoaded', () => CineToast.init());

// ─── STAT COUNTER (Dashboard) ───────────────────────────────
function animateCounter(el) {
    const target = parseInt(el.dataset.target || el.textContent.replace(/[^0-9]/g, ''), 10);
    const isDecimal = el.dataset.decimal === 'true';
    const prefix = el.dataset.prefix || '';
    const suffix = el.dataset.suffix || '';
    const duration = 1500;
    const start = performance.now();
    el.textContent = prefix + '0' + suffix;

    function tick(now) {
        const elapsed = now - start;
        const progress = Math.min(elapsed / duration, 1);
        const eased = 1 - Math.pow(1 - progress, 3);
        const value = eased * target;
        el.textContent = prefix + (isDecimal ? value.toFixed(2) : Math.floor(value).toLocaleString()) + suffix;
        if (progress < 1) requestAnimationFrame(tick);
    }
    requestAnimationFrame(tick);
}

function initStatCounters() {
    const counters = document.querySelectorAll('[data-counter]');
    if (!counters.length) return;
    const obs = new IntersectionObserver(entries => {
        entries.forEach(e => { if (e.isIntersecting) { animateCounter(e.target); obs.unobserve(e.target); } });
    }, { threshold: 0.5 });
    counters.forEach(el => obs.observe(el));
}

// ─── BAR CHART ANIMATION ─────────────────────────────────────
function initBarCharts() {
    const bars = document.querySelectorAll('.bar-fill[data-width], .revenue-bar[data-height]');
    if (!bars.length) return;
    const obs = new IntersectionObserver(entries => {
        entries.forEach(e => {
            if (e.isIntersecting) {
                setTimeout(() => { 
                    if (e.target.dataset.width) e.target.style.width = e.target.dataset.width; 
                    if (e.target.dataset.height) e.target.style.height = e.target.dataset.height;
                }, 200);
                obs.unobserve(e.target);
            }
        });
    }, { threshold: 0.3 });
    bars.forEach(b => obs.observe(b));
}

document.addEventListener('DOMContentLoaded', () => {
    initStatCounters();
    initBarCharts();
});

// ─── PASSWORD STRENGTH METER ─────────────────────────────────
function calcPasswordStrength(pw) {
    let score = 0;
    if (pw.length >= 8) score++;
    if (pw.length >= 12) score++;
    if (/[A-Z]/.test(pw)) score++;
    if (/[0-9]/.test(pw)) score++;
    if (/[^A-Za-z0-9]/.test(pw)) score++;
    return score; // 0-5
}

window.initPasswordStrength = function(inputId, barId) {
    const input = document.getElementById(inputId);
    const bar   = document.getElementById(barId);
    if (!input || !bar) return;
    const colors = ['', '#FF5C3A', '#FF5C3A', '#F5C842', '#38BDF8', '#84CC16'];
    const widths = ['0%', '20%', '40%', '60%', '80%', '100%'];
    input.addEventListener('input', () => {
        const s = calcPasswordStrength(input.value);
        bar.style.width = widths[s];
        bar.style.background = colors[s] || 'transparent';
    });
};

// ─── CONFIRM PASSWORD MATCH ──────────────────────────────────
window.initConfirmPassword = function(pwId, confirmId, iconId) {
    const pw  = document.getElementById(pwId);
    const cpw = document.getElementById(confirmId);
    const ico = document.getElementById(iconId);
    if (!pw || !cpw || !ico) return;
    function check() {
        if (!cpw.value) { ico.className = ''; ico.textContent = ''; return; }
        if (cpw.value === pw.value) {
            ico.className = 'bi bi-check-circle-fill text-lime'; ico.style.color = 'var(--accent-lime)';
        } else {
            ico.className = 'bi bi-x-circle-fill'; ico.style.color = 'var(--accent-ember)';
        }
    }
    cpw.addEventListener('input', check);
    pw.addEventListener('input', check);
};

// ─── PASSWORD SHOW/HIDE TOGGLE ───────────────────────────────
window.togglePassword = function(btnEl) {
    const wrapper = btnEl.closest('.pw-wrapper');
    const input = wrapper ? wrapper.querySelector('input') : null;
    if (!input) return;
    const isText = input.type === 'text';
    input.type = isText ? 'password' : 'text';
    btnEl.querySelector('i').className = isText ? 'bi bi-eye-slash' : 'bi bi-eye';
};

// ─── QUANTITY SELECTOR ──────────────────────────────────────
window.initQtySelector = function(minusId, plusId, displayId, pricePerUnit, totalId) {
    const minus   = document.getElementById(minusId);
    const plus    = document.getElementById(plusId);
    const display = document.getElementById(displayId);
    const totalEl = document.getElementById(totalId);
    if (!minus || !plus || !display) return;
    let qty = parseInt(display.textContent, 10) || 1;

    function update() {
        display.textContent = qty;
        if (totalEl) {
            const total = qty * pricePerUnit;
            totalEl.textContent = 'Rs.' + total.toFixed(2);
        }
        const hiddenQty = document.getElementById('hidden-qty');
        if (hiddenQty) hiddenQty.value = qty;
    }

    minus.addEventListener('click', () => { if (qty > 1) { qty--; update(); } });
    plus.addEventListener('click',  () => { qty++; update(); });
};

// ─── ACTOR CHIPS (Create/Edit form) ─────────────────────────
window.initActorChips = function(listId, chipsContainerId) {
    const list      = document.getElementById(listId);
    const container = document.getElementById(chipsContainerId);
    if (!list || !container) return;

    list.querySelectorAll('input[type=checkbox]').forEach(cb => {
        cb.addEventListener('change', () => {
            renderChips();
        });
    });

    function renderChips() {
        container.innerHTML = '';
        list.querySelectorAll('input[type=checkbox]:checked').forEach(cb => {
            const pill = document.createElement('span');
            pill.className = 'actor-chip-pill';
            pill.innerHTML = `${cb.dataset.name}<button type="button" aria-label="Remove">×</button>`;
            pill.querySelector('button').addEventListener('click', () => {
                cb.checked = false;
                pill.remove();
            });
            container.appendChild(pill);
        });
    }
};

// ─── POSTER PREVIEW ─────────────────────────────────────────
window.initPosterPreview = function(inputId, imgId, placeholderId) {
    const input       = document.getElementById(inputId);
    const img         = document.getElementById(imgId);
    const placeholder = document.getElementById(placeholderId);
    if (!input || !img) return;

    input.addEventListener('input', () => {
        const url = input.value.trim();
        if (url) {
            img.src = url;
            img.style.display = 'block';
            if (placeholder) placeholder.style.display = 'none';
            img.onerror = () => { img.style.display = 'none'; if (placeholder) placeholder.style.display = 'flex'; };
        } else {
            img.style.display = 'none';
            if (placeholder) placeholder.style.display = 'flex';
        }
    });
};

// ─── LIVE PREVIEW (Create/Edit) ─────────────────────────────
window.initLivePreview = function(map) {
    // map: { sourceId: targetSelector, ... }
    Object.entries(map).forEach(([srcId, targetSel]) => {
        const src = document.getElementById(srcId);
        if (!src) return;
        src.addEventListener('input', () => {
            document.querySelectorAll(targetSel).forEach(t => t.textContent = src.value || t.dataset.placeholder || '');
        });
    });
};

// ─── SIDE DRAWER ────────────────────────────────────────────
window.CineDrawer = {
    open(title, bodyHtml) {
        let drawer  = document.getElementById('side-drawer');
        let overlay = document.getElementById('drawer-overlay');
        if (!drawer) {
            drawer = document.createElement('div');
            drawer.id = 'side-drawer';
            drawer.innerHTML = `<button class="drawer-close" onclick="CineDrawer.close()"><i class="bi bi-x-lg"></i></button><div id="drawer-inner"></div>`;
            document.body.appendChild(drawer);
        }
        if (!overlay) {
            overlay = document.createElement('div');
            overlay.className = 'drawer-overlay';
            overlay.id = 'drawer-overlay';
            overlay.addEventListener('click', () => CineDrawer.close());
            document.body.appendChild(overlay);
        }
        if (title) {
            const h = drawer.querySelector('h4') || document.createElement('h4');
            h.style.cssText = 'font-family:Bebas Neue,sans-serif;font-size:1.8rem;color:var(--accent-gold);margin-bottom:1.5rem;margin-top:2rem';
            h.textContent = title;
            drawer.insertBefore(h, drawer.querySelector('#drawer-inner'));
        }
        if (bodyHtml) document.getElementById('drawer-inner').innerHTML = bodyHtml;
        drawer.classList.add('open');
        overlay.classList.add('show');
    },
    close() {
        const drawer  = document.getElementById('side-drawer');
        const overlay = document.getElementById('drawer-overlay');
        if (drawer)  drawer.classList.remove('open');
        if (overlay) overlay.classList.remove('show');
    }
};

// ─── STAR RATING SELECTOR ───────────────────────────────────
window.initStarSelector = function(containerId, inputId) {
    const container = document.getElementById(containerId);
    const input     = document.getElementById(inputId);
    if (!container || !input) return;
    const stars = container.querySelectorAll('i');

    function highlight(n) {
        stars.forEach((s, i) => s.className = i < n ? 'bi bi-star-fill selected' : 'bi bi-star');
    }

    stars.forEach((star, idx) => {
        star.addEventListener('mouseenter', () => highlight(idx + 1));
        star.addEventListener('click', () => { input.value = idx + 1; highlight(idx + 1); });
        star.addEventListener('mouseleave', () => highlight(parseInt(input.value) || 0));
    });
};

// ─── WISHLIST TOGGLE ─────────────────────────────────────────
window.initWishlist = function() {
    const wishlist = JSON.parse(localStorage.getItem('cine-wishlist') || '[]');

    document.querySelectorAll('.wishlist-btn[data-movie-id]').forEach(btn => {
        const id = btn.dataset.movieId;
        if (wishlist.includes(id)) btn.classList.add('active');
        btn.addEventListener('click', e => {
            e.stopPropagation(); e.preventDefault();
            const idx = wishlist.indexOf(id);
            if (idx > -1) { wishlist.splice(idx, 1); btn.classList.remove('active'); }
            else           { wishlist.push(id);       btn.classList.add('active'); }
            localStorage.setItem('cine-wishlist', JSON.stringify(wishlist));
            btn.classList.add('pop');
            setTimeout(() => btn.classList.remove('pop'), 400);
        });
    });
};
document.addEventListener('DOMContentLoaded', window.initWishlist);

// ─── FORM SUBMIT LOADING STATE ───────────────────────────────
document.addEventListener('submit', function(e) {
    const form = e.target;
    const btn = form.querySelector('button[type=submit]');
    if (!btn || btn.dataset.noLoader) return;
    const orig = btn.innerHTML;
    btn.disabled = true;
    btn.innerHTML = `<span class="btn-spinner"></span> Loading...`;
    // Re-enable on back navigation
    window.addEventListener('pageshow', () => { btn.disabled = false; btn.innerHTML = orig; }, { once: true });
});

// ─── DELETE MODAL ────────────────────────────────────────────
window.CineModal = {
    _currentForm: null,
    open(formAction, message) {
        let overlay = document.getElementById('delete-modal-overlay');
        if (!overlay) {
            overlay = document.createElement('div');
            overlay.className = 'delete-modal-overlay';
            overlay.id = 'delete-modal-overlay';
            overlay.innerHTML = `
                <div class="delete-modal-box" id="delete-modal-box">
                    <div style="text-align:center;margin-bottom:1.5rem">
                        <i class="bi bi-exclamation-triangle-fill" style="font-size:2.5rem;color:var(--accent-ember)"></i>
                        <h3 style="font-family:Bebas Neue,sans-serif;font-size:2rem;margin-top:.75rem">Confirm Delete</h3>
                        <p id="delete-modal-msg" style="color:var(--text-dim);font-size:.9rem;margin-top:.5rem"></p>
                    </div>
                    <div style="display:flex;gap:12px;justify-content:center">
                        <button onclick="CineModal.close()" class="btn-outline-gold" style="padding:.6rem 1.4rem;border-radius:10px;cursor:pointer">Cancel</button>
                        <button onclick="CineModal.confirm()" class="btn-danger-ember" style="padding:.6rem 1.4rem;border-radius:10px;cursor:pointer">Delete</button>
                    </div>
                </div>`;
            overlay.addEventListener('click', e => { if (e.target === overlay) { document.getElementById('delete-modal-box').classList.add('shake'); setTimeout(()=>document.getElementById('delete-modal-box').classList.remove('shake'),500); } });
            document.body.appendChild(overlay);
        }
        document.getElementById('delete-modal-msg').textContent = message || 'This action cannot be undone.';
        this._currentForm = formAction;
        overlay.classList.add('show');
    },
    close() { const o = document.getElementById('delete-modal-overlay'); if (o) o.classList.remove('show'); },
    confirm() {
        if (this._currentForm) {
            if (typeof this._currentForm === 'string') {
                const f = document.createElement('form'); f.method = 'post'; f.action = this._currentForm;
                const t = document.createElement('input'); t.type = 'hidden'; t.name = '__RequestVerificationToken';
                const existing = document.querySelector('input[name=__RequestVerificationToken]');
                if (existing) t.value = existing.value;
                f.appendChild(t); document.body.appendChild(f); f.submit();
            } else if (typeof this._currentForm === 'function') { this._currentForm(); }
        }
        this.close();
    }
};

// ─── BOOKING STATUS CHANGE → show UPDATE button ──────────────
document.addEventListener('change', function(e) {
    if (e.target.classList.contains('status-select')) {
        const row = e.target.closest('[data-booking-row]');
        if (!row) return;
        const btn = row.querySelector('.status-update-btn');
        if (btn) { btn.style.display = 'inline-flex'; btn.style.animation = 'revealUp .3s ease'; }
    }
});

// ─── BOOKING CARD EXPAND ─────────────────────────────────────
document.addEventListener('click', function(e) {
    const card = e.target.closest('.booking-card[data-expandable]');
    if (!card) return;
    const content = card.querySelector('.booking-expand-content');
    if (!content) return;
    content.classList.toggle('open');
    const icon = card.querySelector('.expand-icon');
    if (icon) icon.style.transform = content.classList.contains('open') ? 'rotate(180deg)' : '';
});

// ─── CHARACTER COUNTER ───────────────────────────────────────
document.querySelectorAll('textarea[data-maxlength]').forEach(ta => {
    const max = parseInt(ta.dataset.maxlength, 10);
    let counter = ta.nextElementSibling;
    if (!counter || !counter.classList.contains('char-counter')) {
        counter = document.createElement('div');
        counter.className = 'char-counter';
        ta.parentNode.insertBefore(counter, ta.nextSibling);
    }
    function upd() { counter.textContent = ta.value.length + ' / ' + max; }
    ta.addEventListener('input', upd); upd();
});

// ─── SCROLL TO TOP ───────────────────────────────────────────
(function initScrollTop() {
    const btn = document.createElement('button');
    btn.innerHTML = '<i class="bi bi-chevron-up"></i>';
    btn.style.cssText = `
        position:fixed;bottom:90px;right:20px;z-index:800;
        width:40px;height:40px;border-radius:50%;
        background:var(--bg-elevated);border:1px solid var(--border-soft);
        color:var(--accent-gold);cursor:pointer;display:none;
        align-items:center;justify-content:center;font-size:1.1rem;
        transition:all .3s ease;box-shadow:var(--glow-gold);`;
    btn.addEventListener('click', () => window.scrollTo({ top: 0, behavior: 'smooth' }));
    window.addEventListener('scroll', () => {
        btn.style.display = window.scrollY > 400 ? 'flex' : 'none';
    });
    document.body.appendChild(btn);
})();

// ─── ADVANCED UI MODULES ─────────────────────────────────────

// 1. CUSTOM MAGNETIC CURSOR
(function initCustomCursor() {
    const ring = document.getElementById('ag-cursor-ring');
    const dot  = document.getElementById('ag-cursor-dot');
    if (!ring || !dot) return;

    let mouseX = 0, mouseY = 0;
    let ringX = 0, ringY = 0;

    window.addEventListener('mousemove', e => {
        mouseX = e.clientX;
        mouseY = e.clientY;
        dot.style.transform = `translate(${mouseX}px, ${mouseY}px)`;
    });

    function animateRing() {
        ringX += (mouseX - ringX) * 0.15;
        ringY += (mouseY - ringY) * 0.15;
        ring.style.transform = `translate(${ringX - 20}px, ${ringY - 20}px)`;
        requestAnimationFrame(animateRing);
    }
    animateRing();

    // Hover state
    const interactive = 'a, button, .movie-card, .status-pill-tab, .qty-btn, .page-pill, i';
    document.addEventListener('mouseover', e => {
        if (e.target.closest(interactive)) document.body.classList.add('cursor-hover');
    });
    document.addEventListener('mouseout', e => {
        if (e.target.closest(interactive)) document.body.classList.remove('cursor-hover');
    });
})();

// 2. 3D PARALLAX TILT
(function initTilt() {
    document.addEventListener('mousemove', e => {
        const items = document.querySelectorAll('.tilt-item');
        items.forEach(item => {
            const rect = item.getBoundingClientRect();
            const x = e.clientX - rect.left;
            const y = e.clientY - rect.top;
            
            if (x > 0 && x < rect.width && y > 0 && y < rect.height) {
                const centerX = rect.width / 2;
                const centerY = rect.height / 2;
                const rotateX = (centerY - y) / 10;
                const rotateY = (x - centerX) / 10;
                item.style.transform = `perspective(1000px) rotateX(${rotateX}deg) rotateY(${rotateY}deg) scale3d(1.05, 1.05, 1.05)`;
            } else {
                item.style.transform = '';
            }
        });
    });
})();

// 3. TEXT SCRAMBLE REVEAL
window.CineScramble = {
    chars: '!<>-_\\/[]{}—=+*^?#________',
    scramble(el, duration = 800) {
        const finalContent = el.dataset.scramble || el.textContent;
        let iteration = 0;
        const interval = setInterval(() => {
            el.textContent = finalContent.split('').map((char, index) => {
                if (index < iteration) return char;
                return this.chars[Math.floor(Math.random() * this.chars.length)];
            }).join('');
            if (iteration >= finalContent.length) clearInterval(interval);
            iteration += finalContent.length / 30;
        }, 30);
    }
};

// 4. CINEMATIC PAGE TRANSITIONS
(function initPageTransitions() {
    const curtain = document.getElementById('ag-transition-curtain');
    if (!curtain) return;

    document.addEventListener('click', e => {
        const a = e.target.closest('a');
        if (a && a.href && !a.href.includes('#') && !a.target && a.origin === window.location.origin) {
            e.preventDefault();
            curtain.classList.add('active');
            setTimeout(() => { window.location.href = a.href; }, 600);
        }
    });

    // Handle back/forward cache
    window.addEventListener('pageshow', (e) => {
        if (e.persisted) curtain.classList.remove('active');
    });
})();
document.addEventListener('DOMContentLoaded', () => {
    // Scramble hero titles
    if (window.CineScramble) {
        document.querySelectorAll('.hero-title').forEach(h => CineScramble.scramble(h));
    }
});

// 5. DYNAMIC BACKGROUND (Poster Color Extraction)
window.initDynamicBackground = function(imgId) {
    const img = document.getElementById(imgId);
    const bg = document.querySelector('.ag-dynamic-bg');
    if (!img || !bg) return;

    function applyColor() {
        try {
            const canvas = document.createElement('canvas');
            const context = canvas.getContext('2d');
            canvas.width = img.naturalWidth || img.width;
            canvas.height = img.naturalHeight || img.height;
            context.drawImage(img, 0, 0, 1, 1);
            const [r, g, b] = context.getImageData(0, 0, 1, 1).data;
            
            // Apply a subtle, dark version of the color
            const color = `rgba(${r}, ${g}, ${b}, 0.15)`;
            bg.style.background = `radial-gradient(circle at 50% -20%, ${color}, transparent 80%), var(--bg-void)`;
            
            // Set accent color for the page
            document.documentElement.style.setProperty('--accent-poster', `rgb(${r}, ${g}, ${b})`);
        } catch (e) {
            console.warn("Could not extract color (CORS or other issue)");
        }
    }

    if (img.complete) applyColor();
    else img.addEventListener('load', applyColor);
};

// 6. CINEMA MODE
window.toggleCinemaMode = function() {
    const isCinema = document.body.classList.toggle('cinema-mode');
    const modal = document.getElementById('trailerModal');
    
    if (isCinema) {
        // If modal not open, maybe open it? For now just assume it's used on Details page
        if (modal && modal.style.display !== 'flex') {
            // If we have a stored trailer URL on the page, we could auto-open
            const playBtn = document.querySelector('[onclick^="openTrailerModal"]');
            if (playBtn) playBtn.click();
        }
        if (window.CineToast) CineToast.show('Cinema Mode Active', 'success');
    } else {
        if (window.CineToast) CineToast.show('Cinema Mode Disabled');
    }
};

// ─── SIGNALR NOTIFICATIONS ──────────────────────────────────
(function initSignalR() {
    if (typeof signalR === 'undefined') return;

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("https://localhost:7200/notificationHub") // Adjust based on env
        .withAutomaticReconnect()
        .build();

    connection.on("ReceiveNotification", (user, message) => {
        console.log("Notification received:", user, message);
        if (window.CineToast) {
            window.CineToast.show(message, 'success');
        }
    });

    connection.start().catch(err => console.error("SignalR Error:", err.toString()));
})();
