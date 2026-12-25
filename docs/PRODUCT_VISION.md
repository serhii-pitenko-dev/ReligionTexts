# Product Vision — Religious Texts

**Status:** v1.2 (scope updated in Prompt 02A) · **Last updated:** 2026-10-22
Related: [REQUIREMENTS](REQUIREMENTS.md) · [DECISIONS](DECISIONS.md) · [ROADMAP](history/ROADMAP.md)

---

## 1. Mission

Make the religious literature of humanity accessible for **careful, evidence-based, comparative study**. That means preserving authentic texts with their provenance, and using AI to reveal connections between them without presenting AI conjecture as fact.

Religious Texts is an **evidence-first, academically grounded** research platform. It lets users investigate religious texts on their own: the texts' historical witnesses, translations, differences and development. **The application provides evidence. Users form their own conclusions** (D-058).

## 2. Purpose

Religious Texts brings together, in one research environment:

- **reliable access** to religious source texts, in original languages where available and in multiple translations;
- the **historical context** of those texts: authorship claims, dating hypotheses, manuscripts, editions and translations, with their uncertainty;
- **textual history** (D-063): how a text is attested in surviving manuscript witnesses, transcriptions, textual traditions and editions, including where witnesses agree, differ or fall silent;
- **translation analysis** (D-064): comparing original-language texts with published translations;
- **AI-assisted comparison** of passages within and across traditions and languages;
- **evidence-based answers** to research questions, grounded in specific passages.

It is a non-commercial, personal research project at first. It is designed carefully enough to grow into a broader research tool.

## 3. Target audiences

| Persona | Description | Key needs |
|---|---|---|
| **Independent researcher** (primary; includes the project owner) | Studies religious ideas across traditions out of personal or intellectual interest | Navigation across traditions, comparison, related passages, research questions |
| **Academic scholar / student** | Historian, philologist or student of religious studies | Precise references, editions, original languages, provenance, transparent dating, honest uncertainty |
| **General reader** | Curious non-specialist reading in English, Ukrainian or Russian | Clear navigation, localized interface, understandable explanations, neutral presentation |
| **Curator / operator** | Owner or a future maintainer who imports and manages sources | Import pipeline, licensing records, validation reports, job status |

Personas are referenced in [USER_JOURNEYS.md](USER_JOURNEYS.md).

## 4. Three equal product pillars

All three pillars are **equally important** (D-002). Their implementation is incremental. The design of earlier phases must already serve later pillars. In particular, the data model, provenance and passage identifiers must support the AI Research Assistant from Phase 1.

### 4.1 Digital Library
A structured library of canonical and non-canonical works, original-language editions, manuscript witnesses and translations. It includes authorship, dating, licensing and provenance metadata, flexible textual hierarchies, stable passage identifiers, and lexical and morphological data where reliable sources exist.

**Textual History is a core capability** (D-063). Users can eventually compare ancient witnesses, fragmentary transcriptions, editions and translations of the same passage. They see where a passage is present, absent, damaged or not covered, and nothing is read into those gaps. Machine-readable transcriptions come first. There is no manuscript image viewer in Phases 1–3 (D-066).

### 4.2 Comparative AI Analysis
Discovery and classification of relationships between passages: semantic similarity, textual parallels, quotations, possible borrowings, shared concepts, potential contradictions and possible historical influence. The analysis works across works, traditions and languages. A **similarity score is not proof** of equivalence, contradiction or influence. An AI-generated relationship is a hypothesis with recorded evidence, never an established historical fact.

**Comparing original-language texts with published translations is central** (D-064). Differences are described with evidence: base text, word meanings, alignment. Translations are never given arbitrary numerical accuracy rankings.

### 4.3 AI Research Assistant
Answers to complex questions with citations to specific passages. Each answer separates five things: (1) primary source statements, (2) traditional religious interpretations, (3) academic or historical interpretations, (4) AI-generated analysis, and (5) unsupported or uncertain hypotheses. It acknowledges insufficient evidence instead of fabricating an answer. It never declares which religion is true and never tells users what to believe (D-058).

## 5. Research philosophy

| Principle | Meaning in practice |
|---|---|
| **Evidence first** | The application provides evidence, and users form their own conclusions. AI never declares which religion is true, never tells users what to believe, and never presents unsupported theological or historical conclusions as facts. Primary evidence, scholarly hypotheses, traditional interpretations and AI explanations are always kept apart (D-058). |
| **Careful textual history** | A missing passage does not mean it was removed. The status is shown precisely: *present*, *absent where the text survives*, *physically missing or damaged*, *outside the manuscript's coverage* or *insufficient evidence*. Older witnesses are not assumed to preserve original readings, and transmission is not assumed to be linear (D-063). |
| **Religious neutrality** | No promotion of any religion or interpretation. Traditions get equal visual and structural treatment. Conflicting interpretations are shown explicitly, never resolved silently. No devotional framing. |
| **Historical accuracy** | Composition or textual-formation, redaction, surviving-witness, edition and translation dates are kept apart (D-065). Traditional and scholarly attributions are kept apart. Dates can be approximate, disputed or ranges, and are never shown as more certain than they are. |
| **Verifiable evidence** | Every text has traceable provenance. Every AI finding names the passages it is based on. Nothing is fabricated: no quotations, manuscripts, sources, translations or relationships. |
| **Reproducibility** | AI results record their source passages and versions, the model and its version, the configuration, the prompt or method version, and the processing date. |
| **Respect for rights** | Non-commercial status does not grant redistribution rights. Licensing is recorded and evaluated before ingestion. "All translations" is a long-term goal, limited by what is legally and technically possible. |

## 6. Product boundaries

**Religious Texts is:**
- a research and reading environment for religious texts and their history;
- a tool that surfaces evidence and relationships, with honest uncertainty;
- multilingual in its interface (en/uk/ru) and in its content (any language for which legal texts exist).

**Religious Texts is not:**
- a devotional, missionary or apologetic application, or an arbiter of theological truth or of which religion is true (D-058);
- a ranking service for translations: there are no numerical accuracy scores (D-064);
- a manuscript image archive: there is no image viewer in Phases 1–3. External archive links support verification (D-066);
- a replacement for critical editions or peer-reviewed scholarship (it points to them; it does not imitate them);
- a machine-translation service. AI translations, when they exist at all, are labeled and never presented as published translations;
- a social network or commercial product;
- a host for copyrighted material without permission.

## 7. Long-term vision

- A broad, multilingual corpus. **Christianity and Buddhism first** (Phase 1, D-059). Then **Judaism** (Torah/Tanakh, Christian Old Testament traditions, Qumran manuscripts, Jewish–Christian biblical comparisons) and **Hinduism** (Phase 2, D-061). Further religious and philosophical traditions can be added without substantial redesign.
- Rich textual scholarship: manuscript witnesses and transcriptions, editions, variant readings, aligned translations, alternative word meanings, lexical and morphological layers for original languages.
- A future **attestation timeline** for any passage or textual variant. It shows when and where the passage is attested, and never invents a date of insertion or deletion (D-065).
- A persistent, versioned network of passage relationships, eventually explorable as graphs, timelines and concept maps.
- A Research Workspace for parallel reading, notes and saved research.
- A trustworthy AI Research Assistant whose every statement can be traced to evidence and whose uncertainty is explicit.

## 8. High-level success criteria

| Phase | Success looks like |
|---|---|
| **Phase 1** | Authentic texts within the approved Phase 1 scope (D-059) are imported through automated adapters with full provenance and licensing records, covering at least three different structural patterns:<br>• **Christianity:** canonical and available non-canonical Gospels, with manuscript witness transcriptions, editions and published translations.<br>• **Buddhism:** foundational Pali discourses with their Chinese Āgama parallels and relevant Sanskrit and Gāndhārī witnesses, with selected Mahāyāna sūtras added incrementally.<br>Users can browse the two traditions, works and timelines, read with server-side pagination, select passages, switch translations, and view original-language text, witness transcriptions with attestation status, and source-attested parallels where available. Search by reference and by text works. Similar passages and AI explanations are produced locally, labeled and traceable. The whole UI works in English, Ukrainian and Russian, and all ten localization acceptance criteria pass (REQUIREMENTS L10N-14). Light and dark themes work. |
| **Phase 2** | Judaism (Torah/Tanakh), Christian Old Testament traditions, Qumran manuscripts, comparisons of Jewish and Christian biblical texts, and Hinduism are added without redesigning the domain model (D-061). Authentication, authorization and personal accounts exist, with optional preference sync. Automated UI tests cover the main journeys. |
| **Phase 3** | Thematic and cross-religious analysis works. The AI Research Assistant answers the example research questions with verifiable citations, explicit evidence categories and honest acknowledgment of insufficient evidence. |
| **Always** | No fabricated content has been found in the corpus or the UI. Every displayed text and every AI finding can be traced to its origin. |
