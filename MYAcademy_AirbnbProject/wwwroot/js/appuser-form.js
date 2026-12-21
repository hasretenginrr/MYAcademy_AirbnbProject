// Müşteri oluştur / düzenle formları: canlı önizleme + (düzenlemede) değişiklik takibi
(function () {
    "use strict";

    var $ = function (id) { return document.getElementById(id); };
    var form = $("appUserForm");
    var firstIn = $("FirstName"), lastIn = $("LastName"), emailIn = $("Email"),
        countryIn = $("Country"), activeIn = $("IsActive");
    if (!form || !firstIn || !lastIn || !emailIn || !countryIn || !activeIn) return;

    // --- Önizleme ---
    function setText(el, value, fallback) {
        var v = (value || "").trim();
        el.textContent = v || fallback;
        el.classList.toggle("is-placeholder", !v);
    }

    function syncPreview() {
        var first = firstIn.value.trim(), last = lastIn.value.trim();
        var initials = (first.charAt(0) + last.charAt(0)).toLocaleUpperCase("tr-TR");

        $("pvInitials").textContent = initials || "?";
        setText($("pvName"), (first + " " + last).trim(), T("Ad Soyad"));
        setText($("pvEmail"), emailIn.value, T("E-posta"));
        setText($("pvCountry"), countryIn.value, T("Ülke"));
        $("pvStatus").innerHTML = activeIn.checked
            ? '<span class="badge b-ok">' + T("Aktif") + '</span>'
            : '<span class="badge b-done">' + T("Pasif") + '</span>';
    }

    form.addEventListener("input", syncPreview);
    form.addEventListener("change", syncPreview);
    syncPreview();

    // --- Değişiklik takibi: sadece <form data-track-changes> (düzenleme sayfası) ---
    if (!form.hasAttribute("data-track-changes")) return;

    var saveBtn = $("saveBtn"), resetBtn = $("resetBtn");
    var fields = Array.prototype.slice.call(form.querySelectorAll(".cc-input, input[type=checkbox]"));
    var valueOf = function (el) { return el.type === "checkbox" ? el.checked : el.value; };

    var original = new Map();
    fields.forEach(function (el) { original.set(el, valueOf(el)); });

    var dirty = false;
    function checkDirty() {
        dirty = false;
        fields.forEach(function (el) {
            var changed = valueOf(el) !== original.get(el);
            if (el.type !== "checkbox") el.classList.toggle("is-changed", changed);
            if (changed) dirty = true;
        });
        form.classList.toggle("is-dirty", dirty);
        saveBtn.disabled = !dirty;
        resetBtn.disabled = !dirty;
    }

    form.addEventListener("input", checkDirty);
    form.addEventListener("change", checkDirty);

    // Geri Al: alanları ilk hâline döndür
    resetBtn.addEventListener("click", function () {
        fields.forEach(function (el) {
            if (el.type === "checkbox") el.checked = original.get(el);
            else el.value = original.get(el);
        });
        syncPreview();
        checkDirty();
    });

    // Kaydedilmemiş değişiklik varken sayfadan çıkılırsa uyar (kaydetme ve silme hariç)
    var leaving = false;
    document.addEventListener("submit", function (e) { if (!e.defaultPrevented) leaving = true; });
    window.addEventListener("beforeunload", function (e) {
        if (dirty && !leaving) { e.preventDefault(); e.returnValue = ""; }
    });

    checkDirty();
})();
