Role: auditor
Commit: 2e48239b71db688098c719e526c61f57d4d6e371
Verdict: pass

## Scope
Full audit. Head `2e48239`, base `origin/main` `5a93487` (the same SHA from `git ls-remote`, and the merge base, so it is merged). `f55b1fe` was committed on top meanwhile and touches only `sdd/work/`. The diff is what the handovers describe: one production file, three test classes, five spec files. `scripts/lane-check.sh bug-fix`: confirmed.

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Executed: `scripts/apply-fix.sh` for RH8204, RH8202, and RH8107 over 30 shapes each, LF and CRLF (fixtures outside the repository). Per rule: 24 arms fixed, 36 without a fix offered, 0 invalid results, 0 not converged, 0 line-ending drift. No arm lost text written behind a tag. Everything else is static tracing plus the results of the cleaner and the test roles.

- Withheld: `</T x="1">`, `</T/>`, `</T">`, `</T</T>`, `</T<!-- c -->`, `<T,/>`, `<T"/>`, `<T/ text`, `<T <c/>x</T>`, `<T x=1" text/>`, `x="1 ... "the" folder/>` over two lines, `x the="...` closed on a later line, `cref="C text`, `cref="C"D text/>`, `<T / text` at the end of a `/** */` comment on two lines.
- Fixed, with the text around the element kept: `< T/>`, `</ T>`, `<T<tab>/>`, `a="1"b="2"`, `xml:lang="en"`, `x="&bogus;"`, `cref="M:Foo"`, `name="x the file"`, `<T/>>`, a tag over three lines of a `/** */` comment with one line without `*`.
- Mixed: `<T<T/>`, `<T>a</T><T text`, `<T>a<T text</T> end > x`: the complete element is fixed, and the repaired one stays with its text or, for RH8202 and RH8107, goes with the removed element around it (SHARED-DOC-018).

Issue goals: no fix for an unclosed tag in the three rules, met; well-formed empty elements keep their fix, met; a regression test per rule, met (`VerifyNoCodeFixForEmptyElementWithoutClosingToken`). The qualifier "would take text with it" is dropped by Decision 6.

## Findings
_N/A — no confirmed finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| An own tag was repaired (`IsRepairedTag`) | Every token of the empty-element tag, or of the start tag and of the end tag, attributes and `cref` included; not the content | The span the fixes edit: `GetContentSpan` (RH8204), `GetElementRemovalSpan` (RH8202, RH8107); both rest on the ends of the same tags | Yes: every edited boundary is the end of an inspected tag | holds |
| End tag of its own (`HasOwnEndTag`) | Name and presence of the end tag | `TryGetElementToLayOut`, RH8309 `XmlElementSyntax` case, FMT-DOC-013 | Unchanged; they keep content and do not need the narrower condition (SHARED-DOC-017) | holds |
| Start tag directly in front of `*/` (`node is not XmlElementStartTagSyntax`) | The innermost node with the reported span | `TryGetElementToLayOut` refuses the same node, because it is no `XmlElementSyntax`; RH8309 walks the nodes and does no span lookup | Yes. A written end tag makes the element longer than its start tag, so no closed element is refused | holds |
| Offer in Fix All | `DocumentOrderFixAllProvider` calls `RegisterCodeFixesAsync` of the provider on each new text | Single fix | Same check, no stale span | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| May an element be removed or unwrapped | `DocumentationCommentCodeFixUtilities.CanRewriteElement`; callers RH8204 directly, RH8202 and RH8107 through `CanRemoveElement` | one owner |
| Was a tag repaired | `IsRepairedTag`, private in the same class; no other use of `IsMissing` or `ContainsSkippedText` for it | one owner |
| End tag of its own | `DocumentationCommentUtilities.HasOwnEndTag` in Core | one owner, unchanged |

## Assertion adequacy
Each row stands for the test of that name in every class of the three rules that has it.

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifyNoCodeFixForEmptyElementWithoutClosingToken` | The issue's input gets no fix | An offered fix, or another span | `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed` (span, LF and CRLF, `Parse` and `Diagnose`) | adequate |
| `VerifySpecificationExampleWithholdsFix...` (all but the attribute-value one), `VerifyNoCodeFixWhenClosingTokenOfTagIsMissing`, `VerifyNoCodeFixWhenTagWithWrittenClosingTokenIsRepaired`, `VerifyNoCodeFixWhenAttributeQuoteIsClosedByLaterQuote`, `VerifyNoCodeFixForElementWithRepairedTag`, `VerifyNoCodeFixForClosedElementWithRepairedTagInsideUnclosedOne` | A missing token or skipped text in either tag withholds the fix | An offered fix | same | adequate; each half of `IsRepairedTag` and each tag has a row that only it decides |
| `VerifyCodeFixForTagsReadWithoutRepair`, `VerifyCodeFixForEmptyElementDirectlyInFrontOfCommentEnd` | A complete tag keeps its fix | No fix, or another text | `VerifyCodeFixWithEndOfLine` (exact text) | adequate |
| `VerifySpecificationExampleWithholdsFixForAttributeValueWithoutQuotesAlone`, `VerifySpecificationExampleFixesCompleteTagsBesideAndAroundRepairedOnes`, `VerifyFixAllLeavesElementWithRepairedTagUnchanged`, `VerifyFixAllLeavesStartTagDirectlyInFrontOfCommentEnd` | Single fixes in sequence and Fix All correct only complete elements | Another text, another remaining diagnostic, or a fix on the result | `Verify` with marked remaining diagnostics, then the no-fix helper on the result | adequate |
| `VerifyNoCodeFixForStartTagDirectlyInFrontOfCommentEnd`, `...WithWhiteSpaceInFrontOfCommentEnd`, `VerifyNoCodeFixForTagWithoutClosingTokenDirectlyInFrontOfCommentEnd` | No end tag means no fix, on both sides of the span tie | An offered fix | no-fix helper | adequate |

Visible output (check 10): every changed expected value is decided. Withheld fixes follow from SHARED-FIX-003 where text is lost, from the unchanged part of SHARED-DOC-017 for the start tag in front of `*/`, and from `sdd/policy.md`, *Code-fix coverage*, for repairs that lose nothing (rare class, Decisions 1, 4, and 6). Kept fixes follow from RH8204-003 and SHARED-DOC-018. No rule page changed.

Special cases (check 11): two cheap syntactic checks in the existing owner, no new type; they are the refusal itself.

## Failure classes dismissed
Checked and holding: FC-001, FC-002, FC-003, FC-008, FC-015, FC-016, FC-017, FC-027, FC-031, FC-034, FC-044 (the check reads what the parser recorded and models nothing), FC-046 (linear in the tokens of the element's own tags, content not walked, no recursion of its own).

- FC-004, FC-005, FC-019, FC-020, FC-021 — the change adds no edit, it only withholds one; the matrices of a removed token and of trivia in a gap have no new cell.
- FC-006, FC-022 to FC-026, FC-028, FC-029, FC-036, FC-045 — no code is rewritten, renamed, or read by type; the span is inside a documentation comment.
- FC-007, FC-009 — the sweep converged in every arm, and each offered fix changed the document.
- FC-018 — no naming fix. FC-030 — the three fixes edit text and call no formatter.
- FC-010 to FC-014, FC-032 — no formatter code and no analyzer changed; no phase uses the changed helper.
- FC-038 to FC-043 — no unsupported shape or precheck involved (FC-040 is retired).
- FC-033 — the reproductions hold the issue's text behind the tag and run under LF and CRLF; `00-lead.md` observed the loss on `main` through the same surface.
- FC-035 — expected values come from the spec examples; the reproductions were red before the code change.
- FC-037 — no text-only claim is made.

## Architecture findings
_None._

## Hints
- `VerifyFixesKeepMarkedElements` is the same private method in the three test classes, as `CreateMethodWithComment` already was. It is test code without a defect and follows the present pattern.

## Follow-up candidates
_None new._ The RH8309 defect of `01-spec-author.md` is pre-existing and stays outside the run: `HasOwnEndTag` and the RH8309 fix are unchanged.
