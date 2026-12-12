Role: spec author
Commit: a14caea
Verdict: #2204: text written; #2205: text written

The prompt carried no intended fix or verdict beyond the issues' own proposals; both issues are `agent-filed`, so their proposed texts were checked as hypotheses (below), not copied blindly.

## thoenissen/Reihitsu#2204

### Changed requirements

_None._ The rule page `documentation/rules/RH5102.md`, section `How to fix it`, first paragraph, is rewritten; no requirement changes. The page is derived from RH5102-003, which already states both results (one argument per line; one line when the arguments all start on one line once the joins inside them are made). No change doc: intended behavior does not change (`sdd/README.md`, *When a change doc is required*).

New paragraph (replaces "Either place all arguments on a single line, or place each argument on its own line. The code fix applies the one-argument-per-line form."):

> Either keep all arguments on one line or put each argument on its own line. The code fix puts each argument on its own line. When the only line breaks inside the arguments are ones that formatting removes, for example around an assignment operator or before a member access, the code fix removes them and keeps the list on one line instead.

It is the RH5109 page's approved sentence with "arguments" in place of "parameters" and the example replaced by the two joins RH5102-003 names (`x⏎+= 1`, `e⏎.B`). The `Violation`/`Correction` examples and the "accepted" examples are unchanged.

### Examples for the tests

_None._ No test is added; the page's examples are unchanged and covered by `RuleDocumentationExampleTests`.

### Examples checked

- Page `Violation` → `Correction`: `scripts/apply-fix.sh RH5102 /tmp/rh5102fx` (fixture `page.cs`, the violation wrapped in a compilable class): fixed in 1 iteration under LF and CRLF, result equals the page's `Correction`; `scripts/compile-fixture.sh /tmp/rh5102fx`: compiles.
- Sentence "around an assignment operator": `M(x⏎    += 1, y, y)` → `M(x += 1, y, y)` (fixture `assign.cs`), LF and CRLF; compiles.
- Sentence "before a member access": `M(e⏎    .B, y, y)` → `M(e.B, y, y)` (fixture `member.cs`), LF and CRLF; compiles.
- The issue's own motivating example is wrong: `M(x, x +⏎ 2, 3)` (fixture `binary.cs`) is not joined; the fix gives one argument per line (`M(x,⏎  x +⏎  2,⏎  3);`), as RH5102-003's example `M(a, b +⏎a, 3)` already specifies — a line break at a binary operator is moved, not joined (FMT-PIPE-035, *Joins inside a part*). The new page text does not rely on that example, so the goal holds; only the issue's illustration was off.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~SelfHosting.RuleDocumentation"`: 5 passed, 0 failed (formatter-mention ban, footer, example checks). "formatting" does not match the formatter-mention pattern (`\bformatter\b|reihitsu-format`), as on the RH5109 page.

### Output questions

**1 · RH5102 · Arguments should either all be on one line or each on its own line — rule page, `How to fix it`**

Input (what the page describes):
```csharp
M(1, 2,
  3);
M(x
    += 1, y, y);
```

Before (`main`), page text: "Either place all arguments on a single line, or place each argument on its own line. The code fix applies the one-argument-per-line form."

After, A (recommended), page text: "Either keep all arguments on one line or put each argument on its own line. The code fix puts each argument on its own line. When the only line breaks inside the arguments are ones that formatting removes, for example around an assignment operator or before a member access, the code fix removes them and keeps the list on one line instead."

The fix results the text describes (unchanged by this run):
```csharp
M(1,
  2,
  3);
M(x += 1, y, y);
```

After, B: the page stays as it is.

Why A: it describes both results the fix already gives, with the same wording the maintainer approved for the RH5109 (parameters) page.

### Internal choices

- Kept the RH5109 wording "keeps the list on one line" for consistency with the approved sibling page, although "puts the list on one line" would be slightly more literal for a list that was wrapped; alternative: reword both pages in a later change.
- Prose only, no second `Violation`/`Correction` pair for the one-line result: the issue's done-when asks the page to describe both results, and the rule-page guide keeps one example pair; alternative: add a second example block.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2205

### Changed requirements

RH5102-003 — The fix lays out the argument list — clarified: "once it has made the joins inside an argument that FMT-BREAK-012 names, such as …" becomes "once it has made every join inside an argument (FMT-PIPE-035, *Joins inside a part*), such as …", keeping the examples FMT-BREAK-047 and FMT-BREAK-061. Wording only, as on RH5109-003; the `Uses` row already lists FMT-PIPE-035 and FMT-BREAK-012 (still cited in the first sentence), so it is unchanged. No change doc: the fix's behavior does not change.

### Examples for the tests

_None._ The requirement's examples are unchanged; no requirement ID is added.

### Examples checked

- Evidence that the fix makes a join FMT-BREAK-012 does not name: `M(out⏎    var v, y, y)` (fixture `/tmp/rh5102fx2/outvar.cs`, a FMT-BREAK-015 join) → `M(out var v, y, y)` under LF and CRLF with `scripts/apply-fix.sh RH5102 /tmp/rh5102fx2`, so the narrower wording was the inaccurate one.
- The two in-sentence examples `M(x⏎+= 1, y, y)` and `M(e⏎.B, y, y)` checked as under #2204 (match, compile).
- `scripts/test.sh --project architecture`: 282 passed, 0 failed.

### Output questions

_None._ Spec wording; nothing visible changes.

### Internal choices

_None._

### Follow-up candidates

_None._

## Whole run

- `scripts/lane-check.sh docs --head worktree`: `TEXT-ONLY PROOF: PASS — base=268afcf head=worktree — 3 changed file(s) (3 non-compiled, 0 C# comment/layout-only); xml-doc impact: none` and `LANE CHECK: confirmed — claimed docs, diff needs docs` (run before this handover was added; it adds one more text path).
- No compiled file changed, so no validator is needed.
- Fixture directories `/tmp/rh5102fx` and `/tmp/rh5102fx2` lie outside the repository.
