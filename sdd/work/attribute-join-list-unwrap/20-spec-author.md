Role: spec author
Commit: 0c14bf04d0d58fa1aaa78876dff90bc0f0998c79
Verdict: text written

Text cleanup after the passing round-2 audit (19-auditor.md, findings 3 and 4; 00-lead.md decisions 22 and 23). My prompt carried no intended fix or hoped-for verdict.

## Changed requirements
- FMT-BREAK-062 — A parameter's attribute lists joined onto its line do not wrap its list — clarified (finding 3). The first bullet of the lambda own-list paragraph no longer reads as a complete list of positions: the removed line break behind an own `param:`/`typevar:` list counts for nothing whatever token stands behind it (a modifier such as `static` or `async`, a return type, another attribute list of the lambda, or the parameter list). Added the modifier example `M([param: A]⏎static (int a) => a, y)` → `M([param: A] static (int a) => a, y)` and the mixed case `M([param: A]⏎[B]⏎(int a) => a, y)`, where the line break behind `[param: A]` is removed, the one behind `[B]` stays (next bullet), and the lambda spans two lines. Output covered by answer 3A (decision 22); no new behavior.
- Change doc `sdd/changes/2026-12/attribute-join-list-unwrap.md`, *Visible output changes* — finding 4: the stale provenance hedge is dropped; the *Before* line now says all four were run on `main` at f487f27 (auditor ran the fourth there).

## Examples for the tests
_None new._ The modifier and mixed cells hold on head (auditor 19 and my probe); tagging them with tests is the auditor's hint, not required.

## Examples checked
- FMT-BREAK-062 modifier and mixed examples: `scripts/format.sh` on a fixture in /tmp/sa20/a gave `M([param: A] static (int a) => a, y);` and `M([param: A] [B]⏎(int a) => a,⏎y);`; a second pass changed nothing. `scripts/compile-fixture.sh`: the `static` and mixed cases compile; the only error is CS4010 on an `async` probe (`Func<int, int>`), which is not a spec example.
- `scripts/verify-text-only.sh --base 95002260 --head worktree`: `TEXT-ONLY PROOF: PASS — base=9500226 head=worktree — 4 changed file(s) (4 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`.

## Output questions
_None._

## Internal choices
- Kept the illustrative token list in finding 3's place but stated the cause first ("whatever token stands behind it"), instead of dropping the parenthetical, so the mixed `[B]` case has a place to be explained.

## Follow-up candidates
_None._
