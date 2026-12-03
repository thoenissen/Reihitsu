Role: spec author
Commit: ba93194
Verdict: spec written

Repair round 2 for the auditor's finding 1 on thoenissen/Reihitsu#1636 (`13-auditor.md`), as the lead decided in `00-lead.md` (Decisions taken, row 11). The prompt carried no suspected cause or hoped-for verdict beyond that decision.

## Changed requirements

- RH5110-006 — A declaration with a comment in front of its first token on that token's line is not reported — added. Cause, in syntax-tree terms: the declaration's first token has a comment of any kind in its leading trivia with no line break between the comment and the token (a comment on the token's line in front of it, including a multi-line comment that ends there, SHARED-BLANK-002). It applies to every kind RH5110-001 names and to every clause of that declaration, including one on the header line. Not covered, and still reported and fixed: a comment on a line above the first token, a comment behind the first token, and a comment in front of a later token (`[Obsolete]` ⏎ `/* e */ void N<U>()`; the first token is `[`). A nested declaration is judged by its own first token.
- RH5110-001 — clarified: one sentence points to RH5110-006. `Uses` gains SHARED-BLANK-002, SHARED-FIX-001, and SHARED-FIX-005, which RH5110-006 cites.
- Change doc `sdd/changes/2026-12/extension-block-layout.md`: `Affected requirements` names RH5110-006, *What* has a bullet for it, and *Decisions* has a new section, *RH5110 does not report a declaration behind a comment on its line*, with the extension-block input, the formatter's output, and the rejected alternatives (a refusal for the block alone; reporting without a fix).
- The rule page `documentation/rules/RH5110.md` is unchanged. This narrows the report for a rare case, and the role file keeps that off the page.

## Examples for the tests

RH5110-006, three examples:
1. The not-reported block: a class, a method with `/** d */`, a method behind a multi-line comment that ends on its line, and an extension block.
2. The reported block with its fixed result: a comment behind the first token of a class and of a method, a comment in front of `void` behind `[Obsolete]`, and a comment on the line above `extension`.
3. The nested pair: a class that is not reported, holding a method that is reported and fixed alone.

The test implementer should split example 1 into one not-reported test per owner kind, so the extension block and at least one other kind are pinned. The auditor's fixtures also show the cause holds for struct, interface, record, union, delegate, and local function through the same `AnalyzeConstraintClauses`.

## Examples checked

Fixtures are under `/tmp/claude-0/-home-user-Reihitsu/6944096b-d9bc-531f-b1a8-5464fb1a32e4/scratchpad/sa14/`. `scripts/compile-fixture.sh` on `ex/`: every input and output compiles (5 of 5).
- RH5110-006 example 1 (`ex/neg/n.cs`). `apply-fix.sh RH5110` gives `no-progress (2 iterations)` today under LF and CRLF, which is the finding. After the change it must be `no-diagnostic`; that is not built yet. `scripts/format.sh` puts each clause one level deeper than the comment's line. That is FMT-INDENT-017, and the reason the declaration is refused.
- RH5110-006 example 2 (`ex/pos/p.cs` → `ex/posout/p.cs`). `apply-fix.sh RH5110` gives `fixed` under LF and CRLF, with the example's diff. Its output (`ex/posout`) gives `no-diagnostic`. `format.sh`, run twice on a copy, gives the example's output, except for the final line break of the file. That is today's whole-document behavior and is not part of the example.
- RH5110-006 example 3 (`ex/nest/d.cs`). Today the class is reported too, so `apply-fix.sh` gives `no-progress`. The method's fix alone was checked on the analog `ex/nest2/d.cs` (`/* c */ class D` without type parameters): it gives `fixed (1 iteration)` with the method laid out as in the example. The example's result needs the change to be built.
- Further probes, today's behavior:
  - `refused/f.cs`: the formatter's output for a block behind `/* c */`, reported with `no-progress (1 iteration)`.
  - `edge/a.cs`: `[Obsolete]` ⏎ `/* c */ void M<U>()` is fixed in 1 iteration.
  - `token/t.cs` (`int _a; void M<U>() where …`) is fixed in 1 iteration. A token in front of the first token is not part of the class.
  - `edge/b.cs`: `{ /* c */ class C<T> where …`. The comment is the `{`'s trailing trivia, not the first token's leading trivia, so the case is not refused. It is fixed in 1 iteration.
- `scripts/test.sh --project architecture`: 281 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`: `RH5110-006: no test covers it`. The test implementer's tagged tests clear it.

## Output questions

_None._ Lead decision 11 decides the refusal: not reporting a rare input class puts nothing in question (`maintainer.md`). For the other owner kinds, an input such as `/* c */ class C<T> where T : class` is no longer reported. The PR names this class under Review notes.

## Internal choices

- I put the refusal in the change doc under *What* and *Decisions*, not as a numbered entry under *Visible output changes*. An entry there would put it in question (`maintainer.md`), and decision 11 says it is not. Alternative: list it as change 8.
- I stated the cause as the first token's leading trivia, not as "the line starts with a comment". That covers a multi-line comment that ends on the token's line, which SHARED-BLANK-002 says does not start that line. It also excludes a comment in the previous token's trailing trivia (`{ /* c */ class`), which converges today.
- I did not change the column anchor of RH5110-001 to the line start. Decision 11 chose refusal.

## Follow-up candidates

_None._
