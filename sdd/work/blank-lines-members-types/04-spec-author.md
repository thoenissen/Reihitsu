Role: spec author
Commit: e2e9965f (spec and change doc as of 03, with the answers recorded in `00-lead.md`); the edits below are in the commit that carries this handover
Verdict: open question

The prompt carried no intended fix, suspected cause, or hoped-for verdict; it restated the maintainer's answers, which I took from `00-lead.md` (*Maintainer answers*) and checked against the prompt. The two agree.

Every answer of batch 1 and the confirmations C1 and C2 are now in the spec and the change doc. Two cases remain open: neither the answers nor C2 decide them, and each gives two different outputs. They are output questions O1 and O2 below. The spec is written on the recommended option of each, and the change doc marks both places as open, so the change doc stays `Status: Draft`. `sdd/README.md` says a change doc is Accepted only once every listed visible change has the maintainer's answer. Once O1 and O2 are answered with the recommended options, the only edit left is setting `Status: Accepted`. Any other answer changes FMT-BLANK-026: its "ends"/"starts" classification for O1, or its whole-group clause for O2, and the examples named in the question.

## Changed requirements

- FMT-BLANK-026 — In the gap in front of a member, a header element, or a switch section, a directive stays with the code it guards — **added** (C2, S5-C). One rule places the blank line in every gap of FMT-BLANK-021/023/024/025 that holds a directive. The lines of the gap are classified by what the code reads:
  - a line **ends** what stands above it when it is the code in front, an `#endif`, or a non-conditional, non-region directive;
  - a line **starts** what stands below it when it is an `#if`, a comment on its own line, or the code behind;
  - a blank line goes between an ending line and the starting line directly below it.

  Which of these separation points get the blank line depends on the gap: member and section gaps get every point, the using tail only the last point (the decided C2 output), and the namespace head only the first. As a consequence, no blank line is ever placed directly behind `#if`/`#elif`/`#else`, directly in front of `#elif`/`#else`/`#endif`, or next to disabled text. Region directives are framed by FMT-BLANK-013.
- FMT-BLANK-022 — renamed "Two fields of one group are not separated by a blank line" — **changed**:
  - the five groups of C1, decided by declaration kind and the `const`/`static` modifiers alone (S3, S4, Q3);
  - the author's blank line is removed only when neither declaration has a comment in front of it (S2-B);
  - a comment glued in front of the second declaration gets the blank line above it (S1-A);
  - fields that span lines or carry attribute lists are no exception (Q6-A);
  - a gap with a directive keeps the author's blank lines, and none is inserted there (Q5-A, C2).
- FMT-BLANK-021 — **changed**:
  - the owners now reference FMT-BREAK-007's lists (skeptic);
  - "the declaration behind the last top-level statement — a type, a delegate, or a namespace" replaces "a type declaration" (skeptic, Q2-A);
  - directive placement now goes through FMT-BLANK-026;
  - new: a member behind a multi-line delimited comment that ends on its line keeps the gap as written (skeptic);
  - the Why records Q1-A and Q2-A.
- FMT-BLANK-023, FMT-BLANK-024 — **changed**: directive placement now goes through FMT-BLANK-026.
- FMT-BLANK-025 — **changed**: placement by reference to FMT-BLANK-021, directives through FMT-BLANK-026, and the Why aligned (skeptic).
- FMT-BLANK-006 — **changed back to `main`'s text and title**, plus one sentence: the blank lines of FMT-BLANK-021 and FMT-BLANK-023 to FMT-BLANK-025 are not suppressed; FMT-BLANK-026 places them. The run's member example is gone; FMT-BLANK-026 shows its decided output.
- FMT-BLANK-016 — **changed back to `main`'s text**, plus one sentence pointing to FMT-BLANK-026. The title is narrowed to "A blank line the statement rules require goes after directives, never directly in front of one", because FMT-BLANK-026 now inserts in front of `#if`.
- FMT-BLANK-018 — **changed**: the member bullet now says that FMT-BLANK-022 inserts the blank line above a comment glued to a field behind a field of its group (S1-A). The example output gains the blank line above `/* m */ int I;`, and its sentence changes to match.
- Non-goals: "and between the accessors of an accessor list" is added (skeptic). `scripts/format.sh` keeps both a blank line and no blank line between two accessors, so the non-goal states today's behavior.
- `requirement-ids.txt`: FMT-BLANK-026 is added at its sorted place. It is free on `origin/main` (f9aa54ed, which is still the merge base).
- `formatter/structural-transforms.md`:
  - 6 outputs updated: the FMT-STRUCT-021 examples get the static/instance group gaps; the 018/031 examples get the blank line in front of `#if X`/`#if !X` behind a converted type, and the one behind `#pragma` in front of `// f`;
  - the disabled-text example that read "is left unchanged" is now an input/output pair, because the blank line goes in front of each `#if X` behind a kept semicolon. Its sentence is reworded: every semicolon and brace stays;
  - two example sentences now name FMT-BLANK-026, and `Uses` gains FMT-BLANK-026.
- Change doc `sdd/changes/2026-12/blank-lines-members-types.md`:
  - *What*: the groups, the comment cases, the directive placement, and the accessors are added;
  - *Visible output changes*: *Fields and field-like events* is new (constants/static/instance, S1, S2, Q6, the events of S4/C1, the directive gap of Q5), and *Directives …* is new (the C2 decided example, a disabled group with comments and `#pragma`, switch sections, the namespace head);
  - *Decisions*: every batch-1 answer and C1/C2 are recorded; *Directives by the code they guard* is new and names O1/O2 as open;
  - *Alternatives* is updated;
  - Status stays `Draft` (see above).

## Examples for the tests

- FMT-BLANK-022: all five examples. The group example is C1's decided output.
- FMT-BLANK-026: all four examples. The first is C2's decided output, and the disabled-group / `#pragma` example depends on O1/O2.
- The changed FMT-BLANK-018 example.
- FMT-BLANK-021, FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-025: unchanged from 01.
- The change doc's *Fields and field-like events* and *Directives* examples.
- The updated structural-transforms outputs, whose existing tests need the new expected output.

Two more things to pin from FMT-BLANK-026's text:
- A whole disabled group between two fields of one group gets nothing.
- An author's blank line between `#if` and the member is kept, and does not stand in for the blank line in front of the `#if`.

## Examples checked

Fixtures are under `/tmp/sa4/`. To check whether an expected output holds the new blank lines, I wrote a scratch Roslyn checker, `/tmp/sa4/tool/gapcheck.cs` (a file-based app outside the repository), which implements FMT-BLANK-021 to FMT-BLANK-026 as written. `fix.py` applies its findings to today's formatter output. "Matches" below means all of these hold:
- `scripts/format.sh --force`, run twice, is idempotent;
- the second run's output, with the checker's insertions and removals applied, equals the example's output exactly;
- for unchanged examples, the output equals the input.

- `formatter/blank-lines.md`: all 85 pairs were extracted. 84 match. The one that differs is FMT-BLANK-020's first example: only the column of `// end of list`, F2, already recorded.
- The other 19 formatter specs: 603 pairs.
  - 508 match.
  - 76 differ outside blank lines. These are node-level, phase-alone, or code-fix examples that 01 and 03 already sorted out. None changed in this round.
  - 19 differ only in blank lines:
    - 6 were stale structural-transforms outputs, now updated, and match;
    - 2 are using-phase examples (FMT-USING-007, FMT-PIPE-030 scope, left alone as in 01);
    - 11 are `pipeline.md` examples: phase-alone or node-level, statements or a documentation comment, which today's rules already do not match; left alone.
- Change doc: all 14 input/before/after triples, extracted and run.
  - Every "Before" equals `scripts/format.sh` on the input (idempotent).
  - Every "After" equals that output with the checker's changes applied. The decided example's "After" is still the maintainer's.
  - RH5205: `scripts/apply-fix.sh RH5205` on the code-fix example gives exactly its "Before" under LF and CRLF.
- Compile: `scripts/compile-fixture.sh` over 72 fixtures (change-doc triples, the FMT-BLANK-021 to 026 examples, the updated structural-transforms outputs, the O1/O2 options). 67 compile. The 5 that do not are the top-level-statement blocks (FMT-BLANK-023's second example and the change doc's top-level example), which are parsed only, with CS8805 ("Program using top-level statements must be an executable").
- RH5020: `scripts/apply-fix.sh --diagnostics-only RH5020` on the change doc's fields "After" and on FMT-BLANK-022's comment example: no diagnostic under LF and CRLF. The S1-A output is clean.
- O1/O2: both inputs compile and are fixed points of today's formatter. Every option compiles and is a fixed point of today's formatter, so none of them needs a line-break change.
- `scripts/test.sh --project architecture`: 310 passed. 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, for FMT-BLANK-021 to FMT-BLANK-026 having no tests yet, as before.

## Output questions

**O1 · Formatter · a `#pragma` directly in front of a member**

Input:
```csharp
class C
{
    void M()
    {
    }
#pragma warning disable CA1822
    void N()
    {
    }
#pragma warning restore CA1822
    void O()
    {
    }
}
```

Before (`main`): unchanged.

After, A (recommended, the spec as written): the blank line goes behind the directive:
```csharp
class C
{
    void M()
    {
    }
#pragma warning disable CA1822

    void N()
    {
    }
#pragma warning restore CA1822

    void O()
    {
    }
}
```

After, B: like `#if` and `#endif`, the blank line goes in front of a directive that turns something off and behind one that restores it:
```csharp
class C
{
    void M()
    {
    }

#pragma warning disable CA1822
    void N()
    {
    }
#pragma warning restore CA1822

    void O()
    {
    }
}
```
With B, a comment between `#pragma warning disable` and the member would also move the blank line in front of the directive. That changes the case already answered with S5, where the blank line goes behind `#pragma` in front of the comment.

After, C: unchanged. The directive separates the members.

Why A: it is where the blank line already goes when a comment follows the directive (answered with S5), and where the formatter puts it behind a statement that ends with `}`, so every directive other than `#if`/`#endif` is treated the same. The other side of the boundary, `#if`/`#endif`, is decided by C2 and is unchanged in every option.

**O2 · Formatter · a conditional field whose build is off, between a field and a method**

Input:
```csharp
class C
{
    private int _a;
#if DEBUG
    private int _b;
#endif
    void M()
    {
    }
}
```

Before (`main`): unchanged.

After, A (recommended, the spec as written): the conditional group is separated on both sides, as a member is:
```csharp
class C
{
    private int _a;

#if DEBUG
    private int _b;
#endif

    void M()
    {
    }
}
```

After, B: the conditional field is kept with the field above it, because the code inside the group is a field:
```csharp
class C
{
    private int _a;
#if DEBUG
    private int _b;
#endif

    void M()
    {
    }
}
```

Both sides of the boundary are decided by C2 and are the same in both options. Between two fields of one group, the group gets no blank line (`_a` / `#if DEBUG` / `_b` / `#endif` / `_c` stays together). Between two methods, it gets a blank line on both sides.

Why A: the formatter never reads code that the build switches off. That code can be anything, even half a declaration, so the group is placed by its directives alone, as the decided using-block case already is. B needs the formatter to read the switched-off code and decide its kind. Under B, the same reading would also decide a switched-off member at the end of the using block (a blank line in front of its `#if` too) and behind the head of a file-scoped namespace.

## Internal choices

- The skeptic's recommendations from 02 are all taken:
  - the multi-line-comment case is stated in FMT-BLANK-021;
  - the accessors non-goal is added;
  - "a type, a delegate, or a namespace" behind the top-level statements (the alternative was "a type declaration");
  - FMT-BLANK-025's Why is aligned;
  - FMT-BLANK-021 references FMT-BREAK-007's lists instead of restating them.
- One new requirement (FMT-BLANK-026) for the directive placement of all four new gaps. The alternative was extending FMT-BLANK-006 and FMT-BLANK-016 with exceptions; those two go back to `main`'s statement-only scope plus a pointer.
- A separation point counts only a blank line written at that point. An author's blank line elsewhere in the gap does not stand in for it. The alternative, "a blank line anywhere in the gap", as the statement rules do, would leave the `#endif` side of a gap without its blank line whenever the author had written one in front of the `#if`, which contradicts C2's "one behind `#endif`". Visible only for author-written blank lines in odd places, such as directly behind an `#if`.
- Both placements below follow from C2's principle (the blank line in front of the opening `#if`), not from a separate answer. I recorded them as decided, not asked:
  - **The namespace head gets the first separation point.** With the last point, a disabled group directly behind `namespace N;` would stay glued to the head, which contradicts that principle.
  - **A comment directly behind `#if` stays with the `#if`.** This also follows from FMT-BLANK-011, which puts no blank line behind a directive.
- `#else`/`#elif` stay next to the code on both sides. This follows from C2's "none between the `#if` and the member it guards": both directives guard the code on each side.
- S1-A and S2-B taken together: a field with a comment glued in front of it counts as "a field that has a comment in front of it", so the author's blank line behind it is kept. S1-A's reason is that such a comment reads like one on its own line.
- The switch-section placement of C2 applies to FMT-BLANK-025 (sections behind `}`), as `00-lead.md` records it. The `break` sections of FMT-BLANK-004 keep `main`'s suppression (FMT-BLANK-006); see F3.
- The structural-transforms disabled-text example becomes an input/output pair rather than staying "left unchanged". The blank lines in front of `#if X` behind a kept semicolon follow from FMT-BLANK-026's whole-group clause, which O2 decides. Under O2-B, that example would need its own look, because its disabled text is a stray `}` and not a declaration.

## Follow-up candidates

**F3 · Formatter · a conditional group in front of a switch section behind a section that ends in `break`** (outside both issues; the `break` behaviour exists on `main` and is not changed by this run)

Input (FMT-BLANK-006's existing example, shortened):
```csharp
class C
{
    void M(int a)
    {
        switch (a)
        {
            case 1:
                a++;
                break;
#if NEVER
            case 3:
                break;
#endif
            case 4:
                a++;
                break;
        }
    }
}
```

Before (`main`, and after this run): unchanged. No blank line goes in front of `#if` or behind `#endif`. Under this run, the same switch with braced sections (`case 1: { a++; break; }`) gets both blank lines (FMT-BLANK-026).

After, A (recommended for the follow-up): a section behind a `break` is placed like a section behind `}`. The blank line goes in front of `#if NEVER` and behind `#endif`.

After, B: unchanged.

Why A: the two kinds of section end then lay out the same way around a conditional section. FMT-BLANK-006 and RH5011-002 decide today's output, so A also needs a look at RH5011's exemption. The follow-up filter decides whether this is filed as an issue or written to the register.

F1 and F2 (02, 03) are unchanged and already in `00-lead.md`.
