Role: spec author
Commit: d9e0814
Verdict: #1552: spec written, change doc written; #2059: spec written, change doc written

The draft is written on the maintainer's answers 1A and 2A (`00-lead.md`, *Maintainer answers*), recorded in the change doc's `Decisions`. One change doc covers both issues: `sdd/changes/2026-12/attributed-accessor-list.md` (`Status: Draft`, depends on `accessor-list-wrapped-declaration.md`). No new requirement ID; every change is to an existing requirement. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the recorded answers.

## thoenissen/Reihitsu#1552

### Changed requirements

- FMT-BREAK-024 — Simple auto-property accessor lists are on one line — changed: the second sentence (attributed list) now says the declaration is judged as stated below it; a new bullet *The initializer does not count* (everything behind the list's `}`: `=`, value, `;`, also a line break in front of `=` that a comment keeps); a new example; the `Why:` gains the maintainer's reason.
- FMT-BREAK-032 — The attribute lists of an accessor follow its accessor list's layout — changed: the `Why:` no longer ties the decision to the initializer's join (FMT-BREAK-016) but to the lines the phase gives the declaration (FMT-BREAK-024); the first example gains `X T { [A] [B] get; set; } = new X { A = 1 };` → merged `[A, B]`, list on the line, initializer below.
- SHARED-ATTR-006 — Accessor lists of an inline auto-property stay on its line — changed: "apart from its own attribute lists and from what follows its accessor list"; an initializer over any number of lines, or behind a line break in front of `=`, does not take the exemption away; the rule judges code as written (a head written over two lines is reported even where the formatter joins it); `Why:` and example extended.
- SHARED-ATTR-014 — Accessor lists of an inline auto-property are not split — changed: the same "and from what follows its accessor list" in the second sentence; example gains a non-reported `[return: A, B]` with an initializer over two lines.
- RH5530-001 — Accessor attribute lists are on their own line — changed: the same phrase; example gains `int T { [A] get; set; } = Compute(1,⏎2);`, not reported.
- RH5531-001 — Accessor lists of a multi-line accessor list hold one attribute — changed: the same phrase.
- RH5531-002 — Accessor lists of an inline auto-property are merged — changed (example only): `[A] {|RH5531:[B]|}` reported and `[A, B]` not reported, each with an initializer over two lines.

### Examples for the tests

FMT-BREAK-024 (first of the two new examples: `P`, `U`, `V`, `W`), FMT-BREAK-032 (`T`), SHARED-ATTR-006 (`U`, `V`, `W` with RH5527), SHARED-ATTR-014 (`Q` with RH5528), RH5530-001 (`T`), RH5531-002 (`U`, `V`); and the RH5111 code-fix result in the change doc (*Code-fix results*).

An existing test asserts the old output and changes: `AutoAccessorListLayoutTests.AttributedAutoPropertyWithMultiLineInitializerIsLaidOut` (`tests/Reihitsu.Formatter.Test/Regression/LineBreaks/AutoAccessorListLayoutTests.cs`, input `public int Value { [System.Obsolete] get; set; } = 1⏎+ 2;`), whose expected output becomes the list on the property's line. I did not search the analyzer tests for further pinned reports; the test implementer does.

### Examples checked

- FMT-BREAK-024 (initializer example) and FMT-BREAK-032 (`T`): input and output each written as a file with the declarations of `X`, `A`, `B`, `Compute` appended (`/tmp/sa2/ex/e024a_*.cs`, `e032_*.cs`); `scripts/compile-fixture.sh /tmp/sa2/ex`: all compile. `scripts/format.sh` on a copy of the inputs: today's output differs from the spec's output only in the changed members (`P`, `U`, `V`, `T` laid out over several lines today; `W` matches); not built, so no second-run comparison. The initializer columns of the outputs are today's output for the same property without the attribute, its name padded to the same length (`/tmp/sa2/pad/p.cs`). As written in the spec (without the appended declarations), both examples are parsed only: `X`, `A`, `B`, `Compute` are undeclared (CS0246, CS0103).
- FMT-BREAK-024 (joined-indexer example): `/tmp/sa2/ex/e024b_*.cs`, compiles with the attribute classes appended; `scripts/format.sh` today differs only on the `long` indexer (laid out today); the `int` and `short` indexers match. Parsed only as written (CS0246 for `A`, `B`).
- SHARED-ATTR-006, SHARED-ATTR-014, RH5530-001, RH5531-002: the new members as fixtures with `A`, `B`, `Compute` declared (`/tmp/sa2/spec/{s6,s14,r30,r31}`), all compile; `scripts/apply-fix.sh --diagnostics-only` with RH5527, RH5528, RH5530, RH5531. Today: RH5527 reports `U`, `V`, `W`; RH5528 reports `Q`; RH5530 reports `T`; RH5531 reports `V`'s `[A, B]` and not `U`'s `[B]`. The spec's markup (after the change) is: RH5527 only `W`, RH5528 none, RH5530 none, RH5531 only `U`'s `[B]` — the difference is the change, not built. `W` matches today.
- Change doc *Analyzer diagnostics* *Before*: `/tmp/sa2/anall/a.cs`, compiles; `--diagnostics-only` with RH5527, RH5528, RH5530, RH5531 gives exactly the *Before* markup (RH5530 on `P`, `R`, both lists of `T`, `V`; RH5531 on `R`; RH5527 on `U`; RH5528 none).
- Change doc *Code-fix results*: `scripts/apply-fix.sh RH5111 /tmp/sa2/cf5111` gives the *Before* (LF and CRLF); the *After* is the RH5111 fix's result today on the same property without the attribute, name padded (`/tmp/sa2/cf5111p`). RH5113 (`/tmp/sa2/cf5113`) joins only the `;` and keeps the list on the line.
- The question-1 inputs of 01-spec-author.md (`S`, `T`, `R` there) were checked in that handover; the change doc's first formatter block reuses them verbatim.
- `scripts/test.sh --project architecture`: 302 passed.

### Output questions

_None._ Cases the answer does not name, each recorded in the change doc's `Decisions` (*The initializer never counts*) as following answer 1A's reason, for the lead to confirm as answered patterns (`squad/maintainer.md`) and record next to the answer:

- a line break in front of the initializer's `=` that a comment keeps (`int V { [A] get; set; } // v⏎= 1;`): the list stays on the line (today laid out);
- RH5527 and RH5528 — and every placement and list-shape rule that uses SHARED-ATTR-006/-014 for accessor lists — follow RH5530/RH5531, since the shared requirements are what change;
- RH5531 newly reports `[A] [B]` on such a property (merge direction, RH5531-002), as the formatter merges it (FMT-BREAK-032);
- the RH5111 fix result follows the formatter.

Facts for the follow-up filter, should the lead treat any as a question: none damages user code; no corpus hit (same search as 01-spec-author.md).

### Internal choices

- The attributed-list conditions stay inside FMT-BREAK-024 instead of a new requirement split off from it; alternative: a new FMT-BREAK-068 for the attributed list. Reason: the existing attributed-list tests all tag FMT-BREAK-024 and keep a correct tag; the change doc records the rejected split.
- "Initializer" is stated by cause as "what follows the list's closing brace" (the `EqualsValueClause` and the `;`), in the formatter and the analyzer requirements alike.
- Rule pages `documentation/rules/RH5527.md`, `RH5528.md`, `RH5530.md`, `RH5531.md` left unchanged: the change narrows the report in a corner case (an initializer over several lines behind a one-line attributed accessor list); the pages state the one-line exemption as a sufficient condition and stay true.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2059

### Changed requirements

- FMT-BREAK-024 — changed: the paragraph that left open whether a joined declaration counts as on one line is replaced by the two bullets *A line break the phase joins does not count* (FMT-BREAK-011, -058, -027 parameter attribute list, -056) and *A line break the phase keeps counts* (a comment-kept wrap; also the line break directly in front of the list's `{` and inside the list, which the phase does not join for an attributed list); second new example.

No analyzer requirement changes: the rules judge code as written, as SHARED-ATTR-006 now states explicitly.

### Examples for the tests

FMT-BREAK-024 (second new example: wrapped `this`, `[[A]⏎long a]`, comment-kept `short` indexer).

### Examples checked

See the joined-indexer line under #1552. RH5523's fix on `int this[[A]⏎long a] { [B] get; }` (`/tmp/sa2/cf5523`) already writes `int this[[A] long a] { [B] get; }` and compiles, so no code-fix result changes for this issue among the fixes run.

### Output questions

_None._

### Internal choices

- The *keeps counts* bullet names the line break directly in front of the list's `{` and the ones inside the list as counting, so `int P⏎{ [A] get; set; }` and `int W⏎{⏎[A] get; set;⏎}` stay laid out as today (verified with `scripts/format.sh` on `/tmp/sa2/probe/p.cs`); this is today's output, kept under answer 2A, which named only wraps in front of the list.

### Follow-up candidates

_None._

## Whole run

- Files: `sdd/changes/2026-12/attributed-accessor-list.md` (new), `sdd/specs/formatter/line-breaks-attributes-accessors.md`, `sdd/specs/shared/attribute-targets.md`, `sdd/specs/analyzer/RH5530.md`, `sdd/specs/analyzer/RH5531.md`. `requirement-ids.txt`, `specs/README.md`, code owners, and `Uses` rows unchanged.
- Code-fix results named in the change doc: RH5111 (changes); RH5113, RH5523, RH5408 checked (unchanged). Formatting the containing type through another fix gives the formatter's output; not enumerated.
- Implementation note, not a requirement: today `AccessorListLayout.Apply` keeps an attributed list only when `SyntaxNodeUtilities.IsSingleLineExcludingAttributeLists(node)` holds for the whole node, initializer included; the analyzers' "spans more than one line" is the condition SHARED-ATTR-006/-014 change.
