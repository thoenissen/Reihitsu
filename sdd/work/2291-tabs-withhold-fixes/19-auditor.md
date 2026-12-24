Role: auditor
Commit: 76c629a3bd1ac8232f49298fee1ee14f5422d596
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope
Head `76c629a3bd1ac8232f49298fee1ee14f5422d596`; base `origin/main` = `git ls-remote origin refs/heads/main` = `2ad336e23ba83049e94fafbe83ddb0c38e549046`, merged. Full audit of the whole diff. `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.

"Sweep" below is a harness outside the repository, deleted after the audit. It took every source of the analyzer tests, injected strings and comments, and applied each offered fix singly on this head: once with tabs where RH5601 does not report them, once with spaces there. Part of the sources also ran against `origin/main`. It did not run the Fix All of the rules.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Formatter/ReihitsuFormatter.cs:811` (`WriteBackTrailingTrivia`, called at line 639), reached from `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider.cs:60-82` | FC-004, FC-021, FC-020 | – | PR-introduced | The RH5110 fix deletes the comment or `#pragma` between a type's closing brace and its `;`. See below. Owners: test implementer (test first), spec author (RH5110-003 or a new requirement), implementer | Refuse the class: withhold the RH5110 fix, by a cheap check. See below for the tests that touches |

### Finding 1

Input (`→` is a tab), the same under LF and CRLF:

```csharp
namespace N
{
    class K<T> where T : class
    {
        string _s = """
→→a
→→""";
    } /* c */;
}
```

`scripts/apply-fix.sh RH5110` on this head:

```csharp
namespace N
{
    class K<T>
        where T : class
    {
        string _s = """
                    a
                    """;
    }
}
```

`/* c */` is gone. On `origin/main` no fix is offered for this input.

Second input, no tab, the type in column 0:

```csharp
class E<T> where T : class
    {
    string _s = """
  a
  """;
    } // c
    ;
```

On `origin/main` the fix keeps `} // c` and `;`. On this head both are gone.

**Cause (read in the code).** A line of the body would start left of the declaration's line, so the body cannot keep its lines and is laid out in full. FMT-STRUCT-031 then removes the `;`, and what stood in front of it becomes trailing trivia of the `}`. `WriteBackTrailingTrivia` replaces the trailing trivia of the result's last token with the trivia that stood behind the original last token, the `;`. The marked token no longer exists, so nothing counts the comments the `}` now carries.

**What the spec demands.** RH5110-003 (*Code that cannot keep its lines*) demands the layout that formatting the declaration gives. `scripts/format.sh` keeps the text on both inputs: `} /* c */`, `} // c`.

**Why it is the run's.** The run opens two ways into this fallback that `main` did not have: tab-indented raw strings, which `main` refused, and raw strings of a type in column 0, which `main` moved to column 0. With a raw string indented with two spaces in an indented declaration, and with a wrapped line of code left of the declaration, `main` drops the comment as well.

**The class.**

| Axis | Fail | Hold |
|---|---|---|
| Declaration | class, struct, interface, record, extension block | – |
| Text in the gap | `/* c */`, two block comments, `/** d */`, `// c`, a comment on a line of its own, `#pragma` | `#if … #endif` (the `;` stays); text behind the `;`; `#region` (no fix offered) |
| Raw string | starts left of the declaration's line, with tabs or spaces, interpolated or not | every line keeps its place |
| Line ending | LF, CRLF | – |
| Fix | RH5110 | the other layout, clarity, and RH7004 fixes of the sweep with a comment injected in front of a `;`, `}`, `)`, or `,`: no other fix lost one |

**The refusal and existing tests.** Withholding wherever such text stands in the gap needs only `EmptyTypeDeclarationSemicolonAnalysisUtilities.HasMeaningfulTriviaInFrontOfSemicolon`, which RH5404 already asks. It would bring back the retired RH5110-005 and turn around tests that assert a fix where the body keeps its lines, such as `VerifyFixKeepsABlockCommentInFrontOfTheSemicolon`, `VerifyFixKeepsAnOwnLineCommentInFrontOfTheSemicolon`, `VerifyFixKeepsADirectiveInFrontOfTheSemicolon`, and `VerifyFixKeepsDisabledTextInFrontOfTheSemicolon`. Withholding only where the body falls back keeps those tests, but the fix has to learn that from the formatter. No existing test combines a body that falls back with text in this gap.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether a document withholds its fixes for a tab: `ReihitsuCodeFixProviderBase.MayOfferFixesAsync` | The whole diagnostic document, through `FormattingTextAnalysisUtilities.GetReportedTabs` | RH5601's analyzer and its fix | Same method, same spans | ok |
| Fix All candidates of the casing rules: `IsWithheld` | The candidate's own document; tab or hiding carrier | `MayOfferFixesAsync` for the single fix | Agree; a withheld name stays in its group (SHARED-CASING-010) | ok |
| Whether a rename changes a document with a hiding carrier: `RenameOutsideHiddenCodeAsync` | Every document the rename changes | SHARED-FIX-012 | Reached by the single fix and by Fix All; RH2001 asks for itself | ok |
| Whether a raw string of a part starts left of the target's line: `KeptPartLayout.RecordRawStringLinesLeftOfTarget` | Every moving later line of the literal, unfloored column | FMT-PIPE-035 | Agrees, also at exactly the target's column; the results that differ from `main` on space-indented code are section 9 of the change doc, in the 6 of 15 unexplained cases I opened | ok |
| What the write-back keeps behind the target: `WriteBackTrailingTrivia` | The trivia behind the original last token only | FMT-STRUCT-031, which moves trivia in front of a removed `;` | Do not agree where the last token is removed | finding 1 |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which tab RH5601 reports | `FormattingTextAnalysisUtilities.GetReportedTabs`; users: RH5601's analyzer, its fix, `ReihitsuCodeFixProviderBase` | one owner |
| No fix while such a tab stands in the document | `ReihitsuCodeFixProviderBase`; every provider derives from it and `RegisterCodeFixesAsync` is sealed | one owner; no per-fix `HoldsTab…` check is left in `src` |
| A copied line start writes a tab as one space | `BlankLineCodeFixUtilities.CopyLineIndentation` | one owner; the other callers of `GetLeadingWhitespace` read a length, or step back to the line where the comment starts (`UsingDirectiveOrderingUtilities`) |
| RH5202's own tab condition | RH5202-008 | the exception answer 2A of the second batch decides |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RH5103…TabTests` | A reported tab anywhere withholds; any other tab does not | A fix offered, or none | `VerifyNoCodeFixIsOffered`, `VerifyCodeFixWithEndOfLine` | ok |
| `RH4103`, `RH4107`, `RH4109` Fix All tests | Withheld names stay group members and are not renamed | `_total` instead of `Total` | `Verify`, both document orders | ok |
| `ReportedTabCheckCostTests` | The walk is linear in one token's trivia | Growth above the bound | cost test, listed in `CostTestCategoryTests` | ok, read and not run |
| `RH5404…LeftOfColumnZero…`, `…ExactlyInColumnZero…`, `RawStringThatWouldStartLeftOfColumnZeroIsLaidOutAndKeepsItsValue` | The literal keeps its value; the boundary column keeps its code | A changed value or layout | exact output; LF and CRLF for RH5404 | ok |
| `SpecExample…CopiesATabInsideACommentAsASpace` (RH5506, RH7004, RH8303) | One space per copied tab | A tab in the new line | exact output, LF and CRLF for RH5506 and RH8303 | ok |
| `RH5513…CountsAsOneColumn`, `…IsOffTheDepth` | A tab counts one column, both sides | Offered or withheld the other way | exact output and none offered | ok |
| RH5110's tests of the gap in front of the `;` | The text in the gap stays | A lost comment | exact output | no case whose body falls back; part of finding 1 |

## Failure classes dismissed
- FC-001, FC-002, FC-003, FC-015, FC-016 — traced in the two tables above; both sides of each boundary are tested.
- FC-005, FC-019 — covered by the enumeration of finding 1; no other fix of the sweep lost a comment. The sweep injected no directives.
- FC-006, FC-022 — the sweep found no new parse error and no changed literal value the diff causes; it compared syntax, not compilation.
- FC-007, FC-009 — the condition only withholds; no action is registered that cannot change the document.
- FC-008 — the Fix All providers take the same condition; casing groups traced.
- FC-010, FC-011, FC-012 — the formatter change only decides which mode lays a part out; `GetReportedTabs` advances with every step.
- FC-013, FC-014 — no analyzer's reporting changes and no rule is added.
- FC-017, FC-033, FC-034, FC-035 — assertion table; expected values follow the change doc, not a patched run.
- FC-018, FC-036 — renames still go through the Renamer; its safety checks are unchanged apart from where the carrier check is asked.
- FC-023, FC-024, FC-025, FC-026, FC-027, FC-029, FC-045 — the diff reads no identifier, member kind, or type; the sweep covers the shapes in the existing tests.
- FC-028 — `KeptPartLayout` serves only the document-scoped entry point with parts.
- FC-030 — no fix's target grows.
- FC-031 — changed summaries and inline comments read; they describe the code.
- FC-032 — the audited tree is the one the last cleaner built.
- FC-037 — the diff is not text-only.
- FC-038, FC-039, FC-041, FC-042, FC-043 — the precheck and its callers are unchanged; FC-040 is retired.
- FC-044 — no condition models a computed result; the tab check reads text.
- FC-046 — one linear walk per request. Fix All of RH5103 on 60 to 480 diagnostics: 1.0 to 4.1 s here, 1.0 to 3.3 s on `main`, one run each on a machine that was not idle.

Checks 8 to 11: no `TODO` and no tracker number in the diff; no edit outside the run's scope; each changed expected value I read is decided by a maintainer answer or a section of the change doc; no special case for a rare class is added, and the diff removes production lines on balance (337 added, 525 removed).

## Architecture findings
_None._ Finding 1 has one place and one decision.

## Hints
- RH5104 and RH8401 can turn a tab in front of a later `///` line, which RH5601 does not report, into one it does, because the line stops being part of a documentation comment. The tab stays where it stood, so SHARED-FIX-016 does not reach it, but the file then offers no fix until RH5601's ran.

## Follow-up candidates
- RH5110 with a space-indented raw string or a wrapped line of code left of an indented declaration: the comment in front of the `;` is lost on `main` as well. Same place as finding 1, so its repair should close it; a candidate only if it does not. It damages user code; no corpus hit (`src` searched).
- The three candidates in `00-lead.md` stand as recorded.
