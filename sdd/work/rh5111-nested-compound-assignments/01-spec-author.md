Role: spec author
Commit: 06ec47f6
Verdict: shape question

No change doc, spec, resource text, or rule page is written yet; the answers below decide their shape (`roles/spec-author.md`, *Before the full draft*).

How the outputs were established, for both issues: every *Input* was compiled with `scripts/compile-fixture.sh`; *Before* is `scripts/apply-fix.sh [--diagnostics-only] RH5111` (LF and CRLF, same result) and `scripts/format.sh` (a second pass changes nothing). An *After* that is reported cannot be run before the change is built. Its fixed code is what `scripts/format.sh` writes for the assignment today, and what the RH5111 fix writes today for the same code where it is already reported (`y = x⏎= 4;`, and each compound input with `=` in place of the compound operator, which gives the same layout, with the columns of a value's later lines following the operator's length).

## thoenissen/Reihitsu#1155

### Changed requirements

_None yet._ Affected once answered: RH5111-001, RH5111-002; FMT-BREAK-016's rationale, which states what RH5111 reports. RH5111-003, RH5111-004, and RH5111-005 already state span, fix, and comment handling in terms that fit a nested assignment.

### Examples for the tests

_None yet._

### Examples checked

_None yet; see the fixtures under the question._

### Output questions

**State of the recorded answer.** thoenissen/Reihitsu#1120, comment 6271881707, states for its Q2 that a nested assignment is an assignment, that RH5111 reports both inputs of thoenissen/Reihitsu#1155, and that its fix joins them. The comment was posted through the Claude app and carries the agent footer (`performed_via_github_app: claude`); `sdd/policy.md`, *Issue intake*, calls such a comment agent text, never a maintainer clarification. No change doc's `Decisions` section records the answer; `sdd/README.md` holds the principle P11 it applies. The question is therefore asked here for confirmation, together with #1649's, whose answer needs the same boundary.

**1 · RH5111 · Assignments must have proper line breaks — a simple assignment that is the whole value of a declaration's `=`**

Input:
```csharp
class C
{
    static int s;
    static int F = s
        = 1;
    int P { get; } = s =
        2;

    void M()
    {
        int x;
        var b = x =
            4;
        var c = x
            = 5;
        for (var i = x
                 = 0; i < 1; i++)
        {
        }
    }
}
```

Before (`main`): nothing is reported. Formatting the document joins every one of them.

After, A (recommended): each inner assignment is reported —
```csharp
class C
{
    static int s;
    static int F = {|RH5111:s
        = 1|};
    int P { get; } = {|RH5111:s =
        2|};

    void M()
    {
        int x;
        var b = {|RH5111:x =
            4|};
        var c = {|RH5111:x
            = 5|};
        for (var i = {|RH5111:x
                 = 0|}; i < 1; i++)
        {
        }
    }
}
```
— and the fix gives
```csharp
class C
{
    static int s;
    static int F = s = 1;
    int P { get; } = s = 2;

    void M()
    {
        int x;
        var b = x = 4;
        var c = x = 5;
        for (var i = x = 0; i < 1; i++)
        {
        }
    }
}
```

After, B: unchanged from today; not reported.

The neighbours on each side of the boundary, the same under both options: `var d = x = 6;` on one line is not reported. A wrapped assignment nested anywhere else is already reported and fixed today:
```csharp
y = {|RH5111:x
    = 4|};
var p = ({|RH5111:x
    = 5|});
N({|RH5111:x =
    6|});
```
The list is complete: the value of the `=` of a variable declarator (local, field, or `for` initializer) or of a property is the one place where a wrapped simple assignment is not reported.

Why A: `y = x⏎= 4;` is already reported, so the same nested assignment should not be skipped because a declaration stands in front of it.

Touches RH5111-001, RH5111-002, FMT-BREAK-016.

### Internal choices

- RH5111-001 names only an assignment that forms an expression statement or an object-initializer member, while the analyzer already reports one nested in another assignment, parentheses, an argument, a lambda body, a `return`, a `for` incrementor, a `with` initializer, and a deconstruction (all checked). Recommendation: the requirement names the construct — every assignment expression, wherever it stands — instead of a list of positions; the alternative, a longer list, misses members. What this writes down beyond question 1 is today's behavior, a clarification.
- Where both the outer and the inner assignment are wrapped (`var c⏎= x⏎= 4;`), each gets its own diagnostic, as RH5111-003 states and as `y⏎= x⏎= 4;` does today; the outer one's fix joins both in one application (checked for both shapes). The alternative, one diagnostic for the pair, would change today's reports.

### Follow-up candidates

- **An attribute's named argument.** `[AttributeUsage(AttributeTargets.All, Inherited⏎= false, AllowMultiple =⏎true)]` is not reported by RH5111; formatting the document joins both gaps (checked, LF and CRLF). It is a different construct from an assignment (P11: a new-rule candidate) and belongs to the same finding as `squad/deferred/anonymous-member-and-let-equals-on-own-line.md`. Damages no user code; no corpus hit (`src/`, `thoenissen/Scruffy` at `6ec38e3`).

## thoenissen/Reihitsu#1649

### Changed requirements

_None yet._ Affected once answered: under A, RH5111's non-goal *Compound assignments*, its summary sentence, RH5111-001 through RH5111-006 where they say `=`, FMT-BREAK-016's rationale, SHARED-DIAG-010 where it names RH5111's `=`, and the rule page; under B, only the non-goal stays and nothing changes.

### Examples for the tests

_None yet._

### Examples checked

_None yet; see the fixtures under the questions._

### Output questions

**2 · RH5111 · Assignments must have proper line breaks — compound assignments**

Input:
```csharp
class C
{
    void M(int x, int? n)
    {
        x
            += 1;
        x +=
            1;
        n
            ??= 1;
        var b = x
            += 1;
    }
}
```

Before (`main`): nothing is reported. Formatting the document joins every one of them.

After, A (recommended): each compound assignment is reported —
```csharp
class C
{
    void M(int x, int? n)
    {
        {|RH5111:x
            += 1|};
        {|RH5111:x +=
            1|};
        {|RH5111:n
            ??= 1|};
        var b = {|RH5111:x
            += 1|};
    }
}
```
— and the fix gives
```csharp
class C
{
    void M(int x, int? n)
    {
        x += 1;
        x += 1;
        n ??= 1;
        var b = x += 1;
    }
}
```

After, B: unchanged from today; no compound assignment is reported, nested or not.

A covers every compound operator — `+=`, `-=`, `*=`, `/=`, `%=`, `&=`, `|=`, `^=`, `<<=`, `>>=`, `>>>=`, `??=`; the list is complete — and every place an assignment can stand: a statement, the value of a declaration or of another assignment, an argument, a lambda or member body, a `return`, a `for` incrementor, behind `?.`.

A value that spans several lines, such as an event handler, starts on the operator's line under A:
```csharp
{|RH5111:E +=
    (o, e) =>
    {
        x = 1;
    }|};
```
```csharp
E += (o, e) =>
     {
         x = 1;
     };
```

The neighbours on the other side of the boundary:

- `x += 1;` on one line, and a wrapped binary operator, `a = a⏎+ 1;`, are not reported under either option.
- A comment or a directive in a wrapped gap: under A, it is reported without a fix, as `=` is today:
  ```csharp
  {|RH5111:x // c
      += 1|};
  {|RH5111:x += // c
      1|};
  ```
  Before (`main`), and under B: not reported. Formatting the document leaves the first as written and refuses a file that holds the second.
- The `=` of an anonymous-object member, a `let` clause, and an attribute's named argument is a different construct and is not reported under either option.

Why A: the rule already reports `=` below its target, and `+=` is the same construct with another operator; the formatter already lays both out alike.

Touches the non-goal *Compound assignments* of RH5111, RH5111-001, RH5111-002, RH5111-004, RH5111-005, FMT-BREAK-016.

**3 · RH5111 · Assignments must have proper line breaks — the message, when question 2 is answered with A**

Input:
```csharp
x
    += 1;
```

Before (`main`): not reported; the message the rule gives for `=` is

```text
Assignment target and equals operator must be on the same line, and the equals operator and the start of the value must be on the same line.
```

After, A (recommended), for every report of the rule, one for `=` included:

```text
Assignment target and assignment operator must be on the same line, and the assignment operator and the start of the value must be on the same line.
```

After, B: the message stays as it is and is also given for `+=`.

Why A: `+=` is not an equals operator, and one text that fits every operator needs no second message.

### Internal choices

- The answer to question 2 decides a compound assignment in the position of question 1 (`var b = x⏎+= 1;`) as well; no separate question. The alternative, question 1's answer, would leave the case open when the two answers differ.

### Follow-up candidates

_None._

## Whole run

- Reachability of both issues' cases: the analyzer reports in the IDE and in a build, and the RH5111 fix formats the reported assignment.
- Corpus: a search of `src/` and of `thoenissen/Scruffy` at `6ec38e3` found no `=` and no compound operator that starts or ends a line.
- `scripts/test.sh --project architecture` was not run: no spec, change doc, or requirement-ID reference was edited. No `scripts/build.sh` or `scripts/test.sh` run, so the timing log has no entry.
- Not run: the *After* reports of questions 1 and 2, as stated at the top. The options' fixed code was compiled and is not reported by RH5111.
