Role: spec author
Commit: 5430241
Verdict: #1775: change doc written; #1961: nothing to write; #1957: nothing to write

The full draft on the maintainer's answers to batch 1 (Q1 = B, Q2 = A, recorded in `00-lead.md`). The prompt carried no intended fix or verdict beyond the answers; the internal choice it asked for (one statement in SHARED-FIX-007) is my own recommendation from `01-spec-author.md`.

## thoenissen/Reihitsu#1775

### Changed requirements

- SHARED-FIX-007 — The changed code is laid out as the formatter lays it out — changed: the *Shared line* bullet now states, once, for every fix that formats the changed member or code inside it, four conditions: *Sharing a line* (both tokens of the gap on one line of the text, whitespace and comments allowed; a list separator such as an enum comma belongs to no member; a gap whose only line break lies inside a multi-line comment is left unspecified), *The line begins with a member* (moved from RH3202-002/RH5417-003, unchanged in substance), *Where the separated code starts* (the whitespace at the start of the changed member's line, as written, a tab included — today's helper behavior, now written down), and *A comment in the gap* (new: the line break goes where the trivia the token in front owns ends and the trivia the token behind owns begins). Two new examples (RH3202: `/* c */` behind and in front; `/** c */` in Parse mode). Why extended. Header `Uses` gains SHARED-ATTR-026 and SHARED-GETONLY-008.
- SHARED-ATTR-026 — The separate-line fix separates the member from a member on its line — added (`sdd/specs/shared/attribute-targets.md`, placed after SHARED-ATTR-008; ledger updated). Answer 1B: every line the attribute-placement fix starts between the member and a sibling gets SHARED-ATTR-008's depth indentation in spaces, on both sides, whatever the line's whitespace and whatever the line begins with. Header `Uses` gains SHARED-FIX-007.
- SHARED-GETONLY-008 — The fix and a member that shares its line — changed: the first paragraph refers to SHARED-FIX-007's conditions; the withholding now covers only a gap whose only line break lies inside a multi-line comment (today's behavior for that class, unchanged); a gap on one line no longer withholds. Examples: `/* c */` and `/** c */` gaps now fixed; new one-line-type-with-comment example (fix offered, members stay); multi-line example still withheld. `Uses` drops RH3202-002 and RH5417-003.
- RH3202-002 — clarified: the restated condition replaced by a reference to SHARED-FIX-007; examples unchanged.
- RH5417-003 — clarified: same.
- RH5110-006 — reference only: refers to SHARED-FIX-007 instead of RH3202-002/RH5417-003; `Uses` drops those two IDs.
- Change doc: `sdd/changes/2026-12/shared-line-break-owner.md`, `Status: Draft`.
- Rule pages: none changed. Each change is a corner case of a fix (shared line, comment in the gap) that no page describes (`create-rule-doc`: normal case only).

### Examples for the tests

SHARED-ATTR-026 (four examples: off-depth spaces, tab, type on one line, comment gap — RH5511), SHARED-FIX-007 (the two new RH3202 examples; the existing RH5417 shared-line example), SHARED-GETONLY-008 (RH3209: one-line type with comment, `/* c */` gap, `/** c */` gap, multi-line gap withheld). The code fixes whose results change, for tests beyond the examples: RH5505, RH5507, RH5509, RH5511, RH5513, RH5515, RH5517, RH5519, RH5521, RH5525 (attribute placement; the issue names RH5511, RH5513, RH5517 under LF and CRLF, spaces and tabs), and for the comment gap RH2001, RH3202, RH3203, RH3205, RH3206, RH3207, RH3208 (member only), RH3209, RH3210, RH5110, RH5111, RH5113, RH5401, RH5404, RH5408, RH5412–RH5416, RH5417, RH5418, RH5419. Existing tests that pin the old outputs (named in the issue): RH3202 `FixKeepsACommentBetweenTheConvertedMethodAndTheMemberBehindItAndDoesNotSeparateThem` and its mirror; the RH3209/RH3210 no-fix tests for `/* c */` and `/** c */` gaps (about `RH3209…AnalyzerTests` line 2188, `RH3210…AnalyzerTests` line 782); RH5511 tests pinning the tab case.

`scripts/test.sh --project architecture`: 281 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered`: `SHARED-ATTR-026: no test covers it`. Expected until the test implementer tags a test; every structure and consistency test passes.

### Examples checked

Fixtures outside the repository: inputs `/tmp/sa2/in/`, expected outputs `/tmp/sa2/after/` (each spec example's input and output, without the markup; `AAttribute` declared as in the examples).

- All inputs and all outputs: `scripts/compile-fixture.sh` exit 0 (compile).
- Befores (change doc): `scripts/apply-fix.sh RH5511|RH3202|RH3209|RH5110|RH5417` on `/tmp/sa2/in/` at 5430241 (code = main 09320fb), LF and CRLF identical; the change doc's *Before* blocks are these outputs. RH3209 `comment.cs`, `doc.cs`, `oneline.cs`: `no-fix-offered`.
- SHARED-ATTR-026 examples 1–4, SHARED-FIX-007 examples (RH3202 comment, doc), SHARED-GETONLY-008 examples (comment, doc, one-line type with comment), change-doc RH5417 and RH5110 afters: `scripts/format.sh` run twice on a copy of `/tmp/sa2/after/` and of `/tmp/sa2/in/`: both idempotent, and the formatted outputs are identical file by file — the expected outputs agree with formatting the whole document (formatting also expands `{ }` bodies, inserts blank lines in front of a documentation comment, and drops the final newline; the fixes do none of that, SHARED-FIX-006). Parts the run does not change (the `[A]`/declaration lines, the member in front) match today's apply-fix output.
- SHARED-FIX-007's ownership claim: verified with a Roslyn probe (`/tmp/sa2/probe/probe.cs`, `CSharpSyntaxTree.ParseText` per `DocumentationMode`): on `int _a; /** c */ int _b; /* d */ int _c;`, `/** c */` is `MultiLineCommentTrivia` in the trailing trivia of `;` under `None`, and `MultiLineDocumentationCommentTrivia` in the leading trivia of the next `int` under `Parse` and `Diagnose`; `/* d */` is trailing trivia of `;` in every mode. `scripts/format.sh` keeps the whitespace in front of a `/* c */` it leaves behind the code (`_a;    /* c */`), matching *A comment in the gap*.
- Enum comma claim: `scripts/apply-fix.sh RH5517` on `enum E { A, [X] B, C }` gives `A, [X]` / `B, C` — the enum members are not separated.
- Unchanged existing examples (RH3202-002, RH5417-003, SHARED-GETONLY-008 whitespace and multi-line cases) were not re-run; their text is unchanged.

### Output questions

Both cases below are written into the spec and the change doc as following answer 2A (the answered pattern); the lead decides whether the answer covers them and records it. If it does not, the named sentence and example come out until answered. Non-blocking for every other case.

**a · RH3202 (every shared-line fix) · a documentation comment in the gap, where the document is parsed with documentation comments**

Input: `int _a; int M() => 1; /** c */ int _b;` and `int _c; /** d */ int N() => 2;` in `class C`. Real output (main): `} /** c */ int _b;` on one line; `int _c; /** d */ int N()` with the body under column 12. RH3209 with `/** c */`: no fix. Touches SHARED-FIX-007, SHARED-GETONLY-008.

Reading (i), recommended and written — the comment goes with the token that owns it, as formatting the document does (2A's stated reason):

```csharp
    }
    /** c */ int _b;

    int _c;
    /** d */ int N()
```

Reading (ii) — the literal wording "stays behind the code in front of it":

```csharp
    } /** c */
    int _b;

    int _c; /** d */
    int N()
```

(ii) is not final: formatting the document then moves `/** c */` onto `_b`'s line (checked with `scripts/format.sh`). Where the document is parsed without documentation comments, both readings give (ii).

**b · RH3209/RH3210 · a comment in the gap on a line that does not begin with a member**

Input: `class C { private int _value; /* c */ public int A { get => _value; } }` inside `namespace N`. Real output (main): no fix. Touches SHARED-GETONLY-008.

Reading (i), recommended and written — a comment gap is a gap like whitespace, so the fix is offered and the members stay, as they do without the comment: `class C { private int _value; /* c */ public int A => _value; }`. Reading (ii) — keep the fix withheld for this case: the diagnostic stays without a fix.

### Internal choices

- The conditions are stated once in SHARED-FIX-007 (*Shared line*), with RH3202-002, RH5417-003, SHARED-GETONLY-008, and RH5110-006 referring to it (alternative: keep four restatements). This also writes down, as a clarification, the column rule (*Where the separated code starts*) that the helper applies today for every caller.
- Answer 1B is a new requirement, SHARED-ATTR-026, rather than an extension of SHARED-ATTR-008 (alternative: widen SHARED-ATTR-008). SHARED-ATTR-008 is about the gap behind the list; the separation from a sibling is a second decision with its own reason. SHARED-FIX-007 names SHARED-ATTR-026 as the exception for the attribute fixes.
- *A comment in the gap* is stated by its cause — the boundary between the trivia the two tokens own — with comment kinds only as explanation.
- A gap whose only line break lies inside a multi-line comment is left as it is: SHARED-GETONLY-008 keeps withholding RH3209/RH3210 (today's specified behavior), and SHARED-FIX-007 carries a coverage sentence leaving it unspecified for the other fixes (alternative: decide it here; it is the open subject of thoenissen/Reihitsu#2074, see below).
- The issue text recommended option A for its question; the maintainer chose B, which the draft follows.

### Follow-up candidates

**Extend thoenissen/Reihitsu#2074 (not a new issue) · every shared-line fix · a multi-line comment in the gap**

Input: `int _a; int M() => 1; /* c` ⏎ `        d */ int _b;` (RH3202), and the RH3209 example under SHARED-GETONLY-008 with `/* a` ⏎ `b */`. Real output (main): RH3202 converts `M` and leaves `} /* c` ⏎ `        d */ int _b;`; RH3209 offers no fix; the formatter leaves `d */ int _b;` (as #2074 reports). Why it looks wrong: SHARED-COMMENT-012 says a token behind `*/` does not start its line, while the fixes and the formatter keep the member there. Requirements: SHARED-FIX-007, SHARED-GETONLY-008, FMT-BREAK-007, SHARED-COMMENT-012. Readings: (i) separate — `d */` ⏎ `    int _b;`, and RH3209 offered with the same result; (ii) keep the member behind `*/` (today for RH3202 and the formatter) and offer RH3209 without separating. Recommendation: decide together with #2074, whose formatter side is the same question; the issue manager adds this fix-side input to #2074.

## thoenissen/Reihitsu#1961

Nothing to write: SHARED-FIX-002 decides it (`01-spec-author.md`). The full draft does not change that.

## thoenissen/Reihitsu#1957

Nothing to write: SHARED-FIX-006 and SHARED-FIX-008 decide it (`01-spec-author.md`). The full draft does not change that.

## Whole run

- Files: `sdd/changes/2026-12/shared-line-break-owner.md` (new), `sdd/specs/shared/code-fixes.md`, `sdd/specs/shared/attribute-targets.md`, `sdd/specs/shared/get-only-expression-bodies.md`, `sdd/specs/analyzer/RH3202.md`, `sdd/specs/analyzer/RH5417.md`, `sdd/specs/analyzer/RH5110.md`, `sdd/specs/requirement-ids.txt` (SHARED-ATTR-026).
- Lane: the change doc widens the run to behavior-change (the lead records it).
