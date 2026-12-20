# SHARED-FIX-003 and FMT-INDENT-007 read differently on whether the later lines of a `/* */` comment are layout or text

| | |
|---|---|
| Kind | cleanup |
| Component | spec text: SHARED-FIX-003 (`sdd/specs/shared/code-fixes.md`), FMT-INDENT-007 (`sdd/specs/formatter/indentation.md`) |

## Input

- SHARED-FIX-003 lists "the whitespace around a comment or a directive and the indentation of its lines" as layout a fix may change.
- FMT-INDENT-007 ("Multi-line comments move only their first line") makes the later lines of a `/* */` comment part of its text, which the formatter never re-indents.

The moved-code bullet of SHARED-FIX-007 and SHARED-ORDER-010 already take the text reading, so no output depends on the difference; the rule should be stated in one place.

## Output today

The formatter takes the text reading. `scripts/format.sh --dry-run` on

```csharp
        public void M()
        {
        /* one
               two */
            Foo();
        }
```

indents `/* one` by 12 spaces and leaves `two */` in its column. Observed on `main` at `e2e198d0`. The SHARED-FIX-003 sentence is unchanged on `main`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-13 | issue #1690 | #1688 |
