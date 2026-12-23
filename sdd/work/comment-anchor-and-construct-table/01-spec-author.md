Role: spec author
Commit: 04f3d44
Verdict: #1097: shape question (none of its own; the draft waits for #1098's answers, because both change SHARED-COMMENT-004); #1098: shape question

No spec, change doc, or documentation is written yet (`squad/roles/spec-author.md`, *Before the full draft*).

## thoenissen/Reihitsu#1097

### Changed requirements

_None yet._ The draft will change SHARED-COMMENT-004, SHARED-COMMENT-007, SHARED-COMMENT-008, SHARED-COMMENT-009, and RH5049-001, and reword FMT-UNSUP-011, which takes its list of operators from SHARED-COMMENT-007; the inputs FMT-UNSUP-011 refuses do not change.

### Examples for the tests

_None yet._

### Examples checked

Today's diagnostics, `scripts/apply-fix.sh --diagnostics-only` with RH5038, RH5048, and RH5049, on fixtures outside the repository. LF and CRLF agree. The comment stands on its own line at `/*c*/`; `Use` takes `params object[]`.

| Input | RH5038 today | Decided by the issue |
|---|---|---|
| `Use(a /*c*/ .B())` | reported | reported |
| `Use(a.B() /*c*/ .Name)` | reported | not reported |
| `Use(a?.P /*c*/ ?.Q)` | not reported | not reported |
| `Use(a.B() /*c*/ !?.C())` | reported | not reported |
| `Use(a.B() /*c*/ ?[0])` | not reported | reported |
| `Use(a?[0] /*c*/ ?.Q())` | not reported | reported (no link in front) |
| `Use(c.B().Q /*c*/ ++.ToString())` | not reported | reported |
| `Use(c.B().Q++ /*c*/ .ToString())` | reported | not reported (`.B()` is the anchor) |
| `Use(c.R /*c*/ .R)` and `Use(c.R /*c*/ !.R)` | reported | not reported |
| `Use(a.B()! /*c*/ ?.C())` | not reported | reported (inside the operator `!?.`, not in front of it) |
| `Use(a.B()! /*c*/ .C())`, `Use(a.B()? /*c*/ .C())` | reported | reported |
| `Use(o /*c*/ is Color.Red)`, `is string`, `as string` | not reported | reported |
| `Use(o /*c*/ is null)` | reported | reported |
| `Use(x /*c*/ + y)` | not reported | not reported |

RH5049 today reports `_ = o is /*c*/ Color.Red` and `_ = o as /*c*/ string`, and does not report `_ = o is /*c*/ null`, `_ = o is /*c*/ { }`, or `_ = o is not /*c*/ null`. Decided: the first four are reported; the last stays unreported, because the comment stands after `not`.

### Output questions

_None._ The issue's stated reason gives one output for each row above. The rows that change go into the change doc's `Visible output changes`.

### Internal choices

- The issue says RH5048 and the region rules do not report the same comment. That does not hold: for `Use(a /*c*/ .B())` with `.B()` on its own line, RH5038 and RH5048 both report today, and SHARED-COMMENT-003 and RH5048-001, both unchanged, require it. Recommendation: keep both reports and leave the sentence out of the spec and the change doc. Alternative: exempt the comment from one of the rules, which contradicts the issue's own example or RH5048-001.
- SHARED-COMMENT-009 states its own anchor and link operators, `->` included, instead of referring to SHARED-CHAIN-001, as the issue decides.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1098

### Changed requirements

_None yet._ The answers decide the shape of SHARED-COMMENT-004, SHARED-COMMENT-006, and FMT-BREAK-015.

### Examples for the tests

_None yet._

### Examples checked

- `scripts/apply-fix.sh --diagnostics-only RH5038` on every input of questions 1 to 3: today none is reported. LF and CRLF agree.
- `scripts/compile-fixture.sh` on the inputs of questions 1 to 4: every one compiles as a complete file.
- `scripts/format.sh` on the inputs of question 4: today's output is quoted. The outputs of option A come from a throwaway prototype in a clone outside the repository; nothing in this repository was changed for it. A second run of the prototype changed nothing, and it reformatted no file under `src/` or `tests/` other than the two files the prototype itself edits.

### Output questions

**1 · RH5038 · Comments must not be placed inside an argument list — a comment inside the braces that is not directly in front of an element**

The same answer applies to RH5035, RH5039, RH5043, RH5044, RH5046, and RH5047; the list is complete.

The issue gives two readings: a construct owns "what is inside its braces or arms", and a comment is exempt "only when it stands inside …, in front of one of its elements".

Input:

```csharp
Use(new
    {
        First = 1
        // before the closing brace
    });
Use((Func<int>)(() =>
                {
                    return 1;
                    // at the end of the lambda's block
                }));
Use((Func<int>)(() =>
                {
                    return items
                        // inside a statement of the block
                        .Length;
                }));
Use(new
    {
        First = new
            // in front of the brace of an inner construct
            {
                Second = 1
            }
    });
```

Before (`main`): not reported.

After, A (recommended): not reported. Everything between the opening and the closing brace belongs to the construct.

After, B: all four are reported. Only a comment directly in front of an element, an arm, or a statement is exempt.

In both options, a comment directly in front of `First = 1` is not reported, and a comment in front of the outermost `{` is reported.

Why A: a comment inside a lambda's block or at the end of an initializer describes the code there, not the argument list around it.

**2 · RH5038 · Comments must not be placed inside an argument list — a comment inside a query, which has no braces**

The same answer applies to the rules named in question 1.

Input:

```csharp
Use(from i in items
    // in front of a clause
    where i > 0
    select i);
Use(from i in items
    where
        // inside a clause
        i > 0
    select i);
```

Before (`main`): neither is reported.

After, A (recommended): neither is reported. The clauses behind the first `from` clause count like the arms of a `switch` expression.

After, B: only `// inside a clause` is reported.

After, C: both are reported, because a query has no braces or arms.

In every option, a comment inside the first `from` clause is reported, as today.

Why A: a query puts each clause on its own line, as a `switch` expression does with its arms, so a comment there describes the clause.

**3 · RH5038 · Comments must not be placed inside an argument list — a comment in front of the opening delimiter of the constructs the issue does not name**

The same answer applies to the rules named in question 1. The issue names the anonymous object, the initializer, the `switch` expression, and the property pattern, and ends its list with "…".

Input:

```csharp
Use((Func<int>)(() =>
    // lambda block
    {
        return 1;
    }));
Use(items is
    // list pattern
    [1]);
Use(o is
    // parenthesized pattern
    (int or long));
Use(q is Point
    // positional pattern
    (1, 2));
Use(o is string { Length: 1 }
    // behind the closing brace
    text);
```

Before (`main`): not reported.

After, A (recommended): all five are reported.

After, B: none of the five is reported; only the four constructs the issue names change.

The list is complete, with an anonymous method's block counting as a lambda block. In both options, a comment in front of the `{` of an object, collection, array, or `with` initializer is reported, because the issue names initializers.

Why A: each comment stands outside the delimiters, which is the reason the issue gives for the constructs it names.

**4 · Formatter output — a line break in front of `switch`, a one-line `{ … }`, or a construct behind an argument's name, inside an argument**

Input, which is also the output of `main` (already formatted):

```csharp
Use(o
    switch
    {
        _ => 1
    });
Use(o is string
    { Length: 1 });
Use(new[]
    { 1 });
Use(value:
    new
    {
        First = 1
    });
```

Before (`main`): unchanged.

After, A (recommended):

```csharp
Use(o switch
    {
        _ => 1
    });
Use(o is string { Length: 1 });
Use(new[] { 1 });
Use(value: new
           {
               First = 1
           });
```

After, B: unchanged, as on `main`; only the analyzer changes.

In both options, these stay as they are: a brace that the formatter puts on its own line, such as that of a multi-line initializer, pattern, or lambda block; the same line breaks outside an argument, such as `var v = o` followed by `switch` on the next line; and a line that a comment keeps apart. The same holds inside every other list whose elements the formatter joins: parameters, attribute arguments, tuples, and type arguments.

Why A: these line breaks split one argument without structuring it, as the break behind `value:` in front of a plain value does, which the formatter already joins.

### Internal choices

- The issue's goal "the same, narrowed table" cannot be met by narrowing the shared decision (`SyntaxIndentationUtilities.IsOwningConstruct`) alone. Two facts from the prototype:
  - Joining every gap in front of an opening brace gives `Use(new {` and `() => {`, which breaks the layouts other requirements give those braces. FMT-BREAK-015 already excludes a gap another requirement owns; the draft will name the gap in front of a brace that another requirement places on its own line.
  - The indentation of a line inside a list element (FMT-INDENT-013) reads the same decision. With the narrowed decision there, the content of a lambda block in an argument moved to a wrong column. With today's decision there, no output with a comment changed.

  Recommendation: the analyzer and the join share the narrowed boundary, and FMT-INDENT-013 stays unchanged. Alternative: narrow FMT-INDENT-013 too, which changes the layout of ordinary lambdas.
- One change doc covers both issues, because both change SHARED-COMMENT-004. Alternative: one per issue.

### Follow-up candidates

_None._
