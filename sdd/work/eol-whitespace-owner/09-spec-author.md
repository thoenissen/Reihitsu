Role: spec author
Commit: 72b45f2
Verdict: spec written

Repair round 1, decision 11 only. The prompt carried the auditor's suggested change as a suggestion; the text below is derived from FMT-STRUCT-021, -026, -028, and -031 themselves. Nothing else was carried in the prompt that had to be ignored. The switch-case brace phase (decision 10) is not touched.

## Changed requirements

- FMT-CLEAN-010 — The cleanup phase alone removes whitespace in front of a line break in the pipeline — clarified: a new paragraph states that whitespace a structural requirement removes together with a token the phase removes is not decided by FMT-CLEAN-010, also where the output gap holds a line break; the requirement that removes the token decides it. The boundary is stated by cause (the removed token's own trivia, and the whitespace the removal takes from the gap in front of it); the named cases are explanation: `=>` (FMT-STRUCT-026), the declarator `,` of the field split (FMT-STRUCT-021), the attribute `,` of a list split (FMT-STRUCT-028), and the whitespace behind a closing brace or a comment in front of a semicolon on a later line (FMT-STRUCT-031, auditor members 4 and 5). Whitespace in a gap whose tokens all stay remains decided by FMT-CLEAN-010. An example shows both sides of the condition (`}   ` + line break + `;` vs. `}   ` with no semicolon). The MUST is unchanged; this writes decision 9's reading into the text and covers member 5, which decision 9's reading did not.
- Header: `cleanup.md` Uses gains FMT-STRUCT-021, FMT-STRUCT-026, FMT-STRUCT-028, FMT-STRUCT-031.

FMT-STRUCT-031, FMT-STRUCT-026, FMT-STRUCT-021, and FMT-STRUCT-028 are unchanged: each already states its removal, and none now contradicts FMT-CLEAN-010.

## Examples for the tests

FMT-CLEAN-010's new example (phase-level: structural output ends `D`'s brace line with `}`, keeps the three spaces behind `E`'s brace; final output has none). Optional: the code already behaves so; the test implementer decides whether a phase-level test is worth adding.

## Examples checked

- FMT-CLEAN-010 new example: `/tmp/sa09/ex/Ex.cs` (with three spaces behind each brace); `scripts/trace.sh --passes 1` shows StructuralTransformPhase turning `}   ` / `;` into `}` and leaving `}   ` of `E`, which CleanupPhase removes. `scripts/compile-fixture.sh /tmp/sa09/ex`: compiles.
- Field-split comma and attribute-split comma: `/tmp/sa09/at/At.cs`; trace shows `private int _a,   ` / `_b;` -> `private int _a;private int _b;` and `[Serializable,   ` / `Obsolete]` -> `[Serializable][Obsolete]` in the structural phase, the line-break phase then writing the line breaks. Compiles.
- `scripts/test.sh --project architecture`: 282 passed, 0 failed.

## Output questions

_None._ Spec text only; no output changes.

## Internal choices

- The carve-out is placed in FMT-CLEAN-010 (the requirement that would otherwise contradict), not as a back-reference in each structural requirement. Alternative: a sentence in FMT-STRUCT-031 pointing to FMT-CLEAN-010; not needed, since FMT-STRUCT-031 already states its removal.
- The boundary includes FMT-STRUCT-028's attribute comma, which the auditor did not list but which has the same cause (dropped with the comma, line break written later by FMT-BREAK-027).

## Follow-up candidates

_None._
