Role: spec author
Commit: 9f3a505
Verdict: spec written

Repair round 1: the three findings of `08-spec-checker.md`. Each was reproduced with `scripts/apply-fix.sh` under LF and CRLF before the text was changed. No requirement's normative sentence, no example, and no visible output changed, and the change doc needed no amendment. The prompt carried no intended fix or hoped-for verdict.

## Changed requirements

- Finding 1, `documentation/rules/RH5127.md`: the last sentence of *How to fix it* is removed. It described a corner case, which a rule page does not carry; RH5127-004 states it.
- Finding 2, FMT-BREAK-061 — clarified (`Why`): RH5102, RH5109, and RH5127 report neither layout the phase writes. Of the lists such a line break wraps, they report one only when two elements share a line, so a list with one element is not reported. The claim that the fix joins the line break is dropped.
- Finding 3, FMT-BREAK-012 — clarified (`Why`): "none of them spanning lines" added. RH5102 and RH5109 report such a list as well when an element spans lines, so the old wording was wrong for them too; the condition is now that of RH5102-001 and RH5109-001.

Corrected with them, because they claim too much in the same way:

- FMT-BREAK-012, last sentence of `Why`: the rules "check this layout" instead of "report a wrapped list with another layout". RH5127 and RH5126 are silent on `[A( // c⏎1, 2)]`, and RH5102 on `F(int⏎.MaxValue, 1)`.
- RH5127-001, `Why`: RH5126 and RH5118 decide whether a line break next to a parenthesis is reported, instead of "report those". RH5126 is silent on `[A( // c⏎1, 2)]`.

The change doc, RH5126, the non-goals, the RH5126 page, the package README, and `sdd/README.md` were searched for the three statements; none repeats one.

## Examples for the tests

_None._ No example changed.

## Examples checked

No spec example changed; these inputs check the changed sentences. All 25 fixtures compile (`scripts/compile-fixture.sh`).

`scripts/apply-fix.sh RH5127`, and `--diagnostics-only` for RH5126, which reports none of them:

| Input | RH5127 | Fix |
|---|---|---|
| `[A(int⏎.MaxValue)]` | not reported | |
| `[A(int⏎.MaxValue, 1)]`, `[A(int.⏎MaxValue, 1)]`, `[A(1, int⏎.MaxValue)]` | reported | one line |
| `[A(int⏎.MaxValue, 1,⏎2)]` | reported | one argument per line |
| `[A(int⏎.MaxValue,⏎1)]`, `[A(int.MaxValue, 1)]`, `[A(int.MaxValue,⏎1)]` | not reported | |
| `[A( // c⏎1, 2)]`, `[A( // c⏎new[]⏎{⏎2⏎})]` | not reported | |
| `[A( // c⏎1, new[]⏎{⏎2⏎})]`, `[A( // c⏎new[]⏎{⏎2⏎}, 1)]`, `[A( // c⏎1, int⏎.MaxValue)]`, `[A( // c⏎1, 2,⏎3)]` | reported | no fix offered |
| `[A("Usage", "CA1801",⏎P = 3)]` | reported | one argument per line |

`scripts/apply-fix.sh --diagnostics-only` for RH5102 and RH5109:

- Reported: `F(1, int⏎.MaxValue)`, `F( // c⏎1, new[]⏎{⏎2⏎})`, `void P(int a, int b = int⏎.MaxValue)`, `void P( // c⏎int a, int b = int⏎.MaxValue)`.
- Not reported: `F(int⏎.MaxValue, 1)`, `void P(int a = int⏎.MaxValue, int b = 2)`, `F( // c⏎1, 2)`, `void P( // c⏎int a, int b)`, `F(int.MaxValue, 1)`, `F(int.MaxValue,⏎1)`.

Test runs:

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"`: 7 passed, 0 failed.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.

## Output questions

_None._

## Internal choices

- FMT-BREAK-061 keeps a sentence on the rules, now for all three. Alternative: go back to the wording of `main`, "No analyzer rule reports either layout", which leaves open whether the list as written is meant.
- The corner case leaves the rule page without a replacement. Alternative: reword it, which `create-rule-doc` rules out.

## Follow-up candidates

None beyond those in `00-lead.md`.
