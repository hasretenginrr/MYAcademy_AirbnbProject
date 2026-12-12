// Yönetim paneli liste sayfaları için ortak davranışlar
(function () {
    "use strict";

    // 1) Onay isteyen formlar: <form data-confirm="Silinsin mi?">
    document.querySelectorAll("form[data-confirm]").forEach(function (form) {
        form.addEventListener("submit", function (e) {
            if (!window.confirm(form.getAttribute("data-confirm"))) {
                e.preventDefault();
            }
        });
    });

    // 2) Tablo araması: <input data-table-search> + <tr data-search="..."> satırları
    var input = document.querySelector("[data-table-search]");
    if (!input) return;

    var rows = document.querySelectorAll("tr[data-search]");
    var noMatch = document.getElementById("noMatchRow");
    var normalize = function (s) { return (s || "").toLocaleLowerCase("tr-TR").trim(); };

    input.addEventListener("input", function () {
        var q = normalize(input.value);
        var visible = 0;

        rows.forEach(function (tr) {
            var show = !q || normalize(tr.getAttribute("data-search")).indexOf(q) !== -1;
            tr.hidden = !show;
            if (show) visible++;
        });

        if (noMatch) noMatch.hidden = visible !== 0;
    });
})();
