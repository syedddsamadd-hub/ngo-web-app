// Give-AID public site behaviour.
// Only the navbar interactions of DESIGN 2.4 live here (the About Us panel, the
// signed-in user menu, and the mobile panel). It is a plain external file on
// purpose: the security policy is script-src 'self', so inline scripts and
// inline event attributes are not allowed.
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
