Role: spec author
Commit: 7c05476
Verdict: change doc written

I worked from the maintainer's answer B to output question 1, as recorded in `00-lead.md`. The prompt carried no intended fix or verdict.

Files:
- change doc `sdd/changes/2026-12/rh5111-fix-guard-span.md` (`Status: Draft`)
- spec diff `sdd/specs/analyzer/RH5111.md`
- no rule page change: `documentation/rules/RH5111.md` does not describe when the fix is withheld (role file, step 4)

## Changed requirements

RH5111-005 — A comment or directive around the `=` keeps the report and withholds the fix — changed.

- The first paragraph, which covers reporting, is unchanged.
- The fix guard now covers only a comment, directive, or excluded code in the trivia from the end of the target's last token through the start of the value's first token: the trailing trivia of that last token, the trivia of the `=`, and the leading trivia of the value's first token.
- A comment, directive, or excluded code anywhere else does not withhold the fix by itself, for every construct kind. That fix is decided as for a construct that holds none: it is withheld only where the formatter refuses the node the fix formats (SHARED-FIX-010, for example FMT-UNSUP-004).
- The sentence about the declarator's leading and trailing trivia is removed.
- The last example (`other`) flips to a fix result.
- New examples: things outside the span that keep the fix (accessor list, initializer, target, excluded code in the value), a comment behind the `;`, and `int /* t */ x⏎= 1;`, which the formatter refuses.
- `Uses` gains FMT-UNSUP-004 and SHARED-FIX-010.

No requirement ID was added or retired. The ledger is unchanged.

## Examples for the tests

RH5111-005: every example block. The new or flipped ones are:
- the `value`/`other` example (`other` now gets the fix)
- the combined example with `P`, `Inner`, `A[...]` and `x`
- the `; // c` example
- the `int /* t */ x` example

These existing tests tagged RH5111-005 assert no fix for a comment or directive outside the span, so their expectations change under this spec. I checked this from their names and the old spec text, not by reading their bodies:
- `VerifyConditionalDirectiveInTheJudgedSpanOrInsideTheValueWithholdsOnlyTheFix`
- possibly `VerifyCommentedPropertyInitializerIsReportedWithoutCodeFix`, `VerifyCommentedAssignmentExpressionIsReportedWithoutCodeFix`, `VerifyCommentedParameterDefaultIsReportedWithoutCodeFix`, `VerifyCommentedAssignmentIsReportedWithoutCodeFix`, and `VerifyDocumentationCommentedAssignmentIsNotOfferedACodeFix`, depending on where their comments stand

All of them are in `tests/Reihitsu.Analyzer.Test/Formatting/RH5111AssignmentsMustHaveProperLineBreaksAnalyzerTests.cs`.

## Examples checked

All fixtures are under `/tmp/rh5111/`, outside the repository.

- "After" results come from a scratch copy, `/tmp/rh5111/repo`, which is not committed. In that copy, `ContainsJoinBlockingTrivia` checks only the trivia between the token in front of the `=` and the token behind it.
- RH5111-005, value/other: `b3/20-example-c.cs` with `apply-fix.sh` on main and on the scratch copy gives `no-fix-offered` (on main and for `value`). `b4/22-other.cs` alone gives `fixed`, 1 iteration, LF and CRLF, and the diff matches the example. Both compile (`compile-fixture.sh`).
- RH5111-005, combined outside-span example: `b3/21-elsewhere.cs` gives `no-fix-offered` on main and `fixed`, 4 iterations (one per diagnostic), LF and CRLF on the scratch copy. The diff matches the example's output exactly, and the input compiles. Each construct's layout equals `format.sh` whole-document output: fixtures 01, 04, 08 and 12 from 01-spec-author, and `b2` from this session.
- RH5111-005, `; // c`: `b3/09-value-trailing-comment.cs` gives `fixed` on both main and the scratch copy, matches, and compiles.
- RH5111-005, `int /* t */ x`: `b3/11-decl-comment-outside-span.cs` gives `no-fix-offered` on both. FMT-UNSUP-004 refuses it, so it is unchanged. It compiles.
- The two unchanged examples (gap comments or `#pragma`, and comments in front of an enum member or parameter) were not rerun. Their text is unchanged, and their outcome is unchanged under B: every withheld construct there has a comment or `#pragma` in a gap.
- Change-doc-only cases:
  - `b2/16-directive-before-name.cs` (a `#pragma` between `int` and `x`): `no-fix-offered` on main, `fixed` on the scratch copy, the same as `format.sh`, and it compiles.
  - The lambda case is fixture 15 from 01-spec-author (`fixed` under B, compiles).
- Boundary checks, not used as examples (all `fixed` under B, each equal to `format.sh`, each compiles):
  - `b2/17` (`#if` in a property's accessor list)
  - `b2/18` (two declarators, a directive inside the first value; 2 iterations, one per diagnostic)
  - `b2/19` (`#if` inside an indexer target)
  - `b5/23` (`x =⏎1 /* c */;`)
  - `b5/24` (a comment in the leading trivia of the target's last token)
- `scripts/test.sh --project architecture`: 282 passed.

## Output questions

_None._ The maintainer's answer B covers every change the change doc lists.

The directive-between-type-and-name case and the property-accessor `#if` case are not among the neighbours 1a–1f shown in 01. Both fall under B's wording, "anywhere else, the fix is offered wherever the formatter formats the construct", and their results are the formatter's.

## Internal choices

- I stated the guard by token boundaries: the end of the target's last token to the start of the value's first token, the gaps the fix joins. I did not list positions. The alternative was a list of positions per construct kind.
- I removed the declarator-trivia sentence and did not keep a second local guard. FMT-UNSUP-004 refuses every comment there, via SHARED-FIX-010, and directives are always leading trivia, so a directive there is in front of the name, where `b2/16` shows the formatter handles it. The alternative was to keep the local guard.
- The guard keeps the gap behind the `=` even though FMT-UNSUP-020 already refuses it through SHARED-FIX-010. The maintainer's answer names both gaps, and stating both keeps the requirement self-contained. The alternative was to state only the gap in front of the `=` and point to FMT-UNSUP-020 for the other.
- I retitled RH5111-005 (same ID) to match the narrowed scope.

## Follow-up candidates

**RH5111 / formatter — an `#if` inside an indexer target re-indents the active branch and the `]`.** This case is outside the run's issue, which concerns the fix guard and not the formatter's layout. With B, the fix now reaches it, and it gives exactly what whole-document formatting gives.

Input:
```csharp
class C
{
    int[] A = new int[2];

    void M()
    {
        A[
#if DEBUG
            0
#else
            1
#endif
        ]
            = 1;
    }
}
```

Real output (`format.sh`, and the RH5111 fix under B):
```csharp
class C
{
    int[] A = new int[2];

    void M()
    {
        A[
#if DEBUG
            0
#else
          1
#endif
          ] = 1;
    }
}
```

Why it looks wrong: the active `1` moves to column 10, out of line with the excluded `0` (column 12), and `]` moves to column 10.

Readings:
- (a) keep this output.
- (b) leave the bracket argument lines in their columns and join only `] = 1`:
```csharp
        A[
#if DEBUG
            0
#else
            1
#endif
        ] = 1;
```
Recommendation: (b), but I did not investigate it. It is a rare shape, a directive inside an element access argument list, and it may also fall under "leave as written".
