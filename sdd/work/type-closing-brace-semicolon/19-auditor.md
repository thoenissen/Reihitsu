Role: auditor
Commit: 56f7b21bd540170a1839e4ac6dd94d4aa2144937
Verdict: pass

Repair round 2. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Repair delta `23ba32c8f31fb3b6a44f326c8355736431484594..56f7b21bd540170a1839e4ac6dd94d4aa2144937`. The checkout is the head, `git ls-remote` gives `92b97eed6b798a8169edbc5a6ce30ce204c9a88e` for `main`, and that commit is merged. Outside `sdd/work/`, the delta changes three files: the RH3108 code fix, one sentence of FMT-INDENT-040, and the `Why:` of FMT-STRUCT-031. No test, rule page, normative outcome, or change doc changes, so the scope did not grow. `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed`. Everything else is byte-identical to the tree of `14-auditor.md`, whose evidence stands.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | The private loop is gone; `GetRemovalSpan` takes the end of the run from `AdjacentTokenSpacingUtilities.GetWhitespaceRunBehind`. U+FEFF run, see below; U+001A by the owner's definition and the run in `16-implementer.md` |
| 2 | closed | The sentence refers to FMT-STRUCT-031 "in either case" and gives its two members as examples ("such as"), so `};` of an extension block below a conditional directive is covered |
| Hint of `14-auditor.md` | closed | The passage about pairing braces names "the declaration's closing brace" and stands behind the example it explains; "the gaps between the brace and the semicolon" has its noun. No statement was lost or changed in the move |

## Findings

_N/A — no finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Nothing but whitespace behind the semicolon (`whitespaceEnd == line.End`) | From the semicolon's end to the first character that `SyntaxFacts.IsWhitespace` rejects | The former loop, bounded by `line.End` | The bound is no longer written out, but holds: `IsWhitespace` rejects every line break `SourceText.Lines` splits at (CR, LF, U+0085, U+2028, U+2029), and the helper stops at the end of the text, where `line.End` is the text's length. Inside a line, the new set contains the old one and adds U+FEFF and U+001A | ok |
| The semicolon token | `root.FindToken(diagnostic.Location.SourceSpan.Start)` | The analyzer reports the token's own span (RH3108-004) | Same span as before; the token is used only for its positions, against the text of the same document | ok |
| Offer the fix (gap in front) | Unchanged | Unchanged | Still reads `char.IsWhiteSpace`, so U+FEFF or U+001A there withholds the fix; safe, a rare input, and the shared owner that other fixes call too | ok, as in `14-auditor.md` |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whitespace run behind a token | `AdjacentTokenSpacingUtilities.GetWhitespaceRunBehind`; callers are its own class and the fixes of RH6005, RH6021, and RH3108 | one owner |
| Which kept semicolons stand on the brace's line | FMT-STRUCT-031; FMT-INDENT-040 refers to it without a closed list | one statement |

## Assertion adequacy

_N/A — the repair adds and changes no test._ The existing rows of the RH3108 `SharedLineTests` pin both outcomes of the changed condition (whitespace only behind the semicolon, and other text behind it) as exact text. No test pins U+FEFF, which decision 13 accepts.

Run by me: `scripts/apply-fix.sh RH3108` on one file under LF and CRLF, with a semicolon that starts its line and has behind it U+FEFF; a space, U+00A0, a space, and U+3000; two spaces and a class; nothing, at the end of the file. The first two go with their whole line, the class starts its line in the semicolon's column, and the last semicolon leaves the closing brace as the end of the file. `2 fixed, 0 not-converged, 0 invalid-result, 0 line-ending-drift`.

## Failure classes dismissed

Checked on the delta and holding: FC-001, FC-002, FC-003 (guard table); FC-015 (ownership table); FC-016 (no whitespace loop is left in the fix); FC-004, FC-005, FC-021 (the removed span still ends at the first character that is not whitespace, so a comment behind the semicolon stays out of it); FC-007, FC-008 (the run above converged; batch application still works on positions of the original document); FC-026 (the token comes from the diagnostic's span); FC-031 (the summary and parameters of `GetRemovalSpan` and `ApplyCodeFixAsync` describe the new code); FC-032 (the cleaner built and tested fbc569b; only `sdd/work/` follows).

All others: the delta does not touch what they describe; the dismissals of `14-auditor.md` stand.

## Architecture findings

_None._

## Hints

_None._

## Follow-up candidates

_None._
