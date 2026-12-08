# Milestone recut proposal (2026-12-08)

Read-only inventory for decision 3A (`state.md`, Decisions 2026-12-08). Input: the 193 open issues on GitHub (pull requests skipped), their bodies, and the comments on the 97 issues that have comments. Every open issue carries `agent-filed`, so no binding non-agent issue is affected. #1982 is not open. #2015 stays without a milestone.

Rules applied: Backlog takes rare cases only (comment, directive, or disabled text in an unusual gap; pathological size or nesting; a shape or extension no real code hits; an optional P11 counterpart for such a shape). Defects in shipped behavior stay in a version milestone: crash/AD0001, code that no longer compiles, comments or literals lost or moved, non-idempotent formatting of ordinary code, false positives on common code. A placement that triage recorded in a comment ("decided by the maintainer: milestone X") counts as a placement and is superseded only by this recut, which the maintainer confirms. Run groupings recorded in comments ("one run `#a #b`") stay together.

Milestone order: the version numbers stay in order and only the content changes. Two orders are possible. Proposed: 1.9.0 = comments, 1.10.0 = trivia-free completeness. This order needs the fewest moves, and the corpus measurement (`trivia-free-status.md`) can then fill 1.10.0 while 1.9.0 runs. The alternative puts completeness first (1.9.0) and comments second (1.10.0). It costs about 26 extra moves but puts the stated goal next. The P11 analyzer counterparts are optional, so they go last (new 1.12.0).

## 1.8.0 (16): code-fix layout equals formatter layout (unchanged)

All 53 open issues stay as planned (`runs-1.8.0.md`, `state.md` Plan). The 1.8.0 issues that could go to Backlog are listed separately below. None is moved by default.

## 1.9.0 (17): comments, blank lines, directives and line ends (32)

Theme: comments are placed, spaced, and separated by blank lines the same way by the formatter and the analyzers; documentation-comment formatting; line ends inside comments and directives.

- #1077 a `/** */` comment that documents nothing is an ordinary comment (decided bug, P6; the "documents nothing" run comes first)
- #1280 RH3201 empty comments of every kind (decided, P13/P6; runs with #1077)
- #962 a doc comment behind a statement or inside an expression is relocated (comment moved; many instances in real code)
- #1148 FMT-BLANK-011 blank line before a comment only between statements and members (blank line splits expressions; common)
- #1533 a `/** */` behind `{` or behind an earlier comment (doc-comment placement run)
- #1563 FMT-BREAK-008 spec: a comment in front of a switch section's block (docs, placement run)
- #1564 FMT-BREAK-033 spec: `/** */` placement depends on documentation mode (docs, placement run)
- #961 doc elements: end tag on the last content line, wrapped inline elements (doc-comment formatting)
- #1461 the doc-comment phase uses the shared source-character test (internal, one owner)
- #2111 a `/** */` between query clauses is moved behind a blank line (comment moved; follows #1533/#962)
- #1097 comment rules: chain anchor model (decided behavior change)
- #1098 comment rules: a construct owns only what is inside its braces (decided behavior change)
- #1078 spacing rules do not report whitespace that touches a comment (false positives without a fix; common)
- #1160 new rule: a comment does not touch code (decided; pairs with #1078)
- #2040 the space behind `/* name */` after `(` is removed (`M(/* x */ true)` is common style)
- #1556 the space behind a comment in front of a parameter's attribute list (one run with #2040, triage)
- #2107 a comment behind an expression body's `;` after conversion to a block (`=> x; // why` is common)
- #1433 RH5104: `///` tails, `/* */` lines, and comments after interpolated raw strings (from 1.10.0; comment rule)
- #1080 RH5022 blank line after a `{` that carries a trailing comment (from 1.10.0; decided bug fix)
- #1562 RH5020 and the formatter, comment before `break` (only a regression test is left)
- #1713 FMT-BLANK-010 one rewriter decides the blank line above a region directive behind a doc comment (internal)
- #1776 replace PrecedingTokenFacts/TriviaFact (internal; the blank-line rewriters use them)
- #1571 FMT-BLANK: no line-ending break written by the blank-line phase (tests)
- #1572 SHARED-COMMENT-012 stated for every construct (docs)
- #1641 TokenGapUtilities.HasLineBreakBetween summary (docs)
- #1661 SHARED-COMMENT-001 `/***` decided as the compiler parses it (docs)
- #1690 SHARED-FIX-003 vs FMT-INDENT-007, later lines of `/* */` (docs)
- #1819 FMT-BLANK-019 empty collection `[⏎⏎]` stated once (docs)
- #959 line ends and trailing whitespace inside comments and disabled text (from 1.10.0; `// note ` is common)
- #960 trailing whitespace at the end of a directive line (from 1.10.0; "trailing whitespace is always removed")
- #1579 trailing whitespace behind `#warning`/`#error` text (from 1.10.0; same run as #960)
- #1082 a file ending in a directive or a `///` ends without a line break (from 1.10.0; decided)

## 1.10.0 (18): formatter completeness for trivia-free code (19, plus the measured gaps)

Theme: every gap of ordinary syntax is decided from the tokens (join, break, space, blank line, braces), so that format(minified) == format(original without comments). The measured gap list from `trivia-free-status.md` joins this milestone. It holds 19 issues now, so there is room for those gaps.

- #2097 a wrap behind `global` / `using static` (joins inside one construct; triage run with #2105 #2106)
- #2105 orderings of `orderby` after a comma on the next line (same run)
- #2106 gaps inside one type: `int?`, `int*`, `List<int>` (same run)
- #2103 `yield` and `return`/`break` on two lines (triage run with #2104 #2108)
- #2104 a range operator on its own line (same run)
- #2108 a member's or directive's `;` on its own line (same run)
- #2098 a wrap around `=>` of a kept async expression body (head/arrow join)
- #2172 a line break in front of an attribute list's `]` (unmilestoned; trivia-free gap, the `]` shifts a column)
- #1440 spacing for element access, invocation, `::`, `typeof (`, initializer braces (from 1.9.0; core spacing)
- #1550 `ref` / `ref readonly` in front of a tuple type (from 1.9.0; spacing gap)
- #1928 `case (1)` gets one space (from 1.9.0; decided A)
- #1559 one space between a label's colon and an empty statement (from 1.9.0; spacing gap)
- #2153 the gap behind `when` (from 1.9.0; spacing gap; `when(b)` occurs)
- #2065 a blank line between adjacent type declarations (from 1.9.0; minified input has no blank lines)
- #1095 a deconstruction declaration counts as a local declaration for blank lines (from 1.9.0; blank lines from tokens)
- #1518 inserted switch-section braces write no layout of their own (from 1.9.0; switch-brace run, structural)
- #1538 FMT-STRUCT-003 Why text (from 1.9.0; docs, switch-brace run)
- #950 remove the unreachable switch brace-removal path (from 1.9.0; internal, switch-brace run)
- #1659 a `return`/`throw`-only section with a multi-line label (from 1.9.0; switch-brace run)

## 1.11.0 (19): documentation-comment rules and regions (30)

Theme: T9 documentation-comment rules (P8) and T13 part C regions, as on the roadmap. It loses two rare cases and gains the RH8402 tooling issue.

- #1091 documented = the compiler's documentation has a summary (P8; decided first, with #1092 #1448)
- #1092 private/non-private group from the symbol (bug; with #1091)
- #1448 a static constructor is always private (decided; with #1091)
- #1449 parameters as the compiler binds them, rendered summary text (decided P8b)
- #1132 parameter rules match `name` one way (refactor helper)
- #1053 rule pages RH8001–RH8018 say which declarations are private (docs)
- #1292 report on every documentable declaration (decided P11, the rule's own gap)
- #1709 every element of the reported kind gets a diagnostic (output question)
- #1293 RH8107 owns void members (decided; duplicate reports)
- #1294 RH8203 constructor matching (bug)
- #1349 RH8306 checks indexers (decided)
- #1710 RH8306 both parts of a partial property (output question; partial run)
- #1711 a partial member's documentation part by part (unconfirmed; the partial run reproduces it first)
- #1615 SHARED-DIAG-004 wording (docs; partial run)
- #1355 the formatter matches tag names case-sensitively (decided)
- #1356 new rule: a wrongly cased tag (decided; after #1355)
- #1450 RH8402 header followed by a line break (decided)
- #2164 scripts/apply-fix runs RH8402 with its configuration file (unmilestoned; tooling that serves #1450)
- #1341 doc layout rules treat a non-documenting `///` as an ordinary comment (decided P13; after the comment milestone)
- #1352 RH8309 `/** */` order without a fix (decided)
- #1460 RH8309 fix comment (docs)
- #1682 RH8307 one misaligned-element predicate (internal)
- #1712 nested elements get a layout check (new rule; the maintainer asked for it as its own feature)
- #1083 replace tabs in region names (decided)
- #1354 RH7302 and the formatter: region-name casing (decided)
- #1265 RH7303 regions in every executable place (decided P11)
- #1444 tabs on later `///` lines, `# region`, repeated spaces (decided)
- #1574 SHARED-BLANK-006 decided once (internal)
- #1585 generated-code detection agrees with the analyzers (filler; behavior change)
- #1694 SHARED-DIAG-002 names compared by value (docs)

## 1.12.0 (new): layout rules follow the formatter, P11 counterparts (34)

Theme: analyzer counterparts of formatter layout and the rules' own P11 gaps. These are optional (P11), so they come last. The run order of the old 1.10.0 roadmap is kept.

- #1512 the remaining line-start checks use the shared facts (internal; first, reports may change)
- #1157 RH5204 lines that do not start with a keyword (decided, the rule's own gap)
- #1156 RH5103 a statement on its predecessor's last line, top-level statements (decided, own gap)
- #1154 RH5110 record struct (decided, own gap)
- #1155 RH5111 nested assignments (decided, own gap)
- #1158 RH5108 lambda, primary-constructor, extension parameter lists (decided, own gap)
- #1271 RH5301/RH5304 nested initializers (decided, own gap)
- #2052 initializer braces inside an object initializer (triage: one run with #1271)
- #1272 RH5305/RH5306 the whole collection expression (decided, own gap)
- #1273 RH5302/RH5308 an operator alone on its line (decided, own gap)
- #1477 RH5304 fix tests on statement and expression-body targets (tests)
- #1394 shared-spec clarifications from round 9 (docs)
- #1649 RH5111 compound assignments (P11 question)
- #1650 RH5106/RH5107 indexer parameter lists (P11 question)
- #1739 new rule: commas of a multi-line argument list (maintainer: a rule will be added)
- #1159 new rule: attribute argument lists (decided)
- #1637 new rule: constraints one per line (counterpart)
- #1638 new rule: constraint colon spacing (counterpart)
- #1560 new rule: a switch label's statement (counterpart)
- #1827 new rule: `(` of an argument list (counterpart; planned by the maintainer)
- #1930 new rule: pattern combinator ends its line (counterpart)
- #1988 an anonymous method's block under `delegate` (decided)
- #2001 new rule: braces of a multi-line array initializer (decided B)
- #2144 new rule: `)` of an argument list (triage run with #2145)
- #2145 new rule: switch-expression arms (same run)
- #1843 RH5108 class/struct primary constructors (one run with #1844)
- #1844 RH5110 record struct constraint clause (same run)
- #2120 RH5408/RH5401/RH5419 heads the formatter joins (one run with #2124)
- #2124 RH5408 multi-line accessor list (same run)
- #2135 RH5308 a parenthesized nested conditional (own gap)
- #2064 new rule: `;` behind a type's `}` (counterpart)
- #1445 RH55xx placement follows the declaration (decided)
- #1033 attribute fixes: missing-brace guard (fix coverage in incomplete code while typing)
- #2130 FMT-BREAK/FMT-STRUCT Why texts on "the rule reports the same shape" (docs, P11)

## vNext (2): unchanged

- #2026 a type with extension blocks holds only extension blocks (maintainer: option A, vNext)
- #2047 Playground: RH2009 visualizer (maintainer: vNext)

## No milestone (1)

- #2015 `--lang-version` parsed by one owner (maintainer: no milestone yet)

## Backlog (20): 22

| issue | from | reason class | why |
|---|---|---|---|
| #1537 | 1.9.0 | comment-in-gap | an `if`/`else` body or section whose trivia holds a directive is braced |
| #1540 | 1.9.0 | comment-in-gap | `case 1: /* c */ A();` when the section is braced |
| #1864 | 1.9.0 | comment-in-gap | a token behind a multi-line comment's `*/` is broken onto its own line |
| #1914 | 1.9.0 | comment-in-gap | RH5201 first link behind an own-line `*/` (maintainer: rare class; withholding is valid) |
| #2074 | 1.9.0 | comment-in-gap | a member behind a multi-line comment's `*/` (same SHARED-COMMENT-012 run as #1864) |
| #2051 | 1.9.0 | comment-in-gap | a comment that starts the line of an initializer's `}` |
| #1612 | 1.10.0 | no real-code evidence | a whitespace-only line of hole code in a raw string |
| #1628 | 1.10.0 | no real-code evidence | blank lines inside an interpolation hole's expression |
| #1658 | 1.10.0 | no real-code evidence | whitespace between `#` and the directive keyword |
| #1895 | 1.10.0 | comment-in-gap | a foreign CRLF inside a `/** */` (premise unconfirmed) |
| #2083 | 1.10.0 | comment-in-gap | a wrapped list split by `#if`/`#else` |
| #2062 | 1.10.0 | no real-code evidence | an accessor attribute on a property whose initializer wraps (the issue: "the shape is rare") |
| #2109 | 1.10.0 | optional counterpart | new rule: a statement's `;` on its own line (the formatter joins it) |
| #2110 | 1.10.0 | optional counterpart | new rule: a postfix `++`/`--` on its own line |
| #1931 | 1.10.0 | optional counterpart | RH5111 for an anonymous-object member's or a `let` clause's `=` |
| #1330 | 1.11.0 | no real-code evidence | tests for multi-line UTF-8 raw literals (inventory: closing is acceptable) |
| #1351 | 1.11.0 | no real-code evidence | text after `<!-- -->` behind a closing doc tag |
| #2046 | vNext | optional counterpart | lambda modifier order (`async static` on a lambda is rare, no finding asked for it) |
| #2170 | none | comment-in-gap | RH5011 `break` with a trailing comment and a directive below it |
| #2171 | none | comment-in-gap | RH5030 comment above a directive behind `}` |
| #2173 | none | comment-in-gap | the space between a comment behind `[` and the first attribute |
| #2174 | none | pathological size | formatting cost at an argument-list nesting depth of 25–200 in lambda bodies |

### 1.8.0 issues that could go to Backlog (not moved; the maintainer decides)

| issue | reason class | note |
|---|---|---|
| #1554 | comment-in-gap | a `///` between a parameter's attribute lists (CS1587; the issue says the input is rare). Run F1, which has no dependants |
| #2066 | comment-in-gap | empty-type fixes when a comment, directive, or disabled text lies between `}` and `;`. Run S3, a leaf after S2 |
| #2063 | comment-in-gap (doubtful) | a comment between an attribute list's brackets. Today formatted output is not analyzer-clean (RH5530), so it borders on a defect. Run L8 in the chain |

## Moves

| issue | from | to |
|---|---|---|
| #959 #960 #1080 #1082 #1433 #1579 | 1.10.0 | 1.9.0 |
| #1440 #1550 #1559 #1928 #2153 #2065 #1095 #1518 #1538 #950 #1659 | 1.9.0 | 1.10.0 |
| #2172 | none | 1.10.0 |
| #2164 | none | 1.11.0 |
| #1512 #1157 #1156 #1154 #1155 #1158 #1271 #2052 #1272 #1273 #1477 #1394 #1649 #1650 #1739 #1159 #1637 #1638 #1560 #1827 #1930 #1988 #2001 #2144 #2145 #1843 #1844 #2120 #2124 #2135 #2064 #1445 #1033 #2130 | 1.10.0 | 1.12.0 (new) |
| #1537 #1540 #1864 #1914 #2074 #2051 | 1.9.0 | Backlog |
| #1612 #1628 #1658 #1895 #2083 #2062 #2109 #2110 #1931 | 1.10.0 | Backlog |
| #1330 #1351 | 1.11.0 | Backlog |
| #2046 | vNext | Backlog |
| #2170 #2171 #2173 #2174 | none | Backlog |

Moves: 6 + 11 + 1 + 1 + 34 + 22 = 75. New milestone: 1.12.0.

## Counts

| milestone | before | after |
|---|---|---|
| 1.8.0 (16) | 53 | 53 (3 Backlog candidates listed) |
| 1.9.0 (17) | 43 | 32 |
| 1.10.0 (18) | 56 | 19 + measured gaps |
| 1.11.0 (19) | 31 | 30 |
| 1.12.0 (new) | — | 34 |
| vNext (2) | 3 | 2 |
| Backlog (20) | 0 | 22 |
| none | 7 | 1 (#2015) |
| total | 193 | 193 |

## Doubtful moves

- #2109 #2110: triage placed them in 1.10.0 as one run, but each issue asks whether the rule is wanted at all, and both shapes are rare.
- #1864 #1914 #2074: triage grouped them in one SHARED-COMMENT-012 run (#1864 and #2074 carry the `bug` label). The shape, code behind a multi-line comment's closing line, is rare, and the maintainer called #1914 a rare class.
- #2062: triage placed it in its own run, although the issue itself calls the shape rare.
- #1537 #1540: the roadmap wanted them judged in the switch-brace run.
- #1895: triage placed it, but the run might close it without a change.
- The milestone order (comments in 1.9.0 before completeness in 1.10.0) is an alternative to completeness first; the maintainer chooses.
