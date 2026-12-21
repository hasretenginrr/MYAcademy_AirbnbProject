(function () {
    "use strict";

    var form = document.getElementById("aiAnalyzeForm");
    var target = document.getElementById("aiAnalysisResult");
    if (!form || !target) return;

    var button = form.querySelector("button[type=submit]");
    var label = form.querySelector("[data-ai-label]");
    var idleText = label.textContent;

    function showError(message) {
        target.textContent = "";
        var box = document.createElement("div");
        box.className = "ai-error";
        box.setAttribute("role", "alert");
        box.textContent = message;
        target.appendChild(box);
    }

    form.addEventListener("submit", function (e) {
        e.preventDefault();
        button.disabled = true;
        label.textContent = T("Analiz ediliyor…");
        target.setAttribute("aria-busy", "true");

        fetch(form.action, {
            method: "POST",
            body: new FormData(form),
            headers: { "X-Requested-With": "XMLHttpRequest" }
        })
            .then(function (response) {
                if (response.redirected) {
                    window.location.reload();
                    return null;
                }
                if (!response.ok) throw new Error(String(response.status));
                return response.text();
            })
            .then(function (html) {
                if (html !== null) target.innerHTML = html;
            })
            .catch(function () {
                showError(T("Analiz isteği gönderilemedi. Sayfayı yenileyip tekrar deneyin."));
            })
            .finally(function () {
                button.disabled = false;
                label.textContent = idleText;
                target.removeAttribute("aria-busy");
            });
    });
})();
