Role: spec author
Commit: be4c907 (head; `main` measured in a throwaway worktree of origin/main 851157a)
Verdict: spec written

The prompt said "as row 20 decides" that RH3005 is excepted from SHARED-FIX-013's lines above a part "the way RH5303/RH5304 are". `00-lead.md` holds no row 20 (the table ends at row 16), so I took that as an intended fix from the prompt and worked from the files: the specs already state `main`'s outcome for RH3005, and the head departs from them through a cause shared with RH5308. I wrote the outcome down without the exception. The reason is below.

## What `main` produces, measured

`scripts/apply-fix.sh RH3005` on `main` and on head over ten fixtures (`/tmp/rh3005fx`, `/tmp/rh3005fx2`), each a comparison with lines above it: an off-column `//`, a column-0 `//`, a one-line `/// <summary>x</summary>`, a three-line `///` with markers in different columns, `#region`/`#endregion`, an indented `#pragma`, a multi-line `/* */`, the comparison as an argument, a left operand that spans lines, and a tab in front of a `//` line.

- `main` keeps every one of these lines as written: same text, same column, the tab included. It replaces only `0 < a` with `a > 0`.
- The head gives byte-identical output for all of them **except the tab case**. There the head withholds the fix (`no-fix-offered`), and `main` applies it with the tabbed line unchanged.
- A line above the **right** operand (`return 0 <⏎ // c⏎ a;`) gives `no-fix-offered` on both, because of RH3005-006 (the comment is inside the comparison). The same holds for a line above any token inside either operand. So the only lines above an operand that the fix reaches are the leading trivia of the comparison's first token. That trivia belongs to the target (FMT-PIPE-037, last paragraph: "other than the target's first token, whose leading trivia is the target's and stays as FMT-PIPE-017 states").

So one reachable input differs, the tab case. Test input (the whitespace before `// d` is one tab):

```csharp
class C
{
    bool M(int a)
    {
        if (
                /// <summary>x</summary>
// c
	        // d
            0 {|RH3005:<|} a)
        {
            return true;
        }

        return false;
    }
}
```

`main`'s fix result is the same text with `0 < a` replaced by `a > 0`. The head offers no fix.

## The cause, and why I did not write an exception

The head's tab guard (`HoldsTabInFrontOfALineOfAPart` with `keepsLinesAboveParts: true`) reads the leading trivia of the construct's first token as lines above a part whenever that token is also a part's first token. FMT-PIPE-037 and SHARED-FIX-013 already exclude that trivia. The same regression hits **RH5308**, whose construct (the conditional) starts with its part (the condition):

```csharp
class C
{
    int M(bool a)
    {
        return
	        // c
            a {|RH5308:?|}
                1 : 2;
    }
}
```

`main` applies the fix (`a⏎ ? 1⏎ : 2`, with the tabbed comment line as written). The head withholds it. An RH3005 exception would cure only one of the two symptoms and would add a special case that the cause makes unnecessary (`sdd/policy.md`, *Special cases do not grow the source*). The cure by cause: the guard skips the leading trivia of the target's first token, and RH3005 can then keep passing `true`. That is the implementer's choice. I left `keepsLinesAboveParts` out of the spec, because the outcome is the same either way. With the misaligned-`///` fixture (C1/C2), the refusal checks gave `main`'s output on both rules, so the tab guard is the only place where they differ.

If the lead still wants the RH3005 exception written as such, it is one sentence in RH3005-009 and SHARED-FIX-013. The RH5308 case still needs the guard fixed.

## Changed requirements

- RH3005-009 — The swapped operands keep their own code — clarified. New paragraph: the lines above the comparison are its own leading trivia, stay as written (FMT-PIPE-017), and a tab in front of them withholds nothing. A line above the right operand or inside an operand is withheld by RH3005-006. One sentence added to *Why*, one example added. `Uses` gains FMT-PIPE-037.
- SHARED-FIX-013 — The parts of a construct a fix lays out keep their own code — clarified. The *Withholding* bullet now says the construct's first token's leading trivia holds no line above a part, also where that token is a part's first token (RH3005, RH5308), so a tab there withholds nothing. One RH5308 example added.
- Change doc `sdd/changes/2026-12/kept-part-leading-comments.md`: RH3005 added to the paragraph of rules that do not reach the change (RH3005-006 for the right operand; the left operand's lines are the comparison's leading trivia). The *What stays* bullet on the construct's leading trivia now names RH3005/RH5308 and the tab. Affected requirements gains RH3005-009. The status stays Accepted: no visible output changes against `main`, the head's withholding is the departure.

Rule pages are unchanged: this is a corner case, and nothing changes for users against `main`.

## Examples for the tests

- RH3005-009, the lines-above example: fix applied, lines kept as written, tab line included. Fails on head today.
- SHARED-FIX-013, the RH5308 tab example: fix applied, tabbed comment line kept. Fails on head today.
- Optional non-tab rows, already passing on head (fixtures in `/tmp/rh3005fx`): RH3005 with column-0 `//`, one-line `///`, `#region`, `#pragma`, a multi-line `/* */` above the comparison. Each is kept as written.

## Examples checked

- RH3005-009 lines-above example: `scripts/apply-fix.sh RH3005 /tmp/ex20/in` on `main` printed `2 fixed`, diff only `0 < a` -> `a > 0`, equal to the example output. On head it printed `2 no-fix-offered`. Input and output compile (`scripts/compile-fixture.sh /tmp/ex20`: 4 compiled, 0 with errors).
- SHARED-FIX-013 RH5308 example: `scripts/apply-fix.sh RH5308 /tmp/ex20/in5308` on `main` printed `2 fixed`, equal to the example output. On head it printed `2 no-fix-offered`. Both files compile.
- `scripts/test.sh --project architecture`: Passed 295/295.

## Output questions

_None._ The specs already gave `main`'s outcome. The head departs from them.

## Internal choices

- Stated the outcome by its cause (the target's leading trivia is no line above a part) in SHARED-FIX-013 and RH3005-009, instead of an RH3005 exception "as RH5303/RH5304". Alternative: the exception, which leaves RH5308 regressed and adds a special case.
- Put the RH5308 example in SHARED-FIX-013, not in RH5308.md, because the clarification is shared. Alternative: a sentence and an example in RH5308-004.

## Follow-up candidates

_None._ The RH5308 regression comes from this run's change, so it is in scope.
