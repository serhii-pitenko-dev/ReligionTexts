// Local UI preferences (UI_UX_GUIDELINES §3, §4, §18, §19; R-17): the UI culture, the theme, the preferred language of
// texts and the reading text size live in browser local storage.
// Every storage access tolerates storage being unavailable, and a stored value that is not recognized counts as no
// choice. Runs synchronously in <head> to apply the culture, the theme and the reading text size before the first paint,
// and exposes a small API for Services/Preferences.cs.
(function () {
    "use strict";

    var cultures = ["en", "uk", "ru"];
    var themes = ["light", "dark", "system"];
    var cultureKey = "rt.ui-culture";
    var themeKey = "rt.theme";
    var contentKey = "rt.content-language";
    var readingSizeKey = "rt.reader.font-size";
    // The reading text sizes in px at the browser's default text size (RDR-13); 18 is the default.
    var readingSizes = [16, 18, 20, 22, 24, 28];
    var defaultReadingSize = 18;
    // A BCP 47 language tag such as "uk", "grc" or "zh-Hant", as the catalogue API returns them.
    var tagPattern = /^[a-z]{2,3}(-[A-Za-z0-9]{2,8})*$/;
    // Session only: the control that gets focus back after a language change reloads the page.
    var focusKey = "rt.focus-after-reload";
    var darkQuery = "(prefers-color-scheme: dark)";

    function read(key) {
        try { return window.localStorage.getItem(key); } catch (e) { return null; }
    }

    // False when the browser does not keep the value (storage blocked, full or missing).
    function write(key, value) {
        try {
            window.localStorage.setItem(key, value);
            return window.localStorage.getItem(key) === value;
        } catch (e) {
            return false;
        }
    }

    // Stored choice, else the first supported browser language, else English. A detected value is not stored.
    function getCulture() {
        var stored = read(cultureKey);
        if (cultures.indexOf(stored) >= 0) {
            return stored;
        }

        var languages = navigator.languages && navigator.languages.length ? navigator.languages : [navigator.language || ""];
        for (var i = 0; i < languages.length; i++) {
            var primary = String(languages[i]).toLowerCase().split("-")[0];
            if (cultures.indexOf(primary) >= 0) {
                return primary;
            }
        }

        return "en";
    }

    // Stores the culture before the caller reloads the page. Returns false when it could not be stored: a reload would
    // then lose the choice, so the caller does not reload.
    function setCulture(culture, focusTarget) {
        if (cultures.indexOf(culture) < 0 || !write(cultureKey, culture)) {
            return false;
        }

        if (focusTarget) {
            try { window.sessionStorage.setItem(focusKey, focusTarget); } catch (e) { /* focus stays on the heading */ }
        }

        return true;
    }

    // The theme of this page: read once, then kept here, so a choice still applies for the session when storage is
    // unavailable. "light" | "dark" | "system" (the default).
    var theme = read(themeKey);
    if (themes.indexOf(theme) < 0) {
        theme = "system";
    }

    function getTheme() {
        return theme;
    }

    function isSystemDark() {
        try { return window.matchMedia(darkQuery).matches; } catch (e) { return false; }
    }

    function isDark() {
        return theme === "system" ? isSystemDark() : theme === "dark";
    }

    function applyTheme() {
        document.documentElement.setAttribute("data-theme", isDark() ? "dark" : "light");
    }

    // Applies the theme at once and returns whether it was stored.
    function setTheme(value) {
        if (themes.indexOf(value) < 0) {
            return false;
        }

        theme = value;
        applyTheme();
        return write(themeKey, value);
    }

    // The preferred language of texts (§19, D-040): "follow" (the default, the same as the interface language) or a
    // language tag. Kept here like the theme, so a choice still applies for the session when storage is unavailable.
    // Nothing else writes it: a change of the interface language leaves an explicit choice as it is.
    var contentLanguage = read(contentKey);
    if (contentLanguage !== "follow" && !tagPattern.test(contentLanguage || "")) {
        contentLanguage = "follow";
    }

    function getContentLanguage() {
        return contentLanguage;
    }

    // Returns whether it was stored.
    function setContentLanguage(value) {
        if (value !== "follow" && !tagPattern.test(value || "")) {
            return false;
        }

        contentLanguage = value;
        return write(contentKey, value);
    }

    // The reading text size (RDR-13), kept here like the theme, so a choice still applies for the session when storage is
    // unavailable. Stored as the number of px, for example "22"; anything else ("18px", "19", "1e1") counts as no choice.
    var storedSize = read(readingSizeKey);
    var readingSize = readingSizes.indexOf(Number(storedSize)) >= 0 && String(Number(storedSize)) === storedSize
        ? Number(storedSize)
        : defaultReadingSize;

    // Sets --rt-reading-size on <html>, in rem, so the size also follows the browser's own text size setting. Only reading
    // text uses it (app.css); the application chrome keeps its sizes.
    function applyReadingSize() {
        document.documentElement.style.setProperty("--rt-reading-size", readingSize / 16 + "rem");
    }

    function getReadingSize() {
        return readingSize;
    }

    // Applies the size at once and returns whether it was stored.
    function setReadingSize(value) {
        if (readingSizes.indexOf(value) < 0) {
            return false;
        }

        readingSize = value;
        applyReadingSize();
        return write(readingSizeKey, String(value));
    }

    // Reports changes of the OS or browser light/dark setting to .NET, which applies them while "system" is selected.
    function watchSystemTheme(listener) {
        try {
            var query = window.matchMedia(darkQuery);
            var onChange = function () {
                applyTheme();
                listener.invokeMethodAsync("OnSystemThemeChanged", query.matches);
            };
            if (query.addEventListener) {
                query.addEventListener("change", onChange);
            } else if (query.addListener) {
                query.addListener(onChange);
            }
        } catch (e) { /* no media query support: the system setting reads as light */ }
    }

    // Writes and removes a probe key, so the settings page can say when choices will not survive a reload.
    function isStorageAvailable() {
        var probe = "rt.storage-check";
        var ok = write(probe, "1");
        try { window.localStorage.removeItem(probe); } catch (e) { /* storage unavailable */ }
        return ok;
    }

    // After a language change reloads the page, focus returns to the control that made it (§18). The target is a list
    // of element ids; the first one that is displayed wins, and its first focusable descendant gets focus. The timeout
    // lets the page heading take focus first (HeadingFocus, js/shell.js).
    function restoreFocus() {
        var targets;
        try {
            targets = window.sessionStorage.getItem(focusKey);
            window.sessionStorage.removeItem(focusKey);
        } catch (e) {
            return;
        }

        if (!targets) {
            return;
        }

        window.setTimeout(function () {
            var ids = targets.split(" ");
            for (var i = 0; i < ids.length; i++) {
                var box = document.getElementById(ids[i]);
                var control = box && box.getClientRects().length
                    ? box.querySelector("button, input:not([type='hidden']), [tabindex='0']")
                    : null;
                if (control) {
                    control.focus();
                    return;
                }
            }
        }, 0);
    }

    document.documentElement.setAttribute("lang", getCulture());
    applyTheme();
    applyReadingSize();

    window.rtPreferences = {
        getCulture: getCulture,
        setCulture: setCulture,
        getTheme: getTheme,
        setTheme: setTheme,
        isSystemDark: isSystemDark,
        getContentLanguage: getContentLanguage,
        setContentLanguage: setContentLanguage,
        getReadingSize: getReadingSize,
        setReadingSize: setReadingSize,
        watchSystemTheme: watchSystemTheme,
        isStorageAvailable: isStorageAvailable,
        restoreFocus: restoreFocus,
        scrollToTop: function () { window.scrollTo(0, 0); }
    };
})();
