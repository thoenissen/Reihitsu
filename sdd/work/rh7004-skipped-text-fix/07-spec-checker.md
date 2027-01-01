Role: spec checker
Commit: 8e6379d
Verdict: findings

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/analyzer/RH7004.md`, RH7004-009, first bullet, last sentence | The sentence says skipped text in the trivia of any token outside the using declaration "does not withhold the fix", and that text between two moved statements moves with its line. One input with such text gets no fix (below). The requirement's own condition is false there, but the sentence claims the outcome without limit (`sdd/README.md`, *Spec format*, *Claim only what is verified*). | spec author |

Input for finding 1 (`scripts/apply-fix.sh RH7004`, LF and CRLF: `no-fix-offered`):

```csharp
class C
{
    void M(System.IDisposable a)
    {
        System.Action x = () =>
#pragma warning restore RH7004
        {
            using var o = a;
            o.ToString();
#pragma foo
            ,
            o.ToString();
        };
        x();
    }
}
```

Without the `#pragma warning restore RH7004` line the same input is `fixed`. Without the `#pragma foo` and `,` lines it is `fixed` too. This is the first follow-up candidate of `00-lead.md`; the skipped `,` is not in the trivia of the using declaration, so the condition 332784f adds does not see it. Which other condition withholds the fix was not examined, and the input was not run on `main`.

## Checked
1. Change doc: ok. One clarifying requirement for a refusal of a rare class, recorded in the rule's spec (`sdd/policy.md`, *Code-fix coverage*); no change doc, as decision 2 of `00-lead.md` states. No visible-output list to answer.
2. Specs match the diff: finding 1. Otherwise ok: the production condition is the one RH7004-009 states. `apply-fix.sh`, LF and CRLF, on the marked example blocks of RH7004-009: the four "other side" and Fix All outputs equal the spec's blocks by their diffs; the refused blocks get no fix (for the block with `M` and `N`, the run stops at the first, and `N` is covered by `SkippedTextInFrontOfACommaOfTheDeclarationWithholdsTheFix`). Skipped text in front of `using`, 12 tokens that parse, as first and as second statement: all `fixed`.
3. IDs: ok. RH7004-009 is the next free number, inserted at its sorted position; no line removed or moved.
4. Code owners: ok. Header owners unchanged; `Uses` gains FMT-UNSUP-027, which the text references; `SpecConsistencyTests` are in the architecture run below.
5. User documentation: ok. `documentation/rules/RH7004.md` is unchanged and needs no note about the withheld fix; its `Correction` is not affected by the diff.
6. Open questions: ok. Skeptic and spec author name no output question; both follow-up candidates are under `Follow-up candidates` in `00-lead.md`, neither is in the spec.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 375, Skipped: 0, Total: 375`.
8. Tags: ok. The 21 test methods of the new class carry the tags the tables of `03` and `05` name; `GetFixAllScenario` runs under the base class's tags; RH7004-009 is tagged on all 21.
9. Leftovers: ok. `sdd/work/` holds only `rh7004-skipped-text-fix`.

No intended fix, suspected cause, or hoped-for verdict came with the prompt.
