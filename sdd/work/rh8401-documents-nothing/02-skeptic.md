Role: skeptic
Commit: fcd9c6308bc5d7b1df6f64df5e3ffa6da65c8b4b
Verdict: proceed (after RH8401-008 and the scope statement of RH8401-004 are amended, see *Internal choices* 1 and 2)

## Premise

Real for RH8401, on answers 1 to 3. `AnalyzeDocumentationComment` returns as soon as one content node is no `XmlText` and never asks whether the comment documents anything, so `/// <c>x</c>` in a method body is silent. Callers: the analyzer in every build and IDE, and the fix through the IDE and `dotnet format`. The RH830x parts hold on `main` (`00-lead.md`, not repeated).

Severity is low: none of 3677 files (`src/`, `tests/`, and `thoenissen/Scruffy` at 0a4f3f0) holds a `///` comment with XML that documents nothing, read with `DocumentingCommentUtilities.IsDocumentationOfNothing` by a disposable script outside the repository. So the self-hosting scan gets no new report from this change.

## Mechanism and candidates

The report: today the kind of the content decides alone; whether the comment documents a declaration is not read. Dispatch: `SyntaxKind.SingleLineDocumentationCommentTrivia` in `root.DescendantTrivia()`, and `DocumentingCommentUtilities.GetDeclarationStartingWith` (a `MemberDeclarationSyntax` other than a namespace, a global statement, and an incomplete member).

The withheld fix has a wider mechanism than RH8401-008 states. **The fix takes one comment out of the documentation comments in front of a declaration and puts an ordinary comment there, so it can change which of the comments in front of it document the declaration, in both directions**: it detaches one that documents it, or it attaches one that documented nothing. Only a reported comment that itself documents the declaration can do so. One that documents nothing is already followed by a separator or by no declaration, and one more ordinary comment changes nothing.

RH8401-008 names only the detaching direction and says that the fix "is offered when no comment that documents the declaration follows the reported one". For the attaching direction, that contradicts SHARED-FIX-003 ("or a declaration it did not document is"):

```csharp
public class A1
{
    /** <summary>Old</summary> */
    // Reworded
    /// New
    public int A;
}
```

`scripts/apply-fix.sh RH8401 <dir>` (LF and CRLF): `fixed (1 action(s), 1 iteration(s))`; only `/// New` becomes `// New`. A project with `GenerateDocumentationFile` was then built with the text before and after the fix. The documentation file holds `New` for `F:A1.A` before and `<summary>Old</summary>` after, and CS1587 on line 3 is gone. A comment the author replaced becomes the documentation again. This happens on `main` too.

| Member of the class | Fix today | Documentation file after | SHARED-FIX-003 |
|---|---|---|---|
| detach: `/// <summary>First</summary>`, blank, `/// Remark`, blank, `/** Second */` | offered | first comment lost | fails; RH8401-008 covers it |
| detach, first comment behind code (`int Z; /// <summary>First</summary>`) | offered | first comment lost | fails; RH8401-008 covers it |
| attach: `/** <summary>Old</summary> */`, `// x`, `/// New` | offered | Old | fails; **offered by RH8401-008** |
| attach across `#pragma warning disable CS0169` instead of `// x` | offered | Old | fails; **offered by RH8401-008** |
| attach: `/// <summary>Old</summary>`, `// x`, `/// New` | offered | Old | reported by RH8401-007 before, silent after a single fix of `New`; **offered by RH8401-008** |
| attach with two plain comments: `/** Old */`, `// x`, `/// New one`, blank, `/// New two` | offered, both | Old | fails; each fix alone changes nothing, both together (Fix All) attach Old; **offered by RH8401-008** |
| attach with the old comment behind code (`int Z; /** Old */`, `// x`, `/// New`) | offered | not built | same shape; **offered by RH8401-008** |
| `/** Old */`, `// x`, `/// <summary>New</summary>`, blank, `/// Remark` | offered | New | holds |
| `/// Old` without XML, `// x`, `/// New` | offered, both | not built | holds: a plain `///` comment is reported wherever it stands |

## Breaking inputs

Classes that reach the change: FC-001 and FC-003 (RH8401-008 inspects one direction), FC-005 and FC-020 (a directive as separator), FC-008 (the row with two plain comments), FC-015 (a private copy of the documenting check), FC-021, FC-027 (nested XML), FC-031 (the summaries of `AnalyzeDocumentationComment` and `OnSyntaxTree`), FC-046.

Candidates; "none found" where no existing RH8401 test pins the value:

- Every row of the table above, single fix and Fix All: none found.
- *Documentation-comment ownership* matrix, a `///` comment with XML: in front of the first attribute list (documents, not reported: `VerifyCommentsWithXmlAndOtherCommentFormsDoNotProduceDiagnostics`, there without attributes); between two attribute lists, between the attribute lists and the modifiers, and between two modifiers (documents nothing, reported and fixed): none found. The same cells with a `/** */` comment (never reported): none found.
- Positions. An empty `///` in each was run through `--diagnostics-only RH3201`, which reads the same helper. Documents nothing, so to be reported: file start in front of `using`, `[assembly:]`, and a namespace; in front of a top-level statement and a top-level local function; an accessor; a type parameter; a `where` clause; a `case` label and its statement; the end of a method, a type, an enum, a namespace, and a file. Documents, so silent with XML: constructor, finalizer, indexer, event, conversion operator, enum member, extension block and its member, delegate, a type behind top-level statements, and an enum member documented by a comment behind the previous one (`Green, /// ...`). The spec examples cover the usual ones; add file start, end of file without a line break, an extension block, and an enum member.
- A comment on several lines whose XML spans them: one diagnostic per line, all converted by one fix. Roslyn 5.13 gives one exterior trivia per line also inside a `cref`, an attribute value, a CDATA section, an XML comment, a processing instruction, and an unclosed element (9 of 9 lines). None found.
- `/* c */ /// remark` and `/** c */ /// remark` on one line, in a method body and behind `int Z;`: converted today, not in the scope of RH8401-004 as written; none found.
- `///` text behind `#region`, `#if`, and `#endregion`: part of the directive, not reported (run); none found.
- Documentation mode `None`: the spec's RH8401-006 example, plus one withheld fix of RH8401-008 (SHARED-FIX-003 does not apply its documentation condition in `None`; RH8401-006 demands the withholding there). None found.
- Cost: many `///` comments in one gap, separated by blank lines. `IsDocumentingComment` scans the whole gap for each comment, so one call per comment is quadratic; its own summary says to get `GetDocumentingCommentsStart` once per token instead. None found.

Withholding for a byte order mark, line terminators, and comments behind code (SHARED-FIX-017) are pinned already and need no new test for XML content.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer RH8401 | must change (RH8401-007) |
| Code fix RH8401 | must change only for the withheld fix (RH8401-008); the conversion must stay |
| Fix All | provider must stay; its result changes with the withheld fix |
| Formatter | not involved. A content rule may report what it keeps (SHARED-DIAG-010) |
| `Reihitsu.Core` | must stay; `DocumentingCommentUtilities` already makes the decision |
| Rule page | must change (done); no change for the withheld fix (`general-notes.md` covers it) |
| Title, message, fix title, package README row | must stay |
| Tests | must change; both `///` comments with XML of `VerifyCommentsWithXmlAreNotReportedWhenDocumentationModeIsNone` document a declaration and stay silent |

## Refuse option

- Leaving a `///` comment with XML that documents nothing unreported was rejected by answers 1 and 2. The requested change costs one condition with an existing helper.
- For RH8401-008, the refusal by the cause is *Internal choices* 1, option A. The class is rare: none of the 3677 files has two documentation comments in front of one token, and RH8302 reports the blank line in every shape made of two `///` comments (run).
- Declaring a shape unsupported is no option: no formatter phase handles this case, so it would delete nothing.

## Output questions

_None._ Reporting and fixing follow answers 1 and 2. Withholding a fix for this rare class is not an output question (`squad/maintainer.md`).

`/// <auto-generated/>` at the top of a file follows answer 2 (one rule for every position, no text is lost), as the spec author says. The effect is wider than their handover states, so it belongs under `Review notes` of the pull request. Built with `<Nullable>enable</Nullable>` and the comment in front of `namespace N;`: with `///`, the compiler reports CS8600 and CS8602; with `//`, it reports neither, and CS8669 on `string?` instead. So the fix also turns the project's nullable context off for the file.

## Internal choices

1. **RH8401-008 has to cover both directions.** Recommended: A.
   - **A. Refuse by the cause.** The fix is withheld when the reported comment documents a declaration and, in front of it in the same leading trivia, another comment stands that the rule would not report if it documented the declaration: a `/** */` comment or a `///` comment with XML, whether it documents the declaration now or not. One check without a direction. The answer does not change when other plain comments are fixed, so the single fix and Fix All agree. It also withholds two safe shapes that are offered today: documentation with the remark as the last comment (the spec's `First` / `Remark` / `int A;` and the last fix of `One` / `Two`), and the "holds" row with `/// <summary>New</summary>`. Two examples of RH8401-008 change.
   - **B. Exact.** Withheld in two cases. (1) A comment in front that the rule does not report documents the declaration, and a documentation comment follows the reported one. (2) No such comment documents the declaration, but one stands detached in front, and every comment that documents the declaration is reported. Keeps the safe shapes; costs a second condition over all documenting comments. Checking each fix alone is not enough for (2), see the row with two plain comments.
   - Both treat a detached `///` comment with XML like a detached `/** */` comment, although SHARED-FIX-003 exempts a comment the rule reports: otherwise the single fix would hand the old summary to the declaration and silence its report. RH3201-009 decides its matching case the same way.
   - The change doc then needs the attaching direction in *What*, in entry 3 (Before: the output above; After: no fix), and in *The withheld fix belongs to this change*.
2. **RH8401-004 states its scope as a list** ("on lines of its own and one whose first line stands behind code"). It leaves out a comment behind another comment (`/* c */ /// remark`), which the fix converts today. The cause is that the fix replaces only the slashes, whatever stands in front of them. Recommended: the requirement covers every reported comment; RH8401-005 and RH8401-008 state the exceptions. No output changes.
3. **RH8401-007 as its own requirement:** agreed. It is stated by its cause; its positions are marked as examples.
4. **RH8401-008 in this run** (spec author): agreed. RH8401-007 newly depends on it, since without it a second application rewrites the detached documentation.
5. **Fix All needs two applications for some inputs** (spec author): allowed by SHARED-FIX-002. Under 1.A, the `One` / `Two` example gets no fix at all.
6. **RH8401-006 and generated files.** With the mode `None`, the compiler treats a file that starts with `/// <auto-generated/>` as generated (CS8669 in the build above), so SHARED-DIAG-001 keeps the rule silent there, while `Parse` reports. RH8401-006 says "exactly the lines". This is not new. Recommended: leave it; SHARED-DIAG-001 applies to every rule.

## Issue goals

- RH8301 to RH8305, RH8307 to RH8309: drop; already met on `main` and pinned. No visible change.
- "The named test expects no diagnostic": drop; the test no longer exists. No visible change.
- RH8401 and the change doc: keep.
- With RH8401 done, `Closes thoenissen/Reihitsu#1341` is right.

## Architecture findings

_None._ `DocumentingCommentUtilities` owns the decision, and the analyzer and the fix should both read it.

## Follow-up candidates

_None._

Not checked: the shipped analyzers inside a real build. The installed SDK's compiler (5.12) refuses them with CS9057, so their results come from `apply-fix.sh`, and the generated-file statements from compiler diagnostics only.
