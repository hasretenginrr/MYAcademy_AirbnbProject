// Bölge oluştur / düzenle formları: canlı önizleme + (düzenlemede) değişiklik takibi
(function () {
    "use strict";

    var $ = function (id) { return document.getElementById(id); };
    var form = $("districtForm");
    var nameIn = $("DistrictName"), descIn = $("Description"),
        imgIn = $("ImageUrl"), activeIn = $("IsActive");
    if (!form || !nameIn || !descIn || !imgIn || !activeIn) return;

    var pvImg = $("pvImg"), pvWrap = $("pvImgWrap"), pvImgText = $("pvImgText");
    var IMG_HINT = T("Görsel URL'si girildiğinde burada görünür");

    // --- Önizleme ---
    function setText(el, value, fallback) {
        var v = (value || "").trim();
        el.textContent = v || fallback;
        el.classList.toggle("is-placeholder", !v);
    }

    function syncImg() {
        var url = imgIn.value.trim();
        if (!/^https?:\/\//i.test(url)) {
            pvWrap.classList.remove("has-img");
            pvImg.removeAttribute("src");
            pvImgText.textContent = url ? T("Geçerli bir http(s) adresi girin") : IMG_HINT;
            return;
        }
        pvImgText.textContent = T("Yükleniyor…");
        pvImg.src = url;
    }
    pvImg.addEventListener("load", function () { pvWrap.classList.add("has-img"); });
    pvImg.addEventListener("error", function () {
        pvWrap.classList.remove("has-img");
        pvImgText.textContent = T("Görsel yüklenemedi, adresi kontrol edin");
    });

    function syncPreview() {
        setText($("pvName"), nameIn.value, T("Bölge adı"));
        setText($("pvDesc"), descIn.value, T("Açıklama burada görünecek."));
        $("descCount").textContent = descIn.value.length;
        $("pvStatus").innerHTML = activeIn.checked
            ? '<span class="badge b-ok">' + T("Aktif") + '</span>'
            : '<span class="badge b-done">' + T("Pasif") + '</span>';
    }

    var imgTimer;
    imgIn.addEventListener("input", function () { clearTimeout(imgTimer); imgTimer = setTimeout(syncImg, 400); });
    form.addEventListener("input", syncPreview);
    form.addEventListener("change", syncPreview);
    syncImg();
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
        syncImg();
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
