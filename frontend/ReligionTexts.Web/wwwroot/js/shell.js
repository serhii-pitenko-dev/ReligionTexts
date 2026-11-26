// Focus hooks of the app shell (UI_UX_GUIDELINES §7, §15). They only move focus or report it; they never cancel or
// intercept an event.
(function () {
    "use strict";

    // Wider than this, the navigation is in the header; narrower, it is a temporary drawer (§14).
    var docked = window.matchMedia("(min-width: 1280px)");
    var pendingHeading = null;
    var drawerWatch = null;

    function displayed(element) {
        return element.isConnected && element.getClientRects().length > 0;
    }

    function focusElement(element) {
        if (!element.hasAttribute("tabindex")) {
            element.setAttribute("tabindex", "-1");
        }
        element.focus({ preventScroll: true });
    }

    function cancelHeadingFocus() {
        if (pendingHeading) {
            pendingHeading();
            pendingHeading = null;
        }
    }

    // After a navigation the page heading gets focus, as FocusOnNavigate does. A page that renders its heading only
    // after loading data (the reader) gets it when the heading appears, unless focus has moved on by then: the heading
    // takes focus only from the element that had it at navigation time, from the body, or from an element that was
    // removed or hidden. Waiting ends when the heading appears, at the next navigation, on disposal, or after 15 s.
    function focusHeading(selector) {
        cancelHeadingFocus();
        var heading = document.querySelector(selector);
        if (heading) {
            focusElement(heading);
            return;
        }

        var before = document.activeElement;
        var observer = new MutationObserver(check);
        var timer = window.setTimeout(stop, 15000);

        function stop() {
            observer.disconnect();
            window.clearTimeout(timer);
            if (pendingHeading === stop) {
                pendingHeading = null;
            }
        }

        function check() {
            var found = document.querySelector(selector);
            if (!found) {
                return;
            }

            var active = document.activeElement;
            if (!active || active === document.body || active === before || !displayed(active)) {
                focusElement(found);
            }

            stop();
        }

        pendingHeading = stop;
        observer.observe(document.body, { childList: true, subtree: true });
    }

    // While the temporary drawer is open: focus that leaves it for another element (Tab past either end) closes it, and
    // so does widening the window to the layout with the navigation in the header. The trigger is excluded, because its
    // own click toggles the drawer. Focus that goes nowhere (a click on the backdrop, the window losing focus) is left
    // to the click handlers.
    function watchDrawer(nav, trigger, dotNet) {
        unwatchDrawer();

        function onFocusOut(e) {
            var next = e.relatedTarget;
            if (next && !nav.contains(next) && !(trigger && trigger.contains(next))) {
                dotNet.invokeMethodAsync("CloseDrawer");
            }
        }

        function onDocked(e) {
            if (e.matches) {
                dotNet.invokeMethodAsync("CloseDrawer");
            }
        }

        nav.addEventListener("focusout", onFocusOut);
        docked.addEventListener("change", onDocked);
        drawerWatch = function () {
            nav.removeEventListener("focusout", onFocusOut);
            docked.removeEventListener("change", onDocked);
        };
    }

    function unwatchDrawer() {
        if (drawerWatch) {
            drawerWatch();
            drawerWatch = null;
        }
    }

    window.rtShell = {
        focusHeading: focusHeading,
        cancelHeadingFocus: cancelHeadingFocus,
        watchDrawer: watchDrawer,
        unwatchDrawer: unwatchDrawer,
        focusFirstLink: function (nav) {
            var link = nav.querySelector("a[href]");
            if (link) {
                link.focus();
            }
        },
        // Moves focus to an element and brings it into view at the given block position ("start" or "center"), not
        // just to the edge of the window as focus() alone does. Used by the notes of the demonstration page.
        focusAt: function (element, block) {
            if (element) {
                element.focus({ preventScroll: true });
                element.scrollIntoView({ block: block });
            }
        }
    };

    // The chapter transcription of a witness (M09 stage 4) opens at the verse it was asked for: that row gets focus and is
    // brought to the middle of the window, so the verse and the text around it are in view.
    window.rtWitness = {
        focusRow: function (id) {
            var row = document.getElementById(id);
            if (row) {
                row.focus({ preventScroll: true });
                row.scrollIntoView({ block: "center" });
            }
        }
    };
})();
