Role: spec author
Commit: 737a303
Verdict: spec written

The change doc `sdd/changes/2026-12/header-element-diagnostics.md` is `Accepted` and records the five answers under `Decisions`. The prompt carried no intended fix and no hoped-for verdict.

## thoenissen/Reihitsu#2252

### Changed requirements

None since `01-spec-author.md`; answer 1 is what RH5114-001 to RH5114-003 already say. The change doc records the answer.

### Examples for the tests

As in `01-spec-author.md`: RH5114-001, RH5114-002, RH5114-003.

### Examples checked

No example changed.

### Output questions

_None._

### Internal choices

- `namespace N; /* c */ using System;` (visible output change 4) was not shown to the maintainer. The change doc records it as covered by answer 3, whose reason names RH5114's treatment of a comment and gives only one output. Alternative: ask it separately.
- A missing semicolon between two using directives: no requirement, as decision 4 of `00-lead.md` states.

### Follow-up candidates

_None_ beyond those in `00-lead.md`.

## thoenissen/Reihitsu#2251

### Changed requirements

- SHARED-ATTR-031 — A list of the file is also compared with the directive in front of it — changed since `01-spec-author.md`: names a list that ends the file, with an example; the `Why:` states what happens to a comment between two lists, with an example that neither rule reports (amendments 1 and 2)
- SHARED-ATTR-032 — The separate-line fix breaks the line in front of a list behind a directive — changed since `01-spec-author.md`: the fix writes nothing behind a list that ends the file, with an example (amendment 1)

Answers 2 to 4 are otherwise what the requirements already say. Rule pages of RH5501 and RH5503: *How to fix it* has the text of answer 5 (amendment 3).

The change doc also gained the list that ends the file, the unchanged neighbours of questions 2 and 3 (`using System; [Obsolete]`, and a comment behind a list), and the whole class of lists that lose today's fix (decision 3 of `00-lead.md`).

### Examples for the tests

As in `01-spec-author.md`, and the new ones: the list that ends the file (SHARED-ATTR-031, SHARED-ATTR-032) and `[assembly: …] /* c */ [module: …]`, which is not reported (SHARED-ATTR-031). The change doc's example of answer 4 shows later lines that keep their columns (SHARED-ATTR-032).

### Examples checked

`scripts/compile-fixture.sh` and `scripts/apply-fix.sh` for RH5501, RH5503, RH5505, and RH5104, under LF and CRLF. The new behavior is not built.

- SHARED-ATTR-031 and SHARED-ATTR-032, list that ends the file, with and without a final line break: compiles; not reported today. The output shown compiles and is not reported.
- SHARED-ATTR-031, comment between two lists: compiles; RH5501 and RH5503 report nothing, as shown; RH5104 reports the comment and its fix moves it above the line.
- Change doc, `[assembly: …] /* c */ class C` and `using System; [Obsolete]`: compile; not reported by RH5501 and RH5505, as shown. The first was run behind a `using System;` line, which its short form needs.
- Change doc, the example of answer 4: input and output compile; neither is reported today.

### Output questions

_None._

### Internal choices

- The silence for a comment between two lists is an example of SHARED-ATTR-031, not of SHARED-ATTR-005, because 031 draws the boundary between the two gaps. Alternative: an example in SHARED-ATTR-005.

### Follow-up candidates

_None_ beyond those in `00-lead.md`.

## Whole run

- `scripts/lane-check.sh behavior-change --head worktree`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` names SHARED-ATTR-031 and SHARED-ATTR-032, which have no test yet.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"`: 7 passed.
- No diagnostic or code-fix text changes.
