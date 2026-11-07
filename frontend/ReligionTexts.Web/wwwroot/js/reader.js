// The reader's passage keys (UI_UX_GUIDELINES §11, RDR-18). While a passage of a reading area has focus, the arrow keys
// Up and Down, Home and End move focus and the selection within the page, and Enter and Space select it. Only these keys,
// without modifiers, on a focused passage are handled. Tab, copying, text selection, Page Up and Page Down keep their
// default, and so does an arrow key at the first or last passage, which scrolls the page as usual.
//
// The research sheet (§14, §15): below 1280 px the research panel opens in a native modal <dialog>. The browser makes the
// rest of the page inert and closes it on Escape. These hooks add a close on a backdrop click and on widening to 1280 px
// (where the panel is beside the text), keep Tab and Shift+Tab inside it, and return focus when it closes: to the button
// that opened it or, when wide, to the panel.
//
// The page buttons (§15): they are below the text, and MudPagination reuses them for other pages, replaces the current
// one and disables Previous or Next at the ends. After a page change, focus in them goes to the page line at the start of
// the new page's text (focusPageLine).
//
// The chapter list (O1): a press outside the open list only closes it. MudBlazor closes it at the press on its overlay
// (pointerdown), and after a tap a touch screen sends the mouse events and the click only then, so without this they
// reached what had been under the overlay: they selected a passage or opened the research sheet.
(function () {
    "use strict";

    // From this width the research panel is beside the text and the sheet is not used (§14).
    var wide = window.matchMedia("(min-width: 1280px)");
    var research = null;

    // Whether focus, or the last press, was in the page buttons. When the focused button is replaced or disabled, the
    // browser drops focus to the body without a focus event, so this still says where it was. And whether the last input
    // was a key rather than a pointer, which decides where a page change leaves the view. Both only listen.
    var pagerFocus = false;
    var keyboardInput = false;
    function notePager(event) {
        pagerFocus = !!(event.target && event.target.closest && event.target.closest(".rt-pagination"));
    }
    document.addEventListener("focusin", notePager);
    document.addEventListener("pointerdown", function (event) {
        keyboardInput = false;
        notePager(event);
    });
    document.addEventListener("keydown", function () {
        keyboardInput = true;
    }, true);

    // The press that closes the open chapter list, by its pointer id, until its mouse events and click have passed. Only
    // these are dropped, so the closing press does not also focus or act on what is under it. A mouse or pen sends them
    // with the release; a touch screen sends them after it, so a touch press ends with its click, or with a scroll
    // (pointercancel) or a long press (contextmenu), which send none. Any new press or key also ends it.
    var dismissal = null;
    window.addEventListener("pointerdown", function (event) {
        var target = event.target;
        dismissal = target && target.classList && target.classList.contains("mud-overlay")
            && document.querySelector(".rt-chapter-select [role='combobox'][aria-expanded='true']") ? event.pointerId : null;
    }, true);
    window.addEventListener("pointerup", function (event) {
        if (dismissal !== null && event.pointerId === dismissal && event.pointerType !== "touch") {
            setTimeout(function () {
                if (dismissal === event.pointerId) {
                    dismissal = null;
                }
            });
        }
    }, true);
    window.addEventListener("pointercancel", function (event) {
        if (event.pointerId === dismissal) {
            dismissal = null;
        }
    }, true);
    window.addEventListener("contextmenu", function () {
        dismissal = null;
    }, true);
    window.addEventListener("keydown", function () {
        dismissal = null;
    }, true);
    function dropDismissal(event) {
        if (dismissal === null || !event.isTrusted) {
            return false;
        }
        event.preventDefault();
        event.stopImmediatePropagation();
        return true;
    }
    window.addEventListener("mousedown", dropDismissal, true);
    window.addEventListener("mouseup", dropDismissal, true);
    window.addEventListener("click", function (event) {
        // A click from a key or assistive technology (detail 0), or from another pointer, is not this press's.
        if (event.detail === 0 || typeof event.pointerId === "number" && event.pointerId !== dismissal) {
            return;
        }
        if (dropDismissal(event)) {
            dismissal = null;
        }
    }, true);

    function displayed(element) {
        return !!element && element.isConnected && element.getClientRects().length > 0;
    }

    function passageOf(area, key) {
        var passages = area.querySelectorAll(".rt-verse[data-passage]");
        for (var i = 0; i < passages.length; i++) {
            if (passages[i].getAttribute("data-passage") === key) {
                return passages[i];
            }
        }
        return null;
    }

    window.rtReader = {
        watchPassages: function (area, dotNet) {
            if (!area || area.rtPassageKeys) {
                return;
            }

            area.rtPassageKeys = function (event) {
                if (event.defaultPrevented || event.altKey || event.ctrlKey || event.metaKey || event.shiftKey || event.isComposing) {
                    return;
                }

                var passage = event.target;
                if (passage.parentElement !== area || !passage.hasAttribute("data-passage")) {
                    return;
                }

                var passages = area.querySelectorAll(".rt-verse[data-passage]");
                var index = Array.prototype.indexOf.call(passages, passage);
                var target;
                switch (event.key) {
                    case "ArrowDown": target = passages[index + 1]; break;
                    case "ArrowUp": target = passages[index - 1]; break;
                    case "Home": target = passages[0]; break;
                    case "End": target = passages[passages.length - 1]; break;
                    case "Enter":
                    case " ": target = passage; break;
                    default: return;
                }

                if (!target) {
                    return;
                }

                event.preventDefault();
                if (target !== passage) {
                    // Focus moves at once; the selection and the roving tabindex follow when the page renders.
                    target.focus({ preventScroll: true });
                    target.scrollIntoView({ block: "nearest" });
                }

                // The reader may be gone by the time this runs (a navigation in between); nothing is left to select then.
                dotNet.invokeMethodAsync("SelectPassage", target.getAttribute("data-passage")).catch(function () { });
            };
            area.addEventListener("keydown", area.rtPassageKeys);
        },

        // Brings a linked passage into view without focusing it.
        revealPassage: function (area, key) {
            var passage = area ? passageOf(area, key) : null;
            if (passage) {
                passage.scrollIntoView({ block: "center" });
            }
        },

        // After a page change, once the new page is shown from its top (K3): focus in the page buttons, dropped from them,
        // or on the page line goes to the page line ("Page 2 of 3"), and Tab continues to the selected passage. After a
        // key, the view then starts at the chapter heading above it, so the focus and the start of the text are in view
        // also on a phone; after a pointer, the page stays at its top. Focus anywhere else is left alone.
        focusPageLine: function (pager, lineId, headingId) {
            var line = document.getElementById(lineId);
            var active = document.activeElement;
            var lost = !active || active === document.body || active.disabled === true;
            if (!line || !(lost ? pagerFocus : active === line || !!pager && pager.contains(active))) {
                return;
            }
            line.focus({ preventScroll: true });
            var heading = document.getElementById(headingId);
            if (keyboardInput && heading) {
                heading.scrollIntoView({ block: "start" });
            }
        },

        // One reader, so one watched sheet: a new one replaces the previous watch.
        watchResearch: function (sheet, bar, panel, dotNet) {
            window.rtReader.unwatchResearch();
            if (!sheet) {
                return;
            }

            var trigger = function () { return bar ? bar.querySelector("button") : null; };
            var onClose = function () {
                dotNet.invokeMethodAsync("ResearchSheetClosed").catch(function () { });
                var target = wide.matches ? panel : trigger();
                if (displayed(target)) {
                    target.focus();
                }
            };
            // A click on the backdrop reaches the dialog itself, outside its box.
            var onClick = function (event) {
                if (event.target !== sheet) {
                    return;
                }
                var box = sheet.getBoundingClientRect();
                if (event.clientX < box.left || event.clientX > box.right || event.clientY < box.top || event.clientY > box.bottom) {
                    sheet.close();
                }
            };
            var onWidth = function () {
                if (wide.matches) {
                    if (sheet.open) {
                        sheet.close();
                    }
                } else if (panel && panel.contains(document.activeElement)) {
                    // The panel is no longer displayed; focus goes to the button that opens it.
                    var button = trigger();
                    if (displayed(button)) {
                        button.focus();
                    }
                }
            };

            // Tab and Shift+Tab wrap inside the open sheet instead of leaving the page (the rest of it is inert anyway).
            var onKeyDown = function (event) {
                if (event.key !== "Tab" || event.altKey || event.ctrlKey || event.metaKey || !sheet.open) {
                    return;
                }
                // The content of a closed <details> keeps its boxes in current browsers but cannot take focus, so only its
                // summary counts; otherwise a hidden link would be taken for the last stop and Tab would leave the sheet.
                var items = Array.prototype.filter.call(
                    sheet.querySelectorAll("a[href], button:not([disabled]), input, select, textarea, summary, [tabindex]:not([tabindex='-1'])"),
                    function (element) {
                        var closed = element.closest("details:not([open])");
                        return displayed(element) && (!closed || element.tagName === "SUMMARY" && element.parentElement === closed);
                    });
                if (items.length === 0) {
                    return;
                }
                var first = items[0];
                var last = items[items.length - 1];
                var active = document.activeElement;
                var leaving = event.shiftKey
                    ? active === first || items.indexOf(active) < 0
                    : active === last || items.indexOf(active) < 0 && !sheet.contains(active);
                if (leaving) {
                    event.preventDefault();
                    (event.shiftKey ? last : first).focus();
                }
            };

            sheet.addEventListener("close", onClose);
            sheet.addEventListener("click", onClick);
            sheet.addEventListener("keydown", onKeyDown);
            wide.addEventListener("change", onWidth);
            research = function () {
                sheet.removeEventListener("close", onClose);
                sheet.removeEventListener("click", onClick);
                sheet.removeEventListener("keydown", onKeyDown);
                wide.removeEventListener("change", onWidth);
            };
        },

        unwatchResearch: function () {
            if (research) {
                research();
                research = null;
            }
        },

        // Opens the sheet with focus on its heading, so its name and the context are read first.
        openResearch: function (sheet) {
            if (!sheet || wide.matches) {
                return;
            }
            if (!sheet.open) {
                sheet.showModal();
            }
            var first = sheet.querySelector("[data-initial-focus]");
            if (first) {
                first.focus();
            }
        },

        closeResearch: function (sheet) {
            if (sheet && sheet.open) {
                sheet.close();
            }
        }
    };
})();
