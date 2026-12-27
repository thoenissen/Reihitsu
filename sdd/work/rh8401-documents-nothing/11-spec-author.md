Role: spec author
Commit: f6fb234
Verdict: change doc written

Repair round 1, decision 8 of `00-lead.md`. This handover supersedes `10-spec-author.md` in everything about RH8401-009 and entry 6 of the change doc. Decision 8 covers the members a to e of `09-auditor.md` and the three members of handover 10.

## Changed requirements

- RH8401-009 — The fix is withheld where another build could read the comments differently — added in this run; rewritten and retitled to decision 8, ID kept
- RH8401-008 — clarified: decides the analyzed build of every document. RH8401-009 names what it adds: the reported comments that document nothing, behind an earlier `/** */` comment or `///` comment with XML, in a document that holds a conditional directive
- RH8401-007 — clarified: its `Why:` says "in a document that holds a conditional directive" instead of "next to"
- RH8401-004 — clarified, as in handover 10; no further change

Change doc: *What*, entry 6 with the two kinds of fixes that `main` offers and the change gives up, the decision, and five alternatives. The rejected alternative that kept every remark in a method body fixable now states why it is wrong. `requirement-ids.txt`, `Uses`, and the rule page need no change.

## Coverage of decision 8

| Member | Part |
|---|---|
| a to d of `09-auditor.md` | (a), the comment holds XML |
| e of `09-auditor.md` | (b), the directive stands next to the remark |
| 1 and 2 of handover 10 | (b) |
| 3 of handover 10 | (a), the directive stands elsewhere |

No uncovered member was found. A remark without XML can only do harm through an earlier documentation comment. That comment is either in the same trivia (part c), or code that a branch holds separates the two, and then the directive that ends the branch stands in the remark's trivia (part b).

## Examples for the tests

RH8401-009, all six examples: four withheld, two offered with their results. `X` is not defined, and `#if !X` marks the branches that the analyzed build compiles. The comments behind code (`M` in the first, third, and fifth example) are the ones that differ in mode `None`.

## Examples checked

The 8 blocks of RH8401-009 and the 7 of entry 6, markup removed, in one directory outside the repository and one run. `scripts/compile-fixture.sh`: 15 compiled, 0 with errors. `scripts/apply-fix.sh RH8401`, LF and CRLF: no parse error, no invalid result, all converged.

- The number of diagnostics equals the marked spans in every block.
- RH8401-009, withheld examples: today every fix is offered (the change).
- RH8401-009, offered examples, and the three before/after pairs of entry 6: the result shown is today's output exactly, and it is not reported again.
- `dotnet build` with `GenerateDocumentationFile`, with and without `X`, before the fix and with every reported comment converted, on the four withheld examples. With `X`, `A`, `B`, `M`, `F`, and `b` lose their summary, and `Old` documents `A`, `B`, and `D` of the third example. The fourth example does not change: it is a safe result that the check gives up.

`main` was not built. That it reports no comment with XML follows from its RH8401-002 and the intake check; that it offers the given-up fixes follows from the unchanged reporting of remarks and from `main` having no such guard.

`scripts/test.sh --project architecture`: 367 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` names RH8401-009, which the tests of this round have to cover.

## Output questions

_None._ See the note for the lead.

Note for the lead: maintainer answers 1 and 2 say that the fix is offered for a comment with XML. Part (a) withholds it in every document that holds a conditional directive anywhere, so the issue's own case, `/// Call it <c>twice</c>` in a method body, has no fix in such a file, also where the directive is far away and the result is harmless. I read this as covered: the inputs violate RH8401 itself and are rare by definition (`sdd/policy.md`, *Code-fix coverage*), and the shared requirements demand withholding where only working out another build could show safety. The change doc's *Decisions* section states the limit next to the answers. The pull request should name it plainly under `Review notes`, together with the two kinds of remarks that lose a fix of `main`.

## Internal choices

- RH8401-009 overlaps RH8401-008 where the reported comment documents a declaration behind an earlier comment in a document with a directive. Both withhold there. The sentence in RH8401-009 names only what it adds, so the code can keep one check of the earlier comment. Alternative: repeat "documents nothing" in the condition, which adds a term without changing a result.
- "Next to" is defined as "between the last code in front of the comment and the next code behind it", with excluded code not counted, because "leading trivia" alone is wrong for a comment behind code in mode `None` (RH8401-006).

## Follow-up candidates

_None._
