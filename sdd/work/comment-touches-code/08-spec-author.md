Role: spec author
Commit: 2fe3bd8 (production code as on `8edbf27`)
Verdict: spec written

One correction pass. No input carried an intended fix.

## Changed requirements

- FMT-SPACE-008 — One space after a comma, except in compact comma forms — clarified (row 10): whitespace in front of a comment the next token carries is FMT-SPACE-014's; only a missing space is inserted there.
- FMT-SPACE-014 — A comment the right token carries is not moved — clarified (row 10): this holds behind every comma, also one that takes no space next to code.

No ID, example, or output changed. Outside the requirements:

- Code owners, in each spec and in `sdd/specs/README.md`: SHARED-TOUCH has `CommentTouchUtilities` and `TightTokenUtilities`; SHARED-COMMENT gains `DocumentingCommentUtilities`; `horizontal-spacing.md` gains `CommentSpaceWriter` only (*Internal choices*).
- `sdd/formatter-architecture.md`: the `HorizontalSpacingPhase` row (the space a comment lacks, and its types); the `PrecheckPhase` row (the FMT-SPACE-043 gaps are read from `TightTokenUtilities.OpensListOfTypeOrDeclaration`, and `GetParameterListOpenParenGap` reads `TightTokenUtilities.OpensParameterList`); and the pipeline paragraph (no missing space in the leading trivia that is written back).

## Examples for the tests

None new. FMT-SPACE-008 and FMT-SPACE-014 keep their examples.

## Examples checked

All against the built code; fixtures extracted from the files by a script and compared by text. `apply-fix.sh` ran under LF and CRLF, `format.sh` twice; the second run changed nothing.

- RH6025-001 to RH6025-003: `apply-fix.sh --diagnostics-only RH6025` reports exactly the marked spans, and nothing for RH6025-002; compiles.
- RH6025-004, SHARED-TOUCH-001 to SHARED-TOUCH-004 (every example): diagnostics and fix result match; compiles. The first SHARED-TOUCH-002 example needs `--max-iterations 60` (32 single fixes; the default cap is 10).
- SHARED-TOUCH-001, SHARED-TOUCH-004, and the rule page: `format.sh` writes the fix result too. SHARED-TOUCH-003: also, with the refused comment behind the cast removed. SHARED-TOUCH-002: the formatter refuses both files.
- Rule page: two diagnostics, and the fix gives the correction; compiles.
- FMT-SPACE-046, FMT-SPACE-001, 002, 008, 013, 014, 019, 030, 033, 042, 045 (every example): `format.sh` matches; compiles, except the pointer example of FMT-SPACE-045, parsed only: CS9401 (the script compiles without `/unsafe`).
- FMT-SPACE-016: matches; parsed only: CS0592 (`Obsolete` on a target it does not allow). The inline cases of FMT-SPACE-016 and FMT-SPACE-019 match; parsed only: CS0592, CS0579.
- FMT-STRUCT-026 (`// y`): matches; parsed only: CS0103 for `Foo`.
- SHARED-FIX-007 (RH3202): fix result matches, and formatting it inserts the spaces of `/* b */` and `// d`, as the text says; compiles.
- Change doc: the six before/after blocks match the RH6025 fix (the second with `--max-iterations 60`); the whole file matches `format.sh`; the RH3202, RH5111, and RH7101 rows match. `format.sh` matches blocks 1, 4, and 6, refuses blocks 2, 3, and 5 as the doc says, and matches block 3 with the comment behind the cast removed. Block 5 had the difference below, now corrected. The *Before* side of the whole file is output of `main` and was not run again.
- Row 10: `scripts/trace.sh` shows that the documentation-comment phase moves the `/** c */` of `$"{a,  /** c */ 5}"` and of `M(a,  /** c */ s)` onto its own line before the spacing phase runs, so no whole-file example can show the clarified case.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.

## Difference for the lead (resolved)

The lead approved the replacement, and the change doc now carries the text below.

**Change doc, *a comment in front of other brackets, and in front of an empty statement below its label*, last paragraph.** It said the formatter refuses the file because of the comment behind `stackalloc`, and writes the other lines as shown in a file without that line. That was wrong, and so was the check I reported for it in `04-spec-author.md`:

- Run one by one, the formatter also refuses `stackalloc int/* c */[3]`, `new/* c */[]`, `var/* c */(x, y)`, and `is/* c */(1, 2)`. The merge base (`dedcf31`) refuses the same lines, and FMT-UNSUP-017 states these gaps, so the code is right.
- It writes `M(/* c */ (a), v, o, t);` and `/* c */ ;` as shown.
- It breaks the dictionary initializer over several lines, on the merge base as well; the change only adds the space:

```csharp
o = new Dictionary<int, int>
    { /* c */
        [1] = 2
    };
```

The rule, its fix, and every requirement are unaffected. New text: "The formatter refuses this file before and after the change, because of the comments behind `stackalloc`, `new`, `var`, and `is` and in front of the `[` of `int[3]`. In a file without those lines, it writes the call and the empty statement as shown, and the initializer on several lines, as before, with `{ /* c */` on its first line."

## Output questions

_None._

## Internal choices

- `TightTokenUtilities` and `CommentTouchUtilities` are code owners of SHARED-TOUCH only, not of `horizontal-spacing.md` as `06-implementer.md` lists them: `sdd/README.md` allows a type one spec and gives shared behavior to the shared one, and `EveryTypeIsCodeOwnerOfAtMostOneSpec` enforces it. `horizontal-spacing.md` reaches them through its `Uses` row.

## Follow-up candidates

_None._
