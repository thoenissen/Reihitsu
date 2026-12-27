Role: spec author
Commit: f7a3384
Verdict: spec written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. This amends the draft for decisions 12 to 14; nothing else changed.

## Changed requirements
- SHARED-DOC-010 — A summary without text — changed: how the value of an attribute is judged (decisions 13 and 14)
- RH8031-002 — An extension declaration whose summary has no text is reported — clarified: one example for decision 12. RH8031-001 already states the rule by its cause, and RH8031-003 needs no change
- Change doc, entry 2 of *Visible output changes*, the neighbour about `<Include>`, and *What counts as text* under *Decisions*: the three decisions, recorded as following from the maintainer's answer

## Examples for the tests
- SHARED-DOC-010: classes `AF` to `AI` (reported), `AJ` and `AK` (not reported), and `G`, `H`, and `I` of the example with `docs.xml`; through SHARED-DOC-014 also for RH8104, RH8106, and RH8111
- RH8031-002: `extension(decimal)`; and `<summary>&#x200B;</summary>` brought in the same way, as in entry 2 of the change doc (`long`)
- Not in an example: `<see cref="::"/>` has text, because the compiler writes `cref="!:::"` and the editor shows `::`

## Examples checked
- `scripts/compile-fixture.sh` on every C# example of SHARED-DOC-010 and RH8031-002 and on the inputs of entry 2: 11 of 11 compile.
- `scripts/apply-fix.sh --diagnostics-only RH8030` on the same files: 0 parse errors, 0 analyzer failures.
- A scratch program outside the repository, with a resolver that loads `docs.xml`, ran RH8030, RH8031, and RH8205 of the merge base with `main` (efa8bef) and of f7a3384 on them, LF and CRLF with equal results.
  - Merge base: every *Before* cell of entry 2 for these rules matches. This also runs what `10-spec-checker.md` had only read: RH8031 did not report `<Include>` with `<para/>` or `&#x200B;`.
  - f7a3384: every other example matches. Four reports of decision 13 are missing, because its code is not built: `AG` and included `G` in SHARED-DOC-010, `Z` and included `F` in entry 2.
- The same setup printed what the compiler writes and what Roslyn's tooltip formatter of SDK 11.0.101 shows:

| Written, and the same in an included file | Compiler writes | Tooltip |
|---|---|---|
| `<see cref=""/>`, `<see cref=" "/>` | `cref="!:"` | empty |
| `<see cref="T:"/>`, `<see cref="X:"/>` | unchanged | empty |
| `<see cref="Nope"/>` | `cref="!:Nope"` | `Nope` |
| `<see cref="::"/>` | `cref="!:::"` | `::` |
| `<see xmlns:x="urn:x"/>` | unchanged | `urn:x` |
| `<see xmlns=""/>` | unchanged | empty |
| `<paramref cref=""/>` | `cref="!:"` | `!:` |

- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions
_None._

## Internal choices
- Decision 13 is stated by its cause: the prefix of a `cref` does not count, whatever its first character is. So a written `<see cref="T:"/>` is reported as well. It is not reported on `main` or on the branch today, decision 13 does not name it, and the tooltip is empty in the same way. The change doc lists it (`Z`); list it in the PR. Alternative: only `!:`, which leaves the same empty tooltip unreported.
- The prefix does not count on any element, `<paramref>` included, although the tooltip shows the bare `!:` there: that is the compiler's mark and not a text, and a written and an included element then agree. Alternative: only `<see>`, `<seealso>`, and `<a>`.
- For the implementer: a written value has its prefix only where the parser reads it as an `XmlTextAttributeSyntax` (`T:`, `T: `, `T:A`, `&#84;:`). It reads ``, `:`, `::`, and `Nope` as an `XmlCrefAttributeSyntax`, and the compiler writes `!:` in front of those. Removing the first two characters of a written `::` would be wrong.
- The rule pages stay as they are: only corner cases change.

## Follow-up candidates
_None._
