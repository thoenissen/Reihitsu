Role: test implementer
Commit: ce77eff (parent; the tests are in the commit that adds this file)
Verdict: tests written

Repairs finding 1 of `12-auditor.md`. Finding 2 is production code and was left alone.

## Tests

Two rows added to `RH8203InheritdocMustBeUsedWithInheritingClassBaseConstructorTests.VerifyFunctionPointerTypesMatchWhenTheCompilerRefusesTwoConstructors`. `VerifyParameterTypes` confirms each expected value with the compiler (CS0111 or no error).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| Row `unmanaged[Cdecl, SuppressGCTransition]` / `unmanaged[SuppressGCTransition, Cdecl]`, match | RH8203-003 | `VerifyParameterTypes` | passes |
| Row `unmanaged[Cdecl, SuppressGCTransition]` / `unmanaged[SuppressGCTransition]`, no match | RH8203-003 | `VerifyParameterTypes` | passes |

The head is right, so both rows pass at once. That they can fail was shown by changing the comparison of the calling-convention types in a throwaway worktree, since removed:

| Comparison in place of `SetEquals` | Failing rows |
|---|---|
| ordered (`SequenceEqual`) | the first new row only |
| `IsSubsetOf` | the second new row only |
| `IsSupersetOf` | the existing row `unmanaged` / `unmanaged[SuppressGCTransition]` |

The class passes with 129 cases; `--project architecture` passes with 367. The architecture run came before a third, redundant row was removed; no other change followed it.

## Scenarios (bug fix)

_N/A_ — behavior change.

## Not covered, and why

- `[Cdecl]` / `[Cdecl, SuppressGCTransition]`, which the finding calls not pinned: a lone `Cdecl` is a calling convention of its own and not a listed type, so `CallingConvention` alone separates the two and the pair would not test the set. The second new row does.
- `[SuppressGCTransition]` / `[Cdecl, SuppressGCTransition]`, the other direction of the second row: the existing row in the table above already pins it.
- The same convention written twice: not tested; no caller is known to write it.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8203InheritdocMustBeUsedWithInheritingClassBaseConstructorTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
