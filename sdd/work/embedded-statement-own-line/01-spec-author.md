Role: spec author
Commit: c85c5ab
Verdict: shape question

No spec, change doc, rule page, or resource text is written yet: the answers below decide how many rules there are and what each one covers. All *Before* outputs were run on the commit above. The *After* outputs come from no existing code unless *Examples checked* says otherwise.

Where the issue text is stale: it calls the layout with an unbraced `while` body the one whole-document formatting writes. Since thoenissen/Reihitsu#2412 formatting puts braces around that body (question 2).

## Changed requirements

_None yet._ Planned on the recommended answers:

- a new spec for RH5120 (questions 1 to 3) and one for RH5121 (question 5);
- RH5403-001 changed (question 4), and with it the `else if` and `while (b) if (a)` passages in RH5403-003 that an empty block or the new rules make stale;
- the non-goals of RH5402 and RH5403 that say who owns the empty block and the code behind a closing brace;
- the sentence in the `Why:` of FMT-BREAK-073 that no analyzer rule reports an embedded statement on its owner's line.

Numbers needed on the recommended answers: **two rule IDs** (RH5120 and RH5121 are the next free ones on `main`, used here as placeholders), **no** FMT-* number, **no** SHARED-* number. Answer 5B needs up to two more rule IDs, one for `catch` and `finally` and one for the `while` of a `do`; answer 5C needs one fewer.

## Examples for the tests

_None yet._

## Examples checked

Fixtures stood outside the repository, each snippet wrapped in `class C { void M(bool a, bool b, int c, int[] xs) { … } }`.

- Every *Input* and *After* except those listed next — `scripts/compile-fixture.sh`: compiles.
- Not compiled as written: the `fixed` body, which needs `/unsafe`, is parsed and formatted only (`CS9401` on the fixture's `unsafe` modifier).
- Every *Before* — `scripts/apply-fix.sh --diagnostics-only` for RH5002, RH5003, RH5036, RH5103, RH5204, RH5402, RH5403, RH5405, RH5406, RH5407, RH5417, and `scripts/apply-fix.sh` for RH3102, RH5402, and RH5403; LF and CRLF agree.
- Question 2, braces in B — `scripts/format.sh`, twice: stable, and exactly the output shown.
- Question 2, A — RH5204 reports nothing on it, nor on the moved bodies of `while`, `for`, `foreach`, `lock`, `do`, and nested `using`. Running the RH5403 fix on `while (a)` ⏎ `if (c > 0) { c--; }` gives the issue's expected layout.
- Question 4, the layout of the RH5403 fix — the same input with `c++;` in the first block shows it on today's code: `if`, both blocks, and the `else if` each get their lines.
- Question 5, B — `scripts/format.sh` puts `catch`, `finally`, and the `while` of a `do` on lines of their own.
- Corpus — a line-based `rg` over `src/` and `thoenissen/Scruffy` found none of the shapes of questions 1, 3, 4, and 5.

## Output questions

Questions 1 to 3 are about the new rule the maintainer already decided on. The proposed titles are `RH5120 · Embedded statements must start on their own line` and `RH5121 · An else must start on its own line`; both are open to change. Every new diagnostic is a warning and on by default, like the other layout rules.

**1 · RH5120 (new) · Embedded statements must start on their own line — which bodies are reported**

Input:
```csharp
while (a) c--;
for (;;) c--;
foreach (var x in xs) c += x;
lock (this) c--;
using (var s = new MemoryStream()) using (var t = new MemoryStream()) c--;
fixed (int* p = xs) c--;
do c--; while (a);
if (a) c++; else c--;
while (a)
    c--;
```

Before (`main`): only `c++;` and `c--;` of the `if`/`else` line are reported, by RH5405 (*Braces must not be omitted*).

After, A (recommended) — the bodies of these seven statements, a complete list; `if` and `else` stay with RH5405; the marked span is the whole statement:
```csharp
while (a) {|RH5120:c--;|}
for (;;) {|RH5120:c--;|}
foreach (var x in xs) {|RH5120:c += x;|}
lock (this) {|RH5120:c--;|}
using (var s = new MemoryStream()) {|RH5120:using (var t = new MemoryStream()) {|RH5120:c--;|}|}
fixed (int* p = xs) {|RH5120:c--;|}
do {|RH5120:c--;|} while (a);
if (a) {|RH5405:c++;|} else {|RH5405:c--;|}
while (a)
    c--;
```

After, B — as A, and the bodies of `if` and `else` are reported by both rules; an `else if` is not such a body:
```csharp
if (a) {|RH5405:{|RH5120:c++;|}|} else {|RH5405:{|RH5120:c--;|}|}
```

Why A: RH5405 already reports the `if` and `else` bodies, and its fix gives them a line of their own inside braces, so a second warning on the same code adds nothing.

**2 · RH5120 (new) · Embedded statements must start on their own line — what the fix writes**

Input:
```csharp
while (a) if (c > 0) { c--; }
do c--; while (a);
```

Before (`main`): no fix moves either body. Formatting the document writes the result shown under B.

After, A (recommended) — the statement moves one level deeper and keeps its own code; no braces are added; the `while` of a `do` gets its own line:
```csharp
while (a)
    if (c > 0) { c--; }
do
    c--;
while (a);
```
RH5403 still reports `{ c--; }`, and its fix then gives the layout the issue asks for:
```csharp
while (a)
    if (c > 0)
    {
        c--;
    }
```

After, B — the fix writes what formatting the document writes, braces included (the blank line between the two statements is left out, since a fix adds none):
```csharp
while (a)
{
    if (c > 0)
    {
        c--;
    }
}
do
{
    c--;
}
while (a);
```

Why A: it is the fix described when the rule was decided, and it changes only what the warning is about; formatting the document adds the braces afterwards.

**3 · RH5120 (new) · Embedded statements must start on their own line — a loop whose body is only `;`**

Input:
```csharp
while (c++ < 5) ;
while (c++ < 5);
```

Before (`main`): both `;` are reported by RH3102 (*Code must not contain empty statements*), which offers no fix here. Formatting the document writes `{`, `;`, `}` on three lines.

After, A (recommended): unchanged; the new rule does not report a body that is only `;`.

After, B: both `;` are also reported by the new rule, whose fix gives, for each:
```csharp
while (c++ < 5)
    ;
```

Why A: the `;` is already reported and is to be replaced, so moving it to its own line helps nobody.

**4 · RH5403 · Statement must not be on a single line — an empty block on one line (item 2 of the issue)**

Input:
```csharp
while (a) { }
if (a) { } else { }
if (a)
{ }
while (a) { /* wait */ }
if (a)
{
}
try { } finally { }
```

Before (`main`): nothing is reported on these blocks. RH5403 reports only blocks that hold a statement, on whichever line they stand.

After, A (recommended) — RH5403 also reports an empty block; the bodies it covers stay the same (`if`, `else`, `while`, `do`, `for`, `foreach`, `using`, `lock`, `fixed`), so `try` and `finally` stay unreported:
```csharp
while (a) {|RH5403:{|} }
if (a) {|RH5403:{|} } else {|RH5403:{|} }
if (a)
{|RH5403:{|} }
while (a) {|RH5403:{|} /* wait */ }
if (a)
{
}
try { } finally { }
```
The fix, for the first two lines; none is offered for the block with the comment, as today for `{ /* wait */ c--; }`:
```csharp
while (a)
{
}
if (a)
{
}
else
{
}
```

After, B — as A, but only a block on the line of its header is reported, so this one is not:
```csharp
if (a)
{ }
```

After, C — a new rule reports what A reports, and RH5403 stays as it is. The marks and the fix are those of A under another ID.

Why A: it is the same block on the same line that RH5403 already reports as soon as it holds a statement, and the matching rule for method bodies, RH5417, already reports `void L() { }`.

**5 · RH5121 (new) · An else must start on its own line — `else` behind a closing brace (item 3 of the issue)**

Input:
```csharp
if (a)
{
    c++;
} else if (b)
{
    c--;
} else {
    c = 0;
}
try
{
    c++;
} catch (IOException)
{
    c--;
} finally
{
    c = 0;
}
do
{
    c++;
} while (a);
if (a) c++; else c--;
```

Before (`main`): no `else`, `catch`, `finally`, or `while` is reported. RH5402 reports the `{` behind the last `else`, and its fix writes `} else` with the `{` below it. RH5405 reports the two bodies of the last line.

After, A (recommended) — a new rule reports an `else`, with or without an `if` behind it, that stands on the line of the closing brace in front of it. `catch`, `finally`, and the `while` of a `do` stay unreported, and so does the `else` of the last line, which follows a body without braces:
```csharp
if (a)
{
    c++;
} {|RH5121:else|} if (b)
{
    c--;
} {|RH5121:else|} {
    c = 0;
}
```
The fix moves only the `else`; the `{` behind the last one keeps its RH5402 warning:
```csharp
if (a)
{
    c++;
}
else if (b)
{
    c--;
}
else {
    c = 0;
}
```

After, B — as A, and `catch`, `finally`, and the `while` of a `do` are reported behind a closing brace too, by specialized rules of their own; with `else`, that list is complete:
```csharp
try
{
    c++;
} {|RH5122:catch|} (IOException)
{
    c--;
} {|RH5122:finally|}
{
    c = 0;
}
do
{
    c++;
} {|RH5123:while|} (a);
```

After, C — no new rule; `} else` stays unreported. With 4A, the RH5403 fix still puts the issue's `else if` on its own line, because the block in front of it is on one line; the `else` above stays where it is.

Why A: it is what the issue asks for, and `catch`, `finally`, and `while` can follow in rules of their own if they are wanted.

### Together, on the issue's input

With 1A, 2A, 3A, 4A, and 5A:

```csharp
while (b) {|RH5120:if (x) {|RH5403:{|} } {|RH5121:else|} if (y) {|RH5403:{|} M(b, y, x); }|}
```

The fixes of the three rules, applied one after the other, are to end in the layout the issue expects, in any order:

```csharp
while (b)
    if (x)
    {
    }
    else if (y)
    {
        M(b, y, x);
    }
```

### Requirement IDs the questions touch

- 1: FMT-BREAK-073, RH5405-001, SHARED-BRACE-001, SHARED-DIAG-010 (B would also report the `if` and `else` bodies that formatting leaves as written).
- 2: FMT-BREAK-073, FMT-BREAK-074, FMT-STRUCT-001, SHARED-FIX-006, SHARED-FIX-007 (A needs an exception stated there, since formatting the result adds braces).
- 3: RH3102-001, RH3102-004, FMT-BREAK-073.
- 4: RH5403-001, SHARED-BLOCK-001, SHARED-FIX-017.
- 5: RH5402-001, RH5403-003, FMT-BREAK-002.

## Internal choices

None of these is written into a spec yet.

- Item 2 widens RH5403 instead of getting a rule of its own, unless 4C is chosen: the empty block is a form of the construct RH5403 names (P11). Item 3 is a different construct and gets a rule.
- A comment between the header and the body, as in `while (a) /* w */ c--;`: the body is reported and no fix is offered, by SHARED-FIX-017 as it stands. RH5036 reports the comment today.
- A body inside a non-verbatim interpolation before C# 11 is not reported by the new rules, by SHARED-DIAG-011 as it stands.
- A label in front of the owner changes nothing about what is reported: `L: while (a) c--;` reports `c--;`. A statement behind a label is no body and is not reported.

## Follow-up candidates

- With answer 5A: `catch`, `finally`, and the `while` of a `do` behind a closing brace as new rules, in the form of 5B. It damages no code; no corpus hit.
