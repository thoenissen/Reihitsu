Role: spec author
Commit: 6b9c25c
Verdict: change doc written

The specs, the change doc `sdd/changes/2027-01/nested-initializer-layout.md` (`Status: Draft`), and the RH5301 rule page cover both issues. Questions 7 and 8 under *Output questions* are open; the draft is written on the recommended options, and each section below names the sentences another answer changes.

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## thoenissen/Reihitsu#1271

### Changed requirements

- RH5301-001 — Braces outside the column of the anchor are reported — changed (1A, 3A, 4A)
- RH5301-002 — Members outside their column are reported — changed (5A)
- RH5301-003 — The diagnostic is on the creation, the assignment, or the member — changed (3A, question 7)
- RH5301-004 — The fix lays out the object creation or the assignment — changed (question 8)
- RH5301-005 — An assigned initializer on one line is not reported — added (2A); in the ledger
- RH5303-001, RH5303-002 — changed (6A)
- RH5304-001 — A split assignment is reported — changed: at any depth
- RH5304-002 — A wrapped collection initializer that is not a block is reported — changed: at any depth (6A)
- SHARED-INIT-001 — The first code on a line is checked, and a comment in front of it anchors the line — changed: a token behind other code is out of its column (5A, 6A)
- SHARED-INIT-002 — A wrapped complex element is laid out as a block — changed the same way
- FMT-BREAK-021 — its reason only, because it said that no rule reports `Inner = { X = 1 }`

No new FMT-* or SHARED-* number and no new rule ID is needed.

### Examples for the tests

All blocks of RH5301-001 to RH5301-005, RH5303-002, RH5304-001, RH5304-002, SHARED-INIT-001, and SHARED-INIT-002. The change doc adds, per entry, what `main` reports.

Until a test is tagged with RH5301-005, `EveryRequirementOfAnEnforcedSpecIsCovered` in the architecture tests fails on that ID.

### Examples checked

Each `csharp` block was written to a file of its own with the markup removed, and run through these commands:

- `scripts/compile-fixture.sh`: every block compiles, apart from the one in entry 8 of the change doc, a copy of the rule-page fragment, which is parsed only (CS8805, CS0246 for `Foo`).
- `scripts/apply-fix.sh --diagnostics-only` for RH5301, RH5303, RH5304, and RH5111, LF and CRLF: no parse error. `main` reports no span of these rules that the blocks leave unmarked, apart from RH5111 where the opening brace stands below the `=`, as the text says. The marked spans it does not report yet are the intended new diagnostics. Their columns were checked by hand, because nothing is built.
- RH5301-001: first block matches `main`; in the second to fifth, the spans on assignments are new.
- RH5301-002: first block matches; all three spans of the second are new.
- RH5301-005: first block matches (not reported); the span of the second is new.
- RH5301-003: matches; `main` reports that assignment once, as a misplaced member.
- RH5301-004: the first and the last pair match the fix on `main`. In the middle pair, both diagnostics are new. Its result for `Inner` was compared with the RH5111 fix on `main` for the same block below its `=`, which formats the same assignment node. Its result for `Headers` was compared with `scripts/format.sh`.
- RH5303-002: first block matches; the spans of the second are new.
- RH5304-001: first block matches; the span of the second is new.
- RH5304-002: the first, third, and fourth match; the spans of the second are new.
- SHARED-INIT-001: the spans behind other code are new; all other blocks match.
- SHARED-INIT-002: the span behind other code is new; all other blocks match.
- Change doc: the "before" statements of entries 1 to 5 and 7 match `main`. The comma-first result of entry 3, the nested result of entry 5, and the withheld fix of entry 6 were run with the RH5111 fix on the same block below its `=`, LF and CRLF.
- `scripts/format.sh --force`, run twice: stable. Input and result of each fix pair format to the same text. Blocks with code behind the last line of a multi-line comment are refused, as before.

### Output questions

Both concern the new diagnostics of RH5301. The change doc holds them as entries 7 and 6.

**7 · RH5301 · Object initializer should be formatted correctly - an assignment that is misplaced and has a misplaced brace**

`Inner` starts in the wrong column, and its closing brace is in the wrong column too. By answer 3A, the misplaced member is reported on `Inner = { ... }`, and the misplaced brace on the same code.

Input:

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = new C
                {
                  Inner = {
                        P = 1
                    },
                    Q = 2
                };
    }
}
```

Before (`main`): one diagnostic, for the misplaced member; the fix lays out the whole object creation.

After, A (recommended): one diagnostic, and the same fix as today.

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = new C
                {
                  {|RH5301:Inner = {
                        P = 1
                    }|},
                    Q = 2
                };
    }
}
```

After, B: two diagnostics with the same message on the same code. The fix of one lays out the object creation, the fix of the other only the assignment.

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = new C
                {
                  {|RH5301:{|RH5301:Inner = {
                        P = 1
                    }|}|},
                    Q = 2
                };
    }
}
```

The result of the fix under A, and of Fix All under A and B:

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = new C
                {
                    Inner = {
                                P = 1
                            },
                    Q = 2
                };
    }
}
```

Why A: two identical diagnostics on one piece of code read as one reported twice, and one fix corrects both.

Requirements: RH5301-003 (its third sentence) and RH5301-004 (the last words of its second list item).

**8 · RH5301 · Object initializer should be formatted correctly - the code inside the members of a nested initializer**

Input:

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = new C
                {
                    {|RH5301:Inner = { P = 1+2,
                       Q = 3 }|},
                    Q=5
                };
    }
}
```

Before (`main`): not reported.

After the fix, A (recommended): the assignment is formatted as a whole, `1 + 2` included. `Q=5` outside it stays.

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = new C
                {
                    Inner = {
                                P = 1 + 2,
                                Q = 3
                            },
                    Q=5
                };
    }
}
```

After the fix, B: only the braces and the lines of the members change; `1+2` stays.

```csharp
class C
{
    int P { get; set; }
    int Q { get; set; }
    C Inner { get; set; }

    void M()
    {
        var a = new C
                {
                    Inner = {
                                P = 1+2,
                                Q = 3
                            },
                    Q=5
                };
    }
}
```

The neighbours on both sides, the same under A and B: the RH5301 fix of `new C { P = 1+2 }` writes `P = 1 + 2` today, and the RH5304 fix of a misplaced `L = { 1+2 }` keeps `1+2` today.

Why A: it is what the same rule's fix does for the same braces behind `new`.

Requirements: RH5301-004 (its first sentence and its second example pair). B also needs SHARED-FIX-013 and FMT-PIPE-035, with the members as the parts.

### Internal choices

- Cases that follow an answered pattern, for the lead to record:
  - An initializer assigned to an index (`[0] = { ... }`) is checked like one assigned to a member, by the reason of 1A: the same braces are judged alike.
  - An expression or closing brace of a wrapped `{ key, value }` element behind other code is reported, by the reason of 5A and 6A.
- A consequence of 5A and 6A that the batch did not show: in comma-first code (`P = 1` with `, Q = 2` on the next line), a member or element in its column behind the comma is now reported, because the comma is code. The answer's wording covers it. `initializer-leading-comma.md` calls comma-first a style people write, so the change doc shows it in entries 3 and 4, and the lead may want to name it in the batch.
- The first-code condition is part of SHARED-INIT-001, which all three rules use, and the conditions of RH5303-002, RH5304-002, and SHARED-INIT-002 about sharing a line with a brace or an earlier element follow from it and are removed. Alternative: one requirement per rule, which states it three times.
- RH5301-005 is a requirement of its own, because its reason differs from that of RH5301-001.
- No requirement of RH5301 withholds the fix. SHARED-FIX-017 and SHARED-FIX-010 already do, and they match what the maintainer was told: with members on lines of their own, `P = 1, // one` keeps the fix, run with the RH5111 and RH5301 fixes. The fix is withheld where the commented line has to be split, such as `Inner = { P = 1, // one`.
- SHARED-INIT-003 is unchanged. Before C# 11, an assigned initializer inside a non-verbatim interpolation cannot span lines, so RH5301-005 already covers it.
- Only the RH5301 rule page changed. The RH5304 page already says "within object initializers", and the RH5303 page already asks for one entry per line. The nested layout stands under *How to fix it*, outside the *Violation* and *Correction* blocks, which the documentation tests run.
- No diagnostic or code-fix text changed.
- The unreachable recursion in `FindFirstComplexElementMisalignment` (decision 3) needs no spec change.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2052

### Changed requirements

RH5301-001 to RH5301-005, as listed under #1271: they cover the three shapes of the issue, `Items = { }`, `Inner = { X = 1 }`, and `Headers = { ["a"] = "b" }`. With answer 1A, the issue is a duplicate of #1271 in mechanism.

### Examples for the tests

The second and third block of RH5301-001, which hold the three shapes misaligned and laid out correctly.

### Examples checked

See #1271.

### Output questions

_None_ beyond questions 7 and 8.

### Internal choices

- The issue's preferred layout, with the closing brace under the member name, is not followed (decision 4); the change doc names it under *Alternatives considered*.
- No new rule and no widened RH5304: RH5301 names the construct.

### Follow-up candidates

_None._

## Whole run

- `scripts/test.sh --project architecture`: 374 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, because no test covers RH5301-005 yet.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"`: 7 passed.
