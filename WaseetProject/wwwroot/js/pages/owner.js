(function () {
    "use strict";

    function init() {
        var type = document.getElementById("ListingType");
        var field = document.getElementById("RentPeriodField");
        var period = document.getElementById("RentPeriod");
        if (!type || !field || !period) return;

        function sync() {
            var isRent = type.value === "Rent";
            field.hidden = !isRent;
            if (!isRent) period.value = "";
        }

        type.addEventListener("change", sync);
        sync();
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", init);
    } else {
        init();
    }
})();
