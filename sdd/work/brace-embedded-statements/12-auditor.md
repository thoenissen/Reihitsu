Role: auditor
Commit: 47922b6e603b562510fdd0a6cae8974276b8795b
Verdict: findings

## Scope
Full audit of `b6708279c4e2b8610fb8ce0b88c3afe1c52ae301...47922b6e603b562510fdd0a6cae8974276b8795b`. `git ls-remote origin refs/heads/main` gives the base, which is merged. The one commit on top, `5d77d44`, adds only the spec checker's handover. The prompt carried no intended fix, cause, or hoped-for verdict.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `ControlFlowBraceTransform.CanWrap`; FMT-STRUCT-003 (*A directive behind the body does not block bracing either*, *wholly inside*) | FC-044, FC-020, FC-001, FC-016 | – | PR-introduced | The guard decides by the body's end in the parsed build only. Where a branch that is not compiled holds the rest of the body, such as the `else` of an `if` that is a loop's body, the inserted `}` cuts it off, and the build that compiles the branch no longer compiles. `main` keeps that build working. Violates FMT-PIPE-003 and FMT-STRUCT-024. Input, output, and members below | Refuse the class by a cheap check on its cause (FC-044): no braces when the body ends in an `if` without `else`, or in a `try`, and disabled text stands in front of the token behind it. State it in FMT-STRUCT-003 and add tests. For the members *inside*, refuse as well or record the limit. See *Output question* |
| 2 | low | `sdd/specs/formatter/line-breaks.md`, line 18 (non-goals) | FC-031 | – | same requirement | "Whether an `if`/`else` body gets braces … — FMT-STRUCT" still names the old scope; FMT-STRUCT-001 now decides every unbraced body, and the diff changes this file elsewhere. Text only | "Whether an unbraced body gets braces" |

### Finding 1: counterexample and members

`scripts/format.sh` on this file, which compiles with and without `TRACE_SKIPPED`:

```csharp
        foreach (var item in items)
            if (item.Length > 0)
                Console.WriteLine(item);
#if TRACE_SKIPPED
            else
                Console.WriteLine("skipped");
#endif
```

gives

```csharp
        foreach (var item in items)
        {
            if (item.Length > 0)
            {
                Console.WriteLine(item);
            }
        }
#if TRACE_SKIPPED
            else
                Console.WriteLine("skipped");
#endif
```

With `TRACE_SKIPPED` defined, the `else` has no `if` (the same shape under `#if X`: CS8641, CS1003, CS1525, CS1026, CS1002). `main` braces only the `if` body and leaves the `foreach` body unbraced, which compiles in both builds. A code fix does the same: `scripts/apply-fix.sh RH5205` on a lambda that holds this loop gives the same braces.

Members, each formatted with the branch and with `main`, and the output compiled with and without the symbol. Every input compiles in both builds.

| Member | Branch | `main` |
|---|---|---|
| Owner `while`, `for`, `foreach`, `using`, `lock`, `fixed`, `do`; body ends in an `if`; `else` in the uncompiled branch | the other build breaks | holds |
| Same with `while`: `else if`; bodies written as blocks; only the word `else` in the branch; the `else` in an `#elif` branch; a `#pragma` in front of the `#if`; the `if` under further unbraced owners (`while` in `while`, `using` in `while`) | the other build breaks | holds |
| `while` whose body is a `try`; `finally` or a further `catch` in the uncompiled branch | the other build breaks | holds |
| `if (a)` whose body is an `if`; `else` in the uncompiled branch | compiles, but the `else` now belongs to the outer `if` | same (pre-existing) |
| `if (a)` whose body is a `try`; `finally` in the uncompiled branch | the other build breaks | same (pre-existing) |
| `else` whose body is a loop with an `if`; `else` in the uncompiled branch | the other build breaks | same (pre-existing) |
| *Inside*: disabled text inside the body ends it earlier: `while (a) lock (this)` ⏎ `#if X` ⏎ `X();` ⏎ `#endif` ⏎ `Y();`, or `Z(n` ⏎ `#if X` ⏎ `);` ⏎ `Z(1` ⏎ `#endif` ⏎ `);`. Rare: in the other build the source is indented misleadingly already | compiles, but the last statement moves into the loop there | holds for the seven owners; an `if` owner is braced the same way (pre-existing) |
| Holds: `if (n > 1)` alone; the loop's body already a block; the `if` of an `else if`; an `#if`/`#else` group between an inner header and its body with an `else` behind it; `#if X` ⏎ `X();` ⏎ `else` ⏎ `#endif` ⏎ `Y();` as the inner body; the parsed build being the one that compiles the `else` (group not wholly inside, FMT-STRUCT-003) | holds | holds |

No test covers a body whose rest stands in an uncompiled branch behind it: `DirectiveBehindABodyStaysBehindTheInsertedBrace` has only bodies that end in every build.

### Output question for finding 1

The maintainer's answers 3A and batch 2 name the exceptions as a complete list, and this class was not shown. Leaving a rare class as written is a local decision under `sdd/policy.md`, *Special cases do not grow the source*, but here it adds an exception to a list the maintainer confirmed, and with one guard for all owners it changes today's output for `if` and `else`. The lead decides whether to ask. Options on the input above:

- A (recommended): the body of the `foreach` stays unbraced, as `main` leaves it; `if` and `else` get the same exception, so their other build is repaired too.
- B: as A for the seven statements only; `if` and `else` keep today's output.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A body gets braces (`CanWrap`) | the body's leading and trailing trivia, and the conditional directives within its span; not the disabled text behind it, nor what disabled text inside it ends | none: no other component wraps a body | – | finding 1 |
| The `if` of an `else if` stays unbraced (now in `CanWrap`) | parent is an `else` clause | `SyntaxIndentationUtilities` (*none for an `else if`*) | agree | ok |
| Which token follows an inserted `}` (`GetTokenBehindBody`, `GetTokenBehindOwner`) | the chain of owners up to a block or a label | `CanWrap`, read for each owner | agree; a node-level target is detached, so no owner outside it is read | ok |
| Kept parts, and interpolations with a documentation comment | the body and its ancestors | `KeptPartSkippingRewriter`; FMT-BREAK-044 | agree | ok |
| Unbraced body starts its own line | the owner's statement when it is no block | `CanWrap` refusals | agree, C# 10 included | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Bracing an unbraced body | `ControlFlowBraceTransform` only (`WithStatement(`, `SyntaxFactory.Block(` in the formatter, code fixes, Core); the fix of RH5405 to RH5407 wraps `if` and `else` bodies by text edits, unchanged and stated in SHARED-BRACE | ok |
| Which statements own a body | `LineBreakContainedBlockRewriter.GetEmbeddedStatement`, `SyntaxIndentationUtilities.GetEmbeddedStatement`; the transform's visitor overrides name the same owners | pre-existing cleanup, already in the deferred register |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `EmbeddedStatementBraceTests` (all) | exact output for each owner, body, comment, and directive case | any other text, a second pass that changes it, a phase that changes the output | `AssertRuleResult` with expected text (LF, CRLF, phase stability) | adequate for what they name; the class of finding 1 is missing |
| `EmbeddedStatementLineBreakTests` (rewritten) | the layout of the bodies left unbraced, every owner | as above | `AssertRuleResult` with expected text | adequate |
| `StructuralTransformSeparatorTests` (four new) | the separators behind inserted braces | a line break or elastic trivia in the phase output, another tree after parsing | phase output, both line endings | adequate |
| `NonVerbatimInterpolationLineBreakTests` | braces on the line, or none next to a documentation comment, in C# 10 | another text | `AssertRuleResult`, C# 10 | adequate |
| `ReihitsuFormatterDetachedRootTests`, `ReihitsuFormatterLayoutOnlyModeTests` (new) | node-level output; kept parts stay as written | another text | exact text | adequate |
| `LoopsNestedInUnbracedBodiesCostAboutAsMuchAsNestedIfStatements` | cost as for nested `if` | a clearly higher ratio | cost control | adequate |
| RH5102, RH5205, RH5204 (new or changed) | change doc item 8; formatter output is unreported | another text, a diagnostic | exact fix result, `VerifyFormatter` | adequate |
| `PhaseLineBreakOwnershipTests` (changed) | FMT-PIPE-026 example kept in one run; phases still observed while braces are inserted | a changed input, a moved comment | `AssertRuleResult`, `ObservePhases` | adequate |

Check 10: the changed expected values are decided by the maintainer's answers and the spec examples; no rule page changes.

## Failure classes dismissed

Evidence from two throwaway programs over the branch's formatter. *Random*: 33,000 generated documents (LF and CRLF; nested owners of every kind, comments, `#pragma` and `#if` pieces in the gaps); every output formatted a second time, its comments and directives compared, and its statement structure compared under four symbol sets. *Comparison*: 36,000 and twice 15,000 documents, C# 10 and latest, each formatted with `while`, `lock`, and `using`, and with `if` in its place.

- FC-002, FC-003 — every condition of FMT-STRUCT-001 to FMT-STRUCT-003 is a condition of the guard or of a visitor override, with tests on both sides; the missing one is finding 1.
- FC-004, FC-005, FC-019, FC-021 — *Random* found no lost or reordered comment or directive.
- FC-010, FC-011, FC-012 — both programs found no output that a second pass changes; the transform runs once.
- FC-013 — *Comparison*: without directives, the output equals that of an `if` in every case, so the layout is the one the rules accept there. With directives, the difference looked at is the unbraced layout FMT-BREAK-073 keeps.
- FC-015 — see *Policy ownership*.
- FC-017, FC-035 — see *Assertion adequacy*; expected values come from the specs.
- FC-027, FC-028 — nested, multi-line, lambda, switch-section, label, and top-level forms are tested; node-level targets are detached before the transform runs.
- FC-030 — which code a fix formats is unchanged; `apply-fix.sh RH5403` on nested loops converges under LF and CRLF and braces nothing.
- FC-007, FC-008, FC-009, FC-018 — no code fix changes.
- FC-031 — the changed summaries and comments describe the new code; finding 2 is the one stale text.
- FC-032 to FC-034 — roles reran their focused tests after the change; no bug report is reproduced here.
- FC-046 — 1000 nested `while` or `using` cost as much as 1000 nested `if` (about 0.9 s each).
- FC-006 — the rewrite only adds a block; the other build is finding 1. FC-022 to FC-026, FC-029, FC-036, FC-045 — no literal, name, member kind, pair, rename, or type is involved.
- FC-014 — no new rule. FC-037 — the change is not text-only. FC-038 to FC-043 — no shape is declared; *Random* found no output the formatter refuses.

## Architecture findings
_None._ Finding 1 is one guard in one component.

## Hints
- The lead's follow-up candidate about the two private owner lists is in the register already: `squad/deferred/embedded-statement-owner-list-copies.md`. It needs a sighting, not a new entry.
- `squad/deferred/directive-in-unbraced-body-or-switch-section-trivia.md` names only `if` and `else` bodies; its shape now covers every owner.

## Follow-up candidates
_None._ The pre-existing `if` and `else` members of finding 1 become one only if the run leaves them: they damage user code (the other build no longer compiles, or its `else` changes its `if`); corpus not searched.
