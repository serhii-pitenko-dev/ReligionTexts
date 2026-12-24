# Terminology — ReligionTexts (en / uk / ru)

**Status: provisional. No term in this register is approved.** · **Created:** 2026-11-06, in the documentation migration (Bridge run 20261106-002, step 1; updated in step 2) · Related: [UI_UX_GUIDELINES §17](UI_UX_GUIDELINES.md#17-english-ukrainian-and-russian-ui-localization) · [Domain glossary](DOMAIN_GLOSSARY.md) · [M05 terminology review](M05_TERMINOLOGY_REVIEW.md) · [Documentation map](README.md)

This is the working register of the interface's terms in English, Ukrainian and Russian. For each term it gives the English label, the proposed Ukrainian and Russian forms, the form the UI applies, and the open questions.

- **Nothing here is approved.**
  - No owner, native-speaker or specialist review has taken place, and the [review record](#6-review-record) has no entry.
  - The review is due before M09 sign-off ([OQ-39](OPEN_QUESTIONS.md#oq-39--review-of-provisional-ukru-textual-criticism-terminology)); OQ-39 recommends the owner plus a specialist. UI_UX §17 says the owner reviews the term table, §1 below, before M09 ([L10N-15](REQUIREMENTS.md#l10n-15--terminology-consistency)).
  - Proposed Ukrainian and Russian textual-criticism terms stay reviewable and are never presented as final (D-075).
- **Where the neighbouring information lives:**
  - **What a concept means:** the [domain glossary](DOMAIN_GLOSSARY.md). It defines the English concepts only and has no uk or ru forms.
  - **Localization mechanics and the historical-date patterns:** [UI_UX_GUIDELINES §17](UI_UX_GUIDELINES.md#17-english-ukrainian-and-russian-ui-localization). They are not repeated here.
  - **The dated audit:** [M05_TERMINOLOGY_REVIEW](M05_TERMINOLOGY_REVIEW.md) (run 20261027-001, task 049, updated in task 050, 2026-11-01). Its per-term consistency counts and its evidence references are a snapshot of that build and stay there.
- **Scope:** UI terms only. Bibliographic metadata, source text and religious-text translations are separate (L10N-08) and are not listed. The scope therefore excludes:
  - work and version titles from the API;
  - HGV's German phrases;
  - licence names;
  - the names of people and projects.
- **Local IDs.** T1–T10 are the terminology questions of the M05 review, §5, with their numbers kept. Cited outside this file, they are written "M05 terminology T3". That keeps them apart from the tensions T-01–T-27 in [OPEN_QUESTIONS §4](OPEN_QUESTIONS.md#4-tensions-found-in-the-brief-and-how-the-documents-resolve-them) and from findings T1 and T2 of [M05_PROGRESS §2.41](M05_PROGRESS.md#241-short-passages-and-note-markers-run-20261027-001-task-045).

> **Migration note (2026-11-06).** Step 1 of the migration copied these strings without changing either source. Step 2 replaced the term table in UI_UX §17 with a link to this file and added a navigation banner to the M05 review. The term table is now kept only in §1 here; the review keeps its dated snapshot of the terms.

## How to read the tables

- **Proposed:** a form in the [R] term table that UI_UX §17 held until 2026-11-06 and that is now §1 below, or a provisional addition recorded by an M05 task (§2). A proposal, not an approval.
- **In the UI:** the form in the resources (`frontend/ReligionTexts.Web/Resources/*.resx`) as the M05 review recorded it: compiled in task 049 and updated for the changes applied in task 050 (2026-11-01). "same" means the UI uses the proposed forms. This register did not re-read the resources.
- **Applied consistency choice:** T1 and T2. The review of task 049 delegated them, and task 050 applied them. They are implementer choices, not an owner, native-speaker or specialist approval, and the review may still change them.
- **Open:** T3–T10. Applying a choice for any of them is a later, small resource change.
- **Section references in copied text:** "§17" is UI_UX_GUIDELINES §17, and "§10.1" in T2 is UI_UX_GUIDELINES §10.1.

## 1. Core terms (UI_UX_GUIDELINES §17 [R])

Proposed in the [R] term table of UI_UX §17, which moved here unchanged on 2026-11-06; the "In the UI" column is from the M05 review §1.

| English | Українська (proposed) | Русский (proposed) | In the UI | Notes |
|---|---|---|---|---|
| Religious tradition | Релігійна традиція | Религиозная традиция | same |  |
| Work | Твір | Произведение | same |  |
| Text version | Версія тексту | Версия текста | Версія / Версия, Версія тексту |  |
| Edition / Critical edition | Видання / Критичне видання | Издание / Критическое издание | Видання / Издание | *Critical edition* is not used yet |
| Manuscript | Рукопис | Рукопись | same |  |
| Translation | Переклад | Перевод | same |  |
| Original text / Original language | Оригінальний текст / Мова оригіналу | Оригинальный текст / Язык оригинала | **Текст оригіналу / Текст оригинала** (section title); текст мовою оригіналу / текст на языке оригинала | Three forms in use; see [T3](#t3) |
| Passage | Уривок | Отрывок | same |  |
| Reference (citation) | Посилання | Ссылка | **Місце в тексті / Место в тексте** for the passage's locus | Two senses; see [T4](#t4) |
| Canon / Canonical / Apocryphal | Канон / Канонічний / Апокрифічний | Канон / Канонический / Апокрифический | not used |  |
| Traditional / Scholarly attribution | Традиційна / Наукова атрибуція | Традиционная / Научная атрибуция | not used as a UI term | The one en value is the editorial-title note |
| Composition date | Дата створення | Дата создания | not used | The timeline demonstration states that its date is **not** a composition date |
| Timeline | Хронологія | Хронология | same; the one **часова шкала / временная шкала** became *хронологія / хронология* in task 050 | Applied consistency choice [T2](#t2) (task 050) |
| Disputed | Дискусійне | Дискуссионное | not used |  |
| Similar passages | Подібні уривки | Похожие отрывки | not used as a UI title: M11 shows the candidates as **Пропозиції моделі (ШІ) / Предложения модели (ИИ)** (*Model suggestions (AI)*) inside *Parallels* ([D-123](DECISIONS.md#d-123)) | M11 (Bridge run 20261208-001, not yet accepted) |
| AI analysis / AI-generated | ШІ-аналіз / Згенеровано ШІ | ИИ-анализ / Сгенерировано ИИ | ШІ-аналіз / ИИ-анализ, only as the name of a rights use; **Згенеровано ШІ · схожість тексту / Сгенерировано ИИ · сходство текста** on the M11 AI container, and the chip **ШІ · схожість / ИИ · сходство** with the score (task 001); since task 003 the chip is **Пропозиція ШІ / Предложение ИИ** (*AI suggestion*), without a score | M11 model suggestions (Bridge run 20261208-001, not yet accepted) |
| Similar meaning | Схожий зміст | Похожий смысл | same, as the title of the first M11 group in each model tab: passages that express the same idea; shared wording alone is not enough | M11 task 003 (Bridge run 20261208-001, not yet accepted), the owner's request in [ROADMAP M11](ROADMAP.md#m11--local-embeddings-and-similar-passages--p1) |
| Opposite meaning | Протилежний зміст | Противоположный смысл | same, as the title of the second M11 group: a directly opposing claim about the same subject. Always an AI suggestion with the caveat *not a finding that the texts contradict each other*; *Potential contradiction* (CAI-13) stays the term for a classified relation type (M12) | M11 task 003 (Bridge run 20261208-001, not yet accepted) |
| No credible match / opposite | Достовірних збігів / протилежностей немає | Достоверных совпадений / противоположностей нет | same, as the state of an analyzed group with no passage that passed its checks; kept distinct from *Not yet analyzed* and *Not available in this copy* | M11 task 003 (Bridge run 20261208-001, not yet accepted) |
| Not yet analyzed | Ще не проаналізовано | Ещё не проанализировано | same, in the Parallels status line, and as a sentence (*This passage has not been analyzed yet …*); kept distinct from the empty result (*The model analyzed this passage but found no candidates …*) | M11 (Bridge run 20261208-001, not yet accepted); M12 |
| Interface language | Мова інтерфейсу | Язык интерфейса | same |  |
| Preferred language of texts | Бажана мова текстів | Предпочитаемый язык текстов | same |  |
| Same as interface language | Як мова інтерфейсу | Как язык интерфейса | same, with the language in brackets |  |
| About this text | Про цей текст | Об этом тексте | same |  |
| Search / Settings | Пошук / Налаштування | Поиск / Настройки | Налаштування / Настройки | No search UI (M10). *2026-11-26:* the M10 first increment (Bridge run 20261126-002, task 001, not accepted) names its page and navigation entry *Search / Пошук / Поиск* |
| Light theme / Dark theme | Світла тема / Темна тема | Светлая тема / Тёмная тема | same; *Use system setting*: Використовувати налаштування системи / Использовать настройку системы |  |
| Textual history | Історія тексту | История текста | not used |  |
| Witness (textual witness) / Witnesses | Свідок тексту / Свідки тексту | Свидетель текста / Свидетели текста | same | The review lists the English as *Witness / Witnesses*. The research panel's section is titled *Textual witnesses* in English since M09 stage 1 (owner's wording, [ROADMAP M09](ROADMAP.md#m09--initial-multilingual-library-ui-first-ui-release-on-real-data--p1) item 4); uk/ru already read so |
| Transcription | Транскрипція | Транскрипция | same |  |
| Textual variant | Різночитання | Разночтение | not used |  |
| Lacuna | Лакуна | Лакуна | same |  |
| Parallels | Паралелі | Параллели | same |  |
| Editorial | Редакційний текст | Редакционный текст | Редакційна чернетка / Редакционный черновик; Редакційна назва / Редакционное название |  |
| Present in surviving text | Наявне у збереженому тексті | Присутствует в сохранившемся тексте | same |  |
| Absent where corresponding text survives | Відсутнє (відповідний текст зберігся) | Отсутствует (соответствующий текст сохранился) | named only in the list of statuses not shown |  |
| Physically missing or damaged | Фізично втрачено або пошкоджено | Физически утрачено или повреждено | same |  |
| Outside manuscript coverage | Не охоплено рукописом | Не охвачено рукописью | named only as not shown |  |
| Insufficient evidence | Недостатньо даних | Недостаточно данных | same; the identical wording is also the rights classification *Insufficient evidence* | See [T9](#t9) |

## 2. Provisional terms added by M05 tasks

Recorded per task in [M05_PROGRESS §6.1](M05_PROGRESS.md#61-requirements), row "Outputs: terminology review list", and consolidated in the M05 review §2.

| English | Українська | Русский | Task | Notes |
|---|---|---|---|---|
| aligned / not aligned | зіставлений / не зіставлено | сопоставленный / не сопоставлено | 007 | Not the text-alignment sense (*aligned to the right*) |
| original-language text | текст мовою оригіналу | текст на языке оригинала | 007 | See [T3](#t3) |
| local copy / this copy | локальна копія; ця копія | локальная копия; эта копия | 007 |  |
| historical timeline | історична хронологія | историческая хронология | 009 | After §17 *Хронологія / Хронология* |
| dating data | дані про датування | данные о датировке | 009 |  |
| witness | свідок тексту | свидетель текста | 008 | As §17 |
| attested | засвідчений | засвидетельствованный | 008 | A witness attests text. A cited source attests a parallel, rendered підтверджена / подтверждённая; see [T5](#t5) |
| parallel attested by a cited source | паралель, підтверджена вказаним джерелом | параллель, подтверждённая указанным источником | 008 | See [T5](#t5) |
| lacuna | лакуна | лакуна | 011 | As §17 |
| supplied by the editor | доповнено редактором (доповнений текст) | восполнено издателем (восполненный текст) | 011 | Case forms also in use: доповнене / доповнений редактором, восполненное / восполненный издателем; редактор vs издатель: see [T7](#t7) |
| uncertain reading | непевне прочитання | неуверенное прочтение | 011 |  |
| illegible character | нерозбірливий знак | неразборчивый знак | 011 |  |
| added above the line / addition above the line | додано над рядком / додавання над рядком | добавлено над строкой / добавление над строкой | 011 | It describes a scribal addition visible in the papyrus, as the source encodes it, not a claim about the text's history (D-063) |
| erased / erasure | стерто / стерте | стёрто / стёртое | 011 |  |
| spelling as written | написання як є | написание как есть | 011 |  |
| regularized form; legend *Irregular spelling* | нормалізована форма; нестандартне написання | нормализованная форма; нестандартное написание | 011 |  |
| corrected text / correction | виправлений текст / виправлення | исправленный текст / исправление | 011 |  |
| markers *corr.*, *reg.* | випр., норм. | испр., норм. | 011 |  |
| word divided across lines | перенесення слова | перенос слова | 011 |  |
| account of the same episode | розповідь про той самий епізод | рассказ о том же эпизоде | 025 |  |
| harmony of the Gospels | гармонія Євангелій | гармония Евангелий | 025 |  |
| episode | епізод | эпизод | 025 |  |
| the feeding of the five thousand | нагодування п’яти тисяч | насыщение пяти тысяч | 025 | The episode's name in each language's tradition; for the specialist |
| edition line | рядок видання | строка издания | 027 |  |
| designation | позначення | обозначение | 027 |  |
| not recorded in this source | не зазначено в цьому джерелі | не указано в этом источнике | 027 |  |
| scribal hands | почерки писарів | почерки писцов | 027 |  |
| attestation status | статус засвідчення | статус засвидетельствования | 027 |  |
| witness details | відомості про свідка тексту | сведения о свидетеле текста | 027 |  |
| bounds recorded by HGV | межі, зафіксовані HGV | границы, зафиксированные HGV | 029 |  |
| approximate bounds | приблизні межі | приблизительные границы | 029 |  |
| catalogue dating | каталожне датування | каталожная датировка | 029 |  |
| kind of dating | вид датування | вид датировки | 029 |  |
| date of a surviving witness | датування збереженого свідка тексту | датировка сохранившегося свидетеля текста | 029 |  |
| solid band | суцільна смуга | сплошная полоса | 029 |  |
| tick | поділка | деление | 029 |  |

## 3. Terms in the UI that no earlier list held

Read from the resources by the M05 review (task 049, §3).

| English | Українська | Русский | Notes |
|---|---|---|---|
| Demonstration data | Демонстраційні дані | Демонстрационные данные | The label on every isolated demonstration |
| Editorial draft, not yet reviewed | Редакційна чернетка, ще не перевірена | Редакционный черновик, ещё не проверен | D-051 |
| Editorial title | Редакційна назва | Редакционное название | A work title added for the catalogue |
| Research panel | **Панель дослідження** (inflected: *панелі дослідження*) | **Панель исследования** (inflected: *панели исследования*) | Applied consistency choice [T1](#t1) (task 050). Before it, two introductions said *дослідницька панель / исследовательская панель* |
| Library | Бібліотека | Библиотека |  |
| Chapter / Verse | Розділ / Вірш | Глава / Стих | The reader's division labels |
| Passage key | Ключ уривка | Ключ отрывка |  |
| Not available in this copy | Недоступно в цій копії | Недоступно в этой копии | The research sections' state |
| Translation / Edition (kind of version) | Переклад / Видання | Перевод / Издание |  |
| Version as published | Версія, як її опубліковано | Версия, как она опубликована | *About this text* |
| Source / Distributor / Source file | Джерело / Розповсюджувач / Файл джерела | Источник / Распространитель / Файл источника |  |
| Rights evaluation; evaluated by | Оцінка прав; оцінив: | Оценка прав; оценил: | See [T6](#t6) |
| Authorized / Not authorized in this copy | Дозволено / Не дозволено в цій копії | Разрешено / Не разрешено в этой копии |  |
| Translation basis | Основа перекладу | Основа перевода |  |
| Version anchor; commit, release, package date | Прив’язка версії; коміт, реліз, дата пакета | Привязка версии; коммит, релиз, дата пакета | *Last-Modified* stays the HTTP header's name |
| Content digest (SHA-256) | Дайджест вмісту | Дайджест содержимого |  |
| Rights uses (nine decisions, D-094) | Локальне зберігання, Приватне читання, Публічний показ, Поширення, Індексування для пошуку, Векторні представлення, ШІ-аналіз, Навчання моделей, Комерційне використання | Локальное хранение, Частное чтение, Публичный показ, Распространение, Индексирование для поиска, Векторные представления, ИИ-анализ, Обучение моделей, Коммерческое использование | Names of rights decisions, not features |
| Rights classifications | Перевірено: придатне; Придатне за умов; Потребує з’ясування; Виключено; Непридатне; Недостатньо даних | Проверено: пригодно; Пригодно при условиях; Требует уточнения; Исключено; Непригодно; Недостаточно данных | See [T9](#t9) |

**Added by M07-B and M07-C** (Bridge run 20261112-001, 2026-11-13; implemented and verified in isolation, not deployed; *later on 2026-11-13* deployed to the local stack, run 20261113-002). Provisional like every term here, and not reviewed.

| English | Українська | Русский | Notes |
|---|---|---|---|
| Collections; collection | **Збірки**; збірка | **Собрания**; собрание | Navigation entry, page titles and the child-collection label (`ShellText`, `CollectionText`). A project's organisation of works, not a source or canon term |
| Partial selection | Часткова добірка | Частичная подборка | A collection that lists only the works available in this library |
| Contents (of a collection) | Склад | Состав | The members heading |
| Also in the collections nested here; Listed in: | Також у вкладених збірках; Входить до: | Также во вложенных собраниях; Входит в: | Works reached through nested collections |
| Book / Chapter / Verse (levels of the `nt-verse` reference scheme) | Книга / Розділ / Вірш | Книга / Глава / Стих | Catalogue data in `Curation/Library/reference-schemes.json`, not UI resources; chapter and verse match the reader's division labels above. No page shows them yet |

**Added by M09 stages 3 and 4** (Bridge run 20261124-002, task 004, 2026-11-25; implemented and verified in isolation, not accepted, not deployed). Provisional like every term here, and not reviewed. Earlier terms reused as they were: *Lacuna*, *supplied by the editor* ([T7](#t7)), *witness details*, *catalogue dating*, *kind of dating*, and the attestation state names of §1.

| English | Українська | Русский | Notes |
|---|---|---|---|
| Link | Посилання | Ссылка | The owner's label for the link to a matched verse (`Research.Link`). In uk/ru the same word also means "reference"; each link's accessible name adds the version and the reference |
| Source: ; Source and licence | Джерело: ; Джерело і ліцензія | Источник: ; Источник и лицензия | The source line and disclosure of a matched version |
| Damaged letters | Пошкоджені літери | Повреждённые буквы | CNTR `%`: traces of the letters remain. Not *uncertain reading* (§2), which is the demonstration's term |
| Missing letters supplied by the editor; Word supplied by the editor | Втрачені літери, доповнені редактором; Слово, доповнене редактором | Утраченные буквы, восполненные издателем; Слово, восполненное издателем | CNTR `^` and `~`; see [T7](#t7) |
| Supplied, apparent reading (vid) | Доповнено, імовірне прочитання (vid) | Восполнено, вероятное прочтение (vid) | CNTR `+`; *vid* kept as the scholarly abbreviation |
| Lacuna: the rest of the line / verse is lost | Лакуна: решту рядка / вірша втрачено | Лакуна: остаток строки / стиха утрачен | CNTR `&` and `*` |
| Nomen sacrum | Nomen sacrum | Nomen sacrum | Kept in Latin in every language; screen readers hear "abbreviated as a nomen sacrum" in the interface language |
| Correction; original scribe, before correction; original scribe's correction; second scribe's correction | Виправлення; первісний писар, до виправлення; виправлення первісного писаря; виправлення другого писаря | Исправление; первоначальный писец, до исправления; исправление первоначального писца; исправление второго писца | Visible marks *x*, *corr.* (*випр.*, *испр.*), *a* |
| Page, column and line breaks | Розриви сторінки, колонки й рядка | Разрывы страницы, колонки и строки |  |
| Verse absent | Вірш відсутній | Стих отсутствует | CNTR `-` |
| Siglum; designation | Сиглум; позначення | Сиглум; обозначение | Witness identity |
| Shelfmark | Шифр | Шифр | A holding's call number as its source gives it |
| Where the manuscript is held; extent; contents as described | Де зберігається рукопис; обсяг; вміст за описом | Где хранится рукопись; объём; содержание по описанию | Holdings |
| not recorded in this source | не зазначено в цьому джерелі | не указано в этом источнике | An empty field of a record; never a claim about the manuscript |
| The sources give different dates. All are shown; none is preferred. | Джерела подають різні дати. Показано всі; жодній не надано переваги. | Источники дают разные даты. Показаны все; ни одной не отдано предпочтение. | Conflicting manuscript dates |
| Transcription, chapter ⟨n⟩ | Транскрипція, розділ ⟨n⟩ | Транскрипция, глава ⟨n⟩ | The card's link to the chapter transcription |
| Outside the imported passage | Поза імпортованим уривком | Вне импортированного отрывка | The sixth witness state of the API (`OutsideImportedScope`) |

**Added by the M09 UI review and stage 5** (Bridge run 20261124-002, task 005, 2026-11-26; implemented and verified in isolation, not accepted, not deployed). Provisional like every term here, and not reviewed. The four questions are the labels of the link-styled buttons that open each Research section's explanation; the owner gave the Russian example *Как сопоставлены стихи?*. The navigation rail's *Expand/Collapse navigation* and the Settings *Demonstrations* entries are no longer in the UI (their strings were removed). *2026-11-26:* M09 was accepted with "the reviewed ru/uk wording" ([D-115](DECISIONS.md#d-115)) and released ([D-116](DECISIONS.md#d-116)), so the UI forms of the M09 terms above are the ones live. Whether D-115 makes them approved entries of this register is not recorded here: the worker changed neither their status nor the review record (§6); that is the owner's step.

| English | Українська | Русский | Notes |
|---|---|---|---|
| What does this mean? | Що це означає? | Что это значит? | Parallels: opens "this describes only this copy" |
| How are verses matched? | Як зіставлено вірші? | Как сопоставлены стихи? | Translations: the method, the reference scheme and "not a claim" |
| What do the witnesses show? | Що показують свідки? | Что показывают свидетели? | Textual witnesses: how to read a card, or what "none" means |
| What counts as the original? | Що вважається оригіналом? | Что считается оригиналом? | Original text: what a shared reference means, and that manuscript transcriptions are not an edition |
| Reference scheme: ⟨key⟩. | Система посилань: ⟨key⟩. | Система ссылок: ⟨key⟩. | The scheme key (for example `nt-verse`) stays untranslated |
| Pali, Latin script (pi-Latn) | Палі, латиниця (pi-Latn) | Пали, латиница (pi-Latn) | The language label of the VRI edition; before stage 5 the bare tag `pi-Latn` was shown |
| Recorded in: English | Записано мовою: Англійська | Записано на языке: Английский | After an approval reference that the catalogue records in English, in a uk or ru interface (L10N-09). Capitalised language names as in *Title in ⟨language⟩* (*Назва мовою:*, *Название на языке:*) |

**Added by the M10 first increment** (Bridge run 20261126-002, task 001, 2026-11-26; implemented and verified in isolation, not accepted, not deployed). Provisional like every term here, and not reviewed. The Search page's wording of the LexicalIndexing permission reuses the rights-use name above (*Text search indexing / Індексування для пошуку / Индексирование для поиска*).

| English | Українська | Русский | Notes |
|---|---|---|---|
| Search for | Що шукати | Что искать | The legend of the three search modes |
| Passage reference | Посилання на уривок | Ссылка на отрывок | Mode: find a passage by its reference (SRCH-01). *Посилання / Ссылка* in the citation sense ([T4](#t4)) |
| Exact text | Точний текст | Точный текст | Mode: a literal substring of the stored text (SRCH-02) |
| Phrase | Фраза | Фраза | Mode: adjacent words in order within one passage (SRCH-03) |
| Ignore case and diacritics | Не враховувати регістр і діакритичні знаки | Не учитывать регистр и диакритические знаки | The labelled option of both text modes; its help text gives examples (é = e, ё = е, й = и, ї = і, ά = α) |
| Search results | Результати пошуку | Результаты поиска | The results section's heading (screen readers) |
| Open in the reader | Відкрити в читачі | Открыть в читателе | A result's link; its accessible name begins with these words, then the work, the reference and the version |
| match: / end of match | збіг: / кінець збігу | совпадение: / конец совпадения | Screen-reader notes around each marked match, which is also bold and underlined |
| text left out | текст пропущено | текст пропущен | Screen-reader note at a snippet's visible ellipsis |

**Added by the M10 full-text increment** (Bridge run 20261127-001, task 001, 2026-11-27; implemented and verified in isolation, not accepted, not deployed). Provisional like every term here, and not reviewed.

| English | Українська | Русский | Notes |
|---|---|---|---|
| All words (any form) | Усі слова (будь-яка форма) | Все слова (любая форма) | Mode: full-text search, every word in any order and, where the language has stemming, in any form (SRCH-04). The fourth option of *Search for* |
| Words | Слова | Слова | The query box's label in that mode |
| relevance / ordered by relevance | релевантність / упорядковано за релевантністю | релевантность / упорядочено по релевантности | The order of full-text results; the page explains it (more occurrences, words closer together) |
| words reduced to their stems | слова зведено до основ | слова сведены к основам | How English and Russian words are compared (stemming); *основа* for "stem" |
| whole words | цілі слова | целые слова | The fallback of every other language, Ukrainian included: no other grammatical form matches |
| Searched as | Шукається як | Ищется как | Before the terms a configuration searches for |
| common words (stop words) | службові слова | служебные слова | Words the English and Russian configurations do not search (*the*, *of*; *и*, *в*) |
| configuration (PostgreSQL text search) | конфігурація PostgreSQL | конфигурация PostgreSQL | Named with its technical name in quotation marks («english», «russian», «simple») |

**Added by the M10 filters, scopes and ranking increment** (Bridge run 20261127-002, task 001, 2026-11-27; implemented and verified in isolation, not accepted, not deployed). Provisional like every term here, and not reviewed. *Preferred language of texts* keeps its register entry above.

| English | Українська | Русский | Notes |
|---|---|---|---|
| Search area | Область пошуку | Область поиска | SRCH-10: the whole library, one tradition or one work. The select's label and the applied line (*Search area: tradition …*) |
| The whole library | Уся бібліотека | Вся библиотека | The global search area |
| Languages of texts | Мови текстів | Языки текстов | SRCH-08: the content-language filter; *texts* as in *Preferred language of texts*, never the interface language |
| All languages / Only the languages chosen below | Усі мови / Лише вибрані нижче мови | Все языки / Только выбранные ниже языки | The two choices of *Languages of texts* |
| Search this tradition | Пошук у цій традиції | Поиск в этой традиции | The tradition page's search section |
| comparable relevance | порівнянна релевантність | сравнимая релевантность | SRCH-07: another passage at most 25% more relevant; the ranking note says so |
| You can try: | Можна спробувати: | Можно попробовать: | Before the suggestions of an empty or unavailable result (*Search all languages*, *Search the whole library*) |

**Added by the M10 final candidate** (Bridge run 20261129-001, task 001, 2026-11-29; D-117, D-118; implemented and verified in isolation, not accepted, not deployed). Provisional like every term here, and not reviewed. *Witness (textual witness)* and *Transcription* keep their entries above.

| English | Українська | Русский | Notes |
|---|---|---|---|
| Search the library | Пошук у бібліотеці | Поиск по библиотеке | The global search field's landmark and hidden label (UI_UX_GUIDELINES §7 item 2) |
| Reference or words | Посилання або слова | Ссылка или слова | The field's placeholder. *Посилання / Ссылка* here means a passage reference, as on the Search page |
| Search / Open search / Close search | Шукати / Відкрити пошук / Закрити пошук | Искать / Открыть поиск / Закрыть поиск | The field's submit button and, below 960 px, the button that opens it and the one that closes it |
| Manuscript witness transcription | Транскрипція рукописного свідка тексту | Транскрипция рукописного свидетеля текста | A searched transcription of one manuscript. The coverage line says *Of them, manuscript witness transcriptions: {0} searched of {1} readable* |
| Open the transcription at this verse | Відкрити транскрипцію на цьому вірші | Открыть транскрипцию на этом стихе | A transcription hit's link to the witness page. Its accessible name adds the witness siglum and the reference |
| Manuscript witnesses of this passage | Рукописні свідки тексту цього уривка | Рукописные свидетели текста этого отрывка | The list of witnesses under a reference result, each with its attestation status per verse |
| Back to the search results | Назад до результатів пошуку | Назад к результатам поиска | The witness page's back link when it was opened from the Search page (otherwise *Back to the passage*) |
| Sources of the texts on this page / Licence / Terms of the source | Джерела текстів на цій сторінці / Ліцензія / Умови джерела | Источники текстов на этой странице / Лицензия / Условия источника | The attribution block of a result page (D-117) |
| Ancient Greek | Давньогрецька | Древнегреческий | The language name of `grc` (the CNTR witnesses), with the code in brackets as for other languages. It replaces the bare code `grc` that the badge showed before |

**Added by the header layout** (Bridge run 20261129-002, task 001, 2026-11-29; implemented and verified in isolation, not accepted, not deployed). Provisional like every term here, and not reviewed. *Navigation menu / Меню навігації / Меню навигации*, the drawer button's name, is no longer in the UI (its string was removed).

| English | Українська | Русский | Notes |
|---|---|---|---|
| Menu | Меню | Меню | The main navigation's button that opens Collections, Library and Search (UI_UX_GUIDELINES §7) |
| ⟨ReligionTexts⟩: home page | ⟨ReligionTexts⟩: головна сторінка | ⟨ReligionTexts⟩: главная страница | The wordmark link's accessible name; the wordmark itself stays untranslated |

## 4. Dates and era labels in the UI

The historical-date patterns are defined in [UI_UX_GUIDELINES §17](UI_UX_GUIDELINES.md#17-english-ukrainian-and-russian-ui-localization) (L10N-10) and are not repeated here. Only BCE cases occur, in the timeline and witness demonstrations. Their renderings, as the M05 review §4 recorded them:

| Use | en | uk | ru | Notes |
|---|---|---|---|---|
| Year range | between 275 and 226 BCE | між 275 і 226 рр. до н. е. | между 275 и 226 гг. до н. э. | As §17; no-break spaces (task 032) |
| Century | middle of the 3rd century BCE | середина III ст. до н. е. | середина III в. до н. э. | As §17. The timeline's `Tl.Date.Gloss` and, since task 050, the Witnesses demonstration's `Wd.Date.Gloss` bind the era to its century with no-break spaces (M05 finding F2, [M05_PROGRESS §2.46](M05_PROGRESS.md#246-localization-cleanup-and-its-recovery-run-20261027-001-tasks-050-and-051)) |
| Band end labels | Start of / End of 275 BCE | Початок / Кінець 275 р. до н. е. | Начало / Конец 275 г. до н. э. |  |
| Axis tick | 275 BCE | 275 до н. е. | 275 до н. э. | No *р.* / *г.* on ticks; see [T8](#t8) |

## 5. Questions and inconsistencies for the reviewer

None of these is a review decision. The texts are copied from the M05 review §5.

### 5.1 Applied consistency choices: T1 and T2

- <a id="t1"></a>**T1, research panel.** The panel's own label, its landmark and its Close button say *Панель дослідження / Панель исследования* (3 values). Two demonstration introductions say *дослідницька панель / исследовательская панель*. Recommendation [R]: one form everywhere, preferably the panel's own label. **Applied in task 050** as a delegated consistency choice: *панелі дослідження / панели исследования* in the two introductions. Not a native-speaker approval.
- <a id="t2"></a>**T2, timeline.** §17 and 13 values use *хронологія / хронология*. The witness demonstration's list of what it does not show says *часова шкала / временная шкала*. Recommendation [R]: *хронологія / хронология*, unless the review wants a separate term for the attestation timeline of §10.1 (TL-10). **Applied in task 050** as a delegated consistency choice: *хронологія / хронология*. Not a native-speaker approval.

### 5.2 Open questions: T3–T10

- <a id="t3"></a>**T3, original text.** There are three forms:
  - §17's *Оригінальний текст / Оригинальный текст*;
  - the research section's title, *Текст оригіналу / Текст оригинала*;
  - task 007's *текст мовою оригіналу / текст на языке оригинала*.

  The section title and §17 should agree.
- <a id="t4"></a>**T4, reference.** §17's *Посилання / Ссылка* means a citation or link. The research panel's label for a passage's locus ("Chapter 6, verse 40") is *Місце в тексті / Место в тексте*. Recommendation [R]: split the §17 entry into *reference (citation)* and *reference (locus)*.
- <a id="t5"></a>**T5, attested, in two senses on purpose.** A witness attests text: *засвідчений / засвидетельствованный*. A cited source attests a parallel: *підтверджений / подтверждённый*. Confirm the split.
- <a id="t6"></a>**T6, "evaluated by".** *оцінив: / оценил:* is a masculine past tense, while the evaluator can be a person or a tool. A neutral form (for example *оцінювач: / оценщик:*, or *оцінка: …*) avoids assuming a gender.
- <a id="t7"></a>**T7, supplied by the editor.** uk *доповнено редактором* and ru *восполнено издателем*. In Russian papyrology *издатель* is usual for an edition's editor. For the specialist: are both standard?
- <a id="t8"></a>**T8, axis ticks.** Ticks read *275 до н. е.* without *р.*, while the band labels read *275 р. до н. е.*. Is the short form acceptable on an axis?
- <a id="t9"></a>**T9, "Insufficient evidence".** The same words, *Недостатньо даних / Недостаточно данных*, name both an attestation status (D-063, D-095) and a rights classification ([LICENSING_ASSESSMENT](research/LICENSING_ASSESSMENT.md)), shown in different places. Keep them, or distinguish them?
- <a id="t10"></a>**T10, plural forms.** uk and ru use *One/Few/Many*, en *One/Other* (CLDR, `Localization/PluralForms.cs`). The native review should confirm each *Few/Many* form, for example *1 свідок тексту / 2 свідки тексту / 5 свідків тексту*.

## 6. Review record

Copied from the M05 review §6. A review outcome is recorded here and in [OQ-39](OPEN_QUESTIONS.md#oq-39--review-of-provisional-ukru-textual-criticism-terminology).

| Date | Reviewer | Scope | Outcome |
|---|---|---|---|
| — | — | — | Not reviewed. The owner arranges the review (OQ-39 recommends the owner plus a specialist) |

**Applied changes, not reviews:**

| Date | Task | Change | Basis |
|---|---|---|---|
| 2026-11-01 | 050 | T1: *панелі дослідження / панели исследования* in `Gp.Intro` and `Wd.Intro` | Consistency choice delegated by the review of task 049 |
| 2026-11-01 | 050 | T2: *хронологія / хронология* in `Wd.About.NotShownValue` | Same |

## 7. Keeping this register current

- When a task changes a term in the resources, it updates the "In the UI" column and the notes here in the same task.
- Only a review recorded in §6 changes a term's status. This file approves nothing by itself.
- The M05 review stays as the dated audit of 2026-11-01 and is not updated for later changes.
