# Run static-constructor-private-group

| | |
|---|---|
| Issues | thoenissen/Reihitsu#1448 (`agent-filed`) |
| Branch | `claude/zealous-gates-k30tyo` |
| Pull request | thoenissen/Reihitsu#2472 (draft) |
| Lane | behavior-change |

**Lane reason.** The issue asks to move a diagnostic from one rule to another, a visible output change that needs a change doc for SHARED-DOC-002, RH8017-001, and RH8018-001.

**Roles.** Spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; the issue manager only when a follow-up candidate is marked `issue`. None skipped.

**Intake check.** The goal does not hold yet. `scripts/apply-fix.sh --diagnostics-only` on an undocumented `static I()` in an interface and `static C()` in a class: RH8017 reports `I`, RH8018 reports `C`, under LF and CRLF.

**Background.** The issue cites question 4 of thoenissen/Reihitsu#1037. The comment recording that answer carries the agent footer, so it is a proposal, not a recorded maintainer answer; the visible change is asked as an output question. thoenissen/Reihitsu#1092 (partial types) stays outside the run.

## Maintainer answers

| # | Question | Answer |
|---|---|---|
| 1 | Which rule reports an undocumented static constructor? (`02-skeptic.md`, question 1) | A: RH8018 for every static constructor, `static I()` in an interface and `public static C()` included; `static void Run()` in an interface stays RH8020 |
| 2 | The sentence about static constructors on the pages of RH8017 and RH8018 (`02-skeptic.md`, question 2) | A: both pages drop "In a class, struct, or record" and say "every static constructor" |

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Do RH8017-001 and RH8018-001 name union bodies too? | Yes | It writes down what the code already does | No output changes | fea5c8e |
| 2 | Spec author | Does SHARED-ORDACC-003 change? | No | Ordering may leave a member uncompared; a documentation pair must check every constructor by one rule | No ordering output changes | fea5c8e |
| 3 | Skeptic | How do RH8017-001 and RH8018-001 name the declaring types? | "A constructor declared in the body of a type" in both, containers left to SHARED-DOC-001; replaces the lists of row 1 | The two lists differ on interfaces | No output changes | a938a8b |
| 4 | Skeptic | Does change 2 of the change doc cover only `public static`? | One sentence: every constructor declaration with `static` follows, also where C# rejects it | The rule is the modifier, not one example | Part of output question 1 | a938a8b |
| 5 | Skeptic | Comments on `IsPurePrivateDeclaration` and `DocumentationAccessibilityGroup` | Updated with the code | They describe modifiers only | Comments | 1b524c4 |
| 6 | Validator | One default run, or its projects in parallel? | The seven projects of the default set as separate `--no-build` runs, two at a time; departs from "never split it" in the validator's role file | The session is instructed to run independent parts of slow suites at the same time; the same tests run on the same build | Test execution only | – |

## Follow-up candidates

_None yet._

## State

Auditor passed (`08-auditor.md`), audited SHA da9adf301934a19f9634119d6f2e568aba6857e0, no findings. Validator running (`09`). Next: publish (section 8).
