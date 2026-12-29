Role: skeptic
Commit: db93898
Verdict: proceed (both issues); output question 1 of `01-spec-author.md` is still open and has to be answered before the tests

The prompt carried no intended fix, cause, or hoped-for verdict.

How the results below were obtained: "on `main`" means this tree, whose production code equals `main`. "With the change" means a throwaway clone outside the repository in which RH5110 also analyzed record structs; it is deleted. Those outputs show that the draft holds together. They are no source for expected test values (FC-035): those come from the spec examples.

## thoenissen/Reihitsu#1154

### Premise

Real. A generic record struct with a constraint clause is ordinary, compiling code (C# 10), and the analyzer sees it in every build.

- `scripts/apply-fix.sh --diagnostics-only RH5110` on `main`: `record struct R<T> where T : class;` gives `no-diagnostic`, LF and CRLF. In the same run, `record B<T> where T : class;` and `struct C<T> where T : class` are reported.
- `scripts/format.sh` moves the clause to its own line; a second run changes nothing.
- The silence follows from the code: the analyzer registers one syntax kind per handler, and `SyntaxKind.RecordStructDeclaration` is not among them.
- No regression: RH5110-001 never named the record struct, so this is a behavior change and the change doc is required. The construct (the constraint clause) is the one the rule names, so P11 makes it the rule's own gap, not a new rule.
- The decision the issue cites (thoenissen/Reihitsu#1119, "question round 5c") is a comment with the agent footer, so it does not answer the output question (`sdd/policy.md`, *Issue intake*).
- Severity: small. The `src/` of this repository holds no record struct with a constraint clause.

### Mechanism and candidates

Not a bug; the class was enumerated for the boundary of RH5110-001. Dispatch: the syntax kinds the analyzer registers. Reflection over the exported types of Microsoft.CodeAnalysis.CSharp 5.13.0 gives every type with a `ConstraintClauses` property: `Class-`, `Struct-`, `Interface-`, `Record-`, `Union-`, `ExtensionBlock-`, `Delegate-`, and `MethodDeclarationSyntax`, and `LocalFunctionStatementSyntax`. `RecordDeclarationSyntax` is the only one with two kinds (`TypeDeclarationKindsTests` pins that). So the record struct is the only missing member, and the change doc's claim that RH5110-001 then names every owner is true.

### Breaking inputs

17 fixtures, LF and CRLF, `scripts/apply-fix.sh RH5110` with the change, compared with the same fixtures written with `record`: after normalizing the keyword and the spans, the results are identical in both sets. No non-converging fix, invalid result, line-ending drift, or analyzer failure. The first 11 fixtures were compiled with `scripts/compile-fixture.sh`; all compile.

FC-013: the formatted output of those 11 fixtures gives no RH5110 diagnostic. Of the other 6, two are refused by the formatter as unsupported and left unchanged, so their diagnostics stay; the other four are clean.

Classes that reach the change: FC-013, FC-016, FC-003, FC-007/FC-008, FC-004/FC-021. Matrices that apply: *What stands in front of an anchor token*, and *Trivia in a gap* for the gap in front of `where`. RH5110-004 (interpolation) and the label half of RH5110-006 cannot be reached by a type declaration.

"None found" means no test for a record struct. The decision itself is pinned for the other kinds, so one test per row is enough, not one per kind and cell.

| Candidate | Observed with the change | Existing test for a record struct |
|---|---|---|
| Clause on the header line, without and with a body (RH5110-001, -003 examples) | reported, fixed | none found |
| Two clauses on one line, `readonly` first (RH5110-002, -003) | one diagnostic, on the first `where`; both clauses moved | none found |
| `where` in the column of `record`, and 8 columns right of it; nested, so column is not 0 | reported, fixed | none found |
| Clause four spaces right of `record` | not reported | none found |
| First clause correct, second one behind it on its line | reported at the second `where`, fixed | none found |
| `{` on the clause's line, also `{ }` | reported, no fix | none found |
| Directly behind comment text: `/* c */ record struct`, `/** d */ record struct`, `int _b; /* e */ record struct`, and behind the last line of a multi-line comment (RH5110-006) | not reported | none found (`VerifyRecordBehind...` in the analyzer tests are the twins) |
| Behind a token on its line: `int _a; record struct P<T> where ...` (RH5110-006, other side) | reported; the fix gives it a line of its own | none found |
| `record struct A<T> /* c */ where T : class;` | reported, no fix (SHARED-FIX-017) | none found |
| `/* c */ where T : class;` at the line start, in the column and left of it | not reported; reported and fixed | none found |
| Comment and semicolon behind the closing brace of a body that is laid out | both stay | none found; `CommentInFrontOfTheSemicolonStaysForEveryKindOfTypeWhenTheBodyIsLaidOut` lists the kinds as data rows |
| Fix All over a record struct, a record, and a struct in one file | all fixed | none found |

The formatter's side is pinned already: `ConstraintClauseWhereJoinTests` ("Record struct") and `ConstraintClauseAlignmentTests` (`record struct R<T>`). No existing test asserts that RH5110 is silent on a record struct (`rg -U "record struct [^;{]*?where" tests`).

The fixture behind the first two rows and its fix result, which match RH5110-003's new example:

```csharp
record struct R<T> where T : class;

readonly record struct S<T, U>(T First, U Second) where T : class where U : struct
{
    public bool Has => First != null;
}
```

```csharp
record struct R<T>
    where T : class;

readonly record struct S<T, U>(T First, U Second)
    where T : class
    where U : struct
{
    public bool Has => First != null;
}
```

Change doc, output changes 2 and 3 and *Unchanged neighbours*: the same shapes gave the results the doc states.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH5110 analyzer | must change |
| RH5110 code fix and Fix All | must stay; they find the declaration through the clause and read type declarations by their common base type |
| Formatter phases | must stay; the output is already the wanted one |
| `Reihitsu.Core` | not involved |
| CLI | not involved |
| Rule page `documentation/rules/RH5110.md` | must stay; it names no declaration kinds and is true with the change |
| Tests | must change: analyzer and code-fix tests of RH5110 |

### Refuse option

Not reporting (option B of question 1) costs nothing and keeps a rule that is silent on one kind of type. The requested change is about one production line, with no new type, helper, or guard, and no existing `Reihitsu.Core` helper decides it. Reporting without a fix would cost more than offering the fix, because it needs a guard the code fix does not have today. The construct is seldom written, but the code is analyzer-only, so *Special cases do not grow the source* does not apply. No shape here is an option for "unsupported": no formatter special case exists for it.

### Output questions

No new one. Question 1 of `01-spec-author.md` stands, with A recommended. It shows both sides of its boundary (`Q` is not reported), and every visible change the change doc lists follows from its answer.

### Internal choices

- **RH5110-001 states its boundary as a list.** The cause is "the declaration owns constraint clauses", and the list now covers it completely, so no output differs. Recommendation: state the cause and keep the kinds as explanation, as RH5108-001 does ("the parentheses decide, not a list of owners", `rh5108-parameter-list-kinds.md`). Otherwise the next kind falls out of the list again, as the record struct did.
- **FMT-BREAK-023's `Why:` repeats the kind list of RH5110-001.** Recommendation: drop the list and say that RH5110 reports these clauses as RH5110-001 states, since the exception that made the list necessary is gone.
- **The same `Why:` says the formatter starts a line for each clause RH5110 leaves unreported.** That is false behind the closing line of a multi-line comment: `int _a; /* x⏎ y */ record struct R<T> where T : struct;` makes `scripts/format.sh` refuse the file (`unsupported syntax: code behind the closing line of a comment that spans several lines`), as RH5110-006 already says. The error is older than this run, but the draft edits the sentence. Recommendation: add "unless it refuses the document (FMT-UNSUP-026)".
- **The past-tense P11 example in `sdd/README.md`:** keep it; it still shows the class. Its link breaks if the change doc moves to `2027-01`, so both have to move together, as the spec author notes.
- **A misindented clause is reported too:** agreed. Reporting only the header line would be a special case for one kind.

### Issue goals

- "RH5110 checks ... classes, structs, interfaces, records and methods" is a stale list; it also checks unions, extension blocks, delegates, and local functions. No effect on the output.
- "Reported and fixed in one application" holds per declaration; keep it.
- No goal to drop.

### Architecture findings

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1844

The same change as thoenissen/Reihitsu#1154, so premise, candidates, surfaces, refuse option, internal choices, and architecture findings above hold for it.

- **Premise:** its table reproduces on `main`. Its list of the kinds RH5110-001 covers omits the extension block, which has been added since.
- **Output questions:** its question is question 1 of `01-spec-author.md`. It is not answered: the triage comment carries the agent footer and only says where the question will be asked. The other issue of that plan, thoenissen/Reihitsu#1843, is closed, and its change doc (`rh5108-parameter-list-kinds.md`) records no answer about RH5110.
- **Issue goals:** drop "a change needs the rule page". The page names no declaration kinds, so nothing in it becomes wrong, and not editing it changes no visible text.
- **Follow-up candidates:** _None._

## Whole run

No repository build or test run was needed; the scripts above build their own apps. All fixtures and the clone were outside the repository and are deleted.
