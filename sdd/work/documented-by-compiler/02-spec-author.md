Role: spec author
Commit: 0d1e56a
Verdict: open question

The change doc `sdd/changes/2026-12/documentation-as-compiled.md`, the spec diff, and the rule pages are written in full, on the recommended option of every question below. Seven outputs are decided by no answer, and the tests of the requirements each question names wait for it. My prompt carried no intended fix or hoped-for verdict.

## What decides each listed output change

| Entry of the change doc | Decided by |
|---|---|
| 1, `Add`, `Subtract`, `Count`, `Size`, `Width`, `Stop` | answer 1A |
| 1, `Run` (well-formed summary, blank line, malformed comment) | the reason of 1A: the compiler discards the whole entry. The question did not show this input; see *Internal choices* 1 |
| 1, `Reset` (malformed comment above `// Note`) | no change; SHARED-COMMENT-001 and the reason of 2A |
| 2, RH8107, RH8204, RH8203 on `Resume` | answer 2A |
| 2, RH8203 on `Open` moves to the element | 2A with RH8203-002: the comment below `// Note` is the first one that counts |
| 2, RH8201 on `ToString` and what its fix replaces | 2A: the comment above `// Note` can no longer be the reported one |
| 2, the withheld fix of RH8107 and RH8202 | nothing — question 7 |
| 3, all types | answer 3A; the group by all parts is in 3A as well. `F` reads "the first part that would be reported if it stood alone" for each type parameter; see *Internal choices* 2 |
| 4, all rows | `documentation-tag-casing.md`: tag names are case-sensitive and have no namespace; the moved elements in the RH8309 fix also by RH8309-009 |
| 5 | nothing — question 1 |
| 6 | nothing — question 2 |
| 7 | nothing — question 3 |
| 8 | nothing — question 4 |
| 9 | nothing — question 5 |
| 10 | nothing — question 6 |

For the lead: RH8107-001 said until now that the tag is "matched case-insensitively" and showed `<Returns>` as reported. I read the tag-casing decision as overriding it. If you do not, RH8107 on `<Returns>` is an eighth question.

## Changed requirements

- RH8001-002 — The diagnostic is on the class name — changed
- RH8002-002 — The diagnostic is on the class name — changed
- RH8003-002 — The diagnostic is on the struct name — changed
- RH8004-002 — The diagnostic is on the struct name — changed
- RH8005-002 — The diagnostic is on the interface name — changed
- RH8006-002 — The diagnostic is on the interface name — changed
- RH8007-002 — The diagnostic is on the record name — changed
- RH8008-002 — The diagnostic is on the record name — changed
- RH8009-002 — The diagnostic is on the record struct name — changed
- RH8010-002 — The diagnostic is on the record struct name — changed
- RH8030-001 — A summary without text is reported — changed
- RH8031-001 — An extension declaration without a summary is reported — changed
- RH8031-002 — An extension declaration whose summary has no text is reported — changed
- RH8031-003 — Where the diagnostic is — changed
- RH8035-002 — The diagnostic is on the union name — changed
- RH8036-002 — The diagnostic is on the union name — changed
- RH8104-001 — A `<param>` element without text is reported — changed
- RH8105-001 — A missing return value description is reported — changed
- RH8106-001 — A `<returns>` element without text is reported — changed
- RH8107-001 — A `<returns>` element on a `void` member is reported — changed
- RH8107-006 — The fix removes the element and only the lines it owns — changed
- RH8108-001 — An undocumented type parameter is reported — changed
- RH8108-002 — The diagnostic is on the type parameter name — changed
- RH8111-001 — A `<typeparam>` element without text is reported — changed
- RH8201-001 — A documented member that inherits its documentation is reported — changed
- RH8201-004 — The diagnostic covers the documentation comment — changed
- RH8201-005 — The fix replaces the comment with `<inheritdoc/>` — changed
- RH8202-001 — A `<value>` element is reported — changed
- RH8202-003 — The fix removes the element — changed
- RH8203-001 — `<inheritdoc>` on a declaration that inherits nothing is reported — changed
- RH8203-002 — The diagnostic is on the element or on the declaration's name — changed
- RH8203-004 — A part of a partial member gets the verdict of a declaration in one part — changed
- RH8204-001 — A `<placeholder>` element is reported — changed
- RH8305-001 — A summary on fewer than three lines is reported — changed
- RH8305-002 — Other summaries are not reported — changed
- RH8306-001 — The summary of a property or indexer is checked — changed
- RH8309-001 — An element out of the prescribed order is reported — changed
- RH8309-003 — One diagnostic per comment, on the first element out of order — changed
- RH8309-007 — The fix is withheld for a later documentation comment — changed
- RH8309-008 — A comment that documents nothing is not reported — changed
- SHARED-DIAG-004 — A partial declaration is one declaration — changed
- SHARED-DOC-001 — Every declaration of the rule's element kind is checked — changed
- SHARED-DOC-002 — Private and non-private groups — changed
- SHARED-DOC-004 — The documentation comments of a declaration precede it — changed
- SHARED-DOC-005 — A top-level `<summary>` or `<inheritdoc>` documents the element — changed
- SHARED-DOC-006 — A later documentation comment counts too — changed
- SHARED-DOC-007 — An included documentation file counts — changed
- SHARED-DOC-011 — Parameters are checked only on documentation without `<inheritdoc>` — changed
- SHARED-DOC-012 — A parameter is documented by a top-level element with its name — changed
- SHARED-DOC-013 — Merged extension declarations share their documentation — changed
- SHARED-DOC-015 — Parameter descriptions follow the order of the parameters — changed
- SHARED-DOC-016 — A parameter description names its parameter — changed
- SHARED-DOC-017 — An end tag with another name is no end tag of its own — changed
- SHARED-DOC-018 — A removed element takes only the lines it owns — changed
- SHARED-DOC-020 — Documentation elements are checked on every declaration that can be documented — changed
- SHARED-DOC-022 — A part of a partial member is judged by its own documentation — changed
- SHARED-DOC-023 — Documentation tags are matched exactly — added
- SHARED-DOC-024 — Malformed XML documents nothing — added
- SHARED-DOC-025 — A partial type has one documentation and one report — added
- SHARED-DOC-026 — The elements of every documentation comment are checked — added
- SHARED-DOC-027 — Removing an element does not turn a remark into documentation — added

The `-001` requirements of RH8001 to RH8029, RH8032 to RH8036, and RH8101 change their output through the shared requirements, without a change to their text.

Rule pages changed: RH8001 to RH8010, RH8035, RH8036 (parts of a partial type), RH8108 (one part with the tag is enough), RH8031 (`<inheritdoc/>` is accepted; goes back when question 4 is answered B). RH8011 to RH8016 are unchanged, although decision 2 names them: enums, enum members, and delegates cannot be declared in several parts. The other pages are unchanged, because only corner cases change. No diagnostic or code-fix text changes.

## Examples for the tests

Every example of SHARED-DOC-023 to SHARED-DOC-027, and the new or changed examples of SHARED-DOC-002, -004, -007, -011, -017, -022, RH8030-001, RH8031-001, RH8105-001, RH8107-001, RH8201-001, RH8203-001, RH8204-001, RH8305-002, RH8306-001, RH8309-001, RH8309-007, and RH8309-008. The inputs of the change doc show the same boundaries in one file per entry.

Existing tests that state the old behavior, found by name and not a complete list: `VerifyNoDiagnosticForClassWithMalformedAmpersandInDocumentation` and `VerifyNoDiagnosticForClassWithUnclosedTagInDocumentation` (RH8001), `VerifyNoDiagnosticForEnumMemberWithMalformedAmpersandInDocumentation` (RH8013), and `VerifyElementsOfFirstCommentNextToMalformedXmlCountForTheirOwnPart` and the examples of SHARED-DOC-022 in `PartialMemberOpenDocumentationTests`.

## Examples checked

- The 29 new or changed C# examples of the specs: `scripts/compile-fixture.sh` compiles all 29. `scripts/apply-fix.sh --diagnostics-only` for RH8001 to RH8036, RH8101 to RH8111, RH8201 to RH8204, RH8305, RH8306, and RH8309 on `main` code differs from the marked spans only where this change is meant to change them.
- Included files: `scripts/apply-fix.sh` does not resolve `<include>`, also with `docs.xml` next to the fixture, so the example of SHARED-DOC-007 and the `short` block of entry 8 are checked as compiling only. That RH8031 reads no included file today is taken from its previous coverage sentence; a test with the file has to confirm it.
- The 14 C# files of the change doc: all compile, and *Before* is the output of the same command for RH8001 to RH8004, RH8020, RH8022, RH8026, RH8030 to RH8035, RH8101 to RH8111, RH8201 to RH8205, RH8305, RH8306, and RH8309.
- `scripts/apply-fix.sh` for RH8309 on the RH8309-007 example and on `<Param>` in entry 4, and for RH8201 and RH8107 on entry 2: the results on `main` are the ones shown as *Before*. The results shown as *After* are not built, so they are only compiled.
- Unchanged examples of all specs, searched for miscased or namespaced tags, malformed XML, partial types, and separated or joined comments: I read every hit outside RH8205 and found none stale. RH8205 does not change, so I did not read its examples again.
- `scripts/test.sh --project architecture`: 367 of 368 pass. `EveryRequirementOfAnEnforcedSpecIsCovered` fails for SHARED-DOC-023 to SHARED-DOC-027, which have no test yet.

## Output questions

**1 · RH8001, RH8020, RH8035, RH8101, RH8105, RH8108, RH8201 · Documentation that stands only above an ordinary comment**

Input:

```csharp
/// <summary>Service</summary>
// Note
/// <remarks>Slow</remarks>
public class Service
{
    /// <summary>Runs</summary>
    /// <returns>Count</returns>
    // Note
    /// <remarks>Slow</remarks>
    public int Run() => 0;

    /// <inheritdoc/>
    // Note
    /// <summary>Adds</summary>
    public int Add<T>(int value) => value;

    /// <inheritdoc/>
    // Note
    /// <summary>Text</summary>
    /// <returns>Text</returns>
    public override string ToString() => "";

    /// <remarks>Slow</remarks>
    // Note
    /// <summary>Stops</summary>
    public void Stop() { }
}

/// <param name="x">X</param>
// Note
/// <remarks>Remarks</remarks>
public union Shape(int, string);
```

| Diagnostic | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| RH8001 on `Service` | not reported | reported | not reported |
| RH8020 and RH8105 on `Run` | not reported | reported | not reported |
| RH8101 on `value`, RH8108 on `T`, RH8105 on `Add` | not reported | reported | not reported |
| RH8201 on the comment below `// Note` of `ToString` | not reported | reported | not reported |
| RH8020 on `Stop` | not reported | not reported | not reported |
| RH8035 on `Shape` | not reported | reported | not reported |

The answer holds for RH8001 to RH8029, RH8031 to RH8036, RH8101, RH8105, RH8108, and RH8201; the list is complete.

Why A: the compiler drops the comment above `// Note`, so the generated documentation has no summary for these declarations.

Requirements: SHARED-DOC-004, -005, -011, -022, RH8105-001, RH8201-001.

**2 · The rules that check a written element · An element in a later comment, behind a blank line**

Input:

```csharp
/// <summary>Service</summary>
public class Service
{
    /// <summary>Adds</summary>

    /// <param name="a"></param>
    /// <param name="z">Z</param>
    /// <returns></returns>
    public int Add(int a, int b) => a + b;

    /// <summary>Subtracts</summary>
    /// <param name="a">A</param>

    /// <param name="b">B</param>
    /// <returns>Difference</returns>
    public int Subtract(int a, int b) => a - b;

    /// <summary>Runs</summary>

    /// <typeparam name="T"></typeparam>
    /// <typeparam>Second</typeparam>
    /// <typeparam name="X">X</typeparam>
    /// <param>First</param>
    /// <returns>Nothing</returns>
    /// <value>Value</value>
    public void Run<T>(int a) { }

    /// <remarks>Fast</remarks>

    /// <summary>Gets the size.</summary>
    public int Size { get; }

    /// <summary>Text</summary>

    /// <inheritdoc/>
    public override string ToString() => "";

    /// <remarks>Fast</remarks>

    /// <summary></summary>
    public int Count;
}
```

| Diagnostic | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| RH8104 on `<param name="a">`, RH8102 on `<param name="z">`, RH8106 on `<returns>` of `Add` | not reported | reported | not reported |
| RH8102 on `<param name="b">` of `Subtract` | not reported | not reported | not reported |
| RH8111, RH8110, RH8109, RH8103, RH8107, RH8202 on the elements of `Run` | not reported | reported | not reported |
| RH8306 on the summary of `Size` | not reported | reported | not reported |
| RH8201 on `ToString` | reported | not reported | reported |
| RH8030 on the empty summary of `Count` | not reported | not reported | not reported |

The answer holds for RH8102 to RH8104, RH8106, RH8107, RH8109 to RH8111, RH8201, RH8202, and RH8306; the list is complete.

Why A: the compiler joins the comments, so a blank line does not change what the reader sees.

Requirements: SHARED-DOC-026, SHARED-DOC-015, and the rules' `-001`.

**3 · RH8309 · XML documentation elements must follow the prescribed order — across two comments**

Input:

```csharp
class C
{
    /// <remarks>Remarks</remarks>

    /// <summary>Runs</summary>
    void Run() { }

    /// <remarks>Remarks</remarks>
    /// <summary>
    /// Adds
    /// </summary>

    /// <param name="a">A</param>
    void Add(int a) { }

    /// <remarks>Remarks</remarks>
    // Note
    /// <summary>
    /// Count
    /// </summary>
    int _count;
}
```

| Diagnostic | Before (`main`) | After, A (recommended) | After, B | After, C |
|---|---|---|---|---|
| RH8309 on `<summary>` of `Run` | not reported | reported, no fix | reported, no fix | not reported |
| RH8309 on `<summary>` of `Add` | reported, with fix | reported, with fix | reported, with fix | reported, with fix |
| RH8309 on `<param>` of `Add` | not reported | reported, no fix | not reported | not reported |
| RH8309 on `<summary>` of `_count` | not reported | not reported | not reported | not reported |

A reports at most one element per comment, B at most one per declaration, C stays as today.

Why A: the reader sees one joined documentation in the wrong order, and no report of today disappears.

Requirements: RH8309-001, -003, -007, -008.

**4 · RH8031 · What counts as the summary of an extension block**

`docs.xml` next to the source holds `<doc><summary>From the file</summary></doc>`. Input:

```csharp
/// <summary>Extensions</summary>
public static class Extensions
{
    /// <inheritdoc cref="Extensions"/>
    extension(string value) { }

    /// <include file='docs.xml' path='doc/*'/>
    extension(short value) { }

    /// <remarks>Remarks</remarks>

    /// <summary>Later</summary>
    extension(int value) { }

    /// <summary>First</summary>
    extension(char value) { }

    extension(char value) { }

    extension(byte value) { }

    extension(byte value) { }

    /// <remarks>Remarks</remarks>

    /// <summary></summary>
    extension(long value) { }
}
```

| Extension declaration | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `string` (`<inheritdoc cref>`), `short` (included file), `int` (later comment) | reported on `extension` | not reported | reported on `extension` |
| second `char` (the first block has the summary) | reported on `extension` | not reported | reported on `extension` |
| both `byte` blocks | both reported | both reported | both reported |
| `long` (empty summary in a later comment) | reported on `extension` | reported on `<summary></summary>` | reported on `extension` |

The rows are complete for what newly counts.

Why A: the generated documentation has a summary for these blocks, and RH8032 and RH8033 already read it this way.

Requirements: RH8031-001 to RH8031-003, SHARED-DOC-013.

**5 · RH8031, RH8032, RH8033 · Extension blocks for the same type, one with malformed XML**

Input:

```csharp
/// <summary>Extensions</summary>
public static class Extensions
{
    /// <summary>First</summary>
    /// <param name="value">Value</param>
    extension(long value) { }

    /// <summary>a & b</summary>
    /// <param name="value">Value</param>
    extension(long value) { }

    /// <inheritdoc/>
    extension<T>(T[] value) { }

    /// <summary>a & b</summary>
    extension<T>(T[] value) { }
}
```

| Extension declaration | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| first `long` | RH8032 | not reported | RH8031, RH8032 |
| second `long` (malformed) | RH8032 | RH8031, RH8032 | RH8031, RH8032 |
| first `T[]` | RH8031 | not reported | RH8031, RH8032, RH8033 |
| second `T[]` (malformed) | RH8032, RH8033 | RH8031, RH8032, RH8033 | RH8031, RH8032, RH8033 |

Why A: only the malformed comment has to be repaired. B follows the compiler literally, which discards the documentation of all merged blocks; the issue proposes B. A matches answer 3A, which reports a partial type on the malformed part only.

Requirements: SHARED-DOC-013, SHARED-DOC-024.

**6 · RH8204 · Placeholder elements in another casing or in a namespace**

Input:

```csharp
/// <summary>Service</summary>
public class Service
{
    /// <summary>Saves the <PlaceHolder>customer</PlaceHolder></summary>
    public void Save() { }

    /// <summary>Loads the <x:placeholder xmlns:x="urn:x">customer</x:placeholder></summary>
    public void Load() { }

    /// <summary>Stops the <placeholder>customer</placeholder></summary>
    public void Stop() { }
}
```

| Diagnostic | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| RH8204 on `<PlaceHolder>` | reported | not reported | reported |
| RH8204 on `<x:placeholder>` | reported | not reported | reported |
| RH8204 on `<placeholder>` | reported | reported | reported |

Why A: tag names are then compared the same way in every rule. The cost: RH8205 does not know `placeholder`, so no rule reports `<PlaceHolder>` any more.

Requirements: SHARED-DOC-023, RH8204-001.

**7 · RH8107, RH8202 · The fix when the element is the only documentation below an ordinary comment**

Input:

```csharp
class C
{
    /// <summary>Old text</summary>
    // Note
    /// <returns>Nothing</returns>
    void Run() { }
}
```

Before (`main`): not reported.

After, A (recommended): RH8107 is reported on `<returns>Nothing</returns>`; no fix offered.

After, B: RH8107 is reported, and the fix gives

```csharp
class C
{
    /// <summary>Old text</summary>
    // Note
    void Run() { }
}
```

The other side of the boundary: with `/// <summary>Runs</summary>` below `// Note` as well, the fix is offered under both options and removes only the `<returns>` line. The answer holds for RH8107 and RH8202; the list is complete.

Why A: after B, the compiler takes `Old text`, which it ignored before, as the documentation of `Run`.

Requirements: SHARED-DOC-027, RH8107-006, RH8202-003. B retires SHARED-DOC-027 before it is accepted.

## Internal choices

1. A well-formed comment next to a malformed one counts for nothing, and RH8030 is silent about an empty summary in it. Alternative: ask it as a question of its own. I verified with a documentation build that the compiler discards both.
2. For RH8108, "the first part that would be reported" is read for each type parameter, so `F` gets its two reports on two parts. Alternative: all type parameters on one part, which would report `T` on a part that describes it.
3. "First part" is the order in which the compiler receives the files, then the position in the file. A generated part is never chosen, but its documentation counts. Alternative: the order of file paths.
4. Five separate requirements (SHARED-DOC-023 to SHARED-DOC-027) instead of longer SHARED-DOC-004 and -005, so that one answer amends one requirement.
5. The element that leaves a union unjudged (SHARED-DOC-019) is still matched in any casing; an accepted requirement states it. A `<param>` in an ignored comment no longer has that effect (question 1, `Shape`).

## Follow-up candidates

- RH8203 reports a partial type twice when one part has a summary and another `<inheritdoc/>`: on the name of the first part and on the element of the second. It damages no user code; no corpus hit in `src/`, and `thoenissen/Scruffy` was not searched. Input: `/// <summary>H</summary> public partial class H<T> { }` and `/// <inheritdoc/> public partial class H<T> { }`. One report on the element would match answer 3A.
- RH8203 on `<inheritdoc/>` of a partial type whose base list is on another part (from 01). Same facts.
