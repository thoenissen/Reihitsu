Role: spec author
Commit: 635c519
Verdict: spec written

Second architecture refusal after the refusal audit: lead decision 17 of `00-lead.md`, finding #5 of `23-auditor.md` (members a-e). My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond that recorded decision.

## Changed requirements

- RH7501-004 — The fix moves the `break` behind the block — changed:
  - New second condition: the block's closing brace ends its line. No token may follow it before the next line end. A line end is the end of a line outside a comment, so a line break inside a comment that spans several lines is not one. A comment behind the brace is followed by a line end before the next token.
  - The documentation-comment condition (now the fifth) gains a fifth place: "behind the block's closing brace on the brace's line". The placement sentence says that, when parsed, such a comment is the leading trivia of the token behind the brace and still stands on the brace's line. A new sentence sets the boundary: a non-documentation comment behind the brace, on one line or on several, does not withhold the fix. It stays behind the brace, and the `break` starts below the comment's last line.
  - `Why:` gains two points. A token sharing the brace's line would make the fix rearrange that line. A parsed documentation comment behind the brace leaves the brace's own trivia without a line end, while in None mode the comment and its line end belong to the brace. The fix therefore withholds in every mode.
  - New positive example (before the "shares its line" negative example) with four cases: `} // after the block`, `} /* after the block */`, `} /**/`, and `} /* after` / `the block */` (multi-line, then a line end). In every case the comment stays behind `}` and `break;` goes on the next line at the brace's column.
  - New negative example (at the end) with six cases. Cases 1-3 are `} /** after the block */`, `} /// after the block`, and `} /** after` / `the block */`. Case 4 is `} case 5:`. Case 5 is `} /* after` / `the block */ case 6:`, a token behind a multi-line comment with no line end between them. Case 6 is `} }`. For all of them: reported, no code fix, whatever the documentation mode.
- Change doc `sdd/changes/2026-12/rh7501-blank-before-break.md`:
  - *What*: "Two neighbouring cases" becomes "Three". A new bullet covers the closing brace that does not end its line (pre-existing, now refused). The closing sentence on unchanged results now names the brace that ends its line.
  - *Visible output changes*: a new pair for `} /** after the block */` and `} case 3:`. The *Before* is today's output, run. *After*: no code fix. A list covers the other members and the non-documentation boundary.
  - *Decisions*: new section "A block whose closing brace does not end its line withholds the fix", which states the cause.
  - *Alternatives*: two new rejected alternatives. (1) Break the brace's line behind the `break`, which rearranges the layout RH7501-004 leaves alone. (2) Check only one of the two places, which lets the same cause through at the other.
- Rule page unchanged: it is a withheld fix in a corner case (role file, Job 4).

## Examples for the tests

RH7501-004:
- The new positive example (`case 1`-`4`): exact output under LF and CRLF, and in both documentation modes. In None mode the comments are ordinary trailing trivia of `}`, so the output is the same.
- The new negative example (`case 1`-`6`): each case under `DocumentationMode.Parse` and `DocumentationMode.None`, LF and CRLF. The test implementer may split it into one input per case.

Mapping to `23-auditor.md` #5:
- (a) is case 1.
- (b) is case 2.
- (c) is case 3.
- (d) is case 4.
- (e) is case 6.
- Case 5 is an extra member of the same cause: it shows that checking only "next token on the brace's line" is not enough.

## Examples checked

- Positive example: `scripts/apply-fix.sh RH7501 /tmp/sa24/pos` on 635c519 (Parse mode) gave `fixed`, LF and CRLF. The output equals the spec's after block exactly. The after file (`/tmp/sa24/posafter`) gave `no-diagnostic` under LF and CRLF. This change is not new behavior, so the example holds today.
- Negative example: `scripts/apply-fix.sh --diagnostics-only RH7501 /tmp/sa24/neg` gave 6 diagnostics per ending, at the six marked `break`s. This is not built yet: on 635c519 the fix is still offered for all six, and the `break` lands on the brace's line (`}                 break;`) with the comment or token pushed to column 0. That reproduces members a-e and case 5.
- Change doc pair: `scripts/apply-fix.sh RH7501 /tmp/sa24/cd` reproduces the stated *Before* exactly.
- `scripts/compile-fixture.sh /tmp/sa24`: every input and output compiles.
- `scripts/test.sh --project architecture`: not run. No requirement-ID reference, `Uses` row, or code owner was added or removed.

## Output questions

_None._ Decision 17 records the withholding as a rare input class. For members a, c and d it withholds fixes whose output was already broken. A non-documentation comment behind the brace keeps today's result.

## Internal choices

- **"Ends its line" is stated by line ends outside comments, not by "no token on the brace's line"**, so case 5 (`} /* … ⏎ … */ case 6:`) is withheld. With the narrower reading, it gets `break` glued behind the comment and `case 6:` at column 0 (run). The alternative was to follow decision 17's literal "no token follows it on its line". I took the cause over that literal wording. In the implementation's terms, the brace's trailing trivia must hold a trivia that ends a line (`SyntaxTriviaUtilities.EndsLine`), which matches the auditor's suggestion.
- **A multi-line non-documentation comment behind the brace stays fixable**, with the `break` below its last line. That is today's output, and it is on the boundary side of decision 17, which names only one-line examples.

## Follow-up candidates

_None._
