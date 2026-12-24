Role: auditor
Commit: b81a4f05390cfdf675f1dc60f2d93b7584f3a3f6
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Whole run

thoenissen/Reihitsu#962, #1533, and #2111 share the repaired code, so there is one section. The repair adds nothing to the issues' own requirements; finding 6 lies in positions #962 and #1533 name (a `///` comment behind `{`).

## Scope

Head `b81a4f05390cfdf675f1dc60f2d93b7584f3a3f6`, `origin/main` `62a95635dcf1ae81aca8a5450d5dc95b3584db26` (equal to `git ls-remote`, an ancestor of the head). Repair delta against `7252c77372ebf0e4b19a696a161fe1bf1434a63e`. `scripts/lane-check.sh behavior-change`: confirmed.

- The run's own `src` diff differs from the one at 7252c77 only by the lines of 811873a and 3cc14cf; the merges changed none of it. Every test method the run had added is still there.
- **Scope grew, within the using phase:** the blank line between two `///` comments (decision 24) changed specs and fix output. I audited it as part of the delta, not with a second full audit of the tree.
- Read: 811873a, 3cc14cf, the types they change in full, the new tests, the changed requirements, and handovers 00 and 25 to 32. Not read: `33-spec-checker.md`.
- Taken from others: the green build and test results of 29, 30, and 32. I ran no `scripts/build.sh` or `scripts/test.sh`, so `timing.log` has no line of mine.
- Own inputs, one shape per file, in `/tmp/aud34.7Fzk`, on builds of the head, 7252c77, and `origin/main`; each formatted twice, in LF and CRLF, with the tree of every phase compared to its parsed text (`PhaseTreeRoundTrip`):
  - 11,000 generated using blocks, 5,000 of them with directives, regions, and `#if` among the leads
  - 12,000 generated lists, blocks, types, and switch statements with random gaps; 4,977 of them are refused, on all three builds alike
  - 30 positions with a `///` or `/** */ ///` comment, a blank line or none, and a second `///` comment, next to the same input with `//`
  - `scripts/apply-fix.sh`: RH5205 (6 files), RH5405 (12), RH7201 and RH7203 (8 each), RH7207 (97), RH5022. No result failed to converge or to compile.
- Result besides the findings: no exception, no lost comment or directive, no LF/CRLF difference, no whitespace at a line end. The only unstable generated outputs are ones that are unstable on 7252c77 too: the `#region` shape of `29-implementer.md` and split XML elements (finding 8).

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | 0 of the generated lists end a line in whitespace or are unstable; 219 did on 7252c77, 178 on `main` |
| 2 | closed | 0 of the generated using blocks; 60 of the first 6,000 did on 7252c77 |
| 3 | closed | Both members it listed pass. Members it did not name are findings 6 to 8 |
| 4 | closed | 2,000 comments behind statements cost no more than on `main`; `ReplaceTrivia` makes one walk |
| 5 | closed | The branch is gone. `RequiresSeparatingLineBreak` ends the line in front (`using System.Linq; using System.Text;   /** c */` above `using System;`, formatter and RH7207 fix) |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 6 | high | `KeptDocumentationComments.Restore` with `JoinDocumentationLines`, behind `BlankLinePhase` | FC-016 | #3 | PR-introduced | A `///` comment on a line of its own below `{ /// x` keeps its written column instead of the block's. See *Finding 6* | Owner: implementer, then test implementer. The narrowest repair joins only what the using phase puts together, which leaves the tree mismatch `main` has; see *Architecture findings* |
| 7 | high | `UsingDirectiveOrderingRewriter.SeparateDocumentationComments`, FMT-USING-010, FMT-BLANK-007 | FC-007, FC-012 | #3 | new mechanism | Behind the `{` of a namespace, the new blank line is removed again by the formatter and reported by RH5022 after the fix. See *Finding 7* | Owner: spec author, then implementer. Two requirements demand opposite outputs; the spec has to say which wins behind `{` |
| 8 | medium | `UsingLeadingTriviaBuilder.CreateLeadingTrivia` (header and lead); `DocumentationCommentFormattingPhase` (blank lines below a brace) | FC-016 | #3 | PR-introduced | Two `///` comments stay two in the tree where the text holds one (FMT-PIPE-021). See *Finding 8* | Owner: implementer. Same decision as finding 6 |
| 9 | low | `CleanupPhase.CleanWhitespaceBeforeEndOfLine` | FC-046 | – | PR-introduced | `triviaList.Skip(triviaIndex + 1)` walks the list from its start for every whitespace trivia, so the method is now quadratic in the trivia of one token. See *Finding 9* | Owner: implementer. Look ahead by index |

### Finding 6

```csharp
class C {
  void M(int a) {
    if (a > 0) { /// why

      /// what
      a++;
    }
  }
}
```

| Build | Lines written for the `if` body |
|---|---|
| Head | `{ /// why`, then `/// what` in column 6 (as written), then `a++;` in column 12 |
| 7252c77 | `/// what` in column 12 |
| `main` | both comments in column 12 |
| Head, with `//` | `// what` in column 12 |

The blank-line phase removes the blank line below the brace. `Restore` then joins the two comments, and the indentation phase takes `/// what` for a later line of the comment behind the brace. In the source it is a comment of its own that starts its line. FMT-DOC-003 says the line behind such a comment is not part of it and is placed like any other, and FMT-DOC-014 asks for the layout of `//`. The wrong column is stable.

- **Fails**, with the second comment left or right of its place, one or two blank lines, `/// x` or `/** x */ /// x`: below the `{` of a method body, an empty body, an `if`, `try`, `catch`, or `unchecked` block, a block in a switch section, a lambda, a `switch`, a switch expression, an array, object, or anonymous-object initializer, a property pattern, an accessor list, an accessor body, a namespace whose first member is a using or an extern alias directive, and an empty type.
- **Fails through a code fix too:** the RH5205 fix on a lambda with `{ /// one`, a blank line, `/// lead` leaves `/// lead` in column 12 and puts the code in column 31. On 7252c77 it moved with the code.
- **Holds:** no blank line in the source (one comment, answer 5 of the second batch); behind a statement, a `}`, or a switch label, where the blank line stays; a directive between the two; a brace of a type, an enum, or a namespace in front of a declaration, where the first comment moves.
- `27-implementer.md` names this join as repaired and reports no output change; its generated files did not hold a second comment in another column. No test holds the shape: no string in `tests/` has `{ ///`, a blank line, and `///`.

### Finding 7

```csharp
namespace N
{ /// t
    using Alpha;
    /// v
    using System.Text;

    class C { int _a; }
}
```

- **RH7207 fix:** writes `{ /// t`, a blank line, `/// v`. RH5022 then reports that blank line; it does not report the input. The RH5022 fix removes it, and `/// v` becomes part of `/// t`. With `//` the fix writes no blank line. On 7252c77 it wrote none for `///` either.
- **Formatter:** the using phase writes the blank line, the blank-line phase removes it (FMT-BLANK-007), and the output is `{ /// t` directly above `/// v`, one comment for the compiler. FMT-USING-010 demands exactly one blank line where the token in front of the block carries the `///` comment.
- The reason of decision 24 and of the change doc, that the formatter writes the line anyway, does not hold here. Column of `/// v`: finding 6.
- **Holds:** the `;` of an extern alias directive or of a file-scoped namespace in front of the block; a directive in front; a namespace or an attribute list behind the block.
- Severity: FMT-USING-010 is broken in the formatter's output. The text `main` writes also joins the two comments.

### Finding 8

The output text is right in every member; the tree is not. A split XML element is laid out only by the second pass.

| Member | Input | `main` |
|---|---|---|
| Header above the first directive, lead of the one that takes its place | `/// h`, `using Alpha; /** t */ // u`, `/// v`, `using System;` | tree right: the trailing comment stood between the two. `/// <summary>h`, `using Alpha; /** t */`, `/// v</summary>` needs two passes on the head, one on `main` |
| The same without a comment behind the first directive | `/// h`, `using Alpha;`, `/// v`, `using System;` | same failure |
| Below the brace of a type, an enum, or a namespace, in front of a declaration | `enum E`, `{ /// x`, blank line, `/// y`, `A` | same failure, in the blank-line phase; the run moved it into the documentation-comment phase |

- 62 of the first 6,000 generated blocks fail in the using phase on the head and pass on `main`. The follow-up candidate from `27-implementer.md` in `00-lead.md` says "Also on `main`"; that holds for the second row only.
- **Holds:** the comment the run puts above its directive; a `//` or `/** */` comment on either side; an extern alias or a directive in front.
- Medium, not high: the common form fails on `main` too, and the member that needs two passes is far-fetched.

### Finding 9

One token with N lines `// x` in front of it, seconds, start-up excluded:

| N | Head | Head with a lookahead by index | 7252c77 | `main` |
|---|---|---|---|---|
| 20,000 | 7.6 to 8.7 | 5.8 | 5.8 to 6.0 | 5.7 |
| 40,000 | 29.8 | 22.7 | not measured | not measured |

The formatter is quadratic there on `main` too; this adds about a third. At 5,000 lines the difference is within the noise. Low, because no usual file reaches the size.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Two `///` comments are one (`JoinDocumentationLines`) | the comments of a gap as they stand after a phase | FMT-DOC-003, FMT-INDENT-002: which lines belong to the comment, read on the source | Disagree when a phase removed the blank line between them | finding 6 |
| A blank line keeps two `///` comments apart (`ContinuesDocumentationComment`) | trailing trivia of the token in front, leading trivia of the directive | FMT-BLANK-007, RH5022: no blank line below `{` | Disagree behind `{` | finding 7 |
| The line in front of a successor needs a break (`RequiresSeparatingLineBreak`) | leading trivia of the successor up to its first comment | `SeparateDirectivesSharingALine`, which reads the same method | Agree, also with directives among the leads | ok |
| Whitespace at a line end goes (`StripBeforeFollowingLineBreak`, `CleanWhitespaceBeforeEndOfLine`) | the whole run of whitespace, also behind a line break | the phases that leave whitespace | Agree | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| What becomes of two `///` comments left directly below each other | `KeptDocumentationComments.JoinDocumentationLines` joins; `UsingDirectiveOrderingRewriter.SeparateDocumentationComments` separates; `UsingLeadingTriviaBuilder.CreateLeadingTrivia`, `DocumentationCommentFormattingPhase`, and `BlankLinePhase` leave two | finding 8, *Architecture findings* |
| Whitespace at a line end | `EndOfLineWhitespace`, `CleanupPhase` | one owner for each side of the line break |
| Line break between two directives | `UsingTrailingTriviaBuilder.RequiresSeparatingLineBreak` | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `TrailingCommaWhitespaceTests`, `UsingDirectiveBlockEndingWhitespaceTests` | exact output, second pass, trees, LF and CRLF | one character | `AssertRuleResult` | adequate |
| `UsingDirectiveAdjacentDocumentationCommentTests` | the blank line, and no blank line inside one comment | a missing or extra line | `AssertRuleResult` | adequate for what it holds; a namespace brace in front of the block is missing (finding 7) |
| `RH7207…AdjacentCommentTests` | the fix output | any difference | `VerifyCodeFixWithEndOfLine`, which analyzes the result with RH7207 only | does not see RH5022 (finding 7) |
| `UsingDirectiveDocumentationCommentTests`, new methods | joined `///` run | a tree difference | `AssertRuleResult` | adequate for the inserted comment |
| `DocumentationCommentsBehindStatementsGrowLinearly` | time grows with the comments | the ratio of 59 on 7252c77 against the bound of 32 | `AssertCostGrowsLinearly` | adequate |
| Join across a removed blank line (`Restore`) | the later comment keeps its place | its column | none exists | finding 6 |

`undecided output`: none reported as such. The output of finding 6 contradicts FMT-DOC-003; that of finding 7 is demanded both ways by two requirements.

## Failure classes dismissed

- FC-001 to FC-003, FC-015: guard scope and policy ownership above.
- FC-004, FC-005, FC-019 to FC-021: every generated comment and directive is in the output. In finding 7 no text is lost, but a comment changes its owner.
- FC-006, FC-022, FC-027, FC-029: no syntax error; the repair changes trivia only.
- FC-008, FC-009, FC-030: the fixes ran without an extra action; Fix All has a test.
- FC-010, FC-011: second pass in every generated input; no new loop.
- FC-013: RH5020, RH5022, and RH7207 read on the shapes of findings 6 and 7 only.
- FC-028, FC-033: the RH5205 and RH5405 fixes cover the node-level path.
- FC-031: the changed summaries describe the code. FC-032: `32-cleaner.md` measured this tree. FC-034, FC-035: expected values come from requirements.
- FC-017: assertion adequacy above.
- FC-014, FC-018, FC-023 to FC-026, FC-036 to FC-045: byte-identical to the first audit or out of reach of a trivia change.

## Architecture findings

**Several components decide what becomes of two `///` comments that end up directly below each other.** The blank-line phase and the documentation-comment phase remove the line between them, the using phase brings them together, and `KeptDocumentationComments` joins them, each without the others' fact. Findings 6, 7, and 8 show it: the join (6) hides from the indentation phase that the second comment starts its own line, the separation (7) is undone by the blank-line phase, and three places do neither (8). All three repeat the class of finding 3, so `squad/findings.md`, *A repeated class*, applies instead of another repair round.

Refusing the class by its cause is possible: two comments that the source separates by a blank line are not joined, and the tree difference stays as `main` has it and as `doc-comments-separated-by-blank-line-at-end-of-file` already records. That brings back the output of 7252c77 for finding 6. It does not decide finding 7.

## Hints

- **Whitespace behind the block's ending.** `using Alpha; /// t` above `using System; ` with a space behind it: the using phase returns `/// t`, a space, and a line break where the text parses as `/// t `. The final output is right and stable. FMT-PIPE-021 lets whitespace go to either side, so I do not report a finding, but `PhaseTreeRoundTrip` reports a failure on it.

## Follow-up candidates

- **The RH5405 fix moves a comment into the new block.** Same output on `main`. The register candidate in `00-lead.md` says it damages no code; it does relocate a comment:

  ```csharp
  if (a > 0) a++; /// x

  /// lead
  b++;
  ```

  The fix writes `/// lead` inside the new braces, above the `}`, so it leaves `b++;`. With `// x` it stays. Behind the last statement of a method (`if (b > 0) a--; /// r`), the method's `}` moves to the column of the statement. Facts: relocates a comment; no corpus hit in `src/`, `thoenissen/Scruffy` not searched.
- **A comment moves onto the line of a namespace's brace.** `{ using Alpha;`, `// v`, `using System;` becomes `{ // v` above `using System;`. Same on `main`, with ordinary comments. Facts: relocates a comment; no corpus hit in `src/`, `thoenissen/Scruffy` not searched.
