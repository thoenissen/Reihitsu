Role: spec author
Commit: f80439e
Verdict: spec written

This draft follows maintainer answers 1A and 2A, recorded in `00-lead.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue's own proposal, which judges each lambda on its own at its `=>`, is the alternative that 1A rejected. The change doc records it under *Alternatives considered*.

Files:
- `sdd/changes/2026-11/rh2009-initializer-lambdas.md` — change doc, `Status: Draft`. It lists every visible output change, records 1A and 2A under `Decisions`, and lists the two decisions the author derived from them.
- `sdd/specs/analyzer/RH2009.md` — the spec diff.
- `sdd/specs/requirement-ids.txt` — adds `RH2009-007`.
- `documentation/rules/RH2009.md` — what is reported changes in the normal case: a new kind of member is reported. The description now names initializers, and the lambda bullet says where an initializer lambda counts.
- `documentation/cognitive-complexity.md` — the user-facing scoring guide that RH2009's spec names. *What is scored* adds initializers and one score per variable. The sentence "A lambda in a field, property, or event initializer belongs to no method and is not scored." was stale and is replaced.

## Changed requirements

- RH2009-002 — The members judged — changed. It now points to RH2009-007 for the members that RH2008 does not judge, and its `Why` says why only RH2009 judges initializers.
- RH2009-005 — Lambdas count toward the member that holds them, local functions do not — changed. A lambda is never judged on its own. One in an initializer counts toward that member. One in a constructor initializer, in primary-constructor base-type arguments, or in top-level statements counts toward nothing. The old field-initializer example ("not reported") is replaced with a constructor-initializer and primary-constructor example that is still not reported.
- RH2009-006 — One diagnostic per member, located on its name — changed. For a field or event field, the diagnostic stands on the identifier of its variable. For a property, it stands on the property's identifier, also when the property is judged by its initializer.
- RH2009-007 — An initializer is judged like an expression body — added. It covers:
  - fields, `const` fields included;
  - field-like events;
  - properties with an initializer;
  - one judgment per variable;
  - a property with both an initializer and accessor bodies (`field`), where the initializer and each accessor are judged separately;
  - no recursion in an initializer;
  - "the condition is the initializer, not its content", with examples on both sides: an initializer without a lambda is judged, and a member without an initializer is not.
- The intro paragraph and the non-goals are updated. Removed: the non-goal "field, property, or event initializer". Added to the remaining non-goal: primary-constructor base-type arguments and enum member values.

## Examples for the tests

RH2009-005 (the new constructor-initializer and primary-constructor example), RH2009-007 (all seven examples), and RH2009-006 (the field and event locations, shown in RH2009-007's examples).

## Examples checked

Every example of RH2009-005's new block and of RH2009-007 is its own fixture under `/tmp/claude-0/-home-user-Reihitsu/68db5b8d-7de0-566c-8612-90c10b5af296/scratchpad/fx2/`.

- **Compile check.** `scripts/compile-fixture.sh` on that directory: 8 fixtures, all compile, under the default (latest) language version. This includes the `field`-keyword property with an initializer.
- **Why a scratch runner.** `scripts/apply-fix.sh` cannot run RH2009, because the rule has no code fix. Instead, I ran the real analyzer from a scratch file-based app, `/tmp/claude-0/-home-user-Reihitsu/68db5b8d-7de0-566c-8612-90c10b5af296/scratchpad/runner/run.cs`. It references `Reihitsu.Tooling` and passes `reihitsu.json` as an additional file.
- **Today's output, on each fixture with its example's configuration:**
  - RH2009-007 Score field, default limit: not reported.
  - RH2009-007 kinds block, limit 2: not reported.
  - RH2009-007 two declarators, limit 1: not reported.
  - RH2009-007 dictionary, default limit: not reported.
  - RH2009-007 `Level` property, limit 2: only `get` is reported, "…3, which exceeds the limit of 2." This matches the unchanged part of the example.
  - RH2009-007 local function, limit 2: only `Digits` is reported, with 3. This matches the example.
  - RH2009-007 `Factorial`, limit 5: not reported.
  - RH2009-005 constructor initializer and primary constructor, limit 1: not reported. This matches the example, which this change leaves unchanged.
- **Predicted "after" scores.** 1A defines the target as "judged like a property's expression body". I rewrote each initializer as an expression-bodied property (`/tmp/claude-0/-home-user-Reihitsu/68db5b8d-7de0-566c-8612-90c10b5af296/scratchpad/eq/`) and ran the current analyzer on those:
  - `Mode` 3, `Next` 5, `Changed` 5 at limit 2, with `_start` not reported;
  - `Clamp` 5 at limit 1, with `Sign` not reported;
  - `Handlers` 18 at the default limit;
  - the `Level` initializer 3 at limit 2;
  - `Count` not reported, with `Digits` 3;
  - `Factorial` not reported at limit 5, and 5 at limit 4, so the delegate call is not counted as recursion;
  - the Score field: 21 at the default limit (`fx/exprprop.cs` from stage 01).

  Every score and location in the spec matches these runs.
- **Architecture tests.** `scripts/test.sh --project architecture`: 280 passed, 1 failed. The failure is `RequirementCoverageTests`: "RH2009-007: no test covers it". This is expected until the test implementer tags a test for RH2009-007.

## Output questions

_None._ 1A and 2A cover every visible output change in the change doc. The property that has both an initializer and accessor bodies is reported on its name under 1A ("property … initializer … on the member's name"), and its accessors keep today's behavior.

## Internal choices

- **One judgment per variable** in a declaration with several (`A = …, B = …`), not one summed judgment per declaration. Reason: each variable is a member with its own name and its own initializer, and 1A puts the diagnostic "on the member's name". A summed judgment would have no single name to stand on. The lead may still promote this to an output question if it disagrees that 1A settles it.
- **Enum member values stay unjudged**, recorded as a non-goal. 1A names fields, properties, and events, and stage 01 called that list complete, but enum members were never raised. An enum value is a constant expression that cannot hold a lambda. It reaches the limit only through more than 15 points of nested `?:` in a constant, which nobody writes. Nothing visible changes, because enum values are unjudged today too. Alternative: judge them like `const` fields.
- **No recursion in an initializer**, stated explicitly in RH2009-007. Today's analyzer already gives this for expression-bodied properties: it passes no member symbol for a property, and the runs confirm it.
- **RH2009-007 is placed at the end of the spec**, in ID order. RH2009-002 points to it. The alternative was a sentence inside RH2009-002. A separate requirement was chosen because the decision has its own reason, which differs from RH2008's member set.
- **The scoring guide `documentation/cognitive-complexity.md` is updated** along with the rule page. Its initializer sentence contradicted the new behavior.

## Follow-up candidates

_None_ beyond the one in `00-lead.md`: the Playground visualizer that the maintainer asked for.
