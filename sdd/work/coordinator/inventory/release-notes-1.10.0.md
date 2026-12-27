# Reihitsu 1.10.0

This release is about comments. Rules, code fixes, and the formatter now treat every kind of comment the same way: a comment that shares a line with code is reported whatever its kind, spacing rules leave the gap next to a comment alone, and a `/** */` or `/***` comment that documents nothing counts as an ordinary comment. Code fixes no longer touch a line that holds such a comment, and no longer produce code where a directive becomes invalid. Two new rules keep comments and documentation tags tidy, and the documentation rules now check every declaration that can be documented.

> **Heads-up:**
> - **Two new rules, both on by default as warnings:** RH6025 and RH8205 (see *New rules*). Both come with a code fix and Fix All, and the formatter corrects RH6025 too.
> - **More reports.** RH5104 now reports `///` and `/** */` comments behind code. Several layout, region, attribute, and documentation rules check more places than before (see *Changes to existing rules*), so a project that was clean on 1.9.0 can get new diagnostics.
> - **More fixes are withheld.** While a file holds a tab RH5601 reports, only RH5601's fix is offered in that file: fix the tabs first. No fix is offered that would change a line holding a comment RH5104 reports: move the comment with RH5104's fix first.
> - **New output.** Reformatting with 1.10.0 produces a small one-time diff: trailing whitespace inside comments, directives, and disabled text is removed, the final line break behind a trailing `#endif` or `///` goes, a blank line is added around `#pragma` between members, and documentation end tags behind content get their own line. Commit the diff as its own change.
> - **One more file shape is refused.** `reihitsu-format` leaves a file unchanged and exits with code `2` (unless you pass `--suppress-unsupported`) when code stands on the closing line of a comment that spans several lines, such as `/* license⏎*/ using System;`. Move the code to the next line.
> - **Roslyn 5.13.0 is still required.** The current .NET SDK still ships Roslyn 5.12, so keep the compiler toolset reference (see *Upgrading*).

## New rules

| Rule | Title | Code fix |
|---|---|---|
| `RH6025` | Comments must not touch code | ✔ (Fix All) |
| `RH8205` | XML documentation tags must be written in lower case | ✔ (Fix All) |

- RH6025 asks for a space between a comment and the code it touches; the formatter inserts it as well.
- RH8205 reports a known documentation tag in the wrong case (`<Summary>` → `<summary>`); the fix lower-cases its start and end tag.

## Changes to existing rules

- **Comments behind code:** RH5104 reports every ordinary comment that shares a line with code, also `M(); /// tail` and comments around a multi-line interpolated string. A comment that documents a declaration is never reported.
- **Spacing next to comments:** the spacing rules no longer report a gap that touches a comment; RH6002, RH6016, and RH6021 still report the other side, and RH6021 now offers a fix there.
- **Empty comments:** RH3201 no longer reports an empty comment line that separates paragraphs of comments of any kind, and now reports an empty `//` behind code or a directive.
- **Comments that document nothing:** a `/** */` or `/***` comment that documents no declaration counts as an ordinary comment. RH8301–RH8305, RH8307, and RH8308 report only comments that document a declaration; RH5020 asks for the blank line above the others; RH5034 reports a `/***` banner between a documentation comment and its declaration.
- **Documentation rules on every declaration:** RH8102, RH8103, RH8109, RH8110, and RH8202 check every declaration that can be documented and report a `<param>` or `<typeparam>` where there is none. RH8101, RH8105, RH8108, RH8020–RH8025, RH8028, RH8029, and RH8203 judge each part of a partial member or type by its own comment. RH8306 also checks indexers and each part of a partial property. RH8107 and RH8202 report every element instead of one per comment, and the RH8202 fix removes only its own element. RH8309 checks `/** */` comments too. RH8106 leaves `<returns>` on `void` members to RH8107, and RH8203 matches base constructors the way the compiler does, which adds some diagnostics and removes others. Every static constructor is now RH8018 (private) rather than RH8017.
- **Comment placement rules (RH5035, RH5038, RH5039, RH5043, RH5044, RH5046, RH5047, RH5049):** a member-access chain counts as one anchor, `is` and `as` are always checked, and a construct owns only what its braces, brackets, or parentheses enclose.
- **Wrapped constructs:**
  - RH5302 reports `&&` or `||` alone on its line; RH5308 reports `?` or `:` alone on its line and a one-line nested conditional inside a multi-line one, with one diagnostic and one fix per conditional.
  - RH5401, RH5408, and RH5419 report a property or indexer head wrapped across lines.
  - RH5111 reports compound assignments and assignments nested in a declaration.
  - RH5108 checks every parenthesized parameter list, including primary constructors, lambdas, and extension blocks; RH5105–RH5109 also check an indexer's `[…]` parameter list.
- **Attributes (RH5501–RH5531):** an attribute list is judged by the declaration it belongs to. RH5530 and RH5531 also report on one-line accessor bodies.
- **Regions:** RH7303 reports every region inside an element — in a parameter list, an initializer, a type header, or top-level statements — and RH7304 and RH7310 leave those to it. RH7302, RH7306–RH7308, and RH7311 accept the region names RH7401–RH7412 require.
- **Blank lines:** RH5022 reports the blank line below `{ // note`.
- **RH8402** ignores trailing whitespace in header lines.

## Safer code fixes

- **Tabs:** while a file holds a tab RH5601 reports, only RH5601's fix is offered in that file, even when RH5601 is turned off. A tab in a string, disabled text, or an ordinary comment no longer blocks a fix.
- **Comments on a changed line:** no fix — Fix All and renames included — is offered when it would change a line holding a comment RH5104 reports. The RH5104 fix puts the comment above the whole statement or member, and is withheld where the comment would end up with another member, pass another comment, leave its `#if` branch, or become documentation.
- **Directives and joined tokens:** RH8302, RH3201, and RH5104 offer no fix where the change would leave a directive behind code. RH5104 offers none where the comment is all that keeps two tokens apart (`return/* c */ a;` would become `returna;`).
- **Withheld:** RH7501 with a comment in front of the block's closing brace; RH7309 when a region between the regions it reorders closes elsewhere; fixes whose formatted result would hold code on the closing line of a multi-line comment.
- **Now offered:** RH7501 and the empty-type fixes (RH5412–RH5416, RH5418) next to a `/***` comment; the RH7201–RH7207 using-sorting fixes for `/** v */ using System;`, keeping a leading comment on its own line; the RH5308 fix in tuples and `for` headers.

## Formatter

- **Space next to comments:** the formatter inserts the space RH6025 asks for between a comment and the code it touches, and writes exactly one space after a comment that follows `(`, `[`, `<`, or `->`.
- **Line ends:** trailing whitespace is removed on directive lines, in every comment line, and in disabled text; a line break inside a `/* */` comment or disabled text gets the file's line ending. The final line break is also removed behind a trailing directive or `///` comment.
- **Documentation comments:** a documentation comment behind code moves only when it documents a declaration; otherwise it stays where it is. An end tag behind content gets its own line, inline elements and `<code>` keep their line breaks, and an element that follows a multi-line element starts its own line.
- **Blank lines:** a blank line goes in front of `#pragma` and `#nullable` directives between members, and behind the matching `restore`.
- **Joins:** tuple types, function-pointer types, and array brackets are joined onto one line. Inside list elements, line breaks in front of `switch`, in front of a one-line `{ … }`, and after an argument name are joined.
- **Usings and regions:** a comment that starts its line stays on its own line above the sorted using directive. Region names keep their casing.
- **Unsupported syntax:** the formatter leaves the file unchanged and reports it when code stands on the closing line of a comment that spans several lines.

## CLI

- The new refusal exits with code `2` and reads `unsupported syntax: code behind the closing line of a comment that spans several lines`; `--suppress-unsupported` turns it into a warning.
- `--check` now also reports a file whose only difference is the final line break behind a directive or a `///` comment.

## Bug fixes

- The formatter no longer writes code that does not compile for `/* b */ /// c` followed by a blank line and an `#if`.
- The RH5404 family no longer changes a raw string's value in a declaration that starts in column 0, and the RH5110 fix no longer deletes a comment or directive between `}` and `;`.
- Removing a trailing enum comma and sorting usings in front of a type no longer leave whitespace that only a second run removed.
- Fix All of RH7303 and RH7310 no longer leaves stray blank lines.

## Upgrading

```shell
dotnet add package Reihitsu.Analyzer --version 1.10.0
dotnet tool update -g Reihitsu.Cli --version 1.10.0
```

Until your .NET SDK ships Roslyn 5.13 or newer, keep the compiler toolset reference, for example in `Directory.Build.props`:

```xml
<PackageReference Include="Microsoft.Net.Compilers.Toolset"
                  Version="5.13.0"
                  PrivateAssets="all" />
```

Run the formatter once over your code base and commit the result as its own change, fix the tabs RH5601 reports so that the other code fixes are offered again, and check the files the formatter reports as unsupported.
