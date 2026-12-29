Role: spec author
Commit: 14b5679
Verdict: change doc written

## Changed requirements

- RH5305-001 — A wrapped closing bracket outside its own line or column is reported — changed
- RH5305-002 — Wrapped elements outside their own line or column are reported — changed
- RH5305-004 — The fix lays out the collection expression — changed (names SHARED-FIX-019; one example added)
- RH5306-001 — A wrapped closing bracket outside its own line or column is reported — changed
- RH5306-002 — Wrapped inner patterns outside their own line or column are reported — changed
- RH5306-004 — The fix lays out the list pattern — changed (names SHARED-FIX-019; two examples added)
- SHARED-FIX-019 — A misplaced comment in front of a construct withholds its fix — added
- FMT-BREAK-022 — `Why:` only, its sentence on what RH5305 and RH5306 report — clarified

Also written: `sdd/changes/2026-12/rh5305-rh5306-whole-list.md` and one phrase each in `documentation/rules/RH5305.md` and `RH5306.md` (the element's indentation).

## Examples for the tests

RH5305-001, RH5305-002, RH5305-004, RH5306-001, RH5306-002, RH5306-004, SHARED-FIX-019, and the change doc's changes 1 to 7.

## Examples checked

Every example compiles as written (`scripts/compile-fixture.sh`, 35 spec blocks, 14 change-doc blocks). "Throwaway copy" is a copy of the repository under `/tmp` whose two analyzers report as the new requirements state; its code fixes are unchanged, so it does not withhold for SHARED-FIX-019.

- RH5305-001, RH5305-002, RH5306-001, RH5306-002: throwaway copy, `apply-fix.sh --diagnostics-only`: the number of diagnostics in every block equals the number of marks.
- RH5305-004, RH5306-004: throwaway copy, `apply-fix.sh`: every result equals the example's output; no rule reports the output.
- SHARED-FIX-019: throwaway copy: diagnostics match; the three results where the fix is offered match. The withheld fix is not built; today it is offered in both "no code fix" blocks for the shapes that are reported.
- Change doc: "before" run on `main`, "after" on the throwaway copy: all match, apart from the withheld fixes of change 7 and of `e` in change 6, which are not built.
- Corpus: throwaway copy over this repository's `src/` and `tests/` and `thoenissen/Scruffy` (3745 files): 0 diagnostics for either rule.
- What the formatter writes for the fixtures it accepts, among them empty lists, lists in interpolations, `#if`, `#pragma`, and commas in front of elements: 0 diagnostics for either rule.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, because no test covers SHARED-FIX-019 yet.

## Output questions

Changes 1, 5, and 6 of the change doc and the misplaced-comment part of change 7 carry out the maintainer's decisions in `00-lead.md`. Open are:

**1 · RH5305 · Collection expressions should be formatted correctly, and RH5306 · List patterns should be formatted correctly — a comment that starts the line of the closing bracket**

Input:
```csharp
int[] a = [
              1
    /* end */ ];
```

Before (`main`): not reported by RH5305, which skips the bracket behind such a comment; not reported by RH5306, which skips every list with a comment.

After, A (recommended): reported by both, and the fix is offered:
```csharp
int[] a = [
              1
          /* end */ ];
```
This result is not reported.

After, B: not reported by either rule, wherever the comment stands.

Why A: the formatter moves the comment there, and both rules judge a comment in front of an element in the same way.

Requirements: RH5305-001, RH5306-001, SHARED-COMMENT-011.

**2 · RH5305 and RH5306 — a comment in front of `[` that only RH5104 (Comments must be on their own line) reports**

Input (two shapes on this side of the boundary; the other side, `v is // same line`, is answered: no fix):
```csharp
return v switch
       {
           [] => false, // none
           [1,
            2] => true,
           _ => false
       };
```
```csharp
return // two items
    [1,
     2];
```

Before (`main`): both are reported, and the fix is offered.

After, A (recommended): unchanged; the fix is offered:
```csharp
return v switch
       {
           [] => false, // none
           [
               1,
               2
           ] => true,
           _ => false
       };
```
```csharp
return // two items
    [
        1,
        2
    ];
```

After, B: both are reported, and no fix is offered until the comment is moved.

Why A: `// none` describes the arm in front of it, and the fix does not change the comment's line; RH5104 asks for a line of its own, not for another place in the code.

Requirement: SHARED-FIX-019. The specs are written on A.

**3 · RH5305 and RH5306 — an element behind a comma that starts the line, and a closing bracket behind an element in the column of `[`**

Input:
```csharp
int[] a = [
              1
              , 2
          ];
int[] b = [
              N(1,
      2)  ];
```

Before (`main`): neither is reported. In any other column, the bracket of `b` is reported.

After, A (recommended): both are reported, and the fix gives
```csharp
int[] a = [
              1,
              2
          ];
int[] b = [
              N(1,
      2)
          ];
```

After, B: neither is reported.

Why A: the element and the bracket do not start their lines, which is what the rules ask for, and the formatter rewrites both.

Requirements: RH5305-001, RH5305-002, RH5306-001, RH5306-002.

## Internal choices

- The withheld fix is one shared requirement, SHARED-FIX-019, named by both specs, instead of one requirement per rule. It is stated by the verdict of the rule that forbids the comment, not by a list of places. That verdict is today's `IsMisplaced` of `CommentPositionAnalyzerBase` and `CommentRegionAnalyzerBase`, protected members in `Reihitsu.Analyzer`.
- The list of rules in SHARED-FIX-019 is explanation only. Observed in front of a `[`: RH5038, RH5039, RH5040, RH5042, RH5043, RH5045, RH5049.
- "Turned off" follows SHARED-FIX-017: the comment counts also when the other rule is off. Alternative: only while it is on.
- An element or bracket behind the end of a comment that starts on an earlier line is reported, without a fix. SHARED-COMMENT-012, unchanged, demands it.
- Dropped goal of the issue: "no blank line before `///`". The fix now writes the blank line above `//` as well (observed), because the formatter does, so the kinds are alike; SHARED-FIX-007 demands the output.
- A comment on a line of its own in another column than the elements is not reported by either rule, as today; the issue does not ask for it.

## Follow-up candidates

**RH5305 and RH5306 — a comma alone on its line.** Damages no user code; no corpus hit; so the deferred register.

Input:
```csharp
int[] a = [
              1
              ,
              2
          ];
```

Before (`main`, and after this run): not reported.

After, A (recommended): reported; the fix writes `1,` and `2` on two lines, as the formatter does.

After, B: not reported.

Why A: the formatter moves the comma to the element's line, and the list is the construct the rules name.
