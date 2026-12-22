Role: spec author
Commit: 5c342b7
Verdict: spec written

Only names change. No requirement, example, rule page, or intended behavior changes, so there is no change doc. The launch prompt carried no intended fix beyond the lead's recorded decisions.

## Changed requirements

_None._ `FluentChainAttachedPart` is removed as a code owner of SHARED-CHAIN, in `sdd/specs/shared/fluent-chain-layout.md` and its row in `sdd/specs/README.md`.

Also deleted: the deferred-register entry `fluent-chain-unread-attached-parts` (decision 1). Its cleanup is complete only with the implementer's removal of the members and types.

Searched all tracked text for `FluentChainAttachedPart`, `FluentChainAttachedPartKind`, `AttachedParts`, `TryGetMemberDeclaration`, and `ChangesInitializerExecutionOrder`, and the specs, `sdd/*.md`, the squad files, and `documentation/` for `.Kind`, `.Tokens`, `.FirstToken`, and `.Node`. What stays:

- `FluentChain`, `FluentChainLink`, and `OrderingDeclarationUtilities` stay code owners: each keeps live members.
- `squad/notes/2026-12-21-core-dead-public-members.md` names `FluentChain.AttachedParts` as the record of an earlier run; it is history.
- No accepted change doc names a removed type or member.
- No rule page and no other spec names one.

## Examples for the tests

_None._

## Examples checked

No example was written or changed. `scripts/test.sh --project architecture`: 362 passed, 1 failed. The failure is the reproduction, `EveryCoreMemberHasAProductionCaller`; the spec-structure and spec-consistency tests pass.

## Output questions

_None._

## Internal choices

- The text of SHARED-CHAIN-001 stays, although no type represents an attached part any more. It defines which tokens are links and which belong to the element in front of them, and FMT-BREAK-020, FMT-BREAK-040, RH5048, RH5115, RH5116, and others use the term. `FluentChain` still implements it by collecting no link for such a part. Alternative: drop "and attached parts" from "MUST model a chain as"; rejected, because it would take the definition away from its users.

## Follow-up candidates

_None._
