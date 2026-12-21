(function () {
    "use strict";

    var form = document.getElementById("reservationForm");
    if (!form) return;

    var houseSelect = form.querySelector("[data-house-select]");
    var checkIn = form.querySelector("[data-check-in]");
    var checkOut = form.querySelector("[data-check-out]");
    var guestCount = form.querySelector("[data-guest-count]");

    var $ = function (id) { return document.getElementById(id); };
    var euro = function (n) { return n.toLocaleString(window.STAYORA_LOCALE || "tr-TR", { maximumFractionDigits: 2 }) + " €"; };
    var DAY = 24 * 60 * 60 * 1000;

    function selectedHouse() {
        if (houseSelect) {
            var option = houseSelect.selectedOptions[0];
            if (!option || !option.value) return null;
            return { price: parseFloat(option.dataset.price), capacity: parseInt(option.dataset.capacity, 10) };
        }
        return { price: parseFloat(form.dataset.price), capacity: null };
    }

    function nights() {
        if (!checkIn.value || !checkOut.value) return null;
        return Math.round((Date.parse(checkOut.value) - Date.parse(checkIn.value)) / DAY);
    }

    function update() {
        var house = selectedHouse();
        var n = nights();
        var warning = "";

        if (checkIn.value) checkOut.min = checkIn.value;

        $("sumPrice").textContent = house && house.price > 0 ? euro(house.price) : "—";
        $("sumNights").textContent = n !== null && n > 0 ? T("{0} gece", n) : "—";
        $("sumTotal").textContent = house && n > 0 ? euro(house.price * n) : "—";

        if (n !== null && n <= 0) warning = T("Çıkış tarihi giriş tarihinden sonra olmalı.");
        else if (house && house.capacity && parseInt(guestCount.value, 10) > house.capacity)
            warning = T("Bu konaklama en fazla {0} misafir alabilir.", house.capacity);

        $("sumWarning").textContent = warning;
        $("sumWarning").hidden = !warning;
    }

    [houseSelect, checkIn, checkOut, guestCount].forEach(function (el) {
        if (el) {
            el.addEventListener("change", update);
            el.addEventListener("input", update);
        }
    });

    update();
})();
