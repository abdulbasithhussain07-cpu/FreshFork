// FreshFork global scripts: navbar cart badge + image fallback.
(function () {
    'use strict';

    // Fallback image for any food image that fails to load.
    document.addEventListener('error', function (e) {
        var el = e.target;
        if (el && el.tagName === 'IMG' && !el.dataset.fallbackApplied) {
            el.dataset.fallbackApplied = '1';
            el.src = '/images/foods/fallback.svg';
        }
    }, true);

    // Navbar cart badge
    function refreshCartBadge() {
        var badge = document.getElementById('cartBadge');
        if (!badge) return;
        fetch('/Cart/Count', { headers: { 'X-Requested-With': 'XMLHttpRequest' } })
            .then(function (r) { return r.ok ? r.json() : null; })
            .then(function (data) {
                if (!data) return;
                if (data.count > 0) {
                    badge.textContent = data.count;
                    badge.classList.remove('d-none');
                } else {
                    badge.classList.add('d-none');
                }
            })
            .catch(function () { /* offline demo data, ignore */ });
    }

    refreshCartBadge();
})();