// Give-AID public site behaviour.
// Two blocks: the navbar interactions of DESIGN 2.4 (the About Us panel, the signed-in user menu, the
// mobile panel, and the filter bar's panel, which shares the same toggle) and the shared UI patterns of
// DESIGN Section 9 (alerts, toasts, and confirmation modals). It is a plain external file on purpose:
// the security policy is script-src 'self', so inline scripts and inline event attributes are not allowed.
(function () {
    "use strict";

    // Small close delay so moving the pointer between the About Us item and its
    // panel does not flicker (DESIGN 2.4).
    var CLOSE_DELAY = 150;

    var registry = [];

    // Set while Esc returns focus to a trigger, so the focusin hover-open of the
    // About Us item does not immediately reopen the panel it just closed.
    var suppressHoverOpen = false;

    function panelFor(name) {
        return document.querySelector('[data-ga-panel="' + name + '"]');
    }

    function triggerFor(name) {
        return document.querySelector('[data-ga-toggle="' + name + '"]');
    }

    function isOpen(panel) {
        return !!panel && panel.classList.contains("is-open");
    }

    function setOpen(trigger, panel, open) {
        if (!panel) {
            return;
        }
        panel.classList.toggle("is-open", open);
        if (trigger) {
            trigger.setAttribute("aria-expanded", open ? "true" : "false");
        }
    }

    function register(name, options) {
        var trigger = triggerFor(name);
        var panel = panelFor(name);
        if (!trigger || !panel) {
            return;
        }

        var entry = { trigger: trigger, panel: panel };
        registry.push(entry);

        // Click covers mouse, touch, and (for the native buttons) Enter/Space.
        trigger.addEventListener("click", function () {
            setOpen(trigger, panel, !isOpen(panel));
        });

        if (options && options.hover) {
            var host = trigger.closest("[data-ga-about]") || trigger.parentElement;
            var timer = null;

            var open = function () {
                if (suppressHoverOpen) {
                    return;
                }
                window.clearTimeout(timer);
                setOpen(trigger, panel, true);
            };

            var close = function () {
                window.clearTimeout(timer);
                timer = window.setTimeout(function () {
                    setOpen(trigger, panel, false);
                }, CLOSE_DELAY);
            };

            host.addEventListener("pointerenter", open);
            host.addEventListener("pointerleave", close);
            host.addEventListener("focusin", open);
            host.addEventListener("focusout", function (event) {
                if (!host.contains(event.relatedTarget)) {
                    close();
                }
            });
        }
    }

    // Esc closes every open panel and returns focus to its trigger.
    document.addEventListener("keydown", function (event) {
        if (event.key !== "Escape" && event.key !== "Esc") {
            return;
        }
        registry.forEach(function (entry) {
            if (isOpen(entry.panel)) {
                setOpen(entry.trigger, entry.panel, false);
                suppressHoverOpen = true;
                entry.trigger.focus();
                window.setTimeout(function () {
                    suppressHoverOpen = false;
                }, 0);
            }
        });
    });

    // A click outside an open panel closes it.
    document.addEventListener("click", function (event) {
        registry.forEach(function (entry) {
            if (!isOpen(entry.panel)) {
                return;
            }
            if (entry.trigger.contains(event.target) || entry.panel.contains(event.target)) {
                return;
            }
            setOpen(entry.trigger, entry.panel, false);
        });
    });

    register("about", { hover: true });
    register("user");
    register("mobile");
    register("mobile-about");

    // The filter bar's panel uses exactly the same toggle (DESIGN 9.2).
    register("filters");

    // Tapping a link inside the mobile panel closes it (DESIGN 2.4).
    var mobilePanel = panelFor("mobile");
    var mobileTrigger = triggerFor("mobile");
    if (mobilePanel && mobileTrigger) {
        mobilePanel.addEventListener("click", function (event) {
            if (event.target.closest("a")) {
                setOpen(mobileTrigger, mobilePanel, false);
            }
        });
    }

    // Returning to the desktop layout closes anything the compact layout opened.
    var desktop = window.matchMedia("(min-width: 992px)");
    var onBreakpoint = function (event) {
        if (!event.matches) {
            return;
        }
        setOpen(mobileTrigger, mobilePanel, false);
        var aboutMobileTrigger = triggerFor("mobile-about");
        var aboutMobilePanel = panelFor("mobile-about");
        setOpen(aboutMobileTrigger, aboutMobilePanel, false);
    };
    if (desktop.addEventListener) {
        desktop.addEventListener("change", onBreakpoint);
    } else if (desktop.addListener) {
        desktop.addListener(onBreakpoint);
    }
})();

// Shared UI patterns from DESIGN Section 9: inline alerts, toasts, and confirmation modals. The filter
// bar's panel is handled above, because it reuses the navbar toggle. Everything here is progressive:
// without JavaScript an alert simply stays visible, a toast stays until the page changes, and the modal
// stays closed (its trigger is a button, so nothing else happens).
(function () {
    "use strict";

    // --- Inline alerts (DESIGN 9.8) -------------------------------------------
    // The close button takes the alert out of the page; the server renders it again if it is needed.
    document.addEventListener("click", function (event) {
        var button = event.target.closest("[data-ga-alert-close]");
        if (!button) {
            return;
        }

        var alert = button.closest(".ga-alert");
        if (alert) {
            alert.remove();
        }
    });

    // --- Toasts (DESIGN 9.8) --------------------------------------------------
    // A toast with a duration closes itself; the timer pauses while the pointer or the keyboard focus is
    // inside it. A toast without a duration (an error, for example) waits for its close button.
    Array.prototype.forEach.call(document.querySelectorAll("[data-ga-toast]"), function (toast) {
        var closeButton = toast.querySelector("[data-ga-toast-close]");
        if (closeButton) {
            closeButton.addEventListener("click", function () {
                toast.remove();
            });
        }

        var duration = parseInt(toast.getAttribute("data-ga-toast-autoclose") || "", 10);
        if (isNaN(duration) || duration <= 0) {
            return;
        }

        var remaining = duration;
        var startedAt = 0;
        var timer = null;

        var pause = function () {
            if (timer === null) {
                return;
            }

            window.clearTimeout(timer);
            timer = null;
            remaining -= Date.now() - startedAt;
            if (remaining < 0) {
                remaining = 0;
            }
        };

        var resume = function () {
            if (timer !== null || remaining <= 0) {
                return;
            }

            startedAt = Date.now();
            timer = window.setTimeout(function () {
                toast.remove();
            }, remaining);
        };

        resume();
        toast.addEventListener("pointerenter", pause);
        toast.addEventListener("pointerleave", resume);
        toast.addEventListener("focusin", pause);
        toast.addEventListener("focusout", resume);
    });

    // --- Confirmation modals (DESIGN 9.6) -------------------------------------
    // The dialog element itself traps focus, closes on Esc, and returns focus to the trigger; JavaScript
    // only opens and closes it.
    document.addEventListener("click", function (event) {
        var opener = event.target.closest("[data-ga-modal-open]");
        if (opener) {
            event.preventDefault();

            var dialog = document.getElementById(opener.getAttribute("data-ga-modal-open"));
            if (dialog && typeof dialog.showModal === "function") {
                dialog.showModal();
            }
            return;
        }

        var closer = event.target.closest("[data-ga-modal-close]");
        if (!closer) {
            return;
        }

        var open = closer.closest("dialog");
        if (open) {
            open.close();
        }
    });
})();

// Component behaviours for the shared components (TASKS P1-07). Both are progressive: without
// JavaScript the Query Form's maxlength still caps the message, and a submit simply reloads the page.
(function () {
    "use strict";

    // Show/hide password (DESIGN 6.4): the button flips the input type and keeps aria-pressed and
    // its accessible name in step. Used by Register (P2-01), Login (P2-02), and Reset Password
    // (P2-05). The field stays a password input for assistive technology toggles itself; nothing is
    // logged.
    Array.prototype.forEach.call(document.querySelectorAll("[data-ga-password-toggle]"), function (button) {
        var field = document.getElementById(button.getAttribute("data-ga-password-toggle"));
        if (!field) {
            return;
        }

        button.addEventListener("click", function () {
            var show = field.type === "password";
            field.type = show ? "text" : "password";
            button.setAttribute("aria-pressed", show ? "true" : "false");
            button.setAttribute("aria-label", show ? "Hide password" : "Show password");
        });
    });

    // Query Form character counter (DESIGN 6.2): the "{count} / {max}" text follows the textarea value.
    Array.prototype.forEach.call(document.querySelectorAll("[data-ga-counter]"), function (field) {
        var counter = document.querySelector('[data-ga-counter-for="' + field.id + '"]');
        if (!counter) {
            return;
        }

        var max = parseInt(field.getAttribute("maxlength") || "", 10);
        var update = function () {
            var count = field.value ? field.value.length : 0;
            counter.textContent = isNaN(max) ? String(count) : count + " / " + max;
        };

        field.addEventListener("input", update);
        update();
    });

    // Submitting state (DESIGN 6.2 and 9.11): while a form marked data-ga-loading posts, its submit
    // button is disabled and shows the spinner so a slow request cannot be submitted twice.
    document.addEventListener("submit", function (event) {
        var form = event.target;
        if (!form || typeof form.hasAttribute !== "function" || !form.hasAttribute("data-ga-loading")) {
            return;
        }

        var button = form.querySelector('button[type="submit"], input[type="submit"]');
        if (button) {
            button.classList.add("is-loading");
            button.disabled = true;
        }
    });
})();
