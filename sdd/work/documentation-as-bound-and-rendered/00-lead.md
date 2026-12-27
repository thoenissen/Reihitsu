# documentation-as-bound-and-rendered

| | |
|---|---|
| Issue | thoenissen/Reihitsu#1449 (`agent-filed`: goals are proposals) |
| Pull request | #2524 (draft), branch `claude/awesome-fermat-m9h5v8` |
| Lane | behavior-change: the issue asks for changed verdicts of analyzer rules, and its specs state today's reading |
| Roles | all roles of the lane; none skipped |

## Intake check

Run on `main` (d8b2b03) with `scripts/apply-fix.sh --diagnostics-only`, LF arm, one method or class per shape. Shapes of the issue not listed here were not run.

| Shape | Rule | Today on `main` | Issue's goal |
|---|---|---|---|
| `<PARAM name="value">`, `<x:param xmlns:x="urn:x" name="value">` on `M(int value)` | RH8101 | not reported | reported |
| `<TYPEPARAM name="T">` on `M<T>()` | RH8108 | not reported | reported |
| `name=" value "`, `name="va&#x200B;lue"` | RH8101 | reported | not reported |
| only `<param name="value">` on `this[int index] { get; set; }` | RH8102 | reported | not reported; SHARED-DOC-021 (accepted later than the issue) makes its position count |
| `__arglist` | RH8101 | reported | not reported |
| `<param>` / `<returns>` holding only `&#x200B;` | RH8104, RH8106 | not reported | reported |
| `<summary>` holding only `<para/>`, an XML comment, CDATA, `<c></c>`, `<?pi ?>`, `&#x200B;`, `&#x7F;` | RH8030 | not reported | reported |
| `<see cref="..."/>`, `&#x3164;` | RH8030 | not reported | not reported (holds) |
| `<remarks>`, blank line, `<summary></summary>` on a class | RH8030 | reported | reported (holds) |
| empty and non-empty summary in one comment, either order, on a class | RH8030 | not reported | not reported (suggested; holds) |
| empty summary first, text second, on `extension` | RH8031 | reported; the reverse order is not | one verdict for both orders |
| `<summary></summary>` on `void IDisposable.Dispose()` | RH8030 | not reported | reported |
| `Gets<!-- c -->value` | RH8306 | not run on a property | not reported |

The issue names recorded decisions in #1127, #1129, #1130, #1199, #1311. Those comments carry the agent footer, so they are proposals (`sdd/policy.md`, *Issue intake*), not maintainer answers. Accepted change docs under `sdd/changes/` are decided.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

Audited SHA: none. Next step: spec author.
