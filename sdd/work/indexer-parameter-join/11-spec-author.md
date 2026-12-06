Role: spec author
Commit: 6f218e9
Verdict: spec written

This is the text repair after the passing audit. It covers findings 1, 2, and 3 of `10-auditor.md`; finding 4 is the cleaner's. My prompt carried no intended fix, suspected cause, or hoped-for verdict. I derived each correction from the code (`LineBreakListRewriter.VisitBracketedParameterList`, `CanSafelyCollapseInteriorList`) and from probes. I did not copy the auditor's suggestions. No requirement demands anything new of the code, and no code or test changed. Fixtures are under `/tmp/sa11/`, outside the repository.

## thoenissen/Reihitsu#1889

### Changed requirements

- FMT-BREAK-058 — An indexer's parameter list is joined onto one line — clarified (finding 1).
  - **Trigger.** The code joins when `LineBreakDetection.IsMultiLine(list)` holds, that is, when `[` and `]` are on different lines, and neither condition refuses. The statement now says the same: "whose `[` and `]` are on different lines". It names what counts as explanation: two parameters that start on different lines, a line break behind `[` or in front of `]`, or a line break inside a parameter, also where every parameter starts on the `[` line (`int this[byte a, byte b = byte⏎.MaxValue]`). It states the other side of the condition: `[` and `]` on one line, nothing to join. It also says that a line break inside a parameter is joined by the requirement that owns its gap (here FMT-BREAK-019), not by FMT-BREAK-058.
  - **Removed gloss.** The narrowing gloss "multi-line as FMT-BREAK-012 counts it — two of its parameters start on different lines" is gone.
  - **Examples moved.** The one-pass example and the extension-block/partial example moved from under FMT-BREAK-012 to the end of FMT-BREAK-058, unchanged. The one-pass caption now adds "also where every parameter starts on the line of the `[`".
  - **`Why` narrowed (finding 2).** It no longer says the fix joins every list that a spanning parameter keeps split. The fix joins where the parameter spans lines only through line breaks in trivia, and is withheld where a token inside it spans lines, such as a multi-line raw string (RH5419-004).
- FMT-BREAK-012 — example caption only. The indexer wrapped only behind `[` is now credited to FMT-BREAK-058 ("is joined, by FMT-BREAK-058"). Under the corrected trigger, FMT-BREAK-058 joins that list, and the output is the same. The statement is unchanged: "where FMT-BREAK-058 does not join it" is correct once FMT-BREAK-058 states its real trigger.
- SHARED-DIAG-010 — clarified (finding 2), statement and `Why`. The fix is offered or withheld as RH5419-003 and RH5419-004 decide. It is withheld for a comment, a directive, or disabled text, and also for a parameter that spans lines through a token whose text spans lines (a multi-line raw or verbatim string). It is offered, and joins the list, where the parameter spans lines only through trivia line breaks.
- RH5419-003 — clarified (`Why` only, finding 2). The same narrowing, pointing at RH5419-004 for the literal case. The normative sentence is unchanged.
- Change doc `sdd/changes/2026-12/indexer-parameter-list-join.md`:
  - *What*, first sentence: now uses the bracket trigger (finding 1).
  - *What*, last paragraph; *The guard covers the whole list*; *RH5419 keeps reporting…*; and the 7(b) entry under *Alternatives considered*: all narrowed as for finding 2.
  - *Visible output changes → Code fixes* (finding 3):
    - The lead-in now says "three fixes".
    - A new RH5404 block (input, before, after).
    - The "do not report" sentence no longer names RH5404.
    - The provenance sentence names `main` 6e1f798 for RH5404's *before*.
  - *Decisions → Code fixes that format an indexer*: a sentence saying that RH5404 follows FMT-BREAK-058 through RH5404-003, for the same reason as RH5110.

### Examples for the tests

There are no new requirement examples. The two moved FMT-BREAK-058 examples are textually unchanged, and the tests already tagged FMT-BREAK-058 cover them. The RH5404 result in the change doc has no test (the auditor noted this). Adding one is not text work. The lead decides whether the test implementer adds it.

### Examples checked

- **Finding 1, trigger.** `/tmp/sa11/t` holds `int this[short a, short b⏎]` (only a break in front of `]`), `int this[byte b = byte⏎.MaxValue]` (one parameter, a break inside it), and `int this[int a, int b = 1 +⏎2]`. I ran `scripts/format.sh` on it three times. The first two are joined onto one line, the third keeps one parameter per line with `+ 2` wrapped, and passes 2 and 3 are byte-identical. This matches the new statement.
- **Finding 2, RH5419 fix.** `scripts/apply-fix.sh RH5419` results, the same under LF and CRLF:
  - `/tmp/sa11/r1`: raw string `"""⏎x⏎"""`, `no-fix-offered`.
  - `/tmp/sa11/r3`: interpolated raw string, `no-fix-offered`.
  - `/tmp/sa11/r2`: `1 +⏎2`, `2 fixed`, result `int this[int a, int b = 1 + 2] => a;`.

  All three compile (`scripts/compile-fixture.sh`).
- **Finding 3, RH5404.** `scripts/apply-fix.sh RH5404 /tmp/sa11/f4`, LF and CRLF, `2 fixed`:
  - At HEAD the result is `{⏎    int this[int a, int b] => a;⏎}`.
  - In a temporary worktree at `main` 6e1f798 (since removed), the result is `{⏎    int this[int a,⏎             int b] => a;⏎}`.

  Input, before, and after all compile (`scripts/compile-fixture.sh /tmp/sa11/f4c`).
- `scripts/test.sh --project architecture`: 282 passed, 0 failed.

### Output questions

_None new about intended behavior._ One point for the lead under `squad/repairs.md`: the RH5404 entry adds a visible output change to the accepted change doc. The maintainer's answer 4A named RH5417 and RH5110. The RH5404 result follows from the unchanged RH5404-003 and FMT-BREAK-058 in the same way, and the built code already produces it. I recommend treating it as covered by 4A. If the lead thinks it needs its own question, the change doc's RH5404 block (input, before, after) is ready to ask as it stands.

### Internal choices

- **Wording of the RH5419 boundary.** I stated it by cause: line breaks in trivia, which the fix removes, against a token whose text spans lines, which it cannot remove. The alternative was to name only "a multi-line literal". The cause covers interpolated raw strings too (probe r3).
- **FMT-BREAK-058 trigger.** I stated it as the code decides it (`[` and `]` on different lines). Each line break inside a parameter is assigned to the requirement that owns its gap. The alternative was the auditor's "two parameters start on different lines or a parameter spans lines as written". That misses a break behind `[` or in front of `]` with one-line parameters, which the code also joins.
- **FMT-BREAK-012 example kept in place.** Its indexer that only a comment keeps split still belongs to FMT-BREAK-012's layout, so the example stays there. Only the caption credits the join of the second indexer to FMT-BREAK-058.

### Follow-up candidates

_None new._

## thoenissen/Reihitsu#2123

The same requirement and change doc as #1889. Findings 1 and 3 apply here and are repaired above. Finding 2 concerns RH5419 only.
