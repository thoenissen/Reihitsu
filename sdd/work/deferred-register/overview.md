# Deferred register: evaluation

Base: `main` at c5edaf83. 221 entries, each with what happens today and the recommended outcome. The sections are the questions posted to the maintainer; nothing is decided yet.

## 1 — Nothing left to fix: gone, stated by a spec, or harmless

74 entries: 74 delete

| Entry | Group | Today | Recommended |
|---|---|---|---|
| `attribute-list-with-interior-comment-not-split` | decided | `[A /* c */, B]` gets its own line but is not split; RH5514 reports it without a fix and RH5044 reports the comment. | delete |
| `blank-line-before-comment-in-front-of-initializer-equals` | decided | A blank line is written above the comment line between the accessor list and `= 1`; same for a `//` comment. | delete |
| `block-brace-on-statement-line-rh5002-rh5103` | decided | The RH5002 fix moves the `if` to one level below the line of the `{`; RH5103 reports both lines without a fix; the formatter lays both lambdas out well. | delete |
| `comment-before-initializer-closing-brace` | decided | `/* c */ };` stays on one line with the comment in the brace's column; the blank line above `/** d */` is no longer written. | delete |
| `comment-between-case-label-and-first-statement` | decided | The comment stays behind `case 1:` and the statement moves into the braces. | delete |
| `comment-line-between-constraint-clause-and-type-brace` | decided | A comment line between the last constraint (or base type) and `{` moves to the brace's column with a blank line above it, in the formatter and in the RH5110 fix. | delete |
| `comment-then-directive-behind-closing-brace` | decided | The RH5030 fix puts the blank line behind the directive, RH5002 and the formatter above the first comment; formatting the RH5030 result adds the second blank line, which is stable. | delete |
| `conditional-section-behind-break-ending-switch-section` | decided | The formatter inserts no blank line around the #if group behind a section ending in break, and RH5011 reports nothing. | delete |
| `directive-in-unbraced-body-or-switch-section-trivia` | decided | The if body, a while body and the switch section with a #pragma pair stay unbraced; RH5405 reports the if body without a fix. | delete |
| `directive-inside-wrapped-list-alignment` | decided | The active list lines are aligned at the bracket while the disabled line keeps its column, so the branches of one #if group stand in different columns; the same happens in argument lists and array initializers. | delete |
| `else-if-anchor-behind-enclosing-token-on-line` | decided | When the `else if` itself is the fixed statement, its braces land at the line's first token (case label, enclosing `{`, `Run(`); the entry's own input now first gets the fix of the outer `if`, which lays out the whole chain correctly. | delete |
| `else-if-split-over-two-lines` | decided | The line break between `else` and `if` is kept and the `if` stands at the column of the `else`. | delete |
| `empty-statement-loses-space-behind-other-token` | decided | `while (b) ;`, `lock (o) ;`, `if (b) ;` and `for (;;) ;` now get a braced body holding `;`; only `M(b, o); ;` still becomes `M(b, o);;`. | delete |
| `glued-comment-in-front-of-statement-rh5020` | decided | RH5020 reports the glued comment and its fix inserts a blank line, which the formatter never inserts itself; the same holds for `/* v */ using` below another using. | delete |
| `index-access-and-null-forgiving-behind-multi-line-comment-reported` | decided | RH5115 and RH5116 report the `[` and `!` without a fix; the formatter refuses the file. | delete |
| `line-break-before-type-parameter-list` | decided | The break in front of `<T>` is kept for a method, a type and a delegate. | delete |
| `ordering-fix-shifted-member-with-multiline-string` | decided | RH7109 is reported and no fix is offered. | delete |
| `pattern-combinator-behind-double-not` | decided | Behind `not not { ... }` the `or` stays behind the brace, behind one `not` it starts a line; RH5309 reports only the latter. | delete |
| `positional-pattern-parenthesis-gap` | decided | Both `ValueTuple<int, int> (1, 2)` and `ValueTuple<int, int>(1, 2)` are kept as written. | delete |
| `primary-constructor-param-on-other-partial-type-part` | decided | RH8101 does not report `X`, which the other hand-written part documents; RH8102 reports that `<param>`. | delete |
| `rh3004-multiline-string-with-hash-line` | decided | RH3004 is reported and no fix is offered. | delete |
| `rh3201-fix-joins-detached-doc-comment` | decided | RH3201 reports the empty `//` and offers no fix. | delete |
| `rh5011-fix-splits-one-line-block-of-rh5403` | decided | The RH5011 fix moves `case 2:` below a blank line inside the one-line block, as the entry shows. | delete |
| `rh5110-declaration-behind-comment-ending-sibling-member` | decided | RH5110 does not report the clause behind `int _b; /* e */`; the formatter lays the member out. | delete |
| `rh5205-fix-withheld-for-attributed-lambda` | decided | RH5205 is reported without a fix for a lambda with its own attribute list; the formatter lays it out correctly. | delete |
| `rh5404-rh5110-trivia-between-type-brace-and-semicolon` | decided | RH5404 is reported without a fix when a comment stands in front of the type's semicolon; the RH5110 fix moves only the constraint and keeps the semicolon. | delete |
| `rh5517-attributed-enum-member-behind-another` | decided | The RH5517 fix gives `[X]` its own line and leaves `B, C` on one line; the formatter splits them. | delete |
| `rh7101-combined-field-sharing-member-line` | decided | The RH7101 fix splits the field and puts each resulting field on its own line, without damage and identical to the formatter. | delete |
| `rh8104-empty-param-for-setter-value-or-receiver` | decided | Neither empty <param> (on a property, on an extension block) is reported by RH8104, RH8101, RH8102 or RH8032. | delete |
| `rh8304-fix-drops-indentation` | decided | The RH8304 fix writes `/// <remarks>` while the formatter writes `///   <remarks>`, and the formatter leaves the fix's line. | delete |
| `rh8305-summary-with-wrapped-start-tag` | decided | RH8305 is silent on the summary with a wrapped start tag, and the formatter lays it out. | delete |
| `rh8307-content-behind-wrapped-start-tag` | decided | RH8307 is silent on content beside the end of a wrapped start tag, and the formatter moves it to its own line. | delete |
| `rh8307-end-tag-behind-last-content-line` | decided | RH8307 is silent on `/// Remarks</remarks>` below its start tag, and the formatter moves the end tag to its own line. | delete |
| `whitespace-only-line-in-raw-string-hole` | decided | The RH5202 fix shifts the whitespace-only line of the hole from two to seven spaces, while the formatter removes the line. | delete |
| `accessor-attribute-on-property-with-wrapped-initializer` | gone | RH5527 and RH5530 report nothing and the formatter joins the initializer, keeping the attribute on the property's line. | delete |
| `array-initializer-uneven-brace-spacing-from-trivia-free-input` | gone | The formatter writes `new[] { 1, 2 }` with even spacing, also for `{1,2 }`, `{1}` and nested rows. | delete |
| `blank-line-before-doc-comment-behind-lambda-attribute-list` | gone | The formatter leaves the lambda line as written. | delete |
| `doc-comment-between-property-name-and-accessors` | gone | The auto-accessor list is refused; a property with accessor bodies and an event keep the comment on the name's line without blank lines. | delete |
| `else-if-behind-multi-line-comment-fix-column` | gone | The formatter refuses the file (code behind the closing line of a multi-line comment) and RH5403 offers no fix. | delete |
| `line-breaks-kept-inside-laid-out-accessor-entries` | gone | All three properties are joined to one line, e.g. `int P { [A] get; set; }`; no kept line break is left, also under CRLF and with accessors that have bodies. | delete |
| `line-start-token-behind-multi-line-comment-tail` | gone | The formatter refuses the file as unsupported and leaves it unchanged. | delete |
| `rh3004-doc-comment-behind-opening-brace` | gone | RH3004 is reported and the fix is no longer offered for a `/** a */` behind the opening brace; with the comment on its own line the fix works. | delete |
| `rh3103-comment-in-front-of-question-mark` | gone | RH3103 is reported for `Nullable<int /* b */>` and no fix is offered, in `typeof` and for a field. | delete |
| `rh5104-doc-comment-behind-opening-brace` | gone | All three comments behind the opening brace are reported by RH5104, with and without documentation parsing, and the fix moves them. | delete |
| `rh5302-rh5308-operator-behind-multiline-comment-tail` | gone | RH5302 and RH5308 report the operators and offer no fix; the formatter refuses the file (FMT-UNSUP-026). | delete |
| `rh5403-braces-below-doc-comment-in-front-of-statement` | gone | RH5403 is reported for both statements and no fix is offered any more; the formatter lays both out correctly. | delete |
| `rh5403-doc-comment-between-header-and-brace` | gone | RH5403 is reported, no fix is offered any more, and the formatter puts the brace on its own line without a blank line. | delete |
| `accessor-block-between-comment-and-documentation-comment` | harmless | The last accessor still becomes `set => _v = value; /* a */ /** d */`; valid, stable, no comment lost (same with `/// d`). | delete |
| `array-size-line-break-inside-list-element` | harmless | The break in front of the size is joined to `N(new int[3], 2);`. | delete |
| `blank-line-between-open-bracket-and-property-pattern` | harmless | The blank line between `[` and a property pattern's `{` is removed. | delete |
| `blank-line-in-front-of-nested-parenthesized-pattern-in-column-one` | harmless | A blank line is written in front of a nested `((` pattern that starts in column one; not for a single `(` and not for an indented `((`. | delete |
| `case-label-value-split-from-keyword` | harmless | `case` with its value and `default` with its colon on the next line are kept as written. | delete |
| `casing-fix-all-unsafe-rename-blocks-overload` | harmless | The single RH4103 fix renames `total`; per the code, Fix All skips both methods because the second rename is refused for the name in disabled text. | delete |
| `conditional-directive-with-skipped-text-in-front-of-using-block` | harmless | The formatter refuses the file (text the parser skips); the RH7203 and RH7207 fixes still reorder the two usings correctly inside the #if. | delete |
| `delegate-and-extern-finalizer-gaps` | harmless | `public delegate(int, int) D();` and `extern~C();` stay as written. | delete |
| `empty-statement-behind-directive-on-its-line` | harmless | `using System; ;` becomes `using System;;`. | delete |
| `empty-type-fix-respaces-header-modifiers` | harmless | The RH5412 fix writes `public sealed class A;`, the same text whole-document formatting writes. | delete |
| `extension-block-type-parameter-list-line-break` | harmless | The line break between `extension` and `<TA>` is kept. | delete |
| `finalizer-tilde-line-break` | harmless | The line break between `~` and the finalizer's name is kept. | delete |
| `implicit-creation-bracket-line-break` | harmless | The line break inside `new[` `]` and `stackalloc [` `]` is kept and the `]` is indented. | delete |
| `include-in-other-casing-brings-in-required-element` | harmless | With csc /doc and a real docs.xml, `<Include>` is expanded like `<include>`, RH8001 stays silent and RH8205 reports the casing. | delete |
| `line-break-phase-trailing-space-tuple-pattern-with-comment` | harmless, not verified | Whole-document output is the unchanged input and stable; the trailing space of the line-break phase run alone was not reproduced. | delete |
| `misaligned-doc-comment-lines-in-kept-part` | harmless | The RH5110 fix also aligns the later `///` markers to the first one, exactly as formatting the file does. | delete |
| `one-line-interpolation-splits-element-initializer` | harmless | With language version 10, the element is split over lines although its interpolation stays on one line; the output is valid. | delete |
| `pragma-restore-in-front-of-lambda-body-with-skipped-text-rh7004` | harmless | RH7004 is reported without a fix; with only the pragma or only the skipped text the fix is offered; the formatter refuses the file. | delete |
| `rh5301-rh5303-misplaced-comment-in-front` | harmless | RH5301 and RH5303 offer a fix behind a comment after `=`; the result is valid and aligned, and the formatter refuses the file. | delete |
| `rh5308-fix-spreads-conditional-around-nested-one-in-kept-part` | harmless | The RH5308 fix spreads the conditional over three lines instead of one when a kept part holds a one-line nested conditional. | delete |
| `rh5404-delimited-doc-comment-behind-member` | harmless | The RH5404 fix writes a blank line above `/** d */ B` in the enum and none above `/** d */ int B;` in the class. | delete |
| `rh5405-comment-documenting-type-behind-top-level-if` | harmless | The RH5405 fix moves `/// x` behind the body to a line of its own below the closing brace, where it still documents the type. | delete |
| `rh5405-fix-all-mixed-line-endings` | harmless | The provider detects the line ending once on the starting document, so Fix All wraps a body whose single fix would be withheld after the first one; the result is correct code. | delete |
| `rh8305-rh8307-doc-comment-behind-delimited-comment-unstated` | harmless | RH8305 and RH8307 report the element and offer no fix when a delimited comment stands in front of the `///`. | delete |
| `statement-keyword-split-from-open-paren` | harmless | The formatter keeps `if`, `while`, `typeof` and `default` at the end of a line with the `(` on the next one. | delete |
| `whitespace-behind-last-using-directive-after-doc-comment-sorted` | harmless | The output text is right and a second pass changes nothing; the claimed internal tree difference was not checked. | delete |
| `whitespace-between-hash-and-directive-keyword` | harmless | The formatter moves the directives to column 0 and keeps the gap in `# if`, `#  endif` and `# pragma`. | delete |

## 2 — Real defects on contrived code

29 entries: 29 delete

| Entry | Group | Today | Recommended |
|---|---|---|---|
| `blank-lines-inside-interpolation-hole` | defect (low) | RH5023 is silent on surplus blank lines inside an interpolation hole, while the formatter removes them; the same lines outside the string are reported. | delete |
| `chain-first-link-behind-multiline-comment-tail` | defect (low) | RH5201 reports the first link `.Next` behind an own-line `*/` for its column and offers no fix; the formatter refuses the file. | delete |
| `comment-above-skipped-text-rh5020` | defect (low) | RH5020 reports comments above text the parser skips although a directive or a comment stands directly in front of them; no fix, and the formatter refuses the file. | delete |
| `doc-comment-line-inside-wrapped-attribute-value-not-aligned` | defect (low) | The `///` line inside the wrapped attribute value keeps its column while the other lines are aligned. | delete |
| `doc-elements-nested-deeper-than-64-levels-second-pass` | defect (medium) | With 100 nested half-wrapped elements, 36 stay unwrapped after the first pass and are laid out by the second. | delete |
| `fix-shifts-comment-lines-above-column-one-code-twice` | defect (low) | The entry's own input gets no fix any more, but without the `// b` comment the RH5404 fix still puts `// n` in column 9 instead of 5, and the RH3004 fix shifts its comment too far as well; RH5403 and RH5417 did not report the variants tried. | delete |
| `foreign-line-break-inside-delimited-doc-comment` | defect (low) | csc without /doc reports no RH5604 for the lone CRLF inside the `/** */` comment; csc with /doc reports it. | delete |
| `generated-code-attribute-partial-type-local-function` | defect (low) | RH2009 (limit 1) reports in the marked part of a two-part type and in a marked local function, and RH2004, RH7104 and RH7305 report in the marked part too; a marked single-part type reports nothing. | delete |
| `namespace-brace-behind-sorted-using-with-comment` | defect (medium) | The first pass writes the namespace's closing brace with one leading space and a second pass removes it; also with a normally laid out namespace whose last, re-sorted using shares its line with the `}`. | delete |
| `region-directive-behind-doc-comment-second-pass` | defect (medium) | The blank line between `/** a */` and `#region a` appears only in the second pass. | delete |
| `rename-qualification-reformats-directives-in-front` | defect (low) | The RH4002 fix writes `global::Order`, moves the inactive directive in front of it to column 0, and leaves one wrong line ending under CRLF. | delete |
| `rh3102-fix-drops-indentation-of-next-statement` | defect (low) | The RH3102 fix turns `; i++;` into `i++;` in column 0, also for `; break;` in a switch section. | delete |
| `rh3201-region-description-of-slashes-only` | defect (medium) | RH3201 reports the `//` of `#region //` and its fix removes it, after which RH7301 reports a mismatch with `#endregion // //`; the RH7306 fix on `#region // Implementation` writes that line. | delete |
| `rh5034-comment-below-doc-comment-behind-member` | defect (low) | RH5034 reports the comment when documentation comments are parsed and nothing when the compiler runs without /doc (mode None); run with csc in both modes. | delete |
| `rh5111-wrapped-link-behind-receiver-the-layout-moves` | defect (low) | The RH5111 fix leaves `.C` one column right of the `?` (and three columns left of it when `?.B` starts a line); RH5201 then reports it and the formatter corrects it. | delete |
| `rh5113-scope-member-semicolons` | defect (low) | RH5113 reports neither the `;` of an abstract method nor that of a kept expression body, while the formatter joins both. | delete |
| `rh5203-argument-behind-multiline-comment-tail-in-alignment-column` | defect (low) | RH5203 does not report the argument behind the closing `*/` in the alignment column; the formatter refuses the file. | delete |
| `rh5204-doc-comment-run-line-count` | defect (low) | With documentation parsed, `/// two` in a misindented run is not reported although `// two` is; without /doc RH5204 also reports a `/// two` aligned below a `///` behind code, which it does not report with /doc. | delete |
| `rh5205-brace-behind-multiline-comment-tail-in-anchor-column` | defect (low) | RH5205 does not report a brace behind the closing `*/` in the anchor column; the formatter refuses the file. | delete |
| `rh5206-two-switch-expressions-on-one-line` | defect (medium) | The RH5206 fix lays out only the inner of two chained switch expressions on one line; on the result it is still offered for the outer one and changes nothing. | delete |
| `rh5304-fix-without-effect-directive-in-front-of-equals` | defect (medium) | The RH5304 fix rewrites the braces but its diagnostic stays because the directive keeps `=` on its own line; applying it again changes nothing. | delete |
| `rh5307-fix-without-effect-attributed-local-function` | defect (medium) | The RH5307 fix is offered and changes nothing when an index argument holds a one-line lambda with an attributed local function. | delete |
| `rh5603-file-ending-in-unicode-line-separator` | defect (low) | RH5603 does not report a file ending in U+2028, U+2029 or U+0085, and the formatter removes the character. | delete |
| `rh7108-accessor-behind-block-comment-loses-indentation` | defect (low) | The RH7108 fix moves `/* c */ add` and its body eight columns to the left, so the accessor starts in column 1; the formatter repairs it. | delete |
| `rh7405-rh7409-base-type-and-interface-same-name` | defect (medium) | RH7405 reports N in region Foo, and RH7409 reports it in any other region or in none, so no placement satisfies both. | delete |
| `rh8204-fix-leaves-malformed-xml` | defect (medium) | The RH8204 fix removes the placeholder tags and leaves an undeclared prefix `x:` or a bare `]]>`; the text is kept, and no CS1570 check was repeated. | delete |
| `rh8302-one-line-doc-comment-behind-block-comment` | defect (low) | RH8302 does not report the blank line below a one-line `/* b */ /// c`, with or without code in front, but does with a second `///` line; the formatter removes the blank line. | delete |
| `typevar-list-on-a-parameter-joined-unreported` | defect (low) | The formatter joins `[typevar: A]` to its parameter's line and RH5523 is silent, while it reports the same list without the specifier. | delete |
| `xml-comment-behind-closing-tag-in-documentation` | defect (low) | RH8308 reports ` text` behind `</summary>` but not when `<!-- c -->` stands between the two. | delete |

## 3 — Real defects to file

17 entries: 17 issue

| Entry | Group | Today | Recommended |
|---|---|---|---|
| `blank-line-between-braced-body-and-directive` | defect (low) | When an unbraced body gets braces, the author's blank line above a following `#if` or `#pragma` is dropped and one is written behind the last directive; with braces already present the blank line stays. | issue: Blank line lost when braces are inserted before a directive |
| `rh2005-fix-gives-derived-record-a-property` | defect (high) | The RH2005 fix makes `B.X` private, and the program silently changes: `new D(5)` prints `D { X = 0 }` before and `D { X = 5 }` after (compiled and run). | issue: RH2005 fix changes behavior of a derived record |
| `rh3103-comment-line-above-the-type` | defect (low) | No RH3103 fix is offered when a comment stands on the line above a type that starts its declaration; this also hits a local variable, an interface property, a parameter, and a field with a `///` summary but no modifier. | issue: RH3103 fix guard too wide |
| `rh5403-fix-removes-the-fix-of-the-rule-around-it` | defect (low) | RH5403 applied first to `void F(bool a, int c) { if (a) { c--; } }` leaves `{ if (a)` and `} }` on shared lines; RH5417, RH5402 and RH5403 are then silent, RH5204 only re-indents the braces, and after that no layout rule reports it. | issue: RH5403 fix inside one-line code |
| `rh6009-brace-behind-parenthesis-in-pattern` | defect (medium) | RH6009 reports the `{` in `({ A: 1 })`, `({ A: 1 }, null)` and `[{ A: 1 }, ..]`, which the formatter writes exactly so; its fix writes `( {`, which RH6006 reports and whose fix removes the space again; `[ {` is reported by RH6007. | issue: RH6009 behind ( and [ |
| `rh8203-inheritdoc-only-in-generated-part` | defect (medium) | RH8203 reports the name of the hand-written part that has only a summary because the generated part carries <inheritdoc/>; this also happens when the generated part has a base list, so the type does inherit. | issue: RH8203 on partial types |
| `rh8203-partial-type-base-list-on-other-part` | defect (medium) | RH8203 reports <inheritdoc/> on a partial type whose base list is on another part, also when that part carries [GeneratedCode]. | issue: RH8203 on partial types |
| `rh8203-partial-type-reported-twice` | defect (low) | RH8203 reports the name of the part with the summary and the <inheritdoc/> of the other part, so one finding gives two reports. | issue: RH8203 on partial types |
| `rh8402-accepted-header-the-formatter-changes` | defect (medium) | With a copyrightText that is indented, starts with a line break, or ends with several blank lines, RH8402 reports every formatted file and its fix writes the whole header a second time; RH0001 accepts the setting. | issue: RH8402 header against the formatter |
| `file-based-app-directive-skipped-as-syntax-error` | defect (low) | A file starting with `#:` or `#!` is left unchanged and counted as skipped with syntax errors, although it is a valid file-based app. | issue: cli-file-based-apps |
| `doc-comments-separated-by-blank-line-at-end-of-file` | defect (medium) | An element split over two `///` comments by a blank line or a `;` is joined in the first pass and laid out only in the second; it also happens above an ordinary field. | issue: doc-comment-blank-line-second-pass |
| `empty-line-in-doc-comment-with-closing-tag-behind-text-second-pass` | defect (medium) | The first pass removes the empty line, and only the second moves `</summary>` to its own line; with the closing tag already on its own line, one pass suffices. | issue: doc-comment-blank-line-second-pass |
| `non-formatting-fix-misaligns-later-lines` | defect (low) | The fixes of RH3105, RH3001 and RH3002 move a wrapped call to the left and leave its later argument lines in the old column; RH5203 then reports the result of the RH3105 fix. | issue: fixes that narrow text leave continuation lines misaligned |
| `space-in-front-of-label-colon-kept` | no-rule | The formatter keeps the space in `K : M(x);` and `case 3 :`; the `break;` behind `case 3 : ;` now gets its own line, unlike the output in the entry. | issue: formatter gaps left to the author |
| `doc-comment-in-lambda-in-nested-interpolation-hole` | defect (high) | The CLI fails with an ArgumentOutOfRange message (startIndex) and leaves the file unchanged, also for a plain `{a /// k` / `/// l` / `}` hole of a raw string; the same hole with `//` comments, and a wrapped lambda with its own-line `///` comments, format without error. | issue: raw-string-hole-doc-comment-exception |
| `precheck-gap-line-break-test-copy` | defect (high) | The private test causes damage: G(a // c<U+2028>, b) is formatted to 'G(a // c,' and 'b);' so the comma ends up inside the comment; the same happens in an array initializer, a parameter list and an enum, and with U+0085, while the same input with a line feed is refused (FMT-UNSUP-009). | issue: unicode-line-terminators |
| `using-comment-first-position-column-and-blank-line` | defect (low) | The RH7201 and RH7207 fixes drop the blank line above the comment that moves to the top when `namespace N;` or a header stands directly above; the formatter restores it below the namespace but not below a header, so `// Header` and `// v` end up adjacent; a comment in another column loses its column, but not its directive. | issue: using block: comment taking the first position |

## 4 — The formatter changes it, no rule reports it

14 entries: 12 delete, 2 issue

| Entry | Group | Today | Recommended |
|---|---|---|---|
| `anonymous-function-modifier-order` | no-rule | `async static` on a lambda or anonymous method is neither reported by RH7105/RH7106 nor reordered by the formatter. | delete |
| `anonymous-member-and-let-equals-on-own-line` | no-rule | The formatter joins the `=`; RH5111 reports nothing. | delete |
| `comma-starting-a-line-in-array-initializer` | no-rule | The formatter moves a leading comma to the end of the previous line; no rule reports the comma, RH5310 reports only the braces when they share a line. | delete |
| `member-behind-header-element-rule` | no-rule | The formatter puts the class on its own line behind `namespace N;` or `using System;`; none of the RH5/RH6 rules reports the shared line. | delete |
| `missing-space-behind-label-colon-not-reported` | no-rule | The formatter writes `J: M(x);`; none of the RH5/RH6 rules reports `J:M(x);`. | delete |
| `postfix-increment-on-its-own-line` | no-rule | The formatter joins `i` and `++`; none of the RH5/RH6 rules reports the line break. | delete |
| `rh5306-designation-below-closing-bracket` | no-rule | RH5306 does not report the designation below the `]`; the formatter joins it. | delete |
| `statement-semicolon-on-its-own-line` | no-rule | The formatter joins a statement's `;` to its line, also at the end of a wrapped call chain; RH5113 and RH6003 report nothing. | delete |
| `wrapped-arrow-on-kept-member-unreported` | no-rule | The formatter joins the arrow of an async method with an aliased task type, and RH5401 and RH5419 are silent, but RH3202 reports the method; ordinary constructors, finalizers, operators, methods and local functions are converted to blocks. | delete |
| `wrapped-attribute-argument-column-unreported` | no-rule | The formatter aligns the wrapped attribute argument under the first one; RH5126, RH5127 and RH5203 report nothing. | delete |
| `wrapped-constraint-column-unreported` | no-rule | The formatter aligns the wrapped constraint under the first one; RH5128, RH5129, RH5130 and RH5203 report nothing. | delete |
| `wrapped-type-parameter-list-unreported` | no-rule | The formatter joins the wrapped type parameter list onto one line; RH5107, RH5108 and RH5109 report nothing. | delete |
| `catch-finally-do-while-behind-closing-brace` | no-rule | The formatter puts `catch`, `finally` and the `while` of a `do` on their own lines; no rule reports them behind the `}`. | issue: new rules |
| `enum-members-sharing-a-line-rule` | no-rule | The formatter puts each enum member on its own line, and a compile with the whole analyzer reports nothing about the shared line. | issue: new rules |

## 5 — Time and stack

28 entries: 26 delete, 2 issue

| Entry | Group | Today | Recommended |
|---|---|---|---|
| `analyzers-insufficient-stack-very-long-string-concatenation` | cost | Realistic 500 operands: RH1003 about 0.8 s per analysis, RH2009 under 0.1 s, no failure; 1,000 operands 3.5 s and 2,000 about 28 s per analysis of RH1003 (roughly cubic, which the entry does not mention); the overflow at 4,000 was not reproduced because the runner forces a 64 MB stack. | delete |
| `attribute-list-fix-all-cost-many-members` | cost, not verified | Fix All is not reachable with the built binaries; by the entry's figures a realistic 500 lists take well under 0.1 s, 1,600 take 0.1 s and 6,400 take 1.3 s. | delete |
| `comment-region-cost-long-chain` | cost | Realistic 100 links: no measurable time; 1,000 links under 0.1 s; 8,000 links 0.3 s per analysis (RH5038). | delete |
| `constraint-clause-leading-commas-cost` | cost | Realistic 50 constraints: 0.1 s; 3,200: 2.4 s; 6,400: 9.5 s. | delete |
| `deep-lambda-argument-list-nesting-cost` | cost | Realistic depth 10: about 0.1 s; depth 200: 0.9 s joined and 0.4 s with the comment. | delete |
| `directive-rich-document-incremental-reparse-cost` | cost | Realistic 200 #pragma lines: the RH3201 single fix costs under 0.1 s more than with 2 lines; 1,000 lines 0.9 s and 4,000 lines 5.4 s for the runner's two complete diagnose-and-fix runs, so less per fix. | delete |
| `documentation-behind-many-declarations-cost` | cost | Realistic (generated class) 2,000 fields: 2.0 s; 500 fields 0.5 s; 8,000 fields 9.1 s. | delete |
| `documentation-element-nesting-cost` | cost | Realistic depth 10: no measurable time; depth 4,000: 1.2 s. | delete |
| `formatter-cost-long-wrapped-lists-and-deep-nesting` | cost | Realistic 1,000 elements in an index or type parameter list: 0.7 s, nesting depth 10: 0.1 s; index list and type parameter list of 4,000: 2.8 s each; nested argument lists at depth 400: 0.6 s. | delete |
| `formatter-cost-nested-assignment-arguments` | cost | Realistic depth 3 to 5: no measurable time, depth 10 under 0.1 s; depth 20: 0.75 s, 22: 2.2 s, 24: 7.3 s, so it still doubles per level or nearly so, also on one line and for `a = (b = (c = ...` ; with a conditional in each level depth 10 takes 0.1 s and depth 25 39 s. Object initializers, lambdas bodies, named arguments and plain `a = b = c` chains stay flat. | delete |
| `formatter-insufficient-stack-very-long-binary-chain` | cost | Realistic 500 operands format in 0.1 s, also on a 1 MB stack; on a 1.5 MB stack 2,700 operands pass and 4,000 stop with 'Insufficient stack', file unchanged, exit 2; with Linux's 8 MB stack 6,000 pass in 2 s. | delete |
| `invocation-of-invocation-in-for-header-cost` | cost | Realistic 3 calls: no measurable time; 20 calls 0.1 s; 200 calls 6.3 s. | delete |
| `line-break-phase-batch-replacetokens-cost` | cost | Realistic 300 pattern alternatives: 0.1 s, 1,000 arguments 0.4 s, 50 constraints 0.2 s; large: 2,000 alternatives 3.7 s, 8,000 arguments 2.2 s, 8,000 constraints 2.0 s. | delete |
| `many-regions-in-one-uncompiled-branch-cost` | cost | Realistic 100 regions: 0.1 s; 400: 0.5 s; 1,600: 2.1 s, so about linear. | delete |
| `many-separate-comments-in-one-gap-cost` | cost | Realistic 200 comment pairs 0.2 s, 2,000 commented-out lines 0.2 s, 100 #pragma pairs 0.2 s; at large sizes 2,000 pairs of /// and // in a method take 0.4 s and 10,000 // lines 0.3 s (the entry has 13 s), 1,000 #pragma pairs 1.4 s, RH5204 0.7 s per pass for 4,000 and 11 s for 16,000 alternating lines; the RH8401 Fix All was not run. | delete |
| `nested-orderby-clauses-cost` | cost | Realistic depth 3: 0.1 s; depth 40: 0.3 s; depth 100: 0.4 s (the entry has 8 to 10 s). | delete |
| `precheck-cost-deep-lambda-nesting` | cost | Whole formatter at realistic depth 10 with 100 statements each: 0.3 s; depth 300: 10.8 s (the precheck alone was not isolated). | delete |
| `precheck-cost-nested-ref-types` | cost | Realistic depth 3: no measurable time; depth 1,500: 1.1 s; depth 6,000: 15.9 s; the file is refused as before. | delete |
| `precheck-declaration-type-check-constant-factor` | cost | Whole formatter with a realistic 50 parameters: 0.2 s; 10,000 parameters: 6.9 s (the precheck alone was not isolated). | delete |
| `rh3002-cast-prepass-left-nested-pairs-cost` | cost | Realistic depth 5: no measurable time; depth 400: 0.3 s and depth 1,600 0.9 s per analysis. | delete |
| `rh3002-nested-reported-receivers-cost` | cost | Realistic depth 5 to 20: about 0.2 s per analysis or less; depth 100: 0.8 s; depth 200: 2.8 s. | delete |
| `rh5104-fix-cost-many-comments-in-one-list` | cost, not verified | The analysis is not measurably slower at a realistic 200 comments or at 2,000; deciding the fix for every comment, as Fix All does, is not reachable with the built binaries, and by the entry's figures takes about 0.01 s for 250 and 4.3 s for 8,000. | delete |
| `rh5114-fix-registration-cost-syntax-errors` | cost, not verified | The runner rejects the input as parse-error, so the registration cost could not be measured; without syntax errors 1,000 usings on one line are analyzed in about 0.1 s. | delete |
| `rh8201-fix-recursive-directive-search` | cost | Realistic 200 operands and the recorded 3,500: the fix is offered and applied, in 0.4 s and 0.7 s per pass; the overflow on a 1.5 MB stack was not reproduced because the runner forces 64 MB. | delete |
| `rh8307-cost-many-reported-elements-one-comment` | cost | Realistic 50 elements: no measurable time; 200: 0.3 s, 1,000: 0.7 s, 4,000: 8.5 s per analysis. | delete |
| `switch-expression-arm-placement-cost` | cost | Realistic 500 arms on one line: 0.6 s; 1,000: 0.9 s; 4,000: 3.6 s; 8,000: 16 s (whole command, cold). | delete |
| `fix-all-cost-many-constructs-per-document` | cost, not verified | Fix All is not reachable with the built binaries; the provider still registers and applies one fix per diagnostic on the whole document (code read, unchanged since the measurements); by the entry's figures a realistic 400 lists take 3.1 s cold, but a data table with 1,000 braces reported by RH6009 takes about 20 s (3.4 s with the batch fixer), and 800 labels for RH5122 4 s. | issue: Fix All cost |
| `fix-all-uncached-construct-guard-cost` | cost, not verified | Fix All is not reachable with the built binaries; one single fix on a 400-row array or 400-element initializer is fast (about 1 s including JIT per run) and lays out the whole construct, yet Fix All still first registers the fix for every diagnostic (code read); by the entry's figures a 200-row array with one trailing comment anywhere in the file takes 13 s and 400 rows 59 s (RH5310), 400 elements 15 s (RH5303), against 0.5 to 1.2 s without the comment. | issue: Fix All cost |

## 6 — Cleanups

55 entries: 35 delete, 20 issue

| Entry | Group | Today | Recommended |
|---|---|---|---|
| `analyzer-cost-test-setup-copies` | cleanup | More copies than the entry names: the large-stack Parse block stands in 5 cost test classes (RH3002, RH5022, RH5104, RH5308, RH5309; 27-32 lines each), a private AnalyzeAsync in RH3002, RH5022, RH5104, SpacingAnalysisCostTests (11-13 lines) plus an own one in RH8309, and the linear-growth loop body in the same four (29-33 lines); they behave alike, AnalysisCostVerifier and DeepSourceParser already offer the shared form, and the comments of RH3002, RH5022 and RH5104 still claim the assertion catches AD0001. | delete |
| `analyzer-test-markup-removal-copies` | cleanup | FormatterTestsBase.StripMarkup (4 lines plus a regex) stands beside AnalyzerTestsBase.RemoveMarkup, and CodeFixInteractionTests and the RH2011 tests each hold a further 4-line string-replace version; they agree on plain markup and differ only for nested markup. | delete |
| `array-row-test-written-inline-rh3106` | cleanup | RH3106 still tests in a 2-line loop condition what ArrayInitializerUtilities.IsRow (Core) states; both agree. | delete |
| `attribute-written-on-part-check-copies` | cleanup | Two 6-line copies, RH2010 IsWrittenOn and PartialTypeDocumentation.IsWrittenOnPart, compare the tree and the span and behave the same. | delete |
| `core-indentation-inline-comment-kind-test` | cleanup | SyntaxIndentationUtilities.KeepsItsColumn still lists the four comment kinds in 4 lines instead of calling SyntaxTriviaUtilities.IsCommentTrivia; both accept the same kinds. | delete |
| `cs-file-listing-in-cli-and-trivia-free` | cleanup | The one-line recursive *.cs listing stands in FileSelection (Cli, moved there from FormatCommandHandler) and in TriviaFreeCommand.SelectFiles, with the same pattern and the shared exclusions; CodeFixRunCommand.GetDirectoryFixtures lists too, without exclusions on purpose. | delete |
| `deep-nesting-test-child-process-copies` | cleanup | GetDotnetHostPath (19 lines) is textually equal in CodeFixRegistrationProcess (analyzer tests) and CliDeepNestingEndToEndTests; the process start around it is similar. | delete |
| `documentation-element-removal-fix-copies` | cleanup | ApplyCodeFixAsync is the same 7-line method in the RH8107 and RH8202 providers; the removal rule has one owner, GetElementRemovalSpan. | delete |
| `documentation-element-stack-walk-copies` | cleanup | Two stack walks remain, RH8205 GetNamesToReport (29 lines + 10 PushElements) and DocumentationCommentUtilities.GetLaidOutElements (24 + 9); they share the namespace decisions but carry different state and skip different elements, and differ in visiting order. | delete |
| `fixed-diagnostic-provider-copies` | cleanup | The RH5107 and RH8205 code-fix cost tests still hold textually equal 53-line nested FixedDiagnosticProvider classes, although the shared Base/FixedDiagnosticProvider.cs exists. | delete |
| `formatted-output-not-refused-test-helper-copies` | cleanup | 13 copies of AssertFormattedOutputIsNotRefused remain in the precheck tests: 5 equal ones with parse options (22 lines) and 8 equal ones without (19 lines), the same behavior otherwise. | delete |
| `formatter-cost-test-round-loop-copies` | cleanup | LongExpressionCostTests still holds the round loop twice, AssertGrowthWithinBounds (48 lines) and AssertCostWithinControlBounds (49 lines), with the same policy and different bounds. | delete |
| `lambda-first-token-wording-with-attribute-list` | cleanup | FMT-BREAK-011 still does not name an attribute list in front of a lambda; [A] (int x) => x as an argument and as a value, wrapped in front and behind [A], is joined like any lambda. | delete |
| `method-with-comment-test-helper-copies` | cleanup | VerifyFixesKeepMarkedElements is textually equal in the RH8107, RH8202 and RH8204 tests (19 lines), CreateMethodWithComment equal in two (8 lines) and different in RH8204 (12 lines). | delete |
| `property-layout-rewriter-name-covers-every-member-arrow` | cleanup | PropertyLayoutLineBreakRewriter (346 lines) still handles the arrow of methods, local functions, constructors, finalizers and operators besides properties; only the name is too narrow. | delete |
| `range-spacing-touching-dots-copy` | cleanup | TouchesWithADot is gone from the rule; its test moved to Core as TightTokenUtilities.TouchesRangeOperatorWithDot (7 lines), shared by the spacing rule and the range analyzers, and still restates the dot part of TokenSeparationUtilities.WouldMergeIntoOneToken; 1. .. .5, .. 5, .. .5 and y.. ^1 are left right and stable. | delete |
| `region-text-behind-keyword-readers` | cleanup | GetRegionDescription (13 lines) and GetEndRegionText (4 lines) still read the text differently; only an invisible U+FEFF shows it: it is dropped from a #region name and kept in '#endregion <U+FEFF>Fields' of a region without a description, and the output is stable. | delete |
| `remaining-diagnostics-test-helper-copies` | cleanup | VerifyRemainingDiagnostics is textually equal (10 lines) in the conditional-directive tests of RH5405, RH5406 and RH5407. | delete |
| `repository-scan-build-output-checks-in-test-projects` | cleanup | Five checks remain: BuildOutputDirectories (architecture tests), IsBuildOutput in CodeFixMaximumLineLengthTests and LayoutContributorOwnershipTests (6 lines each), RepositoryRoot.IsInBuildOutputPath (self-hosting) and the inline check in FormatterSelfHostingTests; they differ in casing and depth, which by reading selects no other file today. | delete |
| `requires-separating-line-break-dead-condition` | cleanup | The last condition and the parameter wereSourceNeighbors of RequiresSeparatingLineBreak remain; the formatter now refuses a directive behind a multi-line comment's closing line (FMT-UNSUP-026), the source-neighbor shape the condition describes, so it looks dead as the entry says. | delete |
| `rh5029-registered-kinds-repeat-local-declaration-predicate` | cleanup | RH5029 registers LocalDeclarationStatement and ExpressionStatement in one constructor line, and BlankLineSpacingPolicy.IsLocalDeclaration accepts exactly those two; they agree. | delete |
| `rh5303-private-new-head-part` | cleanup | RH5303 still builds the head span in 2 lines where ConstructPartsCodeFixUtilities.GetTokenRunPart gives the same token run. | delete |
| `skipped-text-look-copies` | cleanup | Six looks for SkippedTokensTrivia remain (HeaderElementGapUtilities, TargetAttributePlacementCodeFixProviderBase, RH3001, UsingDirectiveOrderingSafety, ReihitsuCodeFixProviderBase, RH7004), each 1 to 3 lines, with the same criterion over different trivia. | delete |
| `statement-block-parent-list-copy` | cleanup | StatementBlockParentPolicy.IsCovered (13 lines) still lists the seven statements SyntaxNodeUtilities.GetEmbeddedStatement owns, plus if and else; they agree. | delete |
| `temporary-directory-fixture-copies` | cleanup | TemporaryDirectoryFixture stands in the CLI tests (112 lines) and the tooling tests (81 lines); constructor, isolation files and disposal agree, and the CLI copy adds encodings and raw bytes. | delete |
| `test-script-selection-parsed-in-several-architecture-tests` | cleanup | The case-branch regex still stands three times (CostTestCategoryTests.BranchBody, TestScriptProjectSelectionTests.AllBranchBody and inline), and the project paths are extracted twice. | delete |
| `too-new-language-version-warning` | cleanup | The warning text stands in four commands (Program, PipelineTraceCommand, CodeFixRunCommand, CompileFixtureCommand) as one string each, equal apart from the tool name and 'compiling'. | delete |
| `trusted-platform-reference-set-copies` | cleanup | The list is now read in four places: HostMetadataReferences (formatter tests), RewriteBindingUtilitiesTests (Core tests), ComplexityReference (playground tests) and FixtureRunner (tooling), a few lines each; the three the entry names agree by reading, and the playground one keeps only the files of the framework directory. | delete |
| `verify-is-clean-test-helper-inline-copies` | cleanup | Two inline copies of the check remain, in the RH5115 tests (about 7 lines) and in CodeFixInteractionTests, beside AnalyzerTestsBase.VerifyIsCleanAsync. | delete |
| `nested-type-argument-lists-joined-level-by-level` | cost | LineBreakListRewriter still joins type argument lists level by level; a file with 400 nested wrapped lists is formatted in 0.74 s including start-up (memory not re-measured). | delete |
| `list-line-judgment-replays-later-rewriters` | decided | The RH5403 fix keeps the line break in an orderby clause whose element holds an attributed local function on one line, as FMT-PIPE-035 states as its exception; SpansLinesAfterThisPass still replays the attribute and chain rewriters. | delete |
| `line-start-and-line-terminator-copies` | defect (low) | AttributeTargetUtilities.StartsLine (7 lines, one call, deliberately narrower) and RH5603 IsLineBreakCharacter (1 line) remain; for a file ending in U+2028 RH5603 reports nothing while the formatter removes the character. | delete |
| `blank-line-phase-line-end-write` | gone | The formatter now refuses code behind the closing line of a multi-line comment (FMT-UNSUP-026): the statement, the return and the switch-section input are all left unchanged, so InsertBlankLineBeforeToken no longer meets that gap in them. | delete |
| `doc-comment-source-character-test-copy` | gone | HasOwningLeadingSourceOnSameLine no longer exists and DocumentationCommentFormattingPhase holds no such character test; DocumentationCommentUtilities.IsWrittenBehindSource is the only one. | delete |
| `documentation-comment-walk-copies` | gone | RH8205 and RH8309 both call the shared DocumentingCommentUtilities.GetDocumentingCommentsOfDeclarations; their OnSyntaxTree methods (11 and 12 lines) hold only their own judgment. | delete |
| `header-directive-split-fix-copies` | cleanup | ApplyCodeFixAsync is the same 19-line method in the RH5114 and RH5119 providers apart from the directive type and how the first directive is found. | issue: analyzer-syntax-helpers |
| `link-operator-tokens-stated-twice` | cleanup | The operator tokens of a chain link are decided in FluentChain.GetLinkOperatorTokens (23 lines), FluentChainUtilities.GetLinkOperator (10) and FluentChainAnalysisHelper GetReceiver/IsOperatorStart/IsMemberLink (41 together); by reading they agree on ., ?., !. and !?., and GetLinkOperatorTokens alone returns nothing for ->. | issue: analyzer-syntax-helpers |
| `member-diagnostic-location-copies` | cleanup | The switch now exists three times: OrderingDeclarationUtilities (19 lines), RH2004 (18) and DocumentationAnalysisUtilities (20); they agree for every kind they name, and only RH2004 lacks the finalizer, which takes no access modifier. | issue: analyzer-syntax-helpers |
| `preceding-statement-of-a-list-copies` | cleanup | The RH5019, RH5021 and RH5029 analyzers each hold the same two GetPreviousStatement methods (15 lines together); RH5103 has its own walk in the analyzer (26 lines) and in the fix (14), which skip empty statements on purpose. | issue: analyzer-syntax-helpers |
| `void-return-type-check-copies` | cleanup | IsVoidReturnType and TryGetNonVoidReturnType (14 lines each, neighbors in DocumentationAnalysisUtilities) still hold the same switch and the same void check, and are exact opposites for the four kinds. | issue: analyzer-syntax-helpers |
| `horizontal-whitespace-skip-copies` | cleanup | The forward skip stands privately in RH3201, RH3004 and RH5104 fixes and SyntaxIndentationUtilities (10-12 lines each), the backward walk in RH5104 and SameLinePrecedingWhitespaceAnalysis beside the Core owner GetLeadingWhitespaceRunStart, and IsHorizontalWhitespace twice (RH5104, DocumentationCommentCodeFixUtilities); all accept exactly space and tab. | issue: core-trivia-helpers |
| `trailing-whitespace-trim-copies` | cleanup | Three private copies remain beside the formatter's TriviaListUtilities.RemoveTrailingWhitespace (11 lines) and its forwarder: BlankLineCodeFixUtilities (9), DeclarationModifierUtilities (12) and the loop in GetOnlyMemberExpressionBodyRewriteUtilities (13); two more inline loops stand in LineBreakTriviaUtilities.RemoveTrailingEndOfLineTrivia and ReihitsuFormatter.cs line 839; all remove only whitespace trivia. | issue: core-trivia-helpers |
| `per-line-findtrivia-without-shared-helper` | cost | Six calls in the five named places still use SyntaxNode.FindTrivia instead of SyntaxTriviaUtilities.FindTrivia (RawStringLineShifts, ContinuationLineContributor, UsingDirectiveOrderingUtilities, IsInsideCommentOrDisabledText, and two in the RH5104 fix), with the same result; one block with 1000, 4000 and 8000 raw-string statements takes 1.4, 3.1 and 7.8 s, a share of which was not attributed to these calls. | issue: core-trivia-helpers |
| `member-line-break-rule-three-owners` | cleanup | The three owners remain: BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync with BreakGaps (21 + 63 lines), MemberLineStartRewriter (388-line file) and ReihitsuFormatter.FormatSplitFieldInContext (81 lines); the one known disagreement is gone, because neither the formatter nor the RH3202 fix touches a member behind a multi-line comment's closing line. | issue: formatter-and-fixes-share-one-decision |
| `region-blank-line-below-two-owners` | cleanup | RegionDirectiveBlankLineUtilities (Core, RH5032 and RH5024-RH5027) and BlankLineRegionDirectiveRewriter.EnsureBlankLineAfterRegionDirectives (about 40 lines, own exemption for } and end of file) still decide separately; they agreed on }, a comment in front of }, #if in front of }, a comment at the end of the file and an #endregion at the end. | issue: formatter-and-fixes-share-one-decision |
| `wrapped-line-move-classifier-copies` | cleanup | SyntaxIndentationUtilities.MovesWithWrappedCode (45 lines, used by the RH3004, RH3005 and RH7004 fixes) and KeptPartLayout (GetEnclosingInterpolatedString, IsRawString, GetLineAnchor; 36 lines) still classify string lines separately; the RH3005 fix moved a raw string, a raw string with a verbatim hole and a verbatim string with a raw hole as the rule says. | issue: formatter-and-fixes-share-one-decision |
| `block-open-brace-two-owners` | cleanup | A block's { is still placed by LineBreakBlockRewriter.VisitBlock (28 lines) and again by its owner (LineBreakContainedBlockRewriter with 5 call sites, NormalizeBodyBraces, VisitSwitchSection) through BracePlacer; while, if/else, try, using, switch and nested blocks came out right and stable in a second pass. | issue: formatter-phase-owners |
| `doc-comment-region-gap-two-rewriters` | cleanup | BlankLineTokenCleanupRewriter still removes the blank line between a documentation comment and a region directive (20-line method) and BlankLineRegionDirectiveRewriter, two rewriters later, restores it; the output is right and stable for none and two blank lines above #region and for #endregion. | issue: formatter-phase-owners |
| `preceding-token-facts-indirection` | cleanup | PrecedingTokenFacts and TriviaFact still only wrap a token in the tree, turning its trivia into facts and back; 8 files of the blank-line, indentation and core utilities use them (DocumentationCommentFormattingPhase no longer does), and the pipeline spec and sdd/specs/README.md name TriviaFact. | issue: formatter-phase-owners |
| `switch-section-brace-layout-two-owners` | cleanup | SwitchCaseBraceRewriter.AddBraces (82 lines) and IsLastLineEndedByFollowingToken (15) still write their own line breaks beside BracePlacer; the entry's three inputs come out right and stable, now with a blank line between two sections also behind a closing } without break. | issue: formatter-phase-owners |
| `argument-list-fix-layout-and-guard-stated-in-several-specs` | cleanup | The guard is written out in RH5118-004, RH5124-007, RH5125-005 and RH5127-005 and the layout in RH5118-003, RH5125-004 and RH5127-004 (about 110-310 lines each with examples); by reading they state the same behavior, the code has one owner (ConstructPartsCodeFixUtilities), and RH5126 already refers to RH5127. | issue: spec-single-statement |
| `member-container-lists-repeat-shared-doc-001` | cleanup | All ten specs RH8020 to RH8029 still list containers without a union, and RH8024/RH8025 without the extension block, while SHARED-DOC-001 names both and the analyzers report there (run: RH8021 in a union, RH8024 and RH8025 in an extension block). | issue: spec-single-statement |
| `multi-line-comment-later-lines-layout-or-text` | cleanup | SHARED-FIX-003 still calls the indentation of a comment's lines layout, while FMT-INDENT-007 calls the later lines of a /* */ comment text; the formatter moves only the first line. | issue: spec-single-statement |
| `parameter-list-fixes-restate-kept-part-fallback` | cleanup | RH5107.md and RH5109.md still hold the same sentence that restates the FMT-PIPE-035 fallback with only its column trigger; RH3005 and RH5404 refer to FMT-PIPE-035 instead. | issue: spec-single-statement |
| `unicode-escape-name-value-stated-repeatedly` | cleanup | SHARED-DIAG-002 still does not mention Unicode escapes; RH4001, RH4009, SHARED-DOC-012 and SHARED-USING-004 state the decoding themselves (RH7201 and RH7207 show it in examples), and the statements agree. | issue: spec-single-statement |

## 8 to 11 — Individual output questions

4 entries: 1 question 10, 1 question 8, 1 question 11, 1 question 9

| Entry | Group | Today | Recommended |
|---|---|---|---|
| `argument-list-fixes-withheld-for-comment-inside-argument` | decided | RH5101 and RH5102 report the lists but offer no fix because of a comment inside a lambda body; the formatter lays both out correctly. | question 10 |
| `break-with-trailing-comment-before-directive` | decided | RH5011 reports `break; // t` directly above a directive although it exempts the same `break` without the comment; the formatter leaves the line, so the report stays after formatting, and the fix inserts a blank line in front of the directive. | question 11 |
| `array-initializer-object-elements-joined-behind-closing-brace` | decided | An ordinary one-line `new[] { new Item { X = 1 }, new Item { X = 2 } }` becomes a staircase: each further element stays behind the previous `},` and its block is indented from there. | question 8 |
| `rh5102-argument-behind-last-line-of-multi-line-argument` | defect (low) | RH5102 reports nothing for `}, 3)` and also nothing for `Task.Run(() => {...}, token)`, while the formatter puts the last argument on its own line. | question 9 |
