# Christianity Witnesses — Ancient Gospel Textual Witnesses (M02, Prompt 02B)

**Research date:** 2026-10-22 · **Status:** research findings for owner review. These are **not approved decisions**.
Related: [CHRISTIAN_SOURCES.md](CHRISTIAN_SOURCES.md) (source IDs S-xx, legend V / VA / RS) · [CHRISTIAN_VARIANTS.md](CHRISTIAN_VARIANTS.md) · [DOMAIN_GLOSSARY §3.12](../history/DOMAIN_GLOSSARY.md)

## 1. Method and caveats

- **Dates, holdings and contents** of New Testament witnesses come from the INTF catalogue (*Kurzgefasste Liste*), retrieved live through the NTVMR metadata API: `https://ntvmr.uni-muenster.de/community/vmr/api/metadata/manuscript/get/?docID={id}&format=json&detail=3` (S-02). Dates are the INTF's century labels with their `early`–`late` year ranges.
- **Dates are estimates.** Paleographic dating of early papyri in particular is debated in the scholarship. The platform must show ranges and must not present one date as settled (INT-07, D-065).
- **Transcription availability** was verified by retrieving actual transcriptions for the passages listed. "✓ passage" means the passage was retrieved and analyzed. It does not mean the whole manuscript is transcribed.
- **A transcription is an interpretation of the physical witness** (TXH-01). Supplied (restored) text is editorial. P52 and P45 contain much `<supplied>` text (V).
- **Images** are external verification links only (D-066). Non-canonical manuscript data comes from NASSCAL (S-17) and Coptic SCRIPTORIUM (S-13).

## 2. Greek witnesses of the canonical Gospels

| Witness | INTF docID | INTF date (range) | Holding institution and shelfmark (INTF) | Gospel content (INTF overview / listing) | NTVMR transcription (S-01, CC BY 4.0) | CNTR file (S-03, CC BY-SA 4.0) | External images |
|---|---|---|---|---|---|---|---|
| **P52** | 10052 | II (M), 125–175 | Manchester, John Rylands Library, Gr. P. 457 (1 leaf, fragment) | John 18:31–33, 37–38 | ✓ John 18:31–33 (largely *supplied* text) | `P52.txt` (1 KB) | Via NTVMR workspace |
| **P45** | 10045 | III, 200–299 | Dublin, Chester Beatty Library, CBL BP I (28 leaves); Vienna, ÖNB, Pap. G. 31974 (2 leaves) | Portions of Matthew, **Mark (chs. 4–12)**, Luke, John (chs. 4, 5, 10, 11), Acts | ✓ Mark 6:16–17; **no data for Mark 16** | `P45.txt` | Via NTVMR workspace |
| **P66** | 10066 | III (A), 200–225 | Cologny, Bibliotheca Bodmeriana, P. Bodmer II; Dublin, CBL BP XIX; Köln, Inst. f. Altertumskunde, Inv. 4274/4298 | John | ✓ John 7–8, John 7:52–8:12 | `P66.txt` | [NTVMR workspace](https://ntvmr.uni-muenster.de/manuscript-workspace?docID=10066) |
| **P75** | 10075 | III (A), 200–225 | Vatican, Biblioteca Apostolica, Pap. Hanna 1 (Mater Verbi) (50 of 64 leaves) | Luke 3:18–4:2+; 4:34–5:10; 5:37–18:18+; 22:4–24:53; John 1:1–11:45, 48–57; 12:3–13:10; 14:8–15:10 | ✓ John 7:52–8:12 | `P75.txt` | [DigiVatLib](https://digi.vatlib.it/view/MSS_Pap.Hanna.1(Mater.Verbi)) |
| **01 (ℵ, Sinaiticus)** | 20001 | IV, 300–399 | London, British Library, Add. 43725 (INTF lists 148 leaves for this shelf instance; other parts of the codex are held elsewhere) | eapr (complete NT) | ✓ John 7:52–8:12; Mark 16 (full page 228r) | `01.txt` | [Codex Sinaiticus viewer](https://www.codexsinaiticus.org/en/manuscript.aspx); also the full XML (S-04, NC-SA) |
| **02 (A, Alexandrinus)** | 20002 | V, 400–499 | London, British Library, Royal 1 D.VIII (144 leaves) | eapr † (defective) | ✓ John 6:50; 8:52–53; 9:1; Mark 16; **no text John 6:51–8:51** | `02.txt` | Not checked |
| **03 (B, Vaticanus)** | 20003 | IV, 300–399 | Vatican, Vat. gr. 1209, pp. 1235–1518 (142 leaves) | eap † | ✓ John 7:52–8:12; Mark 16 (full page 1303) | `03.txt` | [DigiVatLib Vat.gr.1209](https://digi.vatlib.it/view/MSS_Vat.gr.1209) |
| **04 (C, Ephraemi Rescriptus)** | 20004 | V, 400–499 | Paris, Bibliothèque nationale, Gr. 9 (145 leaves) | eapr † | ✓ John 7:1–3, 8:34–35, 9:1; Mark 16; **no text John 7:52–8:12** | `04.txt` | Not checked |
| **05 (D, Bezae)** | 20005 | V, 400–499 | Cambridge University Library, Nn. 2.41 (415 leaves) | ea † (Gospels, Acts) | ✓ John 7:52–8:12 (Greek pages); Mark 16 | `05.txt` | Not checked |
| **032 (W, Freer Gospels)** | 20032 | V, 400–499 | Washington D.C., Freer Gallery of Art, F1906.274 (187 leaves) | e † | ✓ Mark 16; **John: no published transcription** (control John 9:1) | `032.txt` (John not inspected) | Not checked |
| **019 (L, Regius)** | 20019 | VIII, 700–799 | Paris, Bibliothèque nationale, Gr. 62 (257 leaves) | e † | ✓ Mark 16; **John: no published transcription** | — (not in CNTR class 1) | Not checked |
| **044 (Ψ)** | 20044 | IX/X, 800–999 | Athos, Great Lavra Monastery, B' 52 (261 leaves) | eap † | ✓ Mark 16 | — | Not checked |

Abbreviations in the INTF content overview: e = Gospels, a = Acts and Catholic Epistles, p = Pauline Epistles, r = Revelation, † = defective (lacunae).

### Notes and limitations
- **P52** is the earliest-dated New Testament witness in the INTF catalogue. Its transcription is largely editorially supplied, so only its *visible* letters are evidence for readings.
- **P66 and P75** are the key early witnesses for John. In both, John 7:53–8:11 is coded "absent" in two independent transcriptions (S-01, S-03), with the surrounding text preserved (see CHRISTIAN_VARIANTS).
- **Alexandrinus (02) and Ephraemi (04)** have no transcribed text in John 7:52–8:12. The INTF data shows where their text stops and resumes. That leaves are physically lost there is established codicology, reported in the literature. What the lost leaves contained is **not observable**.
- **W (032) and L (019):** no published NTVMR transcription of John exists (2026-10-22). IGNTP's John transcriptions (S-05) would cover them but are currently inaccessible.
- **Bezae (05)** is a Greek–Latin bilingual manuscript (general scholarly knowledge). Only Greek pages were retrieved; its Latin side was not evaluated.
- **Ephraemi (04)** is a palimpsest (general scholarly knowledge). Its many illegible readings appear as `<gap reason="illegible">` in the data.

## 3. Ancient non-Greek witnesses (versions)

Ancient versions are **both translations and textual witnesses** (glossary §3.2). They need language-specific modeling.

| Version | Machine-readable source found | Status | Notes |
|---|---|---|---|
| **Latin**: Vetus Latina and Vulgate manuscripts | IGNTP Latin John transcriptions (1.6 MB zip, listed in the archived download page) | **UNV** (server down; zip not archived) | License per IGNTP statement CC BY 4.0 (VA), to be checked per file |
| **Latin**: Vulgate edition | eBible `latVUC`: Clementine Vulgate 1598 (public domain) | **VD** | An *edition*, not a manuscript witness |
| **Coptic**: Sahidic NT | eBible `copshc` Sahidica (J. Warren Wells) | VD | Special license (free electronic editions with credit). A modern *edition* |
| **Coptic**: Bohairic NT | eBible `copbhc` (public domain) | VD | Edition |
| **Coptic**: John manuscripts | IGNTP Coptic John transcriptions (94 KB zip, archived listing) | **UNV** | — |
| **Syriac**: Old Syriac (Sinaitic, Curetonian), Peshitta | None found (eBible has only a modern Neo-Aramaic NT) | **UNV** | Needs a dedicated search |
| Gothic, Armenian, Georgian, Ethiopic | Not researched in this pass | — | — |

## 4. Witnesses of non-canonical Gospels

Catalogue data comes from NASSCAL pages fetched on 2026-10-22 (V), unless marked RS.

| Gospel | Witness | Date (catalogue) | Holding / shelfmark | Language | Coverage | Machine-readable text |
|---|---|---|---|---|---|---|
| **Thomas** | Nag Hammadi Codex II (NHAM.02) | 4th century | Cairo, Coptic Museum, Inv. 10544 | Coptic (Sahidic, with Lycopolitan features) | pp. 32–51: complete text (prologue + 114 sayings) | **VD:** Coptic SCRIPTORIUM TEI, CC BY 4.0 (S-13) |
| Thomas | P.Oxy. IV 654 | ca. 200–250 | London, British Library, Pap. 1531 | Greek | Opening lines through saying 7 (on the verso of a land survey) | **META** only; no machine-readable text verified (S-18) |
| Thomas | P.Oxy. I 1, P.Oxy. IV 655 | — (not verified in this pass) | — | Greek | Fragments | Not verified |
| **Peter** | Akhmim codex | 6th/7th century | Alexandria, Bibliotheca Alexandrina, BAAM 0522 (formerly Cairo, P. Cair. 10759), pp. 2–10 | Greek | Passion and resurrection narrative fragment; no title; breaks off | **META**; public-domain 19th-century editions exist as scans (RS: the Swete 1893 OCR has a high error rate) |
| Peter | P.Oxy. 2949, P.Oxy. 4009 | — | — | Greek | Discussed in the literature as **possible** witnesses | META (NASSCAL); identification debated |
| **Mary** | Papyrus Berolinensis 8502 (BG 8502) | 5th century (manuscript page; NASSCAL's e-Clavis wording: 4th/5th) | Berlin, Ägyptisches Museum und Papyrussammlung, P. 8502 | Coptic | pp. 7–10, 15–19 (pp. 1–6, 11–14 missing) | **META**; no open machine-readable text verified |
| Mary | P.Ryl. 463 | 3rd century | Manchester, John Rylands Library, Gr. III 463 | Greek | One leaf | META |
| Mary | P.Oxy. L 3525 | 3rd century (RS) | Oxford, Sackler Library (RS) | Greek | Fragment | META (RS) |
| **Judas** | Codex Tchacos (3rd tractate) | 4th century | Basel, Maecenas Foundation for Ancient Art | Coptic (Sahidic) | pp. 33–58, badly damaged in places | **META**; no openly licensed text verified |

**Translations:** public-domain English translations of all four (Mattison, S-14) are available as HTML. No Ukrainian or Russian translations with a verified license were found.

## 5. What can be compared in practice (summary)

- **Greek canonical witnesses, verse by verse, under open licenses:** P66, P75, 01, 03, 05 (John 7:52–8:12), and 01, 02, 03, 04, 05, 019, 032, 044 (Mark 16:6–20), via NTVMR (CC BY 4.0). Cross-check P45, P52, P66, P75, 01–05 and 032 via CNTR (CC BY-SA 4.0).
- **Editions against witnesses:** SBLGNT (CC BY 4.0) and RP2018 (public domain) can be aligned verse by verse with the witnesses through the reference mapping (CHRISTIAN_SOURCES §6).
- **Non-canonical:** the Gospel of Thomas, Coptic text (CC BY 4.0) against an English public-domain translation, aligned by saying. Greek fragments are not yet available as data.
- **Not yet comparable:**
  - W and L in John, and the Latin and Coptic manuscripts of John (IGNTP inaccessible);
  - Syriac witnesses;
  - Greek fragments of Thomas, Mary and Peter;
  - Coptic Mary and Judas.

## 6. Sources (accessed 2026-10-22)

- NTVMR metadata API (S-02): `…/metadata/manuscript/get/?docID={10045|10052|10066|10075|20001|20002|20003|20004|20005|20019|20032|20044}&format=json&detail=3`
- NTVMR transcript API (S-01): request URLs are given in CHRISTIAN_VARIANTS §2–§3.
- CNTR repository tree (S-03): <https://github.com/Center-for-New-Testament-Restoration/transcriptions>
- NASSCAL:
  - [Cairo, Coptic Museum, Inv. 10544 (NHC II)](https://www.nasscal.com/manuscripta-apocryphorum/cairo-coptic-museum-inv-10544-nag-hammadi-codex-ii/)
  - [London, BL, Pap. 1531 (P.Oxy. IV 654)](https://www.nasscal.com/manuscripta-apocryphorum/london-british-library-pap-1531-p-oxy-iv-654/)
  - [Gospel of Thomas](https://www.nasscal.com/e-clavis-christian-apocrypha/gospel-of-thomas/)
  - [Gospel of Peter](https://www.nasscal.com/e-clavis-christian-apocrypha/gospel-of-peter/)
  - [Berlin P. 8502](https://www.nasscal.com/manuscripta-apocryphorum/berlin-agyptisches-museum-and-papyrussammlung-staatliche-museen-p-8502/)
  - [P.Ryl. 463](https://www.nasscal.com/manuscripta-apocryphorum/manchester-john-rylands-library-gr-iii-463-p-ryl-463/)
  - [Gospel of Judas](https://www.nasscal.com/e-clavis-christian-apocrypha/gospel-of-judas/)
  - [P.Oxy. L 3525 (RS)](https://www.nasscal.com/manuscripta-apocryphorum/oxford-sackler-library-papyrology-rooms-23-3b-12-e1-p-oxy-l-3525/)
- Coptic SCRIPTORIUM Thomas (S-13); gospels.net (S-14); eBible (S-12); IGNTP archived pages (S-05).
