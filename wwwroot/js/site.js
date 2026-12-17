// Home page only: filter projects by category without reloading, and reveal rows one after another.
// Without JavaScript the filter chips are normal links (/?category=Web) and the server hides the rest.
(function () {
    const rows = Array.from(document.querySelectorAll('.project'));
    if (rows.length === 0) {
        return;
    }

    const chips = Array.from(document.querySelectorAll('.chip'));
    const status = document.getElementById('filter-status');

    // Fade the visible rows in one by one. Removing the class first restarts the animation.
    function reveal() {
        rows.forEach(function (row) { row.classList.remove('is-in'); });
        void document.body.offsetHeight; // force a reflow so the browser notices the reset

        rows.filter(function (row) { return !row.hidden; }).forEach(function (row, index) {
            row.style.setProperty('--d', index);
            row.classList.add('is-in');
        });
    }

    function applyFilter(category) {
        rows.forEach(function (row) {
            row.hidden = category !== '' && row.dataset.category !== category;
        });

        chips.forEach(function (chip) {
            if (chip.dataset.category === category) {
                chip.setAttribute('aria-current', 'true');
            } else {
                chip.removeAttribute('aria-current');
            }
        });

        const count = rows.filter(function (row) { return !row.hidden; }).length;
        const label = category === '' ? 'all categories' : category;
        status.textContent = 'Showing ' + count + (count === 1 ? ' project' : ' projects') + ' in ' + label + '.';

        reveal();
    }

    chips.forEach(function (chip) {
        chip.addEventListener('click', function (event) {
            event.preventDefault();
            const category = chip.dataset.category;
            applyFilter(category);

            // Keep the address bar shareable: /?category=Web
            const url = category === '' ? window.location.pathname : '?category=' + encodeURIComponent(category);
            history.replaceState(null, '', url);
        });
    });

    reveal();
})();
