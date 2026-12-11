Role: spec author
Commit: 2274cc6a
Verdict: spec written

Written on the maintainer's batch-1 answers, 1B and 2A (`00-lead.md`, *Maintainer answers*), and lead decision 1 (ordering fixes out of scope). The prompt carried no intended fix or suspected cause to ignore.

Change doc: `sdd/changes/2026-12/moved-strings-and-comments.md` (`Status: Draft`, depends on `2026-11/moved-code-keeps-its-lines.md`).

Rule pages: `documentation/rules/RH7004.md` and `documentation/rules/RH3004.md` are unchanged. What is reported and how to fix it stay the same for the user; only the set of inputs the fix is offered for grows. Neither page mentions the withheld class.

## Changed requirements

- SHARED-FIX-007 — The changed code is laid out as the formatter lays it out — changed. *Moved code* now classifies, for the RH7004 statements and the RH3004 block body only, each line that starts inside a string or comment spanning lines, by the string or comment it starts in, as FMT-PIPE-035 classifies a part's later lines. A raw string literal (also `$"""` and `u8`) moves every line with the shift, the lines inside its holes included. A whitespace-only content line loses at most its whitespace on a left shift, and an empty one stays empty. The later lines of a verbatim string, of a non-raw interpolated string (also at a hole's `{`, inside a hole, or at the closing quote), and of a delimited comment keep their column, whatever follows on the line. Member and accessor moves keep withholding (SHARED-ORDER-010, unchanged). `Uses` of `shared/code-fixes.md` lost RH3004-008, which the bullet no longer references.
- RH7004-007 — The fix is withheld for lines it cannot change as whole lines — changed. Strings and comments that span lines no longer withhold the fix. Disabled text and the five line shapes still do. A tab in front of a raw-string line that moves now withholds the fix. Stale negative examples were removed: raw, interpolated verbatim, a hole spanning lines, and a comment. A negative example with a tab-indented raw string was added.
- RH7004-008 — The lines of a string or a comment that spans lines move or keep their column as moved code — added; ledger updated.
- RH3004-006 — The lambda is laid out as the formatter lays it out — changed. The stays/moves outcomes now include the string and comment lines. The first statement line never starts inside a comment (RH3004-008). A whitespace-only raw content line does not count for the leftmost line. A tab in front of a raw-string line withholds the fix, and a tab in front of a line that stays does not.
- RH3004-007 — retitled "A multi-line raw string literal withholds the fix only by a `#` line" — changed. On the block-body path, the literal's lines now move with the block. The first example is now a fix example, and a second block-body example was added.
- RH3004-008 — retitled "When a string or a comment that spans lines withholds the fix" — changed. Condition 1 (a `#` line, both paths) is unchanged. Condition 2 narrows: on the block-body path, the fix is now withheld only for a spanning carrier in the parameter list, or for a first statement that starts behind the `*/` of a comment spanning lines. The Path, Place, and Line start bullets, the Why, and the examples were updated. The old four-case negative example is split: b and c now get the fix (output shown), d moved to RH3004-007, and e stays negative. New examples: a negative one with the comment on its own line, and a positive one with a comment ending on its own line.

## Examples for the tests

- RH7004-008 (all eight blocks: raw, `$"""`, raw with an empty content line, verbatim, `$@"` with `{x}` in column 0, a hole spanning lines, a comment, and a comment with code behind `*/`).
- RH7004-007 (the new tab-indented raw string negative; the remaining negatives are unchanged).
- RH3004-007 (two block-body raw examples).
- RH3004-008 (b and c positive; parameter-list comment negative; first statement behind `*/`, both the brace-line form and the own-line form, negative; comment ending on its own line positive).
- RH3004-006 has no new example of its own. Its new clauses are exercised by the RH3004-007 and RH3004-008 examples.

## Examples checked

All fixtures are under `/tmp/sa2/`.

- RH7004 inputs (`in7004/`, 9 files: e1 raw, e2 verbatim, e3 `$@"` hole at column 0, e4 hole spanning lines, e5 comment, e6 comment with code behind `*/`, e7 `$"""`, e8 tab-indented raw, e9 raw with an empty line):
  - `scripts/apply-fix.sh RH7004`: `no-fix-offered` for all 9, on LF and CRLF (the change is not built yet).
  - `scripts/compile-fixture.sh`: all compile.
- RH7004 outputs (`out7004/`, 8 files):
  - `compile-fixture`: all compile.
  - `scripts/format.sh` on a copy, run twice: stable. The only diffs are the final line break, and e4's hole line `+ 1}";`, which whole-document formatting moves to column 23. Formatting moves it in the input as well, and moved code keeps its layout (SHARED-FIX-007). e7 was realigned so its content sits under the `"""` of `$"""`.
- RH3004 inputs (`in3004/`: r1 raw, r2 mixed b/c/d/e, r3 raw with a `#` line, r4 first statement behind `*/` on a line of its own; `in3004b/r5`):
  - `scripts/apply-fix.sh RH3004`: `no-fix-offered` for all, on LF and CRLF.
  - `compile-fixture`: all compile.
- RH3004 columns: taken from today's fix on one-line twins (`twin3004/t1.cs`, `fixed`). The shifts are +17 (`Func<string> f`), +11 (`Action b`), +16 (`Action<string> c`, `Action<int> d`). Outputs (`out3004/`, `out3004b/`): all compile.
- Every `csharp` block of `RH7004.md`, and of `RH3004.md` from RH3004-007 through RH3004-008, was extracted with its markup stripped and compiled. RH7004: 36 of 37 compile; the exception is the unchanged top-level-statement example of RH7004-005 (CS8805, an executable is needed). RH3004: 25 of 25 compile.
- The change doc's combined RH3004 example (`cd_in`/`cd_out`): `no-fix-offered` today, and the output compiles.
- `scripts/test.sh --project architecture`: 281 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`: "RH7004-008: no test covers it". The test implementer's tests clear it.

## Output questions

_None._ Two outputs follow the answered pattern (1B: "the later lines of a verbatim or interpolated string and of a `/* */` comment keep their columns"). The lead decides whether to record them as covered:

- A line inside a hole of a non-raw interpolated string keeps its column (RH7004-008, the e4 example). This is FMT-PIPE-035's classification, and `01-spec-author.md` already named it under internal choices. Whole-document formatting would re-align that line, in the input as in the output.
- A later comment line kept in its column can end up left of the comment's first line after the move (RH3004-008, example b: `second */` at column 15, `/* first` at column 23). This is answer B's own C# example, applied to RH3004 by 2A.

## Internal choices

- The classification is stated once, in SHARED-FIX-007 *Moved code*, and RH7004-008 and RH3004-006 reference it, rather than one rule per spec. Alternative: separate rules in RH7004 and RH3004.
- RH3004 block-body path: a spanning carrier in the parameter list still withholds the fix. It is a rare class, and the parameter list is code the fix lays out, not code it moves. Alternative: lay it out as RH3004-011 does on the expression-body path, which would be new visible output.
- RH3004 block-body path: a first statement that starts behind the `*/` of a comment spanning lines still withholds the fix. Its line would set the shift while keeping its column, and the case is rare. This applies whether the comment opens on the brace line or on a line of its own; the latter was already withheld, under the old condition 2.
- A whitespace-only raw content line moves with the literal, loses at most its whitespace on a left shift, and an empty one stays empty, as the formatter's `RawStringLineShifts` writes no edit for an empty line. In RH3004 such a line does not count for the leftmost line. The literal keeps its value in every variant. Alternative: count it at the column where its whitespace ends, as FMT-PIPE-035 does for its can-keep check. That differs only when the line holds less whitespace than the closing quotes, and then could force another shift for the whole block.
- A tab in front of a raw-string line that moves withholds both fixes, through their existing tab check. Alternative: write spaces in front of the tab.
- RH7004 adopts no `#`-line condition like RH3004-008 condition 1. The document-wide hiding-carrier guard, SHARED-FIX-012, already applies to every fix, and RH7004 already moves directive lines.
- RH3004-008 condition 1 is unchanged.

## Follow-up candidates

- Already recorded in `00-lead.md` (decision 1): the ordering fixes RH7102, RH7103, RH7107, RH7108, RH7109 and a shifted member holding a string or comment spanning lines, with `01-spec-author.md` question 3 as the question. Nothing new.
