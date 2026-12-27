Role: auditor
Commit: 96bf2865d1643b9c4df46d1e7f9c0f34931d961e
Verdict: findings

## Scope

Full audit of `96bf286` against `origin/main` 09564af018befdc1513344b16982061559ff9290 (fetched; it is the merge base). The diff is what the handovers describe: three production files, two test classes, the cost-class list, the spec, the change doc, the rule page, `requirement-ids.txt`, and the work folder. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

The corrected header row of the change doc (`08-spec-author.md`) is right: RH8401-008 is a new ID and is listed as added.

Run: `scripts/apply-fix.sh RH8401` over 16 own fixtures outside the repository, LF and CRLF (0 not converged, 0 invalid results, 0 line-ending drift; 2 fixtures did not parse and gave no result), and `dotnet build` with `GenerateDocumentationFile` over the finding's input in two build configurations. No test was re-run.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider.RegisterCodeFixesCoreAsync` and `CouldChangeDocumentation`; `sdd/specs/analyzer/RH8401.md`, RH8401-007 (*Why*) and RH8401-008 | FC-020, FC-005 | – | PR-introduced (member e: pre-existing, in the decision RH8401-008 newly owns) | Next to a conditional directive, the fix removes the documentation a declaration has in another build. See below | Withhold the fix, keep the diagnostic: refuse a reported comment when a conditional directive stands in the leading trivia that holds the comment. State it in the spec and test it. See below |

### Finding 1

A `///` comment with XML can document nothing in the analyzed build and document a declaration in another one. On `main`, such a comment is not reported, so nothing touches it. Now it is reported and the fix writes `//`, which every build compiles. With `X` defined:

```csharp
public class Shared
{
    /// <summary>Shared</summary>
#if X
    /// <remarks>Only in X</remarks>
#endif
    public int A;
}
```

The fix turns the first line into `// <summary>Shared</summary>`. Built with `GenerateDocumentationFile`:

| Build | `F:Shared.A` before the fix | after the fix |
|---|---|---|
| `X` | `<remarks>Only in X</remarks>` | the same |
| without `X` | `<summary>Shared</summary>` | no documentation |

What demands otherwise: SHARED-DIAG-008 keeps the diagnostic and lets a fix that leaves the directive in place stay offered only "where it keeps every build configuration intact"; "where only working out another build could show that, it is withheld (SHARED-FIX-009)". The documentation condition of SHARED-FIX-003 alone does not decide it, because it exempts a comment the fix's own rule reports and names no build. RH8401-007 bases the fix on "The compiler ignores such a comment", which does not hold in the other build. Its example "detached by a preprocessor directive" was only checked with `#pragma`, which is the same in every build. The report itself is right (SHARED-DIAG-008).

Members. The axis is where the conditional directive stands in the leading trivia that holds the reported comment, and what the branch holds. Members a to d were run in the fixtures, and the documentation files were built for a, b, and d:

| Member | Fix | Documentation in the other build | Verdict |
|---|---|---|---|
| a. Behind the comment, the branch holds more documentation (above) | offered | lost | fails |
| b. Behind the comment, the excluded branch holds the declaration, and a documented member follows (`/// <summary>A</summary>`, `#if X`, `int A;`, `#endif`, `/// <summary>B</summary>`, `int B;`) | offered | lost for `A` | fails |
| c. As b, but the closing brace of the type follows | offered | lost for `A` | fails |
| d. In front of the comment, the branch holds an attribute list or a modifier (`#if X`, `[Obsolete]`, `#endif`, `/// <summary>M</summary>`, `void M()`) | offered | lost for `M` | fails |
| e. In front of a plain remark, the excluded branch holds documentation (`#if X`, `/** <summary>Old</summary> */`, `#endif`, `/// Remark`, `int A;`) | offered, on `main` too | `Old` documents `A` again (traced, SHARED-COMMENT-001), what RH8401-008 forbids inside one build | fails |
| f. The comment stands inside a branch, in front of its `#else` or `#endif` | not reported when it documents; otherwise harmless | unchanged | holds |
| g. As b, but the next declaration has no documentation of its own | not reported, it documents that declaration | – | holds |
| h. `#region`, `#pragma` | offered | the same in every build | holds |

Reachable: the fix through the IDE or `dotnet format` on any project with two target frameworks or a `DEBUG` branch. The shape is rare: no file of `src/` holds it (`thoenissen/Scruffy` is not in this environment and was not searched). So a refusal is enough and is no output question (`sdd/policy.md`, *Code-fix coverage*); the pull request names it under `Review notes`.

Suggested change, for the owner to re-derive: one check on the cause — an `#if`, `#elif`, `#else`, or `#endif` in the leading trivia of the token that owns the reported comment — instead of a check per member. It evaluates no condition and reads no disabled text (SHARED-FIX-009, FC-044). Limited to comments that hold XML, it closes a to d and also withholds the harmless f. For e it would have to cover plain remarks that document a declaration as well, which withholds a safe fix offered today for a remark next to any `#if` group; the lead decides whether e is refused too. No test of the run has a conditional directive next to a reported comment; the change needs one for the comment in front of the directive, one for the comment behind it, and one that keeps the fix offered next to `#pragma` (`VerifyCommentDetachedByADirectiveIsReportedAndFixed` pins that already).

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Report a comment with XML (analyzer) | leading trivia of the comment's token, from `GetDocumentingCommentsStart` | the guard's `IsDocumentingComment`, same owner and same `isDocumentationComment` argument | same start, same boundary (`>=`) | agree |
| Start looked up once per token (analyzer) | `trivia.Token` as the key | – | a new token resets it; comments of one token are visited in a row; `null` compares as not documenting | holds |
| Withhold the fix (`CouldChangeDocumentation`) | trivia in front of the comment in its token's leading trivia, on the text parsed with documentation comments | RH8401-008, "anywhere behind the last code in front of the declaration, also on the line of that code" | a `///` or `/** */` comment behind code is leading trivia of the next token there, also for mode `None` | agree within one build; blind to conditional directives, finding 1 |
| `HoldsXml` | content nodes of one comment | analyzer and guard share it | same | agree |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which comment documents a declaration | `DocumentingCommentUtilities` (`GetDocumentingCommentsStart`, `IsDocumentingComment`); both files reuse it | one owner |
| Whether a comment holds XML | `DocumentationAnalysisUtilities.HoldsXml`; no other `SyntaxKind.XmlText` check of whole content in `src/` | one owner |
| Parsing in mode `None` | `DocumentationAnalysisUtilities.GetRootWithParsedDocumentation` | one owner, unchanged |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The tests of RH8401-007 and RH8401-004 that report and fix (method body, misplaced, head of a declaration, start and end of file, type parameters and switch sections, several lines, behind another comment) | exact spans, exact text by single fixes and one Fix All, every mode, LF and CRLF | a missing or extra span, other text, a second Fix All pass | `VerifyCodeFixInEveryDocumentationMode`, `VerifyCodeFixOfLongCommentsInEveryDocumentationMode` | adequate |
| `VerifyCommentsWithXmlInFrontOfTopLevelStatementsAreReportedAndFixed` | the same, as a console application | the same | `Verify`, modes `Parse` and `None` | adequate |
| `VerifyCommentDetachedByADirectiveIsReportedAndFixed` | a directive detaches | no report | as above | adequate for `#pragma`; conditional directives are missing, finding 1 |
| The tests that expect no diagnostic (every kind of member, extension block, delimited comments, directives) | silence | any diagnostic | `VerifyNoDiagnosticInEveryDocumentationMode` | adequate |
| The `VerifyNoCodeFix…` tests of RH8401-008 | exact diagnostics and no action for any of them | an offered action | `VerifyNoCodeFixIsOffered`, asserts an empty action list per diagnostic | adequate |
| The `VerifyFixIsOffered…` tests | the guard's other side: `/* */`, `/***`, `////`, plain `///`, documentation in front of earlier code, a remark that documents nothing | a withheld fix | `VerifyCodeFixInEveryDocumentationMode` | adequate |
| `VerifyFixOfADetachedCommentWithXmlIsOfferedBeforeTheOneBehindIt`, `VerifyFixAllLeavesAWithheldRemarkAsItIs` | each Fix All application | other text or other remaining diagnostics | `VerifyEachFixAllApplicationWithEndOfLine` | adequate |
| `ManyDocumentationCommentsOfOneDeclarationAreAnalyzedInLinearTime` | one lookup per token | ratio above 20 (about 60 when quadratic, `04-test-implementer.md`) | `AnalysisCostVerifier` | adequate |

## Failure classes dismissed

- FC-001, FC-002, FC-003 — traced above; both sides of the guard are tested. The conditional part is finding 1.
- FC-004, FC-019, FC-021 — the edit replaces slashes inside one comment and moves nothing; run behind code, behind `/* c */` and `/** c */`, in a lambda, a parameter list, a primary constructor, and at the end of a file without a line break.
- FC-006, FC-018, FC-022 to FC-026, FC-029, FC-036, FC-045 — no token, name, literal, or type is read or changed; `///` inside a raw string is not reported (run).
- FC-007, FC-008, FC-009 — every fixture converged; both diagnostics of one comment replace the same span; a registered action always changes text.
- FC-010 to FC-014, FC-028, FC-030, FC-038 to FC-043 — no formatter phase, precheck, or formatting call is involved.
- FC-015, FC-016 — one owner each, see above.
- FC-017, FC-033, FC-034, FC-035 — see *Assertion adequacy*; expected values come from the spec examples.
- FC-027 — nested XML, unclosed elements, a multi-line `cref`, and slashes inside the text: run or tested.
- FC-031 — the changed summaries in the analyzer, the guard, `HoldsXml`, and the three changed tests describe the new code. No `TODO` and no tracker number.
- FC-032 — no formatter change.
- FC-037 — not a text-only change.
- FC-044 — the guard reads what the shared helper computes for this build and models nothing.
- FC-046 — the analyzer looks up once per token, and the lookup stops at the first parent that starts elsewhere. The guard scans the trivia in front of one comment per diagnostic, as `FindTrivia` already does.
- Matrix *Documentation-comment ownership* — every cell is tested for `///` and `/** */`. Matrix *Trivia in a gap* — the `#if` member is finding 1, the others hold. The other matrices do not apply.

Other checks: every goal of the issue is addressed; RH8301-002, RH8302-002, RH8303-002, RH8304-002, RH8305-002, RH8307-002, RH8308-002, and RH8309-008 are each tagged on tests, and the named test no longer exists. Visible output (check 10): the expected values and the rule page follow maintainer answers 1 to 3, SHARED-FIX-003, or withhold a fix for a rare class. Scope: no edit outside the run.

## Architecture findings

_None._ The decision which comment documents a declaration has one owner, and the analyzer and the fix read it.

## Hints

- In a document with a syntax error, such as an unclosed brace, a member without an access modifier can parse as a local function, so its documentation is reported and the fix is offered (traced, not run). The compiler reads it the same way, and SHARED-FIX-011 leaves a text fix offered there.

## Follow-up candidates

_None._
