# net11-reference-assemblies

| | |
|---|---|
| Date | 2026-11-29 |
| Run | issue #2016 |
| Pull request | #2032 |

## Questions to the maintainer

_None._ The issue's `Lane: tests` line was overridden to tooling because `scripts/README.md` is a tooling path; nothing visible was in question.

## Cost

No stops. Three repair rounds plus one architecture-finding repair, all for low comment or directive findings: the spec checker found a stale `.NET 9` claim in `scripts/compile-fixture.sh` (round 1); the first audit found test comments and a workaround that justified themselves by .NET 9 lacking the union types and `IsClosedTypeAttribute` (round 2); the second audit found a `using` that round 2 left unused (round 3); the third audit found four more `using` directives the first commit had left unused, the same class, decided as an architecture finding and repaired by an IDE0005 build over every changed file. The most expensive spawns were the first auditor and the second.

## Usage

## Usage

Session `592c3266-c27e-5e66-b308-e31ad7fabdce`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 10 | 60 | 147 | 23.152 | 3.142 | 7.080.332 | 124.796 | 0 | 124.796 | 52.949 | 101.292 |
| implementer | 1 | a2ffe26ebf77c8ec5 | Implement net11 reference assemblies | large | medium | 1 | 19 | 38 | 12.282 | 2.535 | 688.103 | 86.214 | 86.214 | 0 | 14.448 | 41.858 |
| cleaner | 1 | a73b85c580aadb2fa | Clean net11 reference run | medium | low | 1 | 4 | 8 | 921 | 0 | 51.024 | 19.170 | 19.170 | 0 | 13.649 | 5.523 |
| spec-checker | 1 | a9b5bc00a82eb6954 | Spec check net11 run | medium | medium | 1 | 5 | 10 | 2.037 | 112 | 80.151 | 24.428 | 24.428 | 0 | 13.184 | 11.246 |
| implementer | 2 | a48400b0a2383034b | Repair round 1 implementer | large | medium | 1 | 11 | 22 | 3.233 | 66 | 255.368 | 22.815 | 22.815 | 0 | 14.290 | 15.483 |
| spec-checker | 2 | a1300be627152139a | Spec check repair round 1 | medium | medium | 1 | 5 | 10 | 1.747 | 50 | 93.728 | 23.515 | 23.515 | 0 | 13.169 | 16.286 |
| auditor | 1 | a7fcd1b5ca78a7652 | Audit net11 reference run | large | high | 1 | 32 | 64 | 28.647 | 13.966 | 2.164.105 | 101.212 | 101.212 | 0 | 13.847 | 93.220 |
| test-implementer | 1 | a52e55884dc7f4333 | Repair round 2 test implementer | large | medium | 1 | 23 | 46 | 12.159 | 1.918 | 1.162.327 | 71.755 | 71.755 | 0 | 14.450 | 57.307 |
| cleaner | 2 | a74c412b453f3f09d | Clean repair round 2 | medium | low | 1 | 6 | 12 | 1.512 | 0 | 100.969 | 22.961 | 22.961 | 0 | 13.641 | 9.322 |
| spec-checker | 3 | a98c5f6cb492f796c | Spec check repair round 2 | medium | medium | 1 | 5 | 10 | 1.810 | 45 | 84.948 | 28.565 | 28.565 | 0 | 13.169 | 15.398 |
| auditor | 2 | a91be90a33b82cbdf | Audit repair round 2 | large | high | 1 | 25 | 50 | 18.369 | 6.924 | 1.515.539 | 93.625 | 93.625 | 0 | 13.956 | 79.671 |
| cleaner | 3 | a52e3703d2cbbc638 | Clean repair round 3 | medium | low | 1 | 7 | 14 | 2.293 | 60 | 117.221 | 15.120 | 15.120 | 0 | 13.717 | 7.803 |
| spec-checker | 4 | aeba4ac18ce2fa8cf | Spec check repair round 3 | medium | medium | 1 | 5 | 10 | 1.707 | 0 | 83.327 | 26.906 | 26.906 | 0 | 13.169 | 13.739 |
| auditor | 3 | a731793b83847a26f | Audit repair round 3 | large | high | 1 | 20 | 40 | 14.162 | 4.459 | 897.299 | 60.500 | 60.500 | 0 | 13.953 | 53.044 |
| cleaner | 4 | afaea2526101c2884 | Clean unused-directive class | medium | low | 1 | 7 | 14 | 4.369 | 130 | 128.287 | 18.661 | 18.661 | 0 | 13.907 | 11.154 |
| spec-checker | 5 | aacdea80cc193adb5 | Spec check architecture repair | medium | medium | 1 | 5 | 10 | 1.777 | 86 | 89.717 | 21.869 | 21.869 | 0 | 13.191 | 14.618 |
| auditor | 4 | a23f6aa96e14eb5f7 | Audit architecture repair | large | high | 1 | 19 | 38 | 9.242 | 1.904 | 798.545 | 55.185 | 55.185 | 0 | 13.953 | 47.729 |
| validator | 1 | ac64f0d90fb99af6e | Validate final tree | small | low | 2 | 13 | 26 | 5.141 | 893 | 247.331 | 53.477 | 53.477 | 0 | 13.191 | 16.237 |
| issue-manager | 1 | a1f24682e364be97c | File follow-up issues | medium | medium | 1 | 7 | 14 | 5.161 | 366 | 196.086 | 45.897 | 45.897 | 0 | 17.107 | 28.792 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 209 | 445 | 121.246 | 34.914 | 14.561.618 | 616.102 | 491.306 | 124.796 |
| medium | 56 | 112 | 23.334 | 849 | 1.025.458 | 247.092 | 247.092 | 0 |
| small | 13 | 26 | 5.141 | 893 | 247.331 | 53.477 | 53.477 | 0 |
| **Total** | 278 | 583 | 149.721 | 36.656 | 15.834.407 | 916.671 | 791.875 | 124.796 |

## Decisions taken

Eight. The one the maintainer might want to see is decision 3/5: removing `UnionSupport` and its 62 users is a follow-up (#2037), while the four union tests and the RH7105 `IsClosedTypeAttribute` workaround were cleaned up in the run.

## Suggestions

- The unused-directive class cost two audits because neither the implementer nor the cleaner ran a check that reports it, and the test project does not enforce IDE0005. A cleaner step that builds the changed test files with IDE0005 reported (as the final repair did) would have caught all five directives in the first stage; #2039 would make it automatic.
- In the tooling lane a test-infrastructure change has no skeptic, so the reasons in comments that depend on the changed framework (here: .NET 9 lacking a type) surfaced only at the audit. The implementer's FC-031 step covers methods whose body changed, not comments elsewhere that depend on the changed fact; a line asking it to `rg` for statements of the fact it changes would have caught round 1 and round 2 earlier.
