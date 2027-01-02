Role: spec author
Commit: 3857598
Verdict: change doc written

The answers of batch 2, decisions 3 to 7, and corrections C1 to C5 are in the change doc, the specs, and `documentation/rules/general-notes.md`. `sdd/changes/2027-01/code-fixes-conditional-directives.md` is `Status: Accepted`. No output question is open. This file replaces the tables of 03-spec-author.md; 03 is not needed again for them.

## Changed requirements

**New in this amendment:** RH8107-008 — the fix is checked against the member it documents.

**Changed in this amendment:**

| ID | Change | From |
|---|---|---|
| SHARED-FIX-009 | a gap is defined by its cause (two neighbouring tokens of different parts, in front of the first token, behind the last one); a delegate and an extension block are types; fixes that depend on more code (RH8402, RH8107, RH8201); reach of parameters and of `partial` types; RH7104; the RH7109 gap | batch 2, 1 to 4; C1, C3 |
| SHARED-FIX-015 | a tab whose RH5601 fix SHARED-FIX-009 withholds blocks no fix; replaces the exception for kept directive lines | batch 2, 5; C4 |
| SHARED-FIX-016, SHARED-FIX-007, FMT-PIPE-035, FMT-PIPE-037 | wording that follows from SHARED-FIX-015 | batch 2, 5 |
| SHARED-DIAG-008 | silence is allowed for "every directive in the same place alike", comments no longer named; what is reported for a directive that is not conditional is reported for a conditional one | C5, decision 3 |
| SHARED-BODY-001, SHARED-BODY-005, SHARED-DIAG-010, FMT-STRUCT-007 (reason only) | a conditional group that only partly lies in the expression body is reported, without a fix | decision 4 |
| RH5604-005, RH5604-006, RH5604-007 | the smallest piece that holds the line breaks, not the whole file | C2 |
| RH8107-006 | names RH8107-007 and RH8107-008 | batch 2, 1 |
| RH6025-004 (reason only) | names the three requirements that withhold every fix | follows |
| RH7109-001 | no longer leaves a field that holds a conditional directive undecided; the analyzer has no such check and reports it today | SHARED-DIAG-008, clarification |

**All retired requirements of the run (14), unchanged since 03:**

| ID | Covered by | `[Requirement]` attributes in the tests |
|---|---|---|
| SHARED-ORDER-008 | SHARED-FIX-009 | 106 in 7 files |
| SHARED-BRACE-004 | SHARED-FIX-009 | 61 in 6 files |
| SHARED-FIX-018 | SHARED-FIX-009 | 46 in 13 files |
| RH2001-010 | SHARED-FIX-009 | 37 in 1 file |
| SHARED-REGGROUP-008 | SHARED-DIAG-008 | 25 in 5 files |
| SHARED-TRAIL-004 | SHARED-FIX-009 | 22 in 7 files |
| RH8401-009 | SHARED-FIX-009 | 16 in 2 files |
| RH2005-008 | SHARED-FIX-009 | 11 in 1 file |
| RH3108-003 | SHARED-DIAG-008 | 9 in 2 files |
| RH5601-005 | SHARED-DIAG-008 | 9 in 4 files |
| RH5602-005 | SHARED-DIAG-008 | 5 in 3 files |
| RH7301-006 | SHARED-FIX-009 | 5 in 3 files |
| SHARED-EMPTY-007 | SHARED-FIX-009 | 5 in 1 file |
| SHARED-ORDER-003 | SHARED-FIX-009 | 4 in 3 files |

361 attributes in total, counted again on this commit. They fail `EveryRequirementReferenceNamesAnActiveRequirement` until the test implementer changes them.

**All other changed requirements of the run** (from the draft, still valid):

- Shared: SHARED-FIX-003, SHARED-FIX-007, SHARED-FIX-008, SHARED-FIX-012, SHARED-FIX-013, SHARED-ATTR-029, SHARED-BLANK-011, SHARED-BRACE-002, SHARED-BRACE-003, SHARED-CASING-007, SHARED-CASING-010, SHARED-EMPTY-004, SHARED-EMPTY-005, SHARED-EMPTY-006, SHARED-GETONLY-007, SHARED-HEADER-004, SHARED-ORDER-004, SHARED-ORDER-006, SHARED-ORDER-007, SHARED-ORDER-011, SHARED-REGGROUP-007, SHARED-STMT-006, SHARED-TRAIL-002, SHARED-USING-009.
- Names and moves: RH2001-004, RH2001-009, RH2005-001, RH2005-004 to RH2005-007, RH7102-006, RH7103-007, RH7107-005, RH7108-005, RH7109-006, RH7309-004, RH7309-005, RH8201-003.
- Diagnostics: RH3108-001, RH5601-001, RH5602-001, RH5604-001, RH7207-001, RH7302-006, RH7306-005, RH7307-003, RH7311-004.
- Fixes: RH3001-006, RH3004-007 to RH3004-009, RH5110-003, RH5129-005, RH5207-004, RH6004-004, RH7101-005, RH7101-008, RH8401-004, RH8401-007, RH8401-008.
- Examples only: RH3201-010, RH5050-002, RH5052-002, RH5053-002, RH5104-007, RH5111-005, RH5117-004, RH5118-004, RH5125-005, RH5126-005, RH5127-005, RH5201-006, RH5604-006, RH6002-006, RH6016-004, RH8201-005.
- References only, no output: the `-004` requirements of RH7201 to RH7207, the placement requirements of RH5505 to RH5530 that cite SHARED-ATTR-029, RH7101-001, RH7102-001, RH7103-001, RH7105-001, RH7106-001, RH7107-001, RH7108-001, RH7309-002, FMT-STRUCT-018, FMT-STRUCT-019, FMT-STRUCT-031, FMT-REGION-006.

**Kept, because they cover something else:**

- A comment or a directive of any kind in a gap withholds the fix: RH2001-007, RH3002-009, RH5102-004, RH5103-004, RH5105-004 to RH5109-004, RH5115-006, RH5116-006, RH5124-006, RH5124-007, RH5302-005, RH5308-005, RH5404-004, RH7501-004, SHARED-ATTR-019, SHARED-ATTR-020, SHARED-MODORDER-003, SHARED-WS-002.
- The shape itself is refused: RH7004-007.
- `#pragma` and region pairs: SHARED-BODY-005 and the pair rule in SHARED-FIX-003.
- Silent for every directive in the gap (decision 3): SHARED-JOIN-001, SHARED-ATTR-005, SHARED-CHAIN-004, SHARED-STMT-003, RH5126-002, RH5128-002, RH5408-003, and in SHARED-BODY-001 the gap between `=>` and the expression.
- What the analyzed build compiles: RH7308-004, RH7309-002, RH7310-002, RH7311-001.
- SHARED-FIX-012 (confirmed row 1.12).

## Checked code of every provider

261 rules have a code fix; a script compared the table with the specs: none is missing, and only RH4105 and RH4121 stand in more than one row. The table gives the piece for the ordinary place of each construct. Where the same construct stands in the head of a type, the type is checked; in the head of a namespace, a file attribute list, or a top-level statement, the file; inside a using directive, the using block. A fix whose changes stand in several pieces is checked against the smallest one that holds all. Each piece counts with the gaps next to it.

| Providers | What the fix changes | Checked code |
|---|---|---|
| RH3001 to RH3006, RH3101, RH3102, RH3104 to RH3106, RH3204, RH3208, RH5001 to RH5019, RH5021, RH5026, RH5027, RH5029, RH5101 to RH5103, RH5111, RH5112, RH5115 to RH5118, RH5120 to RH5125, RH5201 to RH5203, RH5205 to RH5207, RH5301 to RH5310, RH5402, RH5403, RH5405 to RH5407, RH5410, RH5411, RH7004, RH7501 | statements and expressions | the member |
| RH3202, RH3203, RH3205 to RH3207, RH3209, RH3210, RH5401, RH5408, RH5417, RH5419, RH5511 to RH5520, RH5523, RH5524, RH5527 to RH5531, RH7101, RH7107, RH7108 | a member's head, body, accessors, or attributes | the member |
| RH5409, RH5412 to RH5416, RH5418, RH5505 to RH5510, RH5521, RH5522, RH5525, RH5526, RH7102, RH7103, RH7109, RH7309 | a type's head, braces, attributes, last comma, or member order | the type, with all its compiled declarations |
| RH7104 | the accessibility of a `partial` type | the type, and every file of its project |
| RH2004, RH3103, RH3107, RH3108, RH5105 to RH5110, RH5113, RH5126 to RH5130, RH5404, RH7105, RH7106 | a declaration's head or braces | the member or the type that is that declaration; the file for a namespace |
| RH5114, RH7201 to RH7207 | the using directives | the using block |
| RH5502, RH5504 | the tokens of a file attribute list | the file |
| RH8402 | the file's header | the file |
| RH5604 | every wrong line break of the file | the smallest piece that holds all of them |
| RH3201, RH5020, RH5022 to RH5025, RH5028, RH5030 to RH5032, RH5050 to RH5053, RH5104, RH5119, RH5204, RH5501, RH5503, RH5601 to RH5603, RH6001 to RH6028, RH7301 to RH7304, RH7306, RH7310, RH8202, RH8204, RH8205, RH8301 to RH8305, RH8307 to RH8310, RH8401 | whitespace, line breaks, comments, documentation, or region lines, in any place | the gap, where it stands between two parts of the file, at its start, or at its end; otherwise the piece it stands in; for two region lines in two gaps, the smallest piece that holds both |
| RH8107 | a documentation comment, right only for a `void` member | the member or the delegate it documents (RH8107-008) |
| RH8201 | a documentation comment | the gap; for an implicit implementation also the type and its interfaces (RH8201-003) |
| RH4104, RH4115, RH4117, RH4128; RH4105 on a range variable and on a parameter of a lambda, an anonymous method, or a local function; RH4121 on a method or a local function | a name used in one member | the member |
| RH4105 on every other parameter | a parameter's name | everywhere its member can be called: the type for a private member (the project's files when it is `partial`), otherwise every file that can refer to it |
| RH4106, RH4111, RH2001; every rule below for a private declaration; RH4121 on a type | a name, or the kind, of a private declaration | the type; for a `partial` type, every file of its project |
| RH4002 to RH4006, RH4010 to RH4012, RH4101 to RH4103, RH4107 to RH4110, RH4112 to RH4114, RH4120, RH2005; RH4121 on a delegate | another name or accessibility | every file that can refer to the declaration; for RH4121 on a delegate, the delegate |
| RH4001 | the file's name, no code | none |

Two corrections beyond the answers: RH5119, RH5501, and RH5503 change only the line break between two parts of the file, so they are checked against the gap and not, as 03 said, the file.

## Examples for the tests

- SHARED-FIX-009: one test class per piece, one for names, and a test per row of the table above. Inputs of 04-skeptic.md, *Breaking inputs*, whose expected results the answers settle: F1 to F3 no fix, F4 row 2 fixed.
- RH8107-008 (no covering test yet, so `EveryRequirementOfAnEnforcedSpecIsCovered` fails until it has one), SHARED-FIX-015, SHARED-BODY-001 (the group that only partly lies in the body, in both builds), SHARED-DIAG-008, SHARED-DIAG-010, RH5604-005 to RH5604-007, RH7109-001 (a `readonly` field that holds an `#if`; characterization).
- Every other requirement in the lists of changed ones above, apart from *References only*.

## Examples checked

Every new example was written to a fixture and run with `scripts/apply-fix.sh`, LF and CRLF, on today's code. All 44 fixtures, every C# block of the change doc included, compile (`scripts/compile-fixture.sh`).

| Example | Today | After |
|---|---|---|
| SHARED-FIX-009, gaps (RH8301, RH5028) | the two fixes together give the shown result | the same |
| SHARED-FIX-009, directive directly above the type (RH4106) | fixed | no fix; with `namespace N;` in between, fixed as today |
| SHARED-FIX-009, `partial` (RH4106 / RH7104) | no fix / fixed | no fix / no fix |
| SHARED-FIX-009, decided gap (RH7109) | the shown result | the same |
| SHARED-FIX-009, parameters (RH4105) | the shown result | the same |
| SHARED-FIX-015, tab next to a directive (RH6024 / RH5601) | no fix / fixed | fixed / no fix |
| SHARED-BODY-001, partly enclosed group (RH3202) | not reported in either build; with a `#pragma` pair in the same places reported, no fix | reported, no fix |
| RH8107-008 | all three fixed, the element removed as shown for `N` | only `N` fixed |
| RH5604-005, one member | not run: `apply-fix.sh` normalizes line endings, so it cannot hold a mixed file; compiles | a unit test has to confirm it |

`scripts/test.sh --project architecture`: 373 of 375 pass. The two failures are the 361 tags of retired requirements and the missing test of RH8107-008; both are the test implementer's.

## Output questions

_None._ Three outputs follow from an answer without being named in it; the lead should record them:

- **RH2001 in a `partial` type:** answer 3 names a change of a name or an accessibility. The confirmed rule lists the kind (RH2001) in the same sentence and gives all three one place to check, so RH2001 is checked against the project as well, also where the property keeps its name.
- **Parameters of constructors and indexers:** answer 4 names methods, primary constructors, and delegates. Its principle, "wherever its member can be called", covers these two alike, since a call can name their parameters.
- **RH5601 tabs:** every tab whose fix a conditional directive withholds is meant, also one in a gap or in a type's head, not only one in a member.

## Internal choices

- RH8107's dependency is a requirement of its own, RH8107-008, as RH8201-003 is for RH8201. Alternative: only a sentence in SHARED-FIX-009. No output differs.
- RH5604 follows the general sentence; its spec repeats only what that means for one file.
- The rule for RH7104 stands in SHARED-FIX-009 with the other fixes that write an accessibility, and not in RH7104's spec.
- RH2004 stays a change inside its declaration, as in the draft; the skeptic agreed.
- No rule page changes; only `general-notes.md`, with the confirmed text.

## Follow-up candidates

- As in 03: `squad/deferred/rename-qualification-reformats-directives-in-front.md` and `squad/deferred/rh8201-fix-recursive-directive-search.md` should be checked when the run ends. Neither is a new find.
