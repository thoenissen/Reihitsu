# Run formatter-tag-casing

| | |
|---|---|
| Issue | thoenissen/Reihitsu#1355 — `agent-filed`; no comments |
| Slug | `formatter-tag-casing` |
| Branch | `claude/magical-faraday-jey7i6` (designated by the session) |
| Lane | behavior change: the issue asks for a changed formatter output, decided before the run |
| Roles | all; none skipped |

## Intake check

Run through `scripts/format.sh` on `main` (`09564af0`); each input is a member's whole comment. The goal does not hold yet.

| Input | Output on `main` |
|---|---|
| `/// <Summary>Text</Summary>` | three lines |
| `/// <summary>Text</summary>` | three lines |
| `/// <x:summary xmlns:x="urn:x">Text</x:summary>` | three lines |
| `/// <summary xmlns="urn:x">Text</summary>` | three lines |

FMT-DOC-008, FMT-DOC-017, and FMT-DOC-018 each state a case-insensitive comparison. thoenissen/Reihitsu#1356 is implemented on `main` as RH8205 (`sdd/changes/2026-12/documentation-tag-casing.md`).

## Maintainer answers

The issue records an earlier decision: the formatter treats documentation tag names case-sensitively, as the compiler does.

The maintainer answered the first batch (the questions as `01-spec-author.md` states them) with "as recommended":

| Question | Answer |
|---|---|
| 1 — inline tag in another casing | A: laid out like every other unknown element; RH8307 reports it at the top level |
| 2 — elements inside `<Code>` in another casing | B: a `code` element in any casing keeps its sample |
| 3 — wrongly cased summary on several lines | A: laid out like every other element |
| 4 — inline and `<code>` elements in a default XML namespace | A: unknown elements |

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Does RH8305 join the change? | Yes, as an adjacent fix: `<x:summary xmlns:x="urn:x">` and `<summary xmlns="urn:x">` are no longer reported | Otherwise its fix would change nothing once the formatter keeps both | The maintainer decided "not reported" on thoenissen/Reihitsu#1310 Q1 | pending |
| 2 | Spec author | One or several change docs? | One, for the formatter, RH8305, and RH8307 | One decision | Text only | pending |
| 3 | Spec author | Accept the change doc? | Yes, once the skeptic's text findings are written | Skeptic: proceed | Its outputs follow the answers, see the rows below | pending |
| 4 | Spec author | `<x:summary …>` and `<summary xmlns="urn:x">` on several lines | Laid out like every other element | Answered pattern: the reason of answer 3 | Covered by answer 3 | pending |
| 5 | Spec author | `<Code xmlns="urn:x">` | An unknown element, its content is laid out | Answered pattern: the reason of answer 4 (one rule for every tag, the one of a prefix) | Covered by answers 2 and 4 | pending |
| 6 | Spec author | An empty `<Summary>`, and elements beside `<Summary>` or `<B>` | As FMT-DOC-010 and FMT-DOC-020 state for every element | Unchanged requirements | Demanded by unchanged requirements | pending |
| 7 | Skeptic | Architecture finding: the namespace test is private to RH8205 | One owner in `Reihitsu.Core`, used by RH8205, RH8305, and the formatter, in this run | A second copy would state one rule twice | Internal structure | pending |
| 8 | Skeptic | Architecture finding: RH8305 and the formatter each decide what a `<summary>` is | One shared decision for RH8305 and the formatter, in this run | The two disagree today, and the change touches both | The outputs are the specs' | pending |

## Follow-up candidates

- `register` — the formatter takes quadratic time on deeply nested elements that are neither inline nor inside `<code>`, such as 4000 nested `<para>` (`05-test-implementer.md`): damages no code, corpus not searched yet. Drop it when the implementer's change removes it anyway.

## State

Tests written (`b5414b7`). Next step: implementer, who also carries out rows 7 and 8.

To carry out at publishing: name the RH8305 part in the PR, since thoenissen/Reihitsu#1091 also tracks it; say that `<code>` in any casing keeps its sample, which departs from the issue; list the outputs of rows 4 and 5 as input and output.
