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

// Donation page (DESIGN 6.12, TASKS P3-03): the quick amount buttons, the live total and submit label, the
// card formatting, the no-cause category filter, and the collapsed summary on mobile. Progressive: with
// no JavaScript the amount is typed in the field, the card is validated on the server, and the summary
// stays expanded.
(function () {
    "use strict";

    Array.prototype.forEach.call(document.querySelectorAll("[data-ga-donation]"), function (form) {
        var amountInput = form.querySelector("[data-ga-amount-input]");
        var presets = Array.prototype.slice.call(form.querySelectorAll("[data-ga-amount]"));
        var submit = form.querySelector("[data-ga-submit]");
        var totals = document.querySelectorAll("[data-ga-total]");
        var summaryAmount = document.querySelector("[data-ga-summary-amount]");

        var formatMoney = function (value) {
            return "Rs. " + Math.round(value).toLocaleString("en-US");
        };

        var syncAmount = function () {
            var value = amountInput ? Math.round(Number(amountInput.value)) : 0;
            var valid = isFinite(value) && value > 0;
            var text = formatMoney(valid ? value : 0);

            if (submit) {
                submit.textContent = valid ? "Donate " + text : "Donate";
            }

            Array.prototype.forEach.call(totals, function (node) {
                node.textContent = text;
            });

            if (summaryAmount) {
                summaryAmount.textContent = text;
            }

            presets.forEach(function (preset) {
                var selected = valid
                    && Math.round(Number(preset.getAttribute("data-ga-amount"))) === value;
                preset.classList.toggle("is-selected", selected);
                preset.setAttribute("aria-pressed", selected ? "true" : "false");
            });
        };

        presets.forEach(function (preset) {
            preset.addEventListener("click", function () {
                if (!amountInput) {
                    return;
                }

                amountInput.value = preset.getAttribute("data-ga-amount");
                syncAmount();
            });
        });

        if (amountInput) {
            amountInput.addEventListener("input", syncAmount);
        }

        syncAmount();

        // Card number: digits only, grouped in fours.
        var card = form.querySelector("[data-ga-card-number]");
        if (card) {
            card.addEventListener("input", function () {
                var digits = card.value.replace(/\D/g, "").slice(0, 19);
                card.value = digits.replace(/(.{4})/g, "$1 ").trim();
            });
        }

        // Expiry: digits only, with the slash after the month.
        var expiry = form.querySelector("[data-ga-expiry]");
        if (expiry) {
            expiry.addEventListener("input", function () {
                var digits = expiry.value.replace(/\D/g, "").slice(0, 4);
                expiry.value = digits.length > 2
                    ? digits.slice(0, 2) + "/" + digits.slice(2)
                    : digits;
            });
        }

        // CVV: digits only.
        var cvv = form.querySelector("[data-ga-cvv]");
        if (cvv) {
            cvv.addEventListener("input", function () {
                cvv.value = cvv.value.replace(/\D/g, "").slice(0, 4);
            });
        }

        // No-cause mode: the category select narrows the cause options. Every cause stays available
        // without JavaScript, because the server only ever trusts the posted cause id.
        var category = form.querySelector("[data-ga-category]");
        var causeSelect = form.querySelector("[data-ga-cause-select]");
        var summaryCause = document.querySelector("[data-ga-summary-cause]");
        var summaryNgo = document.querySelector("[data-ga-summary-ngo]");

        if (category && causeSelect) {
            var causeOptions = Array.prototype.slice.call(
                causeSelect.querySelectorAll("option[data-category]"));

            category.addEventListener("change", function () {
                var wanted = category.value;
                causeOptions.forEach(function (option) {
                    var matches = !wanted || option.getAttribute("data-category") === wanted;
                    option.hidden = !matches;
                    option.disabled = !matches;
                });
                causeSelect.value = "";
            });
        }

        if (causeSelect && summaryCause) {
            causeSelect.addEventListener("change", function () {
                var option = causeSelect.options[causeSelect.selectedIndex];
                var chosen = causeSelect.value && option;
                summaryCause.textContent = chosen ? option.getAttribute("data-name") : "No cause selected";
                if (summaryNgo) {
                    summaryNgo.textContent = chosen ? option.getAttribute("data-ngo") : "Choose a cause to continue";
                }
            });
        }

        // The summary is a collapsed panel on mobile and a plain sticky card on desktop (DESIGN 6.12).
        var summary = document.querySelector("[data-ga-summary]");
        if (summary) {
            var compact = window.matchMedia("(max-width: 991.98px)");
            var syncSummary = function () {
                if (compact.matches) {
                    summary.removeAttribute("open");
                } else {
                    summary.setAttribute("open", "");
                }
            };

            syncSummary();

            if (compact.addEventListener) {
                compact.addEventListener("change", syncSummary);
            } else if (compact.addListener) {
                compact.addListener(syncSummary);
            }
        }
    });
})();

// Cause Details amount control (DESIGN 6.11, TASKS P3-02). The preset pills and the custom amount field
// only rewrite the donate link's amount and label, so the page still works without JavaScript: the link
// then opens the donation page with the first preset, exactly as the server rendered it.
(function () {
    "use strict";

    Array.prototype.forEach.call(document.querySelectorAll("[data-ga-amount-picker]"), function (picker) {
        var link = picker.querySelector("[data-ga-donate]");
        var custom = picker.querySelector("[data-ga-custom-amount]");
        var presets = Array.prototype.slice.call(picker.querySelectorAll("[data-ga-preset]"));
        if (!link) {
            return;
        }

        // The base is the donation URL with only the cause attached; the amount is appended below.
        var base = link.getAttribute("data-ga-donate-base") || "";
        var fallback = presets.length > 0 ? presets[0] : null;

        var formatMoney = function (amount) {
            return "Rs. " + Math.round(amount).toLocaleString("en-US");
        };

        var apply = function (amount) {
            var value = Math.round(Number(amount));

            if (!isFinite(value) || value <= 0) {
                link.textContent = "Donate";
                link.setAttribute("href", base);
                return;
            }

            link.textContent = "Donate " + formatMoney(value);
            link.setAttribute("href", base + (base.indexOf("?") >= 0 ? "&" : "?") + "amount=" + value);
        };

        presets.forEach(function (preset) {
            preset.addEventListener("change", function () {
                if (!preset.checked) {
                    return;
                }
                if (custom) {
                    custom.value = "";
                }
                apply(preset.value);
            });
        });

        if (custom) {
            custom.addEventListener("input", function () {
                if (custom.value) {
                    // A typed amount wins over the pills; clearing it returns to the first preset.
                    presets.forEach(function (preset) {
                        preset.checked = false;
                    });
                } else if (fallback) {
                    fallback.checked = true;
                }

                apply(custom.value || (fallback ? fallback.value : 0));
            });
        }
    });
})();

// NGO Details in-page links (DESIGN 6.7, TASKS P3-05). The five links are real anchors and the page
// works without JavaScript; this block only keeps the section in view highlighted in the sticky row.
// The offset is the row's own bottom edge, so it follows the navbar at every width.
(function () {
    var nav = document.querySelector("[data-ga-ngo-sections]");

    if (!nav) {
        return;
    }

    var links = Array.prototype.slice.call(nav.querySelectorAll("a[href^='#']"));
    var sections = links
        .map(function (link) {
            return document.getElementById(link.getAttribute("href").slice(1));
        })
        .filter(function (section) {
            return !!section;
        });

    if (!sections.length) {
        return;
    }

    var setCurrent = function (id) {
        links.forEach(function (link) {
            var isCurrent = link.getAttribute("href") === "#" + id;
            link.classList.toggle("is-current", isCurrent);

            if (isCurrent) {
                link.setAttribute("aria-current", "location");
            } else {
                link.removeAttribute("aria-current");
            }
        });
    };

    var update = function () {
        var offset = nav.getBoundingClientRect().bottom + 16;
        var current = sections[0];

        sections.forEach(function (section) {
            if (section.getBoundingClientRect().top <= offset) {
                current = section;
            }
        });

        // The last section can be shorter than the viewport; at the end of the page it wins.
        if (window.innerHeight + window.scrollY >= document.documentElement.scrollHeight - 2) {
            current = sections[sections.length - 1];
        }

        setCurrent(current.id);
    };

    var scheduled = false;

    var schedule = function () {
        if (scheduled) {
            return;
        }

        scheduled = true;
        window.requestAnimationFrame(function () {
            scheduled = false;
            update();
        });
    };

    window.addEventListener("scroll", schedule, { passive: true });
    window.addEventListener("resize", schedule);
    update();
})();
