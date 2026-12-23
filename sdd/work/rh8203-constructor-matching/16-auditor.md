Role: auditor
Commit: 14bbd113dcf03a91a70f8c94159cc839a54bbcd1
Verdict: pass

## Scope

Repair round 2, the delta against 649ab74a6d29b84d6ad2a7c49d46b8a329358c21 only. Head 14bbd113d; `origin/main` dedcf3135b256798707d15ddecea0a54cc586388, confirmed with `git ls-remote`, is the merge base. Outside `sdd/work/` the delta is one XML summary in `ConstructorSignatureUtilities.cs` and two data rows in the RH8203 test class, as `13-test-implementer.md` and `14-cleaner.md` describe. No spec or change doc changed, and the scope did not grow. The prompt carried no intended fix, suspected cause, or hoped-for verdict. The rest of `12-auditor.md` is reused, since the compiled production code is unchanged:

`TEXT-ONLY PROOF: PASS — base=a103e41 head=14bbd11 — 3 changed file(s) (2 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`

(a103e41 itself changes only the test file and a handover.)

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Row `unmanaged[Cdecl, SuppressGCTransition]` / `unmanaged[SuppressGCTransition, Cdecl]`, `true`, is added. With an ordered comparison in place of `SetEquals`, that row alone fails (128 pass) |
| 2 | closed | The summary of `HaveSameSignature` names the `__arglist`: both take or both lack one, as the `IsVararg` comparison decides |

## Findings

_N/A — no new finding._

## Guard scope

_N/A — the repair changes no predicate; the table of `12-auditor.md` stands._

## Policy ownership

_N/A — the repair changes no policy; the table of `12-auditor.md` stands._

## Assertion adequacy

Each mutation was run in a worktree outside the repository, since removed, on the whole RH8203 test class (129 cases).

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| New row, the two orders of `Cdecl` and `SuppressGCTransition`, `true` | The order of the calling-convention types does not count | `SequenceEqual`: this row alone fails | `VerifyParameterTypes`, which checks the row against CS0111 | ok |
| New row, `[Cdecl, SuppressGCTransition]` / `[SuppressGCTransition]`, `false` | A type only one side lists counts | `IsSubsetOf`: this row alone fails | same | ok |

- `[Cdecl]` / `[Cdecl, SuppressGCTransition]`, which finding 1 listed as holding and not pinned, stays without a row. The reason in `13-test-implementer.md` holds: a lone `Cdecl` is a calling convention of its own, so `CallingConvention` separates the pair before the set is compared.
- Both expected values follow RH8203-003 and answer 2A: the types match exactly when the compiler refuses the two constructors (check 10).

## Failure classes dismissed

- FC-017, FC-031 — reached and holding: findings 1 and 2 are closed, and the other summaries of the type still describe their code.
- FC-034, FC-035 — reached and holding: the new rows use the shape finding 1 names, and the helper checks each expected value with the compiler.
- FC-032 — the only compiled change is to test data; the cleaner ran the class after it.
- FC-037 — the text-only claim rests on the script's proof above.
- All others — production behavior is unchanged, so the dismissals of `12-auditor.md` stand.

## Architecture findings

_None._

## Hints

_None new._ The `int[*]` hint of `12-auditor.md` is decided in row 16 of `00-lead.md`.

## Follow-up candidates

_None._
