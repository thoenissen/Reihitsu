Role: spec checker
Commit: 10b8f1d
Verdict: findings

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/analyzer/RH7004.md`, RH7004-009, Fix All paragraph, second clause | "the text is no reason to leave a using declaration that does not hold it uncorrected" promises an outcome for a declaration that does not meet the condition. In the input below, `o` does not hold the skipped text (`p` does) and gets no fix; without the `#pragma foo` and `,` lines it is fixed. The paragraph in front of the clause says the requirement leaves such an input unspecified outside its examples (`sdd/README.md`, *Spec format*, *Claim only what is verified*). | spec author |

Input for finding 1 (`scripts/apply-fix.sh RH7004`, LF and CRLF: `no-fix-offered`, for both diagnostics):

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
            using var p = a;
#pragma foo
            ,
            o.ToString();
        };
        x();
    }
}
```

- The same with `)` in place of `,`: `no-fix-offered`.
- Without the `#pragma foo` and `,` lines: `fixed`, both declarations.
- Without the `#pragma warning restore RH7004` line: `o` is fixed and `p` stays, which agrees with the clause.

Fix All was not run on this input on its own; no single fix is offered for either diagnostic. Which condition withholds the fix of `o` was not examined, and the input was not run on `main`.

## Checked
Since `07-spec-checker.md`, only RH7004-009 changed; `git diff 8e6379d HEAD -- src tests` is empty.

1. Change doc: ok. The repair changes wording only; no intended behavior changes.
2. Specs match the diff: finding 1. The subject of finding 1 of `07` is repaired: the first bullet now says what does not meet the condition, and the coverage sentence leaves its input unspecified. That text in front of the declaration belongs to the token in front of it was tried for `\`, `$`, a backtick, and `)` in front of `using` (Roslyn 5.13.0 tree: trailing trivia of the `;` in front; none in the declaration).
3. IDs: ok. The repair does not touch `requirement-ids.txt`.
4. Code owners: ok. Header unchanged; `SpecConsistencyTests` are in the architecture run below.
5. User documentation: ok. Unchanged since `07`.
6. Open questions: ok. `08` names no output question and no new follow-up candidate.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   375, Skipped:     0, Total:   375`.
8. Tags: ok. Tests unchanged since `07`; the requirement's ID, normative sentence, and examples are unchanged.
9. Leftovers: ok. `sdd/work/` holds only `rh7004-skipped-text-fix`.

No intended fix, suspected cause, or hoped-for verdict came with the prompt.
