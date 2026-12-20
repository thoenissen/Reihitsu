# Cleaner handover (after audit)

Ignored: no intended fix or verdict in the prompt.

## thoenissen/Reihitsu#2315
Corrected the class summary of `tests/Reihitsu.Tooling.Test/Unit/ApplyFixScriptDeepNestingTests.cs` (audit Finding #1): `ulimit -s` is the stack limit the process starts with, the main thread keeps it, and the runtime's threads run with the fixed stack size from the script's project settings. Nothing else changed.

verify-text-only: `TEXT-ONLY PROOF: PASS — base=a2256e1 head=worktree — 3 changed file(s) (2 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`

## thoenissen/Reihitsu#2293
No change.
