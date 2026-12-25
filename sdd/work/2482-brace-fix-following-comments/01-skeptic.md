Role: skeptic
Commit: a9942a69bb2d7a6bee0b379ea2f607751ef84583
Verdict: proceed

The tests lane holds: `main` does what the unchanged requirements demand for every input the issue names. No failing member was found. One neighbouring shape the issue does not name — a type directly behind the top-level statement — is not decided by the specs; it is a follow-up candidate below, and no test of this run should pin it.

## Premise

Real at 487bdf7, already corrected on `main`. A caller reaches it: the code fixes of RH5405, RH5406, and RH5407 in an IDE or `dotnet format`, with the documentation mode `Parse` or `Diagnose`, where the parser puts a `///` or `/** */` comment behind the body into the leading trivia of the next token.

- `git show da0ea35 -- src/Reihitsu.Analyzer.CodeFixes/Base/StatementBracesCodeFixProviderBase.cs`: before it, the end of the body's line was searched only in the last token's trailing trivia; now it is asked of `CommentLineUtilities.GetPreviousLineEnd` (SHARED-COMMENT-013).
- 0aabc44 (SHARED-FIX-017) withholds the fix where the comment stands on the line of the `if` or `else`, which is the issue's literal input.
- `scripts/apply-fix.sh`, LF and CRLF: RH5405 on 110 fixtures, RH5406 on 51, RH5407 on 80. 0 not converged, 0 invalid results, 0 line-ending drift, and LF and CRLF gave the same diff for every fixture. A script checked the diffs: apart from the fixtures named under *Inputs with a different result*, every fix only adds brace lines, and every closing brace stands directly below the line that ends the comment behind the body.
- `scripts/format.sh`, on 27 of the fixtures, the second pass changed nothing: in the files read, the same place for every closing brace and every following comment, also for the issue's literal input, for which it gives the issue's required output.

The intake check in `00-lead.md` held. Two additions to it: the issue's literal input *does* get the fix, with exactly the issue's required output, inside an interpolated string that spans lines (RH5104 does not report the comment there); and a `/// lead` directly below `/// x`, without a blank line, goes into the block (see *Issue goals*).

## Mechanism and candidates

The issue's defect: the comment behind the body is trivia of the token behind it, so a fix that looks for the end of the body's line only in the body's own last token does not find it. Membership: every body whose last line holds a `///` or `/** */` comment behind it. Dispatch: `IfStatementSyntax` and `ElseClauseSyntax` in `TryGetOwnerTokens`; the three branches of `CreateClosingChange` (line ends behind the comment / end of file / other code on the line); `CountLeadingTriviaOnPreviousLine` (first line of the trivia / later `///` lines / directive / comment that documents a declaration).

Axes checked, all through the one base class `StatementBracesCodeFixProviderBase`:

| Axis | Members |
|---|---|
| Owner | `if`, `else`, `} else`, `else if`, nested `if`, `if` in a loop, `if` in a switch section |
| Body | below the header on one line (RH5405), on several lines (RH5406), either (RH5407); on the header's line |
| Comment behind the body | `/// x`; `/** x */`; `/** x` over two lines; `/** x */ /// y`; a run of `///` lines; with code behind it (`/** x */ c--;`) |
| Behind it | blank lines or none, a whitespace-only line, then `///`, `//`, `/* */`, `/** */`, two comments, or none; `#pragma`, `#region` |
| Next code | statement, local function, `break;`, `}`, own `else`, end of file with and without a line break, a type |

## Breaking inputs

Failure classes that reach the behavior: FC-004, FC-020, FC-021, FC-026, FC-027, FC-007, FC-008, FC-016. For the tests: FC-017, FC-033, FC-034.

No existing test has a comment on its own line behind a body that carries a `///` or `/** */` comment; confirmed by searching the three test classes. Inputs to cover, each observed under LF and CRLF. `scripts/compile-fixture.sh` compiled inputs 1, 2, 5 to 9, 12, and 13; it cannot compile the top-level input 10 (CS8805), and 3, 4, 11, and 14 were not compiled. In all of them the opening brace goes below the header and the `}` goes where `<}>` stands, in the column of the `if` or `else`; nothing else changes.

RH5405 (`{|RH5405:...|}` around `c++;`):

| # | Input behind `if (a)` ⏎ | Existing test |
|---|---|---|
| 1 | `    c++; /// x` ⏎ `<}>` empty line ⏎ `/// lead` ⏎ `c--;` — the issue's central case | none found |
| 2 | `    c++; /** x */` ⏎ `<}>` `/// lead` ⏎ `c--;` (no empty line) | none found |
| 3 | `    c++; /// x` ⏎ `<}>` `// lead` ⏎ `c--;` | none found |
| 4 | `    c++; /// x` ⏎ `<}>` empty line ⏎ `c--;` — the empty line stays behind the brace, none stands in front of it | none found |
| 5 | `    c++; /// x` ⏎ `<}>` empty line ⏎ `/// lead` ⏎ `else` ⏎ `    c++; /// x` ⏎ `<}>` empty line ⏎ `/// tail` ⏎ `c--;` | `SpecExampleDocumentationCommentsBehindTheHeaderAndTheBodyStayOnTheirLines` pins it without the own-line comments |
| 6 | `    c++; /// x` ⏎ `<}>` `#pragma warning disable CS0618` ⏎ `/// lead` ⏎ `c--;` | `FixIsOfferedForAPragmaDirectiveBehindTheBody`, without a comment |
| 7 | `    c++; /// x` ⏎ `         /// y` ⏎ `<}>` empty line ⏎ `/// lead` ⏎ `c--;` — the later `///` line belongs to the body's line (SHARED-COMMENT-013) | none found for the brace fixes; RH5002 has it |
| 8 | No fix: `if (a) c++; /// x` ⏎ empty line ⏎ `/// lead` ⏎ `c--;` — the issue's literal input (SHARED-FIX-017) | none found for the brace rules |
| 9 | Input 8 inside a lambda in `$"""` with interpolation holes: the fix is offered and gives the issue's required output. Fixture below | the same with `//` or `/* */` comments: `VerifyFixWritesTrailingCommentOfBodyOnLineOfIfOnce`; none with `///` and following comment |
| 10 | Top-level `if (args.Length > 0)` ⏎ `    System.Console.WriteLine(); /** x */` at the end of the file, no line break behind it: `}` on a new last line without a line break | `FixWrapsABodyBelowItsIfWithACommentBehindItThatEndsTheDocument`, with `// c` only |

RH5406 (`M(a,` ⏎ `  b,` ⏎ `  c);` below `if (a)`):

| # | Input behind the body | Existing test |
|---|---|---|
| 11 | ` /// x` ⏎ `<}>` empty line ⏎ `/// lead` ⏎ `c--;` | none found |
| 12 | ` /** x` ⏎ `      y */` ⏎ `<}>` empty line ⏎ `/// lead` ⏎ `c--;` | none found |

RH5407:

| # | Input | Existing test |
|---|---|---|
| 13 | `if (a)` ⏎ `    c++; /// x` ⏎ `<}>` empty line ⏎ `/// lead` ⏎ `else` ⏎ braced body — `else` stays on its own line, not joined to the brace | none found |
| 14 | `if (a)` ⏎ braced body ⏎ `else` ⏎ `    c++; /** x */` ⏎ `<}>` empty line ⏎ `/// lead` ⏎ `c--;` | `DocumentationCommentsBehindTheElseAndTheBodyStayOnTheirLines` pins it without the following code |

Fixture of 9:

```csharp
using System;

class C
{
    static string Run(Action f) => "";

    string M(bool a, int c) => $"""
        {Run(() =>
        {
            if (a) c++; /// x

            /// lead
            c--;
        })}
        """;
}
```

result: `if (a)` ⏎ `{` ⏎ `    c++; /// x` ⏎ `}` ⏎ empty line ⏎ `/// lead` ⏎ `c--;`, each at column 12, the body at column 16.

Already pinned, no new test needed: the end of the method directly behind the comment (the three existing tests); trailing whitespace; line endings; nested `if` and `else if` owners, whose brace columns do not depend on the comment; `NoFixIsOffered...` for a comment that carries a body on the header's line onto a later line (SHARED-BRACE-003).

Facts for writing the tests:
- `VerifyCodeFixInEveryDocumentationMode` also replaces `///` with `//`. That gives another result for input 7, where `// y` is a comment of its own, so input 7 needs an arm that keeps the `///`.
- Input 5 has two diagnostics. Whether one Fix All corrects two nested reported bodies that end at the same place was not checked; the existing nested tests expect two iterations (`FixAllWrapsTheOuterAndTheInnerBodyOfNestedIfsOnOneLineInTwoIterations`).
- The documentation mode `None` was not run here; `scripts/apply-fix.sh` parses the comments.

Inputs with a different result, all as specified except the last:
- `/** x */ c--;` behind the body, or a comment on the header's line outside an interpolated string: no fix (SHARED-FIX-017).
- `/// lead` directly below `/// x`: stays in the block with it (SHARED-COMMENT-013, which SHARED-BRACE-002 names). The formatter does the same.
- End of file: the brace is the last line.
- A type behind the body: see *Follow-up candidates*.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzers RH5405, RH5406, RH5407 | must stay |
| Code fixes and `StatementBracesCodeFixProviderBase` | must stay |
| Fix All | must stay |
| `Reihitsu.Core` (`CommentLineUtilities`, `DocumentingCommentUtilities`) | must stay |
| Formatter | not involved; its result agrees |
| Specs, rule pages | must stay |
| Tests | must change: the inputs above |

## Refuse option

Nothing to refuse: no production code changes. Withholding the fix for this class would remove correct fixes that exist. Declaring a shape unsupported deletes no special case. The simpler option is fewer tests: inputs 1, 2, 4, 8, 9, 11, 13, and 14 cover the issue; the other six pin branches of the shared helper that no brace test reaches.

## Output questions

_None._ No output changes, and every input the issue names follows from an unchanged requirement (SHARED-BRACE-002, SHARED-COMMENT-013, SHARED-FIX-017).

## Internal choices

- **Where the shared cells are tested.** The three fixes are one base class. Recommendation: the cells of the shared code once, in RH5405, plus the central case per rule, as the issue's "Done when" asks, instead of every cell in three classes.

## Issue goals

- **Required output for the literal input** — drop. The body stands on the line of its `if`, so SHARED-FIX-017 withholds the fix. Decided by the accepted change doc `sdd/changes/2026-12/comments-withhold-fixes.md`; no visible output changes. Input 8 pins it.
- **"Keep the comments of the following code outside the new block"** — holds with one bound the issue does not state: a `///` line directly below `/// x`, without an empty line, is a later line of the same comment and stays inside. No visible output changes.
- **"Each covered by a code-fix test"** — keep. It is met with the tests above, not by the existing ones.

`Closes #2482` fits: the purpose is met on `main`, and the tests are what is left.

## Architecture findings

_None._ The end of the body's line and the owner of the comment are each asked of one shared helper.

## Follow-up candidates

**RH5405 · Braces must not be omitted — a comment behind the body that documents the type below it** (RH5406 and RH5407 alike: one fixture each)

The issue's inputs all have a comment that documents nothing. In a file of top-level statements, a type directly behind the statement turns the same comment into that type's documentation, and the specs then give more than one answer: SHARED-BRACE-002 keeps "a comment behind the body on its last line" inside the block; doing so would take the documentation from the type, which SHARED-FIX-003 forbids; SHARED-DOC-004 leaves a fix that moves the code in front of the comment uncovered. The code decides it with a branch in `CreateClosingChange` that no test pins. The same result comes with an empty line, `// lead`, or a further `/// <summary>` line between the comment and the type, with `/** x */`, and with the body on the line of its `if`, where RH5104 does not report the comment.

Input:
```csharp
if (args.Length > 0)
    System.Console.WriteLine(); /// x
class D { }
```

Before (`main`; `scripts/apply-fix.sh RH5405`, LF and CRLF):
```csharp
if (args.Length > 0)
{
    System.Console.WriteLine();
}
/// x
class D { }
```

After, A (recommended): unchanged from today.

After, B: no fix offered; the diagnostic stays.

Why A: the comment keeps documenting `D`, and formatting the file puts it on the same line of its own.

Neighbour on the other side of the boundary: with a statement instead of `class D { }`, the comment documents nothing and stays behind `WriteLine();` inside the block; that is decided and in this run.

Facts for the follow-up filter: the fix relocates the comment to a line of its own below the brace; its text and the type it documents stay the same, and nothing is lost. No corpus hit in `src/`; `thoenissen/Scruffy` was not searched.
