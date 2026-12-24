# ADR 0006: Search inside PostgreSQL

Status: accepted (2026-12-24, by the owner on the decision card of 20:23 UTC)
Date: 2026-12-24
Covers or supersedes: D-004, D-005

## Context
Search should need no extra infrastructure (D-005), and a separate vector database is to be avoided (D-004). Ancient languages are poorly served by the built-in text search; normalization and morphological data are the recorded answer.

## Decision
- PostgreSQL Full-Text Search and `pg_trgm` are the preferred tools for lexical search (D-005). Of the two, only Full-Text Search is in use today.
- pgvector is the preferred first tool where vectors are searched. The application database and the public deployment do not need it (D-099, D-127).

## Rejected alternatives
- **A separate vector database**: pgvector avoids it (D-004).

## Consequences
- Search data is derived from published segments and can be rebuilt.
- Full-Text Search uses the `english` and `russian` configurations and `simple` for every other language. Search by reference uses normalized work names.
- **`pg_trgm` is not enabled and not used:** no migration creates the extension and no query calls it. Exact text and phrase search work without it. Fuzzy search does not exist.
- The site does not search vectors. It reads prepared results (ADR 0004).
- OQ-60 decides what remains of D-004.
