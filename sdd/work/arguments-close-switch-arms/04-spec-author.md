Role: spec author
Commit: e228878
Verdict: change doc written

`sdd/changes/2026-12/switch-arm-and-argument-parenthesis-rules.md` is `Status: Accepted` and holds the answers to questions 10 (A), 11 (A), and 12 (B) under `Decisions`, with the new outputs under `Visible output changes`. Amendments A, B, and C are done. This handover lists the examples of the whole draft; the earlier handovers are not needed for the tests.

How the examples were checked, for both issues: a throwaway copy of the repository outside it, with one stand-in analyzer per rule written from the spec and one stand-in fix that calls the existing `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` with the parts the spec names. Every `csharp` block of both specs and of the change doc went through that copy's `scripts/compile-fixture.sh`, `scripts/apply-fix.sh --diagnostics-only`, and `scripts/apply-fix.sh`, the reported spans were compared with the markup, and the fix results with the block shown, under LF and CRLF. The rules do not exist, so this is not a run of shipped code. Not run this time: a Fix All, and one application to the outer construct alone in the two nested examples (02-spec-author.md checked the latter).

## thoenissen/Reihitsu#2145

### Changed requirements

Whole draft against `main`:

- RH5117-001 — An arm on the line on which the arm in front of it ends is reported — added
- RH5117-002 — An arm inside a non-verbatim interpolation is not reported before C# 11 — added
- RH5117-003 — The diagnostic is on the arm — added
- RH5117-004 — The fix lays out the switch expression — added
- RH5206-003 and FMT-BREAK-060 — clarified, wording only

Changed in this round: RH5117-004 only. It names the exception of FMT-PIPE-035 (*A part that cannot keep its lines*) by reference and has two new examples: the arm that is formatted (amendment A, answer 11) and directives between arms (amendment B). The rule page no longer says that the code inside each arm stays as written.

### Examples for the tests

- RH5117-001 — three: arms behind a one-line arm, behind the closing brace of a multi-line arm, and behind a comment; a switch expression on one line; not reported: an arm behind the opening brace, and one behind a comma that starts the line.
- RH5117-002 — three: non-verbatim interpolation with C# 10 and with C# 11 or later; verbatim interpolation in both.
- RH5117-003 — covered by the spans of RH5117-001.
- RH5117-004 — eight:
  1. arms and governing expression keep their code, an arm in another column moves;
  2. a switch expression on one line, with a trailing comma;
  3. a multi-line arm with room moves as one piece, with the comment above it;
  4. an arm that would land left of its statement is formatted (new);
  5. a nested switch expression: one application to the outer one, then the inner one or a Fix All;
  6. directives between arms, parsed without `DEBUG`; the disabled arms stay on one line (new);
  7. a comment on the split line: reported, no fix;
  8. a comment on a line the fix leaves: fixed.

### Examples checked

- RH5117-001 — compiles; diagnostics match, the negative block included.
- RH5117-002 — compiles; the first block matches with C# 10, the second with the latest version, the third with both.
- RH5117-004 — compiles; diagnostics match, every fixed block gives the block shown, and example 7 gets no fix.
- Change doc — every block compiles; the RH5117 diagnostics and results match. The block that holds both rules gives the result shown after both fixes.
- Rule page — its example is unchanged since 02-spec-author.md (parsed only: CS0103, CS8805).

### Output questions

_None._

### Internal choices

- The rule page drops the sentence about the code inside an arm instead of naming the exception, because a rule page names no exceptions (`create-rule-doc`).
- The choices of 02-spec-author.md stand; the skeptic agreed.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2144

### Changed requirements

Whole draft against `main`:

- RH5118-001 — A closing parenthesis below the last argument is reported — added
- RH5118-002 — The diagnostic is on the closing parenthesis — added
- RH5118-003 — The fix lays out the argument list — added
- RH5118-004 — A comment or directive between the arguments withholds the fix — added
- FMT-BREAK-059 and FMT-PIPE-035 — clarified, wording only
- RH5106 — title and message end in `last parameter`; no requirement changed

Changed in this round:

- RH5118-003 — names the same exception of FMT-PIPE-035 by reference, with one new example (amendment A, answer 11). The rule page no longer says that the code of each argument stays as written.
- RH5118-004 — a comment inside an argument does not withhold the fix *under this requirement*; the conditions of every fix (SHARED-FIX-010, SHARED-FIX-017) apply in addition. The half about a comment behind the closing parenthesis is gone. SHARED-FIX-010 is under `Uses`. Three new examples (amendment C, answer 10).

Answer 12 changes no spec: the third paragraph of FMT-BREAK-059 and the SHARED-JOIN-001 exception of RH5118-001 stay.

### Examples for the tests

- RH5118-001 — five: calls, creations, constructor initializer, and primary constructor base type, with an empty list, a lambda, and lists that are not reported; attributes; `with(…)`; not reported: a comment or a directive in front of the parenthesis; not reported: a parenthesized expression and `typeof`.
- RH5118-002 — covered by the spans of RH5118-001.
- RH5118-003 — five:
  1. a wrapped, a joined, and an empty list, with `1+2` kept;
  2. the same for attributes;
  3. a lambda with room keeps its code;
  4. a lambda that would land left of its statement is formatted (new);
  5. a nested list, both corrected by one application to the outer one.
- RH5118-004 — six:
  1. comments and a directive between the arguments, and a comment line in front of the opening parenthesis: no fix;
  2. comments and a directive inside a lambda: fixed;
  3. a lambda that is formatted and holds a comment: fixed with the comment on its own line, no fix with one that shares a line whose spacing changes (new);
  4. a comment behind an operator and a `#region` in a lambda, which the formatter refuses: no fix (new);
  5. `M /* note */ (` on a line the fix does not change: fixed (new);
  6. a comment behind the closing parenthesis: no fix.
- RH5106 — the changed title and message; no test quotes the old text.

### Examples checked

- RH5118-001 — compiles; diagnostics match, the two negative blocks included.
- RH5118-003 — compiles; every result equals the block shown.
- RH5118-004 — compiles; examples 2, 3, and 5 give the block shown, and 1, 4, 6, and the second call of 3 get no fix.
- Change doc — every block compiles; the RH5118 diagnostics and results match, and the two refused calls get no fix.
- Rule page — its example is unchanged since 02-spec-author.md (parsed only: CS0103, CS8805).

### Output questions

_None._

### Internal choices

- The example with a comment in a lambda that is formatted (RH5118-004, example 3) follows from answers 10 and 11 together with the unchanged SHARED-FIX-017; it opens no new question.
- RH5101-004 and RH5102-004 are unchanged, as answer 10 states.

### Follow-up candidates

_None_ beyond those `00-lead.md` records.

## Whole run

- `scripts/test.sh --project architecture`: 365 passed, 3 failed, each only because the rules and their tests do not exist yet: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered` (the eight new IDs).
- Left to the implementer: the resource entries of both rules (texts in the change doc's table), their rows in `.editorconfig` and `Reihitsu.sln`, and the documentation comment `RH5106: … last argument` in the RH5106 analyzer, which repeats the old title.
- No intended fix, suspected cause, or hoped-for verdict was in the prompt.
