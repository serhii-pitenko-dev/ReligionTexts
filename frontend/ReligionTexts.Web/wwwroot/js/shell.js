// Focus hooks of the app shell (UI_UX_GUIDELINES §7, §15). They only move focus or report it; they never cancel or
// intercept an event.
(function () {
    "use strict";

    // From this width the main navigation is in the app bar; narrower, it is the row under the app bar (§14).
    var docked = window.matchMedia("(min-width: 1280px)");
    var pendingHeading = null;
    var menuWatches = new Map();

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

    // While the main navigation's Menu is open: focus that leaves it for another element (Tab past its last link, or
    // Shift+Tab before its button) closes it, and so does a press anywhere outside it or a change between the app-bar
    // navigation and the row under the app bar. The press is only observed: it is not cancelled, so it still acts where it
    // lands. A press on the Menu button is inside, so the button's own click toggles the list. Focus that goes nowhere
    // (the window losing focus) leaves the list open.
    function watchMenu(box, dotNet) {
        unwatchMenu(box);

        function close() {
            unwatchMenu(box);
            dotNet.invokeMethodAsync("CloseMenu");
        }

        function onFocusOut(e) {
            var next = e.relatedTarget;
            if (next && !box.contains(next)) {
                close();
            }
        }

        function onPointerDown(e) {
            if (!box.contains(e.target)) {
                close();
            }
        }

        box.addEventListener("focusout", onFocusOut);
        document.addEventListener("pointerdown", onPointerDown, true);
        docked.addEventListener("change", close);
        menuWatches.set(box, function () {
            box.removeEventListener("focusout", onFocusOut);
            document.removeEventListener("pointerdown", onPointerDown, true);
            docked.removeEventListener("change", close);
        });
    }

    function unwatchMenu(box) {
        var stop = menuWatches.get(box);
        if (stop) {
            menuWatches.delete(box);
            stop();
        }
    }

    window.rtShell = {
        focusHeading: focusHeading,
        cancelHeadingFocus: cancelHeadingFocus,
        watchMenu: watchMenu,
        unwatchMenu: unwatchMenu,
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
