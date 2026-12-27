Role: spec author
Commit: 7b8a65c
Verdict: change doc written

An update of the draft in 04-spec-author.md, which otherwise stands. My prompt carried no hoped-for verdict. One output question is new and blocks no test below; the change doc stays Accepted, because it does not list that case.

## Changed requirements

- SHARED-DOC-022 — A part of a partial member is judged by its own documentation — clarified (example only: RH8020 on `Close` and on both parts of `Stop`; decision 16)
- RH8030-001 — A summary without text is reported — changed (silent on a part of a partial type when another hand-written part is malformed; decision 17)
- RH8101-001 — An undocumented parameter is reported — changed (every parameter of a primary constructor is reported when the part that declares it has a documentation comment and another hand-written part is malformed; answer 1A)
- RH8031-001 — An extension declaration without a summary is reported — changed (a written summary without text counts for the merged declarations; answer 2A)
- RH8031-002 — An extension declaration whose summary has no text is reported — changed (also when a merged declaration has a summary with text; answer 2A)
- SHARED-DOC-024 and SHARED-DOC-025 — clarified (they point to RH8030-001 and RH8101-001)

Change doc: entry 3 gains an input with six rows (RH8101, RH8030, RH8001), entry 8 the merged blocks `float` and `double`; `Decisions` gains answers 1A and 2A and decision 17; RH8101-001 is an affected requirement. No requirement ID, rule page, or diagnostic text changed.

## Examples for the tests

- SHARED-DOC-022: the example with the ordinary comment, for RH8020 (disputed row 1). The RH8101 marks did not change.
- SHARED-DOC-002: the example with `Visible`, `Shown`, and `Hidden`, unchanged (disputed row 2).
- RH8030-001: the new example `Service` (RH8030 silent, RH8001 on the second part). The change doc's `Intact` shows the other side, a well-formed second part: RH8030 reports, as on `main`. The spec does not cover that side, so a test of it is a guard without a tag.
- RH8101-001: the new example `First`, `Second`, `Third`.
- RH8031-001 and RH8031-002: the new example of merged declarations, `char` for the first and `long` for both.

## Examples checked

- `scripts/compile-fixture.sh`: the four changed or new spec examples and the two changed blocks of the change doc compile, each as its own file.
- `scripts/apply-fix.sh --diagnostics-only` for RH8001, RH8020, RH8030, RH8031, and RH8101 on the same files: on this branch, the marked spans and the *After* values of the new rows match; on `origin/main`'s merge base 09564af, the *Before* values of the new rows match. LF and CRLF agree. The runner does not resolve the `<include>` of entry 8, which I did not change.
- `scripts/test.sh --project architecture`: all 368 pass.

## Output questions

**RH8101 · Element parameters must be documented — the malformed part is generated code**

Answer 1A showed two hand-written parts. Here the user cannot repair the malformed part. Two answers point in different directions: the reason of 1A (the compiler discards the documentation of the whole type) gives A, and the one of answer 7 of batch 2 (generated documentation does not count) gives B, but the complete list of answer 7 does not name RH8101.

Input; the second part of each type is generated, here by the attribute, or by lying in a generated file:

```csharp
using System.CodeDom.Compiler;

/// <summary>Base</summary>
/// <param name="a">A</param>
public class Base(int a) { }

/// <inheritdoc/>
public partial class First(int a) : Base(a) { }

/// <remarks>a & b</remarks>
[GeneratedCode("Generator", "1.0")]
public partial class First { }

/// <summary>Second</summary>
/// <param name="a">A</param>
public partial class Second(int a) : Base(a) { }

/// <remarks>a & b</remarks>
[GeneratedCode("Generator", "1.0")]
public partial class Second { }
```

| Diagnostic | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| RH8101 on `a` of `First` | not reported | reported | not reported |
| RH8101 on `a` of `Second` | reported | reported | not reported |

The rows are complete for a malformed generated part. RH8001 reports neither type under both options.

Why A: the generated documentation has no description of `a` in either case, and `Second` is already reported today.

The branch does A. Requirements: RH8101-001, SHARED-DOC-025. RH8101-001 names hand-written parts only, so the case is unspecified until it is answered.

## Internal choices

1. The primary-constructor rule stands in RH8101-001 and not in SHARED-DOC-025, whose rules about the group and the reported part do not apply to RH8101. Alternative: a paragraph in SHARED-DOC-025.
2. RH8101-001 still leaves open a primary constructor whose own part has no documentation comment, and a partial type whose parts are all well-formed. Nothing changes there, and no answer names them.
3. RH8030-001 names another hand-written part only, as decision 17 does. With a malformed generated part, RH8030 keeps reporting the empty summary, on `main` and on the branch.

## Follow-up candidates

_None._
