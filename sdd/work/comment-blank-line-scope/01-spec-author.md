Role: spec author
Commit: dc8da83313957d2e6b75375b9d2d8df73469ff87
Verdict: shape question

No change doc and no spec diff exist yet: the answers below decide the shape of FMT-BLANK-011, RH5020-001/-002, and RH8303-001/-002. Every *Before* is real output of `scripts/format.sh` and `scripts/apply-fix.sh --diagnostics-only` at the commit above. Every *After* is that output with only the named blank lines taken out; nothing is built that produces it.

## Changed requirements

_None yet._ Expected to change: FMT-BLANK-011, RH5020-001, RH5020-002, RH8303-001, RH8303-002, the second-class example of FMT-BLANK-018 (`/** Doc */ {`), and the stale examples in the specs that show such a comment.

## Examples for the tests

_None yet._

## Examples checked

- Question inputs N1 to N5: `scripts/compile-fixture.sh` — all compile. `scripts/format.sh` — N1 to N3 change as shown, N4 unchanged, N5 refused.
- The *After* blocks: `scripts/compile-fixture.sh` — all compile.
- Neighbour sweep (same scripts, results in *Neighbours checked*): tuple, type parameter, base, attribute argument, indexer, and element access lists; array, collection, and object initializers; anonymous object; property, positional, and list pattern; attribute, constraint, `orderby`, array-size, and deconstruction lists; `catch`, `finally`, `do`-`while`, query clause, binary operator, lambda body, class and method head.

## Output questions

The two earlier maintainer decisions differ on the comma: 2026-10-19 (blank line only between statements and members, not in a declaration header or an argument list) and 2026-11-16 (a comment behind a comma keeps its blank line). Question 1 settles that. In every question, RH5020 (and RH8303 for documentation comments) reports exactly the comments that lack the blank line the chosen option writes, and its fix inserts that line; question 5 asks about the positions the formatter refuses.

### 1 · Formatter, and RH5020 · Comments should be preceded by a blank line — a comment behind a comma, or in front of the closing token of a list

Input:
```csharp
public record R(int A,
                // second
                int B);

enum E
{
    A,
    // second
    B
    // end
}

class C
{
    int[] _a = [
                   1,
                   // second
                   2,
                   // end
               ];

    int M(int a, int b)
    {
        M(a,
          // second
          b
          // end
          );

        return a switch
               {
                   1 => 2,
                   // other
                   _ => 3,
               };
    }
}
```
Before (`main`); RH5020 reports all eight comments of the input:
```csharp
public record R(int A,

                // second
                int B);

enum E
{
    A,

    // second
    B

    // end
}

class C
{
    int[] _a = [
                   1,

                   // second
                   2,

                   // end
               ];

    int M(int a, int b)
    {
        M(a,

          // second
          b

          // end
          );

        return a switch
               {
                   1 => 2,

                   // other
                   _ => 3,
               };
    }
}
```
After, A (recommended) — no blank line in a parameter, argument, attribute, attribute argument, type parameter, type argument, tuple, deconstruction, index, array-size, base, constraint, or `orderby` list. The blank line stays between enum members, elements of an initializer (`{ }`), of a collection expression or list pattern (`[ ]`), and of an anonymous object, subpatterns of a property pattern (`{ }`) or a positional pattern (`( )`, which the formatter also puts one per line), and switch-expression arms. The second list is complete: every other comma belongs to the first group. A comment in front of the closing token follows its list:
```csharp
public record R(int A,
                // second
                int B);

enum E
{
    A,

    // second
    B

    // end
}

class C
{
    int[] _a = [
                   1,

                   // second
                   2,

                   // end
               ];

    int M(int a, int b)
    {
        M(a,
          // second
          b
          // end
          );

        return a switch
               {
                   1 => 2,

                   // other
                   _ => 3,
               };
    }
}
```
After, B — the decision of 2026-11-16 for every comma: the output is *Before*, unchanged. Only question 2 changes output.

After, C — no blank line behind any comma or in front of any closing token of a list, enum members, initializers, collections, and switch arms included:
```csharp
public record R(int A,
                // second
                int B);

enum E
{
    A,
    // second
    B
    // end
}

class C
{
    int[] _a = [
                   1,
                   // second
                   2,
                   // end
               ];

    int M(int a, int b)
    {
        M(a,
          // second
          b
          // end
          );

        return a switch
               {
                   1 => 2,
                   // other
                   _ => 3,
               };
    }
}
```
Why A: a comment inside the first group of lists is in most of them what another rule already asks the user to remove, so a blank line there only splits the construct, while enum members and elements that stand on lines of their own read like members, and there the comment introduces a paragraph.

### 2 · Formatter, and RH5020 · Comments should be preceded by a blank line — a comment in the middle of one statement or declaration, without a comma

Input:
```csharp
using System;

class C
{
    int _a;
    // between members
    int _b;

    [Obsolete]
    // c1
    void M<T>(bool a, string s)
        // c2
        where T : class
    {
        if (a)
        // c3
        {
            _a++;
        }
        // c4
        else
        {
            _a--;
        }

        var x = a
                    // c5
                    ? 1
                    : 2;
        var d = s
                // c6
                .Length;
        _a = x;
        // between statements
        _b = d;
        // before the closing brace
    }
}
```
Before (`main`); RH5020 reports all nine comments of the input:
```csharp
using System;

class C
{
    int _a;

    // between members
    int _b;

    [Obsolete]

    // c1
    void M<T>(bool a, string s)

        // c2
        where T : class
    {
        if (a)

        // c3
        {
            _a++;
        }

        // c4
        else
        {
            _a--;
        }

        var x = a

                    // c5
                    ? 1
                    : 2;
        var d = s

                // c6
                .Length;
        _a = x;

        // between statements
        _b = d;

        // before the closing brace
    }
}
```
After, A (recommended) — a principle: a comment gets the blank line only when it stands between two statements, members, accessors, switch sections, using directives, or file-level attribute lists, in front of a type or namespace member, in front of the closing brace of a block or a type, or at the end of the file, and between the elements question 1 names. Anywhere else, inside one statement or one declaration, it gets none. That covers, as examples and not as a complete list, an attribute list and its declaration, a header and its `{`, `}` and `else`/`catch`/`finally`/`while`, a wrapped `?`, `.`, `&&`, or `where`, and a query clause:
```csharp
using System;

class C
{
    int _a;

    // between members
    int _b;

    [Obsolete]
    // c1
    void M<T>(bool a, string s)
        // c2
        where T : class
    {
        if (a)
        // c3
        {
            _a++;
        }
        // c4
        else
        {
            _a--;
        }

        var x = a
                    // c5
                    ? 1
                    : 2;
        var d = s
                // c6
                .Length;
        _a = x;

        // between statements
        _b = d;

        // before the closing brace
    }
}
```
After, B — only inside a declaration header, attribute lists included, as the decision of 2026-10-19 names it literally (complete list); every other position keeps today's blank line:
```csharp
using System;

class C
{
    int _a;

    // between members
    int _b;

    [Obsolete]
    // c1
    void M<T>(bool a, string s)
        // c2
        where T : class
    {
        if (a)

        // c3
        {
            _a++;
        }

        // c4
        else
        {
            _a--;
        }

        var x = a

                    // c5
                    ? 1
                    : 2;
        var d = s

                // c6
                .Length;
        _a = x;

        // between statements
        _b = d;

        // before the closing brace
    }
}
```
Why A: a blank line marks a paragraph, and the middle of one statement is not a boundary between paragraphs; option B would leave `}` and `else` torn apart.

### 3 · Formatter, and RH8303 · Element documentation header must be preceded by blank line — documentation comments in the same positions

Input:
```csharp
using System;

public record R(int A,
                /// <summary>
                /// second
                /// </summary>
                int B);

class C
{
    [Obsolete]
    /// <summary>
    /// M
    /// </summary>
    void M()
    {
    }

    int this[int a,
             /** c */
             int b] => a;
}
```
Before (`main`); RH8303 reports all three documentation comments of the input:
```csharp
using System;

public record R(int A,

                /// <summary>
                /// second
                /// </summary>
                int B);

class C
{
    [Obsolete]

    /// <summary>
    /// M
    /// </summary>
    void M()
    {
    }

    int this[int a,

             /** c */
             int b] => a;
}
```
After, A (recommended) — `///` and `/** */` follow the answers to questions 1 and 2 like `//` and `/* */`; with 1A and 2A:
```csharp
using System;

public record R(int A,
                /// <summary>
                /// second
                /// </summary>
                int B);

class C
{
    [Obsolete]
    /// <summary>
    /// M
    /// </summary>
    void M()
    {
    }

    int this[int a,
             /** c */
             int b] => a;
}
```
After, B — documentation comments keep today's blank line everywhere; the output is *Before*, and RH8303 stays unchanged.

Under both options, documentation above a member and above an enum member keeps its blank line (under 1C, option A drops it above an enum member).

Why A: one rule for every kind of comment, as the decision of 2026-11-16 already took it behind an opening parenthesis.

### 4 · Formatter — a blank line that already stands above such a comment

Input:
```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
        {
            b++;
        }

        // c
        else
        {
            M(a,

              // second
              b);
        }
    }
}
```
Before (`main`): unchanged, both blank lines stay. The formatter has written these blank lines itself until now, so existing formatted code holds them.

After, A (recommended) — unchanged: the formatter neither inserts nor removes the blank line, and several still collapse to one.

After, B — the formatter removes it in every position where questions 1 and 2 no longer insert it:
```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
        {
            b++;
        }
        // c
        else
        {
            M(a,
              // second
              b);
        }
    }
}
```
Why A: the author's blank line behind an opening parenthesis is kept by the decision of 2026-11-16, and the issue asks for the same here; the cost is that lines the old formatter wrote stay until someone deletes them.

### 5 · RH5020 · Comments should be preceded by a blank line — a comment in a position the formatter refuses

Input:
```csharp
class C
{
    int M(int a)
    {
        return
            // c
            a;
    }
}
```
Before (`main`): RH5020 reports `// c`, and its fix inserts a blank line above it. The formatter refuses the file: `unsupported syntax: a comment or directive between return, throw, await, or new and what follows it`. The same holds behind the `=` of an assignment or declaration, between the declarators of a field, behind a `;` of a `for` header, and in front of the `;` of a statement.

After, A (recommended) — not reported; RH5020 follows the principle of question 2 also where the formatter refuses the file. The formatter still refuses it with the same message.

After, B — reported as today, and the fix still inserts the blank line.

Why A: a blank line inside `return` and its value is what this change removes everywhere else, and it does not make the file supported.

## Neighbours checked

Today, every one of these gets the blank line in front of the own-line comment, and RH5020 reports it without one. A type argument list was not formatted on its own: the fixture's field was refused, RH5020 reports the comment there. File-level attribute lists and function pointer lists were not run through the formatter to a result either:

| Neighbour | Result with 1A and 2A |
|---|---|
| Behind a comma of a tuple, deconstruction, type parameter, attribute, attribute argument, indexer parameter, element access, array-size, base, constraint, or `orderby` list | no blank line |
| Behind a comma of an array, collection, or object initializer, an anonymous object, a property, positional, or list pattern | blank line stays |
| In front of `catch`, `finally`, `while` of a `do`, a query's `where`, a wrapped `&&`, `{` of a lambda body, class, method, or `foreach` | no blank line |
| Between accessors, also `get;` and `set;`; switch sections; using directives; in front of a type; end of block, type, and file | blank line stays |

- **Rules that forbid a comment there.** Run on the inputs: RH5035 parameter list, RH5038 argument, index, and attribute argument list, RH5043 base list, RH5044 attribute list, RH5046 type parameter list, RH5033 between attributes and declaration, RH5036 header and body, RH5037 continuation clause, RH5045 conditional expression. No such rule reported a comment in the deconstruction, constraint, `orderby`, array-size, or tuple-expression inputs, as far as the rules above were run there. None of RH5033 to RH5047 reported a comment in the enum, collection expression, array initializer, or switch expression inputs.
- **Real code** (`src/` and `thoenissen/Scruffy`, a line-based count, so approximate): about 470 own-line comments stand behind a comma, all with a blank line above. The ones looked at are enum members (`JoinedGap.cs`), elements of a pattern or switch arms (`PlaygroundUnknownNames.cs`), and switch arms (`DpsReportAnalyzer.cs`); option 1C would report no change there, because the author's blank lines stay under 4A, but 1C with 4B would strip them all. Eight comments stand in front of a wrapped `&&`, `||`, or `.` (`CasingUtilities.cs`, `Log.cs`), also with a blank line; 4A leaves them, 4B removes it.

## Internal choices

- A comment glued to its token (`/* two */ 2` on its own line) already gets no blank line, and RH5020 reports it. Recommended: inside a construct RH5020 stops with questions 1 and 2, as for any other comment there; at the start of a statement or member (`/* c */ M();`) it keeps reporting, as FMT-BLANK-018 states. Not a separate question: it follows the answered pattern.
- FMT-BLANK-011 is written by cause, the token behind the comment and the node that owns the gap, not as a list of keywords. Alternative: a list of exempt tokens; rejected, it misses members.
- The formatter and both analyzers decide it from one shared fact in `Reihitsu.Core`, as they already share the opening-token fact. Alternative: three private copies.
- Prompt and `00-lead.md` steered toward no answer; nothing had to be ignored.

## Follow-up candidates

_None._
