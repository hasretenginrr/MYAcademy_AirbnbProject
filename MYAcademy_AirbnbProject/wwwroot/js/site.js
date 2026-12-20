// Stayora ziyaretçi arayüzü: mobil menü, asistan örnekleri, tarih alanları
(function () {
    'use strict';

    // Mobil menü aç/kapa
    var toggle = document.querySelector('[data-nav-toggle]');
    var nav = toggle && document.getElementById(toggle.getAttribute('aria-controls'));
    if (toggle && nav) {
        toggle.addEventListener('click', function () {
            var open = nav.classList.toggle('is-open');
            toggle.setAttribute('aria-expanded', open ? 'true' : 'false');
        });
        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape' && nav.classList.contains('is-open')) {
                nav.classList.remove('is-open');
                toggle.setAttribute('aria-expanded', 'false');
                toggle.focus();
            }
        });
    }

    // Örnek isteğe tıklayınca asistan kutusuna yaz
    document.querySelectorAll('[data-example]').forEach(function (button) {
        button.addEventListener('click', function () {
            var input = button.closest('form').querySelector('input[name="q"]');
            input.value = button.textContent.trim();
            input.focus();
        });
    });

    // Asistan cevabı birkaç saniye sürebilir: beklerken butonda gösterge, çift gönderim yok
    document.querySelectorAll('[data-assistant]').forEach(function (form) {
        var submit = form.querySelector('[type="submit"]');
        form.addEventListener('submit', function (e) {
            if (submit.classList.contains('is-loading')) { e.preventDefault(); return; }
            submit.classList.add('is-loading');
        });
        // Tarayıcının geri tuşuyla dönülünce gösterge takılı kalmasın
        window.addEventListener('pageshow', function () { submit.classList.remove('is-loading'); });
    });

    // Sağ alttaki asistan paneli
    var dock = document.querySelector('[data-assistant-dock]');
    if (dock) {
        dock.addEventListener('toggle', function () {
            if (dock.open) dock.querySelector('input[name="q"]').focus();
        });
        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape' && dock.open) {
                dock.open = false;
                dock.querySelector('summary').focus();
            }
        });
        document.addEventListener('click', function (e) {
            if (dock.open && !dock.contains(e.target)) dock.open = false;
        });

        // Ana sayfada girişteki asistan görünürken ikinci bir asistan gösterme
        var hero = document.querySelector('[data-assistant-hero]');
        if (hero && 'IntersectionObserver' in window) {
            dock.classList.add('is-hidden');
            new IntersectionObserver(function (entries) {
                var visible = entries[entries.length - 1].isIntersecting;
                if (visible) dock.open = false;
                dock.classList.toggle('is-hidden', visible);
            }).observe(hero);
        }
    }

    // Çıkış tarihi girişten önce seçilemesin; giriş değişince en erken çıkış = ertesi gün
    document.querySelectorAll('[data-checkin]').forEach(function (checkIn) {
        var checkOut = checkIn.form && checkIn.form.querySelector('[data-checkout]');
        if (!checkOut) return;

        checkIn.addEventListener('change', function () {
            if (!checkIn.value) return;
            var next = new Date(checkIn.value + 'T00:00:00');
            next.setDate(next.getDate() + 1);
            var min = next.getFullYear() + '-' + String(next.getMonth() + 1).padStart(2, '0') + '-' + String(next.getDate()).padStart(2, '0');
            checkOut.min = min;
            if (checkOut.value && checkOut.value < min) checkOut.value = min;
        });
    });

    // Sıralama değişince formu hemen gönder (JS yoksa <noscript> butonu var)
    document.querySelectorAll('[data-autosubmit]').forEach(function (select) {
        select.addEventListener('change', function () { select.form.submit(); });
    });

    // Filtre paneli: masaüstünde hep açık; dar ekranda kapalı başlar, başlığa tıklayınca açılır
    var filters = document.querySelector('[data-filters]');
    if (filters) {
        var narrow = window.matchMedia('(max-width: 900px)');
        var sync = function () { filters.open = !narrow.matches; };
        sync();
        narrow.addEventListener('change', sync);
        filters.querySelector('summary').addEventListener('click', function (e) {
            if (!narrow.matches) e.preventDefault();
        });
    }
})();
