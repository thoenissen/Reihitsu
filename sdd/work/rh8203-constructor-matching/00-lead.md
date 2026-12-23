# Lead — rh8203-constructor-matching

| | |
|---|---|
| Issues | thoenissen/Reihitsu#1294 (`agent-filed`) |
| Branch / PR | `claude/issue-1294-rh8203-constructor-matching` / thoenissen/Reihitsu#2461 (draft) |
| Lane | behavior-change |

## Intake check

`scripts/apply-fix.sh --diagnostics-only RH8203` on `main` (dedcf3135), LF and CRLF: no diagnostic for a derived constructor `D(int)` with `<inheritdoc/>` when the base constructor is `private B(ref int)`, `private B(int)`, or `protected B(ref int)`; also none for `D(string?)` over `protected B(string)`. The goal does not hold yet; the run goes on.

## Lane

Behavior change, not the issue's proposed bug lane: RH8203-001 excludes from its coverage a base type with a `private` constructor and constructors that differ only in `ref`/`in`/`out`/`params` or nullable annotations. Covering them changes the requirement and adds diagnostics, which needs a change doc (`sdd/README.md`, *When a change doc is required*). All roles run; none is skipped.

## Maintainer answers

- Before the run (thoenissen/Reihitsu#1200, Q2, round 7b of thoenissen/Reihitsu#912, 2026-10-20): option A — constructors are matched the way the compiler resolves them: ref kind and accessibility count, nullability is ignored.

- 1A (question 1 of `01-spec-author.md`): `in` and `ref readonly` match each other in both directions; not reported. Every other pair of reference kinds stays different.
- 2A (question 2): parameter types that differ only in tuple element names or in `dynamic` against `object` match; not reported. The option was asked as a rule: two parameter types are the same when the compiler refuses two constructors in one class that differ only in them.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | The issue proposes the bug lane | behavior-change | The spec excludes the case, so no requirement is violated today | Process only | this one |
| 2 | Roles | The wrappers under `.claude/agents/` are not registered as agent types, because the repository was attached after the session started | Spawn each role as `general-purpose` with the model and effort its wrapper sets, and have it read the wrapper and its role file | Keeps role separation and tiers; only the tool allow-list is stated instead of enforced | Process only | this one |
| 3 | Spec | `D()` over a base type whose only parameterless constructor is static (`02-spec-author.md`, change 4) | Reported | Follows the answer to thoenissen/Reihitsu#1200, Q2: the compiler never resolves a static constructor | Answered pattern; listed in the PR | 638a3e7 |
| 4 | Spec | `D()` against `B(__arglist)`, and the reverse (change 5) | Reported | Same answer: the compiler treats them as different signatures | Answered pattern; listed in the PR | 638a3e7 |
| 5 | Spec | Function-pointer types that differ only in `ref` against `in` (change 6) | Not reported | Follows 2A: the compiler refuses two constructors in one class that differ only in them | Answered pattern; listed in the PR | 638a3e7 |
| 6 | Skeptic | `nint` against `IntPtr` where they are two types, e.g. netstandard2.0 (`03-skeptic.md`, finding 1) | Not reported | Follows 2A | Answered pattern; listed in the PR | 827113d |
| 7 | Skeptic | A `private protected` base constructor of another assembly (finding 2) | Reported | Follows the answer to thoenissen/Reihitsu#1200, Q2: accessibility counts | Answered pattern; listed in the PR | 827113d |
| 8 | Skeptic | Every other pair of reference kinds inside a function pointer that the compiler refuses to tell apart, returns included (finding 3); extends row 5 | Not reported | Follows 2A | Answered pattern; listed in the PR | 827113d |
| 9 | Skeptic | The wording recommendations of `03-skeptic.md` for the change doc and RH8203-003 | Accepted; the change doc is accepted with them | They state the lists by cause and close gaps in the wording | Wording only, no output changes | 827113d |
| 10 | Skeptic | The issue's example does not compile (CS1729) | The regression test adds an accessible base constructor | The premise holds with it | Test input only | 8ee2ba6 |
| 11 | Implementer | Architecture finding: `ConstructorSignatureUtilities` restates when the compiler treats two parameter types as one signature | Keep it; no refusal and no other structure | 2A demands that outcome, no public API found returns it (identity conversion misses function pointers), only an analyzer runs the code, so `sdd/policy.md`, *Special cases do not grow the source*, does not cover it, and the tests check their values against CS0111 | Outputs are those of the accepted spec | 49c0cfb |
| 12 | Implementer | A new internal type of 127 lines | In scope; not escalation 9 | It implements the issue's own change, in analyzer-only code | Internal structure | 49c0cfb |
| 13 | Implementer | The `Code owners` row of `RH8203.md` does not name the new type | The spec author adds it | RH8203-003 specifies the type's behavior (`sdd/README.md`, *Code owners*) | Spec header only | 7ac4c4c, f468ef8 |
| 14 | Repair round 1 | The spec checker's only finding: the change doc omits `D(__arglist)` over `B()` or `object()` | Routed to the spec author; no cleaner run, since no C# file changes; the re-check and the auditor run side by side | Text only; a further text finding needs no second audit | Output already decided by row 4 | 57e1138 |
| 15 | Repair round 2 | The auditor's two findings (`12-auditor.md`, audited SHA 649ab74): a missing test row for the order of unmanaged calling conventions, and a summary that does not name `__arglist` | Finding 1 to the test implementer, finding 2 to the cleaner, which runs after it | Both within RH8203-003; the production code is right | No output changes | `13-test-implementer.md`, `14-cleaner.md` |
| 16 | Auditor | Hint: `int[*]` in a base constructor from hand-written IL matches `int[]` | Dropped, no follow-up | No known caller reaches it (`sdd/policy.md`, *Supported inputs*) | Output no caller reaches | none |

## Follow-up candidates

None yet.

## Next step

Repair round 2, worklist in row 15. Running: the test implementer (13). Then: the cleaner (14), the spec checker (15) next to the auditor on the repair only (16), the validator (17), publishing.
