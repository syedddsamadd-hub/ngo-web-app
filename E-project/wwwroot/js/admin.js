// Give-AID Admin area behaviour: the off-canvas navigation drawer of DESIGN 8.2.
// Loaded by the Admin layout only, after site.js. It is a plain external file on purpose: the security
// policy is script-src 'self', so inline scripts and inline event attributes are not allowed.
//
// The drawer is the sidebar below 992px. It closes on Esc, on an outside tap, and on a link tap; the
// dimming layer uses --color-overlay-soft; and focus stays inside the drawer while it is open. Without
// JavaScript the drawer stays closed and the sidebar links are still reachable from the page content.
(function () {
    "use strict";

    var drawer = document.querySelector("[data-ga-admin-nav]");
    var toggle = document.querySelector("[data-ga-admin-toggle]");
    var scrim = document.querySelector("[data-ga-admin-scrim]");

    if (!drawer || !toggle) {
        return;
    }

    // The desktop breakpoint of DESIGN 8.2.
    var desktop = window.matchMedia("(min-width: 992px)");

    var FOCUSABLE = "a[href], button:not([disabled]), input:not([disabled]), select:not([disabled]), " +
        "textarea:not([disabled]), [tabindex]:not([tabindex='-1'])";

    // The element that opened the drawer, so closing it can put focus back.
    var opener = null;

    function isOpen() {
        return drawer.classList.contains("is-open");
    }

    // The focusable items inside the drawer that are actually visible.
    function focusable() {
        return Array.prototype.filter.call(drawer.querySelectorAll(FOCUSABLE), function (element) {
            return element.offsetParent !== null;
        });
    }

    function setOpen(open) {
        drawer.classList.toggle("is-open", open);
        toggle.setAttribute("aria-expanded", open ? "true" : "false");
        document.documentElement.classList.toggle("ga-admin-drawer-open", open);

        if (scrim) {
            scrim.hidden = !open;
        }

        if (!open) {
            return;
        }

        opener = document.activeElement;
        var first = focusable()[0];
        if (first) {
            first.focus();
        }
    }

    // Closing returns focus to the trigger; a link tap moves to the next page instead.
    function close(returnFocus) {
        var target = opener;
        setOpen(false);
        if (returnFocus && target && typeof target.focus === "function") {
            target.focus();
        }
    }

    toggle.addEventListener("click", function () {
        if (isOpen()) {
            close(true);
            return;
        }
        setOpen(true);
    });

    if (scrim) {
        scrim.addEventListener("click", function () {
            close(true);
        });
    }

    // Tapping a link inside the drawer closes it (DESIGN 8.2).
    drawer.addEventListener("click", function (event) {
        if (desktop.matches || !isOpen()) {
            return;
        }
        if (event.target.closest("a")) {
            close(false);
        }
    });

    // Esc closes the drawer; Tab keeps focus inside it while it is open.
    document.addEventListener("keydown", function (event) {
        if (!isOpen() || desktop.matches) {
            return;
        }

        if (event.key === "Escape" || event.key === "Esc") {
            event.preventDefault();
            close(true);
            return;
        }

        if (event.key !== "Tab") {
            return;
        }

        var items = focusable();
        if (!items.length) {
            return;
        }

        var first = items[0];
        var last = items[items.length - 1];
        var active = document.activeElement;
        var inside = drawer.contains(active);

        if (event.shiftKey && (!inside || active === first)) {
            event.preventDefault();
            last.focus();
        } else if (!event.shiftKey && (!inside || active === last)) {
            event.preventDefault();
            first.focus();
        }
    });

    // Returning to the desktop layout closes the drawer: the fixed sidebar takes over.
    var onBreakpoint = function (event) {
        if (event.matches) {
            setOpen(false);
        }
    };

    if (desktop.addEventListener) {
        desktop.addEventListener("change", onBreakpoint);
    } else if (desktop.addListener) {
        desktop.addListener(onBreakpoint);
    }
})();
