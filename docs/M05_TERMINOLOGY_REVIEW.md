> **Navigation note (2026-11-06): dated audit; the working register is [TERMINOLOGY](TERMINOLOGY.md).** This list is the M05 terminology audit of run 20261027-001 (task 049, updated in task 050, 2026-11-01). Its body below is kept as written, counts included. The current forms, the questions T1–T10 and the review record are kept in TERMINOLOGY.md, and UI_UX §17's term table, which this list cites, moved there on 2026-11-06. Later term changes are recorded there, not here.

# M05 terminology review list (en / uk / ru)

**Status: provisional, for review. Nothing in this list is approved.** This is the implementer's consolidated list, the M05 output "terminology review list" (L10N-15, OQ-39, D-075). No owner, native-speaker or specialist review has taken place. It is due before M09 sign-off (OQ-39), and M05 may show the terms as provisional. Proposed Ukrainian and Russian textual-criticism terms stay reviewable (D-075). This list never presents them as final.

**Applied consistency changes** are kept apart from the review questions. In task 050 the review of task 049 delegated two consistency choices, T1 and T2 (§5), and they are applied in the resources. They make the UI use one form of a term it already had. They are implementer choices, not an owner, native-speaker or specialist approval, and the review may still change them. T3–T10 stay open questions.

- **Compiled:** run 20261027-001, task 049, 2026-11-01, from the resources as built (`frontend/ReligionTexts.Web/Resources/*.resx`). The application is unchanged since task 048. **Updated** in task 050 (2026-11-01) for the applied changes T1 and T2 and the date gloss (§4); the counts in §1 and §2 are task 049's, from before those changes.
- **Sources consolidated:**
  1. The **[R] terminology table** in [UI_UX_GUIDELINES §17](UI_UX_GUIDELINES.md#17-english-ukrainian-and-russian-ui-localization), the only existing uk/ru list. The owner reviews it before M09.
  2. §17's **historical-date patterns**.
  3. The **provisional additions** recorded per task in [M05_PROGRESS §6.1](M05_PROGRESS.md#61-requirements), row "Outputs: terminology review list".
  4. The **UI's actual renderings**, read from the resources.

  The [domain glossary](DOMAIN_GLOSSARY.md) defines the English concepts only. It has no uk or ru forms, so it gives the meaning, not the translation.
- **Evidence:** the per-term consistency counts come from `data/verification/20261027-001/task-049/checks/terms.txt`. The rendered strings come from `checks/strings-live.txt`. Both are in the gitignored evidence folder.
- **How to read the tables:**
  - "Used" is the number of en resource values that contain the English term.
  - "Consistent" is how many of their uk and ru values contain the listed stem.
  - A miss is explained in Notes. It is either grammar (another case form), a different sense of the word, or a real inconsistency, which is listed in §5.
- **Scope:** UI terms only. Bibliographic metadata, source text and religious-text translations are separate (L10N-08) and not listed. The scope therefore excludes:
  - work and version titles from the API;
  - HGV's German phrases;
  - licence names;
  - the names of people and projects.

## 1. Core terms (UI_UX_GUIDELINES §17 [R])

| English | Українська (§17) | Русский (§17) | In the UI now | Used | Consistent uk / ru | Notes |
|---|---|---|---|---|---|---|
| Religious tradition | Релігійна традиція | Религиозная традиция | same | 14 | 14 / 14 | |
| Work | Твір | Произведение | same | 30 | 29 / 29 | The miss is an en-only plural form (`.Other`), never used in uk or ru |
| Text version | Версія тексту | Версия текста | Версія / Версия, Версія тексту | 31 | 30 / 30 | Same `.Other` miss |
| Edition / Critical edition | Видання / Критичне видання | Издание / Критическое издание | Видання / Издание | 19 | 19 / 19 | *Critical edition* is not used yet |
| Manuscript | Рукопис | Рукопись | same | 5 | 5 / 5 | |
| Translation | Переклад | Перевод | same | 14 | 14 / 14 | |
| Original text / Original language | Оригінальний текст / Мова оригіналу | Оригинальный текст / Язык оригинала | **Текст оригіналу / Текст оригинала** (section title); текст мовою оригіналу / текст на языке оригинала | 5 | 5 / 5 by stem | Three forms; see T3 |
| Passage | Уривок | Отрывок | same | 23 | 22 / 22 | Same `.Other` miss |
| Reference (citation) | Посилання | Ссылка | **Місце в тексті / Место в тексте** for the passage's locus | 3 | 2 / 2 | Two senses; see T4 |
| Canon / Canonical / Apocryphal | Канон / Канонічний / Апокрифічний | Канон / Канонический / Апокрифический | not used | 0 | — | |
| Traditional / Scholarly attribution | Традиційна / Наукова атрибуція | Традиционная / Научная атрибуция | not used as a UI term | 1 | 1 / 1 | The one en value is the editorial-title note |
| Composition date | Дата створення | Дата создания | not used | 0 | — | The timeline demonstration states that its date is **not** a composition date |
| Timeline | Хронологія | Хронология | same; the one **часова шкала / временная шкала** became *хронологія / хронология* in task 050 | 14 | 13 / 13 (14 / 14 after task 050) | T2, applied |
| Disputed | Дискусійне | Дискуссионное | not used | 0 | — | |
| Similar passages | Подібні уривки | Похожие отрывки | not used | 0 | — | M11 |
| AI analysis / AI-generated | ШІ-аналіз / Згенеровано ШІ | ИИ-анализ / Сгенерировано ИИ | ШІ-аналіз / ИИ-анализ, only as the name of a rights use | 1 | 1 / 1 | No AI output exists |
| Not yet analyzed | Ще не проаналізовано | Ещё не проанализировано | not used | 0 | — | M11/M12 |
| Interface language | Мова інтерфейсу | Язык интерфейса | same | 7 | 7 / 7 | |
| Preferred language of texts | Бажана мова текстів | Предпочитаемый язык текстов | same | 6 | 6 / 6 | |
| Same as interface language | Як мова інтерфейсу | Как язык интерфейса | same, with the language in brackets | 2 | 2 / 2 | |
| About this text | Про цей текст | Об этом тексте | same | 1 | 1 / 1 | |
| Search / Settings | Пошук / Налаштування | Поиск / Настройки | Налаштування / Настройки | 7 | 7 / 7 | No search UI (M10) |
| Light theme / Dark theme | Світла тема / Темна тема | Светлая тема / Тёмная тема | same; *Use system setting*: Використовувати налаштування системи / Использовать настройку системы | 8 | 8 / 8 | |
| Textual history | Історія тексту | История текста | not used | 0 | — | |
| Witness / Witnesses | Свідок тексту / Свідки тексту | Свидетель текста / Свидетели текста | same | 29 | 28 / 28 | Same `.Other` miss |
| Transcription | Транскрипція | Транскрипция | same | 26 | 26 / 26 | |
| Textual variant | Різночитання | Разночтение | not used | 0 | — | |
| Lacuna | Лакуна | Лакуна | same | 4 | 3 / 3 | Same `.Other` miss |
| Parallels | Паралелі | Параллели | same | 19 | 18 / 18 | Same `.Other` miss |
| Editorial | Редакційний текст | Редакционный текст | Редакційна чернетка / Редакционный черновик; Редакційна назва / Редакционное название | 3 | 3 / 3 | |
| Present in surviving text | Наявне у збереженому тексті | Присутствует в сохранившемся тексте | same | 2 | 2 / 2 | |
| Absent where corresponding text survives | Відсутнє (відповідний текст зберігся) | Отсутствует (соответствующий текст сохранился) | named only in the list of statuses not shown | 1 | 1 / 1 | |
| Physically missing or damaged | Фізично втрачено або пошкоджено | Физически утрачено или повреждено | same | 2 | 2 / 2 | |
| Outside manuscript coverage | Не охоплено рукописом | Не охвачено рукописью | named only as not shown | 1 | 1 / 1 | |
| Insufficient evidence | Недостатньо даних | Недостаточно данных | same; the identical wording is also the rights classification *Insufficient evidence* | 2 | 2 / 2 | See T9 |

## 2. Provisional terms added by M05 tasks (M05_PROGRESS §6.1)

| English | Українська | Русский | Task | Used | Consistent uk / ru | Notes |
|---|---|---|---|---|---|---|
| aligned / not aligned | зіставлений / не зіставлено | сопоставленный / не сопоставлено | 007 | 5 | 3 / 3 | The misses are an en-only `.Other` form, and *aligned to the right* (text alignment), a different sense |
| original-language text | текст мовою оригіналу | текст на языке оригинала | 007 | — | — | See T3 |
| local copy / this copy | локальна копія; ця копія | локальная копия; эта копия | 007 | 34 | 33 / 33 | Same `.Other` miss |
| historical timeline | історична хронологія | историческая хронология | 009 | — | — | After §17 *Хронологія / Хронология* |
| dating data | дані про датування | данные о датировке | 009 | 4 | 4 / 4 | |
| witness | свідок тексту | свидетель текста | 008 | — | — | As §17 |
| attested | засвідчений | засвидетельствованный | 008 | 13 | 7 / 7 | The other 6 are *parallel attested by a cited source*, rendered підтверджена / подтверждённая; see T5 |
| parallel attested by a cited source | паралель, підтверджена вказаним джерелом | параллель, подтверждённая указанным источником | 008 | 6 | 6 / 6 | |
| lacuna | лакуна | лакуна | 011 | — | — | As §17 |
| supplied by the editor | доповнено редактором (доповнений текст) | восполнено издателем (восполненный текст) | 011 | 4 | 1 / 1 as written; 4 / 4 with the other forms | The other three are case forms (доповнене / доповнений редактором, восполненное / восполненный издателем). редактор vs издатель: see T7 |
| uncertain reading | непевне прочитання | неуверенное прочтение | 011 | 3 | 3 / 3 | |
| illegible character | нерозбірливий знак | неразборчивый знак | 011 | 7 | 5 / 5 | Same `.Other` miss |
| added above the line / addition above the line | додано над рядком / додавання над рядком | добавлено над строкой / добавление над строкой | 011 | 2 | 2 / 2 | It describes a scribal addition visible in the papyrus, as the source encodes it, not a claim about the text's history (D-063) |
| erased / erasure | стерто / стерте | стёрто / стёртое | 011 | 2 | 2 / 2 | |
| spelling as written | написання як є | написание как есть | 011 | — | — | |
| regularized form; legend *Irregular spelling* | нормалізована форма; нестандартне написання | нормализованная форма; нестандартное написание | 011 | 4 | 4 / 4 | |
| corrected text / correction | виправлений текст / виправлення | исправленный текст / исправление | 011 | — | — | |
| markers *corr.*, *reg.* | випр., норм. | испр., норм. | 011 | — | — | |
| word divided across lines | перенесення слова | перенос слова | 011 | — | — | |
| account of the same episode | розповідь про той самий епізод | рассказ о том же эпизоде | 025 | — | — | |
| harmony of the Gospels | гармонія Євангелій | гармония Евангелий | 025 | 1 | 1 / 1 | |
| episode | епізод | эпизод | 025 | 4 | 4 / 4 | |
| the feeding of the five thousand | нагодування п’яти тисяч | насыщение пяти тысяч | 025 | — | — | The episode's name in each language's tradition; for the specialist |
| edition line | рядок видання | строка издания | 027 | 4 | 4 / 4 | |
| designation | позначення | обозначение | 027 | 1 | 1 / 1 | |
| not recorded in this source | не зазначено в цьому джерелі | не указано в этом источнике | 027 | — | — | |
| scribal hands | почерки писарів | почерки писцов | 027 | 3 | 3 / 3 | |
| attestation status | статус засвідчення | статус засвидетельствования | 027 | 1 | 1 / 1 | |
| witness details | відомості про свідка тексту | сведения о свидетеле текста | 027 | — | — | |
| bounds recorded by HGV | межі, зафіксовані HGV | границы, зафиксированные HGV | 029 | — | — | |
| approximate bounds | приблизні межі | приблизительные границы | 029 | 3 | 3 / 3 | |
| catalogue dating | каталожне датування | каталожная датировка | 029 | 1 | 1 / 1 | |
| kind of dating | вид датування | вид датировки | 029 | 2 | 2 / 2 | |
| date of a surviving witness | датування збереженого свідка тексту | датировка сохранившегося свидетеля текста | 029 | — | — | |
| solid band | суцільна смуга | сплошная полоса | 029 | — | — | |
| tick | поділка | деление | 029 | 1 | 1 / 1 | |

## 3. Terms in the UI that no list held yet

| English | Українська | Русский | Notes |
|---|---|---|---|
| Demonstration data | Демонстраційні дані | Демонстрационные данные | The label on every isolated demonstration; *demonstration* occurs in 34 values, all consistent |
| Editorial draft, not yet reviewed | Редакційна чернетка, ще не перевірена | Редакционный черновик, ещё не проверен | D-051 |
| Editorial title | Редакційна назва | Редакционное название | A work title added for the catalogue |
| Research panel | **Панель дослідження** (inflected: *панелі дослідження*) | **Панель исследования** (inflected: *панели исследования*) | One form since task 050; before, two introductions said *дослідницька панель / исследовательская панель*. T1, applied |
| Library | Бібліотека | Библиотека | |
| Chapter / Verse | Розділ / Вірш | Глава / Стих | The reader's division labels |
| Passage key | Ключ уривка | Ключ отрывка | |
| Not available in this copy | Недоступно в цій копії | Недоступно в этой копии | The research sections' state |
| Translation / Edition (kind of version) | Переклад / Видання | Перевод / Издание | |
| Version as published | Версія, як її опубліковано | Версия, как она опубликована | *About this text* |
| Source / Distributor / Source file | Джерело / Розповсюджувач / Файл джерела | Источник / Распространитель / Файл источника | |
| Rights evaluation; evaluated by | Оцінка прав; оцінив: | Оценка прав; оценил: | See T6 |
| Authorized / Not authorized in this copy | Дозволено / Не дозволено в цій копії | Разрешено / Не разрешено в этой копии | |
| Translation basis | Основа перекладу | Основа перевода | |
| Version anchor; commit, release, package date | Прив’язка версії; коміт, реліз, дата пакета | Привязка версии; коммит, релиз, дата пакета | *Last-Modified* stays the HTTP header's name |
| Content digest (SHA-256) | Дайджест вмісту | Дайджест содержимого | |
| Rights uses (nine decisions, D-094) | Локальне зберігання, Приватне читання, Публічний показ, Поширення, Індексування для пошуку, Векторні представлення, ШІ-аналіз, Навчання моделей, Комерційне використання | Локальное хранение, Частное чтение, Публичный показ, Распространение, Индексирование для поиска, Векторные представления, ИИ-анализ, Обучение моделей, Коммерческое использование | Names of rights decisions, not features |
| Rights classifications | Перевірено: придатне; Придатне за умов; Потребує з’ясування; Виключено; Непридатне; Недостатньо даних | Проверено: пригодно; Пригодно при условиях; Требует уточнения; Исключено; Непригодно; Недостаточно данных | See T9 |

## 4. Historical dates and era labels (L10N-10)

§17 gives the patterns *бл. 50 р. н. е.* / *ок. 50 г. н. э.*, *II ст. до н. е.* / *II в. до н. э.*, *між 50 і 60 рр. н. е.* / *между 50 и 60 гг. н. э.*, *до 70 р. н. е.*, and *після 200 р. до н. е.* / *после 200 г. до н. э.*. Only the BCE cases occur, in the timeline and witness demonstrations:

| Use | en | uk | ru | Notes |
|---|---|---|---|---|
| Year range | between 275 and 226 BCE | між 275 і 226 рр. до н. е. | между 275 и 226 гг. до н. э. | As §17; no-break spaces (task 032) |
| Century | middle of the 3rd century BCE | середина III ст. до н. е. | середина III в. до н. э. | As §17. Both copies, the timeline's `Tl.Date.Gloss` and, since task 050, the Witnesses demonstration's `Wd.Date.Gloss`, bind the era to its century with no-break spaces, so it no longer breaks at 320 px (F2, [M05_PROGRESS §2.46](M05_PROGRESS.md#246-localization-cleanup-and-its-recovery-run-20261027-001-tasks-050-and-051)) |
| Band end labels | Start of / End of 275 BCE | Початок / Кінець 275 р. до н. е. | Начало / Конец 275 г. до н. э. | |
| Axis tick | 275 BCE | 275 до н. е. | 275 до н. э. | No *р.* / *г.* on ticks; see T8 |

## 5. Questions and inconsistencies for the reviewer

None of these is a review decision. T1 and T2 were delegated by the review of task 049 as consistency choices and are applied (task 050); they can still be changed. T3–T10 stay open, and applying a choice for any of them is a later, small resource change.

- **T1, research panel.** The panel's own label, its landmark and its Close button say *Панель дослідження / Панель исследования* (3 values). Two demonstration introductions say *дослідницька панель / исследовательская панель*. Recommendation [R]: one form everywhere, preferably the panel's own label. **Applied in task 050** as a delegated consistency choice: *панелі дослідження / панели исследования* in the two introductions. Not a native-speaker approval.
- **T2, timeline.** §17 and 13 values use *хронологія / хронология*. The witness demonstration's list of what it does not show says *часова шкала / временная шкала*. Recommendation [R]: *хронологія / хронология*, unless the review wants a separate term for the attestation timeline of §10.1 (TL-10). **Applied in task 050** as a delegated consistency choice: *хронологія / хронология*. Not a native-speaker approval.
- **T3, original text.** There are three forms:
  - §17's *Оригінальний текст / Оригинальный текст*;
  - the research section's title, *Текст оригіналу / Текст оригинала*;
  - task 007's *текст мовою оригіналу / текст на языке оригинала*.

  The section title and §17 should agree.
- **T4, reference.** §17's *Посилання / Ссылка* means a citation or link. The research panel's label for a passage's locus ("Chapter 6, verse 40") is *Місце в тексті / Место в тексте*. Recommendation [R]: split the §17 entry into *reference (citation)* and *reference (locus)*.
- **T5, attested, in two senses on purpose.** A witness attests text: *засвідчений / засвидетельствованный*. A cited source attests a parallel: *підтверджений / подтверждённый*. Confirm the split.
- **T6, "evaluated by".** *оцінив: / оценил:* is a masculine past tense, while the evaluator can be a person or a tool. A neutral form (for example *оцінювач: / оценщик:*, or *оцінка: …*) avoids assuming a gender.
- **T7, supplied by the editor.** uk *доповнено редактором* and ru *восполнено издателем*. In Russian papyrology *издатель* is usual for an edition's editor. For the specialist: are both standard?
- **T8, axis ticks.** Ticks read *275 до н. е.* without *р.*, while the band labels read *275 р. до н. е.*. Is the short form acceptable on an axis?
- **T9, "Insufficient evidence".** The same words, *Недостатньо даних / Недостаточно данных*, name both an attestation status (D-063, D-095) and a rights classification ([LICENSING_ASSESSMENT](research/LICENSING_ASSESSMENT.md)), shown in different places. Keep them, or distinguish them?
- **T10, plural forms.** uk and ru use *One/Few/Many*, en *One/Other* (CLDR, `Localization/PluralForms.cs`). The native review should confirm each *Few/Many* form, for example *1 свідок тексту / 2 свідки тексту / 5 свідків тексту*.

## 6. Review record

| Date | Reviewer | Scope | Outcome |
|---|---|---|---|
| — | — | — | Not reviewed. The owner arranges the review (OQ-39 recommends the owner plus a specialist) |

**Applied changes, not reviews:**

| Date | Task | Change | Basis |
|---|---|---|---|
| 2026-11-01 | 050 | T1: *панелі дослідження / панели исследования* in `Gp.Intro` and `Wd.Intro` | Consistency choice delegated by the review of task 049 |
| 2026-11-01 | 050 | T2: *хронологія / хронология* in `Wd.About.NotShownValue` | Same |
