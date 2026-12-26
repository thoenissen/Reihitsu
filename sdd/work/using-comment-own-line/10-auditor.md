Role: auditor
Commit: e2b27d4a424cb20b03592a9d665adf96c3a6d176
Verdict: pass, text cleanup

The prompt carried no intended fix, cause, or hoped-for verdict.

## Scope

Full audit of `git diff 1ef8528b HEAD`. The checkout is e2b27d4, `git ls-remote origin refs/heads/main` is 1ef8528b14dce50e116f9f312accb502c37cdd9f and is an ancestor of the head, and the diff is what 05 to 09 describe. `scripts/lane-check.sh behavior-change`: confirmed.

Both findings are confined to text: #1 to a change doc, #2 to an XML comment on a private method. Neither can reach compiled behavior, diagnostics, or rule metadata.

Runs, all on fixtures outside the repository:

- 8170 generated inputs: seven fronts (`{` on its own and on the namespace's line, `;` of a file-scoped namespace, of an extern alias, of an extern alias behind each of these, start of file) x 14 forms of the text between the front and the first directive x 13 forms of what leads the second directive (12 comment forms, or none) x zero, one, or two blank lines x `// w`, `/// w`, or nothing behind the first directive x the comment in or out of the formatter's column. Combinations of a comment behind the first directive with a blank line were sampled only for `//` and `///`.
- `scripts/format.sh --force` twice on this head and on a copy of `main`. No token or comment is lost, no line ends in whitespace, and every leading comment starts its line. Ten outputs are not stable; the same ten are unstable on `main` (see *Hints*). Where nothing leads the second directive, or the text in front already ends its line, no output differs from `main`.
- `scripts/apply-fix.sh RH7207` on the same inputs, LF and CRLF: 6702 fixed in one iteration each, 9638 without an offered fix, none not converged, no line-ending drift. Behind a `{` or a `;` directly in front of the directive, the comment keeps its column, the directive that shared the line takes it, no whitespace stays behind the token, and the blank lines are those of FMT-USING-013. The run on `main` ended early, so "unchanged" is shown for the fix on a sample: the inputs whose text in front ends its line and those no comment leads (one namespace of each kind, an extern alias, start of file), and four further shapes. All results are identical to `main`.
- Further shapes by hand: `global using`, a third directive in a column of its own, nested namespaces of which one is refused, no final line break, `#region` and `#pragma` around the block, a documentation comment behind the block's last directive.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `sdd/changes/2026-12/using-comment-own-line.md`, *Visible output changes*, change 7 (line 579: "With `/* */`, the formatter already gave this output; only the code fixes are new"), and change 6 | none; the rule is `sdd/README.md`, *Change docs*: the section lists every visible change | – | PR-introduced | The statement is wrong behind the `;` of an extern alias directive, where the formatter's output changes for `/* */` in two shapes the doc does not show. (a) `extern alias X; using Microsoft.Win32;` above a `/* v1` / `v2 */ using System;` that spans two lines: `main` writes a blank line above the comment and RH5020 reports nothing; this head writes none and RH5020 reports the comment. (b) The same with a blank line above `/* v */ using System;`: `main` drops the blank line, this head keeps it. Both outputs also occur with `/* h */` behind the `;`. The outputs themselves are right and decided, see *Visible output* below | Correct the sentence, and show both shapes with input, before, and after; the pull request names them as well, because the doc told the maintainer that this output does not change. Owner: spec author |
| 2 | low | `UsingDirectiveOrderingRewriter.RestitchTrivia`, `<param name="firstLeadingTriviaPrefix">` | FC-031 | – | PR-introduced | The new method documents the argument as "The whitespace prefix of the block's first leading trivia". At this call it also holds the header kept at the top, the line break of FMT-USING-013, the kept blank line, and the comment's whitespace. `StartLineOfFirstComment` and `UsingLeadingTriviaBuilder.CreateLeadingTrivia` describe the same value correctly | Use the wording of `StartLineOfFirstComment`; `CreateLeadingTriviaOfLaterDirective` carries the same older text. Owner: implementer |

### Visible output

Every changed expected value is decided: by the answers to questions 1 to 8, by the examples of FMT-USING-011 and FMT-USING-013, or by an unchanged requirement. For the two shapes of #1 it is FMT-BLANK-018: no blank line is inserted above a comment glued to the directive, and the author's is kept. Question 7 also named shape (a) with its output, though not that `main` differs. No undecided visible output.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The text in front of the first position does not end its line (`StartLineOfFirstComment`) | The last trivia other than whitespace in the trailing trivia of the token in front plus the rebuilt prefix (whitespace, then header), through `SyntaxTriviaUtilities.EndsLine`; the start of a file without a header counts as no text | `DetachHeaderOfOriginalFirst`, which adds the first line's whitespace where the header `EndsLine` | Same predicate on the same last trivia, so exactly one of the two writes the whitespace of the first position | holds |
| Another directive takes the first position | `sourceIndices[canonical[0]] > 0` | `ReferenceEquals(canonical[0], originalFirst)` in `DetachHeaderOfOriginalFirst` | The detached first directive keeps index 0 | holds |
| A comment leads the directive and starts its line | `UsingDirectiveOrderingUtilities.IsLedByComment`, which skips what trails the directive in front | `HasBlankLineAbove`, `GetSourceLayout`; SHARED-USING-008 | Same helper | holds |
| Below an opening brace, no blank line | No header, and the token is `{`; a comment that trails the brace is in its trailing trivia after `KeptDocumentationComments.Settle` | `JoinOrSeparateDocumentationComments`, `BraceBlankLinePolicy` (FMT-BLANK-007), RH5022 | A header on its own line below the brace keeps the blank line in both | holds |
| The line break belongs to the token in front (`OrganizeScope`) | The first directive's leading trivia starts with a line break, and the token's trailing trivia holds none | `JoinOrSeparateDocumentationComments`, which also inserts a line break first, behind a `///` | A settled `///` behind the token is followed by a line break there, so the second case never moves one | holds |
| Which directives take the comment's column | `directivesStartingTheirLine` with the new `scopeIndentation` | `LeadLastDirectiveWithItsDocumentationComments`, which gets the same value | Agree | holds |
| The fix is offered | `ReportedCommentLineUtilities` (SHARED-FIX-017), unchanged | FMT-USING-013 | Offered for a comment that ends on the directive's line, withheld for every comment on the first directive's line | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether a trivia ends its line | `SyntaxTriviaUtilities.EndsLine` | one owner, reused |
| What leads a directive, and the blank line above it | `UsingDirectiveOrderingUtilities.IsLedByComment`, `HasBlankLineAbove` | one owner, reused |
| Removing layout at the end of trivia in the using phase | `UsingTrailingTriviaBuilder.StripTrailingLayoutTrivia` | one owner, made public |
| The line break in front of the comment | `StartLineOfFirstComment`; the line-break phase starts lines only where none is ended (FMT-BREAK-002, FMT-BREAK-064) | one owner; no prediction |
| The path of the seven fixes | `UsingDirectiveCodeFixUtilities.OrganizeScopeUsingsAsync` | one path; the pipeline's `Visit` methods and this entry point share `UsingDirectiveOrderingRewriter.OrganizeScope` |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `UsingDirectiveCommentLineStartTests` (60 cases) | The formatter's exact text for every front, comment kind, position, and blank-line case | Any other line break, blank line, or column, an unstable second pass, or a phase output that does not parse back | `AssertRuleResult`: LF and CRLF, second pass, each phase alone, FMT-PIPE-021 | adequate |
| `RH7207...CommentLineStartTests`, fix results | The exact text of one fix, whitespace behind the token and columns included | A formatted-away difference; the raw comparison of `ApplyCodeFixAsync` shows it | `VerifyUnderBothLineEndings` | adequate |
| `CommentOnTheLineOfTheFirstDirectiveWithholdsTheFix` | No fix where a comment shares the first directive's line | An offered action | `VerifyNoCodeFixIsOffered`, LF and CRLF | adequate |
| `FixesOfNestedNamespacesChangeOnlyTheirOwnBlock`, `FixAllCorrectsEveryDiagnostic` | Two blocks, one iteration, no edit of the other block | A changed nested block or a stale position | `VerifyFixAllInOneIterationWithEndOfLine`, `FixAllScenario` | adequate |
| The seven green cases (four formatter, three fix groups) | The other side of each boundary | A line break where the text ends its line, where no comment leads, or where the first directive stays | as above | adequate |

## Failure classes dismissed

Checked against the code or a run, no defect: FC-001 to FC-005, FC-007 to FC-010, FC-012, FC-013, FC-015 to FC-017, FC-019 to FC-021, FC-026, FC-027, FC-030, FC-033 to FC-035 (expected values agree with the specs and with a corpus written from them). FC-031 gives #2.

- FC-006, FC-022 to FC-025, FC-036, FC-045 — no token, literal, name, member, or type is changed or read.
- FC-011 — no loop-until-stable is added.
- FC-014 — no new rule.
- FC-018 — no rename.
- FC-028, FC-029 — no node-level target and no paired layout; the entry point reads the scope in its document.
- FC-032 — the merge of `main` behind the cleaner changed the blank-line phase, so the focused tests of 08 were run again on this head: formatter `~Using|~HeaderElement` 550 passed, analyzer `~RH720|~UsingDirective|~RH5114` 604 passed, 0 failed.
- FC-037 — no text-only claim.
- FC-038 to FC-043 — no shape is declared, and the new output puts no comment into a declared gap.
- FC-044 — no result of another component is modelled; the comment's written whitespace is read, not a later column.
- FC-046 — one token replacement per scope; the entry point no longer visits nested scopes.

Special cases (check 11): the change is the requested behavior, one condition and one line break without a new type, so it is not machinery for a rare class.

## Architecture findings

_None._

## Hints

- `RestitchTrivia` takes three collections as one tuple to stay within the parameter limit (08). Correct and private; a later change of this method could pass them as one value from `GetSourceLayout`.
- The formatter's case of #1 (a), a two-line `/* */` behind an extern alias directive, has no test of its own. The two-line `/** */` next to it pins the same path, because the phase handles both as the same ordinary comment.
- *Formatter phase ownership* names the new decision, but its guard column does not name `StartLineOfFirstComment`; the spec author can add it with #1.
- Unrelated and on `main` as well: ten of the generated inputs need a second formatter run, see below.

## Follow-up candidates

- A blank line between two `///` comments below a `{ /// h` line is removed only by the second formatter run when the reorder moved them there: `{ /// h`, `using Microsoft.Win32;`, `/// v1`, blank line, `/// v2`, `using System;`. Same on `main`. No code or comment is damaged; no corpus hit. Structural cause: comments that stay separate in the tree although the parser reads the output as one (FMT-PIPE-021). It belongs to the entry `squad/deferred/doc-comments-separated-by-blank-line-at-end-of-file.md`: a sighting for `register`.
