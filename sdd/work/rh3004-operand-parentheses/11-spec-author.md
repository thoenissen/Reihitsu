Role: spec author
Commit: af0fea3
Verdict: spec written

Repair round 1. This pass carries out Decision 9 (auditor finding #1) and Decision 11 (spec checker's cosmetic finding) of `00-lead.md`. The prompt carried the auditor's suggested change only as a suggestion. I re-derived the clause from the bound-operator cause and checked it by running the code; the prompt carried no suspected cause or hoped-for verdict.

## Changed requirements

- RH3004-012 — The lambda of a cast, binary, or null-forgiving operand is written in parentheses — changed. This is the user-defined-operator clause, second paragraph.
  - The anonymous method counts as an operand of the binary expression also when it reaches that expression through parentheses and the null-forgiving `!`. The check walks up from the anonymous method while the parent is a `ParenthesizedExpressionSyntax` or a postfix null-forgiving expression, in any order and any number. It then asks about the binary expression that is the parent of the node where the walk stops.
  - A cast stops the walk, so `d + (Func<int>)delegate () { return 1; }` keeps the fix.
  - The clause now also names the candidate operators where the compiler bound none (Decision 8, already in the code). That gives the candidate-branch test of Decision 10 a sentence to be tagged with.
  - The third paragraph ("no added pair") ends with "unless the clause on user-defined operators above withholds the fix".
  - `Why:` gains the cause. Parentheses and `!` pass their operand on as it is, so the lambda still takes part in the operator resolution, and the authored pair or the added pair gives no protection. A cast gives its operand its own type.
  - The user-defined example now has five members: direct, `( )`, `!` on the right, `( ! )`, and `!` on the left with `operator -`. A new positive example covers the other side, a cast inside the user-defined operand, with its output.
- Change doc `sdd/changes/2026-12/rh3004-parenthesizes-operands.md`:
  - *What* and *Why* state the widened withholding.
  - *Visible output changes*:
    - gains **entry 6**: before on `main` 2e9d7af, then after, no fix offered;
    - the intro says which "before" commit belongs to which entry, and that the "hand-parenthesized" sentence covers entries 1 to 5 only;
    - *Unchanged* gains the cast member.
  - The decision "A user-defined operator withholds the fix" gains the walk, the reason the direct-parent check was too narrow, and the candidate branch.
  - Decision 11: the three blank lines in *Unchanged* are gone.
  - Status stays `Accepted`.
- Rule page `documentation/rules/RH3004.md` is unchanged. A withheld fix in a rare class is not a normal-case change.

### For the lead: entry 6 is a visible output change against `main`

On `main`, `d + (delegate () { return 1; })` gets a fix that writes `d + (() => 1)`. That fix silently rebinds to the `Expression` overload. `d + (delegate () { return 1; }!)` gets `d + (() => 1!)`, which also rebinds. After this change, neither gets a fix. The two `!` members without outer parentheses were `invalid-result` on `main`.

I listed entry 6 as `repairs.md` asks for an amendment. Decision 9 already records why I think nothing visible is in question: it is a rare class, the fix is withheld, and the output was a silent semantic change. Whether entry 6 needs asking is your call.

## Examples for the tests

- RH3004-012, user-defined example: `b` `d + (delegate…)`, `c` `d + delegate…!`, `e` `d + (delegate…!)`, and `f` `delegate…! - d` (left operand). Each is reported, and no code fix is offered. `a` is already covered.
- RH3004-012, the other side: `d + (Func<int>)delegate () { return 1; }` → `d + (Func<int>)(() => 1)`, with the fix offered.
- RH3004-012, candidate sentence (Decision 10): `delegate int F1(); delegate int F2();` with `operator +(D, F1)` and `operator +(D, F2)`. `d + delegate () { return 1; }` is CS9342 (ambiguous), is reported, and no code fix is offered. This is not a spec block; it is the input checked below.

## Examples checked

Fixtures are in `/tmp/sa11`.

- **User-defined input** (`/tmp/sa11/in`, the spec block verbatim without markup):
  - `compile-fixture.sh`: compiles.
  - `apply-fix.sh RH3004` per member (`/tmp/sa11/split`), on af0fea3, LF and CRLF:
    - `a`: `no-fix-offered`;
    - `b` → `d + (() => 1)`;
    - `c` → `d + (() => 1)!`;
    - `e` → `d + ((() => 1)!)`;
    - `f` → `(() => 1)! - d`.

    All four of `b`, `c`, `e`, `f` are `fixed`. That reproduces finding #1; the change is not built yet.
  - On `main` 2e9d7af (temporary worktree, removed):
    - `b` → `d + (() => 1)`, fixed;
    - `c` → `d + () => 1!`, invalid-result;
    - `e` → `d + (() => 1!)`, fixed;
    - `f` → `() => 1! - d`, invalid-result.

    These are the "before" of change-doc entry 6.
- **Run-time binding** (`/tmp/sa11run`, `dotnet run`, `<Nullable>enable</Nullable>`): each of `b`, `c`, `e`, `f` binds the `Delegate` operator as written. After today's fix, each binds the `Expression` operator. `main`'s `d + (() => 1!)` binds `Expression` too. The cast member binds `Delegate` before and after. This verifies the `Why:` claim.
- **Cast example** (`/tmp/sa11/cast` → `/tmp/sa11/castout`):
  - `compile-fixture.sh`: input and output both compile.
  - `apply-fix.sh RH3004`: `fixed` under LF and CRLF, with exactly the example's output.
  - `format.sh` twice on a copy: the line `var a = d + (Func<int>)(() => 1);` is unchanged. The formatter does rewrite the expression-bodied operator declarations `=> d` into block bodies, under RH3202 style. Those lines are fixture scaffolding the fix does not touch, and the earlier user-defined example used the same form.
- **Candidate input** (`/tmp/sa11/amb`):
  - `compile-fixture.sh`: CS9342 "Operator resolution is ambiguous between … `D.operator +(D, F1)` and `D.operator +(D, F2)`", so it is parsed only, by design.
  - `apply-fix.sh`: `no-fix-offered` under LF and CRLF.
- `scripts/test.sh --project architecture`: 282 passed, 0 failed. No ID, `Uses` row, or owner changed.

## Output questions

_None._ Entry 6 is flagged for the lead above.

## Internal choices

- **The walk covers parentheses and `!` only, as Decision 9 states.** Other pass-through parents stay out: a conditional branch inside a user-defined operand is the existing follow-up candidate, and on `main` it is not a regression. Widening the walk to those parents would be the alternative. Nothing is written about what happens there; the spec only states the walk and the cast stop.
- **The candidate branch (Decision 8) is stated in RH3004-012.** The alternative was to leave it unspecified as non-compiling code. Stating it lets the Decision 10 test carry a requirement tag, and it matches the code.

## Follow-up candidates

_None new._ The auditor's conditional-branch member is already in `00-lead.md`.
