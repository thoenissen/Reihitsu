Role: test implementer
Commit: 5fc6db8 (tests)
Verdict: tests written, one output question open

The three disputed tests assert what the requirements decide, and all nine cases that were red have been updated. One value is not decided by the specs: the blank line below `/** a */ // b` moved off the brace of a type or an enum (*Open output question*). No test asserts it.

The prompt and `00-lead.md`, decision 9, name an expected result for RH5419 (the fix is offered). I derived it from RH5419-004 and FMT-DOC-014 independently; it agrees.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `OrderByClauseLayoutTests.DocumentationCommentBehindACommaStaysThereInEveryDocumentationMode` (was `...DependsOnTheDocumentationMode`), 4 rows | FMT-BREAK-075, FMT-DOC-003, FMT-DOC-014 | `AssertRuleResult` | green |
| `RH5022...FormatterTests.VerifyFormatterRemovesBlankLineBelowOrdinaryCommentThatFollowsDocumentationComment`, 5 rows | FMT-BLANK-007, FMT-BLANK-012, FMT-DOC-001, FMT-DOC-002, FMT-DOC-003, FMT-DOC-014, SHARED-BLANK-010 | `VerifyFormatter` | green |
| `RH5419...AnalyzerTests.VerifyFixIsOfferedForADocumentationCommentInsideAWrappedListTheFormatterPutsOnOneLine`, 2 rows | RH5419-004, FMT-DOC-014 | `VerifyEachCodeFixWithEndOfLine` | green |
| `RH5419...AnalyzerTests.VerifyFixIsWithheldForADocumentationCommentInsideAWrappedListTheFormatterKeepsOnSeveralLines`, 2 rows | RH5419-004 | `VerifyNoCodeFixIsOffered` | green |

What changed, and what decides it:

- **OrderBy.** `y, /** c */ -y` is unchanged (FMT-BREAK-075 states it); `y, /// c` with the ordering below keeps the comment behind the comma and wraps, because comment and line break share the gap. The two rows without parsing keep their values. The summary of `ClauseInAHoleThatCannotHoldALineBreakIsUnchanged` said that a documentation comment wraps the clause elsewhere; corrected, its assertions are untouched.
- **RH5022.** Behind the brace of the class and the enum the comment starts its own line (FMT-DOC-001), `/* a */` in front of it stays behind the brace (FMT-DOC-002), and no blank line goes above it (FMT-BLANK-012). The array, accessor-list, and method-body parts are unchanged.
- **RH5419.** `int this[` / `int a, /** c */ int b] => a;` moved to the test for the offered fix, with the fixed text `int this[int a, /** c */ int b] => a;`. The test for the withheld fix now has the other side of the condition: `int this[int a, /** c */` / `int b] => a;`, where the line break between two parameters stays.

Assertions dropped: in the RH5022 test, the blank line below the comments of the class and the enum is gone from the input, and with it the RH5022 markup there and the assertion that the formatter removes it. The reason is the question below. The three other braces of the same test still assert the removal.

## Open output question

**Formatter · blank line below a comment moved off the opening brace, when an ordinary comment follows it on its line**

Input:

```csharp
class C
{ /** a */ // b

    int _a;
}
```

Before (`main`, as the old test asserted):

```csharp
class C
{ /** a */ // b
    int _a;
}
```

After, A (recommended):

```csharp
class C
{
    /** a */ // b
    int _a;
}
```

After, B (what the branch does now; checked with the CLI):

```csharp
class C
{
    /** a */ // b

    int _a;
}
```

Why A: RH5022 reports that blank line in the input, and `main` removes it.

Neighbours, the same under A and B: `{ /** a */` without the second comment loses the blank line; `/** a */ // b` that the author wrote on its own line keeps it.

The two readings:

- For A: FMT-BLANK-007 removes every blank line below a comment that stands behind the brace on its line, and `sdd/changes/2026-12/rh5022-comment-behind-brace.md` names `{ /** a */ // b` for it.
- For B: FMT-BLANK-007 keeps the blank line below a comment on a line of its own, which this comment is once FMT-DOC-001 has moved it, in an earlier phase. FMT-BLANK-010 reads the lines the output keeps, though it says so for region directives only. RH8302-002 does not count the line as one behind a documentation comment.

It holds for all five comment forms of the test, in a class and in an enum. `rg` for `{ /** ... */` followed by another comment finds nothing in `src/`; Scruffy was not searched. No code is damaged under B. Once it is answered, put the blank line back into the class and the enum of the RH5022 test, with the answered output.

## Not covered, and why

- No new matrix, as the task states. The twin positions are in `05-test-implementer.md`.

## Commands

All in Release, on the final tests:

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~OrderByClauseLayoutTests"`: 76 passed
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5022OpeningBraceMustNotBeFollowedByBlankLineFormatterTests|FullyQualifiedName~RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzerTests"`: 159 passed
- `scripts/test.sh --project architecture`: 367 passed

## Follow-up candidates

_None._
