Role: spec author
Commit: e69d058
Verdict: shape question

No spec, change doc, or rule page is written yet. The issue states its goals as principles, and the runs below show that they contradict each other or what the compiler and the editor do. The answers decide how SHARED-DOC-010, -012, -014, -024, RH8030-001, RH8030-002, RH8031-002, and RH8306-001 are worded.

## Changed requirements

None yet.

## Examples for the tests

None yet.

## Examples checked

None in a spec yet. For the question inputs:

- `scripts/compile-fixture.sh` on all six fixtures: 6 compiled, 0 with errors.
- *Before*: `scripts/apply-fix.sh --diagnostics-only` with RH8101, RH8102, RH8108, RH8030, RH8031, and RH8306 on the inputs exactly as shown. The one exception is the `<include>` case of question 4: the runner loads no included file, so its *Before* is read from the analyzer, not run.
- Compiler: a scratch project built with SDK 11.0.101 and `GenerateDocumentationFile`; whether a name is bound is read from CS1572 and CS1573.
- Editor: the documentation reader and formatter of Roslyn (`DocumentationComment`, the C# documentation comment formatting service) from the `dotnet-format` folder of SDK 11.0.101, called through reflection. They turn documentation into tooltip text; no editor was started.

## Facts that differ from the inputs of this run

- `00-lead.md`, *Intake check*: an empty summary **followed by** one with text in one comment on a class is reported by RH8030 today; only the reverse order is not. So RH8030 depends on the order, as RH8031 does.
- `00-lead.md`, *Intake check*: `<remarks>`, blank line, `<summary></summary>` on a class is **not** reported today. It is a change, not a goal that already holds. `documentation-as-compiled.md` (entry 6) also lists it as not reported.
- The issue says a parameter counts exactly when the compiler binds the element, and also that `<PARAM>` does not count. The compiler binds `<PARAM name="value">` (no CS1573), and a source `<param xmlns="urn:x" name="value">` as well. It does not bind `<x:param>`.
- The compiler binds `name=" value "`, `name="va&#x200B;lue"`, `name="v\u0061lue"`, and `name="value x"`, but writes the attribute text unchanged, and the editor finds no description for `value` under any of the four.
- The issue counts CDATA as no text because it renders nothing. The editor shows the text of a CDATA section.
- With several summaries, the editor shows the first one only: for an empty one followed by one with text, the tooltip is empty. The same holds for a partial type whose first part has the empty one.
- The issue wants RH8306 to read the rendered text, but the comment it relies on (thoenissen/Reihitsu#1311) lists `<para>Gets value</para>`, `Returns&#32;value`, and `Value&#46;` as not reported. As rendered, each of them reads as a sentence.

## Output questions

Each table row names the reported span in one line. Requirement IDs, for the lead only: 1 and 2 — SHARED-DOC-012, SHARED-DOC-024; 3 — SHARED-DOC-010, SHARED-DOC-014; 4 — RH8030-001, RH8030-002, RH8031-002, SHARED-DIAG-006; 5 — RH8306-001.

**1 · RH8101 · Element parameters must be documented — `<param>` in another casing or in a namespace**

Input:

```csharp
/// <summary>Service</summary>
public class Service
{
    /// <summary>Runs</summary>
    /// <PARAM name="value">Value</PARAM>
    public void Casing(int value) { }

    /// <summary>Runs</summary>
    /// <x:param xmlns:x="urn:x" name="value">Value</x:param>
    public void Prefix(int value) { }

    /// <summary>Runs</summary>
    /// <param xmlns="urn:x" name="value">Value</param>
    public void Namespace(int value) { }

    /// <summary>Runs</summary>
    /// <TYPEPARAM name="T">Element</TYPEPARAM>
    public void Generic<T>() { }
}
```

Before (`main`): not reported.

After, A (recommended): only `<param>` and `<typeparam>` in lower case and without a namespace count.

```csharp
    public void Casing(int {|RH8101:value|}) { }
    public void Prefix(int {|RH8101:value|}) { }
    public void Namespace(int {|RH8101:value|}) { }
    public void Generic<{|RH8108:T|}>() { }
```

After, B: not reported, as today.

The answer holds for RH8101, RH8108, RH8032, and RH8033; the list is complete.

Why A: every other documentation tag already counts only in this spelling, although the compiler and the editor also accept `<PARAM>`.

**2 · RH8101 · Element parameters must be documented — a `name` that is not exactly the parameter's name**

Input:

```csharp
/// <summary>Service</summary>
public class Service
{
    /// <summary>Runs</summary>
    /// <param name=" value ">Value</param>
    public void Spaces(int value) { }

    /// <summary>Runs</summary>
    /// <param name="va&#x200B;lue">Value</param>
    public void FormatCharacter(int value) { }

    /// <summary>Runs</summary>
    /// <param name="v\u0061lue">Value</param>
    public void Escape(int value) { }

    /// <summary>Runs</summary>
    /// <param name="value x">Value</param>
    public void TwoWords(int value) { }

    /// <summary>Runs</summary>
    /// <param name="@value">Value</param>
    public void Verbatim(int value) { }
}
```

Before (`main`): RH8101 on `value` of all five methods.

After, A (recommended): unchanged, RH8101 on `value` of all five methods.

After, B: the compiler's reading counts, so RH8101 is reported on `value` of `Verbatim` only.

The answer holds for RH8101, RH8108, RH8032, and RH8033; the list is complete. `name="value"` documents the parameter under both options.

Why A: the compiler accepts the first four without a warning, but the editor shows no description for `value` on any of them, and no other documentation rule would point that out. A departs from the issue, which asks for B.

**3 · RH8030 · Element documentation must have summary text — what counts as text**

Input:

```csharp
/// <summary><!-- later --></summary>
public class A { }

/// <summary><para/></summary>
public class B { }

/// <summary><c></c></summary>
public class C { }

/// <summary><?pi ?></summary>
public class D { }

/// <summary><see/></summary>
public class E { }

/// <summary>&#x200B;</summary>
public class F { }

/// <summary>&#x7F;</summary>
public class G { }

/// <summary><![CDATA[ ]]></summary>
public class H { }

/// <summary><![CDATA[Reads a < b]]></summary>
public class I { }

/// <summary><c>Text</c></summary>
public class J { }

/// <summary><see cref="A"/></summary>
public class K { }

/// <summary><see langword="null"/></summary>
public class L { }

/// <summary><inheritdoc cref="J"/></summary>
public class M { }

/// <summary>&#x3164;</summary>
public class N { }
```

Before (`main`): none of the summaries is reported.

| Summary of | After, A (recommended) | After, B |
|---|---|---|
| `A` to `H` | RH8030 on `<summary>` | RH8030 on `<summary>` |
| `I`, a CDATA section with text | not reported | RH8030 on `<summary>` |
| `J` to `N` | not reported | not reported |

In both options, an element without content counts as text only when it stands for some: `<see>`, `<seealso>`, `<paramref>`, and `<typeparamref>` that name something, `<inheritdoc>`, and an `<include>` that brings text in. Every other element counts by the text inside it. A character that shows nothing — a format or control character — counts as white space; U+3164 and U+2800 count as text.

The answer holds for the text of `<summary>` (RH8030, RH8031), `<param>` (RH8104), `<returns>` (RH8106), and `<typeparam>` (RH8111); the list is complete.

Why A: the editor shows `Reads a < b`, so the reader has a description. B is what the issue asks for.

**4 · RH8030 · Element documentation must have summary text — several summaries, and summaries outside the first comment**

`empty.xml` holds `<doc><summary></summary></doc>`. Input:

```csharp
/// <summary></summary>
/// <summary>Text</summary>
public class A { }

/// <summary>Text</summary>
/// <summary></summary>
public class B { }

/// <summary>Text</summary>

/// <summary></summary>
public class C { }

/// <remarks>Remarks</remarks>

/// <summary></summary>
public class D { }

/// <summary></summary>
/// <summary></summary>
public class E { }

/// <summary></summary>
public partial class F { }

/// <summary>Text</summary>
public partial class F { }

/// <include file='empty.xml' path='doc/*'/>
public class G { }
```

| Class | Before (`main`) | After, A (recommended): every empty summary | After, B: only when no summary has text |
|---|---|---|---|
| `A` | the empty summary | the empty summary | not reported |
| `B` | not reported | the empty summary | not reported |
| `C` | not reported | the empty summary | not reported |
| `D` | not reported | the empty summary | the empty summary |
| `E` | the first summary | both summaries | the first summary |
| `F` | the empty summary | the empty summary | not reported |
| `G` | not reported | the `<include>` element | the `<include>` element |

RH8031 (Extension declarations must have summary text) follows the same answer for an `extension` block with the comments of `A`, `B`, `C`, and `E`; today it reports the empty summary of `A` and not that of `B`. Two neighbours stay as they are under both options: an empty summary on one of several merged `extension` blocks is reported although another has text, as you decided before, and each part of a partial method or property is judged by its own comment.

Why A: the editor shows only the first summary, so on `A` and `F` the tooltip is empty although a text exists, and an empty `<returns>` next to one with text is already reported in either order. B is what the issue suggests.

**5 · RH8306 · Property or indexer summary must use a noun phrase instead of a sentence — markup inside the summary**

Input:

```csharp
public class Box
{
    /// <summary>Gets<!-- c -->value</summary>
    public int A => 0;

    /// <summary>Value.<!-- c --></summary>
    public int B => 0;

    /// <summary>Gets<?pi ?>value</summary>
    public int C => 0;

    /// <summary>Gets<see cref="Box"/>value</summary>
    public int D => 0;

    /// <summary><para>Gets value</para></summary>
    public int E => 0;

    /// <summary>Gets&#32;value</summary>
    public int F => 0;

    /// <summary>Value&#46;</summary>
    public int G => 0;

    /// <summary><![CDATA[Gets value]]></summary>
    public int H => 0;
}
```

| Summary of | Before (`main`) | After, A (recommended): only comments and processing instructions disappear | After, B: the text as the reader sees it |
|---|---|---|---|
| `A`, `C` (read `Getsvalue`) | RH8306 on `<summary>` | not reported | not reported |
| `B` | RH8306 on `<summary>` | RH8306 on `<summary>` | RH8306 on `<summary>` |
| `D` | RH8306 on `<summary>` | RH8306 on `<summary>` | RH8306 on `<summary>` |
| `E`, `F`, `G`, `H` | not reported | not reported | RH8306 on `<summary>` |

Why A: the issue asks only for the comment case, and the decision it cites keeps `E`, `F`, and `G` unreported; B adds reports for rare spellings.

## Internal choices

- The verdict is `shape question` instead of a draft on the recommendations: three of the five recommendations depart from the issue's goals, so a draft written on either side is likely to be rewritten.
- Taken as decided, not asked: `<param name="value">` as the only element of an indexer with a setter stays reported by RH8102 (SHARED-DOC-021). The issue's goal for it is dropped.
- These changes of the issue do not depend on the answers. They will be listed in the change doc for the lead's regular batch: an empty summary on an explicit interface implementation is reported by RH8030, and `__arglist` is not reported by RH8101.
- RH8202 needs no change: it already reports explicit implementations (RH8202-001 with SHARED-DOC-020).

## Follow-up candidates

_None._
