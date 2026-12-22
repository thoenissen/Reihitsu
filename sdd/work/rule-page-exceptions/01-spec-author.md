Role: spec author
Commit: 432150cb9a7865776c77fb2d6fd21137feaf145b
Verdict: shape question

No rule page and no spec is edited. `create-rule-doc.md` settles that exceptions and corner cases leave the pages; it does not settle where an exception ends and a rule's normal scope begins. That boundary runs differently for ten kinds of text, asked below.

## Changed requirements

_None._ Every passage proposed for removal is already a requirement (inventory, column *Requirement*).

## Examples for the tests

_None._

## Examples checked

- Pages read: all 354 under `documentation/rules/RH####.md`, every line of prose, every heading, and every comment line inside an example. Example code without a comment was read only under headings outside the standard structure and where a row below names it. 206 pages hold at least one passage of the kinds the issue is about; 148 hold none and have no row.
- `scripts/apply-fix.sh --diagnostics-only RH5530 <dir>` on one-line members with an accessor attribute (`int P { [A] get; set; }`, `int Q { [A] get { return 1; } }`, `int R { [A] get => 1; }`, `event Action E { [A] add { } remove { } }`, `int this[int i] { [A] get => 1; }`): none reported. Matches the page; see gap 1.
- `scripts/apply-fix.sh --diagnostics-only RH5531 <dir>` on the same shapes with `[A] [B]`: `P`, `Q`, `R`, and `E` are reported on `[B]`; `int S { [A, B] get => 1; }` is not. Matches the page; see gap 2.

## Inventory

The line numbers are those of the commit above; `26+28` means two places on one page. *Q* names the question below that decides the row, `—` a row whose treatment is clear. *Treatment* is what the recommended answers give; behind `→` stands the replacement text and where it goes. Where every passage of an *Exceptions*, *Exclusions*, or *Exemptions* section goes, its heading and lead-in go too; no such section is left.

Counts, one per row and page:

| Treatment | Passages | Pages |
|---|---|---|
| remove | 143 | 75 |
| shorten | 47 | 42 |
| keep | 143 | 133 |

98 pages change under the recommended answers; a page can have passages of more than one treatment.

| # | Q | Page and line | Text | Kind | Requirement | Treatment | Reason |
|---|---|---|---|---|---|---|---|
| 1 | Q1 | RH5001:26, RH5002:26, RH5003:26, RH5004:26, RH5005:26, RH5006:26, RH5007:26, RH5008:26, RH5009:26, RH5010:27, RH5012:26, RH5013:26, RH5014:26, RH5015:26, RH5016:26, RH5017:26, RH5018:26, RH5019:27 | "is the first statement of its block, or the first statement under a `case` or `default` label" | position without a blank line | SHARED-STMT-001 | remove | *Description* already says "that follows another statement" |
| 2 | Q1 | RH5001:27, RH5002:27, RH5003:27, RH5004:27, RH5005:27, RH5006:27, RH5007:27, RH5008:27, RH5009:27, RH5010:28, RH5012:27, RH5013:27, RH5014:27, RH5015:27, RH5016:27, RH5017:27, RH5018:27, RH5019:28 | "is the body of a statement that is written without braces — for example …" | position without a blank line | SHARED-STMT-002 | remove | *Description* already says "in the same block or `switch` section" |
| 3 | Q1 | RH5001:28, RH5002:28, RH5003:28, RH5004:28, RH5005:28, RH5006:28, RH5007:28, RH5008:28, RH5009:28, RH5010:29, RH5012:28, RH5013:28, RH5014:28, RH5015:28, RH5016:28, RH5017:28, RH5018:28, RH5019:29 | "directly follows a preprocessor directive such as `#if`, `#endif`, or `#region`" | position without a blank line | SHARED-STMT-003 | remove | corner case |
| 4 | Q1 | RH5001:29, RH5002:29, RH5003:29, RH5004:29, RH5005:29, RH5006:29, RH5007:29, RH5008:29, RH5009:29, RH5010:30, RH5012:29, RH5013:29, RH5014:29, RH5015:29, RH5016:29, RH5017:29, RH5018:29, RH5019:30 | "is a top-level statement in a file that has no enclosing type" | position without a blank line | SHARED-STMT-002 | remove | corner case |
| 5 | Q1 | RH5011:26+27 | "is the last statement before a closing brace …"; "is directly followed by a preprocessor directive …" | position without a blank line | RH5011-002 | remove | *Description* says "that is followed by more code"; the directive is a corner case |
| 6 | Q1 | RH5020:26+27+30 | "is an XML documentation comment"; "follows code on the same line"; "directly follows a preprocessor directive" | position without a blank line | RH5020-001, RH5020-003 | remove | *Description* says "ordinary comments written on their own line"; the directive is a corner case |
| 7 | Q1 | RH5021:28+29 | "directly follows a preprocessor directive …"; "is a top-level statement …" | position without a blank line | RH5021-001 (SHARED-STMT-002, SHARED-STMT-003) | remove | corner cases |
| 8 | Q1 | RH5021:30 | "is a control-flow statement such as `if` … the rule for that particular statement reports it, not RH5021" | position without a blank line | RH5021-001 | remove | *Description* names an expression statement as the one that follows |
| 9 | Q1 | RH5029:27+28+29 | "is the first statement of its block …"; "directly follows a preprocessor directive …"; "is a top-level statement …" | position without a blank line | RH5029-001 (SHARED-STMT-001, SHARED-STMT-002, SHARED-STMT-003) | remove | *Description* says "follows a statement"; the rest are corner cases |
| 10 | Q1 | RH5030:26 | "the closing brace and the following statement are written on the same line …" | position without a blank line | RH5030-001 (SHARED-BLANK-003) | remove | *Description* says "when a statement follows on the next line" |
| 11 | Q1 | RH5031:27 | "is on the very first line of the file" | position without a blank line | RH5031-001 (SHARED-BLANK-005) | remove | corner case |
| 12 | Q1 | RH5032:27 | "is on the very last line of the file" | position without a blank line | RH5032-001 (SHARED-BLANK-006) | remove | corner case |
| 13 | Q1 | RH8303:26 | "Documentation that is the first thing inside a block … or the first thing behind an opening parenthesis or bracket …" | position without a blank line | RH8303-002 | remove | *Description* says "that immediately follows another member" |
| 14 | Q1 | RH8303:28 | "Documentation that directly follows a preprocessor directive line …" | position without a blank line | RH8303-003 | remove | corner case |
| 15 | Q2 | RH5010:26 | "is the last statement under a `case` or `default` label, where it closes the section …" | grouping the rule keeps together | RH5010-002 | shorten → end of *Description*: "The `break` that ends a `case` or `default` section needs none." | almost every `switch` has it |
| 16 | Q2 | RH5019:26 | "directly follows another `yield return` or `yield break` statement, so a run … stays grouped together" | grouping the rule keeps together | RH5019-002 | shorten → end of *Description*: "Consecutive `yield` statements may stay together without one." | everyday code |
| 17 | Q2 | RH5020:28+29 | "is the first line of the file, the first thing inside a block, the first thing behind an opening parenthesis …"; "directly follows another comment …" | grouping the rule keeps together | RH5020-002, RH5020-003 | shorten → end of *Description*: "The first comment inside a block and a comment directly below another comment need none." | everyday code; without it the page contradicts RH5022 |
| 18 | Q2 | RH5021:27 | "is an assignment such as `value = 1;` …" | grouping the rule keeps together | RH5021-002 | shorten → end of *Description*: "An assignment such as `value = 1;` may follow without one." | an assignment is an expression statement, so *Description* alone would be wrong |
| 19 | Q2 | RH5021:26 | "is another declaration, so a run of declarations stays grouped together" | grouping the rule keeps together | RH5021-001 | remove | *Description* names an expression statement as the one that follows |
| 20 | Q2 | RH5029:26 | "follows another local declaration, so a run of declarations stays grouped …" | grouping the rule keeps together | RH5029-001 | remove | *Description* says "a statement that is not itself a declaration" |
| 21 | Q2 | RH5030:27 | "the statement that follows is the closing `break` of a `case` or `default` label … A `break` written inside a nested block still needs the blank line" | grouping the rule keeps together | RH5030-001 (SHARED-BLANK-004) | shorten → end of *Description*: "The `break` that ends a `case` or `default` section needs none." | everyday code |
| 22 | Q2 | RH5031:26 | "sits directly under an opening brace, which keeps this rule consistent with RH5022" | grouping the rule keeps together | RH5031-001 (SHARED-BLANK-005) | shorten → end of *Description*: "A directive directly below an opening brace needs none." | everyday code; otherwise contradicts RH5022 |
| 23 | Q2 | RH5032:26 | "is an `#endregion` sitting directly above a closing brace … A `#region` in that position is still reported …" | grouping the rule keeps together | RH5032-001 (SHARED-BLANK-006) | shorten → end of *Description*: "An `#endregion` directly above a closing brace needs none." | everyday code; otherwise contradicts RH5024 |
| 24 | Q2 | RH8303:27 | "Documentation that directly follows an ordinary comment …" | grouping the rule keeps together | RH8303-003 | remove | a documentation comment directly below an ordinary comment is unusual code |
| 25 | Q2 | RH3201:24+32 | "An empty `//` line that sits between two other `//` comment lines is not reported …" with its example; "A `///` documentation comment above or below does not count …" | grouping the rule keeps together | RH3201-002 | shorten → end of *Description*: "An empty `//` line between two other `//` lines is a paragraph break and is not reported." | everyday code; the example and the `///` case go |
| 26 | Q3 | RH2001:14+16+18 | three paragraphs: properties with attributes, explicit interface implementations, partial properties, each with its reason | declaration or name exempted by design | RH2001-002 | shorten → one paragraph: "Properties with attributes, explicit interface implementations, and partial properties are not reported." | everyday code; reasons and attribute positions go |
| 27 | Q3 | RH2001:42 | section *Compliant by exemption* with two examples | declaration or name exempted by design | RH2001-002 | remove | repeats the paragraph |
| 28 | Q3 | RH2004:14+16 | two paragraphs: partial methods; members declared directly in an interface | declaration or name exempted by design | RH2004-002, RH2004-004 | shorten → "Members of an interface and partial methods are not reported." | everyday code; reasons go |
| 29 | Q3 | RH2004:20 | "File-local types … are exempt as well … (CS9052)" | declaration or name exempted by design | RH2004-001 | remove | rare; quotes a compiler error code |
| 30 | Q3 | RH2005:14 | "`public const` and `public static readonly` fields are exempt. They cannot be reassigned …" | declaration or name exempted by design | RH2005-001 | shorten → "`public const` and `public static readonly` fields are not reported." | everyday code; the reason goes |
| 31 | Q3 | RH2101:14 | "Nested `static` classes are exempt and are not reported. A static class carries no instance state …" | declaration or name exempted by design | RH2101-002 | shorten → "Nested `static` classes are not reported." | the title alone would be wrong; the reason goes |
| 32 | Q3 | RH2102:14 | "Records are not reported by this rule. A positional record's parameter list is how …" | declaration or name exempted by design | RH2102-001 | shorten → "Records are not reported." | everyday code; the reason goes |
| 33 | Q3 | RH2103:14 | "Record structs are not reported by this rule. …" | declaration or name exempted by design | RH2103-001 | shorten → "Record structs are not reported." | as RH2102 |
| 34 | Q3 | RH2102:12, RH2103:12 | "A parameterless primary constructor, `class Service()`, is not reported." (RH2103: `struct Dimensions()`) | declaration or name exempted by design | RH2102-001, RH2103-001 | remove | the sentence before says "with parameters" |
| 35 | Q3 | RH4105:14 | "The discard identifier `_` is exempt." | declaration or name exempted by design | RH4105-002 | keep | one short sentence, everyday code |
| 36 | Q3 | RH4122:14 | "The discard identifier `_`, override and explicit interface implementation parameters, and record primary constructor parameters are exempt." | declaration or name exempted by design | SHARED-SINGLE-001, RH4122-002, RH4122-003 | keep | one short sentence, everyday code |
| 37 | Q3 | RH4123:12, RH4124:12, RH4125:12, RH4126:12, RH4127:12 | "The discard identifier `_` is exempt." | declaration or name exempted by design | SHARED-SINGLE-001 | keep | one short sentence, everyday code |
| 38 | Q3 | RH8020:26, RH8021:26, RH8022:26, RH8023:26, RH8024:26, RH8025:26, RH8028:26, RH8029:26 | *Exceptions*: "A method that explicitly implements an interface member, such as `void IDisposable.Dispose()`, is not reported. Its description belongs to the interface member …" (worded per kind) | declaration or name exempted by design | SHARED-DOC-009 | shorten → end of the first paragraph of *Description*: "An explicit interface implementation, such as `void IDisposable.Dispose()`, is not reported." (each page keeps its own example) | everyday code; the reason and the heading go |
| 39 | Q3 | RH8020:28, RH8022:28, RH8024:28, RH8028:28 | *Exceptions*: "A method that overrides a base method is reported like any other. Writing `<inheritdoc/>` on it satisfies the rule …" (worded per kind) | declaration or name exempted by design | SHARED-DOC-001, SHARED-DOC-005 | shorten → end of *How to fix it*: "On an override, `<inheritdoc/>` is enough." | it is advice on the fix, not an exception |
| 40 | Q3 | RH8032:24, RH8033:24 | *Exceptions*: "An extension declaration with no documentation at all is not reported here. RH8031 asks for the summary first …" | declaration or name exempted by design | SHARED-DOC-011 | shorten → end of *Description*: "A declaration without any documentation is handled by RH8031." | cross-reference |
| 41 | Q3 | RH8032:26, RH8033:26 | *Exceptions*: "A declaration documented with `<inheritdoc/>` is not reported either …" | declaration or name exempted by design | SHARED-DOC-011 | remove | an extension declaration has nothing to inherit from in normal code |
| 42 | Q3 | RH8034:12 | "… every operator this rule applies to is `public`, since an explicit interface implementation … is excluded from documentation requirements entirely …" | declaration or name exempted by design | RH8034-001, SHARED-DOC-009 | shorten → the sentence ends after "this one does not distinguish accessibility." | corner case with its reason |
| 43 | Q4 | RH6003:12 | "Indentation before a semicolon on a continuation line is left unchanged." | token at the start or end of a wrapped line | RH6003-002 | remove | the main sentence can say "on the same line" itself |
| 44 | Q4 | RH6008:12 | "Indentation before a bracket that begins a continuation line is left unchanged." | token at the start or end of a wrapped line | RH6008-001 | remove | the main sentence can say "on the same line" itself |
| 45 | Q4 | RH6011:12, RH6012:12, RH6014:12 | "Indentation before a bracket that begins a continuation line is left unchanged." | token at the start or end of a wrapped line | RH6011-001, RH6012-001, RH6014-001 | remove | the main sentence can say "on the same line" itself |
| 46 | Q4 | RH6015:12 | "Indentation before a nullable type symbol that begins a continuation line is left unchanged." | token at the start or end of a wrapped line | RH6015-001 | remove | the main sentence can say "on the same line" itself |
| 47 | Q4 | RH6017:12 | "Indentation before an operator that begins a continuation line is left unchanged." | token at the start or end of a wrapped line | RH6017-001 | remove | the main sentence can say "on the same line" itself |
| 48 | Q4 | RH6009:12 | "A brace that starts its own line is already separated and is not reported, and braces that belong to an interpolated string … are left alone." | token at the start or end of a wrapped line | RH6009-001, RH6009-002 | remove | the main sentence can say "on the same line" itself |
| 49 | Q4 | RH6010:12 | the same sentence for the closing brace | token at the start or end of a wrapped line | RH6010-001, RH6010-002 | remove | the main sentence can say "on the same line" itself |
| 50 | Q4 | RH6021:14 | "When the colon or one of its neighbours starts a new line, that side is positioned by the surrounding indentation …" | token at the start or end of a wrapped line | RH6021-002 | shorten → first sentence of *Description*: "A colon `:` must carry one space in front of it and one space behind it where the neighbouring code is on the same line." | the main sentence can say "on the same line" itself |
| 51 | Q4 | RH6023:14 | "Operators that wrap to a new line are left untouched." | token at the start or end of a wrapped line | SHARED-OPSPACE-002 | shorten → first sentence: "An assignment operator must be separated from the token before it and the token after it on the same line by exactly one space." | the main sentence can say "on the same line" itself |
| 52 | Q4 | RH6024:14 | "Operators that wrap to a new line are left untouched." | token at the start or end of a wrapped line | SHARED-OPSPACE-002 | shorten → first sentence: "A binary operator must be separated from the token before it and the token after it on the same line by exactly one space." | the main sentence can say "on the same line" itself |
| 53 | Q4 | RH5203:14 | "Only an argument that starts its own line is checked. An argument that follows a leading comma, such as `, 2` … is not reported." | token at the start or end of a wrapped line | RH5203-001 | shorten → first sentence: "… span multiple lines, each argument that starts a line is aligned to the column immediately after the opening parenthesis." | the main sentence can say "on the same line" itself |
| 54 | Q5 | RH1002:26 | "`Contains` and `SequenceEqual` are checked only as `System.Linq.Enumerable` methods. Calls … that bind to other types — for example … `Queryable`, or the span overloads on `MemoryExtensions` … — are not reported." | neighbouring construct the rule does not check | RH1002-003 | shorten → "`Contains` and `SequenceEqual` are checked only as LINQ methods, not as methods of a type of their own such as `List<T>.Contains`." | look-alike, but the list is long |
| 55 | Q5 | RH5105:14 | "Parenthesized lambdas are outside this rule because … Simple lambdas have no parameter list and are also outside this rule." | neighbouring construct the rule does not check | RH5105-001 | shorten → "Lambdas are not checked." | look-alike; the reasoning goes |
| 56 | Q5 | RH5107:12 | "The commas of an argument list are not checked." | neighbouring construct the rule does not check | RH5107-001, non-goal | keep | look-alike |
| 57 | Q5 | RH5112:14 | "When properties are read before the first call (`settings.Items.Where(...)`), the first call may start a new line …" | neighbouring construct the rule does not check | RH5112-001 | keep | everyday chain; an earlier maintainer-approved change kept it |
| 58 | Q5 | RH5112:14 | "An index access such as `?[0]` is not a member access and is not reported." | neighbouring construct the rule does not check | RH5112-001 (SHARED-CHAIN-001) | remove | rare shape |
| 59 | Q5 | RH5113:14 | "An expression-bodied property is not covered. Its semicolon terminates the expression body rather than the declaration." | neighbouring construct the rule does not check | RH5113-001 | keep | look-alike; wording answered by the maintainer (`token-alone-joins`, question 14) |
| 60 | Q5 | RH5116:12 | "A `!` directly in front of `.` or `?.` is part of a member access and is not reported by this rule." | neighbouring construct the rule does not check | RH5116-001 | keep | look-alike |
| 61 | Q5 | RH5201:19 | "Argument lists, index accesses … and a `!` that is not followed by `.` belong to the member in front of them. They are not aligned on their own and are not reported." | neighbouring construct the rule does not check | SHARED-CHAIN-001, RH5201-001, RH5201-002 | remove | says only that a chain is aligned by its member accesses, which the list above it says |
| 62 | Q5 | RH5403:14 | "An empty body such as `while (Wait()) { }` is not reported, because there is no statement to move …" | neighbouring construct the rule does not check | RH5403-001 | remove | the first sentence says "that contains at least one statement" |
| 63 | Q5 | RH5404:14 | "A type written without a brace body at all — `internal class Marker;` … — is not reported." | neighbouring construct the rule does not check | RH5404-001 | keep | look-alike; it is what the fix writes |
| 64 | Q5 | RH5404:22 | "Enum members that share a line between braces on lines of their own are not reported by this rule." | neighbouring construct the rule does not check | RH5404-005, non-goal | keep | answered by the maintainer (`enum-members-per-line`, item 6) |
| 65 | Q5 | RH5206:20 | "Arms that share a line with a previous arm are not required to align — the rule never asks you to split arms apart." | neighbouring construct the rule does not check | RH5206-001 | keep | answered by the maintainer (`switch-arms-argument-lists`, rule page question) |
| 66 | Q5 | RH5417:22 | "Expression-bodied members, expression-bodied lambdas, auto-property accessor lists, and control-flow or other non-function blocks are not affected by this rule." | neighbouring construct the rule does not check | RH5417-002 | shorten → moved from *How to fix it* to *Description*: "Auto-property accessor lists (`{ get; set; }`) and the blocks of control-flow statements are not checked." | look-alike; an expression body has no braces |
| 67 | Q5 | RH6004:24 | *Exceptions*: "`#region` and `#endregion` are indented together with the code they surround and are not reported." | neighbouring construct the rule does not check | RH6004-002 | shorten → moved to *Description*: "`#region` and `#endregion` are indented with the code they surround and are not reported." | the title alone would be wrong; the heading goes |
| 68 | Q5 | RH6016:14 | "The `?` of a conditional expression … and the `?` of a nullable type … are not member access symbols …" | neighbouring construct the rule does not check | RH6016-002 | keep | look-alike, names RH6015 |
| 69 | Q5 | RH6017:12 | "Only the postfix form is covered; a prefix `++value` is a different shape and is not reported here." | neighbouring construct the rule does not check | RH6017-002 | keep | look-alike; the title names both forms |
| 70 | Q5 | RH6021:12 | "Colons in other positions — a case label, a conditional expression, a named argument — keep their own spacing and are not reported." | neighbouring construct the rule does not check | RH6021-002 | keep | look-alike; the title names every colon |
| 71 | Q5 | RH6024:12 | "The pattern forms of `is`, such as `value is null` …, are a different shape and are not reported here." | neighbouring construct the rule does not check | RH6024-002 | remove | one extra space next to an `is` pattern is a rare question |
| 72 | Q5 | RH7002:20 | "Nested types inside another type are not affected by this rule." | neighbouring construct the rule does not check | RH7002-002 | keep | look-alike |
| 73 | Q5 | RH7003:14 | "A file with several namespaces, or with a type outside the namespace, is not reported. Split it up first, as RH7001 and RH7002 ask." | neighbouring construct the rule does not check | RH7003-002 | keep | says what to do first and names the rules |
| 74 | Q5 | RH7303:14 | "Regions that group the members of a type, a namespace, or a file are the intended use and are not reported." | neighbouring construct the rule does not check | RH7303-002 | keep | look-alike |
| 75 | Q5 | RH7305:14 | "Types nested inside another type are not reported; the enclosing type's regions already group them." | neighbouring construct the rule does not check | SHARED-TYPEREGION-001 | keep | everyday code |
| 76 | Q5 | RH7305A:15 | "A type whose members are all of one kind … is never reported … types nested inside another type are not reported …" and the example *Not a violation (single member kind)* | neighbouring construct the rule does not check | RH7305A-002, SHARED-TYPEREGION-001 | keep | it is the difference between RH7305A and RH7305 |
| 77 | Q5 | RH7308:32 | "A member is judged by the innermost region around it: … and is not checked when that label is not recognized. Nested types (including delegates and enums) are out of scope, and labels that contain no recognized member-kind noun … are ignored." | neighbouring construct the rule does not check | RH7308-001, RH7308-002 | shorten → "A member is judged by the innermost region around it. Nested types are not checked." | the bullet above already says which labels are not recognized |
| 78 | Q5 | RH7309:20 | "Ordering *within* a category is out of scope and stays with the category-specific rules (…)." | neighbouring construct the rule does not check | RH7309-002, non-goal | keep | cross-reference |
| 79 | Q5 | RH7311:12 | "Identical descriptions in nested types or in other files are not affected — only sibling regions of one type are compared." | neighbouring construct the rule does not check | RH7311-002 | keep | everyday code |
| 80 | Q5 | RH7501:14 | "The rule reports only that closing `break`: … A `break` in the middle of a block, or a block followed by further statements, is left alone." | neighbouring construct the rule does not check | RH7501-001 | remove | the paragraph above names the `break` that ends the section |
| 81 | Q5 | RH8306:16 | "The rule applies only to the `<summary>` element of properties. Other documentation elements and other member kinds are not covered." | neighbouring construct the rule does not check | RH8306-001 | keep | look-alike |
| 82 | Q5 | RH8307:12 | "Elements nested inside another element, such as `<para>` or `<b>`, are not checked." | neighbouring construct the rule does not check | RH8307-002 | keep | the page change of an accepted change doc (`documentation-rules-reported-elements`) |
| 83 | Q5 | RH8308:22 | "A second XML element after the closing tag … is not reported here; RH8304 is the rule that asks for elements on separate lines." | neighbouring construct the rule does not check | RH8308-001 (reports text only) | keep | cross-reference |
| 84 | Q5 | RH5048:20 | "A comment before a later member access of the chain is not reported." | neighbouring construct the rule does not check | RH5048-001 | keep | tells where the comment may go |
| 85 | Q5 | RH5047:24 | *Exceptions*: "An accessor with a body is a declaration of its own, so a comment above it is not reported." | neighbouring construct the rule does not check | RH5047-001 | remove | *Description* says "whose accessors have no body" |
| 86 | Q5 | RH4116:12, RH4118:12 | "Tuple types without element names are not reported." (RH4118: "Tuple expressions …") | neighbouring construct the rule does not check | RH4116-001, RH4118-001 | keep | one short sentence, everyday code |
| 87 | Q6 | RH5035:24, RH5038:24, RH5039:24, RH5043:24, RH5044:24 | *Exceptions*: "A comment directly before a binary operator or before a later call of a method chain is not reported." | comment inside code nested in the construct | SHARED-COMMENT-008, SHARED-COMMENT-009 | remove | corner case |
| 88 | Q6 | RH5038:25 | *Exceptions*: "A comment inside a nested block, initializer, switch expression, pattern, or query is not reported, for example above a statement inside a lambda." | comment inside code nested in the construct | SHARED-COMMENT-006 | shorten → end of *Description*: "A comment inside the body of a lambda argument is not reported." | everyday code |
| 89 | Q6 | RH5039:25, RH5043:25, RH5044:25 | the same bullet | comment inside code nested in the construct | SHARED-COMMENT-006 | remove | a nested block in a statement header, a base list, or an attribute list is rare |
| 90 | Q7 | RH5023:26+27 | *Exceptions*: empty lines inside a multiline string literal; empty lines inside a block or documentation comment | text of a string or a comment | RH5023-002, SHARED-DIAG-003 | remove → one shared sentence in `general-notes.md` (question 7) | applies to every rule that checks layout or spacing |
| 91 | Q7 | RH5601:12 | "… outside of string, character, interpolated-string, raw-string, and UTF-8 string literals. … Tabs inside literal content are … left untouched. Tabs inside comments … are exempt for the same reason …" | text of a string or a comment | RH5601-002, SHARED-DIAG-003 | shorten → "Tab characters must not appear in source code. All indentation and horizontal spacing must use spaces." | as RH5023 |
| 92 | Q7 | RH5602:12+15 | "Trailing whitespace inside string, interpolated-string and raw-string literals is part of the value … Trailing whitespace inside comments … is exempt for the same reason tabs are exempt there under RH5601 …" | text of a string or a comment | RH5602-001, RH5602-002, SHARED-DIAG-003 | shorten → "A line must not end with spaces or tabs before the line break." | as RH5023 |
| 93 | Q8 | RH3209:14, RH3210:14 | "The rule reports only when the project's C# language version allows the expression-bodied form (C# 6 or later, and C# 7 or later for a getter that throws)." | language version the rule needs | SHARED-GETONLY-001 | keep | holds for a whole project |
| 94 | Q8 | RH5412:16, RH5413:16, RH5414:16, RH5415:16, RH5416:16 | "The rule reports only when the project's C# language version allows the semicolon form (C# 12 or later for an empty class)." (RH5415: C# 9; RH5416: C# 10) | language version the rule needs | RH5412-001, RH5413-001, RH5414-001, RH5415-001, RH5416-001 | keep | holds for a whole project |
| 95 | Q8 | RH7003:12 | "… and only in projects that use C# 10 or later, where file-scoped namespaces exist." | language version the rule needs | RH7003-001, RH7003-003 | keep | holds for a whole project |
| 96 | Q9 | RH7103:14 | "Explicit interface implementations are compared only with each other. Extension blocks and `partial` nested types without an accessibility modifier are not compared with any member. The members inside an extension block are compared with each other, and not with …" | member an ordering rule does not compare | RH7103-003, RH7103-010, SHARED-ORDACC-004, SHARED-ORDACC-005, SHARED-ORDACC-006 | remove → the paragraph keeps only "A static constructor must appear before every instance constructor, whatever their accessibility." | corner cases |
| 97 | Q9 | RH7110:28 | "Static constructors, explicit interface implementations, extension blocks, and `partial` nested types … are not compared with any member. The members inside an extension block are compared with each other, and not with …" | member an ordering rule does not compare | RH7110-005, RH7110-006, SHARED-ORDACC-003 to SHARED-ORDACC-006 | remove → the paragraph keeps only its first sentence, on the default accessibility | corner cases |
| 98 | Q10 | RH5408:41 | *Exceptions*: "an accessor (`get`, `set`, or `init`) carries its own attribute — RH5530 and RH5531 decide …" | layout of a compact property | RH5408-002 | remove | *Description* says "none of them carries its own attribute list" |
| 99 | Q10 | RH5408:42 | *Exceptions*: "the initializer value spans several lines by itself" | layout of a compact property | RH5408-002 | shorten → end of the second paragraph of *Description*: "A property whose initializer spans several lines by itself is not reported." | everyday code, such as an object initializer |
| 100 | Q10 | RH5408:43 | *Exceptions*: "the signature is already wrapped over more than one line" | layout of a compact property | RH5408-002 | remove | rare |
| 101 | Q10 | RH5527:27 | *Exceptions*: "A return value attribute on an accessor of a one-line auto-property or auto-indexer … is not reported. Breaking the attribute out would turn …" | layout of a compact property | RH5527-001 (SHARED-ATTR-006) | remove | a `return:` attribute on an accessor is rare |
| 102 | Q10 | RH5530:12 | *Description*: "On a property, indexer, or event whose declaration is single line — once any attribute list of its own is set aside — the accessor attribute stays where it is and the rule does not report." | layout of a compact property | SHARED-ATTR-006 for an auto-property or auto-indexer; **none** for the other one-line owners (gap 1) | keep | it is half of what the rule asks for |
| 103 | Q10 | RH5530:31 | *Exceptions*: the same statement again, with its reason and the case of a property-level attribute | layout of a compact property | as the row above | remove | repeats *Description*, so nothing leaves the page |
| 104 | Q10 | RH5531:17 | *Description*: "On a property whose declaration is single line … all attributes on an accessor share one list" | layout of a compact property | RH5531-002 for an auto-property or auto-indexer; **none** for the other one-line owners (gap 2) | keep | it is half of what the rule asks for |
| 105 | Q10 | RH5531:19+35 | "An initializer after the accessor list does not change this, however many lines it spans."; *How to fix it*: "… and a property whose initializer continues over the following lines, such as …" | layout of a compact property | RH5531-002 (SHARED-ATTR-006) | remove | corner case |
| 106 | — | RH1001:25 | "Where the same declaration can be initialized in more than one way — … — the exemption applies only if every one of those creations supplies a comparer." | clear: exception or corner case | RH1001-003 | remove | corner case; the exemption itself stays |
| 107 | — | RH1002:24 | whole paragraph on `Contains` with a `KeyValuePair<TKey, TValue>` on a dictionary | clear: exception or corner case | RH1002-004 | remove | named by the issue |
| 108 | — | RH3001:24 | section *Exclusions*: "Only operands of type `bool` are reported. Operands of type `bool?` are skipped because … user-defined `operator !` …" | clear: exception or corner case | RH3001-002 | remove | named by the issue |
| 109 | — | RH3104:24 | section *Exclusions*, first paragraph | clear: exception or corner case | RH3104-002 | remove | exception; *Description* says "when the intent is just the default value" |
| 110 | — | RH3104:26 | section *Exclusions*, second paragraph | clear: exception or corner case | RH3104-002 | remove | corner case |
| 111 | — | RH3204:14 | paragraph on strings converted to `FormattableString` or `IFormattable`, with CS0029 | clear: exception or corner case | RH3204-001 | remove | exception with its compiler reasoning |
| 112 | — | RH5301:12 | "When a leading comment shares one of those lines, the comment provides the alignment anchor." | clear: exception or corner case | SHARED-INIT-001 | remove | corner case |
| 113 | — | RH6002:26+27+28 | section *Exceptions*: `int[,]`; `Dictionary<,>`; the alignment comma of `$"{value,-10}"` | clear: exception or corner case | RH6002-003 | remove | named by the issue |
| 114 | — | RH6018:24, RH6019:24, RH6020:24 | section *Exceptions*: `- -value`, `+ +value`, `& &value` | clear: exception or corner case | RH6018-002, RH6019-002, RH6020-002 | remove | corner case |
| 115 | — | RH7207:20 | "— spelled exactly `System`, so a root such as `system` is not treated as the framework group"; ", ignoring case, and fall back to a case-sensitive comparison when two roots differ only in case" | clear: exception or corner case | SHARED-USING-005, SHARED-USING-006 | shorten → "The `System` root comes first. Sort the remaining root-namespace groups alphabetically." | corner case |
| 116 | — | RH7302:22 | "The rule only looks at the first character of the description. A description that starts with a digit, a symbol, or an already-capitalized word is left alone." | clear: exception or corner case | RH7302-002 | remove | corner case |
| 117 | — | RH7310:12 | "A region is reported only when the code between … is truly empty … Regions that wrap comments, disabled code (`#if false`), or other directives are treated as having content and are left alone …" | clear: exception or corner case | RH7310-001, RH7310-002 | shorten → "This rule reports a `#region` that wraps nothing but blank lines." | named by the issue |
| 118 | — | RH7310:16 | *Why*: "Comments inside a region are meaningful content — a region that documents intent with comments is preserved rather than removed." | clear: exception or corner case | RH7310-002 | remove | same exception |
| 119 | — | RH7310:45 | example section *Not reported* | clear: exception or corner case | RH7310-002 | remove | same exception |
| 120 | — | RH8202:12 | "A `<value>` tag inside a `<code>` or `<example>` element is sample text and is not reported." | clear: exception or corner case | RH8202-001 | remove | corner case |
| 121 | — | RH8203:16 | "Two forms are deliberately left alone. An `<inheritdoc/>` nested inside another element … is not reported, and neither is `<inheritdoc cref="..."/>` …" | clear: exception or corner case | RH8203-001 | shorten → end of *How to fix it*: "To reuse the documentation of an unrelated declaration, write `<inheritdoc cref="..."/>`." | named by the issue; the `cref` form is a way to fix the code |
| 122 | — | RH8303:30 | "Text inside a string that merely looks like a comment or a directive does not create an exemption …" | clear: exception or corner case | RH8303-003 (only a comment or directive exempts), SHARED-DIAG-003 | remove | goes with the exemptions |
| 123 | — | RH8306:35 | "The leading-verb check still applies to Boolean properties. For example, …" | clear: exception or corner case | RH8306-003 | remove | corner case; named by the issue as part of `RH8306.md:37-39`'s section |
| 124 | — | RH8306:37 | "A verb further along in the summary is fine — only the first word is examined, so …" | clear: exception or corner case | RH8306-003 | remove | named by the issue; the list above says "begins with" |
| 125 | — | RH8306:39 | "An empty summary and a property that inherits its documentation with `<inheritdoc/>` are not reported by this rule." | clear: exception or corner case | RH8306-001 | remove | named by the issue |
| 126 | — | RH8309:27 | "Non-standard custom elements are tolerated and do not trigger the rule. The code fix keeps such elements in their original positions …" | clear: exception or corner case | RH8309-002, RH8309-004 | remove | corner case |
| 127 | — | RH4001:44 | section *Exceptions*: "Only the file name segment before the first dot has to match …" with its example | clear: form the rule accepts as correct | RH4001-002 | remove | *Description* says it |
| 128 | — | RH4001:53+62 | section *Exceptions*: the 14-digit timestamp prefix of migration files, its example, and "The code fix keeps the prefix …" | clear: form the rule accepts as correct | RH4001-002 | shorten → in *Description*: "A 14-digit timestamp prefix, as in the migration files `20210501083748_InitialCreate.cs`, is ignored, and the code fix keeps it." | an accepted form is described in prose; the maintainer decided that the page says the fix keeps the prefix (`rh4001-rh4009-names`) |
| 129 | — | RH4001:64 | section *Exceptions*: "A generic type is expected in a file whose name carries its type parameters in curly braces …" with its example | clear: form the rule accepts as correct | RH4001-003 | shorten → in *Description*: "A generic type belongs in a file such as `Cache{TKey,TValue}.cs`." | it says how to satisfy the rule |
| 130 | — | RH5102:14+24 | "Multi-line arguments … are allowed as long as each argument starts on its own line."; "Both of the following are accepted …" | clear: form the rule accepts as correct | RH5102-001 | keep | `create-rule-doc` asks for accepted layouts in prose |
| 131 | — | RH5304:29 | "A single-line nested collection that already fits on the assignment line is also accepted …" | clear: form the rule accepts as correct | RH5304-001, RH5304-002 | keep | accepted layout |
| 132 | — | RH5401:12 | "The expression itself may still wrap onto following lines …" | clear: form the rule accepts as correct | RH5401-001 | keep | accepted layout |
| 133 | — | RH5419:12 | "The expression itself may continue on following lines …" | clear: form the rule accepts as correct | RH5419-001 | keep | accepted layout |
| 134 | — | RH5111:20 | "Multiline values are still allowed as long as they begin on the `=` line." | clear: form the rule accepts as correct | RH5111-002 | keep | accepted layout |
| 135 | — | RH7301:12 | "The comparison is forgiving about presentation: … `#endregion Methods` and `#endregion // Methods` both close …" | clear: form the rule accepts as correct | RH7301-001 (SHARED-REGDESC-001) | keep | accepted form |
| 136 | — | RH8306:26 | "Boolean and nullable Boolean properties may instead use a question-form summary ending in `?` …" | clear: form the rule accepts as correct | RH8306-002 | keep | accepted form |
| 137 | — | RH2004:18 | "Partial type declarations are handled exclusively by RH7104 …" | clear: names the rule that handles the case | RH2004-002 | keep | cross-reference |
| 138 | — | RH4105:14 | "Record primary-constructor parameters … are handled by RH4120 instead." | clear: names the rule that handles the case | RH4105-002 | keep | cross-reference |
| 139 | — | RH4106:14 | "`const` fields … are handled by RH4110 instead. `private protected` fields are handled by RH4107." | clear: names the rule that handles the case | RH4106-001, SHARED-CASING-004 | keep | cross-reference |
| 140 | — | RH4107:14, RH4108:14 | "This rule also covers `private protected` fields. `protected internal` fields … are handled by RH4108 instead." (RH4108: the reverse) | clear: names the rule that handles the case | SHARED-CASING-004 | keep | cross-reference |
| 141 | — | RH4111:18, RH4112:18, RH4113:18 | "`private protected` properties are handled by RH4112 instead." and its counterparts | clear: names the rule that handles the case | SHARED-CASING-004 | keep | cross-reference |
| 142 | — | RH4115:14 | "Variables declared by a deconstruction are handled by RH4117 instead, and local constants by RH4128." | clear: names the rule that handles the case | RH4115-002, RH4115-005 | keep | cross-reference |
| 143 | — | RH4128:14 | "Local variables that are not constants are handled by RH4115." | clear: names the rule that handles the case | RH4128-001 | keep | cross-reference |
| 144 | — | RH5005:12 | "… not `using` directives … A `using` declaration … is a local declaration, which RH5029 checks instead." | clear: names the rule that handles the case | RH5005-001 | keep | cross-reference |
| 145 | — | RH5405:14, RH5406:14 | "Multi-line brace-less child statements are reported by RH5406 instead …" and its counterpart | clear: names the rule that handles the case | RH5405-001, RH5406-001 | keep | cross-reference |
| 146 | — | RH5407:14 | "… it is reported only when an `if`-`else` mixes the two styles. A brace-less branch is reported by RH5405 or RH5406 in its own right …" | clear: names the rule that handles the case | RH5407-001 | keep | cross-reference |
| 147 | — | RH5513:15, RH5514:15 | "Accessor attributes are not covered here; RH5530 reports on those instead." (RH5514: RH5531) | clear: names the rule that handles the case | RH5513-002, RH5514-002 | keep | cross-reference |
| 148 | — | RH5515:17, RH5516:17, RH5517:17, RH5518:17 | "Attribute lists on a parameter or a type parameter are not covered here … RH5523 reports on the parameter lists instead …" | clear: names the rule that handles the case | SHARED-ATTR-003 | keep | cross-reference |
| 149 | — | RH6007:12, RH6008:12 | "The opening bracket of an attribute is covered separately by RH6013." (RH6008: RH6014) | clear: names the rule that handles the case | RH6007-001, RH6008-001 | keep | cross-reference |
| 150 | — | RH7401:14, RH7402:14, RH7403:14, RH7404:14 | "An override that also implements an interface method remains governed by this rule. RH7409 does not apply to it …" | clear: names the rule that handles the case | RH7401-001, RH7409-002 and their counterparts | keep | cross-reference |
| 151 | — | RH7409:14+22, RH7410:14+22, RH7411:14+22, RH7412:14+22 | "Override methods are excluded. When an override also implements an interface method, RH7401 governs it …"; "Except for overrides, this applies to both explicit and implicit implementations." | clear: names the rule that handles the case | RH7409-001, RH7409-002 and their counterparts | keep | cross-reference |
| 152 | — | RH8001:14, RH8002:14, RH8003:14, RH8004:14, RH8005:14, RH8006:14, RH8007:14, RH8008:14, RH8009:14, RH8010:14, RH8011:14, RH8012:14, RH8013:14, RH8014:14, RH8015:14, RH8016:14, RH8017:14, RH8018:14, RH8020:14, RH8021:14, RH8022:14, RH8023:14, RH8024:14, RH8025:14, RH8026:14, RH8027:14, RH8028:14, RH8029:14, RH8035:14, RH8036:14 | the paragraph on which declarations count as private | clear: names the rule that handles the case | SHARED-DOC-002, SHARED-DOC-003 | keep | put there on the maintainer's answer (thoenissen/Reihitsu#1053) |
| 153 | — | RH8031:12 | "The members written inside the block are covered by the ordinary member documentation rules." | clear: names the rule that handles the case | SHARED-DOC-001 | keep | cross-reference |
| 154 | — | RH1001:21 | "For dictionary types, only the key type is checked. A struct used only as a dictionary value does not trigger the rule." | clear: definition of what the rule measures or compares | RH1001-001 | keep | normal scope |
| 155 | — | RH1001:25 | "Creating the collection with your own `IEqualityComparer<T>` … is exempt …" | clear: definition of what the rule measures or compares | RH1001-003, SHARED-EQUAL-002 | keep | it is one of the two fixes the page names |
| 156 | — | RH1001:27, RH1002:36 | "Passing `null` or `EqualityComparer<T>.Default` is not a custom comparer. …" | clear: definition of what the rule measures or compares | SHARED-EQUAL-002 | keep | what does not work as the fix; a reader who tries it stays reported |
| 157 | — | RH1003:12 | "non-constant string concatenation chains with three or more parts"; *Why*: "Short two-part concatenations are ignored by this rule." | clear: definition of what the rule measures or compares | RH1003-001, RH1003-002 | keep | threshold |
| 158 | — | RH2001:12 | the sentences on the `field` keyword, ending in "… keeps the property compliant." | clear: definition of what the rule measures or compares | RH2001-013 | keep | says what is reported; decided by the maintainer (`rh2001-auto-property-only`) |
| 159 | — | RH2005:12 | "Public fields in structs and record structs, and non-public fields, are outside this rule's scope." | clear: definition of what the rule measures or compares | RH2005-001 | keep | normal scope: which types the rule is about |
| 160 | — | RH2008:14, RH2111:14 | which lines are counted | clear: definition of what the rule measures or compares | RH2008-002, RH2008-003, RH2111-002 to RH2111-004, SHARED-LINES-001 | keep | definition of the measure |
| 161 | — | RH2009:21 | "A method is reported only when it nests at least one `if` … inside another …" | clear: definition of what the rule measures or compares | RH2009-004 | keep | definition of the measure |
| 162 | — | RH3003:20 | "Replace `""` with `string.Empty` where a compile-time constant is not required." | clear: definition of what the rule measures or compares | RH3003-002 | keep | normal scope in a clause; kept by an earlier decision (`rh3002-rh3003-named-constructs`) |
| 163 | — | RH3101:12 | `base.` "when the current type does not provide its own implementation …" | clear: definition of what the rule measures or compares | RH3101-002 | keep | it is the rule |
| 164 | — | RH3105:12 | `this.` "when they are not needed for disambiguation" | clear: definition of what the rule measures or compares | RH3105-002 | keep | it is the rule |
| 165 | — | RH4125:12 | "… designations outside a `foreach` iteration declaration" | clear: definition of what the rule measures or compares | RH4125-002 | keep | normal scope in a clause |
| 166 | — | RH5109:12 | "A line break directly after the opening parenthesis or before the closing parenthesis alone does not make the list multi-line." | clear: definition of what the rule measures or compares | RH5109-001 | keep | answered by the maintainer (`rh5109-parameters-on-one-line`) |
| 167 | — | RH5308:12 | "A conditional that fits on a single line is never reported." | clear: definition of what the rule measures or compares | RH5308-001 | keep | normal scope |
| 168 | — | RH5524:16, RH5529:17 | "Only lists that name the same target are merged: … is reported, whereas … is not, because merging it would …" | clear: definition of what the rule measures or compares | RH5524-001, RH5529-001, SHARED-ATTR-015 | keep | definition of what is merged |
| 169 | — | RH7102:12, RH7103:12, RH7109:12, RH7110:28 | "A … without an accessibility modifier counts with the accessibility it has by default: …" | clear: definition of what the rule measures or compares | SHARED-ORDACC-002 | keep | definition; same kind as the RH8001 paragraph |
| 170 | — | RH7103:28, RH7110:32 | section *Region scope* | clear: definition of what the rule measures or compares | RH7103-004, RH7110-003 | keep | everyday code: most types here have regions |
| 171 | — | RH7110:26 | section *Scope*: "Members of different kinds … are not compared against each other …" | clear: definition of what the rule measures or compares | RH7110-002 | keep | normal scope |
| 172 | — | RH7203:12, RH7204:12 | "… only directives sharing a root namespace are compared with each other. RH7207 governs the order of the groups themselves." | clear: definition of what the rule measures or compares | RH7203-002, SHARED-USING-004 | keep | definition |
| 173 | — | RH7308:30 | the bullets on which labels are recognized, ending in "A label that contains any other word, such as `Helper methods`, is not recognized." | clear: definition of what the rule measures or compares | RH7308-002 | keep | definition |
| 174 | — | RH8019:12 | "Unlike the paired rules … this one does not distinguish accessibility, because a destructor has none." | clear: definition of what the rule measures or compares | RH8019-001 | keep | normal scope |
| 175 | — | RH8301:12 | "… further indentation is kept: nested list items and indented examples are not reported." | clear: definition of what the rule measures or compares | RH8301-001 | keep | everyday code |
| 176 | — | RH8304:20 | "Keep inline elements such as `<see/>` inside text …" | clear: definition of what the rule measures or compares | RH8304-002 | keep | advice on the fix |
| 177 | — | RH8309:35 | "Several elements of one kind, such as the `<param>` elements, keep the order they are written in; this rule does not check their order among themselves." | clear: definition of what the rule measures or compares | RH8309-002 | keep | everyday code |
| 178 | — | RH4009:14, RH8402:14 | "The rule is inactive until you configure it. …" | clear: configuration the rule needs | RH4009-001, RH8402-001 | keep | the reader has to act on it |
| 179 | — | RH0002:12 | the documentation rules see nothing without XML documentation | clear: configuration the rule needs | RH0002-001 | keep | it is the rule |

## Behaviors no requirement states

Both concern text that the recommendation keeps, so neither widens the lane. Writing either requirement would add a test and widen it to tests.

1. **RH5530** (`RH5530.md:12-15`, `:31-35`): the page says a one-line property, indexer, or event is never reported. RH5530-001 demands the report for an owner that spans more than one line, and SHARED-ATTR-006 exempts only a one-line property or indexer whose accessors have no body. No requirement states the result for a one-line property or indexer whose accessor has a body, or for a one-line event. Real behavior: not reported, as the page says.
2. **RH5531** (`RH5531.md:17-19`): the page says all attributes of an accessor share one list on a one-line property. RH5531-002 states this only where SHARED-ATTR-006 applies. No requirement states the result for a one-line property whose accessor has a body, or for a one-line event. Real behavior: the second list is reported, as the page says.

The *Exceptions* section of RH5530 repeats its *Description*, so removing it takes no behavior off the page.

## Output questions

One rule stands behind all ten recommendations: **a page keeps what an exemption says, in one sentence without the reason, when a reader meets the exempted code every day and the title or description alone would be wrong about it; everything else goes.** Each question can be answered on its own. The page lists are complete. Each text shown is the page's text; "end of *Description*" means the sentence is added to the last paragraph there.

### 1 · RH5001 to RH5032, RH8303 · positions where no blank line is needed

Before (`RH5017.md`, *fixed-Statement should be preceded by a blank line*):

```markdown
## Description

A `fixed` statement that follows another statement in the same block or `switch` section should be separated from it by a blank line.

## Exceptions

Nothing is reported, and no blank line is needed, when the `fixed` statement:

- is the first statement of its block, or the first statement under a `case` or `default` label;
- is the body of a statement that is written without braces — for example the single statement after `while`, `for`, `foreach`, `using`, `lock`, `fixed`, `do`, or `else`;
- directly follows a preprocessor directive such as `#if`, `#endif`, or `#region`;
- is a top-level statement in a file that has no enclosing type.
```

After, A (recommended) — the section goes; *Description* stays as it is:

```markdown
## Description

A `fixed` statement that follows another statement in the same block or `switch` section should be separated from it by a blank line.
```

After, B — the section goes; *Description* gains one sentence:

```markdown
A `fixed` statement that follows another statement in the same block or `switch` section should be separated from it by a blank line. The first statement of a block and a statement directly below a preprocessor directive need none.
```

B adds the sentence, worded for the page's statement, on the 18 statement pages (RH5001 to RH5010, RH5012 to RH5019); the other eight pages read as under A.

After, C: unchanged.

Both sides of the boundary: "is the first statement of its block" (`RH5017.md:26`) goes under A; "directly follows another `yield` statement" (`RH5019.md:26`) is question 2.

Pages (26): RH5001 to RH5021, RH5029 to RH5032, RH8303 — inventory rows marked Q1.

Why A: *Description* already says "follows another statement in the same block", which rules out the first, second, and fourth bullet; the directive is a corner case.

### 2 · RH3201, RH5010, RH5019 to RH5021, RH5029 to RH5032, RH8303 · code the rule keeps together on purpose

Before (`RH5019.md`, *yield-Statement should be preceded by a blank line*):

```markdown
A `yield` statement that follows another statement in the same block or `switch` section should be separated from it by a blank line. This covers both `yield return` and `yield break`.

## Exceptions

- directly follows another `yield return` or `yield break` statement, so a run of `yield` statements stays grouped together;
```

After, A (recommended):

```markdown
A `yield` statement that follows another statement in the same block or `switch` section should be separated from it by a blank line. This covers both `yield return` and `yield break`. Consecutive `yield` statements may stay together without one.
```

After, B: the bullet goes and no sentence replaces it.

After, C: the bullet stays under *Exceptions*.

The sentences A writes, complete:

| Page | Sentence at the end of *Description* |
|---|---|
| RH3201 | An empty `//` line between two other `//` lines is a paragraph break and is not reported. |
| RH5010 | The `break` that ends a `case` or `default` section needs none. |
| RH5019 | Consecutive `yield` statements may stay together without one. |
| RH5020 | The first comment inside a block and a comment directly below another comment need none. |
| RH5021 | An assignment such as `value = 1;` may follow without one. |
| RH5030 | The `break` that ends a `case` or `default` section needs none. |
| RH5031 | A directive directly below an opening brace needs none. |
| RH5032 | An `#endregion` directly above a closing brace needs none. |
| RH5029 | none: *Description* already says "a statement that is not itself a declaration" |
| RH8303 | none: documentation directly below an ordinary comment is unusual code |

Why A: this is everyday code that the description alone would call a violation; for RH5020, RH5031, and RH5032 the page would even contradict RH5022 and RH5024.

### 3 · RH2001 to RH8034 · declarations and names a rule exempts by design

Before (`RH2101.md`, *Nested classes should not be used*):

```markdown
Do not declare a class inside another type.

Nested `static` classes are exempt and are not reported. A static class carries no instance state, so keeping a small group of helpers next to the type that uses them is accepted here.
```

After, A (recommended) — one sentence, without the reason:

```markdown
Do not declare a class inside another type.

Nested `static` classes are not reported.
```

After, B:

```markdown
Do not declare a class inside another type.
```

After, C: unchanged.

What A gives on each page, complete:

| Pages | Text after A |
|---|---|
| RH2001 | Properties with attributes, explicit interface implementations, and partial properties are not reported. (*Compliant by exemption* goes.) |
| RH2004 | Members of an interface and partial methods are not reported. (The `file` paragraph goes; the sentence on RH7104 stays.) |
| RH2005 | `public const` and `public static readonly` fields are not reported. |
| RH2101 | Nested `static` classes are not reported. |
| RH2102 | Records are not reported. (The sentence on `class Service()` goes.) |
| RH2103 | Record structs are not reported. (The sentence on `struct Dimensions()` goes.) |
| RH4105, RH4123 to RH4127 | The discard identifier `_` is exempt. (unchanged) |
| RH4122 | The discard identifier `_`, override and explicit interface implementation parameters, and record primary constructor parameters are exempt. (unchanged) |
| RH8020 to RH8025, RH8028, RH8029 | An explicit interface implementation, such as `void IDisposable.Dispose()`, is not reported. (each page its own example; *Exceptions* goes) |
| RH8020, RH8022, RH8024, RH8028 | *How to fix it*: On an override, `<inheritdoc/>` is enough. |
| RH8032, RH8033 | A declaration without any documentation is handled by RH8031. (*Exceptions* and the `<inheritdoc/>` case go.) |
| RH8034 | Unlike the paired rules for the other member kinds, this one does not distinguish accessibility. (the explanation behind it goes) |

Both sides of the boundary: "Nested `static` classes" stays; "`file` types … (CS9052)" (`RH2004.md:20`) goes, because few files hold one.

Why A: a reader who sees `[Inject] private IService Service { get; set; }` unreported next to a reported property finds the answer in one line. An earlier accepted change (`rh2001-auto-property-only`) added detail to the RH2001 paragraphs; A drops it.

### 4 · Spacing rules and RH5203 · tokens at a line break

Before (`RH6003.md`, *Semicolons must be spaced correctly*; `RH6023.md`, *Assignment operators must be spaced correctly*):

```markdown
A semicolon must not be preceded by horizontal whitespace on the same line. Indentation before a semicolon on a continuation line is left unchanged.
```

```markdown
An assignment operator must be separated from the token before it and the token after it by exactly one space. This covers …

Operators that wrap to a new line are left untouched.
```

After, A (recommended):

```markdown
A semicolon must not be preceded by horizontal whitespace on the same line.
```

```markdown
An assignment operator must be separated from the token before it and the token after it on the same line by exactly one space. This covers …
```

After, B: unchanged.

Both sides of the boundary: the words "on the same line" stay or are added; the sentence about the other line goes. The colon of a `case` label (`RH6021.md:12`) is question 5.

Pages (13): RH5203, RH6003, RH6008, RH6009, RH6010, RH6011, RH6012, RH6014, RH6015, RH6017, RH6021, RH6023, RH6024. RH6009 and RH6010 also lose "braces that belong to an interpolated string … are left alone". RH5203, RH6021, RH6023, and RH6024 get the reworded first sentence in the inventory; the others only lose the sentence.

Why A: "on the same line" says it in four words.

### 5 · A neighbouring construct the rule does not check

Before (`RH6021.md`, *Colons must be spaced correctly*; `RH5417.md`, *Function and accessor body braces must not share a line*; `RH5403.md`, *Statement must not be on a single line*):

```markdown
Colons in other positions — a case label, a conditional expression, a named argument — keep their own spacing and are not reported.
```

```markdown
Expression-bodied members (`=> ...`), expression-bodied lambdas, auto-property accessor lists (`{ get; set; }`), and control-flow or other non-function blocks are not affected by this rule.
```

```markdown
A block that contains at least one statement must not be written on a single line. […] An empty body such as `while (Wait()) { }` is not reported, because there is no statement to move onto a line of its own.
```

After, A (recommended) — a construct the title could mean stays in one sentence; one the description already leaves out, or a rare one, goes:

```markdown
Colons in other positions — a case label, a conditional expression, a named argument — keep their own spacing and are not reported.
```

```markdown
Auto-property accessor lists (`{ get; set; }`) and the blocks of control-flow statements are not checked.
```

```markdown
A block that contains at least one statement must not be written on a single line.
```

After, B: all of these sentences go, on every page.

After, C: unchanged.

What A does, complete:

| Treatment | Pages |
|---|---|
| keep | RH4116, RH4118, RH5048, RH5107, RH5112 (`settings.Items.Where(...)`), RH5113, RH5116, RH5206, RH5404 (both sentences), RH6016, RH6017 (prefix `++`), RH6021 (other colons), RH7002, RH7003, RH7303, RH7305, RH7305A, RH7309, RH7311, RH8306, RH8307, RH8308 |
| shorten | RH1002 (`List<T>.Contains`), RH5105 (lambdas), RH5417, RH6004 (`#region`, moved out of *Exceptions*), RH7308 |
| remove | RH5047, RH5112 (index access), RH5201, RH5403, RH6024 (`is` patterns), RH7501 |

Why A: "colons" in a title means every colon to a reader, so the page has to say which ones are meant. B would also take back sentences the maintainer answered on RH5113, RH5206, and RH5404.

### 6 · RH5035, RH5038, RH5039, RH5043, RH5044 · comments inside code nested in the construct

Before (`RH5038.md`, *Comments must not be placed inside an argument list*):

```markdown
This rule reports a comment placed inside the argument list of a method call, an object creation, an element access, or an attribute. The rule applies whether or not the comment shares a line with code.

## Exceptions

- A comment directly before a binary operator or before a later call of a method chain is not reported.
- A comment inside a nested block, initializer, switch expression, pattern, or query is not reported, for example above a statement inside a lambda.
```

After, A (recommended) — RH5038 keeps the lambda; the section goes on all five pages:

```markdown
This rule reports a comment placed inside the argument list of a method call, an object creation, an element access, or an attribute. The rule applies whether or not the comment shares a line with code. A comment inside the body of a lambda argument is not reported.
```

After, B: the section goes on all five pages and nothing replaces it.

After, C: unchanged.

Both sides of the boundary: a comment above a statement in a lambda argument stays on RH5038; the same bullet on RH5039, RH5043, and RH5044, and the first bullet on all five pages, go. RH5035 has only the first bullet.

Why A: a commented lambda body inside a call is everyday code; a lambda inside a statement header, a base list, or an attribute is not.

### 7 · RH5023, RH5601, RH5602 · the text of strings and comments

Before (`RH5023.md`, *Code must not contain multiple blank lines in a row*):

```markdown
## Exceptions

Blank lines that are part of the content of your file rather than layout around it are left alone, so nothing is reported for:

- empty lines inside a multiline string literal, where they are part of the string value;
- empty lines inside a `/* ... */` block comment or a `/** ... */` documentation comment.
```

After, A (recommended) — the section goes, RH5601 and RH5602 lose their sentences about literals and comments, and `general-notes.md`, *Comments, preprocessor directives, and excluded code*, gains:

```markdown
The text inside a string or a comment is your content. Rules about blank lines, tabs, and spaces do not report anything in it.
```

After, B: the pages change as under A; `general-notes.md` does not.

After, C: each of the three pages keeps one sentence, "Text inside strings and comments is not checked."

After, D: unchanged.

Both sides of the boundary: this is only about layout and spacing. RH3201 (empty comments), RH5202 (raw strings), and the RH8### rules look at that text on purpose and do not change.

Why A: the statement holds for every such rule, and `create-rule-doc.md` puts shared behavior into the general notes.

### 8 · RH3209, RH3210, RH5412 to RH5416, RH7003 · the C# version a rule needs

Before (`RH5412.md`, *Empty classes should use semicolon declarations*):

```markdown
The rule reports only when the project's C# language version allows the semicolon form (C# 12 or later for an empty class).
```

After, A (recommended): unchanged on all eight pages.

After, B: the sentence goes on RH3209, RH3210, and RH5412 to RH5416, and RH7003 loses "and only in projects that use C# 10 or later, where file-scoped namespaces exist".

Neighbour that stays under both: "The rule is inactive until you configure it" (RH4009, RH8402), because the reader has to act on it.

Why A: it decides whether the rule works at all in a project, which is scope and not an exception.

### 9 · RH7103, RH7110 · members that are not compared

Before (`RH7110.md`, *Members must be ordered by accessibility*):

```markdown
A member without an accessibility modifier counts with the accessibility it has by default: `private` in a class, struct, record, union, or extension block, and `public` in an interface. Static constructors, explicit interface implementations, extension blocks, and `partial` nested types without an accessibility modifier are not compared with any member. The members inside an extension block are compared with each other, and not with the members of the containing type or of another extension block.
```

After, A (recommended):

```markdown
A member without an accessibility modifier counts with the accessibility it has by default: `private` in a class, struct, record, union, or extension block, and `public` in an interface.
```

After, B — the two everyday cases stay:

```markdown
A member without an accessibility modifier counts with the accessibility it has by default: `private` in a class, struct, record, union, or extension block, and `public` in an interface. Static constructors and explicit interface implementations are not compared with other members.
```

After, C: unchanged.

RH7103 under A keeps "A static constructor must appear before every instance constructor, whatever their accessibility." and loses the rest of that paragraph; under B it also keeps "Explicit interface implementations are compared only with each other."

Both sides of the boundary: the default accessibility and the *Scope* and *Region scope* sections stay under every option.

Why A: a list of special member kinds is what `create-rule-doc.md` calls a corner case. What would change the pick: a reader who often wonders about explicit interface implementations between public members.

### 10 · RH5408, RH5527, RH5530, RH5531 · when a property keeps its layout

Before (`RH5408.md`, *Simple auto-properties should be single lined*):

```markdown
## Exceptions

Nothing is reported when:

- an accessor (`get`, `set`, or `init`) carries its own attribute — [RH5530](RH5530.md) and [RH5531](RH5531.md) decide how such a property is laid out;
- the initializer value spans several lines by itself;
- the signature is already wrapped over more than one line.
```

After, A (recommended) — the section goes; the second paragraph of *Description* gains one sentence:

```markdown
The whole declaration counts, not just the accessor list: an initializer and the terminating semicolon belong on the same line as the signature. A property-level attribute does not exclude a property; it keeps its own line while the rest of the declaration still collapses. A property whose initializer spans several lines by itself is not reported.
```

After, B: the section goes and no sentence is added.

After, C: unchanged.

The other three pages, complete:

| Page | After A and B |
|---|---|
| RH5527 | *Exceptions* (a `return:` attribute on an accessor of a one-line auto-property) goes. |
| RH5530 | *Exceptions* goes; *Description* keeps "On a property, indexer, or event whose declaration is single line … the accessor attribute stays where it is and the rule does not report." |
| RH5531 | "An initializer after the accessor list does not change this, however many lines it spans." and its counterpart in *How to fix it* go; both halves of the rule stay. |

Why A: `List<int> Values { get; } = new() { … }` over several lines is everyday code that the description alone would call a violation.

### Clear changes, for the complete visible change

Not questions: `create-rule-doc.md` settles them, and the issue names RH1002, RH3001, RH6002, RH7310, RH8203, and RH8306 itself. The texts are in the inventory rows marked `—`.

| Page | Change |
|---|---|
| RH1001 | the sentence on a declaration that "can be initialized in more than one way" goes; the exemption for an own comparer stays |
| RH1002 | the paragraph on `Contains` with a `KeyValuePair` goes |
| RH3001 | *Exclusions* goes |
| RH3104 | *Exclusions* goes |
| RH3204 | the paragraph on `FormattableString` and `IFormattable` goes |
| RH4001 | *Exceptions* goes; *Description* gains "A 14-digit timestamp prefix, as in the migration files `20210501083748_InitialCreate.cs`, is ignored, and the code fix keeps it. A generic type belongs in a file such as `Cache{TKey,TValue}.cs`." |
| RH5301 | the sentence on a leading comment as alignment anchor goes |
| RH6002 | *Exceptions* goes |
| RH6018, RH6019, RH6020 | *Exceptions* goes |
| RH7207 | *How to fix it* says "The `System` root comes first. Sort the remaining root-namespace groups alphabetically."; the two case-sensitivity clauses go |
| RH7302 | the paragraph on the first character goes |
| RH7310 | *Description* becomes "This rule reports a `#region` that wraps nothing but blank lines."; the sentence on comments in *Why is this a problem?* and the example *Not reported* go |
| RH8202 | the sentence on `<code>` and `<example>` goes |
| RH8203 | "Two forms are deliberately left alone …" goes; *How to fix it* gains "To reuse the documentation of an unrelated declaration, write `<inheritdoc cref="..."/>`." |
| RH8303 | the paragraph on text inside a string goes |
| RH8306 | the paragraphs on the leading-verb check for Boolean properties, on a verb further along, and on an empty summary go |
| RH8309 | the paragraph on custom elements goes |

Clear and unchanged: the paragraph on private declarations on RH8001 to RH8018, RH8020 to RH8029, RH8035, and RH8036 (maintainer answer, thoenissen/Reihitsu#1053); every sentence that only names the rule that handles the case; the accepted layouts, which `create-rule-doc.md` asks for in prose; and what a rule counts or compares, such as which lines RH2008 counts.

## Internal choices

- "The code fix does this for you." stays where it stands today, since the issue is about what is reported; no such sentence is added (thoenissen/Reihitsu#2287). The alternative, removing it everywhere, is another change.
- A sentence that says what a code fix does to a layout (RH5102, RH5109, RH5404) has no row unless it also says what is not reported.
- RH2006 and RH2007 list what counts as missing text, and RH1001, RH1002, and RH2002 list what is covered. These widen the report, so they are not exceptions and have no row.
- Gaps 1 and 2 need no requirement in this run, because their text stays on the pages. The alternative is to write both clarifications here and widen to tests.
- The replacement sentences are drafts of the exact text; the full draft writes them once the questions are answered.

## Follow-up candidates

- **RH5530-001, RH5531-002: clarify one-line owners whose accessor has a body, and one-line events** (gaps 1 and 2). The behavior matches the rule pages, so this is a specification clarification with tests, not a defect. It damages no user code. No corpus hit in `src/`; `thoenissen/Scruffy` was not searched.
