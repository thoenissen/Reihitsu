Role: spec author
Commit: c108330 (draft rewritten on the maintainer answers 1–10 of `00-lead.md`)
Verdict: spec written

The prompt held no intended fix, suspected cause, or hoped-for verdict. It told me what to change: rewrite the draft on the answers and add the skeptic's change-doc gaps. Everything below rests on `00-lead.md`, *Maintainer answers*, batches 1 and 2.

Files:
- `sdd/changes/2026-12/type-semicolon-removal.md`: rewritten, `Status: Accepted`, with answers 1–10 under `Decisions`.
- `sdd/specs/formatter/structural-transforms.md`: `Uses` (−FMT-INDENT-039, +SHARED-EMPTY-005), two non-goals, FMT-STRUCT-017, FMT-STRUCT-018, FMT-STRUCT-031, FMT-STRUCT-032.
- `sdd/specs/formatter/indentation.md`: `Uses` (−FMT-STRUCT-032, +FMT-STRUCT-031). FMT-INDENT-034 is back to its `main` text. FMT-INDENT-039 is retired.
- `sdd/specs/shared/empty-type-declarations.md`: `Uses` (+FMT-STRUCT-031) and SHARED-EMPTY-005.
- `sdd/specs/requirement-ids.txt`: unchanged. The three IDs stay in the ledger, and two of them are now retired.

## Changed requirements

- FMT-STRUCT-031 — A semicolon behind a declaration's closing brace is removed — added, rewritten on answer 9A.
  - The semicolon is always removed, whatever lies between it and the brace.
  - The output equals the output of the same code without the semicolon. The whitespace and line breaks directly in front of the semicolon go with it: back to the brace, or back to the nearest comment, directive, or disabled text. That includes the line break that ends a directive line or a `//` comment.
  - What stood behind the semicolon on its line follows. Blank lines behind that line stay.
  - Comments, directives, and disabled text keep their place and order. An emptied conditional group stays.
  - A `;` that is disabled text (behind `#if X` when no `X` is defined) stays.
  - An empty type loses the `;` and is then converted as it would be without it (answer 10A).
- FMT-STRUCT-032 — Trivia between the closing brace and the semicolon keeps the semicolon — issued and retired in this change.
- FMT-INDENT-039 — A semicolon kept behind a declaration's closing brace takes the brace's column — issued and retired in this change.
- FMT-STRUCT-018 — An empty body with trivia keeps its braces — changed.
  - Its clause "or between the closing brace and a semicolon that follows it" is dropped (answer 10A). Trivia behind the closing brace no longer keeps the braces.
  - The `Behind` example moved into an example of its own: `class Behind⏎{⏎} /* note */;` gives `class Behind; /* note */`.
  - The `Why` no longer names `CanConvertSafely` as the formatter's decision. The code fixes still withhold in that gap (see SHARED-EMPTY-005).
- FMT-STRUCT-017 — Empty types use a semicolon declaration — changed wording, same output. The semicolon behind the braces is now removed by FMT-STRUCT-031, and the type is converted as it would be without it.
- SHARED-EMPTY-005 — A semicolon behind the braces becomes the one semicolon — restated, same output.
  - It used to say "FMT-STRUCT-018 keeps the braces and SHARED-EMPTY-004 withholds the fix". It now states the withholding itself: no code fix is offered when a comment, directive, or disabled text lies between the closing brace and the semicolon.
  - The `Why` adds that formatting clears the diagnostic.
- FMT-INDENT-034 — reverted to the `main` text (the draft's pointer to FMT-INDENT-039 is gone).

## Examples for the tests

- **FMT-STRUCT-031, all examples, each under LF and CRLF, with a second pass:**
  - the mixed `G`/`H`/`D`/`F`/`E`/`O` example;
  - the extension block and namespace;
  - the empty types left braced (enum, comment in the body, and the C# 11 sentence);
  - the blank lines;
  - trivia between brace and `;` (`A` to `G`);
  - the namespace `/* c */ ;`;
  - the disabled-text `#if X⏎;⏎#endif` example, which stays unchanged;
  - the empty types with trivia in the gap.
- **The change doc's additional cases:**
  - `} /** c */;⏎class D`, under each documentation mode (FC-040);
  - the code-fix results: RH5110 on `class C<T>…⏎}⏎;`, on `…{ T _x; };`, and the kept-trivia case (namespace `// c` own line, and `} // c⏎;`);
  - RH5404 on `class H { class I { int _x; }; }`;
  - RH5404 on `enum E { A, B };` and on `enum E { A, B }; // note` nested in a class.
- **FMT-STRUCT-018:** both examples.
- **FMT-STRUCT-017:** the existing semicolon example. Its output does not change.

**Existing tests the change makes stale.** All are in `tests/Reihitsu.Formatter.Test/Regression/Structural/EmptyTypeDeclarationTrailingSemicolonTests.cs`, and all pin the dropped FMT-STRUCT-018 gap clause or today's kept `;`:
- `EmptyClassFollowedByASemicolonKeepsItsBracesUnderCSharp11`: braces stay, `;` goes.
- `LineCommentBetweenClosingBraceAndSemicolonKeepsTheBraces`
- `CommentOnItsOwnLineBetweenClosingBraceAndSemicolonKeepsTheBraces`
- `DirectiveBetweenClosingBraceAndSemicolonKeepsTheBraces`
- `DisabledTextBetweenClosingBraceAndSemicolonKeepsTheBraces`: the trailing `;` is a token (disabled text is `class B;`), so the input `class A⏎{⏎}⏎#if X⏎class B;⏎#endif⏎;` now gives `class A;⏎#if X⏎class B;⏎#endif`.
- `DocumentationCommentBetweenClosingBraceAndSemicolonKeepsTheBraces`: the empty type now converts.

The analyzer and code-fix tests of SHARED-EMPTY-004/-005 stay as they are.

## Examples checked

Fixtures are under `/tmp/claude-0/-home-user-Reihitsu/2083b5e5-aa85-5b57-a0a9-847b7d27495f/scratchpad/`: `cd` (all 36 change-doc blocks), `sp` (the FMT-STRUCT-018/-031 blocks), `fx10`/`fx04` (code fixes), and `dc` (the documentation comment).

- `scripts/compile-fixture.sh`: everything compiles — `cd` 36/36, `sp` 18/18, `dc` 2/2, and the code-fix "after" outputs (`fa`) 4/4.
- Change doc, every formatter "Before": `scripts/format.sh --force` on a copy of the input gives the "Before" exactly. Nine sections checked; the CLI's dropped final newline is the only difference.
- Change doc and spec, every "After", in two ways:
  - The text with the `;` removed as FMT-STRUCT-031 says (a perl rewrite) was formatted with today's code. It equals the "After" for all 9 change-doc sections and all 8 spec pairs.
  - Formatting the "After" once more leaves it unchanged, so it is stable.
- FMT-STRUCT-031, disabled-text example: unchanged under today's formatter, as stated.
- FMT-STRUCT-018: the first example is unchanged today. `class Behind⏎{⏎} /* note */;` with the `;` removed formats to `class Behind; /* note */`.
- RH5110 (`scripts/apply-fix.sh RH5110`): fixed under LF and CRLF.
  - The "Before" of the plain case and of the kept-trivia case match: `    }⏎⏎        // c⏎        ;` and `} // c⏎    ;`.
  - Each "After" equals whole-document formatting of the same text without the `;`, and it compiles.
- RH5404 (`scripts/apply-fix.sh RH5404`): fixed under LF and CRLF.
  - The "Before" of `class H { class I { int _x; }; }` matches, and so do those of `enum E { A, B };` and `enum E { A, B }; // note` (enum reported, `};` and `}; // note` kept today).
  - The "After" equals whole-document formatting of the same text without the `;`, and it compiles.
- `} /** c */;⏎class D`: unchanged today. The "After" is today's output for `} /** c */⏎class D`.
- `scripts/test.sh --project architecture`: 281/282 pass. The only failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, which names FMT-STRUCT-031 alone (no tests yet).

## Output questions

**D1 · Formatter · a documentation comment between the closing brace and the semicolon comes to document the next declaration** (consequence of answer 9A that the batches did not show; not blocking)

Input:
```csharp
class C
{
    int _x;
} /** c */;
class D
{
    int _y;
}
```

Before (`main`): unchanged. In front of the `;`, the `/** c */` documents nothing (CS1587 under `Diagnose`).

After, A (rule 9A as confirmed, drafted): the result is the output for the same code without the `;`. The comment then documents `D`.
```csharp
class C
{
    int _x;
}

/** c */
class D
{
    int _y;
}
```

After, B: keep the `;` when a documentation comment lies between the brace and the `;`. The output is unchanged.

- Requirements: FMT-STRUCT-031, FMT-PIPE-003, FMT-STRUCT-024.
- Why it may look wrong: with documentation generation on, `D`'s XML documentation changes. FMT-PIPE-003 forbids changing "what the code compiles to". The IL does not change, only the documentation output.
- The plain-comment counterpart (`// about G` in the change doc) changes only what the comment stands in front of.
- Recommendation: A. The maintainer said "always, whatever stands between". The comment keeps its text and its place behind the same brace. The shape is very rare, and B would be a special case of its own (`sdd/policy.md`, *Special cases do not grow the source*).
- If the lead reads FMT-PIPE-003 as covering documentation output, this is the one cell to ask.

## Internal choices

- **The retired IDs stay in the ledger and the spec, marked `Status: Retired in the change that added it`.** `sdd/README.md` forbids removing a ledger line, and FMT-INDENT-036 to -038 set the precedent. The alternative was deleting the never-merged IDs.
- **The empty-type code fixes keep withholding in the brace–semicolon gap.** SHARED-EMPTY-005 now states this itself instead of borrowing it from FMT-STRUCT-018. The answers decide the formatter's output only, so no fix result changes. The alternative is that the fix follows the formatter. That changes visible output and goes under *Follow-up candidates*.
- **FMT-STRUCT-031 owns the removal also for empty types.** FMT-STRUCT-017 is restated as "converted as the same declaration written without it". This matches answer 10 literally and gives one owner for the `;`. The draft's split, where FMT-STRUCT-017 removes its own `;`, would have needed a gap rule in two places. The output of FMT-STRUCT-017's existing examples does not change: I checked that `class C⏎{⏎}⏎⏎;⏎class D` still gives `class C;⏎class D`.
- **Code-fix results equal whole-document formatting.** One example is RH5110 on a class followed by `⏎    // c⏎    ;`. Once the `;` is gone, the comment is trivia of the next token, outside the node the fix formats. The change doc still shows `    }⏎⏎    // c`, as whole-document formatting gives it, per "as the formatter formats it in place" (RH5110, RH5404-003). This is an implementation risk (FC-028), not an open question. A node-level result that left `// c` at its old column with no blank line would differ from the change doc.
- **No rule page changes.** No rule reports the semicolon, and what RH5110, RH5404 and RH5412 to RH5418 report and fix does not change in the normal case.

## Follow-up candidates

- **The empty-type fixes RH5412 to RH5416 and RH5418 where trivia lies between the closing brace and the semicolon.** The fix is withheld today and stays withheld (SHARED-EMPTY-005), but the formatter now converts these. Input `class A⏎{⏎} // note⏎;`:
  - reading "withhold" (kept): reported, no fix;
  - reading "follow the formatter": the fix writes `class A; // note`, and for `class B⏎{⏎}⏎// c⏎;` it writes `class B;⏎⏎// c`.
  - By P11 this is a gap inside the rule's own construct, so the fix could follow. Recommend filing it.
- Already in `00-lead.md`, not repeated here: a blank line between two type declarations (answers 3/4); a new rule reporting the semicolon; #1959's expected `};` becomes `}`.
