Role: spec author
Commit: 14b7052
Verdict: change doc written

This handover replaces `01-spec-author.md`. It carries decisions 1, 2, and 4 of `00-lead.md`. Change doc: `sdd/changes/2026-12/comment-tail-member-fixes.md` (Draft; its title is now "The member fixes are withheld where only a comment that spans several lines separates two members"). No rule page changes: the fix is withheld for a corner case, which `general-notes.md` covers.

## Changed requirements

All against `origin/main`.

- SHARED-FIX-020 — Where only a comment that spans several lines separates two members, the member fixes are withheld — added
- SHARED-FIX-007 — The changed code is laid out as the formatter lays it out (*Sharing a line*) — changed: points to SHARED-FIX-020 for a gap whose only line break lies inside a comment
- SHARED-ATTR-026 — The separate-line fix separates the member from the member behind it — changed: points to SHARED-FIX-020; its duplicate example is removed, and the sentence that pointed to a missing example now refers to SHARED-FIX-007
- SHARED-ATTR-032 — The separate-line fix breaks the line in front of the list — changed: "a documentation comment does not withhold it" excepts SHARED-FIX-020
- RH5111-005 — A comment or directive around the operator keeps the report and withholds the fix — changed: its "offered otherwise" excepts SHARED-FIX-020 for a property declaration
- RH5113-005 — The fix is offered for a declaration that holds a shape the formatter refuses — changed: SHARED-FIX-020 withholds it
- SHARED-GETONLY-008 — The fix and a member that shares its line — clarified: its second paragraph refers to SHARED-FIX-020 and keeps only the precedence over SHARED-GETONLY-003 and SHARED-GETONLY-005; behavior unchanged

## Examples for the tests

- SHARED-FIX-020, all ten examples.
- The change doc's sections 1 to 5 hold one input for each affected rule, side, and comment kind; section 6 holds the neighbours that stay.
- SHARED-GETONLY-008: unchanged examples; the existing tests tagged with it stay valid.

Existing tests with the shape, read in `Reihitsu.Analyzer.Test`: none was found that expects a fix SHARED-FIX-020 withholds. The search was a text search for code behind a `*/` in the test classes of the affected rules, and not every hit was opened. Three pin the side that stays offered: `VerifyCodeFixIndentsCorrectlyWhenLineBeginsInsideMultiLineComment` (RH5511, a comment that starts a line of its own), and the two `FixKeepsTheClosingBraceOfATypeThatStartsBehindTheTailOfAMultiLineComment…` tests (RH5417, the comment stands between members of the list around).

## Today's outputs

`scripts/apply-fix.sh`, LF and CRLF, equal results. "Offered" means today, and that the change withholds it.

| Position and comment | Offered today | Not offered today |
|---|---|---|
| Changed member in front of `/** c⏎d */` | RH2001, RH3202, RH3203, RH3205 to RH3207, RH5110, RH5111, RH5113, RH5401, RH5404, RH5408, RH5412 to RH5419, the eleven attribute-placement rules | RH3209, RH3210, RH7101 |
| Changed member in front of `/* c⏎d */` | RH2001, RH5110, RH5111, RH5404, RH5408, RH5417 (on an accessor), the eleven, where the fix leaves the member's last line as written | the others, in every input run |
| Changed member behind `/** c⏎d */` | RH5113, the eleven | the others; RH5110 does not report |
| Changed member behind `/* c⏎d */` | RH3202, RH3203, RH3205 to RH3207, RH5111, RH5113, RH5401, RH5404, RH5408, RH5412 to RH5419, the eleven, where the fix leaves the comment's last line as written | RH2001 (in every input run), RH3209, RH3210, RH7101; RH5110 does not report |

The eleven: RH5505, RH5507, RH5509, RH5511, RH5513, RH5515, RH5517, RH5519, RH5521, RH5525, RH5527.

The last row is new: `01-spec-author.md` named only RH5113 and the eleven for the member behind the comment, which holds for `/** */` alone. It combines decisions 1 and 2, and the change doc lists it in section 5.

Offered today and after the change:

- the comment starts a line of its own (RH5113 and the eleven; the fixes that use the formatter are not offered there today, by SHARED-FIX-010);
- the opening brace of the list, or a `using` directive, in front of the comment;
- the comment stands between two other members on the changed member's lines, or between members of the list around.

## Examples checked

Every block was written to its own file outside the repository, without markup.

- SHARED-FIX-020, all sixteen blocks — `scripts/compile-fixture.sh`: all compile.
- SHARED-FIX-020, the withheld examples (four in front of a documentation comment; three behind; two in front of an ordinary comment; the type written on one line) — each fix is offered today; the change withholds it.
- SHARED-FIX-020, the other sides (RH3202, RH5113, the comment between two other members, the closing brace and the list around, RH6024) — today's result equals the output block.
- SHARED-FIX-020, Fix All — the runner applies single fixes, not Fix All; its result equals the output block except for `K`, which is fixed today.
- SHARED-ATTR-026, SHARED-ATTR-032, RH5111-005, RH5113-005, SHARED-GETONLY-008, SHARED-FIX-007 — no example's code changed.
- Change doc, sections 4 to 6 — every input compiles (`--lang-version preview` for `union`), and every *before* is the runner's result, applied rule by rule. Sections 1 to 3 are unchanged from the first draft and were not run again.
- `scripts/test.sh --project architecture` — 367 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, because no test covers SHARED-FIX-020 yet. It stays red until a test carries that ID.

## Output questions

**1 · RH5517 · Field attributes must be on their own line — enum members on the two sides of a comment that spans several lines**

Input, the changed member in front of the comment (`V`) and behind it (`X`):
```csharp
enum E
{
    [A] V, /** c
        d */ W
}

enum F
{
    W, /** e
        f */ [A] X
}

class AAttribute : System.Attribute;
```

Before (`main`):
```csharp
enum E
{
    [A]
    V, /** c
        d */ W
}

enum F
{
    W, /** e
        f */ [A]
    X
}

class AAttribute : System.Attribute;
```

After, A (recommended): unchanged from today.

After, B: no fix offered for either; the diagnostics stay.

Neighbour, the same under A and B: `[A] V, W` on one line without a comment; the fix places the list and leaves `W` behind `V,`, as today.

Why A: the fix never moves an enum member away from its neighbour, so there is no separation the comment could prevent.

Facts for the lead: the comma stands between the two members, so neither answer 2A's shape nor decisions 1 and 2 name the case. SHARED-FIX-007 (*Sharing a line*: a separator of the list belongs to no member) and the last example of SHARED-ATTR-026, both unchanged in this respect, say that enum members around a comma do not share a line, and SHARED-FIX-020 uses the same definition, so the spec as written gives A. If the lead reads those as deciding the output, the question need not be asked. Nothing in the specs or the change doc names enum members for this shape, and no test should pin them until this is settled.

## Internal choices

- SHARED-FIX-020 states the condition by its cause — two members on two lines of the text across a gap that no line break separates — in the words SHARED-GETONLY-008 used, so the condition stands once. The alternative was to keep both, one as a special case of the other.
- SHARED-GETONLY-008 stays active as a reference instead of being retired: its first paragraph and the precedence are its own.
- A comment between two other members does not withhold the fix, also where the changed member stands behind its `*/` with a member in between: SHARED-FIX-007 (*The line begins with a member*) already leaves the members there. The alternative is to withhold for every member on the comment's lines.
- An opening brace or a `using` directive in front of the comment does not withhold the fix: decision 2 withholds only where a sibling shares the comment's line.

## Follow-up candidates

_None._
