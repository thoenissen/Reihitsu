Role: auditor
Commit: 2667306480f77aa9b618d3e573cad7545b618f30
Verdict: findings

## Scope
Repair delta of round 1: the branch's own commits between 47922b6e603b562510fdd0a6cae8974276b8795b and 2667306480f77aa9b618d3e573cad7545b618f30, and their interplay with what `main` brought in. `git ls-remote origin refs/heads/main` gives 523b28bce671c693ba4e07ba59cb2527f9a6574d, which is merged. The one commit on top, `0d251de`, adds only `19-spec-checker.md`. The prompt carried no intended fix, cause, or hoped-for verdict. The scope did not grow beyond the components of the first audit.

Previous findings:

- **#1 — closed.** Every listed member holds: disabled `else`, `else if`, `catch`, `finally` behind a body, for all owners, and disabled text with a `;` or a `}` inside a body, outside its braces. Finding 3 is members that enumeration did not name.
- **#2 — closed.** `line-breaks.md`, line 18, says "Whether an unbraced body gets braces".

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | high | `ControlFlowBraceTransform.CanWrap`, `ContainsDisabledTextThatCanEndIt`, `EndsInContinuableStatement`; FMT-STRUCT-003 (conditions 3 and 4, and the sentence of `Why:` that disabled text with neither character "ends none") | FC-044, FC-001, FC-016 | #1 | PR-introduced | The guard still brackets a body that ends elsewhere in another build. It reads only a `;` or `}` in disabled text and the kind of the body's last statement in the parsed build. An `if`, `else`, or `do` that only one build has moves the end just as well, also when it is the compiled branch and the file has no disabled text. The other build then runs a statement inside the loop that was behind it, or no longer compiles. `main` leaves the loop bodies unbraced and holds. Violates FMT-PIPE-003 and FMT-STRUCT-024. No test covers a member. Members below | Refuse the class by its cause, not by these cells; see *Refusal* below. Correct FMT-STRUCT-003, and add tests with both sides. It needs an answer first: *Output question* |

### Finding 3: counterexample and members

Each input was formatted by `scripts/format.sh`, and input and output compiled with and without `X` by `scripts/compile-fixture.sh`. Every input compiles in both builds.

**a** — a compiled `else`, no disabled text at all:

```csharp
        while (a)
            if (b)
                F(1);
#if !X
            else
#endif
                F(2);
```

gives

```csharp
        while (a)
        {
            if (b)
            {
                F(1);
            }
#if !X
            else
#endif
                F(2);
        }
```

With `X`, `F(2);` stood behind the loop and now runs inside it.

**b** — the `if` header and its `else` in branches that are not compiled:

```csharp
        while (a)
            lock (this)
#if X
                if (b)
#endif
                    F(1);
#if X
                else
                    F(2);
#endif
```

gives

```csharp
        while (a)
        {
            lock (this)
#if X
                if (b)
#endif
                F(1);
        }
#if X
                else
                    F(2);
#endif
```

With `X`: CS8641, CS1003, CS1525, CS1026, CS1002.

| Member | Branch | `main` |
|---|---|---|
| a: the compiled branch holds `else`, `else if (c)`, or `else` with a further header; the `#else` branch empty or `if (c)`; owner `while`, `for`, `lock`, `using` | meaning changes | holds |
| b: the disabled text holds an `if` header (also below further headers), and a later group an `else`; the parsed body ends in neither an `if` nor a `try` | does not compile | holds |
| c: a compiled group behind the body, with an `else` behind its `#endif`: `while (a) if (b) F(1);` ⏎ `#if !X` ⏎ `F(3); if (c) F(4);` ⏎ `#endif` ⏎ `else F(2);` | does not compile | holds |
| d: disabled text inside inner braces that closes them: `while (a) if (b) {` ⏎ `F(1);` ⏎ `#if X` ⏎ `} if (c) {` ⏎ `#endif` ⏎ `F(2); }`; also `} F(3); {` | meaning changes | holds |
| e: disabled text holds a `do`, and its `while (b);` is compiled: `#if X` ⏎ `do` ⏎ `#endif` ⏎ `F(1);` ⏎ `while (b);`. The parsed build has a loop with an empty body, which becomes `{ ; }` | does not compile | holds |
| a and an `if` header in one branch with a compiled `else` behind, where the owner is an `if`: `if (a) lock (this)` ⏎ `#if !X` ⏎ `if (b)` ⏎ `#endif` ⏎ `F(1); else F(2);` | meaning changes, or does not compile | same (pre-existing) |
| Holds: every member of #1; a group inside an argument list; a group in front of the owner or in its header; `try` with compiled or disabled clauses, also `} catch {` and `} finally {` inside its braces; `} else {` inside the braces of an `if` | holds | holds |

Evidence: a throwaway program built random statement sequences with one to three conditional groups, kept those that parse without errors with and without `X` (about 448,000), formatted them, and compared the statement structure of both builds. Of the 433 failures of the last two runs, check 1 below reaches 400; the other 33, read one by one, are 21 of e, 10 of d, and 2 of c. No output of the parsed build changed its structure, and no second pass changed a result.

### Refusal

Checks on the parsed tree that need no reading of the other build; the owner re-derives them. Only check 1 was run, as a predicate over the random inputs; the others are reasoned.

1. **a, b, `if` owners.** A conditional directive stands inside the body, outside its braces, in front of the first token of a statement or of an `else`, `catch`, or `finally` clause: the body stays unbraced. Every failing a and b input of the last two runs has such a body (tested per input, not per body). It comes on top of the `;` and `}` check. A group in an argument list keeps its braces.
2. **c.** A conditional group starts behind a body that ends in an `if` or a `try`, and the token its `#endif` leads is an `else`, `catch`, or `finally`.
3. **d.** Refusing every `}` in disabled text inside inner braces would also leave ordinary code unbraced (`if (x) {` ⏎ `#if DEBUG` ⏎ `if (y) { Log(); }` ⏎ `#endif`). A check of only the first brace in the text (a `}` in front of any `{`) is cheap and spares that code.
4. **e.** The body is an empty statement of a `while`. Either leave it unbraced where disabled text stands in front of it in the same block, or record the limit.

### Output question for finding 3

Checks 1 and 3 touch answers of the maintainer. Batch 3, 2A: without a `;`, a group wholly inside the body gets braces, and uncompiled code inside an inner `{ }` does not count. The examples shown were an argument and a complete statement in a block, not a, b, or d. With one guard for every owner, `if` and `else` lose today's braces in these shapes too.

- A (recommended): in a, b, and d the outer body stays unbraced, as `main` leaves the bodies of loops, `using`, `lock`, and `fixed`, for every owner. For input a:

  ```csharp
          while (a)
              if (b)
              {
                  F(1);
              }
  #if !X
              else
  #endif
                  F(2);
  ```

- B: d keeps its braces as answered, as a stated limit; a and b as in A.

`main` gives the output of A for the `while`; the branch does not. Since #1 and this finding are one class, declaring a statement-level conditional group inside an unbraced body unsupported (escalation 10) is a third option.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Disabled text can end the body (`ContainsDisabledTextThatCanEndIt`) | characters of the disabled text in front of each token behind the first, at brace depth 0; not the compiled branches, not the text at a greater depth | `ContainsUnbalancedConditionalDirectives`, the same span without the brace limit | agree on groups that leave the body; neither sees a header or an `else` that one build lacks | finding 3 (a, d) |
| Disabled text can continue the body (`IsFollowedByDisabledTextOfLaterGroup`, `EndsInContinuableStatement`) | from the body's end to the first token reached outside a later group; the kinds of the body's last statements in the parsed build | none | the kind is another one where a group inside the body holds the `if` | finding 3 (b, c) |
| The same at a node-level root (`IsRootFollowedByDisabledTextOfLaterGroup`) | the document behind the root's last token, by the same method | `IsRootFollowedByDisabledText` (FMT-STRUCT-018), another question by design | the target and the context entry point both set it; `FormatNode` has nothing behind it | ok |
| Which token follows an inserted `}` | `CanWrap` of each owner | `CanWrap` in `BraceBody` | same predicate | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which bodies stay unbraced | `ControlFlowBraceTransform.CanWrap` | ok |
| Disabled text of a later group behind code | `ControlFlowBraceTransform.IsFollowedByDisabledTextOfLaterGroup`, called by the transform and both node-in-document entry points | ok |
| Facts of a node-level root | `FormattingContext`, FMT-PIPE-024, the two entry points in `ReihitsuFormatter` | ok |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `EmbeddedStatementUncompiledCodeTests` (29) | exact output on both sides of the two new conditions, every owner | another text, an unstable second pass | `AssertRuleResult` | adequate for what they name; a to e of finding 3 are missing |
| `EmbeddedStatementLineBreakTests` (two new) | layout of bodies next to disabled text | as above | `AssertRuleResult` | adequate |
| `StructuralTransformSeparatorTests` (one new, one narrowed to the `DEBUG` build) | separators where the outer body stays unbraced | another phase output | phase output | adequate |
| `RH5403…AnalyzerTests` (one new), `RH5403…DisabledTextTests` | the fix decides the bodies at the target's end as the document does; the two facts differ | another text, LF or CRLF; the handover shows them failing with the other fact | exact fix result, Fix All | adequate |

Check 10: every changed expected value follows from batches 3 to 5 or from a spec example they decide. No rule page changes.

## Failure classes dismissed
Unless named here, as in `12-auditor.md`; the repair adds conditions to one guard and changes no rewrite.

- FC-002, FC-003 — each word of the two conditions has a test on both sides; what is missing is finding 3.
- FC-004, FC-005, FC-019 to FC-021 — the repair only withholds braces; the carry of trivia is unchanged.
- FC-006 — finding 3 is its other-build form; the parsed build kept its structure in every random case.
- FC-010 to FC-012 — no random output changed in a second pass.
- FC-013 — RH5405 and RH5406 still report the bodies left unbraced, as the change doc states.
- FC-028 — both node-in-document entry points compute the new fact from the original tree; traced, and pinned for RH5403.
- FC-030 — no fix formats another span. The new RH5117 and RH5118 fixes from `main` keep their arms and arguments as parts, so no body in them is laid out.
- FC-031 — the changed comments describe the code; the false sentence in `Why:` is part of finding 3.
- FC-046 — 5,000 `while` with unbraced bodies side by side: 5.2 s, on `main` 5.0 s; 20,000: 30.0 s, as 20,000 `if` cost there (28.8 s).
- FC-038 to FC-043 — no shape is declared.
- Interplay with `main`: field groups, RH2009, RH5117, and RH5118 touch neither the transform nor the new fact; no spec example or test they add expects an unbraced body of the seven statements.

## Architecture findings
- **Finding 3 repeats #1**: the same decision in the same guard (`CanWrap`, FMT-STRUCT-003, against the end of the body in another build), with other input shapes. By `squad/findings.md` it gets no further repair round as such: refuse the class by its cause.

## Hints
_None._

## Follow-up candidates
_None._ The pre-existing `if` owners of finding 3 share its guard and are closed with it. If the run leaves them, they are one: they damage user code (the other build changes its meaning or does not compile); corpus not searched.
