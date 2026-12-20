Role: spec author
Commit: f97a42d
Verdict: shape question

No spec diff and no change doc yet: one sibling-construct question decides the wording of the changed requirements (the cause that makes a statement a "local declaration" in RH5029-001, RH5021-001/002, and FMT-BLANK-002), so only it is written here, as *Before the full draft* in `squad/roles/spec-author.md` asks. The full draft follows on the answer.

Reads: thoenissen/Reihitsu#1095 (no comments), thoenissen/Reihitsu#1001 Q1 and its decision comment, thoenissen/Reihitsu#1087; `sdd/specs/analyzer/RH5029.md`, `sdd/specs/analyzer/RH5021.md`, FMT-BLANK-002 in `sdd/specs/formatter/blank-lines.md`, `sdd/specs/shared/statement-blank-lines.md`, RH4117-001 in `sdd/specs/analyzer/RH4117.md`. The predicate RH5029, RH5021, and the formatter share today is a statement of kind `LocalDeclarationStatement` (`BlankLineSpacingPolicy.RequiresBlankLineForStatementKind` and both analyzers' `IsRelevant`); a deconstruction is an `ExpressionStatement` holding a simple assignment, so it is an assignment for RH5021-002 today.

## Changed requirements

Not yet written. Planned on either answer: RH5029-001 (changed), RH5029-002 (changed: the first token may be `(`), RH5021-001 (changed), RH5021-002 (changed: a deconstruction declaration is no longer an assignment expression statement for it), FMT-BLANK-002 (changed); one change doc under `sdd/changes/2026-12/`.

## Examples for the tests

Not yet written.

## Examples checked

Inputs of the question below, run on the current tree (f97a42d):

- `/tmp/sa-fx/issue/Issue.cs` (the input of thoenissen/Reihitsu#1001 Q1): `scripts/compile-fixture.sh` compiles; `scripts/apply-fix.sh --diagnostics-only RH5029` reports (7,9) `var d` only; `--diagnostics-only RH5021` reports (8,9) `M`. Matches the lead's intake check.
- `/tmp/sa-fx/mixed/Mixed.cs` and `/tmp/sa-fx/boundary/Boundary.cs` (the input below): compile; RH5029 and RH5021 report nothing; `scripts/format.sh` changes nothing but the final newline. This is the *Before* below.

## Output questions

**1 · RH5029 · Local declarations should be preceded by a blank line, RH5021 · Local declarations should be followed by a blank line, and the formatter — a deconstruction that declares some variables and assigns an existing one**

The maintainer decided (thoenissen/Reihitsu#1001 Q1) that `var (b, c) = t;` and `(int e, int f) = t;` count as local declarations. Since C# 10 a deconstruction may mix both on its left side: `(var h, f) = t;` declares `h` and assigns the existing `f`. The decision's reason ("a run of declarations reads as one unit") does not say which side of the boundary this form lies on.

Input (`a`, `f` parameters; the three groups are the decided form, the mixed form, and a plain deconstructing assignment):

```csharp
class C
{
    void M(int a, int f, (int, int) t)
    {
        a++;
        (int e, int g) = t;
        M(e + g, f, t);
        a++;
        (var h, f) = t;
        M(h + f, f, t);
        a++;
        (a, f) = t;
        M(a + f, f, t);
    }
}
```

Before (`main`): not reported; the formatter leaves it unchanged.

After, A (recommended) — a deconstruction counts as a local declaration only when every element of its left side declares (a `var (…)` declaration, or a tuple whose elements are each a declaration, a discard `_`, or such a nested tuple); the mixed form stays an assignment, as today:

```csharp
        a++;
        {|RH5029:(|}int e, int g) = t;
        {|RH5021:M|}(e + g, f, t);
        a++;
        (var h, f) = t;
        M(h + f, f, t);
        a++;
        (a, f) = t;
        M(a + f, f, t);
```

formatted:

```csharp
        a++;

        (int e, int g) = t;

        M(e + g, f, t);
        a++;
        (var h, f) = t;
        M(h + f, f, t);
        a++;
        (a, f) = t;
        M(a + f, f, t);
```

After, B — a deconstruction counts as a local declaration when its left side declares at least one variable; the mixed form counts too:

```csharp
        a++;
        {|RH5029:(|}int e, int g) = t;
        {|RH5021:M|}(e + g, f, t);
        a++;
        {|RH5029:(|}var h, f) = t;
        {|RH5021:M|}(h + f, f, t);
        a++;
        (a, f) = t;
        M(a + f, f, t);
```

formatted:

```csharp
        a++;

        (int e, int g) = t;

        M(e + g, f, t);
        a++;

        (var h, f) = t;

        M(h + f, f, t);
        a++;
        (a, f) = t;
        M(a + f, f, t);
```

The three groups are the complete set of left-side shapes for this boundary: all declarations (both options: a declaration), mixed (A: an assignment; B: a declaration), no declaration (both options: an assignment, unchanged). A mixed deconstruction directly after a declaration gets no blank line under either option (A: the assignment exemption; B: a declaration after a declaration).

Why A: a statement that also writes an existing variable is an action on existing state, which the blank line separates from the declarations; the all-declaring form is exactly what the language called a deconstruction declaration before C# 10, when mixing was a compile error.

## Internal choices

- Other expression statements that declare a local — an `out var` argument (`int.TryParse(s, out var n);`) or a pattern variable (`_ = o is int n;`) — are not in scope: thoenissen/Reihitsu#1095 and #1001 Q1 name only deconstructions, today's output for them does not look wrong (the statement is a call or a test that happens to declare), and leaving them changes nothing visible. Recommendation: the full draft writes them as non-goals of RH5029 and RH5021 (they stay expression statements). Alternative: ask whether the rule is the principle "any statement that declares a local", which would add diagnostics on calls with `out var`.
- The ignored part of the prompt: none — the prompt carried no intended fix or verdict.

## Follow-up candidates

_None._
