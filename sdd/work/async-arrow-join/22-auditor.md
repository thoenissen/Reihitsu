Role: auditor
Commit: ceb7f5c47b2894306613c81dfdaf58e4708d9d68
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md` (decisions 15 and 16), `16-auditor.md`, and `17` to `21`.

## Scope

- Head: `ceb7f5c47b2894306613c81dfdaf58e4708d9d68`. The checkout is the head.
- Base: `origin/main` and `git ls-remote origin refs/heads/main` are both `82ad10a2c30e1a1603e41304ae30065b9e929774`, and `git merge-base --is-ancestor` confirms it is merged. `scripts/lane-check.sh behavior-change` reports `confirmed`.
- **Repair delta** against `e01569762cb941f7134f5879883224c980151429`. Outside `sdd/work/`, the delta touches 4 files:
  - the RH5110 provider guard (+11/−20);
  - four tests in `RH5110…CodeAroundTheClausesTests.cs`;
  - RH5110-003 (the tab paragraph, *Why*, `Uses`, and a new `B`/`D`/`E` example);
  - the change doc's availability subsection and its decision entry.
- The diff is the one `17` to `21` describe.
- The repair changes the spec, but only in what #4, #5, and the *Why* hint of `16` asked for, so it has not grown into an unrelated surface. I audited the spec text together with the guard and the tests rather than running a full audit.
- I executed nothing this round. Everything below comes from static tracing, together with the guard-disabled runs that `18` reports.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 4 | closed | The change doc's lead-in and availability subsection now name the code in front of the first clause and a body. They add the `B`/`D`/`E` input, with `main`'s fix result as *Before* and "no code fix is offered" as *After*. RH5110-003 gains the same input as an example. Four tests pin it: the verbatim example, `c` (head), `d` (method body), and `e` (type body). `18` reports that each of them fails under LF and CRLF when the guard call is disabled. So narrowing the guard to the expression part now fails a test, which was the gap. |
| 5 | closed | The `KeepsItsColumn` loop is gone. The guard now reads: the line of `part.End` is later than the line of `part.Start`, and `[line start, part.Start)` holds a tab. The old and new guards are equivalent (*Guard scope*), and the summary no longer mentions lines that keep their column. RH5110-003 drops "or none of its later lines moves". |
| Hint (*Why* wording) | closed | The *Why* now explains the width of each kind of tab: four spaces in the whitespace of the code (FMT-TAB-001), kept inside a comment or literal (FMT-TAB-003), and written back as written in front of the target's first token (FMT-PIPE-018). I checked each citation against its requirement text, and `Uses` gains FMT-PIPE-018 and FMT-TAB-003. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| – | – | – | – | – | – | None | – |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The part spans lines (precondition) | The line of `part.End` compared with the line of `part.Start`. `part.End` is `last.Span.End` (`GetTokenRunPart`), the end of the last token with no trailing trivia. So a part that ends at a line end does not count as spanning into the next line. | The old loop over later lines `< part.End`, cut short at the first line where `KeepsItsColumn == false` | Equivalent. The last line of a part that spans lines holds the end of its last token. That token is always `;`, `}`, or the token in front of `where` (`)`, `>`, or an identifier), which is a one-line token that starts on that line. On such a line, `KeepsItsColumn` returns `false`: it is not blank, it holds no directive, and a column-0 comment there fails `FindToken(position).SpanStart >= lineEnd`. So the old loop returned `true` there at the latest, and the new condition gives the same answer for every part. | agrees |
| A tab on the first token's line, in front of it | `[firstLine.Start, part.Start)` as raw text | `KeptParts` measures the first token's column from the start of its line | Unchanged from `16`: same span, same boundary | agrees |
| A tab in front of a later line that moves | Not in this guard | The shared `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart` (SHARED-FIX-013), unchanged | One owner per cell. RH5110-003 now states the split ("spans lines" for the first line, "a later line … that moves" for the others). | agrees |
| A part on one line | No withholding | The shared helper skips a one-line part. RH5110-003's "where that code stands on one line" applies. | Same as in `16`, pinned by `P` and `Q` | agrees |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Tab withholding of layout-only fixes | `rg -n "HoldsTabInFrontOf\|KeepsItsColumn" src --type cs` finds four owners: the shared `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart`, `SyntaxIndentationUtilities.KeepsItsColumn` / `HoldsTabInFrontOfMovingLine*`, `KeptPartLayout`, and the private RH5110 guard. The RH5110 guard no longer calls `KeepsItsColumn`. | Unchanged from `16`. The private guard decides only the first-line cell, which no shared owner decides. The overlap stays withhold/withhold. Acceptable. |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifySpecificationExampleOfATabOnTheFirstLineOfAHeaderOrABodyThatSpansLinesWithholdsTheFix` (`B`, `D`, `E`, verbatim from RH5110-003) | No fix for a tab on the first token's line of a header or body that spans lines. The three diagnostics stay. | Any action offered | `VerifyNoCodeFixIsOffered`, LF and CRLF | adequate. The markup matches the spec example token for token, and the tab is a real tab in the spec and `→` in the test. It fails with the guard disabled (`18`). |
| `VerifyNoFixIsOfferedForATabInFrontOfAHeaderThatSpansLinesBehindAMemberOnItsLine` (`c`) | Head part, a tab in the whitespace between members on one line | A fix offered | same | adequate. It fails without the guard (`18`). |
| `VerifyNoFixIsOfferedForATabInsideACommentInFrontOfTheOpeningBraceOfAMethodBody` (`d`) | Body part of a method, a tab inside a comment in front of `{` | A fix offered | same | adequate. It fails without the guard (`18`). |
| `VerifyNoFixIsOfferedForATabInsideACommentInFrontOfTheOpeningBraceOfATypeBody` (`e`) | Body part of a type | A fix offered | same | adequate. It fails without the guard (`18`). |

Check 10 (visible output): the four tests assert that the fix is withheld, which is a visible availability change. Decision 15 decides it as a withheld fix for a rare class, and the change doc lists it. No expected value is left undecided.

## Failure classes dismissed

I reuse evidence that is byte-identical to `10-auditor.md` and `16-auditor.md`: the formatter, `PropertyLayoutLineBreakRewriter`, `ExpressionBodiedTransformUtilities`, the shared helpers, and the formatter tests are all unchanged by this repair. That covers FC-004 to FC-014, FC-018 to FC-030, FC-032 to FC-036, and FC-038 to FC-046. Only the classes the repair can reach are listed here:

- **FC-001.** The span is unchanged, and the new precondition is equivalent to the old one (*Guard scope*).
- **FC-002.** The qualifier "spans lines" is now explicit in the code, the summary, and RH5110-003.
- **FC-003.** Both sides are pinned. Withholding is pinned for the expression (round 1) and now for the head and body parts too, and offering is pinned by `P` and `Q`. Head and body parts on one line have no separate test. They go through the same condition with no per-kind branch, as `18` argues, and that holds.
- **FC-007, FC-008, FC-009.** No fix result changed, and the guard only withholds.
- **FC-015.** See *Policy ownership*.
- **FC-016.** The siblings are the head (`c`), a method body (`d`), a type body (`e`), and the expression (round 1), all pinned.
- **FC-017.** See *Assertion adequacy*.
- **FC-031.** The guard's summary describes the new condition, and `root` and its `<param>` are both removed. The provider has no `TODO`, no commented-out code, and no tracker reference. The `Reihitsu.Core` using is still needed for `SyntaxTriviaUtilities`.
- **FC-037.** The repair changes compiled code, and I made no text-only claim.
- **FC-044.** The guard is still a plain text scan and models no column.

## Architecture findings

_None._

## Hints

_None._

## Follow-up candidates

_None new._ `00-lead.md` already registers the shared tab-withholding candidate, the `g` analyzer gap, and the rename cleanup.
