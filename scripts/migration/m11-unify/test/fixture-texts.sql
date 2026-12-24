-- M12.1 isolated tests: the synthetic segment texts shared by both fixtures. Version 1.
-- Neutral placeholders, no corpus text. Three works x two chapters x two verses; the whitespace variants (double
-- space, tab, newline, leading and trailing space) exercise the rt-chars v1 input form.
CREATE TEMP TABLE fx_text AS
SELECT w.work_key, w.work_order, w.prefix, c.chapter, v.verse, (c.chapter - 1) * 2 + v.verse AS seq,
       w.prefix || '.' || c.chapter || '.' || v.verse AS segment_key,
       CASE (c.chapter - 1) * 2 + v.verse
         WHEN 1 THEN format('Placeholder %s chapter %s verse %s.', w.work_key, c.chapter, v.verse)
         WHEN 2 THEN format(E'Placeholder  %s\tchapter %s verse %s.', w.work_key, c.chapter, v.verse)
         WHEN 3 THEN format(' Placeholder %s chapter %s verse %s. ', w.work_key, c.chapter, v.verse)
         ELSE format(E'Placeholder %s\nchapter %s verse %s.', w.work_key, c.chapter, v.verse) END AS text
FROM (VALUES ('fixture-alpha', 1, 'A'), ('fixture-beta', 2, 'B'), ('fixture-gamma', 3, 'G')) AS w(work_key, work_order, prefix)
CROSS JOIN generate_series(1, 2) AS c(chapter)
CROSS JOIN generate_series(1, 2) AS v(verse);
