Role: spec author
Commit: 896f1d6
Verdict: text written

## Changed requirements

_None._ The change is text alone: one paragraph below the description of RH8020 to RH8029, RH8035, and RH8036, derived from SHARED-DOC-002. No spec or change doc is touched, because no intended behavior changes.

## Examples for the tests

_None._

## Examples checked

The pages' examples are unchanged. The new statements were checked on two fixtures outside the repository, both compiled for C# 15:

- `A.cs`: every kind with no modifier, `private`, and `private protected` in a class; without a modifier in a struct, an interface, and a union body; `private` in an interface; a public member of a private class; methods, properties, and indexers in an extension block without a modifier, `private`, and `internal`; unions at namespace level, among them a `file` one. `scripts/compile-fixture.sh` reports no errors.
- `scripts/apply-fix.sh --diagnostics-only <RH####>` on `A.cs`, for each of the twelve rules: every declaration is reported by the rule its page's paragraph names, with LF and CRLF, no analyzer failure.
- `B.cs`: a field, a field-like event, an event with accessors, and a union in an extension block. Each fails to compile with CS9282, so the pages for fields, events, and unions do not name the extension block; the pages for methods, properties, and indexers do.
- Not in the fixtures: a record, a record struct, and an explicit interface implementation.

Rule-page tests (`scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"`): 7 passed. Footers unchanged.

`TEXT-ONLY PROOF: PASS — base=1eda53f head=worktree — 13 changed file(s) (13 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`

`LANE CHECK: confirmed — claimed docs, diff needs docs`

Both lines were printed before this handover was added.

## Output questions

_None._ The maintainer's answer on thoenissen/Reihitsu#1053 covers the placement and form; the text follows SHARED-DOC-002.

## Internal choices

- Members (methods, properties, indexers, fields, events) say "declared in" where the type pages say "nested in"; the union pages use the type pages' wording unchanged. Alternative: "nested in" everywhere.
- The paragraph does not repeat that explicit interface implementations are not reported; the `Exceptions` section of those pages already says so. Alternative: a clause in the paragraph.
- The partial type declared in several parts is not named (thoenissen/Reihitsu#1092).

## Follow-up candidates

- Spec wording, no code behavior: the parenthetical container lists in RH8020-001 to RH8029-001 are narrower than SHARED-DOC-001 and the analyzers. RH8024-001 and RH8025-001 omit the extension block, although extension indexers compile in C# 15 and both rules report them. None of the lists read (RH8020 to RH8029) names a union body, where RH8021, RH8023, RH8025, RH8027, and RH8029 report members. A clarification would refer to SHARED-DOC-001 instead of listing the containers. Outside this run, which changes rule pages only.
