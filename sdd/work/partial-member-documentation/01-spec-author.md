Role: spec author
Commit: ecdc82d2 (code and unchanged specs; the spec diff is in the commit that adds this file)
Verdict: change doc written

The change doc is `sdd/changes/2026-12/partial-member-part-documentation.md`, `Status: Draft`.

## Changed requirements

- SHARED-DOC-020 — A part of a partial member is judged by its own documentation — added
- SHARED-DOC-011, SHARED-DOC-012 — changed: for a part of a partial member, "the documentation" is the one SHARED-DOC-020 gives that part
- SHARED-DIAG-004 — changed: the second paragraph names RH8101, RH8105, and RH8108 next to RH8201 and RH8203
- RH8101-001 — changed: parts of a method, indexer, or constructor are covered; partial types and `__arglist` stay uncovered
- RH8105-001 — changed: parts of a method are covered
- RH8108-001 — changed: parts of a method are covered; partial types stay uncovered

## What the code does today

Every pair of these comments on the defining and the implementing part of `public override partial int M<T>(int value)` was run through the three rules: none, summary only, full, `<remarks>` only, `<inheritdoc/>`, and an `<include>` of a full, a summary-only, and an `<inheritdoc/>` entry (`apply-fix.sh` does not resolve the file). Resolved includes were run separately, see below.

- The implementing part is always judged by its own comment. Only the defining part's verdict depends on the other part, and only when both parts carry a comment.
- Defining part incomplete, implementing part full or `<inheritdoc/>`: the defining part is not reported by any of the three rules.
- Defining part full, implementing part incomplete: the defining part is reported by RH8101 and RH8108, and by RH8105 only when its `<returns>` comes from an `<include>`.
- Resolved `<include>` files behave like the comment they stand for.
- A partial constructor's defining part is never reported (SHARED-DIAG-013); its implementing part is judged by its own comment. Nothing changes there.
- Partial types: the compiler's documentation file joins the comments of all parts. RH8108 reports a type parameter on the parts only when no part has the `<typeparam>`.
- The documentation file of a partial member holds only the implementing part's comment when that part has one, also when that comment is only `<remarks>`. The .NET regular-expression generator writes such a `<remarks>` on the implementing part (built and read).
- RH8032 and RH8033 check extension declarations, which are not partial members; SHARED-DOC-013 decides them. They are not affected.

## Examples for the tests

- SHARED-DOC-020: the method example for RH8101, RH8105, and RH8108; the `docs.xml` example; the generated implementing part, which needs two files
- RH8101-001: the example with constructors, an indexer, and parts that name a parameter differently (compiler warning CS8826, no error)

## Examples checked

Commands: `scripts/compile-fixture.sh` on each example, and a disposable Roslyn program outside the repository that runs the three analyzers over all files of an example in one compilation with an XML file resolver, because `apply-fix.sh` compiles each file alone and does not resolve `docs.xml`. The expected marks were compared with today's diagnostics; every difference is on a defining part, and every other mark matches.

- SHARED-DOC-020, methods: compiles. Today the defining parts of `Convert` and `Read` are not reported (all three rules), and the defining part of `Parse` is reported by RH8101 and RH8108.
- SHARED-DOC-020, `docs.xml`: compiles. Today the defining part of `Convert` is reported by all three rules, that of `Parse` by none.
- SHARED-DOC-020, generated part: both files compile together. Today RH8101 is reported on the defining part.
- RH8101-001, constructors, indexer, differing names: compiles. Today RH8101 is also reported on the defining part of the indexer and on `a` of `Run`.
- Change doc: each before block matches today's diagnostics, and each after block differs from it only on defining parts; all compile (the first one with `I` added).

`scripts/test.sh --project architecture`: 366 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`: `SHARED-DOC-020: no test covers it`. It stays red until a test carries `[Requirement("SHARED-DOC-020")]`.

## Output questions

The answer covers every entry under `Visible output changes` in the change doc.

**1 · RH8101 · Element parameters must be documented, RH8105 · Element return value must be documented, RH8108 · Generic type parameters must be documented — the two parts of a partial member carry different comments**

Input (`I.Read` is fully documented):
```csharp
public partial class C : I
{
    /// <summary>Converts</summary>
    public partial int Convert<T>(int value);

    /// <summary>Converts</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    public partial int Convert<T>(int value) => 0;

    /// <summary>Reads</summary>
    public partial int Read<T>(int value);

    /// <inheritdoc/>
    public partial int Read<T>(int value) => 0;

    /// <summary>Parses</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    public partial int Parse<T>(int value);

    /// <summary>Parses</summary>
    public partial int Parse<T>(int value) => 0;
}
```

Before (`main`): `Convert` and `Read` are not reported. Both parts of `Parse` are, although the first one is complete:
```csharp
    /// <summary>Parses</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    public partial int Parse<{|RH8108:T|}>(int {|RH8101:value|});

    /// <summary>Parses</summary>
    public partial {|RH8105:int|} Parse<{|RH8108:T|}>(int {|RH8101:value|}) => 0;
```

After, A (recommended) — each part is judged by its own comment:
```csharp
public partial class C : I
{
    /// <summary>Converts</summary>
    public partial {|RH8105:int|} Convert<{|RH8108:T|}>(int {|RH8101:value|});

    /// <summary>Converts</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    public partial int Convert<T>(int value) => 0;

    /// <summary>Reads</summary>
    public partial {|RH8105:int|} Read<{|RH8108:T|}>(int {|RH8101:value|});

    /// <inheritdoc/>
    public partial int Read<T>(int value) => 0;

    /// <summary>Parses</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    public partial int Parse<T>(int value);

    /// <summary>Parses</summary>
    public partial {|RH8105:int|} Parse<{|RH8108:T|}>(int {|RH8101:value|}) => 0;
}
```

After, B — when both parts carry a comment, only the implementing part's counts, because the compiler writes only that one to the documentation file. `Convert` and `Read` are not reported; of `Parse`, only the implementing part is:
```csharp
    /// <summary>Parses</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    public partial int Parse<T>(int value);

    /// <summary>Parses</summary>
    public partial {|RH8105:int|} Parse<{|RH8108:T|}>(int {|RH8101:value|}) => 0;
```

After, C — an element on either part counts for both: nothing in the input is reported.

Neighbouring shapes, complete for the three rules:

| Shape | Before (`main`) | A (recommended) | B | C |
|---|---|---|---|---|
| Both parts have only a summary | both parts reported | both parts reported | implementing part reported | both parts reported |
| Complete defining part, implementing part without a comment | not reported | not reported | not reported | not reported |
| Defining part with only a summary, implementing part without a comment | defining part reported | defining part reported | defining part reported | defining part reported |
| Complete defining part, generated implementing part with only `<remarks>` | defining part reported by RH8101 and RH8108 | not reported | not reported | not reported |
| Parts name the parameter `a` and `b`, each with a `<param>` for its own name | defining part reported by RH8101 | not reported | not reported | not reported |
| Partial constructor, implementing part with only a summary | implementing part reported by RH8101 | unchanged | unchanged | not reported when the defining part has the `<param>` |
| Partial type, `<typeparam>` on one of its parts | not reported | unchanged | unchanged | unchanged |

Why A: each part has a comment of its own that can be incomplete on its own, and `<inheritdoc/>` rules RH8201 and RH8203 already judge the two parts this way by an earlier answer.

Requirement IDs, for the run only: SHARED-DOC-020, SHARED-DIAG-004, RH8101-001, RH8105-001, RH8108-001.

## Internal choices

- One shared requirement, SHARED-DOC-020, which the three rule specs reference; alternative: the same paragraph in each rule spec.
- Handed over as a full draft and not as `shape question`: the principle (SHARED-DIAG-004, second paragraph) exists, and which constructs are covered follows from the code. Answer B or C would rewrite SHARED-DOC-020 and its examples, but leave the other edits' positions.
- Partial types stay uncovered; alternative: write the joined documentation down as a clarification. The issue asks about partial members only.
- The rules that require a summary (RH8001 to RH8029) stay out; alternative: extend SHARED-DOC-020 to them. The issue does not name them (see `Follow-up candidates`).
- The rule pages stay unchanged: what a documented declaration needs is the same in the normal case.
- The issue's goal "each rule has a failing test or is documented as not affected": RH8032 and RH8033 are not affected. The change doc records it, so no spec text was added for them.

## Follow-up candidates

- **RH8020 (and its sibling rules that require a summary) — the defining part's own comment has no summary, the implementing part's has one.** Damages no user code. No corpus hit.

  Input:
  ```csharp
  public partial class C
  {
      /// <remarks>R</remarks>
      public partial void M();

      /// <summary>S</summary>
      public partial void M() { }
  }
  ```
  Before (`main`): not reported (run). With the comments swapped, the implementing part is reported (run). After, A (recommended): RH8020 on the defining part's `M`, so both orders agree. After, B: unchanged. Touches SHARED-DOC-001 and SHARED-DOC-005 to SHARED-DOC-007, which leave partial members uncovered.
- **RH8101 — `<param>` for a primary-constructor parameter written on another part of the partial type.** Damages no user code. No corpus hit.

  Input:
  ```csharp
  /// <summary>S</summary>
  public partial record B<T>(int X);

  /// <summary>S2</summary>
  /// <typeparam name="T">T</typeparam>
  /// <param name="X">X</param>
  public partial record B<T>;
  ```
  Before (`main`): not reported (run); the compiler warns CS1572 on that `<param>` and writes no description of `X` for the constructor (built). After, A (recommended): RH8101 on `X`. After, B: unchanged. RH8101-001 leaves partial types uncovered.
