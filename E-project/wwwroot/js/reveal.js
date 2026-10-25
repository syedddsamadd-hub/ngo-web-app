/*
 * Home scroll reveal (owner request, 24 Oct 2026).
 *
 * Loaded in <head> so the "ga-js" class is present before the first paint: the CSS hides the
 * marked sections only when that class exists, so without JavaScript every section stays visible.
 * Each marked element is revealed once as it enters the viewport, using opacity and transform only
 * (no layout shift). The CSS keeps everything visible under prefers-reduced-motion, and a fallback
 * shows the content if the observer never gets a chance to run.
 */
(function () {
    var root = document.documentElement;

    root.classList.add("ga-js");

    if (!("IntersectionObserver" in window)) {
        root.classList.add("ga-reveal-fallback");
        return;
    }

    // If the observer setup below never completes (for example a later script error), the content
    // still appears instead of staying hidden. The timer is cleared as soon as the observer runs.
    var fallback = window.setTimeout(function () {
        root.classList.add("ga-reveal-fallback");
    }, 4000);

    document.addEventListener("DOMContentLoaded", function () {
        var nodes = document.querySelectorAll("[data-ga-reveal], [data-ga-reveal-group]");

        if (nodes.length === 0) {
            window.clearTimeout(fallback);
            return;
        }

        var observer = new IntersectionObserver(function (entries) {
            Array.prototype.forEach.call(entries, function (entry) {
                if (!entry.isIntersecting) {
                    return;
                }

                entry.target.classList.add("is-visible");
                observer.unobserve(entry.target);
            });
        }, {
            threshold: 0.08,
            rootMargin: "0px 0px -6% 0px"
        });

        Array.prototype.forEach.call(nodes, function (node) {
            observer.observe(node);
        });

        window.clearTimeout(fallback);
    });
})();
