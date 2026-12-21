Role: spec author
Commit: a3b5b25 (statements derived from origin/main; branch head 37df661 carries only the lead's files)
Verdict: #1659: nothing to write (no spec change needed); #1538: text written

## thoenissen/Reihitsu#1659

No spec change. Unchanged FMT-SWITCH-004 (a multi-line delimited label pattern makes the section multi-line) and FMT-SWITCH-006 (only a `break`-only section never makes the switch multi-line) already demand the braced output; the issue comment's answer B (agent text, see `00-lead.md`) asks for nothing beyond them. No example is added: the regression test derives from those two requirements' statements.

### Changed requirements
_None._

### Examples for the tests
FMT-SWITCH-004, FMT-SWITCH-006 (statements, not examples). Output of today's formatter, checked below, that the test pins:

Input:

```csharp
class C
{
    void M(object o)
    {
        switch (o)
        {
            case Point
            {
                X: 1
            }:
                return;
            case Point
            {
                X: 2
            }:
                throw new System.Exception();
            case string s:
                B();
                break;
        }
    }

    void B()
    {
    }
}

record Point(int X);
```

Output:

```csharp
class C
{
    void M(object o)
    {
        switch (o)
        {
            case Point
                 {
                     X: 1
                 }:
                {
                    return;
                }

            case Point
                 {
                     X: 2
                 }:
                {
                    throw new System.Exception();
                }

            case string s:
                {
                    B();
                }
                break;
        }
    }

    void B()
    {
    }
}

record Point(int X);
```

Note for the test implementer: the issue body's "Desired Formatted Output" is not today's output — it shows the pattern braces at the `case` column and `break;` inside the last section's braces. The real output aligns the property-pattern braces under `Point` plus one column, puts the section braces one level under `case`, leaves a terminal `break;` behind the section's closing brace, and writes a blank line behind each braced section that ends with `}`. That is the output the maintainer-account comment shows and the one to pin.

### Examples checked
- (no spec example) — the fixture above: `scripts/format.sh` twice on a copy in `/tmp/sa1659` — output as shown, second pass unchanged; `scripts/compile-fixture.sh /tmp/sa1659` — compiles.

### Output questions
_None._ The output is demanded by unchanged FMT-SWITCH-004 and FMT-SWITCH-006.

### Internal choices
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1538

Premise holds: `ControlFlowBraceTransform.WrapWithBraces` carries the body's trivia through `BlockWrapTriviaUtilities.GetCarriedLeadingTrivia`/`GetCarriedTrailingTrivia`, which keep everything from the first comment on as written and drop what stands in front of that comment's line, or the whole trivia when it holds no comment. "Rebuilds from its comments only" no longer describes it. The new `Why:` states that cause: a directive or disabled text in front of the first comment, or in trivia without one, would be dropped by the carry, and one behind the first comment would end up on the wrong side of a new brace. The normative sentence, the examples, and the rest of the `Why:` are unchanged. No change doc: no intended behavior changes (text only).

### Changed requirements
- FMT-STRUCT-003 — A body with directives is not braced — clarified (`Why:` text only), `sdd/specs/formatter/structural-transforms.md`.

### Examples for the tests
_None._ No example changed; no test needed.

### Examples checked
_None changed._ Proofs:
- `scripts/verify-text-only.sh --head worktree`: `TEXT-ONLY PROOF: PASS — base=a3b5b25 head=worktree — 2 changed file(s) (2 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`
- `scripts/lane-check.sh docs --head worktree`: `LANE CHECK: confirmed — claimed docs, diff needs docs`

### Output questions
_None._

### Internal choices
- The new `Why:` references FMT-PIPE-013 (wrapping keeps the comments' layout), which the spec's `Uses` already lists, instead of restating the carry; alternative: no reference.
- Scope: FMT-SWITCH-010's `Why:` in `sdd/specs/formatter/switch-case-braces.md` carries the same stale sentence ("Brace insertion rebuilds that section-level trivia from its comments only"), although `SwitchCaseBraceRewriter` carries section trivia through the same `BlockWrapTriviaUtilities` methods. Same cause, text only, nothing visible. I did not edit it (outside #1538's named goal). Recommendation: widen this run to fix it as an adjacent text fix; suggested text: "Why: Brace insertion carries that section-level trivia across the new braces only from its first comment on (FMT-PIPE-013), so a directive there would be dropped (FMT-PIPE-002), and a `#if` region cannot simply be moved into a block without changing which statements it covers. …" (rest unchanged; check that switch-case-braces.md lists FMT-PIPE-013 under `Uses`, or add it). Alternative: a follow-up issue (process-free text fix, passes no code-behavior filter, so it would go as a docs issue).

### Follow-up candidates
_None_ beyond the FMT-SWITCH-010 text above, if the lead does not take it into the run.

## Whole run
- `scripts/test.sh --project architecture`: passed, 331 of 331.
- Ignored nothing from the prompt: it carried no intended fix or hoped-for verdict.

## Adjacent fix

Lead decision #3: FMT-SWITCH-010 — A section with a directive is left unbraced — clarified (`Why:` text only), `sdd/specs/formatter/switch-case-braces.md`. Its first clause now reads "Brace insertion carries that section-level trivia across the new braces only from its first comment on (FMT-PIPE-013), so a directive there would be dropped (FMT-PIPE-002)"; the rest of the `Why:`, the statement, and the examples are unchanged. FMT-PIPE-013 is already under the spec's `Uses`.

- `scripts/verify-text-only.sh --head worktree`: `TEXT-ONLY PROOF: PASS — base=a3b5b25 head=worktree — 4 changed file(s) (4 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`
- `scripts/lane-check.sh tests --head worktree`: `LANE CHECK: confirmed — claimed tests, diff needs only docs`
- `scripts/test.sh --project architecture`: passed, 331 of 331.
