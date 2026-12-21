// "Türkçeden çevir (AI)": formdaki Türkçe alanları sunucuya gönderir, dönen çevirileri En/De alanlarına yazar.
// Kayıt yapmaz; admin kontrol edip formu kendisi kaydeder. Partial birden çok kez yüklense de bir kez bağlanır.
(function () {
    "use strict";
    if (window.__aiTranslateBound) return;
    window.__aiTranslateBound = true;

    var t = window.T || function (s) { return s; };

    document.addEventListener("click", function (e) {
        var btn = e.target.closest("[data-ai-translate-btn]");
        if (!btn) return;

        var box = btn.closest("[data-ai-translate]");
        var form = btn.closest("form");
        var status = box.querySelector("[data-ai-translate-status]");
        var fields = box.getAttribute("data-ai-translate").split(",").map(function (s) { return s.trim(); });

        var pairs = fields.map(function (name) {
            return { source: form.querySelector("#" + name), en: form.querySelector("#" + name + "En"), de: form.querySelector("#" + name + "De") };
        }).filter(function (p) { return p.source && p.en && p.de && p.source.value.trim(); });

        function show(message, cls) {
            status.textContent = message;
            status.classList.remove("is-error", "is-ok");
            if (cls) status.classList.add(cls);
        }

        if (!pairs.length) { show(t("Önce Türkçe alanları doldurun."), "is-error"); return; }

        var filled = pairs.some(function (p) { return p.en.value.trim() || p.de.value.trim(); });
        if (filled && !confirm(t("Mevcut İngilizce ve Almanca metinlerin üzerine yazılacak. Devam edilsin mi?"))) return;

        var token = form.querySelector('input[name="__RequestVerificationToken"]');
        btn.disabled = true;
        show(t("Çevriliyor…"));

        fetch(box.getAttribute("data-url"), {
            method: "POST",
            credentials: "same-origin",
            headers: { "Content-Type": "application/json", "RequestVerificationToken": token ? token.value : "" },
            body: JSON.stringify({ texts: pairs.map(function (p) { return p.source.value.trim(); }) })
        })
            .then(function (r) { if (!r.ok) throw new Error(r.status); return r.json(); })
            .then(function (data) {
                if (!data.success) { show(data.error || t("Çeviri yapılamadı."), "is-error"); return; }
                pairs.forEach(function (p, i) {
                    p.en.value = data.items[i].en;
                    p.de.value = data.items[i].de;
                    p.en.dispatchEvent(new Event("input", { bubbles: true }));
                    p.de.dispatchEvent(new Event("input", { bubbles: true }));
                });
                // Ev formunda çeviri bölümü kapalıysa aç
                var details = pairs[0].en.closest("details");
                if (details) details.open = true;
                show(t("Çeviriler yazıldı. Kontrol edip kaydedin."), "is-ok");
            })
            .catch(function () { show(t("Çeviri isteği gönderilemedi. Sayfayı yenileyip tekrar deneyin."), "is-error"); })
            .finally(function () { btn.disabled = false; });
    });
})();
