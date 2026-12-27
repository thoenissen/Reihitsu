Role: spec author
Commit: f1dde88
Verdict: spec written

Follow-up on `02-spec-author.md`: the three answers of batch 2 and decisions 4, 5, and 6 of `00-lead.md`. Change doc: `sdd/changes/2026-12/documentation-as-bound-and-rendered.md`, now `Status: Accepted`. This file lists only what this follow-up changed; the rest of `02-spec-author.md` holds, except its output question and its internal choice on `<a>`, which the answers replace.

## Changed requirements

- RH8030-001 — A summary without text is reported — clarified: the reason for malformed documentation, with an explicit implementation as example (decision 5)
- RH8030-003 — An included summary without text is reported on the `<include>` element — changed: `<Include>` is not reported (answer 3)
- RH8031-001 — An extension declaration without a summary is reported — changed: a summary without text that an `<include>` element brings in counts like a written one (answer 1)
- RH8031-002 — An extension declaration whose summary has no text is reported — changed: the `<include>` element is reported (answer 1)
- RH8031-003 — Where the diagnostic is — changed: on the `<include>` element, once (answer 1)
- SHARED-DOC-010 — A summary without text — changed: `<a>` with an address (answer 2), tag names in lower case with `<Include>` (answer 3), an `<include>` the compiler leaves in place (decision 4), a character is a code point (decision 6)

No ID was added or retired. SHARED-DOC-014 and SHARED-DOC-024 keep their text; they refer to SHARED-DOC-010.

## Examples for the tests

Those of `02-spec-author.md`, and the new parts of RH8030-001 (explicit implementations), RH8030-003 (`F`), RH8031-002 (the block with `docs.xml`), SHARED-DOC-010 (`X` to `Z`, `AA` to `AE`, and `D` to `F` of the block with `docs.xml`), and entries 2 and 3 of the change doc.

The row `uint` of `VerifyIncludedLaterAndMergedSummariesCount` asserts RH8031 on the keyword and changes with answer 1.

## Examples checked

- `scripts/compile-fixture.sh` on every example of RH8030-001 to RH8030-003, RH8031-001, RH8031-002, and SHARED-DOC-010, and on the C# inputs of entries 2 and 3 of the change doc: all compile.
- `scripts/apply-fix.sh --diagnostics-only` with RH8030 and RH8031 on the same files, LF and CRLF: no parse error.
- A scratch program outside the repository, with a resolver that loads the included files, ran today's RH8001, RH8021, RH8030, RH8031, RH8032, and RH8205 on the same files. The *Before* columns of entries 2 and 3 for RH8030 and RH8031, and what they say about RH8205, match. The malformed explicit implementation (`CompareTo`) is not reported.
- The same program printed what the compiler writes and what Roslyn's tooltip formatter of SDK 11.0.101 shows: the address for `<a href="…"/>` and `<a href="…"></a>`; nothing for `<a href="…"> </a>`, `<a/>`, `<img src="a.png"/>`, and `<Inheritdoc/>`; `Text` for the `<include>` of a missing file with text inside; the content of the file for `<Include>`, also for one inside an included file.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` asks for a test of RH8030-003, as before.

The new output was not run: nothing is built yet.

## Output questions

_None._

## Internal choices

- `<a>` counts for any attribute whose value has text, like `<see>`, so `<a name="top"/>` has text. The reason of answer 2 gives this one output: the tooltip shows `top` (run). Alternative: `href` only.
- An `<Include>` inside an included file counts by what it brings in, because SHARED-DOC-010 judges the content as the compiler writes it, and there it is already expanded (run). Alternative: none that the compiler's output can tell apart.
- An `<Include>` at the top level that brings in an empty summary does not document an extension declaration: RH8031 reports the keyword, as today (run). Alternative: it counts, and nothing is reported at all for that declaration.
- The included summary of RH8031 is part of RH8031-002 and RH8031-003, not a requirement of its own as RH8030-003 is, because RH8031-001 to RH8031-003 already divide what is reported from where.
- No rule page changes: the change is a corner case.

## Follow-up candidates

- **A summary or `<param>` that a top-level `<Include>`, in this casing, brings in counts for the rules that require one.** Input, with `docs.xml` holding `<doc><filled><summary>From the file</summary></filled></doc>`:

  ```csharp
  /// <Include file='docs.xml' path='doc/filled/*'/>
  public class B { }
  ```

  Today, only RH8205 reports `Include`; RH8001 is silent, and so are RH8031 for a summary and RH8032 for a `<param>` element brought in this way (run). SHARED-DOC-007 names `<include>` elements only, and SHARED-DOC-024 compares the name exactly, which reads as if RH8001 should report `B`. Option A (recommended): unchanged, because the compiler expands the element, the reader sees the text, and RH8205 reports the casing. Option B: RH8001 on `B`. It touches SHARED-DOC-005, SHARED-DOC-007, SHARED-DOC-012, and SHARED-DOC-024. It does not damage user code; no corpus hit (`03-skeptic.md` found no `<include>` in either corpus repository).
