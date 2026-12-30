# Lead state

- Issue: thoenissen/Reihitsu#2484 (`agent-filed`; its goals are proposals). Both comments on it are agent text.
- Slug: `rh2009-syntax-only`; branch `claude/magical-cannon-vq4ghu`; draft PR thoenissen/Reihitsu#2550; base `b670827`.
- Lane: behavior-change. Reason: the issue asks to change what RH2009 counts, and names two output questions. Runs every role; skips none.
- Predecessor: PR #2481 is merged, so the Playground code the issue names is on `main`.

## Intake check

Run with `scripts/apply-fix.sh --diagnostics-only RH2009`, limit 1; every method nests a `while` in an `if` (3) and holds the case, so 4 means +1.

- The goal does not hold on `main`: the count uses the semantic model. `a & b` on `bool` +1; `(x & y) != 0` on an enum 0; `a && b & c` +2; `a && (b | c) && a` +3.
- Recursion counts today: `M(…)`, `this.M(…)`, `C.M(…)` binding to the member, `Left.M(…)`, `Left?.M(…)`, `M<T>(…)`. It does not: a method of the same name on another type, `base.M(…)`, another overload (same or other number of arguments), a local function or a delegate parameter of the same name, and a call by the simple name in an explicit interface implementation.
- **The goal contradicts an accepted change doc**, `sdd/changes/2026-11/method-complexity-rule.md`, *What scores, and how*: the maintainer decided that `&`, `|`, `^` on `bool` and `bool?` count (superseding an earlier answer that they score nothing), and that a call on any receiver that binds to the member is recursion. That is escalation 4.

## Maintainer answers

None yet. Asked: escalation 4 (question 1) together with the counting questions 2 to 4, which only matter when the run goes on.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | Ask the counting questions together with escalation 4, or after it through the spec author? | Together | The issue names both questions, and the outputs on `main` are known from the intake check, so the maintainer is stopped once | Only the time of asking changes | – |

## Follow-up candidates

None.

## Next step

Wait for the answers. On 1A: spec author, with the answers; the Playground's `[GeneratedCode]` handling without the type download is open for it (PLAY-021, PLAY-023). On 1B: close the draft PR and end the run.
