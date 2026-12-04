Role: spec author
Commit: a3f911c
Verdict: spec written

No change doc: this is a clarification. Every added sentence writes down what the code does today, which the probe runs listed under *Examples checked* confirm. The prompt carried no intended fix or verdict.

## Changed requirements

- SHARED-TYPEREGION-006 — The top-level regions of a type declaration — clarified. The condition "none lies inside a nested extension block" is dropped. The top-level regions are now the pairs "outside its nested type, enum, and extension block declarations". The ownership sentence now lists the extension block ("the innermost class, struct, interface, record, record struct, union, enum, or extension block declaration whose braces enclose it"), and the `Why:` names it. There are three new examples: RH7311 over a type whose extension block holds a region (reported), RH7305 when the only region lies inside the block (reported), and RH7305 when a region of the type surrounds the block (not reported).
- SHARED-TYPEREGION-002 — The members a type declares itself are counted — clarified. A region among the members of a nested extension block belongs to that block.
- SHARED-TYPEREGION-005 — Inside executable code and between declarations — clarified. "between the members of a type, of an extension block, or of an enum". The RH7303 negative example gains a `static class X` whose extension block holds a region.
- SHARED-ORDER-004 — A region boundary is not crossed — clarified (`sdd/specs/shared/ordering-move-safety.md`). Its second sentence repeated the ownership rule, which SHARED-TYPEREGION-006 now states. It now refers to that requirement: "belongs to the block, not to the type that contains it, and is not one of that type's top-level regions (SHARED-TYPEREGION-006)". The rule is the same. No ID was added, so `requirement-ids.txt` is unchanged.

No rule page changed: what is reported and how to fix it does not change for users.

## Examples for the tests

- SHARED-TYPEREGION-006: the three new extension-block examples. The RH7311 one is the covering test the issue asks for; tag it SHARED-TYPEREGION-006.
- SHARED-TYPEREGION-005: the extended RH7303 negative example (optional; the block's region is not reported).

## Examples checked

Fixtures are under `/tmp/tr` and `/tmp/tr2`. Each one was also run as a throwaway analyzer test in a separate `git worktree` under `/tmp`, which has since been removed. That was needed because `apply-fix.sh` refuses RH7305 and RH7311, which have no code-fix provider.

- SHARED-TYPEREGION-006, RH7311 example: `compile-fixture.sh` says it compiles. A throwaway `Verify` with only the third `#region Methods` marked passed.
- SHARED-TYPEREGION-006, RH7305 example with the region only inside the block: compiles. A throwaway `Verify` with the diagnostic on `E` passed.
- SHARED-TYPEREGION-006, RH7305 example with a region of `E` around the block: compiles. A throwaway `Verify` with no diagnostic passed.
- SHARED-TYPEREGION-005, RH7303 negative example: compiles. `apply-fix.sh RH7303` reported `no-diagnostic` under LF and CRLF.
- `scripts/test.sh --project architecture`: 282 tests passed.

## Output questions

_None._

## Internal choices

- I clarified SHARED-TYPEREGION-006 in place rather than adding a new SHARED-TYPEREGION-007. The ownership sentence and the top-level-region definition already live in 006, and the clarification is the same decision. Alternative: a new requirement for extension blocks, which would leave 006 with an exception that the new requirement then lifts.
- I reduced SHARED-ORDER-004's second sentence to a reference to SHARED-TYPEREGION-006 (sdd/README.md: a rule a shared spec states is referenced, not restated). Alternative: leave the ordering spec untouched and accept the duplicate.
- I extended SHARED-TYPEREGION-005 and SHARED-TYPEREGION-002 so that 006's preconditions and the ownership rule are well defined for directives inside a block. Alternative: rely on "type" covering the extension block implicitly.
- I left the RH7311 spec's explanatory "such as" list (RH7311 section that refers to SHARED-TYPEREGION-006) unchanged. It is illustrative, and 006 defines the set.

## Follow-up candidates

- **No region rule checks an extension block's own regions.** RH7305, RH7305A, RH7308, RH7309, and RH7311 register only class, struct, interface, record, record struct, and union declarations (and RH7305 and RH7305A only top-level ones), so they never visit an `ExtensionBlockDeclarationSyntax`. Input:

  ```csharp
  public static class E
  {
      extension(int value)
      {
          #region Methods

          public int Twice() => value * 2;

          #endregion

          #region Methods

          public int Thrice() => value * 3;

          #endregion
      }
  }
  ```

  Real output: RH7311 reports nothing (confirmed by a throwaway analyzer test). Why it may look wrong: a class nested in `E` with the same two regions is a `ClassDeclaration` that RH7311 visits, so the repeated description there would be reported. I found this by reading the code (the registration has no nesting check), not by running it. Requirement IDs touched: RH7311-001, SHARED-TYPEREGION-006, and the corresponding requirements of RH7308 and RH7309. Readings: (A) the block's outline is checked like a type's, so the second `{|RH7311:#region Methods|}` is reported; (B) an extension block is not a type, so the input above stays unreported. Recommendation: B, unless the maintainer wants the block treated like a nested type. This is outside thoenissen/Reihitsu#2073, which asks only about the containing type's regions and who owns the block's regions.
