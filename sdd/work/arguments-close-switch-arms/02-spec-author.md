Role: spec author
Commit: d6017dd
Verdict: change doc written

One change doc covers both issues: `sdd/changes/2026-12/switch-arm-and-argument-parenthesis-rules.md`, `Status: Draft`. The nine answers of batch 1 are carried out as recommended. One output question is new (10, under thoenissen/Reihitsu#2144); the draft is written on its recommendation, and only RH5118-004 depends on it.

## thoenissen/Reihitsu#2145

### Changed requirements

- RH5117-001 — An arm on the line on which the arm in front of it ends is reported — added
- RH5117-002 — An arm inside a non-verbatim interpolation is not reported before C# 11 — added
- RH5117-003 — The diagnostic is on the arm — added
- RH5117-004 — The fix lays out the switch expression — added
- RH5206-003 — clarified, wording only: "This rule does not report arms because they share a line"; its non-goal names RH5117
- FMT-BREAK-060 — `Why:` only: RH5117 reports the arm

New rule page `documentation/rules/RH5117.md` and row in `src/Reihitsu.Analyzer.Package/README.MD`. The RH5206 page is unchanged; its text stays true.

### Examples for the tests

RH5117-001, RH5117-002 (C# 10, C# 11 or later, verbatim), RH5117-004 (six examples: code kept, one line, multi-line arm with a comment above it, nested, comment on the split line, comment on another line). RH5117-003 points at RH5117-001.

### Examples checked

How: a throwaway program outside the repository, with a stand-in analyzer and a fix that calls the existing `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` with the parts the spec names and derives from the existing `ReihitsuCodeFixProviderBase`; run through the `FixtureRunner` of `scripts/apply-fix.sh`, each block under LF and CRLF, with the compile check of `scripts/compile-fixture.sh`. The rules themselves do not exist, so this is not a run of shipped code.

- RH5117-001 — compiles; diagnostics match.
- RH5117-002 — compiles; the first block matches with C# 10, the second with the latest version, the third with both.
- RH5117-004 — compiles; every result equals the block shown. The intermediate result of the nested example was checked by applying the fix to the outer arm alone.
- Rule page — parsed only: `status` is undeclared (CS0103) and it is a top-level statement in a library (CS8805), as on neighbouring pages; the fix gives the Correction block.
- Change doc — both RH5117 blocks compile and match.

### Output questions

_None._

### Internal choices

- The value that is switched on is a part too, so `(x+1) switch` keeps its spacing: SHARED-FIX-006 demands it, and the reason of answer 4A gives the same. Alternative: format it.
- A comment on its own line above an arm keeps its offset to the arm (the default of SHARED-FIX-013), unlike RH5303-005. Alternative: let the formatter place it.
- An arm that starts behind the last line of a comment that spans lines is on a later line than the arm in front ends, so it is not reported; this is the wording of answer 1A, and the formatter refuses the shape (FMT-UNSUP-026). Not spelled out in the spec.
- What RH5117 does in a file with a syntax error is not specified, as for RH5206 and RH5114; the fix is withheld there by SHARED-FIX-011.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2144

### Changed requirements

- RH5118-001 — A closing parenthesis below the last argument is reported — added
- RH5118-002 — The diagnostic is on the closing parenthesis — added
- RH5118-003 — The fix lays out the argument list — added
- RH5118-004 — A comment or directive between the arguments withholds the fix — added
- FMT-BREAK-059 — `Why:` only: RH5118 reports the parenthesis
- FMT-PIPE-035 — clarified: its list of constructs names the attribute argument list, a new target of the layout-only mode; the current code already does this
- Non-goals of RH5101, RH5102, RH5106, and RH5307 name RH5118
- RH5106 — no requirement changed. Title and message now end in `last parameter`: `AnalyzerResources.resx` (`RH5106MessageFormat`, `RH5106Title`), the spec's title, the rule page's heading, and the package row. The code-fix title `Move closing parenthesis or bracket` stays. No test quotes the old text.

New rule page `documentation/rules/RH5118.md` and row in the package README.

### Examples for the tests

RH5118-001 (calls and creations, attributes, `with(…)`, comment or directive in the gap, other constructs), RH5118-003 (list, attribute, multi-line last argument, nested list), RH5118-004 (withheld; offered; comment behind the parenthesis). RH5118-002 points at RH5118-001.

### Examples checked

Checked as described for the other issue.

- RH5118-001 — compiles; diagnostics match, the two negative blocks included.
- RH5118-003 — compiles; every result equals the block shown. The one-application claim of the nested example was checked by applying the fix to the outer list alone.
- RH5118-004 — compiles; the withheld blocks stay unchanged with no fix offered, and the offered one gives the block shown.
- Rule page — parsed only: `a` is undeclared (CS0103), CS8805; the fix gives the Correction block.
- Change doc — the three RH5118 parts compile and match.

### Output questions

**10 · RH5118 (new) · Closing parenthesis must be on line of last argument — is the fix offered when an argument holds a comment?**

Input:
```csharp
M(1,
  () =>
  {
      // note
      Run();
  }
  {|RH5118:)|};
M(1, // first
  2
  {|RH5118:)|};
```

Before (`main`): no RH5118. The fixes for the first argument (RH5101) and for arguments that share a line (RH5102) are not offered for a list with a comment anywhere in it.

After, A (recommended) — a comment or directive inside an argument does not matter; one between the arguments withholds the fix:
```csharp
M(1,
  () =>
  {
      // note
      Run();
  });
M(1, // first
  2
  {|RH5118:)|};
```

After, B — a comment or directive anywhere in the list withholds the fix, as for RH5101 and RH5102; both calls stay reported without a fix:
```csharp
M(1,
  () =>
  {
      // note
      Run();
  }
  {|RH5118:)|};
M(1, // first
  2
  {|RH5118:)|};
```

Why A: a lambda with comments in its body is common code, and the comment moves with its argument unchanged.

For the lead: touches RH5118-004 only, with its examples and one section of the change doc. It corrects 01-spec-author.md, which called this a rare input under *Internal choices* and did not ask: a comment in a lambda's body is no comment RH5038 reports, and withholding a fix for code people commonly write is the maintainer's question (`sdd/policy.md`, *Code-fix coverage*). RH5101-004 and RH5102-004 are not changed either way.

### Internal choices

- RH5118 does not report in a file with a syntax error, as RH5106 (SHARED-JOIN-002, whose reason covers a list whose end the parser guessed). Alternative: report, as RH5101 does.
- Which comments in front of the opening parenthesis withhold the fix is taken from RH5102-004 by reference.
- The RH5106 type names keep `LastArgument`; no user sees them. The new type names follow the texts.

### Follow-up candidates

_None._

## Whole run

- `scripts/test.sh --project architecture`: 365 passed, 3 failed, each only because the two rules and their tests do not exist yet: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, and `EveryRequirementOfAnEnforcedSpecIsCovered` (the eight new IDs). The `Uses`, index, and ledger checks pass.
- Not written, because it is outside this role: the resource entries of the two new rules (texts in the change doc's table), their rows in `.editorconfig` and `Reihitsu.sln`, and the documentation comment `RH5106: … last argument` in the RH5106 analyzer, which repeats the old title.
- No intended fix, suspected cause, or hoped-for verdict was in the prompt.
