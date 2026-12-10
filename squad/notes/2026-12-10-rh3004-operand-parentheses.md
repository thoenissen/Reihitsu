# rh3004-operand-parentheses

| | |
|---|---|
| Date | 2026-12-10 |
| Run | issue #1436 |
| Pull request | #2189 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Cast and binary operands: offer the fix and write the lambda in one pair of parentheses? | A | yes |
| 2 | output question | Comment between the operand and the operator: behind the closing parenthesis or inside the pair? | A (behind) | yes |
| 3 | output question | Anonymous method followed by the null-forgiving `!`: pair, as today, or no fix? | A (pair) | yes |

## Cost

One output batch (three questions, answered at once), no escalation. The issue's `static` goal already held on main at intake.

The expensive part was one decision restated five times: which inputs keep the fix when the lambda could bind differently. Audit 1 found a user-defined operator reached through `( )`/`!` (repair round 1). Audit 2 repeated the class through other wrappers (`checked`, collection and tuple elements, switch arms); the lead decided it as an architecture finding and replaced the wrapper walk by the existing shared binding check (`RewriteBindingUtilities`), which also absorbed a pre-existing follow-up candidate (`Expression` overloads in arguments, `+=`, `?:`). Audits 3–5 then found the spec's prose restating the compiler's conversion result by category (errors, then positions, then the `+=` target); repair round 2 and two architecture-route passes fixed text and tests only, the last proven with `verify-text-only.sh`. Two repair rounds used.

Other stops: the implementer hit an account usage limit once and was resumed; a new NuGet advisory (NU1903) broke the Release build until origin/main, which had already bumped the package, was merged.

## Usage

Session `4d21f452-4936-5373-8c03-e6b44c7a2cb2`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 42 | 136 | 337 | 67.584 | 10.413 | 23.129.521 | 434.272 | 0 | 434.272 | 52.587 | 221.025 |
| spec-author | 1 | a7204e172c47080f3 | Spec author for #1436 | large | medium | 1 | 44 | 88 | 32.520 | 12.437 | 3.574.792 | 113.670 | 113.670 | 0 | 13.385 | 106.685 |
| skeptic | 1 | a6ab978c776f72c82 | Skeptic for #1436 | large | high | 1 | 47 | 94 | 55.955 | 31.791 | 4.669.756 | 147.904 | 147.904 | 0 | 12.970 | 140.874 |
| spec-author | 2 | a490cb32df4dbc0be | Spec amendment for #1436 | large | medium | 1 | 19 | 38 | 14.125 | 2.398 | 858.621 | 58.963 | 58.963 | 0 | 13.600 | 51.763 |
| test-implementer | 1 | a263cf7a1411051bb | Test implementer for #1436 | large | medium | 1 | 54 | 108 | 64.651 | 29.271 | 6.504.493 | 185.265 | 185.265 | 0 | 13.466 | 178.201 |
| spec-author | 3 | a0cbdd8d970f70a44 | Spec clarification for #1436 | large | medium | 1 | 18 | 36 | 11.191 | 3.316 | 715.289 | 49.372 | 49.372 | 0 | 13.534 | 42.238 |
| test-implementer | 2 | a0987c7c38292a1c8 | Tests for trailing-comment case | large | medium | 1 | 16 | 32 | 11.128 | 2.185 | 631.805 | 57.737 | 57.737 | 0 | 13.523 | 50.616 |
| implementer | 1 | a6167c6ae4622523f | Implementer for #1436 | large | medium | 1 | 23 | 46 | 15.068 | 4.407 | 1.028.453 | 145.054 | 145.054 | 0 | 13.557 | 68.354 |
| cleaner | 1 | adceb405859224d42 | Cleaner for #1436 | medium | low | 1 | 4 | 8 | 1.140 | 0 | 54.829 | 21.583 | 21.583 | 0 | 13.384 | 8.201 |
| spec-checker | 1 | aee3a47667fb6d05f | Spec checker for #1436 | medium | medium | 1 | 7 | 14 | 3.367 | 372 | 180.551 | 37.374 | 37.374 | 0 | 12.897 | 29.773 |
| auditor | 1 | ad546a980bd9d0af5 | Auditor for #1436 | large | high | 1 | 46 | 92 | 51.401 | 33.484 | 5.132.063 | 189.612 | 189.612 | 0 | 12.938 | 176.676 |
| spec-author | 4 | ae969fcb529be3a9e | Repair 1 spec for #1436 | large | medium | 1 | 22 | 44 | 19.278 | 5.393 | 1.121.130 | 66.484 | 66.484 | 0 | 13.523 | 58.718 |
| test-implementer | 3 | a885016df5d0a483a | Repair 1 tests for #1436 | large | medium | 1 | 19 | 38 | 14.046 | 2.948 | 816.405 | 57.972 | 57.972 | 0 | 13.547 | 50.182 |
| implementer | 2 | a0548c91961474882 | Repair 1 code for #1436 | large | medium | 1 | 24 | 48 | 13.107 | 1.208 | 1.002.024 | 179.711 | 179.711 | 0 | 13.523 | 55.695 |
| spec-author | 5 | a4e95a738df22336a | Repair 1 spec reference | large | medium | 1 | 11 | 22 | 5.427 | 1.199 | 300.106 | 34.587 | 34.587 | 0 | 13.566 | 26.778 |
| cleaner | 2 | aee652bd5eec77ce1 | Repair 1 cleaner | medium | low | 1 | 5 | 10 | 1.156 | 0 | 61.503 | 16.956 | 16.956 | 0 | 13.394 | 3.564 |
| spec-checker | 2 | ad2ed14cdfc3ff573 | Repair 1 spec checker | medium | medium | 1 | 8 | 16 | 3.882 | 257 | 199.087 | 49.041 | 49.041 | 0 | 12.931 | 36.112 |
| auditor | 2 | a9e97417c296cb913 | Repair 1 audit for #1436 | large | high | 1 | 31 | 62 | 33.072 | 17.189 | 2.409.401 | 139.656 | 139.656 | 0 | 12.994 | 126.664 |
| spec-author | 6 | a7ff848215f5391fe | Architecture spec for #1436 | large | medium | 1 | 34 | 68 | 36.629 | 13.475 | 2.350.001 | 96.757 | 96.757 | 0 | 13.643 | 88.871 |
| test-implementer | 4 | a3f2e0c0b9c81d412 | Architecture tests for #1436 | large | medium | 1 | 25 | 50 | 25.538 | 6.387 | 1.398.965 | 83.606 | 83.606 | 0 | 13.490 | 75.873 |
| implementer | 3 | a76a2444d69b7710c | Architecture code for #1436 | large | medium | 2 | 27 | 54 | 16.164 | 4.055 | 1.463.301 | 195.510 | 195.510 | 0 | 13.498 | 78.886 |
| spec-author | 7 | acabf03c7946e4604 | Narrow RH3004-013 and page example | large | medium | 1 | 22 | 44 | 11.807 | 2.376 | 999.501 | 62.956 | 62.956 | 0 | 13.564 | 55.792 |
| test-implementer | 5 | ad4bfadda10e2731d | Tests for non-binding target type | large | medium | 1 | 15 | 30 | 6.893 | 646 | 484.140 | 79.585 | 79.585 | 0 | 13.495 | 33.502 |
| cleaner | 3 | a3b5aede823360ac8 | Cleaner after architecture route | medium | low | 1 | 6 | 12 | 1.684 | 83 | 85.121 | 11.268 | 11.268 | 0 | 13.396 | 4.273 |
| cleaner | 4 | a31e4bf2995465ec4 | Cleaner re-run after merge | medium | low | 1 | 4 | 8 | 1.062 | 0 | 52.878 | 10.941 | 10.941 | 0 | 13.436 | 3.906 |
| spec-checker | 3 | aeb8bac33d2099306 | Spec checker after architecture route | medium | medium | 1 | 11 | 22 | 5.192 | 941 | 287.229 | 38.826 | 38.826 | 0 | 12.950 | 31.172 |
| auditor | 3 | a6988585db07f6c32 | Audit architecture change #1436 | large | high | 1 | 51 | 102 | 61.856 | 34.908 | 6.186.635 | 189.650 | 189.650 | 0 | 13.013 | 181.933 |
| spec-author | 8 | ad8615a32e110969c | Repair 2 spec for #1436 | large | medium | 1 | 21 | 42 | 15.173 | 3.994 | 944.320 | 61.360 | 61.360 | 0 | 13.534 | 54.226 |
| test-implementer | 6 | a34a50f6db43c71d5 | Repair 2 tests for #1436 | large | medium | 1 | 16 | 32 | 8.309 | 665 | 499.076 | 37.057 | 37.057 | 0 | 13.519 | 29.940 |
| cleaner | 5 | a968e72d37efe79f3 | Repair 2 cleaner for #1436 | medium | low | 1 | 6 | 12 | 1.648 | 0 | 86.324 | 19.551 | 19.551 | 0 | 13.443 | 6.110 |
| spec-checker | 4 | adb8435681c2b44e3 | Repair 2 spec checker | medium | medium | 1 | 8 | 16 | 3.240 | 163 | 153.649 | 34.045 | 34.045 | 0 | 12.931 | 21.116 |
| auditor | 4 | a20020ba556b18bac | Repair 2 audit for #1436 | large | high | 1 | 23 | 46 | 28.553 | 15.437 | 1.263.101 | 91.476 | 91.476 | 0 | 12.990 | 78.488 |
| spec-author | 9 | a711250a2108aa126 | Finding 8 spec for #1436 | large | medium | 1 | 21 | 42 | 14.934 | 3.191 | 878.318 | 56.695 | 56.695 | 0 | 13.557 | 48.895 |
| test-implementer | 7 | a930601781737b46e | Finding 8 tests for #1436 | large | medium | 1 | 10 | 20 | 5.220 | 230 | 280.233 | 33.172 | 33.172 | 0 | 13.481 | 26.093 |
| cleaner | 6 | af8772c3e924cbdc7 | Finding 8 cleaner | medium | low | 1 | 5 | 10 | 967 | 0 | 67.808 | 10.348 | 10.348 | 0 | 13.395 | 3.354 |
| spec-checker | 5 | aa8d9b9c83964310f | Finding 8 spec checker | medium | medium | 1 | 6 | 12 | 2.441 | 178 | 124.405 | 28.513 | 28.513 | 0 | 12.932 | 21.522 |
| auditor | 5 | a7c249163054a1904 | Finding 8 audit for #1436 | large | high | 1 | 19 | 38 | 20.127 | 7.729 | 934.495 | 71.556 | 71.556 | 0 | 13.026 | 64.468 |
| spec-author | 10 | a6eab9d76c341e42c | Finding 9 text fix | large | medium | 1 | 10 | 20 | 7.766 | 1.975 | 297.230 | 44.320 | 44.320 | 0 | 13.484 | 30.838 |
| validator | 1 | a818e999e05a824df | Validator for #1436 | small | low | 1 | 11 | 22 | 4.036 | 466 | 234.665 | 52.766 | 52.766 | 0 | 12.890 | 18.183 |
| issue-manager | 1 | a96075d794614df5e | Issue manager for #1436 | medium | medium | 1 | 6 | 12 | 2.978 | 273 | 132.735 | 27.083 | 27.083 | 0 | 12.910 | 19.469 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 804 | 1.673 | 667.522 | 252.707 | 69.873.175 | 2.963.959 | 2.529.687 | 434.272 |
| medium | 76 | 152 | 28.757 | 2.267 | 1.486.119 | 305.529 | 305.529 | 0 |
| small | 11 | 22 | 4.036 | 466 | 234.665 | 52.766 | 52.766 | 0 |
| **Total** | 891 | 1.847 | 700.315 | 255.440 | 71.593.959 | 3.322.254 | 2.887.982 | 434.272 |

## Decisions taken

24 decisions. Those the maintainer may want to see, all listed in the PR's review notes: the cases decided by the answered pattern of answer 1A (comment behind `}` of an operand gives an expression body; `e + delegate…` with only `operator +(E, Delegate)` and the CS9342 input now get the fix); the rare class now withheld by the shared binding check (including `IQueryable.Where(delegate…)`, which main rewrote to bind `Queryable.Where`); the `using System;` added to the RH3004 rule page example.

## Suggestions

- When a fix guard reads a compiler result (a conversion, a binding), the spec author should state the requirement by that result from the first draft and give only concrete, tested examples, never a list of categories. Three audits here found one more category each (errors, positions, `+=` targets) in prose restating `GetConversion(...).Exists`.
- The skeptic's premise check could ask, for any fix that changes what an expression is (anonymous method → lambda), whether an existing shared binding check already covers the class; the run built and then deleted a private walk for user-defined operators before reaching `RewriteBindingUtilities`.
