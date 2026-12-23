Role: spec author
Commit: 2988e67 (no code differs from `main` at dedcf31)
Verdict: shape question

No spec, change doc, or page is changed yet. The answer to the one question below decides whether the run writes a clarification (A) or a behavior change with a change doc (B).

## Changed requirements

_None yet; `Internal choices` names what each answer changes._

## Examples for the tests

_None yet._

## Examples checked

| What | Command | Result |
|---|---|---|
| Input of question 1 | `scripts/compile-fixture.sh` | compiles |
| Before / After A of question 1 | `scripts/format.sh` on `main` | the output shown |
| Idempotency on the 12 other fixtures | `scripts/format.sh` twice | the second run formats 0 files |
| After B of question 1 | `format.sh` of a throwaway copy of the repository outside it, whose conversion puts the comments on the created `;` | the output shown; it compiles |
| Fix results | `scripts/apply-fix.sh` for RH3202, RH3203, RH3205, RH3206, RH3207, RH3208 on the same shapes | the comment stands behind `}` in every one |

## Output questions

**1 · Formatter, and the fixes of RH3202, RH3203, RH3205, RH3206, RH3207, RH3208 · A comment behind the `;` of an expression body that becomes a block**

Input:
```csharp
class C
{
    int Get() => 42; // why

    void Run() => Sum(1,
                      2); /* a */ // b

    int Sum(int a, int b) => a + b; /* c */ int _x;

    int Next() => 1;
    // about Last
    int Last() => 2;
}
```

Before (`main`): the output of A.

After, A (recommended): unchanged from today, the comment stays at the end of the member.
```csharp
class C
{
    int Get()
    {
        return 42;
    } // why

    void Run()
    {
        Sum(1,
            2);
    } /* a */ // b

    int Sum(int a, int b)
    {
        return a + b;
    } /* c */

    int _x;

    int Next()
    {
        return 1;
    }

    // about Last
    int Last()
    {
        return 2;
    }
}
```

After, B: the comment moves into the block, onto the line of the statement.
```csharp
class C
{
    int Get()
    {
        return 42; // why
    }

    void Run()
    {
        Sum(1,
            2); /* a */ // b
    }

    int Sum(int a, int b)
    {
        return a + b; /* c */
    }

    int _x;

    int Next()
    {
        return 1;
    }

    // about Last
    int Last()
    {
        return 2;
    }
}
```

The answer covers every member that becomes a block — methods, constructors, finalizers, operators, conversion operators, and local functions; this list is complete. The other side is the same under A and B: `// about Last` on its own line stays above the next member, and a comment behind the `;` of a property, an indexer, or an accessor stays there, because those keep their expression body.

Why A: the comment ends the whole member in the input and still ends it in the output, the same way `int P { get { return _v; } } // c` becomes `int P => _v; // c`, and nothing changes for existing users.

*(End of the text for the maintainer.)*

Why it is open: two unchanged statements read against each other, and the issue names the case as an output question.

- For A: FMT-STRUCT-026 says the trailing trivia of the `;` "moves to the created `}`". `sdd/changes/2026-10/phase-tree-round-trip.md` (Accepted, `Decisions`) says the same in a passage marked amended. That passage is not recorded as an answer to an output question: the doc's list of the maintainer's later answers does not name it.
- For B: FMT-STRUCT-006 says the comment "MUST be carried into the block"; FMT-PIPE-013, which covers "the block body of an expression-bodied member", says "a comment behind the statement stays behind it".

## Facts behind the question

**Specs and change docs that show `} <comment>` for this conversion**

- FMT-PIPE-010 (`GetValue() => _value; /* c */`), SHARED-FIX-007 (two RH3202 examples with `/* c */`), SHARED-AFTERBRACE-002 (three RH3208 examples).
- `2026-11/fix-line-end-as-formatter-writes.md`, `2026-12/shared-line-break-owner.md`, and `2026-12/moved-statement-column.md` show it in outputs of changes the maintainer answered. Each question was about something else (end-of-line whitespace, member separation, a statement's column). Decision 2A in `shared-line-break-owner.md` says of a comment in the gap between two members that it "stays behind the code in front of it".
- No spec or change doc shows `return …; <comment>` as the result of this conversion.

**Tests that pin the placement.** Found by running the whole formatter and analyzer projects on the throwaway B copy: 2 of 13,360 formatter cases and 51 of 17,865 analyzer cases fail (37 analyzer methods). The other test projects were not run on it.

- `StructuralTransformSeparatorTests.CreatedCloseBraceOfAConvertedBodyTakesTheSemicolonsTrailingTrivia` (FMT-STRUCT-026)
- `ReihitsuFormatterNodeTrailingLineEndTests.WhitespaceBehindADelimitedCommentBehindAConvertedMethodIsRemoved` (FMT-PIPE-010)
- `VerifyCommentTrailingTheSemicolonSurvivesFix` in the analyzer tests of RH3205, RH3206, RH3207, and RH3208: the issue's shape itself; none names a requirement
- `RH3202…AnalyzerTests.FixRemovesWhitespaceBehindADelimitedCommentBehindTheConvertedMethod`
- `RH3202…SharedLineTests`: 8 methods — `VerifySpecificationExampleOfASharedLineAcrossAComment`, `VerifySpecificationExampleOfAnOrdinaryAndADocumentationCommentInOneGap`, `FixSeparatesTheMemberBehindTheConvertedMethodAcrossACommentThatStaysBehindTheClosingBrace`, `FixSeparatesAcrossACommentInTheGapOnALineThatBeginsWithACommentAndAMember`, `FixSeparatesAcrossACommentInTheGapOnATabIndentedLineWithTheTab`, `FixKeepsTwoCommentsInTheGapBehindTheClosingBrace`, and the two `FixKeeps…WithoutDocumentationParsing`
- `RH3203…AnalyzerTests`: `VerifyFixSeparatesAConstructorFromAFieldBehindItAcrossAComment`, `FixAllOfTwoConstructorsOnOneLineAcrossACommentEqualsTheSingleFixesInOneIteration`
- `RH3205…AnalyzerTests.VerifyFixSeparatesAnOperatorFromAFieldBehindItAcrossAComment`
- `RH3208…ShouldNotBeUsedAnalyzerTests`: `VerifyStatementBehindSingleLineCommentStaysOnClosingBraceLine`, `VerifyStatementBelowCommentEndingItsLineGetsOneBlankLine`, `VerifyFixAllMovesStatementsBehindCommentsHoldingEveryLineBreakInOneIteration`, and 7 more `VerifyStatementBehindComment…`
- `RH3208…MovedStatementColumnTests`: `FixAllCorrectsEveryDiagnostic`, `VerifySpecExampleStatementBehindCommentTakesColumnBelowOpeningBraceWhenLocalFunctionStartsOnWrappedArgumentLine`, `VerifyStatementsBehindCommentsOnLabelContinuationLinesTakeColumnBelowTheirLabelLines`, and 8 more `VerifyStatementBehindComment…`

No test pins the document formatter's output for `int Get() => 42; // why`: no regression test of the formatter failed. A covering test is missing under either answer, and so is one for the RH3202 and RH3203 fixes with a `//` comment.

**Code fixes that show it.** The six above. Also a fix that formats a node around such a function: RH5205 on a lambda body holding `int K() => 1; // why` writes `} // why`. Of 233 fixable rule IDs run on one nested fixture, only RH3202, RH3208, and RH5205 wrote it; the fixture triggers only a few of the rules, so this list is not proven complete.

**Corpus.** No corpus hit. A text search finds no `;` followed by a `//` or `/*` comment on its line in this repository's `src/` or in `thoenissen/Scruffy` (6ec38e3, 1,057 files), so none holds the shape.

**Neighbouring shapes on `main`**

| Shape | Output today |
|---|---|
| `=> 42;// c`, `=> 42;    // c` | `}// c`, `}    // c`: the author's gap is kept |
| `=> 42; /* a⏎b */` | `} /* a⏎b */` |
| `=> throw …; // c`; a `#if` group in front of `; // c` | `} // c` |
| `int L() => 2; /* a */ return …;` (local function) | document: `} /* a */`, a blank line, `return …;`; RH3208 fix: `} /* a */ return …;` |
| `=> 1; /// <summary>d</summary>` in front of a member | document: becomes the next member's documentation; not in question |
| `=> 1 /* c */;` | refused as unsupported; no fix |
| Hand-written `return 1; // c` and `} // c` | each stays where it is |
| `if (a) F(); // c` | `F(); // c` inside the new braces |
| `get { return _v; // c }`, `get { return _v; } // c` | both become `; // c` |

**RH5104** (comments on their own line) reports the comment in the input and in both outputs. Its fix gives: on the input, `// why` above the member; after A, `// why` as the last line of the block in the column of `}`; after B, `// why` above `return 42;`. This is the strongest point for B.

**Cost of B.** Moving the comment in the conversion alone is not enough: in the B copy the RH3202 fix writes the comment twice (`return 42; // why` and `} // why`), because the node-level write-back keeps the trailing trivia of the target as well. B therefore also has to change that write-back, for every fix that formats a converted member. B would also make a comment behind the member (`/* c */ int _x;`) leave the gap the member-separation rules describe.

## Internal choices

- **Scope by cause.** The requirement covers the ordinary comments in the trailing trivia of the `;` the conversion removes, in every member FMT-STRUCT-004 and FMT-STRUCT-005 convert. It is not a list of comment kinds or members. Alternative: only `//` behind a method, as in the issue; rejected, since one conversion decides all of them.
- **If A:** no change doc, no visible change. FMT-STRUCT-006 is clarified (the comment moves behind the created `}`, with the issue's example) and points to FMT-STRUCT-026; FMT-PIPE-013 is clarified so that "behind the statement" does not reach a comment behind an expression body's `;`. The run then needs tests only and no production change, so the lane narrows as the lane check names. The issue's guess that FMT-PIPE-013 needs rewording is right.
- **If B:** a change doc that replaces the 2026-10 decision; FMT-STRUCT-006 and FMT-STRUCT-026 change; the examples of FMT-PIPE-010, SHARED-FIX-007, and SHARED-AFTERBRACE-002 and the tests above follow. How the RH3208 fix places a statement behind a multi-line comment (SHARED-AFTERBRACE-002) needs a second look.
- **Not offered: declaring the shape unsupported.** Under A it costs no special case: one carry moves the whole trailing trivia, line break included. A declaration would delete nothing, which `sdd/policy.md` rules out.
- **Not offered: moving the comment above the member.** That is what the RH5104 fix does; neither the issue nor a spec gives it to this conversion.
- **Rule pages:** unchanged under either answer, since none shows a comment.

## Follow-up candidates

_None._
