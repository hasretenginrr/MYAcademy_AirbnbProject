// Konaklama oluştur / düzenle formu: görsel satırları ekle/kaldır, olanak sayacı, canlı önizleme
(function () {
    "use strict";

    var $ = function (id) { return document.getElementById(id); };
    var form = $("houseForm");
    var list = $("imageList"), tpl = $("imageRowTemplate"), addBtn = $("addImageBtn");
    if (!form || !list || !tpl || !addBtn) return;

    var max = parseInt(addBtn.getAttribute("data-max"), 10) || 10;

    // --- Görsel satırları ---
    function rows() { return list.querySelectorAll(".hs-img-row"); }

    function syncAddBtn() { addBtn.disabled = rows().length >= max; }

    addBtn.addEventListener("click", function () {
        if (rows().length >= max) return;
        list.appendChild(tpl.content.cloneNode(true));
        rows()[rows().length - 1].querySelector("input").focus();
        syncAddBtn();
    });

    list.addEventListener("click", function (e) {
        var btn = e.target.closest("[data-remove-image]");
        if (!btn) return;
        var row = btn.closest(".hs-img-row");
        // Son satır silinmez, sadece temizlenir (formda her zaman bir giriş kalsın)
        if (rows().length > 1) row.remove();
        else row.querySelector("input").value = "";
        syncPreview();
        syncAddBtn();
    });

    // --- Olanak sayacı ---
    function syncAmenities() {
        var counter = $("amenityCount");
        if (!counter) return;
        var n = form.querySelectorAll('input[name="AmenityIds"]:checked').length;
        counter.textContent = n ? T("({0} seçili)", n) : "";
    }

    // --- Önizleme ---
    var pvImg = $("pvImg"), pvWrap = $("pvImgWrap"), pvImgText = $("pvImgText");
    var IMG_HINT = T("Kapak görseli burada görünür");
    var lastUrl = null;

    function selectedText(id) {
        var sel = $(id);
        return sel && sel.value ? sel.options[sel.selectedIndex].text : "";
    }

    function setText(el, value, fallback) {
        var v = (value || "").trim();
        el.textContent = v || fallback;
        el.classList.toggle("is-placeholder", !v);
    }

    function syncCover() {
        var first = Array.prototype.map.call(list.querySelectorAll("input"), function (i) { return i.value.trim(); })
            .filter(Boolean)[0] || "";
        if (first === lastUrl) return;
        lastUrl = first;

        if (!/^https?:\/\//i.test(first)) {
            pvWrap.classList.remove("has-img");
            pvImg.removeAttribute("src");
            pvImgText.textContent = first ? T("Geçerli bir http(s) adresi girin") : IMG_HINT;
            return;
        }
        pvImgText.textContent = T("Yükleniyor…");
        pvImg.src = first;
    }
    pvImg.addEventListener("load", function () { pvWrap.classList.add("has-img"); });
    pvImg.addEventListener("error", function () {
        pvWrap.classList.remove("has-img");
        pvImgText.textContent = T("Görsel yüklenemedi, adresi kontrol edin");
    });

    function syncPreview() {
        setText($("pvTitle"), $("Title").value, T("Konaklama başlığı"));

        var meta = [selectedText("CategoryId"), selectedText("DistrictId")].filter(Boolean).join(" · ");
        setText($("pvMeta"), meta, T("Kategori · Bölge"));

        var price = parseInt($("PricePerNight").value, 10);
        $("pvPrice").textContent = price > 0 ? price.toLocaleString(window.STAYORA_LOCALE || "tr-TR") + " €" : "—";
        $("pvGuests").textContent = $("GuestCapacity").value || "—";

        var published = $("IsPublished").checked, featured = $("IsFeatured").checked;
        $("pvStatus").innerHTML =
            (published ? '<span class="badge b-ok">' + T("Yayında") + '</span>' : '<span class="badge b-done">' + T("Taslak") + '</span>') +
            (featured ? ' <span class="badge b-wait">' + T("Öne çıkan") + '</span>' : "");

        syncCover();
        syncAmenities();
    }

    var timer;
    form.addEventListener("input", function () { clearTimeout(timer); timer = setTimeout(syncPreview, 250); });
    form.addEventListener("change", syncPreview);

    syncAddBtn();
    syncPreview();
})();
