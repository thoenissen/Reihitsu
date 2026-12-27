Role: spec author
Commit: 75f936b
Verdict: shape question

Three answers decide the shape of the full draft, so no spec, change doc, or rule page is written yet. "Before" in every question was run on `main` code at the commit above; every input compiles.

## Changed requirements

_None yet._

## Examples for the tests

_None yet._

## Examples checked

- Questions 1 to 3: `scripts/compile-fixture.sh` reports every input as compiling; "Before" is the output of `scripts/apply-fix.sh --diagnostics-only` for RH8001, RH8002, RH8020, RH8026, RH8030, RH8107, RH8108, and RH8204.
- Compiler behavior, from the documentation file of a `dotnet build` with SDK 11.0.101: one malformed comment discards the whole entry of the declaration, also when it is only one of several comments joined over a blank line, one part of a partial type, or one of several merged extension blocks ("Badly formed XML comment ignored"). A comment in front of an ordinary comment is dropped (CS1587). The parts of a partial type are joined. `<Summary>` is written unchanged.

## Output questions

The issue text reports questions 1 and 3 as decided, but no change doc records either answer, and each leaves open how far it reaches.

**1 · RH8020 and the other rules that require documentation, and the rules that check single elements — malformed XML**

Input:

```csharp
/// <summary>C</summary>
public class C
{
    /// <summary>Runs a & b</summary>
    /// <returns>Nothing</returns>
    public void Run() { }

    /// <summary>Stops</summary>
    /// <returns>Nothing
    public void Stop() { }

    /// <summary></summary>
    /// <remarks>a & b</remarks>
    public int Count;

    /// <remarks>R</remarks>

    /// <summary>a & b</summary>
    public int Size;
}
```

RH8020 is "Non-private methods must be documented", RH8026 "Non-private fields must be documented", RH8030 "Element documentation must have summary text", RH8107 "Void return value must not be documented".

| Diagnostic | Before (`main`) | After, A (recommended) | After, B | After, C |
|---|---|---|---|---|
| RH8020 on `Run` | not reported | reported | reported | not reported |
| RH8107 on `<returns>Nothing</returns>` of `Run` | reported | reported | not reported | reported |
| RH8020 on `Stop` | not reported | reported | reported | not reported |
| RH8107 on `<returns>Nothing` of `Stop` | reported | reported | not reported | reported |
| RH8026 on `Count` | not reported | reported | reported | not reported |
| RH8030 on `<summary></summary>` of `Count` | reported | not reported | not reported | reported |
| RH8026 on `Size` | reported | reported | reported | reported |

- A: a malformed comment documents nothing, so the rules that require a summary report the declaration. The rules that check a single written element keep reporting it, except RH8030.
- B: as A, and no rule that checks a single element reports anything in a malformed comment.
- C: as today.

The rules that require a summary are RH8001 to RH8029, RH8031, and RH8034 to RH8036. The rules that check single elements are RH8102 to RH8104, RH8106, RH8107, RH8109 to RH8111, RH8201 to RH8204, RH8305, RH8306, and RH8309. Both lists are complete.

Why A: the compiler writes no documentation at all for such a declaration, and an element that has to go or change stays wrong whether or not the XML around it is well-formed.

Requirement IDs, for the lead: SHARED-DOC-005, SHARED-DOC-006, SHARED-DOC-007, SHARED-DOC-013, RH8030-001, RH8031-001. B would also retire what SHARED-DOC-017, RH8107-001, RH8107-007, RH8202-004, and RH8204-002 require for elements without an end tag. A and B contradict existing RH8001 and RH8013 tests that pin "not reported" for a malformed first comment.

**2 · RH8107, RH8204, and the other rules that check single elements — a documentation comment the compiler ignores**

Input:

```csharp
/// <summary>C</summary>
public class C
{
    /// <summary>Runs <placeholder>now</placeholder></summary>
    /// <returns>Nothing</returns>
    // Note
    /// <remarks>Slow</remarks>
    public void Run() { }

    /// <summary>Stops</summary>
    // Note
    /// <summary>Stops</summary>
    /// <returns>Nothing</returns>
    public void Stop()
    {
        /// Later: <placeholder>text</placeholder>
        var a = 0;
    }
}
```

The compiler ignores the comments above `// Note` and the one in the method body. RH8204 is "Do not use placeholder elements".

| Diagnostic | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| RH8107 on `<returns>` above `// Note` (`Run`) | reported | not reported | not reported |
| RH8204 on `<placeholder>now</placeholder>` above `// Note` (`Run`) | reported | not reported | reported |
| RH8107 on `<returns>` below `// Note` (`Stop`) | not reported | reported | reported |
| RH8204 on `<placeholder>text</placeholder>` in the method body | reported | not reported | reported |

- A: no rule reports an element of a comment that documents nothing, wherever it stands.
- B: the same, except that RH8204 reports a placeholder in every `///` and `/** */` comment, as today.

Both apply to RH8030, RH8102 to RH8104, RH8106, RH8107, RH8109 to RH8111, RH8201 to RH8203, and RH8306 as shown for RH8107. This list is complete; RH8205, RH8305, and RH8309 already work this way.

Why A: such a comment is an ordinary remark that never reaches the generated documentation, and RH8205, RH8305, and RH8309 already leave it alone.

Requirement IDs, for the lead: SHARED-DOC-004, SHARED-COMMENT-001, RH8107-001, RH8204-001. The recorded answers in `sdd/changes/2026-12/comment-that-documents-nothing.md` give the reason for the RH8107 rows; they name other rules and do not mention RH8204.

**3 · RH8001 · Non-private classes must be documented, and RH8108 · Generic type parameters must be documented — a partial type in several parts**

Input:

```csharp
/// <summary>Outer</summary>
public class Outer
{
    /// <summary>Documented</summary>
    public partial class A { }

    public partial class A { }

    public partial class B { }

    partial class B { }

    /// <summary>Complete</summary>
    public partial class D { }

    /// <remarks>a & b</remarks>
    public partial class D { }

    /// <summary>First</summary>
    public partial class E<T> { }

    /// <remarks>Second</remarks>
    public partial class E<T> { }
}
```

The compiler joins the comments of all parts. RH8002 is "Private classes must be documented".

| Type | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `A`, one part has a summary | RH8001 on the second part | not reported | not reported |
| `B`, no part has a comment | RH8001 on the first part, RH8002 on the second | RH8001 on the first part only | RH8001 on both parts |
| `D`, the second part's comment is malformed | RH8001 on the second part | RH8001 on the second part | RH8001 on the second part |
| `E`, no part describes `T` | RH8108 on `T` of both parts | RH8108 on `T` of the first part only | RH8108 on `T` of both parts |

- A: one report per type, on the first part that would be reported if it stood alone.
- B: one report on each part that would be reported if it stood alone.

In both, a type is public when any part says so, so RH8001 and not RH8002 reports `B`. The row for `D` assumes answer 1A or 1B; with 1C it is also unchanged. The same holds for the other rules that require a summary on a type: RH8002 to RH8010, RH8035, and RH8036. The list is complete.

Why A: the compiler writes one documentation entry for the type, so one missing summary is one finding, and it stands on a part where something has to change.

Requirement IDs, for the lead: SHARED-DIAG-004 (first paragraph: judged by the symbol, reported at most once), SHARED-DIAG-012, SHARED-DOC-001, SHARED-DOC-002, SHARED-DOC-005, SHARED-DOC-011, RH8108-001.

## Internal choices

- The group of a partial type (question 3, `B`) is the open part of thoenissen/Reihitsu#1092. "At most one report per type" cannot hold while each part picks its own group, and SHARED-DIAG-004 already asks for the type's accessibility. Recommendation: take that part into this run, together with the sentences about parts on the pages RH8001 to RH8016. Alternative: leave it to #1092; then `B` keeps one RH8001 and one RH8002 report until it lands. That alternative changes the `B` row, so it would have to be shown in question 3.
- Tag casing is not asked as a shape question: `sdd/changes/2026-12/documentation-tag-casing.md` records the maintainer's answer that documentation tags are case-sensitive and have no namespace. The draft applies it to every element name this run touches and lists each changed output in the change doc.
- `<Param>` and `<Typeparam>` as the description of a parameter (RH8032, RH8033, RH8101, RH8108) stay with thoenissen/Reihitsu#1449. The rules that check a written `<param>` or `<typeparam>` (RH8102 to RH8104, RH8109 to RH8111) become case-sensitive here.
- `<Code>` and `<Example>` keep protecting their content from RH8107 and RH8202 in any casing. RH8107-003 requires that, its fix would otherwise delete sample text, and no output changes.
- Joined comments (RH8102, RH8109, and RH8309 across a blank line) do not decide the shape. Their outputs go into the change doc and the next batch of questions.
- SHARED-DOC-022 stays, but with answer 1A or 1B its example with XML that is not well-formed also gains RH8020 on the broken parts, so the draft updates that example.

## Follow-up candidates

- RH8203 · `<inheritdoc/>` on a partial type whose base list stands on another part.

  ```csharp
  public class O { }

  /// <inheritdoc/>
  public partial class Der { }

  public partial class Der : O { }
  ```

  Real output: RH8203 on `<inheritdoc/>`. It looks wrong because the type has a base class, and SHARED-DIAG-009 says that the part holding the base list does not decide a verdict; RH8203-001 leaves partial types uncovered. Readings: A (recommended), not reported; B, reported as today. Filter facts: it does not damage user code; no corpus hit in `src/`, and `thoenissen/Scruffy` was not searched.
