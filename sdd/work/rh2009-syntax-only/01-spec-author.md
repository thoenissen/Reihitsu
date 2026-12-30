Role: spec author
Commit: a9d51af
Verdict: change doc written (two output questions below; the drafts stand on the recommended answers)

Change doc: `sdd/changes/2026-12/rh2009-syntax-only.md`, Status Draft. Specs: `sdd/specs/analyzer/RH2009.md`, `sdd/specs/playground/playground.md`, `sdd/specs/README.md`, `sdd/specs/requirement-ids.txt`. Documentation: `documentation/rules/RH2009.md`, `documentation/cognitive-complexity.md`.

## Changed requirements

- RH2009-003 — Cognitive complexity of a body — changed (`&`, `|`, `^` never count; recursion by the own name)
- RH2009-008 — The complexity follows from the member's own source — added
- PLAY-016 — checkbox — changed (no download delays the notes)
- PLAY-018 — notes — changed (recursion token, no `&` note, the second example is new)
- PLAY-020 — above the limit — example changed (`&` to `&&` in `Validate`, total still 17)
- PLAY-021 — where notes stand — changed (no download lines) and clarified (which attribute `[GeneratedCode]` is; today's behavior)
- PLAY-022 — totals — changed (same for unknown types; what a project can still change)
- PLAY-023, PLAY-024 — retired
- PLAY-025 — line below the button — changed (only the line of PLAY-021 is left)

## Examples for the tests

RH2009-003 (the operator table and the two recursion examples, the local function), RH2009-008 (three variants of `Order`), PLAY-016, PLAY-018, PLAY-020, PLAY-021, PLAY-022, PLAY-025.

## `[GeneratedCode]` in the Playground without the type download

What the page shows today: marked type of one part, method, property, field, event, accessor, and partial member marked on either part: no notes; marked type of several parts and marked local function: notes. The attribute may be named by a `using`, its full name, or an alias. With no `using`, or for another type of that name, the mark has no effect.

Can it stay the same: yes, except for one shape (output question 2).

- How established: a harness outside the repository ran the RH2009 analyzer of `main` over the same text twice and compared the judged members. Arm 1 used the reference assemblies of .NET and the implicit usings, as the page does. Arm 2 used no reference and no implicit usings, with source declarations of `GeneratedCodeAttribute` and 16 basic types of `System` in the compilation.
- Hand-written cases: the PLAY-021 examples and tests' shapes, attribute named in five ways, an attribute without or with wrong arguments, a user's own `GeneratedCodeAttribute`, partial methods with 10 signatures. The judged members differ only for the shape of question 2.
- Corpus: every file of `src/` and `tests/`, unmarked and with the attribute put on up to 3 (`src/`) or 1 (`tests/`) random declarations: 7,321 runs, in 4,312 of which the mark removed a member; 0 differences.
- With no reference and only the attribute declared, the mark was never recognized (4,312 differences).
- Not checked: the published page in a browser.

## Examples checked

- RH2009-003, RH2009-008, both documents, the change doc: `scripts/compile-fixture.sh` on every C# block. All compile, except where `Order` (or `using` directives) is missing on purpose: RH2009-008 (CS0246, CS0103), PLAY-021 `Missing` (CS0246), PLAY-022 first example (CS0246), change doc change 3 (CS0246), and the syntax-error inputs of PLAY-006 and PLAY-014, unchanged.
- RH2009-008: with `Order` declared with `bool` members, and with members of a type whose `&` gives a `bool`, it compiles; `scripts/apply-fix.sh --diagnostics-only RH2009` with limit 3 reports it for the first (4) and not for the second and the undeclared one, so it fails today.
- New totals: checked with a throwaway copy of `CognitiveComplexityWalker` outside the repository, changed to the new rule. It gave the totals and tokens stated in RH2009-003, RH2009-008, PLAY-017, PLAY-018, PLAY-020 to PLAY-022, every `total` of `cognitive-complexity.md`, and the Before and After columns of the change doc's first table.
- Playground examples: `scripts/format.sh` leaves the code of PLAY-017 to PLAY-022 as written. PLAY-025's last example is refused as unsupported ("a comment between a variable declaration's own tokens") and has no judged member.
- PLAY-022, `partial` example: today neither member has notes; without the types `Other` has.
- `scripts/test.sh --project architecture`: 366 passed, 2 failed, both expected until the tests follow: RH2009-008 has no test, and tests in `ComplexityCompilationTests`, `ComplexityDownloadTests`, and `ComplexityUnknownTypeTests` tag the retired PLAY-023 and PLAY-024.
- This repository's code, limit 15, old count against new: 59 members of `src/` and 44 of `tests/` score higher, none lower; no member is newly reported and none stops being reported. The run compiled each folder as one compilation with preview language version, so names bound less completely than in the real projects.

## Output questions

**1 · RH2009 · Methods should not exceed the complexity limit — `this` written in another way**

Input, limit 3; each method has 3 without the point for recursion:
```csharp
class C
{
    private readonly bool _a;

    void A(int n) { if (_a) { while (_a) { (this).A(n - 1); } } }
    void B(int n) { if (_a) { while (_a) { this!.B(n - 1); } } }
    void D(int n) { if (_a) { while (_a) { this?.D(n - 1); } } }
}
```

| Call | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `this.A(n - 1)` (decided) | 4, reported | 4, reported | 4, reported |
| `(this).A(n - 1)` | 4, reported | 4, reported | 3, not reported |
| `this!.B(n - 1)` | 4, reported | 4, reported | 3, not reported |
| `this?.D(n - 1)` | 4, reported | 4, reported | 3, not reported |
| `Left?.D(n - 1)` (decided) | 4, reported | 3, not reported | 3, not reported |

The rows are complete for `this`; a cast such as `((C)this).A(n)` is another receiver and scores 0 either way.

Why A: the receiver is `this` in every spelling, and the result stays as it is today.

Requirement: RH2009-003. Drafted on A; B deletes the sentence "A `this` in parentheses, before a `!`, or in front of `?.` is the receiver `this` too." and the second row of the change doc's recursion table.

**2 · Playground · `[GeneratedCode]` on one part of a `partial` method, when the page no longer downloads the .NET types**

Input, with "Show cognitive complexity" ticked:
```csharp
using System.CodeDom.Compiler;
using System.Collections.Generic;

partial class C
{
    [GeneratedCode("tool", "1.0")]
    public partial int Same(List<int> values);

    [GeneratedCode("tool", "1.0")]
    public partial int Other(System.Collections.Generic.List<int> values);
}

partial class C
{
    public partial int Same(List<int> values)
    {
        return values == null ? 0 : 1;
    }

    public partial int Other(List<int> values)
    {
        return values == null ? 0 : 1;
    }
}
```

| | Before (`main`) | After, A (recommended): no download | After, B: keep the download |
|---|---|---|---|
| `Same`, whose two parts write the type alike | no notes | no notes | no notes |
| `Other`, whose two parts write it differently | no notes | `Other: total 1`, `+1 ?:` | no notes |
| Every other marked code | as today | as today | as today |
| First tick of the checkbox, for every visitor | `Loading .NET type information…`, about 3 MB | the notes at once | `Loading .NET type information…`, about 3 MB |

Why A: only this one shape changes, hand-written next to generated code and both pasted together, while the download costs every visitor who ticks the checkbox.

Requirements: PLAY-021, PLAY-022, PLAY-023. Drafted on A. B restores PLAY-023 and the download parts of PLAY-016, PLAY-021, and PLAY-025; the line about unknown types goes in both.

## Internal choices

- `this.Save(n)` in a local function `Save` scores 0, as on `main`. Answer 3 names `this.` for every member; the reason of answer 4 (it can never be recursion, and the declaration shows that) gives 0 for this case. Alternative: 1.
- What stands between or inside `&&` and `||`: a `&`, `|`, or `^` is "any other expression" of the unchanged tree rule. It agrees with all points shown in answer 2, and gives `(a && b) & (b && c)` 2.
- Independence from types is a requirement of its own (RH2009-008), not a sentence of RH2009-003. It has its own reason, and the Playground refers to it.
- The rule page is changed, because what counts changes in the normal case. No diagnostic text changes.
- The issue text's Playground line for the download is not replaced by another one: nothing is downloaded, and the count blocks the page as formatting does.

## Follow-up candidates

- `squad/deferred/playground-unknown-name-in-lambda-rejected-as-a-whole.md` describes the line this run removes, and `squad/deferred/bool-or-nullable-bool-check-copies.md` names a copy in `CognitiveComplexityWalker` that the new count does not need. Both lose their subject once the implementation is done; the lead decides what happens to the entries.
