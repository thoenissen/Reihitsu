Role: spec author
Commit: 61a68f75562afb496147a91d481d2a89693f173d
Verdict: spec written

Final round, worklist item 1: decision 19, finding 6 of `26-auditor.md`, and the finding of `25-spec-checker.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

- RH5309-006 — The fix lays out the whole chain — clarified. The sentence that described where each delimiter lands is gone, because it was wrong for a positional pattern and for a list pattern. It now says that every line of the chain but the first gets the column the formatter gives it when the first token stands in its place (FMT-PIPE-017).
- RH5309-008 — The fix is withheld when the `is` would not keep its column — clarified. The layout that decides is that of the `is` expression by itself, without the code around it, so the fix is also withheld behind a query in an interpolated string (FMT-BREAK-106). `Why` no longer claims that the result is always reported again, and gives the reason for a joined chain. New example with the query.
- `Uses`: FMT-BREAK-106 added, FMT-INDENT-026 removed (no longer referenced).
- Change doc: the same corrections under *The fix changes only the chain* and *The fix is withheld when the `is` would not keep its column*; line `c`, the query in an interpolated string, in the visible output change on a tested expression in which the formatter moves the `is`.

No output changes; the code is the one audited at cc0b07e.

## Examples for the tests

- RH5309-008, new example: a query in an interpolated string is reported, and no code fix is offered. One test for the example. A verbatim string, a raw string, and a query inside a lambda behave the same.
- RH5309-006, not pinned yet: a positional and a list pattern over several lines as the first pattern of the chain on the line of the `is`, where the closing delimiter stands under its opening one, not under the `is`. Two rows, for example `t is (1,⏎2) or⏎(3, 4)` and `l is [1,⏎2] or⏎null`; the outputs are below.
- Finding 5, the cost test, is the test implementer's as decision 20 assigns it; no spec text concerns it.

```csharp
class C
{
    void M((int, int) t, int[] l)
    {
        var a = t is (
                         1,
                         2
                     )
                  or (3, 4);
        var b = l is [
                         1,
                         2
                     ]
                  or null;
    }
}
```

## Examples checked

- 72 fixtures outside the repository, all compile; `scripts/apply-fix.sh RH5309` under LF and CRLF, and `scripts/format.sh`. 61 of them cross property, list, positional, parenthesized, typed property, typed positional, `not {`, `not (`, and constant first patterns with their places: on the line of the `is`, on its own line, in a tuple, in a `for` header, and in a `case` label; the first four also on their own line in a tuple and in a `case` label, in a switch-expression arm, and inside a parenthesized pattern. In all of them the first token keeps its line and column, and the other lines follow from it as the formatter places them.
- RH5309-008: a query in a regular, verbatim, and raw interpolated string and inside a lambda there, a query outside a string, a query in a tuple, and a `switch` expression in a tuple and in a `for` header get no fix. A call in an interpolated string, and a chain in parentheses behind the query there, are fixed in one application.
- The new spec example and the changed change-doc example compile, and the reported positions are the marked ones under LF and CRLF; no fix is offered for any of them.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.

The other statements of RH5309-006, RH5309-008, and the change doc about the place of a token agree with these outputs. The rule page is unchanged: corner cases only.

## Output questions

_None._

## Internal choices

- RH5309-006 refers to FMT-PIPE-017 alone and names no delimiter. Alternative: one clause per pattern kind, which repeats the formatter's requirements.

## Follow-up candidates

_None._
