Role: spec author
Commit: a68f5590b42f62a58555596cff507d06147f9744
Verdict: change doc written

The worklist is done. The change doc has `Status: Accepted`. No output question is open.

1. `RH2112` is final. The spec, the change doc, the rule page, the index, and the ledger never called it provisional, so nothing was removed there; the note in `02-spec-author.md` is superseded.
2. Decision 1 of `00-lead.md` is in RH2112-003 and RH2112-005, each with examples, and in the change doc as visible output change 3, a decision of its own, and two rejected alternatives. The doc says that the decision follows from the maintainer's reason and that the maintainer was not asked about these accessibilities separately.
3. Internal choices 1 to 3 of `03-skeptic.md` are carried out. Every claim they rest on held when I ran it (below).

## Changed requirements

All six are new on this branch, and no ID was added, so the ledger is unchanged.

- RH2112-001 — A member that other code can use is reported next to an extension block — retitled; states the cause, with the kinds and accessibilities as its enumeration; no output changes
- RH2112-002 — The class is judged over all its parts — now also names RH2112-005, so that a nested `static` class in another part is covered by its text; no output changes
- RH2112-003 — A member that other code cannot use and a static constructor are not reported — retitled; states the cause; adds `protected` and `private protected` nested `static` classes
- RH2112-005 — Of the nested types, only a static class is reported — states the cause; adds `protected internal` as reported
- RH2112-006 — One diagnostic per declaration, on its name — only its `Why:` is reworded, since a member can also become an extension

RH2112-004 is unchanged.

## Examples for the tests

RH2112-001 to RH2112-006. The boundary of decision 1 is in the examples of RH2112-005 (`Shared` reported; `Inner` and `Core` not) and RH2112-003 (`Limits` and `Helper` not). Stated without an example block: an extension block in a generated part, and a member in a generated part (RH2112-002).

## Examples checked

- RH2112-001 to RH2112-006, all 8 blocks without markup: `scripts/compile-fixture.sh` — match and compile. RH2112 is not built, so its marked spans are unchecked.
- Change doc, 9 of 9 blocks, and rule page, 2 of 2: compile.
- Other rules on these 19 files, `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF: RH2005 reports only `Count` and `First`, RH2101 only `Options`, RH2107 only `Mode`, as the texts say. None reports a nested `static` class. No analyzer failure and no parse error. RH7110 reports the order of some members, a different subject.
- Accessibility: another class compiles when it uses the `protected internal` class and fails with CS0122 for `protected` and `private protected`. Deriving from the static class fails with CS0709. Each of the three forms fails with CS1057 on a constant, field, property, event (both forms), ordinary method, and classic extension method.
- Kinds: instance constructor CS0710, finalizer CS0711, operator and conversion CS0715, indexer CS0720, instance member CS0708. A non-static class, struct, nested class, and generic class as the container: CS9283. A constant and a field in a block: CS9282.
- Making a member an extension: a `static` method and a `static` property compile in `extension(string)` and are used as `string.Combine("a", "b")` and `string.Total`. The old call `E.Combine("a", "b")` still compiles; `E.Total` does not (CS1929).
- `scripts/test.sh --project architecture`: 372 passed, 3 failed, each only because the rule and its tests do not exist yet: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered` (the six IDs).
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"`: 6 passed, 1 failed, because no analyzer reports `RH2112` yet (`EveryNonOptedOutDocumentPassesVerification`).

## Output questions

_None._

## Internal choices

- The rule page does not name `protected internal`; it is a corner case, and the page leaves those to the spec. Alternative: add it to the sentence on what is reported.
- The rule page offers the extension only for a method or property, because a block cannot hold a constant or field. Its correction example still shows `private` and moving. Alternative: a second correction.

## Follow-up candidates

_None._
