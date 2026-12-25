Role: spec author
Commit: f38174f
Verdict: spec written

Batch 2 and decisions 4 to 7 are carried out; the change doc is `Accepted`. The prompt carried no suspected cause and no hoped-for verdict. `sdd/changes/2026-12/comment-that-documents-nothing.md` has the new entries 8 to 14 and answers 6 to 11.

## Changed requirements

Batch 2:

- RH8308-001, RH8308-002: a comment that documents nothing is not reported (changed)
- RH5020-001: every documentation mode; a later line of a `///` comment behind code is not reported (changed). The sentence that kept questions 2 and 3 open is gone. RH5020-003, RH5020-004: wording (clarified)
- RH5306-001: comments of every kind (changed); RH5306-002: example (clarified)
- RH5203-003: `///` and `/** */` lines move with the argument (changed)
- SHARED-AFTERBRACE-001: a comment behind the brace stays on its line (changed); SHARED-AFTERBRACE-002, RH5030-003: wording (clarified)

Decisions 4 to 7:

- SHARED-COMMENT-013, "A comment that documents nothing and starts behind code belongs to that code's line" (added). The cause, stated once; the requirements below, RH5020-001, RH5203-003, and SHARED-AFTERBRACE-001 refer to it
- SHARED-STMT-004, SHARED-STMT-006, SHARED-BRACE-002: sentences and examples, no new outcome (clarified)
- RH5101-004, RH5102-004, RH5107-004, RH5108-004, RH5109-004: withheld for the comment between the token in front of `(` and the `(` (changed)
- RH7004-004, RH7004-007: withheld for the comment behind the declaration or behind the last moved statement (changed)
- RH3103-004, RH3103-005: withheld for the comment inside the angle brackets or in front of the name (changed)
- RH3102-004: withheld for `; /// done`, and for the comment between the token in front of the `;` and the `;` (changed)
- SHARED-ORDER-009: withheld for the comment behind the moved declaration or accessor (changed)
- RH5114-003: several comments between the directives (clarified)

No rule page and no resource text changes: these are withheld fixes and corner cases.

## Examples for the tests

SHARED-COMMENT-013, SHARED-STMT-004, SHARED-STMT-006, SHARED-AFTERBRACE-001 (RH5030 and RH3208), SHARED-BRACE-002 (RH5405), SHARED-ORDER-009 (RH7102), RH8308-002, RH5020-001, RH5306-001, RH5306-002, RH5203-003, RH5101-004, RH5102-004, RH5107-004, RH5108-004, RH5109-004, RH7004-007, RH3102-004, RH3103-005, RH5114-003; change doc entries 8 to 14. The examples `02-spec-author.md` lists stay valid.

Beyond the examples:

- RH5020-001 needs its cases in the mode `None` as well as `Parse`.
- SHARED-BRACE-002 needs RH5406 with a body over several lines below `if (b) /// head`: no fix on `main`, fixed with `//`.
- `SHARED-COMMENT-013` needs a tagged test; until then one architecture test fails (below).

## Examples checked

- `scripts/compile-fixture.sh` on the 49 new or changed C# blocks: all compile.
- `scripts/apply-fix.sh`, with and without `--diagnostics-only`, on each changed rule's examples as written and with the comments rewritten to `//` or `/* */`. The columns of the rewritten inputs differ only by the longer delimiter.
  - Withheld already on `main`, as written: RH5101, RH5102, RH5107, RH5108, RH5109, RH3103, RH7102, and RH7004 with the comment behind the declaration above a statement or behind the last statement. Rewritten, each gets a fix; RH5108's sample as a whole does not, because it holds other withheld cases.
  - Still fixed on `main`, to be withheld: RH3102 `; /// done` and `; /** done */`, and RH7004 with the comment behind a declaration that ends its block.
  - Rewritten input gives the stated output: SHARED-AFTERBRACE-001 (RH5030, RH3208), SHARED-STMT-004 and SHARED-STMT-006 (RH5002), SHARED-BRACE-002 (RH5405), RH5114-003, and the reports of RH5306.
  - RH5203-003 and SHARED-COMMENT-013 match except where a second `///` line follows a comment behind code: two `//` lines are two comments there. `scripts/format.sh` keeps those `///` lines with the first one, as the examples show.
  - RH8308 has no ordinary twin. On `main` it reports the comment that documents `_b`, as the example marks, and the three others the answer removes.
  - RH5020-001's new example: the reports below `// three`, `/** five */`, `/// seven`, and `/// ten` match the rewritten input, and the formatter puts its blank line above the same comments. I did not run the mode `None`; its reports are those of `02-spec-author.md`.
- *Before* in the change doc: entries 11 and 13 (RH5405) equal the output on `main`. The blocks marked `·` in entries 12 and 13 are written from observed runs of the same shapes.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` names SHARED-COMMENT-013, which has no test yet. I changed one sentence of the change doc after this run, no spec.

## Output questions

_None._

## Internal choices

For the lead to record:

- **RH5306, two more positions.** A comment in front of `[` on its own line, or behind `]` on its line, is not reported either. RH5306-001 already named both positions for every comment, and answer 4A's reason gives the same. `main` reports them. A comment behind `is` on its line stays reported.
- **Later `///` lines in the RH5203, RH5030, and RH3208 fixes.** They stay with the comment behind the comma or brace, by the reason of answer 3A and as the formatter keeps them. On lines of their own above an argument, every `///` line moves.
- **RH7004 behind a declaration that ends its block is withheld.** `main` offers a fix that puts the comment behind the new `}`, against RH7004-004. Decision 5 names RH7004 without this case; one cause now covers both. Alternative: carry the comment to the header, which needs more code.
- **The ordering refusal is in SHARED-ORDER-009, not in RH7102.** RH7103, RH7107, RH7108, and RH7109 are withheld on `main` for the same comment. It also holds when the comment documents the next member; that is today's behavior.
- **New requirement SHARED-COMMENT-013** instead of one sentence in each spec. Alternative: extend SHARED-COMMENT-012, which decides something else.

From `03-skeptic.md`, taken: the tearing and the withheld fixes by their cause, RH3102, SHARED-AFTERBRACE-001 by its cause, RH5114 with several comments, and the neighbor of question 3. Not taken:

- RH5114 with a comment that spans lines: no text needed. The directive behind it is on another line and is not reported; a further one on that line is already fixed on `main`.
- RH7108 `/** c */ add`: not stated. I ran a one-line accessor and the member form for RH7102, both withheld; for RH7102 the `/* */` form is withheld too. The skeptic's multi-line form belongs to follow-up candidate 1 of `00-lead.md`.
- RH7501 and RH8401: unchanged, as the skeptic and answer 3 say.
- The unused `ContainsNonDocumentationCommentOrDirective` and `sdd/formatter-architecture.md`: the implementer's, together with the code.
- The RH3201 fix cells: RH3201-005 to RH3201-008 already decide them; they are test inputs.

## Follow-up candidates

- **RH3103 gives no fix for a field without a modifier below a comment.** Input: `/// <summary>D</summary>` or `// note` on the line above `Nullable<int> _a;` in a class. Output today: reported, no fix (`scripts/apply-fix.sh RH3103`). With `private` in front of the type, the comment is not in front of the name. RH3103-005 does not name the case. A (recommended): offer the fix and leave the comment line as written. B: unchanged. Damages user code: no. Corpus: no hit in `src/`; `thoenissen/Scruffy` not searched.
