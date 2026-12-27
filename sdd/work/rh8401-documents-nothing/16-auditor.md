Role: auditor
Commit: e638dc8c6913b755036a7ed9f6af13f9ec516c58
Verdict: findings

## Scope

Repair round 1 of thoenissen/Reihitsu#1341: the delta from `96bf286` to `e638dc8`. `origin/main` is 09564af018befdc1513344b16982061559ff9290 (checked with `git ls-remote`; it is the merge base). Outside the work folder the delta changes the RH8401 code-fix provider, its test class, `RH8401.md`, the change doc, and `requirement-ids.txt`, as the handovers describe. The scope did not grow: the spec changes are the ones decisions 7 and 8 order. Evidence of `09-auditor.md` for unchanged code is reused. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Run, in a disposable harness outside the repository that references the Release assemblies of `e638dc8` and, for comparison, of `96bf286`; harness and worktree are deleted:

- **Random documents.** Type bodies built from conditional groups on `X` and `Y`, `///` remarks, `///` and `/** */` comments with XML, ordinary comments, attributes, fields, and method braces. For each offered fix, the documentation the compiler attaches to every declaration was compared before and after in all four builds, and the offer was compared between the modes `Parse` and `None`. `e638dc8`: 65,971 valid documents, 53,699 fixes offered, 48,700 withheld, 0 changed documentation, 0 mode differences. `96bf286`, as a check of the harness: 144 changes in 4,710 documents.
- **Cost and stack depth** of the fix registration (finding 2).
- `scripts/apply-fix.sh --diagnostics-only RH8401 src`: 0 diagnostics in 1,082 files, so the withheld fixes concern no file of `src/`.

### Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Members a to e are withheld by RH8401-009 (a: `VerifyNoCodeFixForACommentWithXmlInFrontOfAnActiveBranchWithMoreDocumentation` and the first spec example; b to d: the first spec example; e: the third). Members f to h hold: f is withheld as well, g is not reported, and h keeps its fix (`VerifyFixIsOfferedForACommentWithXmlInADocumentWithOtherDirectives`). The random documents found no further member |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | high | `RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider.RegisterCodeFixesCoreAsync`, the `root.GetFirstDirective(...)` line | FC-046 | – | PR-introduced (by the repair) | The search for a conditional directive recurses once per nesting level and overflows the stack on a long operator or call chain, which ends the host process; it also runs again for every diagnostic of a document. See below | Search without recursion, and once per tree. See below |

### Finding 2

`GetFirstDirective` calls itself for every child that contains a directive. A left-nested expression with any directive at its first operand, also a `#pragma`, is as deep as the chain is long. The parser reads such a chain without an error, and the compiler accepts it.

```csharp
class C
{
    static string M()
    {
        /// Remark
        var x =
#if DEBUG
            "debug"
#else
            "release"
#endif
            + "text"
            + "text"   // ... 3,500 times in all
            ;

        return x;
    }
}
```

Asking for the fix of `/// Remark` ends the process with `Stack overflow`, repeated in `CSharpSyntaxNode.GetFirstDirective` and called from `RegisterCodeFixesCoreAsync`. An application cannot catch it. In the IDE or `dotnet format`, the code-fix host process ends.

Measured with a stack of 1.5 MB, the .NET default for thread pool threads on Windows, and of 1 MB:

| Input | `96bf286` | `e638dc8` |
|---|---|---|
| The input above, 3,500 operands, 1.5 MB | fix offered | stack overflow |
| The same behind a run of all 356 analyzers of the package, 1.5 MB | fix offered | stack overflow |
| `1 + 1 + ...` with a `#pragma` in front of the first operand, 3,000 operands, 1 MB | fix offered | stack overflow (about 2,320 levels fit) |
| `this.N().N()...` with a `#pragma` in front of `this`, 3,000 calls, 1 MB | fix offered | stack overflow |

On this Linux machine the default stack of a thread pool thread is larger and 8,000 operands pass. `apply-fix.sh` runs with 64 MB, so it does not show the defect. The real host was not run: `dotnet format` of SDK 11.0.101 refuses the assemblies built here (CS9057).

The second member is the repetition. `BatchFixer` registers once per diagnostic, and every registration walks all directives of the document up to the first conditional one. Methods in a `#region` each, with one remark each, time to register all fixes:

| Diagnostics | `96bf286` | `e638dc8` | `GetFirstDirective` alone |
|---|---|---|---|
| 1,000 | 41 ms | 556 ms | 348 ms |
| 4,000 | 257 ms | 5,416 ms | 5,444 ms |

The search alone grows about 16 times for 4 times the input. Applying each fix still costs more in total (about 8 ms per action), so this member alone would be medium. `ReihitsuCodeFixProviderBase` keeps its own per-tree verdicts for exactly this reason.

Members of the matrix *Cost on the analyzer path*:

| Member | Verdict |
|---|---|
| Left-nested binary chain with a directive at its deep end | fails |
| Member access and invocation chain with a directive at its deep end | fails |
| Nested parentheses, brackets, braces | holds as a fixture of this change: the parser itself recurses there and reports CS8078 first (`failure-classes.md`; traced, not run) |
| Chain of any length without a directive in it | holds: only nodes that contain directives are entered (10,000 operands run at 1 MB) |
| Many diagnostics, many directives in front of the first conditional one, or none | fails (quadratic) |
| Many diagnostics, no directive | holds |

Suggested change, for the owner to re-derive: an iterative search such as `root.DescendantTrivia(static node => node.ContainsDirectives).Any(SyntaxTriviaUtilities.IsConditionalDirective)`, the form `PrescribedRegionNameUtilities` already uses. The same kind of search passed 10,000 operands on a stack of 256 KB. For the repetition, keep the verdict per syntax tree, as the base class does for its own. No test of the run covers the cost of the code fix (`12-test-implementer.md`, *Not covered*); the change needs one with a deep chain that holds a directive, on a small stack, and one that registers many diagnostics in a document with many `#region` directives. No visible output changes.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The document holds a conditional directive | the whole tree, active directives only | RH8401-009, "anywhere" | an excluded directive always lies in a group with an active one; text in a comment or string is no directive (tested) | agree |
| A directive stands next to the comment | leading trivia of the comment's token, in front of and behind the comment | RH8401-009, between the last code in front and the next code behind | the root is always parsed with documentation comments, so a comment behind code is leading trivia as well, also in mode `None` | agree |
| An earlier documentation comment stands in front | the same trivia in front of the comment | RH8401-008 and the third condition of RH8401-009 | one method serves both; without a conditional directive, the condition is the one of `96bf286` | agree |
| The reported comment holds XML | its content nodes | the analyzer's `HoldsXml` | same helper | agree |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which directives are conditional | `SyntaxTriviaUtilities.IsConditionalDirective` | one owner, reused |
| Whether a document holds a conditional directive | this provider; `RH8201InheritdocShouldBeUsedCodeFixProvider.HasConditionalInterfaces` asks for `#if` over the files of several types | two one-line API calls with different questions, no policy copy |
| Which earlier comment counts | `HasEarlierDocumentationComment` | one owner for RH8401-008 and RH8401-009 |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The nine new `VerifyNoCodeFix...` tests | exact diagnostics, no action for any of them | an offered action, a missing or extra report | `VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode`, `VerifyNoCodeFixIsOffered`; three modes, LF and CRLF | adequate; each part of RH8401-009 has a test in which only that part withholds the fix |
| The five new `VerifyFixIsOffered...` tests | the other side of each condition: code between, no XML or `/** */` in front, only other directives, directive text that is no directive | a withheld fix or other text | `VerifyCodeFixInEveryDocumentationMode` | adequate |
| `VerifyFixAllLeavesCommentsWithheldForAConditionalDirectiveAsTheyAre` | one Fix All and the single fixes convert only the offered remarks | a converted withheld comment, a further pass | `Verify` with marked fixed state, one Fix All iteration | adequate |
| (missing) | registering the fix neither exhausts the stack nor grows quadratically | – | – | finding 2 |

## Failure classes dismissed

- FC-001, FC-002, FC-003 — *Guard scope* above; both sides of every condition are tested.
- FC-005, FC-019, FC-020, FC-021 — conditional directives in front of, behind, and away from the comment, active and excluded, and a comment behind code: tests and random documents.
- FC-004, FC-006, FC-018, FC-022 to FC-030, FC-036, FC-045 — the edit is unchanged; the repair only withholds it.
- FC-007, FC-008, FC-009 — no new action. In a document with a conditional directive, no comment with XML is ever converted and a remark is offered only without an earlier documentation comment, so the verdicts do not depend on the order of the fixes.
- FC-010 to FC-014, FC-038 to FC-043 — no formatter phase, precheck, or formatting call is involved.
- FC-015, FC-016 — *Policy ownership* above.
- FC-017, FC-033, FC-034, FC-035 — *Assertion adequacy*; the expected values are the examples of RH8401-009 or follow from its text.
- FC-031 — the summaries of `CouldChangeDocumentation` and `HasEarlierDocumentationComment` describe the new code; the comment about parsed documentation moved with its line. No `TODO`, no tracker number.
- FC-032 — no formatter change. FC-037 — not a text-only change.
- FC-044 — no condition is evaluated and no excluded branch is read. A string or comment that an excluded branch opens is the decided gap of SHARED-FIX-012.

Visible output (check 10): every new expected value withholds a fix that SHARED-FIX-003, SHARED-DIAG-008, and SHARED-FIX-009 demand to withhold or that belongs to a rare class (0 reports in `src/`), or keeps a fix by RH8401-004 and RH8401-007. The rule page is unchanged in the delta. Scope: no edit outside the run.

## Architecture findings

_None._

## Hints

- `RH8201InheritdocShouldBeUsedCodeFixProvider.HasConditionalInterfaces` calls the same recursive API for whole files (on `main`; traced, not run). It was the neighbor the repair names, so a repair of finding 2 should not copy it.

## Follow-up candidates

- Pre-existing, unrelated to the run: `RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer.IsFlattenableAddition` ends the analyzer's process with a stack overflow on a string concatenation of 4,000 operands with a stack of 1.5 MB (run at `96bf286`, whose RH1003 is `main`'s; 3,500 pass). At 3,500 operands, RH2009's analyzer reports `AD0001`. The caller is any build or IDE analysis. It does not damage user code; corpus: `no corpus hit` (not searched for a chain of this length). No structural cause.
