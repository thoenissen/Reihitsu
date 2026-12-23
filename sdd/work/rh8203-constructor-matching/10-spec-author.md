Role: spec author
Commit: 9e7739b ("after"); `origin/main` at dedcf31 ("before")
Verdict: change doc written

Repairs finding 1 of `09-spec-checker.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

_None._ RH8203-003 already states both directions. In the change doc, the `__arglist` item under `Visible output changes` is now headed by its cause, "only one of the two constructors takes an `__arglist`", keeps its example, and gains the reverse direction with its output before and after. One sentence adds the class without a base list and an `__arglist` next to other parameters.

## Examples for the tests

_None new._

## Examples checked

Every input ran through `scripts/compile-fixture.sh` (all compile) and `scripts/apply-fix.sh --diagnostics-only RH8203`, once in a worktree of `origin/main` (removed) and once at HEAD, under LF and CRLF with the same result:

| Input | `origin/main` | HEAD |
|---|---|---|
| `D()` over `B(int)` and `B(__arglist)` (existing example) | not reported | reported on `<inheritdoc/>` |
| `D(__arglist)` over `B()` (new example) | not reported | reported on `<inheritdoc/>` |
| `D(__arglist)` in a class without a base list | not reported | reported on `<inheritdoc/>` |
| `D(int)` over `B(int, __arglist)` | not reported | reported on `<inheritdoc/>` |
| `D(long, __arglist)` over `B(long)` | not reported | reported on `<inheritdoc/>` |

The "before" that the spec checker derived is confirmed. `scripts/test.sh --project architecture`: 367 passed, 0 failed.

## Output questions

_None._ Row 4 of `Decisions taken` decides both directions.

## Internal choices

- One item with both directions, since they share the cause. Alternative: a second item for the reverse.

## Follow-up candidates

_None._
