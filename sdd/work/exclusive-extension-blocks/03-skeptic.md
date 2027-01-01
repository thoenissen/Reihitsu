Role: skeptic
Commit: 516c3f9559e0576492527d50a7917c6e5bdd15e5
Verdict: output question

Nothing in the spec diff has to be undone. One output question is open, the spec author's, on a nested `static` class with a `protected` form of accessibility. It touches only RH2112-003 and RH2112-005. Three wordings should change before the tests (*Internal choices* 1 to 3). Everything else can proceed as drafted.

## Premise

Real, as a new rule the maintainer confirmed. Callers: every analyzer host; the CLI and the formatter do not run analyzers.

- **The gap exists.** `scripts/apply-fix.sh --diagnostics-only` with RH2101, RH2004, and RH2005 (LF and CRLF) on a class with an extension block, `public static int Count;`, `public static class Limits { }`, `protected internal static class Helper { }`, `public class Options { }`, and `public static string Joined(string first, string second)`: RH2005 reports `Count`, RH2101 reports `Options`, nothing else is reported. The spec author's run of all 372 rules covers the rest; I did not repeat it.
- **The issue's own goal is superseded.** The issue and its first comment (agent footer, so a proposal) ask for extension blocks only. The maintainer's rule is about what the class offers. The spec diff follows the maintainer, and the PR should state the difference.
- **"Every other nested type is already reported by its own rule" holds.** Next to an extension block, `public` declarations of an interface, struct, record, record struct, enum, delegate, and union are reported by RH2105, RH2104, RH2106, RH2106, RH2107, RH2108, and RH2110 (run, LF and CRLF). None of those specs has an exception. A `public static class` and a `protected static class` are reported by none.
- **"An extension block cannot hold a constant or a field" holds.** A constant, a field, a nested class, and an event inside a block give CS9282 (run).
- **The members the spec lists are complete.** In a static class, an instance constructor (CS0710), finalizer (CS0711), operator (CS0715), indexer (CS0720), and instance member (CS0708) do not compile (run). An extension block compiles only in a top-level, non-generic, static class: a non-static class, struct, generic class, nested class, interface, and record each give CS9283 (run). So "class" in the spec leaves no compiling container out.
- **`protected` in any form is possible only on a nested type.** `protected`, `protected internal`, and `private protected` give CS1057 on a constant, field, property, event (both forms), ordinary method, and classic extension method, and compile on a nested `static` class (all three run). The spec author had run only the field; the claim that the question covers the complete rest holds.

**Conflicts: none.**

- RH2005: the double diagnostic is the maintainer's explicit exception. No other design rule reports a member for being exposed.
- RH2101-002 accepts a nested `static` class in general; RH2112-005 narrows that for one container, by the maintainer's answer 8A.
- RH7103 and RH7110 judge order, a different subject.
- SHARED-DIAG-010, FC-013, and FC-014 do not apply: which member a class offers is content the formatter does not judge. There is no P11 case.
- This repository's `src/` has no extension block, so the rule adds no self-hosting finding there.

## Mechanism and candidates

_N/A._

## Breaking inputs

Classes that reach the change: FC-002, FC-003, FC-015 (the accessibility decision has owners: the symbol, `DeclarationModifierUtilities.GetDefaultAccessibility`, `NamingAccessibilityClassifier`), FC-017, FC-024, FC-026, FC-046. No rewrite, so the trivia, code-fix, and formatter classes do not apply.

No test for RH2112 exists ("none found" for every row), apart from the shared checks: `AnalyzerPackageMetadataTests` (title, package README row, message equal to title), `AnalyzerResourcesTests`, and `RuleDocumentationExampleTests` (both page examples) need no new test.

The spec's examples of RH2112-001 to RH2112-006 are candidates as they stand. Further ones; every shape below marked (c) was compiled:

**Parents and neighbors (*Parents of the handled node*)**

| # | Input next to or inside an extension block | Expected |
|---|---|---|
| 1 | Inside `extension(string)` (no receiver name): `public static string Combine(...)`, `internal static int Count { get => 1; set { } }`, `public static string operator *(string left, int right)` (c) | not reported. The examples hold only instance members in a block; a `static` one has no `this` receiver and must not be taken for an ordinary method of the class |
| 2 | Inside a named block: an instance method, a property with both accessors, an indexer, a `private` member (c) | not reported |
| 3 | `extension<T>(List<T> source) where T : class` and `extension(ref int number)`, each with a method (c) | the block counts, its members are not reported |
| 4 | Two or more blocks; the block in front of the member, and behind it | same verdict (SHARED-DIAG-009) |
| 5 | A member of a reported nested `static` class, such as `Limits.Short`, and a `static` class nested in that class | only the directly declared class is reported |
| 6 | A generic nested class, `public static class N<T> { }` (c) | reported |
| 7 | Each other nested kind, `public`: class, struct, interface, record, record struct, enum, delegate, union | not reported by RH2112 |
| 8 | A `file static class` as the container (c) | its `public` and `internal` members are reported |

**Member forms**

| # | Input | Expected |
|---|---|---|
| 9 | Classic extension methods with `this ref int`, `ref this int`, `this in int`, and a generic `this T` (c) | not reported |
| 10 | `[DllImport("x")] internal static extern int Native(int a);` (c) | reported |
| 11 | A property and an event with accessors | exactly one diagnostic each, none on an accessor |
| 12 | A type with only a static field initializer and no written static constructor | nothing for the implicit constructor |

**Both sides of the accessibility boundary, per kind (FC-003):** `public`, `internal`, `private`, and no modifier, for constant, field, property, event with names, event with accessors, ordinary method, nested `static` class. For the nested class also the three `protected` forms, once answered.

**Parts (FC-024)**

| # | Input | Expected |
|---|---|---|
| 13 | `public partial class E { extension(string value) { } }` and `static partial class E { internal static void Reset() { } }`: only the second part is `static` (c) | `Reset` is reported |
| 14 | The two parts in two files; the block's part first, and second | reported, same verdict |
| 15 | The block in a generated part, the member in a hand-written one | reported |
| 16 | The member in a generated part, the block in a hand-written one; both in generated parts | not reported |
| 17 | `partial` property and `partial` event, both parts `internal`/`public` (c) | once, on the defining part, also when the implementing part stands first |
| 18 | `partial` method whose defining part is generated; whose implementing part is generated | once, on the hand-written part |
| 19 | `partial` classic extension method (c); `static partial void Hook();` without implementation (c) | not reported |
| 20 | Nested `partial` class: `static` on one part only, the accessibility on the other | each part is reported |
| 21 | Nested `partial` class without `static` on any part | not reported |

**First name (*Picking the last element*, FC-026):** field and event field declarations with one, two, and three names: one diagnostic, on the first.

**Conditional code (SHARED-DIAG-008):** `#if FEATURE` around the only extension block, next to `public static void Reset()` (c): not reported without the symbol, reported with it.

**Cost (*Cost on the analyzer path*, FC-046):** a class with one block and many members, in one part and in many parts. Looking for the block or the parts anew for each member is quadratic. The nesting-depth axis does not apply.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | Must change: one new analyzer, its two resource entries |
| RH2005, RH2101, and the other nested-type rules | Must stay |
| Code fix, Fix All | Not involved: none offered. Agreed: making a member private can break its users, moving it changes its name |
| Formatter, CLI | Not involved |
| `Reihitsu.Core` | Not involved; existing helpers decide what is needed |
| Rule page, package README row, `Reihitsu.sln` | Must change |
| Tests | Must change: new analyzer test class |
| Specs of RH2005, RH2101 | Non-goal lines only, already in the diff |

## Refuse option

No new rule, or leaving out `partial` classes, would contradict confirmed answers, so neither is recommended. The requested change costs one analyzer and no new mechanism: `PartialMemberUtilities` already selects the part of a partial member, `NestedTypeAnalyzerHelper` already decides `static` and the name's location, and the class symbol gives accessibility over all parts. Input is common C# 14 code, not a rare class. No unsupported shape is an option; the formatter is not involved. A narrower change: _None._

## Output questions

**1 · RH2112 (new) · Types with extension blocks should only expose extensions — nested `static` class with a `protected` accessibility**

The question in `02-spec-author.md` is right as written, and its list of three accessibilities is complete (*Premise*). I recommend A too: `protected internal` is reported, `protected` and `private protected` are not.

Evidence I ran: another class of the project compiles when it uses the `protected internal` class and fails with CS0122 for the other two. So only A matches the recorded purpose, that what the class offers to other code consists of extensions: B reports two classes no other code can use, and C leaves one unreported that the whole project can use. The repository already reads the accessibilities this way in `NamingAccessibilityClassifier` (`protected internal` counts as internal, `private protected` as protected).

Whether that purpose makes this an answered pattern (`squad/maintainer.md`) is the lead's decision; the answers' wording names only public, internal, and private. If asked, it is the only question of the batch.

## Internal choices

1. **RH2112-001 and RH2112-003 state the boundary as lists of accessibilities.** The cause the members share is: code outside the class can use the member through its accessibility. The list leaves out the three `protected` forms. Once question 1 is settled as A, state the cause in RH2112-003 and RH2112-005, with the nested class as the example, and add the sentence to the change doc's decision on nested types. Under B the cause is "not private"; under C the list itself is the rule.
2. **RH2112-001 states the reported kinds as a list.** Its cause: every member declared next to the block that is no extension, no static constructor, and no nested type. The list is complete today, so no output changes. Recommendation: state the cause and keep the kinds as its enumeration.
3. **The rule page is inaccurate in one sentence and incomplete in another.**
   - "Every other `public` or `internal` member is reported: ..." is not true for a `public enum`, which RH2107 reports and this rule does not. Recommendation: "Every other `public` or `internal` constant, field, property, event, ordinary method, and nested static class is reported."
   - *How to fix it* names `private` and moving, but not the third way: making the member an extension. It clears the diagnostic and fits the rule's purpose best. The page's own `Combine` compiles as `extension(string) { public static string Combine(string first, string second) ... }` and is then called as `string.Combine("a", "b")` (run). Recommendation: add it, also to section 5 and *No code fix* of the change doc. The decided diagnostics do not change.
4. **Three outputs the spec author lists as internal choices are visible, and each is decided by a recorded answer.** I agree with all three; the lead should record them as such:
   - a block in a generated part counts: 4A, all parts and files;
   - a nested type whose own rule is turned off is still not reported: nested types are those rules' matter;
   - a nested `partial` `static` class is reported on each part: 3A, one per declaration, and SHARED-DIAG-004's third paragraph with SHARED-NESTED-002.

## Issue goals

- "Holds only extension blocks", for every member (title, motivation, first comment): replaced by the maintainer's answers. Visible, and decided.
- "Decide location, exemptions, and fix": met by the answers.
- "Output today: no diagnostic for any of the three members": a stale claim for nested types in general, as the spec author found; no consequence.

## Architecture findings

_None._

## Follow-up candidates

_None._
