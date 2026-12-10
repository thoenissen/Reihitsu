Role: skeptic
Commit: 7a7d1ce2eb07fcabb8a8a90e0cb178fe5bc8bbc2
Verdict: proceed

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from the issue, `00-lead.md`, `01-spec-author.md`, `02-spec-author.md`, the spec diff `1cff47b..7a7d1ce`, and the code. Every fixture below was written under `/tmp/skp/` and deleted afterwards. Each fixture is a class `C` with the shown line inside a method body that is indented 8 columns, unless the fixture says otherwise. Every fixture compiled (`scripts/compile-fixture.sh`, 19/19 in `/tmp/skp/a`, plus the others).

## Premise

**Item 2 (RH3201 line-start comment) is real, and a caller reaches it.** The caller is the RH3201 code fix in the IDE, both as a single fix and as Fix All. The CLI does not run code fixes. In `RH3201CommentsMustContainTextCodeFixProvider.ApplyCodeFixAsync`, a comment with whitespace in front and non-whitespace behind takes the `else` branch. The walk-back loop then runs to `line.Start`, and the `removalStart > line.Start` reset does not fire, so the removal span starts at the start of the line. `scripts/apply-fix.sh RH3201 /tmp/skp/a` gave this today. Every fixture was `fixed` under both LF and CRLF, with the same output in each:

| Fixture line | Today |
|---|---|
| `        /**/x++;` | `x++;` in column 0 |
| `        /* */ x++;` | ` x++;` in column 1 |
| `        /**/\tx++;` (tab after) | `\tx++;` at line start |
| `\t\t/**/x++;` (tab indentation) | `x++;` in column 0 |
| `    \t/**/ x++;` (mixed indentation) | ` x++;` in column 1 |
| `        /*` / `        */x++;` | `x++;` in column 0 |
| `        /*` / `        */ x++;` | ` x++;` in column 1 |
| `        /**/ // note` | ` // note` in column 1 |
| `    /**/ /// <summary>A</summary>` (class body) | ` /// <summary>A</summary>` in column 1 |
| `        /**/ /**/x++;` | `x++;` in column 0 (2 iterations) |
| `        /**//**/x++;` | `x++;` in column 0 (2 iterations) |
| `        /**/ /**/ x++;` | ` x++;` in column 1 (2 iterations) |
| `        /* ` / `         */ /**/ x++;` | ` x++;` in column 1 (2 iterations) |
| `        /**/ //` | the line is removed (2 iterations) |
| `    /**/ int _a;` (class body) | ` int _a;` in column 1 |
| `        return 1` / `            /**/+ a;` (continuation line) | `+ a;` in column 0 |
| `        /**/{ x++; }` | `{ x++; }` in column 0 |
| `/**/x++;` (column 0) | `x++;` in column 0 |
| `/**/class C` (file start) | `class C` |

The issue's own example `/**/+1;` does not compile (CS0201, as `01-spec-author.md` already found). The shape is real with `x++;`. `git log` gives no earlier behavior to compare against: the test file and the provider arrive whole in the squashed commit `293d967`.

**Spec is not wrong; today's output already conflicts with a shared requirement.** SHARED-FIX-006 applies to every code fix and says "the layout of the code around it MUST stay as it was". Moving `x++;` from column 8 to column 0 changes the layout of code the diagnostic is not about. RH3201-008 therefore agrees with SHARED-FIX-006 and refines it: it adds the rule-specific part, that the gap behind the comment goes with the comment. The change doc's *Why* says "No requirement decided this shape", which overlooks SHARED-FIX-006 (see *Internal choices*). Nothing conflicts with the formatter. RH3201 is a content rule, and the formatter keeps empty comments, which SHARED-DIAG-010 permits. The FC-013/FC-014 questions do not arise, and P11 does not apply.

**Item 3 (`return /**//**/a;`) is real as a spec gap.** `scripts/apply-fix.sh RH3201 /tmp/skp/c` gives `return a;` (2 iterations, LF and CRLF). It does the same for its class: `return /**/ /**/a;`, `return /**/ /**/ a;`, and `return /**//**/ a;` all give `return a;`, and `return\t/**//**/a;` gives `return\ta;`. The new RH3201-007 sentence states this correctly.

**RH3201-005 clarification is real.** `return 1/**/+a;` gives `return 1+a;`, `return 1/**/ +a;` gives `return 1 +a;`, `return 1 /**/+a;` gives `return 1 +a;`, and `return 1/**//**/+a;` gives `return 1+a;`. All are as the clarified 005 and 007 state.

**Item 1 (generic-name requirements) is partly stale.** The issue calls them the "-004 requirements", but they are RH3001-007, RH3005-008, RH3101-005, and RH3105-005. Each already ends with a general sentence that releases the fix wherever the rewrite parses with the same operators and operands. Every guard decides through `RewriteParseUtilities.ParsesAsWritten`: RH3001 provider lines 79/86, RH3005 line 179, RH3101 line 68, RH3105 line 86. So the safe side was decided already; the run adds examples of it. That is cheap and harmless as long as the prose stays an example of the parser's decision and not a second statement of it (see *Architecture findings*).

## Mechanism and candidates

Mechanism for item 2: the fix decides where its removal starts by walking back over spaces and tabs from the comment. It keeps that whitespace only when non-whitespace stands in front of the walk (`removalStart > line.Start`). So when only indentation stands in front of a comment that has something behind it, the indentation is removed with the comment.

There is no node dispatch. The fix is a text decision with four inputs:

- the text from the start of the comment's first line to the comment: empty, spaces and tabs, or other text;
- the text from the end of the comment to the end of its last line: whitespace only or not;
- the character in front of the walked-back whitespace;
- the character directly behind the comment.

The candidate set therefore spans those axes, not syntax types. See the matrix below.

## Breaking inputs

Failure classes that reach the change: FC-003 (both sides of the new boundary), FC-008 (Fix All on overlapping spans), FC-016 (sibling shapes), FC-019/FC-021 (a comment in the gap), FC-017 (LF-only assertions), and FC-027 (the multi-line form). The matrix *Trivia in a gap* applies, because the change collapses the gap from the comment to what follows. Its members are none, a `/* */` comment, a `/** */` comment, and a directive. A directive cannot follow a comment on its line and still compile as a directive, so that member is unreachable. The matrices *Both sides of a removed token* (the fix removes trivia, not a token), *Parents of the handled node* (the fix is text-based and has no node dispatch), and the formatter-column matrices do not apply.

### RH3201-008 class matrix

The axes are:

- prefix: column 0, spaces, tabs, or mixed;
- comment: `/**/`, `/* */`, or multi-line;
- gap after it: none, a space, or a tab;
- follower: code, a non-reported comment (`// note`, `///`, `/* note */`), or a reported empty comment (`/**/`, `//`);
- mode: single fix or Fix All;
- line ending: LF or CRLF.

Below, "1A" means answer 1A or its recorded answered pattern (decision 3). The test implementer should cover these cells. All are reported today, and each expected value follows from RH3201-008 and SHARED-FIX-002.

| # | Input line | Expected after the fix | Pinned by |
|---|---|---|---|
| 1 | `        /**/x++;` | `        x++;` | none found (spec example) |
| 2 | `        /* */ x++;` | `        x++;` | none found (spec example) |
| 3 | `        /*` / `        */x++;` | `        x++;` | none found (spec example) |
| 4 | `        /**/ // note` | `        // note` | none found (spec example) |
| 5 | `/**/x++;` in column 0 | `x++;` | none found (spec example; today's output) |
| 6 | `    /**/ int _a;` in a class body | `    int _a;` | `FixOfCommentInFrontOfCodeRemovesTheIndentation`, which asserts ` int _a;` today. Its expected value must be **updated, not duplicated**; 1A decides the new value. It has no requirement tag today, so it should get `RH3201-008`. |
| 7 | `\t\t/**/x++;` (tab indentation) | `\t\tx++;` | none found |
| 8 | `        /**/\tx++;` (tab between comment and code) | `        x++;` | none found |
| 9 | `        /*` / `        */ x++;` (multi-line, then a space) | `        x++;` | none found |
| 10 | `        return 1` / `            /**/+ a;` (continuation line) | `            + a;` | none found |
| 11 | each of 1–4 under CRLF | same, CRLF kept | none found; the file's `VerifyUnderBothLineEndings` serves |
| 12 | `        /**/ /**/x++;`, `        /**//**/x++;` with **Fix All** | `        x++;` in one application | none found |
| 13 | `        /**/ /**/ x++;` with **Fix All** | `        x++;` in one application | none found; see the FC-008 note below |
| 14 | `        /**/ //` (both reported) with **Fix All** | the line removed, as the single fixes one after another give | none found; see the FC-008 note below |
| 15 | `        /* ` / `         */ /**/ x++;` with **Fix All** | `        x++;` | none found; same FC-008 class as 13 |

The boundary on the other side (FC-003) is already pinned:

- a comment alone on its line: `EmptyMultiLineCommentIsReportedAndFixed`;
- a multi-line comment alone on its lines: `FixOfBlockCommentSpanningSeveralLinesLeavesNoEmptyLine` and `FixLeavesNoEmptyLineBehindTheOpeningBraceWhereAMultiLineCommentStood`;
- code in front of the comment: `FixOfCommentDirectlyInFrontOfAnIdentifierKeepsTheWhitespaceInFrontOfIt` and `FixOfCommentWithWhitespaceOnBothSidesRemovesTheWhitespaceInFrontOfIt`.

**FC-008 cells 13–15 (Fix All on overlapping spans) are derived from the spec and the code; I have not run them.** `apply-fix.sh` does not run Fix All.

- RH3201-008 requires the removal of the first comment to include the spaces behind it, for example `/**/ ` at offsets [8,13).
- For the second comment, which has a comment, not code, in front of it, today's code walks back over the space in front of it. When whitespace or the end of the line follows that second comment, it removes ` /**/` at [12,17) or ` //` at [12,15).
- The two spans share the separating space.
- Today, the first comment's span is [0,12), so the spans only touch.
- When whitespace directly follows the second comment (cells 13 and 15), or it ends the line (cell 14), SHARED-FIX-002 requires one Fix All application to equal the single fixes one after another. Whether the batch fixer keeps both overlapping changes is a Roslyn result I did not establish. Only a Fix All test settles it.
- Cell 14 may already differ from the single-fix result today: from the spans, Fix All would leave an empty line where the single fixes remove the line. That is unverified, and the same test settles it.

### Item 3 and RH3201-005 clarification

| Input | Expected | Pinned by |
|---|---|---|
| `return /**//**/a;`, single fixes | `return a;` | none found (`apply-fix.sh`: 2 iterations) |
| `return /**//**/a;`, **Fix All** | `return a;` in one application | none found; `FixAllKeepsTheWhitespaceInFrontOfACommentDirectlyInFrontOfAToken` covers only single comments |
| `return 1/**/+a;` | `return 1+a;` | none found; `CommentBetweenTokensThatDoNotMergeIsRemoved` (`a+/**/b`) is the same 005 path with no whitespace on either side, tagged RH3201-006 |
| `return 1/**/ +a;`, `return /**/ /**/a;`, `return\t/**//**/a;` | `return 1 +a;`, `return a;`, `return\ta;` | none found; optional neighbours, all checked above |

### Item 1 — safe-side examples

| Example | Pinned by |
|---|---|
| RH3001: `G > A` | `NegationAfterGreaterThanWithoutALessThanInFrontIsFixed` |
| RH3001: `G <= A`, `G < A + 1` | none found |
| RH3005: `B > 7` | `ConstantLeftArgumentWhoseSwapStillReadsAsAComparisonIsFixed`, and `FixAllSwapsComparisonsThatTogetherStillReadAsComparisons` |
| RH3005: `B >= (7)`, `G + 1 < Max` | none found |
| RH3101: `D > 7`, `D < (7)`, `B + 1` | none found. `FixAllRemovesQualifiersThatTogetherStillReadAsComparisons` (tagged RH3101-005) already pins one safe side: `M(base.A < base.B, base.C2 > base.D)` becomes `M(A < B, C2 > D)`, with an identifier behind `>`. `02-spec-author.md` says "RH3101-005 and RH3105-005 have no generic-name safe-side test today", which is not accurate. |
| RH3105: `D > 7`, `D < (7)`, `B + 1` | none found. `FixAllRemovesQualifiersThatTogetherStillReadAsComparisons` (tagged RH3105-005) pins `C2 > D` the same way. |

Probes I ran, `scripts/apply-fix.sh RH3005 /tmp/skp/g5` and `scripts/apply-fix.sh RH3105 /tmp/skp/g101`, all under LF and CRLF:

- `M(Max > G, B > y)` gives `M(G < Max, B > y)`, fixed.
- `M(Max > G, B > -1)` and `M(Max > G, B > ~y)` are fixed.
- `M(A < this.B, D > y)` and `M(A < this.B, D > -1)` are fixed.
- `var t = (Max > G, B > y, 1);` is **no-fix-offered**. The diagnostic is reported, but the guard withholds the fix, because in a tuple an identifier behind `>` does read as a type argument list.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH3201 analyzer | must stay (what is reported does not change) |
| RH3201 code fix | must change: RH3201-008, and the Fix All cells 13–15 must equal the single fixes (SHARED-FIX-002) |
| RH3201 Fix All provider (`BatchFixer`) | must stay as a provider; its result on cells 12–15 is checked |
| RH3001, RH3005, RH3101, RH3105 analyzers and fixes | must stay (spec examples of existing behavior only) |
| Formatter | not involved (the RH3201 fix edits text and calls no formatter entry point) |
| `Reihitsu.Core` | not involved. `SyntaxTokenPositionUtilities.IsFirstOnLine`/`StartsLine` are token-level and do not make this text decision. |
| Rule pages | must stay (the normal case is unchanged, as `02-spec-author.md` states) |
| Tests | RH3201 test class: add the cells above and update `FixOfCommentInFrontOfCodeRemovesTheIndentation`. RH3001/RH3005/RH3101/RH3105 test classes: add the unpinned safe-side examples. |

## Refuse option

**Withhold the fix** for an empty comment with only indentation in front of it and something behind it (option C). The maintainer rejected it in answer 1A. Its cost would be a guard of about the same size as the change, and the class is not rare enough to justify it: `/* */ x++;` at a line start is a normal leftover of commenting code out.

The requested change is small. It is one branch in `ApplyCodeFixAsync` that decides where the removal starts and ends. It needs no new type and no new mechanism.

For the two-reported-comments sub-class (cells 13–15), a cheap refusal would be possible if Fix All cannot be made to match the single fixes: withhold the fix for a line-start comment when a reported comment follows it after whitespace. That class is rare; two empty comments on one line already break this rule twice. This is an option for the lead only if the tests show the defect.

**Declaring a shape unsupported** is not an option here. An empty comment at a line start costs the formatter no special case, and declaring it would delete nothing (`sdd/policy.md`, *Special cases do not grow the source*: a shape that deletes nothing is not declared).

For item 1, the simpler option is no spec prose at all: the general sentence already decides the safe side, and tests alone would pin the examples. See *Internal choices*.

## Output questions

**1 · RH3201 · Comments must contain text — the single fix of the second of two empty comments at the start of an indented line**

This is rare, and the final result after all fixes is the same under both readings. The lead may find it covered by 1A's answered pattern; if so, it needs no question. No requirement decides it. RH3201-005 bullet 2 and RH3201-007 say "code precedes the comment", and here another comment precedes it. The new RH3201-007 sentence covers only a comment *behind* the reported one.

Input, fixing only the second comment:
```csharp
class C
{
    void M(int x)
    {
        /**/ /**/x++;
    }
}
```

Today (A), the second comment is removed alone, and the space in front of it stays:
```csharp
class C
{
    void M(int x)
    {
        /**/ x++;
    }
}
```

B, the space in front of the second comment goes with it:
```csharp
class C
{
    void M(int x)
    {
        /**/x++;
    }
}
```

Recommendation: A. It is today's output, and it treats a comment in front like code, as the provider does (it tests only for whitespace). It also follows 1A's reason, "the comment is removed and nothing else on the line moves". With either reading, the first comment's fix then gives `        x++;`.

## Internal choices

- **Change doc *Why*.** The sentence "No requirement decided this shape" overlooks SHARED-FIX-006, which today's output already violates (the fix moves code its diagnostic is not about). Recommend that the *Why* name SHARED-FIX-006. Then RH3201-008's *Why* can cite it, with `SHARED-FIX-006` added to the spec's `Uses`, and the change reads as RH3201's refinement of a shared rule. Whether the lane stays behavior-change (the change doc records answer 1A) or narrows to bug-fix changes no output. I recommend keeping behavior-change, since the answer is recorded in the change doc.
- **"Code precedes" in RH3201-005 and RH3201-007.** Recommend one sentence stating that a comment in front of the reported comment counts as code there. That matches the provider and decides output question 1 as A. The alternative is to leave it unstated.
- **RH3201-008's last sentence**, "RH3201-005 removes the whole line instead". RH3201-005 bullet 1 covers only a single-line comment. A multi-line comment alone on its lines is pinned by `FixOfBlockCommentSpanningSeveralLinesLeavesNoEmptyLine` (tagged SHARED-FIX-007), not by RH3201-005. Recommend "removes the comment's lines" with the correct reference, or dropping the sentence.
- **Prefix whitespace other than spaces and tabs** (a form feed in the indentation). The provider's first check uses `string.IsNullOrWhiteSpace`, but RH3201-008 says "spaces and tabs". Neither RH3201-005 nor RH3201-008 decides such a line. Recommend leaving it undecided and untested, because the class is rare.

## Issue goals

- **Goal 1.** The goal names the wrong requirement IDs (it says "-004"), and its premise is stale: each requirement already has a general sentence that releases the safe side. I would change the goal to "add named examples of the safe side, with tests". The token-class prose in the four new paragraphs should then become named forms. This changes no visible output: the code and its outputs are unchanged.
- **Goal 2.** It is decided by answer 1A. The issue's example `/**/+1;` does not compile, so the tests use `x++;`. No output change beyond 1A.
- **Goal 3.** Keep it as written.
- **"Done when: each with a covering test".** Keep it, with the coverage notes above: one existing test is updated, and two Fix All tests already pin a safe side.

## Architecture findings

**One rule stated in more than one place (spec text, introduced by this run).** The new safe-side paragraphs of RH3001-007, RH3005-008, RH3101-005, and RH3105-005 restate, in four places, the C# disambiguation of a type argument list as token classes: "a token that does not end a type argument list", "a token a type argument list cannot hold". All four guards read the parser's decision instead (`RewriteParseUtilities.ParsesAsWritten`). The token classes depend on context, which the prose does not say: `var t = (Max > G, B > y, 1);` is reported with no fix (`apply-fix.sh RH3005`), while `M(Max > G, B > y)` is fixed. In a tuple, the identifier behind `>` does end a type argument list. Each paragraph's closing sentence ("specifies the outcome only for the forms it names") limits the damage but sits next to the general classes. Recommend fixing it narrowly: state each safe-side example as a named form in its context, an argument of an argument list, and drop the token-class generalizations. Nothing visible is in question.

## Follow-up candidates

_None._ The possible pre-existing Fix All difference on `        /**/ //` (cell 14) is within this run's class and is covered by the cell's test. If the test shows that it exists on `main` as well, the lead decides it as a failure that also exists on `main`.
