Role: spec author
Commit: 16dc980
Verdict: change doc written

Answers 1B and 2A of batch 4 are stated. My prompt carried no hoped-for verdict. One output question is new; it blocks no test of the examples below.

## Changed requirements

- RH8101-001 — An undocumented parameter is reported — changed (malformed XML in generated parts only does not keep the hand-written parts from counting; `Uses` gains SHARED-DOC-026)
- SHARED-DOC-025 — Malformed XML documents nothing — changed (the same exception, because its main statement would otherwise discard the documentation of the type)
- SHARED-DOC-026 — A partial type has one documentation and one report — clarified (its pointer to RH8101-001 names generated parts)

`documentation/rules/general-notes.md`: the end of the section reads as answer 2A gives it. Change doc: entry 3 gains the input `First`, `Second`, `Third` with its rows, entry 10 the new text, `Decisions` both answers, and `Alternatives considered` the rejected option. No requirement ID, `RH####` page, or diagnostic text changed.

## Examples for the tests

- RH8101-001: the new last example. `a` of `First` and `a` of `Second` are not reported; `b` of `Second` is, because no part describes it. The change doc's `Third` shows the same boundary on a type with a summary only.

## Examples checked

Nothing was built. I copied runner binaries that earlier runs had built and ran the copies; the fixtures lay outside the repository.

- `Reihitsu.CompileFixture`: the example of RH8101-001, the new input of the change doc, and the input of the question below compile.
- `Reihitsu.ApplyFix --diagnostics-only RH8101`, LF and CRLF alike: the copy whose output is that of `main` for the inputs of 07 gives the *Before* column; it was identified by that output, not by its commit. The copy built at 13:12 from this branch also reports `a` of `First` and of `Second`, which the implementer has to change.
- Not run: `scripts/test.sh --project architecture`, because it builds. It is due after this commit: `Uses` of RH8101 changed.

## Output questions

**RH8101 · Element parameters must be documented — the description stands in the malformed generated comment itself**

Input:

```csharp
using System.CodeDom.Compiler;

/// <summary>Base</summary>
/// <param name="a">A</param>
public class Base(int a) { }

/// <summary>Third</summary>
public partial class Third(int a) : Base(a) { }

/// <param name="a">a & b</param>
[GeneratedCode("Generator", "1.0")]
public partial class Third { }

/// <summary>Fourth</summary>
public partial class Fourth(int a) : Base(a) { }

/// <inheritdoc/>
/// <remarks>a & b</remarks>
[GeneratedCode("Generator", "1.0")]
public partial class Fourth { }

/// <summary>Fifth</summary>
public partial class Fifth(int a) : Base(a) { }

/// <param name="a">a and b</param>
[GeneratedCode("Generator", "1.0")]
public partial class Fifth { }

/// <summary>Sixth</summary>
public partial class Sixth(int a) : Base(a) { }

/// <inheritdoc/>
[GeneratedCode("Generator", "1.0")]
public partial class Sixth { }
```

| Diagnostic | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| RH8101 on `a` of `Third` | reported | reported | not reported |
| RH8101 on `a` of `Fourth` | reported | reported | not reported |
| RH8101 on `a` of `Fifth`, generated part well-formed | not reported | not reported | not reported |
| RH8101 on `a` of `Sixth`, generated part well-formed | not reported | not reported | not reported |

The rows are complete: the generated element is `<param>` or `<inheritdoc/>`, in a malformed or a well-formed comment.

Why A: nobody has described `a` by hand, and the compiler writes nothing of the generated comment, so the reader sees no description.

For the lead: two recorded answers disagree. "A malformed comment documents nothing" (1A of batch 1) gives A; "judged as if that part's comments were not malformed" (1B of batch 4), read literally, gives B, because a well-formed generated part counts for RH8101. The branch does A. Requirements: RH8101-001 and SHARED-DOC-025. RH8101-001 leaves an element in a generated part uncovered until this is answered. Under A, the implementer leaves the malformed generated comments out and reads all others.

## Internal choices

- The exception stands in RH8101-001 for the rule and in SHARED-DOC-025 for the principle. Alternative: RH8101-001 only, which would contradict SHARED-DOC-025.
- `<remarks>` in the example is one malformed comment among many; the requirement names the malformed XML of a generated part, not the element.

## Follow-up candidates

_None._
