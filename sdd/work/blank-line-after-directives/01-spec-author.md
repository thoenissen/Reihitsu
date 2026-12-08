Role: spec author
Commit: 22344d9
Verdict: change doc written

## Changed requirements

- SHARED-STMT-006 — The fix inserts the blank line after the last directive in front of the statement — added (`sdd/specs/shared/statement-blank-lines.md`; ledger updated)
- SHARED-STMT-004 — The fix inserts one blank line above the statement and its comments — changed: the bullet on comments directly above the statement now says that, with a directive in front of the statement, only the comments below the last directive count and the blank line goes behind that directive (SHARED-STMT-006). Examples unchanged (none shows a directive).
- `Uses` of `shared/statement-blank-lines.md` gains FMT-BLANK-016 and SHARED-AFTERBRACE-001 (referenced in SHARED-STMT-006's Why).
- Change doc: `sdd/changes/2026-12/blank-line-after-directives.md`, `Status: Draft`, five visible output changes (cases 1–5), case 4 is the boundary (comment above the last directive).

No rule page changes: no page of RH5001–RH5010, RH5012–RH5019, RH5021, RH5029 shows a directive, and what is reported and how to fix it are unchanged in the normal case. SHARED-AFTERBRACE-001 is unchanged; it already states this placement for RH5030 and RH3208.

`scripts/test.sh --project architecture`: 281 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered`, "SHARED-STMT-006: no test covers it". Expected until the test implementer adds the tagged tests.

## Examples for the tests

SHARED-STMT-006 — its three examples: RH5002 with methods `M` (inactive group), `N` (`#endif` closing the branch the previous statement stands in), `O` (inside the branch `#if !NEVER` opens); RH5002 with a comment above `#pragma` (boundary); RH5008 behind `#pragma`. The change doc's cases 1 (also the empty `#if X`/`#endif` group of the issue comment) and 5 (RH5008 behind a group) are further seeds. Every rule of the list above shares the base fix, so tests for RH5002 and RH5008 plus the CRLF arm cover the requirement; whether to add one per rule is the test implementer's call.

## Examples checked

Fixtures in `/tmp/sa1447/` (outside the repository).

- SHARED-STMT-006 example 1 (RH5002, M/N/O): `scripts/compile-fixture.sh` — input and output compile. `scripts/apply-fix.sh --diagnostics-only RH5002` on the input — three diagnostics, at the three `if` keywords (lines 10, 23, 33), LF and CRLF. On the output — no diagnostic. `scripts/apply-fix.sh RH5002` on the input today (f487f27 code) — the blank line goes above `#if NEVER`, between `a++;` and `#endif` (inside `#else`), and above `#if !NEVER`: the old placement, as the change expects. `scripts/format.sh` on the input, twice — equals the example's output apart from the formatter's final-newline cleanup.
- SHARED-STMT-006 example 2 (comment above `#pragma`): compiles; RH5002 reports the `if`, output not reported; today's fix inserts above `// first`. `format.sh` on the input gives a blank line above `// first` and none behind `#pragma` (FMT comment blank line; RH5020 reports `// first` in the example's output, checked with `--diagnostics-only RH5020`); `format.sh` on the example's output keeps the blank line behind `#pragma` and adds the one above `// first`. So the formatter's whole-document output differs from the fix output here, but neither undoes the other; the change doc states this under case 4.
- SHARED-STMT-006 example 3 (RH5008 behind `#pragma`): compiles; today's fix inserts above `#pragma`; output not reported; `format.sh` on the input equals the output (final newline aside).
- Change doc cases 1–5: each input compiles and is reported by RH5002/RH5008; each "Before" is today's `apply-fix.sh` result (LF and CRLF arms identical in placement); each "After" compiles and is not reported.

## Output questions

No question blocks the draft. The change doc's five visible output changes are for the lead to ask (`maintainer.md`); case 4 is the boundary shape (the comment above the last directive) to show next to cases 1–3. The issue comment's option B — keep both placements, the statement fixes above the directive — is the "Keep the blank line at the start of the gap" alternative in the change doc.

## Internal choices

- A new requirement SHARED-STMT-006 rather than a fourth bullet of SHARED-STMT-004: it is a separate decision with its own Why (the directive's region), and SHARED-STMT-004 points to it. Alternative: fold it into SHARED-STMT-004 as the issue text suggests.
- SHARED-AFTERBRACE-001 left unchanged rather than rewritten to reference SHARED-STMT-006: it already states the same placement for its two fixes, and they are a different spec's callers.
- The rule pages are left alone (see above).
- A claim in the issue's Alternatives — "fix and formatter would undo each other" — is not copied: `format.sh` on today's fix output keeps the blank line in front of `#if` (and in front of `#endif` inside `#else`), so both outputs are stable; the Why argues consistency and the directive's region instead.

## Follow-up candidates

**RH5011 · Break statements should be followed by a blank line — trailing comment on the `break` line, directive below.** Outside the run: RH5011's fix has its own code and does not use SHARED-STMT-004.

Input:

```csharp
class C
{
    void M(int a)
    {
        switch (a)
        {
            case 1:
                a++;
                break; // t
#if X
#endif
            case 2:
                break;
        }
    }
}
```

Real output: RH5011 reports the `break` (its first trivia after the semicolon is the comment, so RH5011-002 does not exempt it), and its fix (RH5011-004) inserts the blank line directly below the `break` line — directly in front of `#if X`. `format.sh` on the input changes nothing there (the `case` is directly preceded by a directive, FMT-BLANK-006), so the formatter leaves a diagnostic that it keeps, and the fix puts a blank line in front of a directive, which FMT-BLANK-016 and SHARED-STMT-006 forbid for their blank lines. Requirements: RH5011-002, RH5011-004, FMT-BLANK-006, FMT-BLANK-016.

Reading A (recommended) — RH5011 does not report a `break` whose first trivia on a later line than the `break` line is a directive, as the formatter decides; no diagnostic, no fix.

Reading B — the fix inserts the blank line behind `#endif`:

```csharp
                break; // t
#if X
#endif

            case 2:
```

Recommendation A: the directive line already separates the `break` from what follows, which is RH5011-002's own reason; a trailing comment on the `break` line does not change that.

Checked and not a candidate: `break;` followed by `// c`, a directive group, `// d`, and `case 2:` — the RH5011 fix inserts directly below `break;`, above `// c`, and `format.sh` gives the same output.
