# Demonstration sample: Classical Chinese (四明人鑑, a preface page, Chinese Wikisource)

**Status:** a research manifest from run 20261027-001.
- **The source preparation is accepted,** only for this narrowly isolated local specimen and with its recorded limits. It is not an expert collation and not a broader dataset rights decision.
- **The specimen (task 018) is accepted,** with serif typography and platform portability still open.
- **Its self-hosted serif font (task 019) is accepted,** with explicit size and platform limits.

**History of the tasks:**
- **Task 016** (2026-10-30) chose, pinned and documented the sample.
- **Task 017** corrected the licence basis and the description of the Commons tag (§2). It also added a reproducible evidence summary (§10).
- **Review of tasks 016–017:**
  - It independently fetched revision 2125439 through the public Wikisource API with a generic User-Agent. Its 602 bytes matched the stored SHA-256.
  - The API metadata confirmed the parent revision 2034850, the timestamp and the contributor Ikan.
  - It fetched Terms of Use revision 98524 and read the original CC BY-SA 3.0 and GFDL grant and the attribution and modification clauses.
  - It inspected the corrected anonymous fetch helper.
  - **Not independently proven by review:** the reconstruction of the User-Agent incident. It remains Claude's reported evidence.
- **Task 018** (2026-10-30) checked the page footer and the discussion page before display. It then built the isolated specimen page with installed fonts (§11).
- **Review of task 018:** accepted for the isolated specimen, with serif typography and platform portability still open. Review read `ClassicalChineseSpecimen` and its provider, inspected the page's plain-text `lang`/`dir`/`translate` markup, opened the live page, and inspected its screenshot and DOM (168 body characters, one text node, `lzh-Hant`/`ltr`). Its own API and source smoke passed 29/29, all 879 verses unchanged. The broader matrix, the font CDP checks and the rights-footer check remain Claude's reported evidence, not independently rerun.
- **Task 019** (2026-10-30) replaced the installed sans-serif with one self-hosted OFL serif face, Noto Serif CJK TC 2.003 Regular (§12).
- **Review of task 019:** accepted with explicit size and platform limits. Review read the report, the font register, the CSS and the Razor markup. It fetched the official Serif2.003 raw font and LICENSE with the anonymous `source-check/1.0` User-Agent and compared their bytes with the shipped files by SHA-256: both identical (font 24,541,904 bytes, LICENSE 4,301 bytes). Its live browser screenshot shows the serif sample, and the DOM holds the exact 168-character text, `lzh-Hant`/`ltr`, with the intended CSS family. Its own `scripts/smoke.ps1` passed 29/29, all 879 verses identical. The CDP, regional-form, responsive and no-fetch matrix remains Claude's reported evidence, not independently repeated. The 24.5 MB on-demand asset is accepted for this isolated local prototype; cross-browser and cross-platform rendering and any later packaging optimization remain limitations.

Nothing here is an owner decision. The choices marked **[R]** are recommendations under delegated scope.

This record is **demonstration material only**. It is not catalogue data and it is not imported. This manifest is not an import authorization (D-097). The text is a secular preface to a local biographical compilation:
- It is **not a religious text** and not an addition to any tradition's corpus.
- It has **no relation** to John, to the Buddhist corpus or to any other work in the project.

**Purpose.** It prepares one later, isolated M05 typography demonstration of Classical Chinese in Traditional characters:
- [ROADMAP](../../ROADMAP.md) M05 acceptance 5;
- [REQUIREMENTS](../../REQUIREMENTS.md) L10N-11 (Han renders correctly, with `lang` and `dir`) and RDR-14 (Phase 1 scripts without missing glyphs);
- [UI_UX_GUIDELINES](../../UI_UX_GUIDELINES.md) §4: the `:lang(lzh)` Han (Traditional) stack, and the rule that "Classical Chinese is displayed horizontally in Traditional characters, as transcribed";
- INT-03 (labelled, isolated demonstration data).

Progress: [M05_PROGRESS](../../M05_PROGRESS.md) §2.17. The Coptic manifest, [coptic](../coptic/MANIFEST.md), is the model for this one.

**Files in this folder:**
- `source/zhwikisource-CADAL01060126-djvu-10-oldid2125439.wikitext`: the content of one Wikisource page revision, **unmodified**.
  - 602 bytes, UTF-8 without BOM. It has two LF line endings and no final newline.
  - Its SHA-1 equals the revision SHA-1 that the wiki publishes (§1).
- `source/SHA256SUMS`: its SHA-256, `c9c85ed3298707b95beb7d562d09c6f19d975c047a6fabc2998d7b79e089c435`.
- `source/.gitattributes`: turns off line-ending conversion, so a Git checkout keeps the bytes, and therefore the hash, identical. It is the same file as the Coptic and Greek samples'. This repository has `core.autocrlf=true`.

**Why the whole record is kept.** It is the smallest unit whose hash the source publishes, and the licence allows it (§2). It also carries the page's proofreading status. Nothing else was kept in the repository. The scan, the other revision and the API responses are evidence only, in `data/verification/20261027-001/task-016/` (local, not committed).

## 1. Identity, as attested

| Field | Value | Attested by |
|---|---|---|
| Project | Chinese Wikisource (`zh.wikisource.org`). A ProofreadPage transcription: one page of a scanned book, transcribed and checked against the scan | Wiki API |
| Page | `Page:CADAL01060126 四明叢書·四明人鑑.djvu/10`, page id `1060902` | Wiki API |
| **Pinned revision** | **`oldid` 2125439**: 2022-04-22T07:17:27Z, user `Ikan`, comment `/* 已核对 */`, tags `proofreadpage-quality4`, `wikieditor`. It was still the latest revision on retrieval | Wiki API (`prop=revisions`, `lastrevid`) |
| Revision SHA-1 | `bcd27f96d0079b33d2b401e2d759d4efb33a2b40` from the API. **It equals the SHA-1 of the 602 bytes retrieved** | Wiki API; computed here |
| Proofreading status | **Quality 4, 已核对 (validated)** | Wiki API (`prop=proofread`); the record's `<pagequality level="4" …/>` |
| Page history | **Two revisions:**<br>• `2034850`, 2021-06-08T02:50:02Z, `Stevenliuyi`, `/* 已校对 */`. It created the page directly at quality 3 (proofread).<br>• `2125439`, the validation. Compared with `2034850` it changes one character, 書缺有**間** → 書缺有**閒** (U+9593 → U+9592), which matches the scan (§3), and the quality from 3 to 4.<br>No import, bot or external source is named in the history | Wiki API; both revisions retrieved and compared |
| `pagequality` user | The record says `user="Unite together"`, which is not the name the history shows for either revision. Possibly a renamed account. **Not resolved** | Record; Wiki API |
| Book (Wikisource index) | `Index:CADAL01060126 四明叢書·四明人鑑.djvu`: Title 四明人鑑, Language `zh-hant`, Editor 劉慈孚, Illustrator 虞琴, Year 1880. Its page list marks page 10 as leaf "1R" of the section "序二至五" (prefaces 2 to 5). Its progress field says 75% 已校对 | Index page wikitext |
| Scan | Wikimedia Commons, `File:CADAL01060126 四明叢書·四明人鑑.djvu`: 6,162,402 bytes, SHA-1 `7a0b4d1ab6a8959f6c0d541d08a781aa9ac615cf`, uploaded 2019-11-08 by `Wmr-bot`. Its `{{Book}}` template gives: Author (民國)张寿镛; Title 四明叢書·四明人鑑; Publisher 鄞县張氏約園; Publication date 民國二十六年(1937); Source CADAL `01060126`; Institution Tsinghua University. Its licence section carries the tag `{{PD-old}}`, recorded as evidence (§2) | Commons file page and `imageinfo` |
| Printed edition | The 四明叢書 printing reproduced by the scan: **1937 according to Commons**. **The work is dated 1880 by the Wikisource index.** Neither date was verified, and **the demonstration shows no date** | Commons; Index |
| Author of this preface | **Not named on this page.** The preface continues on page 11, which was not used. Not identified | Record |
| Content | A preface (序) praising the region's notable people and introducing a compilation by 劉午亭 with portraits by 虞譜薰, as the text itself says. **Quoted for identification only**: no translation, interpretation or historical claim is added | Record |

**Source URLs** (all retrieved 2026-10-30):
- **Pinned revision:** <https://zh.wikisource.org/w/index.php?title=Page:CADAL01060126_%E5%9B%9B%E6%98%8E%E5%8F%A2%E6%9B%B8%C2%B7%E5%9B%9B%E6%98%8E%E4%BA%BA%E9%91%91.djvu/10&oldid=2125439>
  - **Exact bytes** (the record): the same URL with `&action=raw`. The HTTP response gave `Content-Type: text/x-wiki; charset=UTF-8` and `Last-Modified: Fri, 22 Apr 2022 07:17:27 GMT`.
  - **History (lists the contributors):** <https://zh.wikisource.org/w/index.php?title=Page:CADAL01060126_%E5%9B%9B%E6%98%8E%E5%8F%A2%E6%9B%B8%C2%B7%E5%9B%9B%E6%98%8E%E4%BA%BA%E9%91%91.djvu/10&action=history>
- **Index:** <https://zh.wikisource.org/wiki/Index:CADAL01060126_%E5%9B%9B%E6%98%8E%E5%8F%A2%E6%9B%B8%C2%B7%E5%9B%9B%E6%98%8E%E4%BA%BA%E9%91%91.djvu>
- **Scan:** <https://commons.wikimedia.org/wiki/File:CADAL01060126_%E5%9B%9B%E6%98%8E%E5%8F%A2%E6%9B%B8%C2%B7%E5%9B%9B%E6%98%8E%E4%BA%BA%E9%91%91.djvu>. Only page 10, as a 1,920 px JPEG thumbnail, was downloaded for the comparison in §3.

**Size note.** The API reports the revision's size as 509 bytes. That is the page body alone. The 602 bytes of the record also hold ProofreadPage's 70-byte header and 23-byte footer (§3), and the published SHA-1 covers all 602 bytes.

## 2. Rights

This is a research assessment following [RIGHTS_EVALUATION_TEMPLATE](../../research/RIGHTS_EVALUATION_TEMPLATE.md), not a legal determination.

**Layers.**
- **Evaluated, used:** the Wikisource transcription at revision 2125439, the exact digital edition stored here. Its licence comes from the Wikimedia Terms of Use under which it was contributed.
- **Recorded, not independently assessed:** the Commons scan and its `{{PD-old}}` tag. The tag is the file page's own statement, recorded here as evidence. This project has not established the rights status of the scan. The scan was used only to check the transcription. It is not stored in the repository and would not be shown.
- **Not independently established:** the rights in the underlying printed work (the 1937 printing, the 1880 work).
  - The contributors' licence covers what they contributed. It does not by itself establish anything about the printed work.
  - The only evidence here about the printed work is the Commons tag and the dates as Commons and the Wikisource index give them.
  - **Nothing is inferred from the age of the text.**

**Statements, verbatim:**
1. **Wikimedia Terms of Use, 2014–2023 version** (`Policy:Terms of Use`, `oldid` 98524). The current Terms list it as "effective from June 16, 2014, until June 7, 2023". Both revisions of the page fall in that period. Its licensing requirement for contributed text:

   > When you submit text to which you hold the copyright, you agree to license it under:
   > * Creative Commons Attribution-ShareAlike 3.0 Unported License ("CC BY-SA"), and
   > * GNU Free Documentation License ("GFDL") (unversioned, with no invariant sections, front-cover texts, or back-cover texts).
   >
   > (Re-users may comply with either license or both.)

   Its attribution clause for re-users:

   > When you re-use or re-distribute a text page developed by the Wikimedia community, you agree to attribute the authors in any of the following fashions: … Through hyperlink (where possible) or URL to the page or pages that you are re-using (since each page has a history page that lists all authors and editors); … or … Through a list of all authors …

   It also asks re-users to "clearly indicate that the original work has been modified" and to include "a licensing notice stating which license the work is released under, along with either a hyperlink or URL to the text of the license or a copy of the license itself."
2. **Current Terms of Use** (revision 598588, 2026-10-25). Text contributed under them is licensed under "Creative Commons Attribution-ShareAlike 4.0 International License ("CC BY-SA 4.0")" and the GFDL. Both revisions of this page were saved earlier, under statement 1. For re-users, the current Terms also say:

   > **Modifications or additions to material that you reuse:** When modifying or making additions to text that you have obtained from a Project Website, you agree to license the modified or added content under CC BY-SA 4.0 or later …

   > To determine the license that applies to the content that you seek to reuse or redistribute, you should review the page footer, page history, and discussion page.

   The page history is in the saved evidence. The page footer and the discussion page were not fetched in tasks 016–017; **task 018 checked them before display** and found no conflicting restriction (§11).
3. **Chinese Wikisource edit notice today** (`MediaWiki:Wikimedia-copyrightwarning`): 「點擊…以後，就表示您同意依據CC BY-SA 4.0和GFDL不可逆轉地釋出貢獻」. This is today's notice, not the one in force in 2021–2022.
4. **Commons scan:** its licence section carries `{{PD-old}}`, and its `extmetadata` says LicenseShortName "Public domain" and Copyrighted "False". These are the file page's own statements. They are recorded as evidence, not as a determination made here.
5. **Wikimedia's legal note on the move to CC BY-SA 4.0:** Meta-Wiki, `Terms of use/Creative Commons 4.0/Legal note`, revision 29883327 (2026-01-04, task 017). It describes itself as accompanying "the current discussion on upgrading the default license for Wikimedia from Creative Commons Attribution-ShareAlike 3.0 Unported…". It is an explanatory note, not the Terms themselves. Its section "Mechanism for the upgrade":

   > After the Terms are amended, text changes and new additions will be licensed under CC BY-SA 4.0 (for projects other than Wikidata). …
   >
   > Under Section 4(b) in the 3.0 version of the license, adaptations may be released under the new version of the license: …
   >
   > … After the Terms of Use are modified to use version 4.0, an article may be used under the 4.0 version of the license according to the attribution requirements in the Wikimedia Terms of Use.
6. **CC BY-SA 3.0 Unported legal code**, as served by creativecommons.org on 2026-10-30 (`/licenses/by-sa/3.0/legalcode`, page title "Legal Code - Attribution-ShareAlike 3.0 Unported", task 017). §4(b):

   > You may Distribute or Publicly Perform an Adaptation only under: (i) the terms of this License; (ii) a later version of this License with the same License Elements as this License; (iii) a Creative Commons jurisdiction license (either this or a later license version) that contains the same License Elements as this License (e.g., Attribution-ShareAlike 3.0 Unported) ("Applicable License"). …

   - **Wording difference:** the legal note quotes the same clause differently. It gives "(e.g., Attribution-ShareAlike 3.0 US))" in item (iii) and adds an item (iv), "a Creative Commons Compatible License". The difference is recorded, not resolved. Item (ii), the one relied on here, is the same in both.
   - **Other sections:** §1(a) defines "Adaptation". §4(a) and §4(c) set the notice and attribution conditions for the Work itself.

**Licence basis for this exact revision [R].** This is a research reading, not a legal determination.
- **Originally granted: CC BY-SA 3.0 Unported, and the GFDL.**
  - Both revisions, `2034850` (2021-06-08) and `2125439` (2022-04-22), were saved while the 2014–2023 Terms were in force (statement 1).
  - The page had no later revision on 2026-10-30 (`lastrevid` 2125439). So none of its text was contributed under the current Terms.
- **A later version is available: CC BY-SA 4.0.**
  - CC BY-SA 3.0 §4(b)(ii) allows an Adaptation to be distributed under a later version with the same licence elements (statement 6).
  - Wikimedia's legal note says that after the amendment "an article may be used under the 4.0 version of the license", with the Terms' attribution requirements (statement 5).
  - The current Terms ask re-users to license their own modifications under CC BY-SA 4.0 or later (statement 2).
  - **Not determined here:** whether 4.0 also governs an unchanged copy of this revision.
- **What the specimen follows: CC BY-SA 3.0 Unported**, <https://creativecommons.org/licenses/by-sa/3.0/> (legal code <https://creativecommons.org/licenses/by-sa/3.0/legalcode>).
  - It is the licence the contributors actually granted for this revision.
  - Its conditions are kept in full: attribution, the licence notice with a link, an indication of changes, and ShareAlike for anything derived.
  - CC BY-SA 4.0 is not needed for this use. Wikimedia's legal note describes it as including "the same general attribution and sharealike requirements" as 3.0, in its rendered text (in the wikitext the word "attribution" is a link; `meta-cc4-legal-note.wikitext`, §10).
- **Not used:** the GFDL alternative, because it requires a copy of the licence text with every copy.
- Whether a faithful transcription of an old printed text attracts copyright at all varies by jurisdiction. The licence is followed regardless.
- **Page footer and discussion page,** which the current Terms point re-users to (statement 2): checked in task 018 (§11). The footer carries only the site-wide notice naming CC BY-SA 4.0, and there is no discussion page.

**Checks:**
- **Conflicts:** none found in the saved evidence (the page history, today's edit notice and both versions of the Terms). The Commons `{{PD-old}}` tag is recorded as evidence only, not as a determination.
  - The Terms' "imported text" exception would apply to text copied from elsewhere under another compatible licence. The page history names no import or outside source, and the page was created and validated by named users. The origin of its first text (typed or OCR) is **not stated**.
- **Access:** no account, agreement, payment or gated material. Only public, unauthenticated requests were made: the MediaWiki API and `action=raw` of zh.wikisource, Commons and foundation.wikimedia.org, one Commons thumbnail, the IANA registry and Unicode's `UnicodeData.txt`. Task 017 added the Meta-Wiki API (the legal note) and the CC BY-SA 3.0 legal code. Nothing was accessed in bulk. Request handling: §10.

**Conditions** (CC BY-SA 3.0 §4, and the Terms' attribution clause):
- **Attribution:** credit the contributors, through a link to the page and its history, which lists them; give the title and the URI. Both contributors are named below.
- **Licence notice:** name CC BY-SA 3.0 and link to it.
- **Changes:** indicated conservatively. The display would say that it shows an excerpt of the page without its wiki markup, with the characters unchanged.
- **ShareAlike:** kept conservatively.
  - Under §4(b) an Adaptation may be distributed only under CC BY-SA 3.0, a later version with the same licence elements, or the other licences listed there.
  - **Not determined here:** whether a particular operation, such as adding punctuation, dividing the text or translating it, makes an Adaptation (§1(a)).
  - Any text derived from this record would be treated as carrying attribution and ShareAlike.

**Proposed attribution [R]:**
> Classical Chinese text: 四明人鑑, preface page (序), Chinese Wikisource transcription "Page:CADAL01060126 四明叢書·四明人鑑.djvu/10", revision 2125439 (proofread by Stevenliuyi, validated by Ikan; history: \<history URL\>), \<pinned revision URL\>, licensed under CC BY-SA 3.0, <https://creativecommons.org/licenses/by-sa/3.0/>. Shown: the page's heading and text, without wiki markup; characters unchanged. Scan: Wikimedia Commons, File:CADAL01060126 四明叢書·四明人鑑.djvu (Tsinghua University, via CADAL), marked public domain on Commons.

The labels around it would be localized; the notice itself is shown as given.

**Licence assessment (D-084, D-094), not an authorization.** Read against CC BY-SA 3.0 alone, with the attribution and licence notice above:
- **Would be permitted:** local storage, private reading, public display, redistribution, standard text search and commercial use. ShareAlike applies to any adaptation.
- **Not assessed:** embeddings, RAG/LLM inference and model training. Whether their outputs are adaptations under ShareAlike is not settled here.

That is what the licence would permit. It is **not permission to perform any of these uses**.

**Actually done or proposed, within this run's delegated scope:**
- **Done (task 016):** local storage of this one 602-byte record, uncommitted, under the run's authorization for routine sample selection.
- **Proposed (a later task, §8):** private local display of the heading and text to the local operator, with the attribution and licence notice, as isolated demonstration data. This is within the already authorized M05 demonstration scope. It is not owner editorial approval, and not a dataset, import or public-use authorization.
- **Not authorized:** commits, redistribution, public display or deployment, indexing or search, any AI use, commercial use, import, and any catalogue, API or database entry.
- **No owner decision.** No dataset-level authorization for Wikisource is recorded (D-084, D-094). Any wider use needs one, and every further page needs its own check: its revision, its proofreading status and whether its text was imported under another licence.
- **Suitability:** suitable **only** as an isolated demonstration of Han script in Traditional characters. It is never a witness, a parallel or part of any tradition's corpus.

**Classification:** **VS** (verified suitable under stated conditions), for this record and this use.

## 3. The excerpt

**Boundaries, by byte offset in the record** (0-based, end exclusive):

| Bytes | Content | Used | SHA-256 of the range |
|---|---|---|---|
| 0–70 | `<noinclude><pagequality level="4" user="Unite together" /></noinclude>`: the ProofreadPage header | No | — |
| 70–73 | `序`: the page's heading | **Yes, heading** | `6f47a97d45b03124f1d03c53deceed3aa01689a5e20ba55b84a8a76683bac1fd` |
| 73–75 | Two LF characters: the paragraph break between heading and text | No (structure only) | — |
| 75–579 | The text: 168 characters, one line, no markup | **Yes, text** | `70365effde919747ab7fd2109e10c29c86bc1390fb59c12cd8c1889d606ab262` |
| 579–602 | `<noinclude></noinclude>`: the ProofreadPage footer | No | — |

**The excerpt is the whole text of the page.** Nothing on the page is left out except the wiki wrapper. The page ends in mid-phrase (…或明吾心所), and the preface continues on page 11, which is **not used**. The display should say that the text continues in the source.

**Heading:** 序

**Text** (168 characters, verbatim from bytes 75–579):

> 四明為人才淵藪之區周秦以上書缺有閒自漢大里黃公翊贊太子箸在史冊而姓名之相傳里居之所在紛紛籍籍已不可窮詰降及唐宋人物彪炳頗難指屈其一藝之長一節之善尤不可更僕數崑亭劉君午亭幼習舉子業長鄙棄之氾濫于唐宋詩古文不名一家自從陳孝廉駿孫遊學日進所作詩文亦駸駸入古曾編四明百卅人物傳倩虞君譜薰為之圖豈謂吾郡人物囊括於是哉大凡人之著書各有命意或明吾心所

**Extraction rules [R]** (for the later provider):
1. Verify the record's SHA-256 before anything else.
2. Accept only this shape:
   - the ProofreadPage header `<noinclude><pagequality …/></noinclude>`;
   - the heading, two LF characters, and one line of text;
   - the footer `<noinclude></noinclude>`.

   Refuse anything else, including any markup character (`{ } [ ] < > & '`) in the body.
3. Take the heading and the text exactly as stored:
   - no NFC, NFKC or other normalization;
   - no variant mapping (為 stays 為, 閒 stays 閒);
   - no Traditional/Simplified conversion;
   - no punctuation, spaces, line breaks, sentence division or column layout added.
4. The two LF characters separate the heading from the text. They are structure, not characters to display.

**Punctuation.** The printed page has none, and the transcription has none. The specimen therefore shows none and has no editorial punctuation to label.
- UI_UX_GUIDELINES' rule that modern editorial punctuation is shown as stored and labelled has nothing to apply to here (§5).
- The scan shows a small mark to the right of 序. It is not transcribed and **not interpreted**.

**Character forms: what the transcription preserves and what it does not.** Claude compared the 169 characters with the scan of page 10, column by column (1,920 px, right to left, with enlarged crops). It is Claude's reading, not an expert collation.
- **One normalization was found.** The print has **爲** (U+7232) twice: column 2 (四明爲人) and column 8 (譜薰爲之). The transcription has **為** (U+70BA) in both places. The enlarged crops are in the evidence folder.
- **The validated 閒** (U+9592, column 2, 書缺有閒) matches the print. The first revision had 間.
- **No other difference was found.** Differences of glyph style between the 1937 print and modern fonts, for example in 習 or 黃, are variation within the same code point and are not recorded.
- **The specimen shows the transcription's characters** and does not restore 爲, because that would be an edit by this project. Proposed note [R]: "Characters as transcribed on Wikisource; the transcription does not reproduce every printed character form."

**Layout.** On the scan the heading stands in its own column, and the 168 characters fill eight columns of 21 characters each, read top to bottom and right to left. Splitting the stored text every 21 characters reproduces those columns exactly.
- The transcription joins the columns into one line, and the specimen would reflow it horizontally, as UI_UX_GUIDELINES asks.
- The vertical layout and the column breaks are **not reproduced**.
- The margin text of the print (四明人鑑, 序, 四明叢書 and a leaf number) is not in the transcription and is not used.

## 4. Characters, language and direction

**Characters** (`checks/excerpt-analysis.json` in the evidence):
- 169 characters (the heading and 168 in the text), **124 distinct**.
- All of them are in **CJK Unified Ideographs** (U+4E00–U+9FFF), from U+4E00 to U+9EC3. All have Script=Han.
- **None** of these: CJK Extension A–G, compatibility ideographs, private-use characters, ideographic variation sequences, punctuation or whitespace.
- **Normalization:** unchanged by NFC and NFKC.
- **Most frequent:** 之 ×8, 人 ×5, then 明, 所, 不, 物 and 一 ×3 each.
- **The 124 distinct characters, in code-point order:**

  一上不之于亦亭人以作倩傳僕入公其冊凡劉區卅午及古可史各名君吾周命哉唐善囊四圖在大太姓子孝孫學宋家尤居屈崑已幼序廉彪從心意或所才括指數文於日明是更書曾有棄業氾淵漢濫炳為物百相秦窮箸節籍紛編缺翊習而自舉著薰藝藪虞詩詰謂譜豈贊進遊郡鄙里長閒降陳難頗駸駿黃

**Language tag [R]: `lzh-Hant`.** Evidence:
- **IANA Language Subtag Registry** (File-Date 2026-09-17):
  - `lzh`: "Literary Chinese", Macrolanguage `zh`;
  - `Hant`: "Han (Traditional variant)".
- **The source** declares only the book's language, `zh-hant`, in the Wikisource index. It has no `lzh` of its own.
- **The text** is classical prose (文言). That is Claude's reading of the text, not a statement of the source.
- **The project:** UI_UX_GUIDELINES §4 names `:lang(lzh)` for the Han (Traditional) stack, and [BUDDHIST_SOURCES](../../research/BUDDHIST_SOURCES.md) tags CBETA's Chinese as `lzh`.
- **Why `Hant`:** it states the Traditional script explicitly, which browsers may use when they pick a fallback font for Han, and `:lang(lzh)` still matches `lzh-Hant`. Whether Chrome treats `lzh` or `lzh-Hant` like `zh-Hant` in its font fallback is **not verified**. The next step checks it (§8).
- **Alternatives for review:** plain `lzh`, as the guideline literally writes it; or the source's `zh-Hant`.

**Direction: `dir="ltr"`, horizontal.**
- **Unicode:** in `UnicodeData.txt` (Last-Modified 2026-09-01), the range U+4E00..U+9FFF has bidi class `L`. All 124 characters lie in it.
- **The guideline:** UI_UX_GUIDELINES says Classical Chinese "is displayed horizontally".
- **The print is vertical.** That layout is recorded here (§3), not reproduced.

## 5. What this sample supports, and what still needs a later sample

**Supports:**
- **M05 acceptance 5, L10N-11 and RDR-14, Classical Chinese** (one of the four scripts): Han characters in Traditional forms, in classical prose. There are 124 distinct ideographs, all in the BMP.
- **Line breaking in unpunctuated Han text.** Breaks fall between ideographs, at narrow widths and large sizes, with the text kept exact.
- **`lang`/`dir` on a Han container** and the `:lang(lzh)` stack, including whether the browser chooses Traditional rather than Japanese or Simplified fonts.
- **"As transcribed",** including a documented normalization by the transcription (爲 → 為) that the display must not "correct".

**Does not support.** These are **not manufactured**; each needs another sample if it is wanted:
- **Modern editorial punctuation** (，。、「」 and so on), its labelling as editorial (UI_UX_GUIDELINES), and the line-start and line-end rules for punctuation. This page has none. A punctuated Buddhist text such as CBETA's would be a separate sample with its own rights review (§7).
- **Characters outside the BMP** (CJK Extensions B–G), compatibility ideographs, private-use or CBETA gaiji characters, and ideographic variation sequences.
- **Interlinear double-line notes** (雙行夾注), vertical layout, ruby or other annotation, and Han mixed with romanized text.
- **Classical Chinese in the reader,** in witness data or in parallels (for example Āgama parallels).
- **A Buddhist or other religious text.** This one is deliberately secular (§7).

## 6. Keeping the demonstration separate from real data

**Proposed [R],** following the accepted Greek and Coptic pattern (tasks 011 and 014):
- **Separate asset and provider.**
  - A byte-identical copy would go to `frontend/ReligionTexts.Web/wwwroot/demo/classical-chinese/`. The existing root `.gitattributes` rule already turns off line-ending conversion for `wwwroot/demo/`.
  - A demonstration provider would read only that static file, and show it only if the SHA-256 of the received bytes is the one above.
  - No database, API, import or catalogue entry.
- **Separate screen.**
  - **Placement:** reached only from **Settings › Demonstrations**, beside the Greek and Coptic demonstrations, with a way back.
  - **Labels:** labelled *Demonstration data*. It would say the page comes from a preface to a local biographical compilation and is used only to show Han script.
  - **What it shows:** the heading and the text, the notes of §3 (characters as transcribed, text continues in the source), the attribution and licence notice (§2), and the source identity with the SHA-256.
- **Not shown:** in the library, the tradition pages, the works lists, any reader version, search or the timeline.
- **Not linked:** from the John reader or its research panel, including Witnesses and Parallels.
- **No relationship.** No alignment, reference mapping, witness, parallel or historical relation to John, to the Buddhist corpus or to any other work.
- **Nothing added:** no translation, punctuation, date, place, author or interpretation of the content.

## 7. How the record was chosen

A bounded search, as the task asked: one well-supported source, not a survey.
1. **Criteria:**
   - a neutral documentary or literary text, not a religious corpus;
   - explicit terms for the **exact digital edition**;
   - a pinned, immutable revision with a published hash;
   - a transcription tied to one identified printed edition;
   - no SuttaCentral or Bilara (D-076);
   - no account, payment or agreement.
2. **Checked and not used:**
   - **CBETA** (BS-04, BS-24). It is already researched in this project, has explicit terms (non-commercial, CC BY-NC-SA 3.0 Taiwan, with its statement) and pinned commits. It was not used because its texts are the Phase 1 Buddhist corpus (Chinese Āgamas and Mahāyāna sūtras). The Heart Sutra is even a proposed later slice (OPEN_QUESTIONS), so a CBETA specimen would suggest a corpus addition. The Taishō publisher's asserted copyright (BK-6) also remains open. Nothing was downloaded from it in this task.
   - **Kanseki Repository** (`kanripo` on GitHub). Its only licence statement found is the GitHub organization description, "Licensed as CC BY SA 4.0".
     - The repositories inspected, `KR1h0004` (論語) and `KR4b0008` (陶淵明集), have no licence file, and GitHub reports no licence for them.
     - `https://www.kanripo.org/about` answered 403.
     - Their files declare base editions taken from other databases (`BASEEDITION CHANT`, and `WYG`, the Wenyuange Siku Quanshu), whose own terms were not established.
     - So the rights of the exact digital edition could not be verified. The Analects is also a classic of another tradition.
   - **Chinese Wikisource, main namespace, 桃花源記** (revision 2620894). It has the same licence terms, but it is a collated reading text built from variant-reading templates, footnotes and language-converter markup, with recent edits by temporary accounts. It is not a transcription of one edition.
   - **Chinese Wikisource, Page namespace, 箋註陶淵明集 (四部叢刊)**, page 2. It was imported by a bot in 2017 ("匯入《四部叢刊》") without naming its source, and is at quality 1, 未校对 (not proofread).
3. **Chosen:** a **validated** (quality 4) page of a scan-backed transcription.
   - Chinese Wikisource had 1,863 validated pages on 2026-10-30, mostly modern documents. 四明人鑑 is a classical-language, secular compilation among them.
   - **Page 10** is a full page of prose with no markup in its body and no punctuation. Its 168 characters wrap over several lines at narrow widths.
   - Page 1 (the cover title, four characters) is too short.
   - Other sources and sites were not examined.

## 8. Implementation proposal (one later bounded task; not done now)

**Carried out in task 018** (§11). The proposal is kept here as it was reviewed.

**One bounded task: a Classical Chinese script specimen from this record.** It would show the heading and text in an isolated, labelled demonstration (§6), in en/uk/ru, light and dark.

**Step 1, first: installed fonts, with code-point, glyph and line-break checks.** No font is downloaded or added.
- **Installed fonts on this machine** (`C:\Windows\Fonts`, checked 2026-10-30):
  - **Traditional Chinese:** only `msjh.ttc` (Microsoft JhengHei, a sans-serif).
    - `mingliub.ttc` (the MingLiU ExtB family) is present, but `mingliu.ttc` (MingLiU and PMingLiU) and `kaiu.ttf` (DFKai-SB) are **not**. So no Traditional Ming (serif) font is installed.
    - RDR-14 asks for a serif reading font, so a sans-serif result must be reported as such.
  - **Other Han fonts:** Simplified Chinese (Microsoft YaHei, SimSun), Japanese (Yu Gothic, MS Gothic) and Korean (Malgun Gothic) are installed. They would draw some characters in other regional forms.
- **Stack:** add only a `:lang(lzh)` stack of installed Traditional fonts, then generic fallbacks [R]. No `@font-face`, no CDN.
- **Coverage:** a read-only `cmap` check (as in task 015's inspection script, extended to `.ttc` collections) that the chosen font maps all 124 code points.
- **Real Chrome:** CDP `CSS.getPlatformFontsForNode` must show every Han glyph in the intended Traditional font.
  - It must never fall back to the Japanese, Simplified or Korean fonts above.
  - There must be no missing glyph and no web-font request.
  - A control with the stack removed shows which font Chrome picks for `lzh-Hant` on its own.
- **Glyph forms:** enlarged screenshots of a few characters, compared against the Japanese and Simplified controls, as a check that Traditional forms are drawn.
- **Text:**
  - the DOM text equals the extracted heading and text exactly, one text node each, in `lang="lzh-Hant" dir="ltr"`;
  - no normalization, letter spacing, justification, `word-break: keep-all` or hyphenation.
- **Line breaks:** at 320/360/768/1280/1920, at reading sizes 16 and 28, and at 200% and 400% zoom:
  - lines break only between ideographs;
  - nothing overflows or scrolls sideways;
  - the lines, read back through DOM ranges, rejoin to the exact text with nothing inserted.
- **Keyboard and contexts:** keyboard access, en/uk/ru, light and dark.
- **Regression:** the Greek and Coptic demonstrations and the John reader unchanged; the API and source smoke.

**Step 2: the specimen,** only if step 1 passes:
- **Code:** the asset, a provider with the SHA-256 check, and a parser that accepts only the shape in §3 and refuses anything else.
- **Page:** one page reached from Settings › Demonstrations, showing the heading and text in a `lang="lzh-Hant" dir="ltr"` container.
- **Notes:** the character-form note, the "continues in the source" note, and the §2 attribution and licence notice. Labels are localized; there is no translation.

**Decision point.** If the installed fonts fail, the task reports it with screenshots. Failures would be a missing glyph, wrong regional forms or no Traditional font. The task does not work around a failure. It proposes the smallest remedy for a later reviewed task: a self-hosted OFL Traditional Chinese serif font, Noto Serif TC (R-10, OQ-22), with its licence file confirmed.
- **Delegated:** an ordinary, verified, self-hosted OFL font (UX-04).
- **For review:** that font's size. Its full files are several megabytes, and the guidelines say "load on demand only" and forbid aggressive subsetting. Its delivery would need review.
- **Owner decision:** only a non-OFL or paid font, or a font CDN.

**Not in it:** the reader, the catalogue or API, other scripts, RTL, vertical layout, punctuation, and any translation, date or interpretation.

## 9. Open points for review

1. **Licence basis.** The specimen follows the originally granted CC BY-SA 3.0. CC BY-SA 4.0 is available as a later version under §4(b), and per Wikimedia's legal note for articles after the 2023 amendment. Whether 4.0 also governs an unchanged copy is not determined (§2). Task 018 checked the page footer (the site-wide notice only) and found no discussion page (§11).
2. **Dates and the Commons tag.** 1937 for the printing (Commons) and 1880 for the work (Wikisource index) are recorded, not verified, and not shown. The Commons `{{PD-old}}` tag is evidence, not an established determination about the printed work.
3. **The `pagequality` user name** differs from the history. Recorded, not resolved.
4. **爲 printed, 為 transcribed.** The display shows the transcription's character with a note [R]. The alternative is another page, not an edit.
5. **Language tag [R].** Task 018 uses `lzh-Hant`. The alternatives remain for review: `lzh`, as the guideline writes it, or the source's `zh-Hant`.
6. **No installed Traditional serif font** on this machine (§8). RDR-14 asks for serif reading text. Task 018 renders in the sans-serif Microsoft JhengHei, so the serif criterion was an **unresolved limitation** (§11). Task 019 sets the specimen in a self-hosted serif, Noto Serif CJK TC (§12), checked in Chrome on Windows 11 only.
7. **Punctuation coverage.** This sample cannot cover editorial punctuation. A second, punctuated sample, for example from CBETA with its non-commercial terms, would be a separate decision.
8. **Committing.** Whether to commit `source/` and this manifest is the owner's choice. The licence would allow redistribution with the notice; it is not authorized.

**Evidence:** `data/verification/20261027-001/task-016/` (local, not committed). It holds:
- the pinned and first revisions;
- the API provenance record and revision history;
- both versions of the Terms of Use;
- the scan page and the enlarged crops;
- the IANA registry extract and the `UnicodeData.txt` lines;
- the excerpt analysis;
- the scripts used.

## 10. Evidence summary for review (task 017)

**Who fetched what.** Claude fetched everything below: in task 016, unless marked task 017.
- **Review has independently fetched none of it.** Its own anonymous request for the raw revision was answered 403, and its web tool could not open the old Terms revision.
- **Review has read** the official CC BY-SA 3.0 conditions.
- **This task's requests** sent a generic client identifier and were answered 200. Why review's request got 403 is not known here. No access control or bot check was bypassed.

**Revision metadata** (`provenance.json`, retrieved 2026-10-30T09:41:57Z):

| Item | Value |
|---|---|
| Page | `Page:CADAL01060126 四明叢書·四明人鑑.djvu/10`, page id 1060902 |
| Revision `2034850` | 2021-06-08T02:50:02Z, `Stevenliuyi`, `/* 已校对 */`, quality 3. API size 509, SHA-1 `9979a7dd9025cee98dad1d7b9df0132957d0e767` |
| Revision `2125439`, pinned | 2022-04-22T07:17:27Z, `Ikan`, `/* 已核对 */`, tags `proofreadpage-quality4` and `wikieditor`, quality 4. API size 509, SHA-1 `bcd27f96d0079b33d2b401e2d759d4efb33a2b40` |
| Latest revision on retrieval | `2125439` |
| Raw response | HTTP 200, `Content-Type: text/x-wiki; charset=UTF-8`, `Last-Modified: Fri, 22 Apr 2022 07:17:27 GMT` |

**The stored file:** `source/zhwikisource-CADAL01060126-djvu-10-oldid2125439.wikitext`.
- 602 bytes, UTF-8 without BOM, two LF characters, no final newline.
- SHA-256 `c9c85ed3298707b95beb7d562d09c6f19d975c047a6fabc2998d7b79e089c435`, also in `source/SHA256SUMS`.
- SHA-1 `bcd27f96d0079b33d2b401e2d759d4efb33a2b40`, equal to the API's revision SHA-1.

**Extraction boundaries.** They reproduce with standard tools. `tail -c +N` counts from 1. All commands below were run in task 017 and gave these results.

| Part | Bytes (0-based, end exclusive) | Command | Result |
|---|---|---|---|
| Header, not used | 0–70 | `head -c 70 FILE \| sha256sum` | `4e8c4fffb31a226124b977531f7bce295a99a7ddf67ab468ee1a7e9d096be043` |
| Heading 序 | 70–73 | `tail -c +71 FILE \| head -c 3 \| sha256sum` | `6f47a97d45b03124f1d03c53deceed3aa01689a5e20ba55b84a8a76683bac1fd` |
| Separator | 73–75 | `tail -c +74 FILE \| head -c 2 \| od -An -tx1` | `0a 0a` |
| Text, 168 characters | 75–579 | `tail -c +76 FILE \| head -c 504 \| sha256sum` | `70365effde919747ab7fd2109e10c29c86bc1390fb59c12cd8c1889d606ab262` |
| Footer, not used | 579–602 | `tail -c +580 FILE` | `<noinclude></noinclude>` |

**Policy texts.** The saved copies are the revisions' wikitext as the MediaWiki API returns it, or the page as served. They are in `data/verification/20261027-001/` (local, not committed).

| Text | Identity | Saved copy and SHA-256 | Fetched in |
|---|---|---|---|
| Wikimedia Terms of Use, 2014–2023 | foundation.wikimedia.org `Policy:Terms of Use`, `oldid` 98524 (2014-07-08). The current Terms list it as "effective from June 16, 2014, until June 7, 2023" | `task-016/source-fetch/simingrenjian-p10/wikimedia-terms-of-use-2014-2023-oldid98524.wikitext`, `46617e3576a507b8f83a0cf7b28b60e43817ad93cc5d747a558b503e7d1cc6de` | task 016 |
| Wikimedia Terms of Use, current | the same page, revision 598588 (2026-10-25) | `task-016/source-fetch/simingrenjian-p10/wikimedia-terms-of-use.wikitext`, `c96ef93b439ff9b8242dc3233f41ede57c0984ef9153fafa51aa5f8cf0678832` | task 016 |
| Legal note on CC BY-SA 4.0 | meta.wikimedia.org `Terms of use/Creative Commons 4.0/Legal note`, revision 29883327 (2026-01-04), revision SHA-1 `e2a996ddb0aef635f3d6b24b1ce9f0e948bb7b3b` | `task-017/policy/meta-cc4-legal-note.wikitext`, `6df54fb9fd90ce89b3101d964af4d49ef64728ad507808c22399ecacd6981c18` | task 017 |
| CC BY-SA 3.0 Unported legal code | creativecommons.org `/licenses/by-sa/3.0/legalcode`, `Last-Modified: Thu, 01 Oct 2026 17:09:56 GMT` | `task-017/policy/cc-by-sa-3.0-legalcode.html`, `c33d7ebdbcc5c8db073e69a794b2ac44805f5d7d9edcfb8b5181a71869a9b7d5` | task 017 |
| Chinese Wikisource edit notice, and the Commons file metadata and tag | `MediaWiki:Wikimedia-copyrightwarning` as of 2026-10-30; `File:CADAL01060126 四明叢書·四明人鑑.djvu`, file-page revision 1103153720 | inside `task-016/source-fetch/simingrenjian-p10/provenance.json`, `aa105321115d17d4deadb143990c81f78fd8dac304eeb209cfc9e0dc4739f922` | task 016 |

**How to reproduce** (public, unauthenticated GET requests; titles percent-encoded as in §1):
- **Revision history:** `https://zh.wikisource.org/w/api.php?action=query&prop=revisions|info|proofread&titles=<page title>&rvprop=ids|timestamp|user|sha1|size|comment|tags&rvlimit=max&rvdir=newer&format=json&formatversion=2`
- **Raw bytes:** the pinned revision URL in §1 with `&action=raw`.
- **Old Terms:** `https://foundation.wikimedia.org/w/api.php?action=query&prop=revisions&revids=98524&rvprop=ids|timestamp|content&rvslots=main&format=json&formatversion=2`
- **Legal note:** task 017 ran `https://meta.wikimedia.org/w/api.php?action=query&prop=revisions&titles=Terms_of_use/Creative_Commons_4.0/Legal_note&rvprop=ids|timestamp|user|sha1|size|content&rvslots=main&format=json&formatversion=2`. That query returns the latest revision. `revids=29883327` in place of `titles=…` would pin it, but that form was not run.

**Not fetched by anyone in tasks 016–017:**
- the transcription page's footer and discussion page (task 018 checked them, §11);
- CADAL's own record;
- the printed book.

**Request handling (redacted).**
- One task 016 request, to the zh.wikisource API, carried the owner's personal data in its User-Agent header. It was one request, with no redirect. It is contained and documented in `task-017/incident-user-agent.txt`. The address is not reproduced anywhere.
- All other requests carried no personal data.
- Task 017's requests send only the anonymous identifier `source-check/1.0`.

## 11. The specimen (task 018, accepted)

### Rights check before display

Public, anonymous GET requests only, with the generic User-Agent `source-check/1.0`. Evidence: `data/verification/20261027-001/task-018/rights/`, with each response's status and SHA-256 in `fetch-log.jsonl`.

**Page footer.** Checked in the pinned revision's view and in the current view; both render revision 2125439.
- **The footer's only notice is Wikisource's site-wide one,** the same on every page:

  > 本站的全部文字在 知识共享 署名-相同方式共享 4.0协议 之条款下提供，附加条款亦可能应用。（请参阅 使用条款 ） 在部份国家和地区，包括中国大陆、澳门和台湾，作者精神权（含署名权）永久有效（ 详情 ）。

- **What the notice says:**
  - the site's text is under CC BY-SA 4.0;
  - additional terms may apply, see the Terms of Use;
  - in some places, including mainland China, Macau and Taiwan, the moral rights of authors, including the right of attribution, are perpetual.
- **Its links:** the CC BY-SA 4.0 deed, the Terms of Use, and `Wikisource:版权信息`. That last page was **not fetched**: the task asked for no further legal research.

**Discussion pages: none.**
- The API reports `Page talk:CADAL01060126 四明叢書·四明人鑑.djvu/10` and `Index talk:CADAL01060126 四明叢書·四明人鑑.djvu` as missing.
- The page's talk tab is a red link.

**The revision itself** (`action=parse`):
- **Category:** only 已核对.
- **Templates:** only the non-existent `Index:…/styles.css`.
- **Rights template:** none.

**Reading: no concrete conflicting restriction was found.**
- The footer is site-wide, and names the current default licence, which is consistent with §2.
- Its note on the right of attribution supports the attribution the specimen gives.
- The specimen is therefore displayed under the originally granted CC BY-SA 3.0, with attribution and ShareAlike kept.

### What was built

**One page:** `/demo/classical-chinese`, reached only from *Settings › Demonstrations*, after the Greek and Coptic demonstrations. It is labelled *Demonstration data*.

**Asset:** a byte-identical copy of the record, in `frontend/ReligionTexts.Web/wwwroot/demo/classical-chinese/`.
- The app's static-asset pipeline serves this file type as `application/octet-stream`.
- So the page offers the unchanged file as a download (602 bytes) rather than opening it.

**Provider:** `ClassicalChineseDemoSampleProvider`.
- It reads only that file, never the API.
- It checks the SHA-256 before anything else, then decodes strict UTF-8.

**Parser:** `ClassicalChineseSpecimen` accepts only the shape in §3:
- the ProofreadPage header, at quality level 4;
- the heading, one empty line, and one line of text;
- the footer.

The heading and the text may hold only U+4E00–U+9FFF. Anything else is refused, and no text is shown. Nothing is interpreted as HTML or wiki markup: Blazor writes the two strings as text.

**Display:**
- **The text:** the heading and the text, each one text node, with `lang="lzh-Hant" dir="ltr" translate="no"`.
- **Layout:** horizontal, at the reading size. Lines break between ideographs wherever the width requires.
- **Nothing added:** no punctuation, spaces, line divisions, normalization, variant mapping or Traditional/Simplified conversion. No translation, date, place, author or relationship.

**Notes on the page:**
- The text continues on the next page of the source.
- **Characters as transcribed:**
  - 爲 U+7232 is the printed form, in both places;
  - 為 U+70BA is the transcription's form, and this page's.
  - The basis of that comparison is stated: Claude's character-by-character check against the scan, not an expert collation.
- **The font:** the installed Microsoft JhengHei, a sans-serif. The serif reading font is not available yet. The display was checked only in Chrome on Windows.

**Source and licence, in en/uk/ru:**
- the transcription page and the book title;
- the revision, its date and the quality level as the file states it;
- the contributors, with the history link;
- CC BY-SA 3.0, as originally granted, with its link;
- the later-version note (§2): 3.0 §4(b), and today's footer naming 4.0; the page does not rely on it;
- the attribution of §2;
- the scan, described as the source's own public-domain statement and not checked here;
- the language tag, described as this project's, beside the source's `zh-hant`;
- links to the revision and its raw bytes, and the retrieval date;
- the download of the unchanged file, and the checksum checked in the browser;
- what the page changes.

**Font stack:** `:lang(lzh)` uses `--rt-font-han-traditional: "Microsoft JhengHei", serif`.
- Installed fonts only: no font file and no CDN.
- The other scripts' stacks are unchanged.

### Fonts and the typography limitation

*Superseded in task 019 (§12): the specimen no longer uses installed fonts. This subsection is kept as task 018 recorded it.*

**Coverage.** `font-cmap.js` read the cmap of each installed candidate (read-only):
- **Microsoft JhengHei:** every face (Regular, Light, Bold, and the UI faces) maps all 124 code points.
- **SimSun, Microsoft YaHei, Yu Gothic and MS Gothic** also map them. They are Simplified or Japanese designs, and are not listed in the stack.
- **Malgun Gothic** lacks 為 and 舉.
- **MingLiU-ExtB, Sans Serif Collection and SimSun-ExtG** map none.

**In Chrome.** CDP reports every one of the 169 characters drawn in Microsoft JhengHei (PostScript `MicrosoftJhengHeiRegular`; Chrome lists it under its localized name 微軟正黑體). No other font is used.
- A comparison sheet of 16 characters is in `screenshots/CONTROL-glyph-forms-dsf3.png`. It sets the specimen's own stack beside JhengHei, YaHei, SimSun, Yu Gothic and Malgun Gothic.
- The specimen's row is pixel-identical to the JhengHei row. The sheet is evidence for review, not an expert typographic judgement.
- **CONTROL:** without the stack, Chrome on this machine also chooses JhengHei for `lzh-Hant`, both from the reading stack and from a bare generic `serif`.

**The serif criterion is not met. This is an unresolved limitation.**
- **The gap:** JhengHei is a sans-serif, and RDR-14 asks for a serif reading face.
- **Why no serif is used:** no Traditional Chinese serif is installed (§8). SimSun is a Song face designed for Simplified Chinese, so it is not used.
- **Remedy (a later, reviewed task):** a verified, self-hosted OFL Noto Serif TC (§8, decision point). Its size and delivery need review.
- **This task:** no font was downloaded.

**Verification and limits:** [M05_PROGRESS §2.18](../../M05_PROGRESS.md), and `data/verification/20261027-001/task-018/` (local, not committed).

## 12. Self-hosted serif font (task 019, accepted)

**Accepted** with explicit size and platform limits (review in the history at the top). The 24.5 MB on-demand font is accepted for this isolated local prototype; cross-browser and cross-platform rendering and any later packaging optimization remain limitations.

**Why:** RDR-14 asks for a serif reading face. Task 018 drew the specimen in Microsoft JhengHei, a sans-serif and the only Traditional Chinese font installed on the checked machine (§11).

**The font:** Noto Serif CJK TC 2.003 Regular, the official language-specific (Taiwan) build of Noto Serif CJK, under the SIL OFL 1.1. The release, the archive, the hashes and the licence comparison are in the [font register](../../fonts/README.md#noto-serif-cjk-tc-2003-regular).
- **Coverage:** it maps all 125 code points the page shows: the heading, the 124 distinct characters of the text, and 爲 U+7232 in the forms note (§9 item 4). The Noto Serif TC and Noto Serif HK subset builds of the same release lack 爲.
- **Forms:** its default glyphs follow Taiwan's standard forms. In Chrome the `lzh-Hant` text gets exactly those: pixel-identical to the same font under `zh-Hant-TW`, and different from `zh-Hans`, `ja` and `ko`. These are the font's shapes, not the printed page's. §9 item 4 is about characters, not glyph shapes.
- **Delivery:** 24,541,904 bytes, served precompressed (16.7 MB with brotli), fetched only when `lang="lzh…"` text is displayed.

**What changed on the page:** only the font and its note.
- **Unchanged:** the text, its extraction, the characters of the forms note, the source and licence details, and the download.
- **The note now gives:**
  - the font, its version and its build, and the OFL;
  - its size;
  - that the shapes are the font's Taiwan forms;
  - that it was checked in Chrome on Windows only, and what happens if it cannot be loaded;
  - the copyright notice from the font file, with a link to `LICENSE.txt`.

**Verification and limits:** [M05_PROGRESS §2.19](../../M05_PROGRESS.md), and `data/verification/20261027-001/task-019/` (local, not committed).
- **Checked:** in Chrome on Windows 11 only.
- **Not shown:** bundling the font does not prove rendering in other browsers or systems.
