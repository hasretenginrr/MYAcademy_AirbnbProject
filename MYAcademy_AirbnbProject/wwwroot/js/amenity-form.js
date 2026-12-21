// Olanak oluştur / düzenle formlarındaki canlı önizleme
(function () {
    "use strict";

    var $ = function (id) { return document.getElementById(id); };
    var nameIn = $("AmenityName"), nameEnIn = $("AmenityNameEn"),
        iconIn = $("Icon"), activeIn = $("IsActive");

    if (!nameIn || !nameEnIn || !iconIn || !activeIn) return;

    function setText(el, value, fallback) {
        var v = (value || "").trim();
        el.textContent = v || fallback;
        el.classList.toggle("is-placeholder", !v);
    }

    function sync() {
        setText($("pvName"), nameIn.value, T("Olanak adı"));
        setText($("pvNameEn"), nameEnIn.value, "English name");

        var icon = (iconIn.value || "").trim();
        var pvIcon = $("pvIcon");
        pvIcon.textContent = icon || "—";
        pvIcon.classList.toggle("is-empty", !icon);

        $("pvStatus").innerHTML = activeIn.checked
            ? '<span class="badge b-ok">' + T("Aktif") + '</span>'
            : '<span class="badge b-done">' + T("Pasif") + '</span>';
    }

    [nameIn, nameEnIn, iconIn].forEach(function (el) { el.addEventListener("input", sync); });
    activeIn.addEventListener("change", sync);
    sync();
})();
