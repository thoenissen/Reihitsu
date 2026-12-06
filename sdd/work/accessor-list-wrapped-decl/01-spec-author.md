Role: spec author
Commit: 6eee832
Verdict: shape question

No spec diff and no change doc yet: the answer to the one question below decides the draft's shape. Reading A is a clarification of FMT-BREAK-024 (no change doc), readings B and C are a behavior change of FMT-BREAK-024 (change doc). The draft is written once, on the answer.

## Changed requirements

_None yet._

## Examples for the tests

_None yet._

## Examples checked

Fixtures under `/tmp/sa1830/q/` (`in/`, and one directory per reading `outA/`, `outB/`, `outC/`), three files each:

- `scripts/compile-fixture.sh` on `in/`, `outA/`, `outB/`, `outC/`: every fixture compiles (3 of 3 each).
- `scripts/format.sh` on a copy of `in/`, twice: the result is the Before blocks below, byte-identical on the second pass (idempotent). Reading A's output is today's output.
- `outB/` and `outC/` were written by hand (not built); every line other than the accessor list keeps today's column (`P` on the continuation line at column 8, `int b]` aligned under `int a`).
- `scripts/apply-fix.sh RH5408` on `in/`, `outA/`, `outB/`: `no-diagnostic` for every file under LF and CRLF (RH5408-002 does not report a wrapped signature; indexers are an RH5408 non-goal), so no analyzer disagrees with any reading.

## Output questions

### 1 · Formatter — an auto-accessor list behind a declaration that stays over several lines

The case: a property or an indexer whose accessors are all `get;`/`set;`/`init;` without attributes, comments, or directives, behind a declaration that the formatter leaves over several lines — because a comment or directive in the declaration keeps its line break (the issue's `public int // c⏎P { get; set; }`), or because a wrap the formatter keeps remains (a wrapped parameter list of an indexer, a wrapped tuple type, a wrapped default value, a comment or directive between `this` and `[`). Today the list is always laid out over four or more lines there. The shape-deciding part is whether the answer is a principle for every such declaration, and whether a list the author wrote over several lines collapses too.

Input 1 (comment between the type and the name):
```csharp
class C
{
    public int // c
        P { get; set; }
}
```

Input 2 (indexer with a wrapped parameter list, list written on the last line):
```csharp
interface I
{
    int this[int a,
             int b] { get; }
}
```

Input 3 (same indexer, list written over several lines):
```csharp
interface I
{
    int this[int a,
             int b]
    {
        get;
        set;
    }
}
```

Before (`main`):
```csharp
class C
{
    public int // c
        P
    {
        get;
        set;
    }
}

interface I
{
    int this[int a,
             int b]
    {
        get;
    }
}
```
Input 3 is left unchanged.

After, A: as Before for all three — a declaration over several lines always gets its auto-accessor list laid out over several lines.

After, B (recommended) — the list is on the line the declaration ends on, however the author wrote it:
```csharp
class C
{
    public int // c
        P { get; set; }
}

interface I
{
    int this[int a,
             int b] { get; }
}

interface I
{
    int this[int a,
             int b] { get; set; }
}
```

After, C — the list stays on the declaration's last line only when the author wrote it there; Inputs 1 and 2 as in B, Input 3 left unchanged (over several lines).

Why B: the one-line accessor list then no longer depends on whether the declaration above it is wrapped or on how the list was written, which is what the formatter already does for a declaration it joins.

Both sides of the boundary, the same under every option:
- A declaration the formatter joins onto one line already gets the one-line list today (`int this⏎[int a] { get; }` gives `int this[int a] { get; }`; `public int⏎P { get; set; }` gives `public int P { get; set; }`).
- A list with an attribute on an accessor, a list with a comment or directive inside it, and a list behind a comment in front of its `{` (`int Q /* q */ { get; set; }`, `int R // r⏎{ get; set; }`) keep today's output under every option; they belong to thoenissen/Reihitsu#2059 and to item 15 of thoenissen/Reihitsu#1442, not to this run.
- The list of reasons a declaration stays over several lines (a comment or directive kept by the line-break rules, a kept wrap) is open, not complete: the option applies to every declaration that the formatter leaves over several lines, whatever the reason.

Inputs it needs if B or C is chosen (for the full draft, not for the question): the affected requirement is FMT-BREAK-024 (first sentence and its "judged on the lines this phase gives it" paragraph); FMT-BREAK-025 stays as "every other list"; FMT-BREAK-056's last example and FMT-BREAK-024's examples stay valid. RH5408 is unchanged under every option (RH5408-002 keeps not reporting a wrapped signature); under B, the formatter then collapses a multi-line list behind a wrapped property signature that RH5408 does not report, which is a rule gap per P11 and a follow-up candidate, not part of this run.

## Internal choices

- The issue's two questions (the property behind a comment, and the indexer/property declarations that stay over several lines) are asked as one question, because both are the same decision — where an auto-accessor list goes behind a declaration that stays wrapped — and splitting them would let the answers disagree. Alternative: two separate questions, as in the issue.
- The issue's property case without a comment (`public int⏎P { get; set; }`) is not asked: FMT-BREAK-056 already joins it and FMT-BREAK-024 then puts the list on the line, as the issue's last comment notes; today's output confirms it (`public int Q { get; set; }` in `/tmp/sa1830/probe/a.cs`).

## Follow-up candidates

_None yet_ (the RH5408 gap above is a candidate only if B is chosen).
