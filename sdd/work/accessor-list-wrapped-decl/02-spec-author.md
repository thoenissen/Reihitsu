Role: spec author
Commit: 985d7c5
Verdict: change doc written

Written on the maintainer's answer to the shape question (option B), as summarized in `00-lead.md` under *Maintainer answers*: behind a declaration that stays over several lines, an auto-accessor list goes on the line the declaration ends on, however it was written. Making the wrapped indexer signature itself single-line is a follow-up (Decisions taken #4), so the draft leaves the declaration's own wraps as they are.

Files:
- `sdd/specs/formatter/line-breaks.md`: FMT-BREAK-024 rewritten (first sentence, the qualifier paragraph as a two-sided list, a coverage sentence, `Why:`), plus one new example in front of FMT-BREAK-025.
- `sdd/changes/2026-12/accessor-list-wrapped-declaration.md`: new, `Status: Draft`.

No new requirement ID, no `Uses`, code-owner, or index change. The other references the new text adds (FMT-BREAK-001, -011, -012, -056) are in the same spec. No rule page changes: RH5408's reports and fix are unchanged, and no other rule page shows the shape.

## Changed requirements

- FMT-BREAK-024 — Simple auto-property accessor lists are on one line — changed. The list is on one line, starting on the line the declaration ends on (the line of the token in front of the opening brace), whether the declaration was joined onto one line by the phase or stays over several lines, and however the list was written. Two qualifiers, each with both sides:
  - **A declaration the phase joins** (FMT-BREAK-011, FMT-BREAK-056), with the existing examples.
  - **A declaration that stays over several lines**: a line break kept behind a comment or a directive (FMT-BREAK-001), or a wrap another requirement keeps, such as one parameter per line (FMT-BREAK-012). It has the new example.
  - Unchanged: the second sentence, on an accessor with an attribute, still depends on the declaration being on one line, and stays undecided for a joined declaration.
  - Newly stated as not decided: a list whose opening brace a comment, a directive, or disabled text in the gap in front of it keeps off the line of the token in front of the brace. That is item 15 of thoenissen/Reihitsu#1442, outside the run.

## Examples for the tests

- FMT-BREAK-024: the new example ("a declaration that stays over several lines"). It has four members:
  - property `P`: comment between type and name, list on the name's line, stays;
  - property `Q`: comment between type and name, list written over several lines, with an initializer, joins `Q { get; set; } = 5;`;
  - interface indexer: one parameter per line, list written on the last line, stays;
  - interface indexer: one parameter per line, list written over several lines, joins the `long b]` line.
- The code-fix result in the change doc (RH5111 on `public int // c⏎Q { get; set; } =⏎5;`) changes only as a consequence. RH5111's requirements are unchanged, so the result is not a requirement example. A test of it would tag no new requirement, or RH5111's fix requirement if the test implementer judges it derived from it.
- The existing FMT-BREAK-024 examples (joined indexers, `int P⏎{ get; set; } = 5`, `int Q { get;⏎set; }`) are unchanged and must keep passing.

## Examples checked

Fixtures are under `/tmp/sa1830/ex/` (`in/`, `out/`, and `before/`, which is `in/` formatted today).

- FMT-BREAK-024 new example (`in/e1.cs` → `out/e1.cs`): `scripts/compile-fixture.sh` compiles both. `scripts/format.sh` on a copy of `in/` gives today's output: every list laid out over several lines (`before/e1.cs`). The parts other than the lists match the example's output: `P`/`Q` at the continuation column 8, `int b]`/`long b]` aligned under the first parameter, `= 5;` behind the list. The output is not built yet.
- Change doc, Formatter (`in/d1.cs`, `out/d1.cs`): both compile. Today's `scripts/format.sh` output matches the doc's *Before* byte for byte. Formatting a fixture of the same shape twice is idempotent (checked in round 01, `/tmp/sa1830/q/`).
- Change doc, RH5111 (`in/r1.cs`, `out/r1.cs`): both compile. `scripts/apply-fix.sh RH5111 /tmp/sa1830/ex/in` gives `fixed`, and the diff matches the doc's *Before* under LF and CRLF. The *After* is derived, not built.
- `scripts/test.sh --project architecture`: 282 passed.

How the code-fix list in the change doc was established: I ran `scripts/apply-fix.sh` for every RH ID with a provider in `Reihitsu.Analyzer.CodeFixes` (233 IDs) on `/tmp/sa1830/cf/`. Only RH2004, RH3209, RH4001, RH5104, RH5417, and RH5603 fixed anything there. I read their diffs: none changes the layout of the affected accessor lists. I ran every provider that names a property or an indexer on `/tmp/sa1830/cf3/`, which makes them report on the affected shapes: RH7107, RH5111, RH5113, RH7103, RH2001, RH5408, RH2004, RH3209, RH3210, RH4111–RH4114, RH5401, and RH5419. Only RH5111's result shows an expanded list that the change turns into one line. RH7107 and RH7103 keep the list layout as written. RH5113 only joins the `;`. The rest do not report there.

## Output questions

_None._ The maintainer's answer decides every visible output the change doc lists. The lead may still confirm the RH5111 result with the maintainer, since that answer did not show it. It follows from option B because the fix formats as the formatter does.

## Internal choices

- **FMT-BREAK-024 is changed in place rather than given a new requirement**: where the list goes is one decision with one reason, and a wrapped declaration is a qualifier of it. Alternative: a new FMT-BREAK-058 for the wrapped declaration.
- **The gap in front of the opening brace is stated as not decided by FMT-BREAK-024**, rather than specified. That case (`int Q /* q */ { get; set; }`, `int R // r⏎{ get; set; }`) is item 15 of thoenissen/Reihitsu#1442, where today's output, a list over several lines, is questioned. Alternative: leave the case unmentioned. I wrote the sentence because the new "line of the token in front of the opening brace" wording would otherwise read as claiming the list joins across a `//` comment.
- **The RH5111 fix's changed result goes into the change doc only**: RH5111's spec has no example of a wrapped property signature, so no spec example is stale. Alternative: add an RH5111 example.

## Follow-up candidates

1. **Formatter — a wrapped indexer signature becomes single-line** (the maintainer's wish from batch 1, recorded by the lead as a follow-up). Input:
   ```csharp
   interface I
   {
       int this[int a,
                int b] { get; }
   }
   ```
   Today, and after this run:
   ```csharp
   interface I
   {
       int this[int a,
                int b] { get; }
   }
   ```
   The maintainer's wish:
   ```csharp
   interface I
   {
       int this[int a, int b] { get; }
   }
   ```
   The candidate's question is how far this goes: only indexers, or every parameter list that FMT-BREAK-012 lays out one element per line, which methods share. The follow-up has to show both sides of that boundary (a method `void M(int a,⏎int b)` next to the indexer).
2. **RH5408 · Simple auto-properties should be single lined — a multi-line auto-accessor list behind a wrapped property signature.** This is a gap in the rule's own construct (sdd/README.md, P11), so a change to it is a behavior change of RH5408. Input:
   ```csharp
   class C
   {
       public int // c
           P
       {
           get;
           set;
       }
   }
   ```
   Today it is not reported (RH5408-002, wrapped signature; RH5408-003, comment between the signature and the list, does not apply because the comment is inside the signature). After this run, the formatter turns it into `public int // c⏎    P { get; set; }`.
   - A: report the list span and offer the fix, as for a one-line signature.
   - B: stay silent, as today.

   Recommendation A, with the diagnostic located on the accessor list, or on the declaration as RH5408-004 states. That location is the follow-up's own question.
