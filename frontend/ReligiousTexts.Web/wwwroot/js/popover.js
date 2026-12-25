// Explanation popovers (M09 UI review, 2026-11-26; Components/ResearchSection.razor). A popover is an element marked
// data-rt-popover holding a button (data-rt-popover-trigger, with aria-expanded and aria-controls) and the explanation
// right after it (data-rt-popover-content, hidden while closed). One handler on the document serves every popover, so
// it keeps working when Blazor re-renders or replaces them. WCAG 1.4.13: what hover or focus shows can be dismissed
// (Escape), can be hovered without disappearing, and stays until the pointer or focus leaves it or it is dismissed.
//
// - Hover with a mouse or pen shows it; leaving the button and the popover hides it after a short delay.
// - Keyboard focus on the button shows it; focus moving to another element hides it.
// - A click, a tap, Enter or Space on the button pins it open, or closes it when it is pinned; a keyboard press on an
//   open popover closes it. A click or tap anywhere else closes it.
// - Escape closes it and leaves focus on its button. The key does nothing else then: it does not also close the
//   research sheet (a native modal dialog) that holds the popover.
// Only one popover is open at a time. Nothing here selects a passage or opens or closes a research section: the button
// is outside the section's own button.
(function () {
    "use strict";

    var open = null; // { root, trigger, panel, pinned }
    var closeTimer = 0;
    var hoverDelay = 300;

    function rootOf(node) {
        return node && node.closest ? node.closest("[data-rt-popover]") : null;
    }

    function triggerOf(node) {
        return node && node.closest ? node.closest("[data-rt-popover-trigger]") : null;
    }

    function partsOf(root) {
        var trigger = root.querySelector("[data-rt-popover-trigger]");
        var panel = root.querySelector("[data-rt-popover-content]");
        return trigger && panel ? { root: root, trigger: trigger, panel: panel } : null;
    }

    function show(root, pinned) {
        window.clearTimeout(closeTimer);
        if (open && open.root !== root) {
            hide(false);
        }
        var parts = open && open.root === root ? open : partsOf(root);
        if (!parts) {
            return;
        }
        parts.panel.hidden = false;
        parts.trigger.setAttribute("aria-expanded", "true");
        open = { root: root, trigger: parts.trigger, panel: parts.panel, pinned: pinned || !!(open && open.root === root && open.pinned) };
        if (pinned) {
            // Opened on purpose, so it is brought into view inside a scrolling panel or sheet.
            parts.panel.scrollIntoView({ block: "nearest" });
        }
    }

    function hide(returnFocus) {
        window.clearTimeout(closeTimer);
        if (!open) {
            return;
        }
        var closing = open;
        open = null;
        closing.panel.hidden = true;
        closing.trigger.setAttribute("aria-expanded", "false");
        if (returnFocus && closing.trigger.isConnected) {
            closing.trigger.focus();
        }
    }

    function hideLater() {
        window.clearTimeout(closeTimer);
        closeTimer = window.setTimeout(function () {
            if (open && !open.pinned && !open.root.contains(document.activeElement)) {
                hide(false);
            }
        }, hoverDelay);
    }

    document.addEventListener("pointerover", function (event) {
        if (event.pointerType === "touch") {
            return;
        }
        var root = rootOf(event.target);
        if (!root) {
            return;
        }
        if (triggerOf(event.target) || (open && open.root === root)) {
            show(root, false);
        }
    });

    document.addEventListener("pointerout", function (event) {
        if (event.pointerType === "touch" || !open || open.pinned) {
            return;
        }
        if (rootOf(event.target) === open.root && rootOf(event.relatedTarget) !== open.root) {
            hideLater();
        }
    });

    document.addEventListener("focusin", function (event) {
        var trigger = triggerOf(event.target);
        if (trigger && trigger.matches(":focus-visible")) {
            show(rootOf(trigger), false);
        } else if (open && !open.root.contains(event.target)) {
            hide(false);
        }
    });

    document.addEventListener("click", function (event) {
        var trigger = triggerOf(event.target);
        if (trigger) {
            var root = rootOf(trigger);
            var shown = open && open.root === root;
            // A click from Enter or Space (detail 0) toggles what is shown; a pointer click pins a popover that hover
            // opened, and closes a pinned one.
            if (shown && (open.pinned || event.detail === 0)) {
                hide(false);
            } else {
                show(root, true);
            }
            return;
        }
        if (open && !open.root.contains(event.target)) {
            hide(false);
        }
    });

    // In the capture phase, before the dialog and the page see the key.
    document.addEventListener("keydown", function (event) {
        if (event.key !== "Escape" || !open) {
            return;
        }
        hide(open.root.contains(document.activeElement));
        event.preventDefault();
        event.stopPropagation();
    }, true);
})();
