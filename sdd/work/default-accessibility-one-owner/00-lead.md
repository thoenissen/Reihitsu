# Lead — default-accessibility-one-owner

- Issue: thoenissen/Reihitsu#2027 (`agent-filed`: goals are proposals), milestone 1.8.0.
- Branch: `claude/wonderful-wozniak-qlcwj0` (session-designated). Draft PR: thoenissen/Reihitsu#2256.
- Slug: `default-accessibility-one-owner`.
- Intake check: none. The goal is internal structure (one owner of two decisions), not an input a repository script runs and not a text goal; the skeptic keeps the premise check.
- Lane: **bug-fix** (claimed). Reason: the change touches production paths only and puts no visible output in question (the issue requires every existing test to stay unchanged), so no change doc; the lane check classifies production without a change doc as bug fix. The issue's own `Lane: bug-fix` line agrees.
- Roles: skeptic (premise check) → test implementer (characterization/coverage of the shared decisions; no bug to reproduce) → implementer → cleaner → spec checker → auditor → validator. Spec author skipped: no clarification of a spec is needed unless a role reports one.
- Maintainer clarifications: none (no comments on the issue).

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Route every copy through `OrderingDeclarationUtilities.GetOrderingAccessibilityGroup` as the issue prescribes? | No: take the skeptic's narrower shape — share only the two underlying decisions (default accessibility by container; explicit-interface-specifier check) in `Reihitsu.Core`; each rule keeps its spec'd exceptions; the ordering helper calls the shared decisions too | The ordering group differs from documentation/RH2004 on top-level types, static constructors, and nested partial types (01-skeptic.md); a literal reading would change pinned output | Existing tests pin all three differences and stay unchanged; the issue requires no output change | 876fa10 |
| 2 | Skeptic | Widen the ordering group to keep `protected internal` apart? | Drop that goal | Its premise is stale: the group already keeps them apart (01-skeptic.md) | Internal API only | — |
| 3 | Skeptic | Where the shared decisions live | Implementer's choice: an existing Core type such as `DeclarationModifierUtilities` when the diff is smaller, no new type; default decision returns Roslyn's `Accessibility` | Skeptic recommendation; issue's own fix, not escalation 9 | Internal | 876fa10 |
| 5 | Implementer | Three answers changed by merging copies (field/property directly in a namespace → Internal; doc check with no/unexpected parent → private; ordering fallback at namespace level → Internal) | Accept | No caller reaches them: the first only in non-compiling code (CS0116), the others never occur in a parsed file or are never passed by the ordering rules (03-implementer.md) | Unreachable inputs (`sdd/policy.md`, Supported inputs) | 876fa10 |
| 6 | Audit 1 | Finding #1: RH7104 fix keeps its own default-accessibility fallback | Repair round 1: implementer routes it through the Core decision | Same requirement: the kept issue goal is "written once, in Core" | Fallback is unreachable for parsed type declarations; existing RH7104 tests pin the fix's output | — |
| 7 | Audit 1 | Finding #2: two RH4111 tests (union, extension block) assert an output no spec names | Not an output question: spec author clarifies SHARED-CASING-004 to name record struct, union, extension block, and type nested in an interface; test implementer tags both tests. Pulls the follow-up candidate into the run | The requirement's own reason is the C# language default, which gives exactly one answer (private) for these containers; `main` ships it unchanged and SHARED-DOC-002/SHARED-ORDACC-002 already state it | Output unchanged from `main`; the spec catches up to shipped, language-defined behavior | — |
| 4 | Skeptic | Candidate: one shared spec statement of the language default referenced by four specs | Dropped | Low value per skeptic; spec wording only | Internal | — |

## Follow-up candidates

- (Taken into the run by decision 7.) SHARED-CASING-004 names "class, struct, or record" for the private default but not record struct, union, extension block, or a type nested in an interface; behavior is private in all of them (spec wording only) — 01-skeptic.md, 02-test-implementer.md (the two untagged RH4111 union/extension-block tests then get the tag).

## State

- Last step finished: auditor (findings, 06-auditor.md); audited SHA 2e2349651c7cdd01c95d350222aa6f6c6670d46b against base 5d87933.
- Repair round 1 worklist: #1 implementer (RH7104 fallback); #2 spec author (SHARED-CASING-004 wording) then test implementer (tags on the two RH4111 tests). Then cleaner, spec checker, auditor (repair only), validator.
- Repair rounds used: 1 of 3.
