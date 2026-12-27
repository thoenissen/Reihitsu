Role: spec author
Commit: b16d444
Verdict: change doc written

Change doc: `sdd/changes/2026-12/documentation-as-bound-and-rendered.md`, `Status: Draft`. It is written on the seven answers in `00-lead.md`. One output question is open (below); it does not block the draft or the other tests.

## Changed requirements

- RH8030-001 — A summary without text is reported — changed (every summary, later comments, explicit implementations)
- RH8030-002 — The diagnostic is on the summary element — changed
- RH8030-003 — An included summary without text is reported on the `<include>` element — added
- RH8031-002 — An extension declaration whose summary has no text is reported — changed
- RH8031-003 — Where the diagnostic is — changed
- RH8101-001 — An undocumented parameter is reported — changed (`__arglist`)
- RH8306-001 — The summary of a property or indexer is checked — changed
- SHARED-DOC-009 — Explicit interface implementations are not checked — clarified (exempts only from having to be documented)
- SHARED-DOC-010 — A summary without text — changed
- SHARED-DOC-012 — A parameter is documented by a top-level element with its name — changed (tag names), clarified (`name` attribute)
- SHARED-DOC-014 — A parameter, type-parameter, or return-value description without text — changed through SHARED-DOC-010, example added
- SHARED-DOC-015 — Parameter descriptions follow the order of the parameters — wording only: its coverage referred to that of SHARED-DOC-012 and now states the same names itself
- SHARED-DOC-022 — A part of a partial member is judged by its own documentation — last example changed
- SHARED-DOC-024 — Documentation tags are matched exactly — changed

RH8031-001, RH8032-001, RH8033-001, RH8104-001, RH8106-001, RH8108-001, and RH8111-001 keep their text; their verdicts change through the shared requirements.

## Examples for the tests

SHARED-DOC-010, SHARED-DOC-012, SHARED-DOC-014, SHARED-DOC-022 (last example), RH8030-001, RH8030-002, RH8030-003, RH8031-002, RH8101-001, RH8306-001, and the inputs of the change doc.

SHARED-DOC-012 has examples for RH8101 and RH8108; the change doc, entry 1, has the one for RH8032 and RH8033. An included `<PARAM>` has no example; the requirement states it.

## Examples checked

- `scripts/compile-fixture.sh` on every example of the requirements above and of SHARED-DOC-024, and on all C# inputs of the change doc (57 files): 55 compiled. The other two are older SHARED-DOC-022 examples that show one part of a partial method (CS8795, CS0759); this change does not touch them.
- `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF, with RH8030, RH8031, RH8032, RH8033, RH8101, RH8102, RH8104, RH8106, RH8108, RH8111, and RH8306 on the spec examples, compared with their marks. No parse error, no difference between LF and CRLF. For each example's own rules, the code differs from the marks only where the change doc changes the output. Marks of a rule an example is not about are left out, as in the older examples.
- The same command on the change doc's inputs gives its *Before*. The exception is every input with an `<include>`: the runner loads no included file, so *Before* is read from the analyzers. What the compiler puts in the place of an `<include>` was run in a scratch project, also for a missing file and an XPath without a match.
- The editor's texts (what a tooltip shows for `<see>`, `<paramref>`, CDATA, several summaries, and the forms of `name`) were run through Roslyn's documentation reader and formatter from the `dotnet-format` folder of SDK 11.0.101. No editor was started.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` asks for a test of RH8030-003, which the test implementer adds. The spec-structure tests pass.

The new output was not run: nothing is built yet.

## Output questions

**1 · RH8031 · Extension declarations must have summary text — an empty summary that an `<include>` element brings in**

`empty.xml` holds `<doc><summary></summary></doc>`. Input:

```csharp
/// <summary>Extensions</summary>
public static class Extensions
{
    /// <include file='empty.xml' path='doc/*'/>
    extension(string value) { }

    /// <summary>Integer values</summary>
    /// <include file='empty.xml' path='doc/*'/>
    extension(int value) { }
}
```

| Extension declaration | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `string` | RH8031 on `extension` | RH8031 on the `<include>` element | RH8031 on `extension` |
| `int` | not reported | RH8031 on the `<include>` element | not reported |

Why A: RH8030 reports exactly this on a class, and "every empty summary is reported" was the answer for both rules.

For the lead only: RH8031-001, RH8031-002, RH8031-003. Answer 4 says that every empty summary is reported by RH8030 and RH8031, but its question listed only the comments of `A`, `B`, `C`, and `E` for RH8031 and left out the included one, `G`; and RH8031-001 puts the report for `string` on the keyword. The draft keeps B for `string`, which is the unchanged requirement, and states nothing about `int`. With A, RH8031-001 to RH8031-003 and entries 2 and 3 of the change doc change, and the extension block in the include example of entry 2 is reported on the `<include>` element.

## Internal choices

- `<see>`, `<seealso>`, `<paramref>`, and `<typeparamref>` "name something" when any of their attributes has a value with text, not only `cref`, `langword`, `href`, or `name`. The editor shows the value of any attribute, so the answer's reason gives this output. Alternative: a list of attribute names.
- `<see cref="A"> </see>` is without text, because the editor shows only the blank; `<paramref name="a"> </paramref>` has text, because the editor shows the name whatever stands between the tags. Alternative: one rule for all four, which contradicts the editor for one of them.
- `<a href="…"/>` is without text. The answer's text decides it ("every other element counts by the text inside it"), although the editor shows the address. It is a row of its own in the change doc (`S` in entry 2), so the lead can point the maintainer to it.
- One diagnostic per `<include>` element, however many empty summaries it brings in: it is one place in the source, and more would repeat the same message on the same span.
- An `<include>` inside an element of malformed documentation is judged as if the XML around the element were well-formed, following SHARED-DOC-025: the verdict on a written element does not depend on the XML around it. An element whose own XML is malformed and that holds an `<include>` is left uncovered.
- RH8102 and RH8109 for the forms of `name` in answer 2 stay uncovered, as before, because the answer's list of rules is complete. RH8102 reports none of them today (run); RH8109 reads the name with the same code (read, not run).
- An included `<param>`, `<typeparam>`, or `<returns>` without text stays unreported by RH8104, RH8106, and RH8111: SHARED-DOC-027 has them check the comments of the declaration, and the issue asks only for the summary.
- RH8030-003 is a requirement of its own, because its location has its own reason.
- No rule page changes. The pages of RH8030, RH8031, RH8104, RH8106, and RH8111 already ask for text, those of RH8032 and RH8033 for the exact name, and the remaining changes are corner cases.

## Follow-up candidates

_None._
