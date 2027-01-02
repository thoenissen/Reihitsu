Role: spec author
Commit: a0f3524
Verdict: change doc written

The draft states the confirmed rule once, in SHARED-FIX-009, and the rule for diagnostics once, in SHARED-DIAG-008. Nothing follows the options of thoenissen/Reihitsu#2589, which the maintainer's answers replace. Change doc: `sdd/changes/2027-01/code-fixes-conditional-directives.md` (`Status: Draft`). No new requirement number is used.

Five outputs are written on my recommendation and wait for an answer (*Output questions*). The tests can start for everything else.

## Changed requirements

Retired (14). Each was a special case for conditional directives that the rule now covers:

| ID | Covered by |
|---|---|
| SHARED-FIX-018, no fix changes a directive line that can be text of a string | SHARED-FIX-009: a line in excluded code always stands in one gap with a directive of its group |
| SHARED-BRACE-004, SHARED-TRAIL-004, SHARED-EMPTY-007, SHARED-ORDER-003, SHARED-ORDER-008, RH2001-010, RH2005-008, RH7301-006, RH8401-009 | SHARED-FIX-009 |
| SHARED-REGGROUP-008, RH3108-003, RH5601-005, RH5602-005 | SHARED-DIAG-008: reported now |

Changed:

- **SHARED-FIX-009** — now "A conditional directive in the checked code withholds the fix": the rule.
- **SHARED-DIAG-008** — now "A conditional directive never keeps a construct from being reported". SHARED-DIAG-010 names the five places where a rule therefore reports a shape the formatter keeps.
- **SHARED-FIX-003** — judges the loaded builds only; the condition on names in excluded code is gone. SHARED-FIX-012 (row 1.12) stays; its examples stand outside the member with the directive now.
- **SHARED-FIX-007, -008, -013, -015** — references and examples. SHARED-FIX-015 keeps today's output: a tab on a kept directive line withholds no other fix although RH5601 reports it now.
- **Moves:** SHARED-ORDER-004 takes over the definition of the spans; SHARED-ORDER-006 covers region pairs only; SHARED-ORDER-007 and SHARED-ORDER-011 read no excluded code; RH7309-004, RH7309-005, RH7102-006, RH7103-007, RH7107-005, RH7108-005, RH7109-006.
- **Names:** SHARED-CASING-007, SHARED-CASING-010, RH2001-004, RH2001-009, RH2005-001, RH2005-004 to RH2005-007. RH2005-006 and RH2005-007 keep only what the analyzed build decides.
- **RH8201-003** — the type and its interfaces instead of their files (row 1.10).
- **Diagnostics:** RH3108-001, RH5601-001, RH5602-001, RH5604-001, RH5604-005, RH5604-007, RH7207-001, SHARED-USING-009, SHARED-REGGROUP-007, RH7302-006, RH7306-005, RH7307-003, RH7311-004.
- **RH3004-007, RH3004-008, RH3004-009** — a string line that starts with `#` no longer withholds the fix.
- **Others, shortened or an offered example with a conditional directive replaced:** SHARED-ATTR-029, SHARED-BLANK-011, SHARED-BODY-001, SHARED-BRACE-002, SHARED-BRACE-003, SHARED-EMPTY-004, SHARED-EMPTY-005, SHARED-EMPTY-006, SHARED-GETONLY-007, SHARED-HEADER-004, SHARED-STMT-006, SHARED-TRAIL-002, RH3001-006, RH3201-010, RH5050-002, RH5052-002, RH5053-002, RH5104-007, RH5110-003, RH5111-005, RH5117-004, RH5118-004, RH5125-005, RH5126-005, RH5127-005, RH5129-005, RH5201-006, RH5207-004, RH5604-006, RH6002-006, RH6004-004, RH6016-004, RH7101-005, RH7101-008, RH8201-005, RH8401-004, RH8401-007, RH8401-008.
- **Reference only:** the `-004` requirements of RH7201 to RH7207, the placement requirements of RH5505 to RH5530 that cite SHARED-ATTR-029, RH7101-001, RH7102-001, RH7103-001, RH7105-001, RH7106-001, RH7107-001, RH7108-001, RH7309-002; in the formatter specs FMT-STRUCT-018, FMT-STRUCT-019, FMT-STRUCT-031, and FMT-REGION-006, with no change of output.

Kept, because they cover something else:

- Every requirement that withholds a fix for a comment or a directive of any kind in a gap (RH2001-007, RH3002-009, RH5102-004, RH5103-004, RH5105-004 to RH5109-004, RH5115-006, RH5116-006, RH5124-006, RH5124-007, RH5302-005, RH5308-005, RH5404-004, RH7501-004, SHARED-ATTR-019, SHARED-ATTR-020, SHARED-MODORDER-003, SHARED-WS-002): they still decide comments and `#pragma`, and name no case in which a conditional directive keeps the fix.
- RH7004-007 (disabled text) and RH7101-005 (disabled text): the formatter or the line rule refuses the shape itself.
- SHARED-BODY-005 and the pair rule in SHARED-FIX-003: `#pragma` and region pairs.
- RH7310-002: a region with excluded code is not empty (confirmed). RH7308-004, RH7309-002, RH7311-001: they judge what the analyzed build compiles and silence nothing because of a directive.
- SHARED-JOIN-001, SHARED-ATTR-005, SHARED-CHAIN-004, SHARED-STMT-003, SHARED-BODY-001, RH5126-002, RH5128-002, RH5408-003: silent for a comment or any directive in a gap — question 4.

`squad/failure-classes.md`: the matrix of the ordering fixes named two retired requirements; its references are updated.

## Checked code of every provider

261 rules have a code fix. The checked code follows what the fix changes, so the table gives the piece for the ordinary place of each construct. Where the same construct stands in the head of a type, the type is checked; in the head of a namespace, a file attribute list, or a top-level statement, the file; inside a using directive, the using block. Each piece counts with the gaps next to it.

| Providers | What the fix changes | Checked code |
|---|---|---|
| RH3001 to RH3006, RH3101, RH3102, RH3104 to RH3106, RH3204, RH3208, RH5001 to RH5019, RH5021, RH5026, RH5027, RH5029, RH5101 to RH5103, RH5111, RH5112, RH5115 to RH5118, RH5120 to RH5125, RH5201 to RH5203, RH5205 to RH5207, RH5301 to RH5310, RH5402, RH5403, RH5405 to RH5407, RH5410, RH5411, RH7004, RH7501 | statements and expressions | the member |
| RH3202, RH3203, RH3205 to RH3207, RH3209, RH3210, RH5401, RH5408, RH5417, RH5419, RH5511 to RH5520, RH5523, RH5524, RH5527 to RH5531, RH7101, RH7107, RH7108 | a member's head, body, accessors, or attributes | the member |
| RH5409, RH5412 to RH5416, RH5418, RH5505 to RH5510, RH5521, RH5522, RH5525, RH5526, RH7102, RH7103, RH7104, RH7109, RH7309 | a type's head, braces, attributes, last comma, or member order | the type |
| RH2004, RH3103, RH3107, RH3108, RH5105 to RH5110, RH5113, RH5126 to RH5130, RH5404, RH7105, RH7106 | a declaration's head or braces | the member or the type that is that declaration; the file for a namespace |
| RH5114, RH7201 to RH7207 | the using directives | the using block |
| RH5119, RH5501 to RH5504, RH5604, RH8402 | extern aliases, file attributes, every line ending, the file's header | the file |
| RH3201, RH5020, RH5022 to RH5025, RH5028, RH5030 to RH5032, RH5050 to RH5053, RH5104, RH5204, RH5601 to RH5603, RH6001 to RH6028, RH7301 to RH7304, RH7306, RH7310, RH8107, RH8202, RH8204, RH8205, RH8301 to RH8305, RH8307 to RH8310, RH8401 | whitespace, blank lines, comments, documentation, or region lines, in any place | the gap, where it stands between two declarations; otherwise the piece it stands in. For two region lines in two gaps, the smallest piece that holds both |
| RH8201 | a documentation comment | the gap; for an implicit implementation also the type and its interfaces |
| RH4104, RH4105, RH4115, RH4117, RH4128; RH4121 on a method | a name used in one member | the member |
| RH4106, RH4111, RH2001; every rule below for a private declaration; RH4121 on a type | a name, or the kind, of a private declaration | the type, with all its declarations |
| RH4002 to RH4006, RH4010 to RH4012, RH4101 to RH4103, RH4107 to RH4110, RH4112 to RH4114, RH4120, RH2005 | another name or accessibility | every file that can refer to the declaration |
| RH4001 | the file's name, no code | none |

## Examples for the tests

SHARED-FIX-009 (one test class per piece, and one for names), SHARED-DIAG-008, SHARED-DIAG-010, and every requirement under *Changed*. SHARED-FIX-009 should get a test per row of the table above, so that no provider decides for itself.

361 `[Requirement]` attributes in the tests name a retired requirement, so `EveryRequirementReferenceNamesAnActiveRequirement` fails until they are changed: SHARED-ORDER-008 106, SHARED-BRACE-004 61, SHARED-FIX-018 46, RH2001-010 37, SHARED-REGGROUP-008 25, SHARED-TRAIL-004 22, RH8401-009 16, RH2005-008 11, RH3108-003 9, RH5601-005 9, RH5602-005 5, RH7301-006 5, SHARED-EMPTY-007 5, SHARED-ORDER-003 4.

## Examples checked

- **New or changed before/after pairs** (`scripts/apply-fix.sh <rule> <dir>`, LF and CRLF): 38 pairs give today exactly the shown result, so their unchanged parts hold — RH3001-006, RH3004-009, RH5110-003, RH5111-005, RH5117-004, RH5118-004, RH5125-005, RH5126-005, RH5127-005, RH5129-005, RH5207-004, RH6002-006, RH6016-004, RH7101-005, RH7309-005, RH8201-005, RH2005-006, SHARED-ATTR-029, SHARED-EMPTY-006, SHARED-HEADER-004, SHARED-ORDER-006, SHARED-STMT-006, and the offered examples of SHARED-FIX-009, -012, and -015. RH5201-006 gives the shown fragment. In RH5104-007, the tool's second step differs from the single fix the example shows; not comparable.
- **Not built yet, so today differs as intended:** the withheld examples of SHARED-FIX-009 and SHARED-FIX-012, RH6004-004, RH3004-008 (`# Title`). The result shown for RH3004-008 is written by hand.
- **New diagnostics** (`--diagnostics-only`): today not reported for RH3108-001, RH5601-001, RH5602-001, RH5604-007, RH7207-001, SHARED-USING-009, RH7302-006, as intended.
- **Compile** (`scripts/compile-fixture.sh`): every example checked above and every block of the change doc compiles, except parsed only: RH6016-004 (CS0227, unsafe code), SHARED-ATTR-029 (CS0246, the attributes are not shown), RH5050-002 (CS0430, the alias is not shown).
- SHARED-USING-009 (RH7203 in front of a `#pragma`) gives the shown result as well. The mixed-line-ending example of SHARED-FIX-008 (RH5103) was checked for its diagnostic and compiles; its line endings were not run.
- `scripts/test.sh --project architecture`: 374 of 375 pass; the one failure is the test tags above.

## Output questions

Each is written into the draft on option A. No row changes the formatter.

### 1 · Every code fix: a change between two declarations

Principle: a blank line, a documentation comment, or a `#region` line stands between two declarations and inside none of them. Which code is checked for an `#if`?

- **A (recommended)** — Only the gap itself, from the code in front of it to the code behind it.
- **B** — The declaration behind the gap, with everything in it.

| Row | Input | Before (`main`) | After, A | After, B |
|---|---|---|---|---|
| 1 | RH5023 · two blank lines above a method that holds an `#if` | fixed | fixed | no fix offered |
| 2 | RH8107 · documentation of a method that holds an `#if` | fixed | fixed | no fix offered |
| 3 | RH5051 · missing blank line above a type that holds an `#if` in a method | fixed | fixed | no fix offered |
| 4 | the same rules · the `#if` stands in the gap | mostly fixed | no fix offered | no fix offered |
| 5 | RH7302 · `#region` and `#endregion` with a method between them, `#if` anywhere in the type | fixed | no fix offered | no fix offered |
| 6 | RH8402, the file's header · `#if` anywhere in the file | fixed | no fix offered (confirmed) | no fix offered |

The rows are complete: a gap holds blank lines, comments, documentation, and directives.

Row 1, input (RH5023):
```csharp
class C
{
    int _a;


    void M()
    {
#if DEBUG
        M();
#endif
    }
}
```

Row 1, after A:
```csharp
class C
{
    int _a;

    void M()
    {
#if DEBUG
        M();
#endif
    }
}
```

Why A: the fix touches neither declaration, so what an `#if` inside them does cannot matter. It is also the smallest piece that holds the change.

### 2 · Private names: an `#if` directly above the type

Two confirmed statements meet here: an `#if` directly in front of the checked piece counts, and a private field stays fixed when the `#if` stands only at the using directives. They disagree only where no namespace and no other using directive stands between the group and the type. If the code shown to the maintainer for that row had this form, the answer is B and no question is needed.

Input (RH4106):
```csharp
#if DEBUG
using System.Diagnostics;
#endif

class C
{
    private int Value;

    int Read() => Value;
}
```

Before (`main`): fixed, renamed to `_value`.

After, A (recommended): no fix offered. With `using System;` or `namespace N;` behind the `#endif`, it is fixed.

After, B:
```csharp
#if DEBUG
using System.Diagnostics;
#endif

class C
{
    private int _value;

    int Read() => _value;
}
```

Why A: the same check for every fix, without an exception for names; code with a namespace is not affected.

### 3 · Every fix that checks a type: a `partial` type

Principle: does "the type, with everything in it" mean all declarations of a `partial` type?

- **A (recommended)** — Yes, in every file.
- **B** — Only for private names; every other fix checks the one declaration it changes.

| Row | Input | Before (`main`) | After, A | After, B |
|---|---|---|---|---|
| 1 | RH7103 and the other order rules · `#if` in a method of another declaration | fixed | no fix offered | fixed |
| 2 | RH7109 · `#if` around `[StructLayout(LayoutKind.Sequential)]` on another declaration | no fix offered | no fix offered | fixed; the memory layout of a build with that symbol changes |
| 3 | RH5412 and the other fixes of a type's head · `#if` in a method of another declaration | fixed | no fix offered | fixed |
| 4 | private name · `#if` in another declaration | fixed unless the excluded code names it | no fix offered | no fix offered |

The rows are complete for the fixes that check a type.

Row 2, input (RH7109):
```csharp
using System.Runtime.InteropServices;

partial class C
{
    private int _a;
    private readonly int _c;
}

#if NET
[StructLayout(LayoutKind.Sequential)]
#endif
partial class C
{
}
```

Row 2, after B, puts `private readonly int _c;` in front of `private int _a;`.

Why A: one meaning of "the type" everywhere, and no risky fix in row 2.

### 4 · Diagnostics: an `#if` in a gap the formatter does not join

Principle: some layout rules stay silent when a comment or a directive of any kind stands in the gap they would close. Does an `#if` there have to be reported now?

- **A (recommended)** — No, as today. The reason is the comment or directive line in the gap, the same in every build, and not that another build may differ.
- **B** — Yes, for an `#if`, `#elif`, `#else`, and `#endif` only.

| Row | Input | Before (`main`) | After, A | After, B |
|---|---|---|---|---|
| 1 | RH5126 · `[A(`, then an `#if` group, then the argument | not reported | not reported | reported, no fix |
| 2 | RH5128 · the same behind the `:` of a constraint clause | not reported | not reported | reported, no fix |
| 3 | RH5101, RH5105, RH5106, RH5108, RH5113, RH5118, and every other rule about a joined gap | not reported | not reported | reported, no fix |
| 4 | RH5501 to RH5529 · between an attribute list and the code behind it | not reported | not reported | reported, no fix |
| 5 | RH3202 to RH3208 · between the `=>` and the `;`, where the group splits the expression body | not reported | not reported | reported, no fix |
| 6 | RH5001 to RH5019 · directly above the statement that needs a blank line | not reported | not reported | reported, no fix |
| 7 | the same rows with a comment or a `#pragma` | not reported | as before | as before |

Row 1 was run, the others are read from the specs. They may not be complete for single rules; the principle decides them.

Row 1, input (RH5126):
```csharp
using System;

class C
{
    [A(
#if X
#endif
        1)]
    void M()
    {
    }
}

[AttributeUsage(AttributeTargets.All)]
class A(int a) : Attribute
{
}
```

Why A: under B, an `#if` would be treated more strictly than a comment in the same place, and the author could not follow the report without removing the directive.

### 5 · Parameters: a named argument in excluded code

The confirmed rule checks a parameter in its member. A caller can also write its name, as a named argument. The draft follows the confirmed text, so this question only confirms the consequence.

Input (RH4105):
```csharp
class C
{
    public void M(int Value)
    {
    }
}

class D
{
    void N(C c)
    {
#if DEBUG
        c.M(Value: 1);
#endif
    }
}
```

Before (`main`): no fix offered.

After, A (recommended, as confirmed): fixed, `Value` becomes `value` in `M`; a build with `DEBUG` no longer compiles `c.M(Value: 1)`.

After, B: no fix offered; a parameter is checked wherever its member can be called, so one `#if` in the project withholds the fix for the parameters of every public method.

Why A: a wrongly cased named argument in excluded code is very rare, and B would take the fix from almost every parameter in a project with an `#if`.

### Decided by the confirmed answers, for the lead to record

- RH5604-007, the line ending of a kept directive line, is reported although the maintainer's list does not name it. Its reason is the one of RH5601-005 and RH5602-005, which the answer removes.
- RH3004-008: a string line that starts with `#` (row 28 of the first survey) no longer withholds the fix. Its only reason was another build, as for row 1.11.
- RH6004: an indented `#if` stays reported without a fix, since the fix changes the directive's own line. The rule has no exception for it.
- RH5604 and RH8402 check the whole file; top-level statements, file attributes, and namespace heads fall under "something outside all of these".

## Internal choices

- The rule stands in SHARED-FIX-009 instead of a new requirement. Alternative: a new number and SHARED-FIX-009 retired. No output differs.
- Both parts of the rule stand in one requirement, since they share one reason. Alternative: two requirements.
- RH2004 is checked like any change inside a declaration, not as a change of accessibility: it writes the accessibility the declaration has, and on an operator the input does not compile without it. The confirmed list names RH4###, RH2005, and RH2001.
- Every target framework of a project counts as a loaded build, so a rename that breaks one of them stays withheld (SHARED-FIX-003, *Build configurations*), as today.
- No rule page is changed. `documentation/rules/general-notes.md` says that no fix is offered where it would have to change code that another build compiles differently; that stays true, though the rule is wider now. Alternative: one more sentence there.
- The code owners are unchanged. Types that only serve retired requirements are the implementer's to delete.

## Follow-up candidates

- `squad/deferred/rename-qualification-reformats-directives-in-front.md` describes an input whose fix is withheld once this is built, and cites the retired SHARED-FIX-018. `squad/deferred/rh8201-fix-recursive-directive-search.md` describes a search that RH8201 may no longer make. Both entries should be checked when the run ends; neither is a new find.
