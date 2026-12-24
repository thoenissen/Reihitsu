Role: spec checker
Commit: def49dcbe470806dcd5bce399a0172850e7f708d
Verdict: findings

Check of the simple rule (`git log --first-parent f70b560..def49dc`). No intended fix, suspected cause, or hoped-for verdict was handed to me.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | PLAY-024, "A call by the member's own name"; `PlaygroundUnknownNames.HasUnresolvedPart` (`judgment.Member?.Name`); decision 25 | An explicit implementation `int I.M(int i) { return _order.M(i); }` gets no line, because the compiler's name of the member is `I.M`. The requirement counts an invocation whose method name is that of the judged method, on any receiver, names five exceptions, and says that nothing else makes a difference, so it demands the line. Decision 25 keeps the code, but the spec and the change doc do not say it and no test pins it (read from the code and `35-implementer.md`, not run) | spec author (then test implementer) |
| 2 | 2 | PLAY-022, "A name is *unknown*"; decision 26; `PlaygroundUnknownNames.UsesUnknownName` | `var v = null; v.Len();` with no other unknown name: the compiler finds no declaration for `Len` in the code or the library, so by the definition it is unknown; the code asks for a compiler error on the name and there is none. A method with such a call and an unresolved `&` then shows no line although the definition gives one. Decision 26 cites the definition, which does not say this | spec author |
| 3 | 5 | `documentation/cognitive-complexity.md` line 5 | "It says so when your code uses a name it does not know and holds a `&`, `\|`, `^`, or a call ... except on `base`, that it cannot resolve" states a condition that PLAY-024 does not keep for three of its five exceptions: `mask & order.Flags` (operand that cannot be a `bool`), `(order.Flags & order.Mask) != 0` (compared with a number; covered only if read as "looks like enum flags"), and `Find(id - 1) + _order.Find(id)` (recursion counted already) show no line. A document must not promise more than the spec (decision 12) | spec author |

## Checked
1. Change doc: ok. PLAY-024 and PLAY-022 are amended, the doc is `Accepted`, section 5 and `Decisions` carry the fifth and sixth batch.
2. Specs match the diff: findings 1, 2. The five exceptions, "resolved", the unknown-name condition otherwise, and the removal of the second counting (PLAY-022, "MUST NOT count") match the code.
3. IDs: ok. No requirement added or retired since f70b560.
4. Code owners: ok. `PlaygroundUnknownTypes` is gone from the code, the spec header, and `sdd/specs/README.md`; `PlaygroundUnknownNames` exists and is listed in both.
5. User documentation: finding 3. No rule page is affected.
6. Open questions: ok. The question of `32` is answered (sixth batch, A) and written in; `33` to `36` raise none. Decisions 25 and 26 are lead decisions under the standing answer and are to be listed in the PR's review notes and the final report.
7. Coverage: ok. No new requirement. Quoted from `36-cleaner.md`, not repeated: architecture "368 passed, 0 failed".
8. Requirement tags: ok. Every test method of `ComplexityUnknownTypeTests` carries `PLAY-024`, and those the table of `34` lists with `PLAY-022` carry it too.
9. Nothing left behind: ok. `sdd/work/` holds only this run's directory.
