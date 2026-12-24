# ADR 0005: Source text is preserved, import is separate from schema and derived data

Status: accepted (2026-12-24, by the owner on the decision card of 20:23 UTC)
Date: 2026-12-24
Covers or supersedes: D-027, D-034, D-082, D-091

## Context
The platform compares religious texts, so integrity and reproducibility of the text come first (D-027). The historical accuracy of the data must not be simplified away, while the model must not be built ahead of need (D-091).

## Decision
- Original source content is preserved independently of UI translations, normalization, search indexes, embeddings and AI output.
- Schema migrations and text import are separate. Migrations create and change tables, indexes, constraints and extensions; they never contain a corpus.
- Importers acquire files, check provenance and permissions, parse the format, keep original readings and record versions and checksums. A failed import is repeated or stopped by the rule of D-144 (ADR 0008).
- Large source files and original import files may stay outside PostgreSQL in simple file storage. Identity, origin, hash where appropriate, import metadata, licence and links to database records are kept.
- The model keeps works and collections, witnesses, editions and transcriptions, translation editions and their revisions, segments, scribal correction layers, variants and attestations, Buddhist parallels, dating uncertainty, provenance and licensing per edition.
- Ordinary segments are `text`; `jsonb` is used where the source has structured content.
- The domain is implemented step by step. No aggregate holds a whole work.

## Rejected alternatives
- **Texts inside migrations**: schemas must be reproducible, and content depends on rights and provenance (D-082).
- **Dozens of aggregates or generic abstractions in advance**: avoided until a use case needs them (D-091).

## Consequences
- Derived data can be deleted and computed again without touching the text.
- A changed source becomes a new revision; a published revision is not edited. Database triggers enforce this.
- Source files need their own backup next to the database backup.
- Not every kept concept exists in code. Variants, parallels between works and translation lineages are modelled in the documents only.
- Moving files to object storage stays possible through `IFileStore`.
