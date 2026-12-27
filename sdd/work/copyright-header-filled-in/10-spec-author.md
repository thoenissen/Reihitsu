Role: spec author
Commit: f6fcc87b
Verdict: change doc written

Repair round 1, amendment for batch 4. One further visible output is undecided (below); the texts are written on the recommendation, for the lead to decide. The change doc stays `Accepted`. The requirement IDs are those of `09-spec-author.md`; its list of test tags still holds.

## Changed requirements

- RH8402-010 — A placeholder inside a setting's value is filled in too — changed (only a placeholder that is written out is filled in; a name holds no brace; two new examples)
- RH0001-006 — The `copyright` section describes a comment header — clarified (one example sentence for `// {{a}}`)

RH8402-002 needs no change. The change doc gained changes 6 and 7, two decisions, and two alternatives; `What` and `Why` name the rule.

## Examples for the tests

- RH8402-010: the examples "braces around a placeholder" and "a brace in the name of a setting", in both orders of the settings, and the rows of changes 6 and 7.
- RH0001-006: `"// {{a}}"` with `"a": "b"` and `"b": "X\nY"`, in both orders.

For the implementer: `{fileName}` must not be filled in on the finished text, or `// {{a}}` with `"a": "fileName"` still gives `// C.cs`. Names such as `my key` are filled in today and stay so; the pattern `GetPlaceholders` uses does not match them.

## Examples checked

`scripts/apply-fix.sh RH8402` and `--diagnostics-only RH0001` with `--config`, on `namespace N;`, LF and CRLF, on the branch, which still fills in in the order of the settings:

- Changes 6 and 7, column "Before": every header is the one the fix wrote, except the third row of change 6. RH0001 reports that one on the branch; on `main`, which lacks the new check, `// X` and `Y` is derived from the unchanged filling-in, not run.
- "After": `// {b}`, `// {Y}`, and `// {a1}` are today's output in one order of the settings, and `// X` for `my key` is today's output. `// {fileName}`, `// {c}`, and `// {{my key}}` are not built yet.
- `scripts/compile-fixture.sh` on `// {b}`, `// {fileName}`, `// {a1}`, `// {Y}` in front of a namespace: 4 compile. The other headers, also single `//` lines, were not compiled.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` names only RH8402-009 and RH8402-010, which have no test yet.
- `scripts/lane-check.sh behavior-change --head worktree`: `LANE CHECK: confirmed`.

## Output questions

**1 · RH8402 · Files must start with configured copyright header — a setting whose name holds a brace**

Input: `C.cs` with this code, and the `copyright` section of each row.

```csharp
namespace N;
```

The header RH8402 expects and its fix writes:

| `copyright` section | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `{ "copyrightText": "// {{a}}", "a": "Y", "{a}": "X" }` | `// {Y}` | `// {Y}` | `// X` |
| `{ "copyrightText": "// {{a}}", "{a}": "X", "a": "Y" }` | `// X` | `// {Y}` | `// X` |
| `{ "copyrightText": "// {{my key}}", "{my key}": "X" }` | `// X` | `// {{my key}}` | `// X` |
| `{ "copyrightText": "// {my key}", "my key": "X" }` | `// X` | `// X` | `// X` |

The rows are examples; A holds for every name with a brace, B prefers the longer name.

Why A: `{{a}}` then always means the placeholder `{a}` between two braces, as batch 4 reads it, and no rule of precedence is needed.

Both placeholders are written out, so batch 4 does not decide it, and batch 3 only demands that the order does not matter. The third row is a loss: that configuration works today, and batch 3's "a placeholder that has a setting is always filled in" can be read against it. Requirement ID: RH8402-010. If the lead decides otherwise, the last sentence of its second paragraph, its example "a brace in the name of a setting", change 7, and the decision "The name of a placeholder holds no brace" change.

## Internal choices

- The rule stands in RH8402-010, not in a requirement of its own, because it says which text the filling-in inside values reaches.
- The rows of change 6 the maintainer was not shown (the third and the last two) follow from the rule of batch 4.
- The rule page of RH8402 is unchanged: both cases are corner cases.

## Follow-up candidates

- RH0001 reports a placeholder without a setting only when its name is an identifier: `"// {my key}"` without a setting `my key` is not reported (run), while RH0001-006 demands a setting for every placeholder `{name}`. Existing behavior, not touched by the run. It damages no user code; no corpus hit.
