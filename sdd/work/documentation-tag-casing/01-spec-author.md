Role: spec author
Commit: 72ce8eb216e2e5ccf727c436252c0f4a6e6ca690
Verdict: change doc written

The full draft was written without stopping for a shape question: each open answer below adds or drops one requirement or one list entry and leaves the others as they are.

## Changed requirements

- RH8205-001 — A known tag in another casing is reported — added
- RH8205-002 — A tag in lower case and an unknown tag are not reported — added
- RH8205-003 — An element with a prefix or in an XML namespace is not reported — added
- RH8205-004 — Tags that do not belong together are not reported — added
- RH8205-005 — The content of `<code>` and `<c>` is not reported — added
- RH8205-006 — One diagnostic per element, on the name — added
- RH8205-007 — A comment that documents nothing is not reported — added
- RH8205-008 — The fix writes the tag in lower case — added

Files: `sdd/specs/analyzer/RH8205.md`, `sdd/changes/2026-12/documentation-tag-casing.md` (Draft), `sdd/specs/README.md`, `sdd/specs/requirement-ids.txt`, `documentation/rules/RH8205.md`, one row in `src/Reihitsu.Analyzer.Package/README.MD`.

Not written, because they belong to the implementer: the rule's resource entries, its row in `.editorconfig`, and the rule page's entry in `Reihitsu.sln`. The texts the change doc states: title and message "XML documentation tags must be written in lower case"; code-fix title "Write documentation tag in lower case".

## Examples for the tests

RH8205-001 to RH8205-008, all of them.

## Examples checked

- Every `csharp` and `cs` block of the spec, the change doc, and the rule page (18 files): `scripts/compile-fixture.sh` — 18 compiled, 0 with errors.
- `scripts/apply-fix.sh RH8205` cannot run yet: no analyzer reports the ID. Instead, a throwaway program outside the repository applied the requirements to the blocks of the spec and the change doc with the SDK's Roslyn (11.0.101): the reported spans equal the marked ones in all 16 blocks, and the fix result equals the *after* block for RH8205-008 and both change-doc pairs. The rule page's pair was only compiled.
- Compiler behavior, from a build with a documentation file: `<Summary>` and `<PARAM>` are copied as written; `<Summary>O</summary>` gives CS1570 and the comment is dropped from the file.
- Parser behavior, same Roslyn: `<Summary>T</summary>` is one element with both names present; in `<remarks>a <See cref="A"> b</remarks>`, `</remarks>` closes `See` and `remarks` has no end tag; a lone `</Summary>` gives no element.
- `scripts/test.sh --project architecture`: 365 passed, 3 failed, all because the rule and its tests do not exist yet: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`.

## Premise

The issue says every documentation rule ignores `<Summary>`. That does not hold today: RH8001 reports nothing on a public class documented with `<Summary>` alone (`scripts/apply-fix.sh --diagnostics-only RH8001`), so it accepts the tag. thoenissen/Reihitsu#1091 is what changes that. The compiler's side of the premise holds, and the rule stands on it.

## Output questions

All five are about RH8205 · XML documentation tags must be written in lower case. Before (`main`) is the same in each: not reported.

**1 · Tags that do not belong together** (RH8205-004)

Input:
```csharp
class C
{
    /// <summary>Holds a List<Item></summary>
    int A;

    /// <Summary>Text</remarks>
    int B;

    /// <Summary>Text
    int D;

    /// <custom>Text</Summary>
    int E;
}
```

After, A (recommended): none is reported.

After, B: `Item`, both start tags `Summary`, and the end tag `Summary` are reported; no fix is offered.

On the other side of the boundary, under both options, tags that differ only in casing are reported and fixed:
```csharp
/// <{|RH8205:Summary|}>Text</summary>
```
```csharp
/// <summary>Text</summary>
```

Why A: in `List<Item>`, the author forgot to escape a type, so asking for `<item>` is wrong advice; the compiler already warns about the malformed XML when documentation is generated.

**2 · Inside `<code>` and `<c>`** (RH8205-005)

Input:
```csharp
class C
{
    /// <example>
    /// <Para>A file:</Para>
    /// <code><List><Item>1</Item></List></code>
    /// </example>
    int A;
}
```

After, A (recommended): only `Para` is reported; the fix gives
```csharp
class C
{
    /// <example>
    /// <para>A file:</para>
    /// <code><List><Item>1</Item></List></code>
    /// </example>
    int A;
}
```

After, B: `Para`, `List`, and `Item` are reported; the fixes give
```csharp
class C
{
    /// <example>
    /// <para>A file:</para>
    /// <code><list><item>1</item></list></code>
    /// </example>
    int A;
}
```

Why A: the content is a sample shown as written, and `<Item>` may be the sample's own name.

**3 · The list of known tags** (RH8205-001)

After, A (recommended), complete list: `c`, `code`, `completionlist`, `description`, `example`, `exception`, `include`, `inheritdoc`, `item`, `list`, `listheader`, `para`, `param`, `paramref`, `permission`, `remarks`, `returns`, `see`, `seealso`, `summary`, `term`, `typeparam`, `typeparamref`, `value`.

After, B, complete list: the same and the HTML tags `a`, `b`, `br`, `i`, `u`.

| Input | A | B |
|---|---|---|
| `/// <summary>A <SEE cref="C"/></summary>` | `SEE` reported, fix writes `see` | as A |
| `/// <summary>A<BR/>B</summary>` | not reported | `BR` reported, fix writes `br` |

Why A: the HTML tags only format text, and HTML does not distinguish their casing.

**4 · Where the diagnostic is** (RH8205-006)

Input:
```csharp
/// <Summary>Text</Summary>
```

After, A (recommended): one diagnostic, on the name in the start tag; when only the end tag is wrong, on its name.
```csharp
/// <{|RH8205:Summary|}>Text</Summary>
/// <summary>Text</{|RH8205:Summary|}>
```

After, B: one diagnostic for each wrong tag.
```csharp
/// <{|RH8205:Summary|}>Text</{|RH8205:Summary|}>
/// <summary>Text</{|RH8205:Summary|}>
```

Why A: the two tags are one mistake, and one fix corrects both.

**5 · The rule's identity and texts**

After, A (recommended): ID RH8205, severity warning, enabled by default; title and message "XML documentation tags must be written in lower case"; code-fix title "Write documentation tag in lower case".

After, B: as A, but the message names the tag: "XML documentation tag 'Summary' must be written as 'summary'".

Why A: the diagnostic already marks the name, and the rules next to it use one fixed text.

Already decided, so not asked:

- Reporting the issue's own instances, with their fixes: the maintainer's decision the issue records.
- `<x:Summary>` and `<Summary xmlns="urn:x">` not reported: the maintainer decided that a tag in a namespace is not a documentation tag (thoenissen/Reihitsu#1310, Q1; thoenissen/Reihitsu#1091).
- `/** */` comments judged like `///`, and a comment that documents nothing not reported: SHARED-COMMENT-001, as RH8309-001 and RH8309-008 apply it.

## Internal choices

- Rule number: RH8205, next to the rules about which tags are used; the alternative was RH8310, among the rules about layout and order.
- SHARED-DOC-017 stays unchanged: it lists the rules whose fixes it withholds, and RH8205-004 states why a casing difference is no obstacle here. The alternative was an exception in SHARED-DOC-017.
- `sdd/specs/analyzer/RH8205.md` names the HTML tags as a non-goal on the recommendation of question 3; answer 3B removes that line and extends the list.

## Follow-up candidates

_None._
