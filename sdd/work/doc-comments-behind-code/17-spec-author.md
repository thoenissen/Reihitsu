Role: spec author
Commit: uncommitted merge of e810b12 (origin/main) into d0a822e
Verdict: change doc written; two output questions

Every conflict under `sdd/` is resolved. The specs and the change doc now follow main's FMT-SPACE-046 (a comment that touches code gets one space). The merged code does not exist yet, so nothing here was checked against it.

## Resolutions

| File | Resolution |
|---|---|
| `sdd/formatter-architecture.md` | Row by row: the structural, documentation-comment, and using rows are the run's; the region and line-break rows are main's. No row was changed on both sides |
| `formatter/horizontal-spacing.md` | Owners are main's (`CommentSpaceWriter`). FMT-SPACE-014 and FMT-SPACE-042 combine the run's collapse to one space with main's insertion where the comment touches code |
| `formatter/switch-case-braces.md` | FMT-SWITCH-007 holds the run's sentence about documentation comments that trail and main's about a gap without a space |
| `formatter/indentation.md`, `line-breaks-lists-expressions.md`, `pipeline.md`, `structural-transforms.md` | Only the `Uses` rows conflicted. They are recomputed from the text |

Corrected although it merged without a conflict: FMT-SPACE-008, FMT-SPACE-014, FMT-DOC-014, FMT-BREAK-044, FMT-USING-006, FMT-STRUCT-006, and the change doc. In the change doc, entries 13 and 14 changed. The former entry 18 (final line break behind a trailing `///`) is dropped, because main already does it; entry 19 is now 18. A decision *A comment that documents nothing does not touch code* is added. The texts of answers 13 and 18 are unchanged.

A script compared all specs with their `Uses` rows, `sdd/specs/README.md`, and `requirement-ids.txt`: no difference is left.

## Changed requirements

- `FMT-SPACE-008` — clarified: a `/** */` comment behind a comma is no exception outside a C# 10 interpolation
- `FMT-SPACE-014` — changed: whitespace in front of the comment is collapsed, and inserted only where the comment touches code
- `FMT-SPACE-042` — clarified
- `FMT-DOC-014` — changed: *Spaces* and its example
- `FMT-BREAK-044` — changed: the C# 10 interpolation inserts a missing space
- `FMT-USING-006` — changed: the phase writes no space for `;// b`, whole-document formatting does. New example
- `FMT-SWITCH-007`, `FMT-STRUCT-006` — clarified

## Outputs of the run's tests that change because of main

| Input | Old expected | New expected | Requirement |
|---|---|---|---|
| `N(1,/** z */ 2);` | unchanged | `N(1, /** z */ 2);` | FMT-SPACE-046, FMT-DOC-014 |
| `using System.Text;/** a */// b`, sorted by the formatter | `using System.Text;// b` | `using System.Text; // b` | FMT-SPACE-046, FMT-USING-006 |
| `using System;/** c */[assembly: ...]` | first line `using System;/** c */` | `using System; /** c */` | FMT-SPACE-046 |
| C# 10: `$"{K(/** d */ 2, 1)}"` | `K(/** d */2, 1)` | `K(/** d */ 2, 1)` | FMT-BREAK-044 |
| C# 10: `$"{K(    /** d */2, 1)}"` | `K(    /** d */2, 1)` | `K(    /** d */ 2, 1)` | FMT-BREAK-044 |

The tests, in the same order (paths under `tests/Reihitsu.Formatter.Test/Regression/`):

1. `DocumentationComments/DocumentationCommentThatDocumentsNothingTests.cs`, expected values near lines 371 and 604
2. `UsingDirectives/UsingDirectiveDocumentationCommentTests.cs`, row `No space`, line 962. The row `    /* x *//** a */// c` keeps `    /* x */// c`: the gap between two comments is not changed
3. `LineBreaks/HeaderElementLineStartTests.cs`, line 639. The comment is also searched as `/** c */` right behind `using System;` further down; check that part
4. and 5. `LineBreaks/NonVerbatimInterpolationLineBreakTests.cs`, lines 743 and 744; the doc comment of the test says the token pair decides behind the comment

I found these by searching the added test lines for comments without a space, so the full test run decides whether the list is complete.

One test of main changes because of the run:

- `Spacing/CommentTouchesCodeSpacingTests.CommentOfDocumentationStyleInsideCodeGetsItsSpaces`. The comments stay on their lines (FMT-DOC-014):

```csharp
        a = a /** c */ + b;
        M(/** c */ a, b);
        M(a, b); /** c */
        a = b;

        /** c */ void L()
```

## For the implementer

- **Owner of "documents a declaration".** Both sides have it in Core: main in `DocumentingCommentUtilities`, the run in `DocumentationCommentUtilities`. I recommend main's type; nothing speaks against it.
  - Move `GetFirstDocumentingIndex` there; the using phase and the documentation phase need it for a trivia list without a token.
  - Remove `IsDocumentationComment`, `DocumentsDeclaration`, `GetDocumentingCommentsStart`, `GetDeclarationStartingWith`, and the private `IsMultiLineDocumentationText` from `DocumentationCommentUtilities`.
  - `IsKeptBehindSource`, `IsLeftAsWritten`, and the text helpers stay there.
- **Owner rows for main's type:** no change. `DocumentingCommentUtilities` belongs to SHARED-COMMENT; `DocumentationCommentUtilities` and `KeptDocumentationComments` belong to FMT-DOC. `sdd/formatter-architecture.md`, line 25, names `DocumentationCommentUtilities.GetFirstDocumentingIndex` as owner; change the type name there when the member moves.
- **Owner rows for the run's type instead:** remove `DocumentingCommentUtilities` from the `Code owners` row of `sdd/specs/shared/comment-placement.md` and from its row in `sdd/specs/README.md`, and point main's callers, `CommentTouchUtilities` included, at the run's type.
- **Spaces.** The missing space has to be written in all cases of the table above, the C# 10 interpolation included, where the comment is not treated as an ordinary one.
- **Using fixes.** RH7201 to RH7207 run only the using phase and leave `using System.Text;// b` (FMT-PIPE-030). Do not add the space there.

## Examples for the tests

- `FMT-SPACE-014`, `FMT-DOC-014`, `FMT-BREAK-044` (new line `v`), `FMT-USING-006` (new pair with `using System.Text;/** a */// b`), and change doc entry 14
- `LabelColonSpacingTests.cs` (conflicted): the run's expected line `J: /** e */ ;` is right. The comment documents nothing and stays behind the label (FMT-SPACE-042), so main's expected value and its test summary do not hold
- Main's tests to watch in the full run, because they hold a documentation comment behind code: `RH5111...ConditionalAccessTests` (line 1736), `WrappedHeadRows` (line 79), `InitializerBraceSpacingTests` (line 259), `SwitchExpressionKeywordSpacingTests` (line 283), and the `LoneOperatorTests` of RH5302 and RH5308

## Examples checked

Both sides were exported with `git archive` and built apart, because the scripts build the unmerged source here.

- `compile-fixture.sh` in main's export: the 178 example blocks that this branch adds or changes in specs and change docs compile. The `FMT-BREAK-044` blocks also ran with `--lang-version 10`; two blocks that show line breaks inside an interpolation do not compile there, as the requirement states.
- `FMT-BREAK-044`: main's formatter gives all interpolation lines of the C# 10 block. The line outside an interpolation differs, as the run changes it.
- `FMT-SPACE-014`, `FMT-DOC-014`: the run's formatter gives the placement, and main's rule gives the spaces. No single build gives both.
- `FMT-USING-006`: `apply-fix.sh RH7203` in the run's export leaves `using System.Text;// b`, and the formatter gives the same without main's rule. RH7203 on `using System.Text;// b` in main's export also leaves it.
- Main's 126 changed or new example blocks with a documentation comment were formatted by both exports. The run differs in placement only for `/* c */ /** <remarks>...` in front of a member (moved onto its own line, FMT-DOC-001). The other differences are main's new space behind `/*** */` and its final line break.
- **Left for the roles after you:** run the changed examples and the architecture tests on the merged code.

## Output questions

Main's accepted rule decides both, and decision 15 in `00-lead.md` says so. The specs are therefore written to A. They are listed because each contradicts the wording of an answer of this run.

**1 · Formatter — a `/** */` comment that documents nothing, written without a space**

Input:
```csharp
N(1,/** x */ 2);
N(1/** y */, 2);
a++;/** e */
```

Before (`main`):
```csharp
N(1,

  /** x */ 2);
N(1 /** y */, 2);
a++; /** e */
```

After, A (recommended):
```csharp
N(1, /** x */ 2);
N(1 /** y */, 2);
a++; /** e */
```

After, B (the earlier answer, "no space is added where none was written"):
```csharp
N(1,/** x */ 2);
N(1/** y */, 2);
a++;/** e */
```

Why A: a `/* */` comment gets that space on `main`, the earlier answer wanted the same layout as for `/* */`, and RH6025 would report B.

Requirements: FMT-SPACE-046, FMT-SPACE-014, FMT-DOC-014; change doc answer 13.

**2 · Formatter — an ordinary comment left behind a sorted using directive, with no space anywhere**

Input:
```csharp
using System.Text;/** a */// b
using System.Linq;
```

Before (`main`):
```csharp
/** a */// b
using System.Linq;
using System.Text;
```

After, A (recommended):
```csharp
using System.Linq;

/** a */
using System.Text; // b
```

After, B (the earlier answer, "none is written"):
```csharp
using System.Linq;

/** a */
using System.Text;// b
```

Why A: `main` writes that space for `using System.Text;// b` without the documentation comment too, and RH6025 would report B. The code fixes of RH7201 to RH7207 only sort and give B under both options.

Requirements: FMT-SPACE-046, FMT-USING-006; change doc answer 18.

## Internal choices

- FMT-USING-006 keeps "this phase writes none" and leaves the space to FMT-SPACE-046; the alternative, writing it in the using phase, would give the fixes a space they do not write for `;// b` either.
- The former change doc entry 18 is removed and not reworded, because `main` already shows that output.

## Follow-up candidates

_None._
