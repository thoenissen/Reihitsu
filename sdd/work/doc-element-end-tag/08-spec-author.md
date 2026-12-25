Role: spec author
Commit: 60476d2
Verdict: spec written

Amendment for answer 9C. 04-spec-author.md and 05-spec-author.md stay valid next to it, except where *Changed requirements* says otherwise. The change doc stays `Accepted`: every change it lists has an answer. Four new output questions are open (below). None of their cases is in the spec or the change doc, and none blocks a test of this handover; the tests of their own cases wait for the answers.

## Changed requirements

- FMT-DOC-020 — An element behind an end tag starts its own line when one of the two spans lines — added (9C)
- FMT-DOC-019 — Moved lines take the indentation of the start tag's line — changed against 04: the line is read as it is laid out, not as written. This settles item 1 of `Disputed tests or scope` in 07-implementer.md, also for elements with text between them, which 9C does not move (*Internal choices*, first entry)
- FMT-DOC-011 — clarified: text beside the tags stays; an element behind the end tag is FMT-DOC-020's
- FMT-DOC-017 — clarified: an inline element also stays directly behind an end tag
- FMT-DOC-018 — clarified: no new line in front of an element inside `<code>`
- FMT-DOC-003, -004, -012, -013 — clarified: the range they name now ends with FMT-DOC-020
- FMT-PIPE-032 — changed: nested elements follow FMT-DOC-020; the element itself and the one behind it are not moved; example added
- FMT-PIPE-037 — clarified: names FMT-DOC-020
- RH8305-004, RH8307-004 — changed: nested elements follow FMT-DOC-020; one example each
- RH8304-001 — clarified: reports two elements that are each on one line although the formatter keeps them together. The rule and its fix do not change
- SHARED-DIAG-010 — clarified: names RH8304 as an exception, because the formatter now keeps such a pair by a requirement

Change doc: item 10 is new, item 3 gains one case, item 9 refers to item 10; *What*, *Why*, *Decisions*, and *Alternatives considered* follow.

Left alone: the rule pages of RH8304, RH8305, and RH8307 and all resource texts (they stay true); RH8308 and RH8309, whose examples show pairs of elements only as analyzer input or as results of their own fixes.

## Examples for the tests

| Requirement | Examples |
|---|---|
| FMT-DOC-020 | the list (the confirmed outputs of 9C); the top level, with a one-line summary in front (`A`); only the element behind spans lines, and a start tag that spans lines; the other side, unchanged |
| FMT-DOC-019 | the last pair: a start tag on a line that an end tag moves to, with text between |
| FMT-PIPE-032 | the last pair: nested elements separated, the element and its neighbours not |
| RH8305-004 | nested elements behind each other |
| RH8307-004 | nested elements behind each other, and `<example>` behind the reported element |
| RH8304-001 | the existing example (`N`) covers the clarification |

Conditions of FMT-DOC-020 without a block of their own: elements nested in an inline element are judged like others (`<i><para>First line.⏎Second line.</para><para>Third line.</para></i>` gives `</para>` and `<para>Third line.</para></i>` on two lines); white space between the two goes; `&#32;` between them keeps the element on its line.

Existing tests:

- `DocumentationElementTagLayoutTests.ElementThatStartsBehindAMovedEndTagStaysOnItsLine` asserts the opposite of FMT-DOC-020. Its result becomes `/// </remarks>` and `/// <param name="x">` on two lines, and its name and summary change. It is the only one: the throwaway build ran every formatter test with `Documentation` or `DocComment` in its name (2272 passed, 1 failed) and the analyzer tests of the documentation rules, RH5205, and RH5404 (2511 passed). The other formatter tests were not run on it.
- `EveryRequirementOfAnEnforcedSpecIsCovered` fails until a test names FMT-DOC-020.

## Examples checked

- *After* blocks: a throwaway build of the new behavior in a separate worktree, not committed and deleted. Both new FMT-DOC-019 and FMT-DOC-020 examples and items 3 and 10 of the change doc match it and are stable on a second pass; every other example of FMT-DOC-008 to FMT-DOC-019 still gives its shown result.
- *Before* blocks of items 3 and 10: the output of `scripts/format.sh` and, for the RH8307 fix, `scripts/apply-fix.sh`, on `origin/main`.
- New examples of RH8305-004, RH8307-004, and FMT-PIPE-032, and the fix in item 10: `scripts/apply-fix.sh` on the throwaway build, LF and CRLF, match.
- `scripts/compile-fixture.sh`: all inputs and outputs of the new examples and of the questions compile.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed, the coverage test named above.

## Output questions

The blocks show the documentation comment alone.

**1 · Formatter · an element written on two lines that the formatter joins onto one, next to another element**

Input:
```csharp
/// <remarks>
/// <term>Name
/// </term><description>Text.</description>
/// </remarks>
```

Before (`main`):
```csharp
/// <remarks>
/// <term>Name</term><description>Text.</description>
/// </remarks>
```

After, A (recommended) — both elements are on one line once laid out, so they stay together:
```csharp
/// <remarks>
/// <term>Name</term><description>Text.</description>
/// </remarks>
```

After, B — `<term>` was written on two lines, so the element behind it moves:
```csharp
/// <remarks>
/// <term>Name</term>
/// <description>Text.</description>
/// </remarks>
```

Why A: the result does not depend on how an element was written that ends up on one line.

**2 · Formatter · elements without an end tag, such as `<br/>`, `<hr/>`, `<include/>`, or `<inheritdoc/>`, next to an element that spans several lines**

Input:
```csharp
/// <remarks>
/// <para>
/// First line.
/// Second line.
/// </para><br/>
/// <hr/><para>
/// First line.
/// Second line.
/// </para>
/// </remarks>
```

Before (`main`): the input unchanged.

After, A (recommended) — they count like every other element, in front and behind:
```csharp
/// <remarks>
/// <para>
/// First line.
/// Second line.
/// </para>
/// <br/>
/// <hr/>
/// <para>
/// First line.
/// Second line.
/// </para>
/// </remarks>
```

After, B — they move when they stand behind an end tag, but an element behind one of them stays, because there is no end tag in front of it:
```csharp
/// <remarks>
/// <para>
/// First line.
/// Second line.
/// </para>
/// <br/>
/// <hr/><para>
/// First line.
/// Second line.
/// </para>
/// </remarks>
```

After, C — they are left alone on both sides: the input unchanged.

Under all three, two elements that are each on one line stay together, such as `<hr/><para>Text.</para>`, and an inline element without an end tag, such as `<see cref="C"/>`, never moves.

Why A: RH8304 already treats an element without an end tag like every other one; `</summary><inheritdoc/>` is the shape it reports.

**3 · Formatter · an element that spans several lines directly behind an inline element**

Input:
```csharp
/// <remarks>
/// <b>Note</b><para>First line.
/// Second line.</para>
/// </remarks>
```

Before (`main`):
```csharp
/// <remarks>
/// <b>Note</b><para>
/// First line.
/// Second line.
/// </para>
/// </remarks>
```

After, A (recommended) — the inline element counts as text, so the element behind it stays:
```csharp
/// <remarks>
/// <b>Note</b><para>
/// First line.
/// Second line.
/// </para>
/// </remarks>
```

After, B — the inline element stays as written, but the element behind its end tag moves:
```csharp
/// <remarks>
/// <b>Note</b>
/// <para>
/// First line.
/// Second line.
/// </para>
/// </remarks>
```

The neighbours, the same under both: `</para><b>Note</b>` stays, because an inline element never moves, and `See <para>` stays, because text stands in front.

Why A: an inline element marks words of a sentence, and an element behind words stays on their line.

**4 · Formatter · the indentation of the moved element when the end tag in front of it is indented differently from its start tag**

Input:
```csharp
/// <list type="bullet">
///   <item>
///     First line.
///     </item><item>
///     Second line.
///   </item>
/// </list>
```

Before (`main`): the input unchanged.

After, A (recommended) — as the start tag of the element in front:
```csharp
/// <list type="bullet">
///   <item>
///     First line.
///     </item>
///   <item>
///     Second line.
///   </item>
/// </list>
```

After, B — as the end tag it stood behind:
```csharp
/// <list type="bullet">
///   <item>
///     First line.
///     </item>
///     <item>
///     Second line.
///   </item>
/// </list>
```

Under both, the first `</item>` keeps its place, because its element already has each tag on a line of its own.

Why A: the two start tags stand under each other.

For the lead, not part of the questions:

- All four touch FMT-DOC-020 only. The answer adds a sentence and an example there, and a change-doc item where the output differs from `main`: 1B, 2A, 2B, 3B, and both options of 4.
- 9C decides none of the four: "spans several lines" and "fits on one line" are both true of `<term>` in 1; "another element's end tag" and "the element before it" differ in 2; "inline elements are not affected" says nothing about their neighbour in 3; the confirmed outputs hold only end tags indented as their start tags, so 4 is open.
- Tests to hold back: a pair with an element that is joined, with an element without an end tag, with an inline element in front of a laid-out element that spans lines, and with a differently indented end tag in front.
- Occurrence: a search of `src/` for an end tag directly followed by a start tag in a `///` line found no pair at all; Scruffy not searched.

## Internal choices

Cases that follow an answered pattern, for the lead to record:

- The indentation of an element that starts behind a moved end tag with text between (`Second line.</note> and <note>First line.`): its lines take the indentation the line has once laid out. Reason of 4A: the end tag stands under its start tag; read as written, it would stand under nothing. The confirmed outputs of 9C show the same for `Third.`. ae57c08 reads the line as written, so this changes the implementation as well. Change-doc item 3.
- `<summary>Total</summary><remarks>Remarks</remarks>`: `<remarks>` moves in the same run, because the summary spans three lines once laid out. Judged as written, the element would move only in the second run, which FMT-PIPE-004 forbids. Change-doc item 10.

Choices:

- A character reference between two elements, `&#32;` included, keeps the element on its line, as today, although RH8304 counts it as white space. Alternative: move it. Reason: it is text the author wrote; the class is rare.
- An element whose start tag alone spans lines counts as spanning several lines. Alternative: count the content only. Reason: 9C speaks of the element.
- FMT-DOC-020 is a requirement of its own. Alternative: a condition of FMT-DOC-011. Reason: another decision with its own reason.
- The fixes of RH8305 and RH8307 do not move the reported element or the one behind it. Alternative: move them. Reason: SHARED-FIX-006; RH8304 owns that correction.
- SHARED-DIAG-010 names the RH8304 exception. Alternative: only RH8304-001 states it. Reason: the other exceptions stand there, and RH8304 lists SHARED-DIAG-010 under `Uses`.

## Follow-up candidates

- **The RH8304 fix drops the indentation behind the `///`.** For `///   </summary><remarks>Remarks</remarks>` it writes `/// <remarks>Remarks</remarks>` (RH8304-004, run on this branch), while the formatter now writes `///   <remarks>Remarks</remarks>`. Formatting the fix's result leaves it. Readings: keep the fix (as today), or give the element the indentation of the element in front (recommended). Damages no user code; no corpus hit in `src/`, Scruffy not searched. By the follow-up filter: `register`.

No others beyond those of 04-spec-author.md.
