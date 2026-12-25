# Self-hosted fonts

**Status:** a register of the font files the Web app serves itself, kept by run 20261027-001. **Nothing here is an owner decision.** Adding an ordinary, verified, self-hosted OFL font is delegated under UX-04 ([M05_PROGRESS](../history/M05_PROGRESS.md)). A non-OFL or paid font, or a font CDN, would need the owner. The governing rules:
- [D-037](../DECISIONS.md): only fonts confirmed as legally distributable;
- R-10 and [OQ-22](../OPEN_QUESTIONS.md#oq-22--fonts-and-font-licensing): self-hosted OFL candidates, each licence verified before adoption;
- [UI_UX_GUIDELINES §4](../UI_UX_GUIDELINES.md): `:lang()` font stacks, no third-party CDN, no aggressive subsetting.

**Rules for every entry:**
- The font file and its licence file are the upstream release's files, **byte for byte**: no subsetting, format conversion or other change. File names are the release's, with one recorded exception: Noto Serif CJK's licence file `LICENSE` is served as `LICENSE.txt` (same bytes), so that browsers show it as text.
- Their SHA-256, the source URL, the release and the retrieval date are recorded below.
- The licence file is served beside the font.
- The root `.gitattributes` rule `frontend/ReligiousTexts.Web/wwwroot/fonts/** -text` stops Git from converting line endings, so the hashes stay valid after a checkout. This repository has `core.autocrlf=true`.

| Font | Used for | Files (`frontend/ReligiousTexts.Web/wwwroot/fonts/`) | Added |
|---|---|---|---|
| Noto Sans Coptic 2.004 | Text marked `lang="cop"`: today only the Coptic script demonstration | `noto-sans-coptic/NotoSansCoptic-Regular.ttf`, `noto-sans-coptic/OFL.txt` | Run 20261027-001, task 015 (2026-10-30), accepted; cross-browser and cross-platform verification still open |
| Noto Serif CJK TC 2.003, Regular (Taiwan build) | Text marked `lang="lzh…"`: today only the Classical Chinese demonstration | `noto-serif-cjk-tc/NotoSerifCJKtc-Regular.otf`, `noto-serif-cjk-tc/LICENSE.txt` | Run 20261027-001, task 019 (2026-10-30), accepted with explicit size and platform limits |
| Noto Serif Hebrew 2.004, Regular | The pointed Hebrew demonstration's heading and lines (`.rt-he-heading`, `.rt-he-text`), not a general `:lang(he)` rule | `noto-serif-hebrew/NotoSerifHebrew-Regular.ttf`, `noto-serif-hebrew/OFL.txt` | Run 20261027-001, task 023 (2026-10-30), accepted with the stated platform and coverage limits |

## Noto Sans Coptic 2.004

### Files shipped

| File | Bytes | SHA-256 |
|---|---|---|
| `noto-sans-coptic/NotoSansCoptic-Regular.ttf` | 92,512 | `51990af1bb0df7be8bfe98fda97769cecfa36eee15381e5504df400276abd735` |
| `noto-sans-coptic/OFL.txt` | 4,382 | `322570ceef6e9935b2422470682e42481903eb444fc416455c32c2c3c888c78c` |

### Source and provenance

Retrieved 2026-10-30.
- **Upstream project:** Noto, repository `notofonts/coptic` (https://github.com/notofonts/coptic). GitHub reports its licence as OFL-1.1.
- **Release:** `NotoSansCoptic-v2.004`, https://github.com/notofonts/coptic/releases/tag/NotoSansCoptic-v2.004
  - The latest of its three releases (v2.002, v2.003, v2.004). Published 2023-09-25T11:27:20Z by `github-actions[bot]`; not a pre-release.
  - Annotated tag object `bd8a3dc948b0530fa180a9188a362125295f6745` ("Noto Sans Coptic v2.004"). It points to commit `36a03fda4e7ffd10d8085ae7a7e6c3a1f2b0b021` ("Bump version to 2.004", 2023-09-25).
- **Archive:** https://github.com/notofonts/coptic/releases/download/NotoSansCoptic-v2.004/NotoSansCoptic-v2.004.zip
  - 200,787 bytes, SHA-256 `ee1c939cf5542bea106752041976e5ec4db1b9cc00f6c3f14b3f70ba45e0d968`. GitHub publishes no digest for this asset, so the hash was computed here.
  - The font is the archive entry `NotoSansCoptic/googlefonts/ttf/NotoSansCoptic-Regular.ttf`. The licence is the entry `OFL.txt`. Both are shipped unchanged.
- **Second official copy:** Google Fonts' repository `google/fonts`, folder `ofl/notosanscoptic` (branch `main`, fetched 2026-10-30).
  - Its `NotoSansCoptic-Regular.ttf` and `OFL.txt` are byte-identical to the shipped files.
  - Its `METADATA.pb` says `license: "OFL"`, `copyright: "Copyright 2022 The Noto Project Authors (https://github.com/notofonts/coptic)"`. It gives this release archive as `archive_url` and this archive entry as `source_file`.
  - Its `commit` field, `ed3522436a…` (2024-11-08, "Update build process"), is a later commit of `notofonts/coptic`, 3 commits after the release commit. Both official copies match the release archive's bytes.

### Identity of the font file

From the file's own tables, read by the task 015 inspection script:
- **Name table:**
  - family "Noto Sans Coptic", style "Regular", PostScript name `NotoSansCoptic-Regular`;
  - version "Version 2.004; ttfautohint (v1.8.4.7-5d5b)"; the `head` revision is 2.004;
  - copyright "Copyright 2022 The Noto Project Authors (https://github.com/notofonts/coptic)";
  - trademark "Noto is a trademark of Google Inc.";
  - manufacturer "Monotype Imaging Inc.", designer "Monotype Design Team, Denis Moyogo Jacquerye";
  - licence description "This Font Software is licensed under the SIL Open Font License, Version 1.1. …", licence URL https://scripts.sil.org/OFL.
- **OS/2:** `fsType` 0 (installable embedding, no restriction); vendor `GOOG`.
- **Coverage:** 558 glyphs and 518 mapped code points, 123 of them in the Coptic block (U+2C80–U+2CFF). It maps all 28 distinct code points of the Coptic demonstration: its 21 letters, the 4 combining marks U+0304, U+0323, U+FE24 and U+FE25, the 2 square brackets and the space (21 + 4 + 2 + 1).
  - *Corrected in task 016:* an earlier version said 23. The inspection script itself had counted 28 (`specimenCodePoints` in task 015's `checks/font-inspect-shipped.json`), and a recount of the unique code points of the specimen's three extracted lines confirms 28.
- **OpenType layout:**
  - GSUB features `aalt`, `ccmp`, `locl`, `ordn`;
  - GPOS features `kern`, `mark`, `mkmk`;
  - scripts `copt`, `grek`, `latn`, `cyrl`, `dev2` and `DFLT`.

**Why this build of the release.** The archive holds four TrueType builds of the same version:
- **`googlefonts`, shipped:** the build that Google Fonts serves, and the only one attested by both official copies. It maps every character of the demonstration.
- **`hinted` and `unhinted`:** Coptic-only builds. They lack U+005B and U+005D, so the edition's square brackets would come from another font.
- **`full`:** the same glyph set as `googlefonts`, but its bytes differ.

Nothing was subsetted or converted. WOFF2 would be smaller, but it would no longer be the hashed release file.

### Licence

- **SIL Open Font License 1.1.** The shipped `OFL.txt` is the release's own licence file. It begins with the copyright line above and declares **no Reserved Font Name**.
- Its licence text is the OFL 1.1 as published at https://openfontlicense.org/documents/OFL.txt, word for word. Two differences only: the FAQ address is SIL's former `https://scripts.sil.org/OFL` instead of `https://openfontlicense.org`, and one line has a trailing space.
- **What the OFL allows:** the font may be bundled and redistributed with software, provided:
  - the copyright notice and the licence travel with it (here `OFL.txt` is served beside the font, and the demonstration links to it);
  - the font is not sold by itself.
- The font is not modified. The CSS family name `RT Noto Sans Coptic` is only the app's local name for the `@font-face` rule. The file keeps its own names, and "Noto" remains Google's trademark.

### How the app uses it

`wwwroot/css/app.css`:
- **`@font-face`:**
  - family `"RT Noto Sans Coptic"`; source `url("../fonts/noto-sans-coptic/NotoSansCoptic-Regular.ttf") format("truetype")` only;
  - weight 400, normal style, `font-display: block`.
  - There is **no `local()` source**, so a copy installed on the device can never stand in for the shipped file.
- **Stack:** `--rt-font-coptic: "RT Noto Sans Coptic", "Sans Serif Collection", sans-serif`, applied only by `:lang(cop)`.
  - Sans Serif Collection (Windows 11, checked in task 014) and `sans-serif` are used only if the file cannot be loaded.
- **Loading:** the browser fetches the file only when text marked `lang="cop"` is displayed. Today that is only `/demo/coptic-script`. No Greek, reader, research-panel or other page uses it.
- The demonstration states the font, its version and its licence, and links to `OFL.txt`.

### Verification and limits

- **Checked:** in Google Chrome 156 (headless, through playwright-core) on Windows 11 Pro 10.0.26200 only.
  - Chrome reports every glyph of the Coptic demonstration as drawn from this web font.
  - The browser received the file from the app with the hash above.
  - All 12 combining marks were checked on pixels.
- **Not tested:** other browsers and systems. Bundling makes the same file available everywhere, but it does not prove how other engines position the marks.
- **Review (task 015 accepted, with these limits kept):** Review inspected the CSS and the font register, downloaded Google Fonts' official font and OFL copies and matched their hashes to the shipped files, inspected the line-9 close-up, and checked the live page notice, the three exact DOM lines (single text nodes) and the declared font stack. Its own API and source smoke passed 29/29, all 879 verses unchanged. The full pixel matrix and the CDP platform-font results are Claude's reported evidence, not rerun by review.

See [manifest §11](../demo-samples/coptic/MANIFEST.md#11-self-hosted-font-task-015-accepted) and [M05_PROGRESS §2.16](../history/M05_PROGRESS.md). Evidence: `data/verification/20261027-001/task-015/` (local, not committed). It includes the downloaded archive, the Google Fonts copy, the OFL text from openfontlicense.org and the inspection script.

## Noto Serif CJK TC 2.003 (Regular)

**Delivered in run 20261027-001 task 019 (2026-10-30). Accepted** with explicit size and platform limits. Review read the report, the font register, the CSS and the Razor markup. It fetched the official Serif2.003 raw font and LICENSE with the anonymous `source-check/1.0` User-Agent and compared their bytes with the shipped files by SHA-256: both identical (font 24,541,904 bytes, LICENSE 4,301 bytes). Its live browser screenshot shows the serif sample, and the DOM holds the exact 168-character text, `lzh-Hant`/`ltr`, with the intended CSS family. Its own `scripts/smoke.ps1` passed 29/29, all 879 verses identical. The CDP, regional-form, responsive and no-fetch matrix remains Claude's reported evidence, not independently repeated. The 24.5 MB on-demand asset is accepted for this isolated local prototype; cross-browser and cross-platform rendering and any later packaging optimization remain limitations.

### Files shipped

| File | Bytes | SHA-256 |
|---|---|---|
| `noto-serif-cjk-tc/NotoSerifCJKtc-Regular.otf` | 24,541,904 | `234301038e76e7c35c43113785024700c4e4fe7bdce1d1fbbc42fca7e6683798` |
| `noto-serif-cjk-tc/LICENSE.txt` | 4,301 | `6a73f9541c2de74158c0e7cf6b0a58ef774f5a780bf191f2d7ec9cc53efe2bf2` |

**One recorded rename:** the release calls the licence file `LICENSE`, with no extension. It is shipped as `LICENSE.txt`, with the same bytes, so that the app serves it as `text/plain` and a browser shows it rather than downloading it. The font file keeps its release name.

### Source and provenance

Retrieved 2026-10-30. All requests were public and unauthenticated, with the generic User-Agent `source-check/1.0`.
- **Upstream project:** Noto CJK, repository `notofonts/noto-cjk` (https://github.com/notofonts/noto-cjk). The licence is the `Serif/LICENSE` file. GitHub's API reports no licence for the repository as a whole.
- **Release:** `Serif2.003`, https://github.com/notofonts/noto-cjk/releases/tag/Serif2.003
  - Named "Noto Serif CJK Version 2.003 (OTF, OTC, Super OTC, Subset OTF, Variable OTF/TTF)".
  - Published 2024-07-30T20:57:45Z by `punchcutter`; not a pre-release.
  - The latest of the three Serif 2.x releases (Serif2.001 in 2022, Serif2.002 in 2023, Serif2.003).
  - The tag points to commit `9b0f1436e455d902de067a2501422e5dc71ad16b` ("Noto Serif CJK 2.003 update", 2024-07-30).
- **Archive:** `10_NotoSerifCJKtc.zip`, https://github.com/notofonts/noto-cjk/releases/download/Serif2.003/10_NotoSerifCJKtc.zip
  - The release README lists it under "Language-specific OTFs" as *Traditional Chinese — Taiwan (繁體中文—臺灣)*: "if you prefer to use only one language, but also want full character coverage".
  - 138,791,400 bytes, SHA-256 `b4aa07b217532c5859b3674d53588671e7e4f340054fc30e9bf417ee3b1aa4d4`. GitHub publishes no digest for this asset, so the hash was computed here.
  - It holds the seven weights and `LICENSE`. The entries `OTF/TraditionalChinese/NotoSerifCJKtc-Regular.otf` and `LICENSE` are shipped unchanged. No other weight is shipped.
- **Second official copy:** the same files in the repository at the tag, `Serif/OTF/TraditionalChinese/NotoSerifCJKtc-Regular.otf` and `Serif/LICENSE`.
  - Their raw downloads are byte-identical to the archive's entries.
  - Their Git blob ids, `a59de8d0…` and `d952d62c…`, are the ids GitHub's API lists for the tag. The same font blob is still on `main`.

**Why this build:** one face, one weight, with Taiwan default forms and full coverage. Coverage was read by `font-inspect.js`, read-only:

| Official build (Serif2.003, Regular) | Bytes | The 125 code points shown on the page |
|---|---|---|
| Noto Serif TC (`SubsetOTF/TC`, archive `15_NotoSerifTC.zip`) | 7,936,104 | 124: **lacks 爲 U+7232**, the printed form in the page's forms note |
| Noto Serif HK (`SubsetOTF/HK`) | 7,912,760 | 124: lacks 爲 U+7232 |
| **Noto Serif CJK TC** (`OTF/TraditionalChinese`, shipped) | 24,541,904 | **all 125** |

- The guideline's candidate is Noto Serif TC (UI_UX_GUIDELINES §4). Its Taiwan subset would have left 爲 to another font.
- The shipped file maps 44,777 code points: 20,992 in the CJK Unified Ideographs block, 6,592 in Extension A and 2,531 beyond the BMP. The TC subset maps 20,748, with 574 in Extension A. The wider coverage also leaves room for later Chinese texts.
- **Not chosen:**
  - the OTC and Super OTC collections, which hold several languages and weights;
  - the variable fonts;
  - Google Fonts' `NotoSerifTC[wght].ttf`, a variable, multi-weight file of 16,851,596 bytes. Its `METADATA.pb` gives `license: "OFL"` and source commit `985fa52c…` of `notofonts/noto-cjk`. It was not inspected for coverage.

### Identity of the font file

From the file's own tables, read by `font-inspect.js`:
- **Name table:**
  - family "Noto Serif CJK TC", style "Regular", PostScript name `NotoSerifCJKtc-Regular`;
  - version "Version 2.003;hotconv 1.1.1;makeotfexe 2.6.0"; the `head` revision is 2.003;
  - copyright "© 2017-2024 Adobe (http://www.adobe.com/).";
  - trademark "Noto is a trademark of Google Inc.";
  - manufacturer "Adobe"; designer "Ryoko NISHIZUKA 西塚涼子 (kana & ideographs); Frank Grießhammer (Latin, Greek & Cyrillic); …";
  - licence description "This Font Software is licensed under the SIL Open Font License, Version 1.1. …", licence URL http://scripts.sil.org/OFL.
- **OS/2:** `fsType` 0 (installable embedding, no restriction); vendor `GOOG`.
- **Outlines and layout:**
  - CFF outlines (`OTTO`), 65,535 glyphs;
  - GSUB features include `locl` and `vert`;
  - scripts `hani`, `kana`, `hang`, `latn`, `grek`, `cyrl` and `DFLT`.

### Licence

- **SIL Open Font License 1.1.** From "PREAMBLE" to the end, the release's `LICENSE` is word for word the OFL 1.1 published at https://openfontlicense.org/documents/OFL.txt (task 015's copy). Only the line wrapping differs.
- **Header differences:**
  - the header has no copyright line and **no Reserved Font Name**;
  - its FAQ address is `http://scripts.sil.org/OFL`.
- **The copyright notice** is in the font's name table, quoted above. OFL condition 2 allows the notice and the licence to travel "as stand-alone text files, human-readable headers or in the appropriate machine-readable metadata fields". The page also prints the notice and links to `LICENSE.txt`.
- **Google Fonts' `OFL.txt`** for Noto Serif TC starts with a different line, "Copyright 2012 Google Inc. All Rights Reserved.". It is not used.
- **The font is not modified.** `RT Noto Serif CJK TC` is only the app's local `@font-face` name. The file keeps its own names, and "Noto" remains Google's trademark.

### How the app uses it

`wwwroot/css/app.css`:
- **`@font-face`:**
  - family `"RT Noto Serif CJK TC"`; source `url("../fonts/noto-serif-cjk-tc/NotoSerifCJKtc-Regular.otf") format("opentype")` only;
  - weight 400, normal style, `font-display: block`.
  - There is **no `local()` source**, so an installed copy can never stand in for the shipped file.
- **Stack:** `--rt-font-han-traditional: "RT Noto Serif CJK TC", serif`, applied only by `:lang(lzh)`.
  - If the file cannot be loaded, the browser uses its serif font for the text's language. In Chrome on this Windows machine that is Microsoft JhengHei, a sans-serif (MOCKED check).
- **Loading:** the browser fetches the file only when text marked `lang="lzh…"` is displayed. Today that is only `/demo/classical-chinese`.
- **Delivery:** 24,541,904 bytes. The app's static-asset pipeline serves it precompressed: 16,719,836 bytes with brotli and 20,162,745 with gzip.
  - In a fresh Chrome context, 16,720,172 bytes arrived on the wire (brotli).
  - The api image holds the file and both compressed copies, about 61 MB.
- **The page note:** the demonstration names the font, its version and build, the OFL, its size, and that the shapes are the font's Taiwan forms. It gives the copyright notice and links to `LICENSE.txt`.

### Verification and limits

- **Checked:** in Google Chrome 156 (headless, through playwright-core) on Windows 11 Pro 10.0.26200 only. No Noto font is installed on that machine.
  - **Bytes:** the browser received the file from the app; decoded, the bytes are the release file.
  - **Font used:** CDP reports every character of the heading, the text and the forms note drawn from this web font, with no fallback.
  - **Regional forms:** in the same font, the `lzh-Hant` sample is pixel-identical to `zh-Hant-TW`. It differs from `zh-Hans`, `ja` and `ko`.
  - **Not fetched elsewhere:** no other page fetches the file.
- **Not tested:** other browsers and systems. Bundling makes the same file available everywhere, but it does not prove how other engines render it.
- **Size:** 24.5 MB (16.7 MB compressed) is large for one page. A smaller delivery, such as a WOFF2 packaging of the same font, would be its own reviewed task. Subsetting is not proposed (UI_UX_GUIDELINES §4).

See [manifest §12](../demo-samples/classical-chinese/MANIFEST.md#12-self-hosted-serif-font-task-019-accepted) and [M05_PROGRESS §2.19](../history/M05_PROGRESS.md#219-classical-chinese-serif-font-run-20261027-001-task-019). Evidence: `data/verification/20261027-001/task-019/` (local, not committed). It includes the downloaded archives, the tagged files, the release metadata and the inspection script.

## Noto Serif Hebrew 2.004 (Regular)

**Delivered in run 20261027-001 task 023 (2026-10-30). Accepted** with the stated platform and coverage limits. Review read the report, the font provenance entries and the CSS. It downloaded the official release archive anonymously and matched the shipped Regular TTF and `OFL.txt` to its entries by SHA-256: both identical. It inspected the live Hebrew specimen's screenshot and all nine DOM strings, `he`/`rtl` and the computed font family, and its own `scripts/smoke.ps1` passed 29/29, all 879 verses identical. The full browser matrix and the CDP and pixel comparisons remain Claude's reported evidence, not independently repeated.

### Files shipped

| File | Bytes | SHA-256 |
|---|---|---|
| `noto-serif-hebrew/NotoSerifHebrew-Regular.ttf` | 77,536 | `cca370cd4b98e9af9026f7948eb3c2ec67468f33382c27fdd6f965b3e5fb2734` |
| `noto-serif-hebrew/OFL.txt` | 4,382 | `9b9fe028b5ba74d231659a1bbaf0ed09b11e759d1ca6a070999e16d151616b47` |

### Source and provenance

Retrieved 2026-10-30. All requests were public and unauthenticated, with the generic User-Agent `source-check/1.0`.
- **Upstream project:** Noto, repository `notofonts/hebrew` (https://github.com/notofonts/hebrew). GitHub reports its licence as OFL-1.1. The repository holds three families, each with its own releases: Noto Sans Hebrew, Noto Serif Hebrew and Noto Rashi Hebrew.
- **Release:** `NotoSerifHebrew-v2.004`, https://github.com/notofonts/hebrew/releases/tag/NotoSerifHebrew-v2.004
  - The latest of the two Noto Serif Hebrew releases (v2.003 in 2022, v2.004). Published 2024-04-22T14:00:25Z by `github-actions[bot]`; not a pre-release.
  - Annotated tag object `15c5672d66668ce5194389e1d001ca52d19019a9` ("Noto Serif Hebrew v2.004"). It points to commit `b61ad874a1c14b3a4a057a3a12e9963097650496`.
  - Its notes: "Corrects the position of marks under double-yud and double-vov" and "Adds the U+053F yod triangle character" (as written there).
- **Archive:** https://github.com/notofonts/hebrew/releases/download/NotoSerifHebrew-v2.004/NotoSerifHebrew-v2.004.zip
  - 4,622,961 bytes, the size GitHub's API lists for the asset. SHA-256 `99523f4f21051495f18cbd5169ed0d1e9b395eefe770fece1844a4a7a00c46da`. GitHub publishes no digest for this asset, so the hash was computed here.
  - The font is the archive entry `NotoSerifHebrew/googlefonts/ttf/NotoSerifHebrew-Regular.ttf`. The licence is the entry `OFL.txt`. Both are shipped unchanged.
- **Second official copy:** Google Fonts' repository `google/fonts`, folder `ofl/notoserifhebrew` (branch `main`, fetched 2026-10-30).
  - Its `METADATA.pb` says `license: "OFL"` and gives this release archive as `archive_url`. Its `copyright` is the font's, quoted below.
  - Google Fonts serves the variable build, `NotoSerifHebrew[wdth,wght].ttf`, from the archive entry `NotoSerifHebrew/googlefonts/variable/NotoSerifHebrew[wdth,wght].ttf`. That static Regular file is not in `google/fonts`, so it cannot be compared there.
  - The Git blob ids of Google's `OFL.txt` (`56662b62…`) and variable font (`44852f1c…`) equal those of the archive's entries. The archive downloaded here therefore holds the files Google Fonts publishes.

### Identity of the font file

From the file's own tables, read by task 020's `font-inspect.js` (read-only):
- **Name table:**
  - family "Noto Serif Hebrew", style "Regular", PostScript name `NotoSerifHebrew-Regular`;
  - version "Version 2.004; ttfautohint (v1.8.4.7-5d5b)"; the `head` revision is 2.004;
  - copyright "Copyright 2022 The Noto Project Authors (https://github.com/notofonts/hebrew)";
  - trademark "Noto is a trademark of Google LLC.";
  - manufacturer "Monotype Imaging Inc.", designer "Monotype Design Team";
  - licence description "This Font Software is licensed under the SIL Open Font License, Version 1.1. …", licence URL https://openfontlicense.org.
- **OS/2:** `fsType` 0 (installable embedding, no restriction); vendor `GOOG`.
- **Coverage:**
  - 472 glyphs and 463 mapped code points: 88 in the Hebrew block, the 31 cantillation marks U+0591–U+05AF among them, and 46 Hebrew presentation forms.
  - It maps all 33 distinct code points of the specimen: 19 letters, 9 points, and the space, comma, full stop, hyphen-minus and en dash.
- **OpenType layout:**
  - GSUB features `aalt`, `calt`, `ccmp`, `dlig`, `locl`, `ordn`;
  - GPOS features `kern`, `mark`, `mkmk`;
  - scripts `hebr`, `latn`, `grek`, `cyrl` and `DFLT`.

**Why this build of the release.** The archive holds several builds of the Regular face:
- **`googlefonts/ttf`, shipped:** the static Regular of the `googlefonts` build, the build from which Google Fonts takes its (variable) file. It maps every character of the specimen and has `mkmk`.
- **`hinted` and `unhinted` TTF:** narrower builds with 146 mapped code points (30,288 and 19,108 bytes). They lack the comma, the full stop and the en dash, so the poem's punctuation would come from another font. They also have no `mkmk`.
- **`full/ttf`:** the same size and glyph set as `googlefonts`, but its bytes differ.
- **`full/otf`:** CFF outlines, 42,848 bytes, with the same coverage.
- **The variable builds:** a multi-axis file instead of one regular face.

Nothing was subsetted or converted.

### Licence

- **SIL Open Font License 1.1.** The shipped `OFL.txt` is the release's own licence file. It begins with the copyright line above and declares **no Reserved Font Name**.
- It differs from the shipped Coptic `OFL.txt` only in its first line: the repository named in the copyright notice. The comparison recorded for that file therefore applies: word for word the OFL 1.1 of https://openfontlicense.org/documents/OFL.txt, except the former FAQ address `https://scripts.sil.org/OFL` and one trailing space.
- **What the OFL allows:** the font may be bundled and redistributed with software, provided:
  - the copyright notice and the licence travel with it (here `OFL.txt` is served beside the font, and the demonstration prints the notice and links to the file);
  - the font is not sold by itself.
- The font is not modified. `RT Noto Serif Hebrew` is only the app's local `@font-face` name. The file keeps its own names, and "Noto" remains Google's trademark.
- The archive's `AUTHORS.txt` and `CONTRIBUTORS.txt` hold only comment headers, no names. They are not shipped.

### How the app uses it

`wwwroot/css/app.css`:
- **`@font-face`:**
  - family `"RT Noto Serif Hebrew"`; source `url("../fonts/noto-serif-hebrew/NotoSerifHebrew-Regular.ttf") format("truetype")` only;
  - weight 400, normal style, `font-display: block`.
  - There is **no `local()` source**, so an installed copy can never stand in for the shipped file.
- **Stack:** `--rt-font-hebrew: "RT Noto Serif Hebrew", serif`.
  - It is applied only to the Hebrew demonstration's heading and lines (`.rt-he-heading`, `.rt-he-text`), not through a general `:lang(he)` rule.
  - Hebrew quoted in interface lines (`<bdi>`) keeps the UI font.
  - UI_UX_GUIDELINES §4 foresees `:lang(he)` for the Phase 2 Hebrew stack. Making it general is left until Hebrew content arrives [R].
  - If the file cannot be loaded, the browser uses its serif font for the text's language. In Chrome on this Windows machine that is Times New Roman (MOCKED check). No installed font is named.
- **Loading:** the browser fetches the file only on `/demo/hebrew`. It arrived uncompressed, 77,536 bytes. No other page fetches it (checked on ten pages).
- **The page note** names the font, version and size and says that the site serves it under the OFL. It says that rendering was checked only in Chrome on Windows 11 and what happens if the file cannot be loaded. It gives the copyright notice and links to `OFL.txt`.

### Verification and limits

- **Checked:** in Google Chrome 156 (headless, through playwright-core) on Windows 11 Pro 10.0.26200 only. Noto Serif Hebrew is not installed on that machine.
  - **Bytes:** the bytes the browser received are the shipped file.
  - **Font used:** CDP reports every character of the heading and the eight lines drawn from this web font, with no fallback: 133 glyphs for 133 code points.
  - **Marks:** the seven clusters stored in non-canonical mark order render exactly like their NFC order. Every line differs clearly from the same line without its points.
  - **Clipping:** at every tested width and size, the points' ink lies inside the line boxes.
- **Not tested:** other browsers and systems. Bundling makes the same file available everywhere, but it does not prove how other engines position the marks.
- **Not covered by the sample:** cantillation and numerals inside Hebrew text. The font maps the cantillation marks, but their rendering was not checked.

See [manifest §12](../demo-samples/hebrew/MANIFEST.md#12-self-hosted-font-task-023-accepted) and [M05_PROGRESS §2.22](../history/M05_PROGRESS.md#222-pointed-hebrew-serif-font-run-20261027-001-task-023). Evidence: `data/verification/20261027-001/task-023/` (local, not committed). It includes the downloaded archive and metadata, the extracted entries, the inspection output and the browser check.
