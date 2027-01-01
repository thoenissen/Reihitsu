Role: spec author
Commit: c0def08e137313145049a3b27334002d60b4677d
Verdict: change doc written

The spec, the change doc, the rule page, the index row, and the ledger lines are written. One output question is open (below). It blocks no other requirement or test, so it can go into the batch before the test implementer.

`RH2112` is provisional: the next free number in `RH21##` on `origin/main`. If the coordinator gives another one, these carry it: `sdd/specs/analyzer/RH2112.md` (name and content), `sdd/specs/README.md`, `sdd/specs/requirement-ids.txt`, the non-goals of `RH2005.md` and `RH2101.md`, `sdd/changes/2027-01/extension-block-exclusivity.md`, and `documentation/rules/RH2112.md` (name and content).

## Changed requirements

- RH2112-001 — A public or internal member next to an extension block is reported — added
- RH2112-002 — The class is judged over all its parts — added
- RH2112-003 — A private member and a static constructor are not reported — added
- RH2112-004 — A classic extension method is not reported — added
- RH2112-005 — Of the nested types, only a static class is reported — added
- RH2112-006 — One diagnostic per declaration, on its name — added

No requirement of RH2005 or RH2101 changes; each gains a non-goal that names RH2112.

## Examples for the tests

RH2112-001 to RH2112-006. Stated without an example block of its own: an extension block in a generated part of the class, and a member in a generated part (RH2112-002).

## Examples checked

- Every example of RH2112-001 to RH2112-006, without its markup: `scripts/compile-fixture.sh` — 8 of 8 compile. RH2112 itself is not built, so its marked spans are unchecked.
- Every C# block of the change doc: 7 of 7 compile. Violation and correction of the rule page: 2 of 2 compile.
- The statements about other rules, with `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF: RH2005 reports `Count` (RH2112-001, change 1) and `First` (change 3) and no other field of the examples; RH2101 reports only `Options`, and RH2107 only `Mode` (RH2112-005, change 2). No analyzer failure and no parse error.
- RH7110 reports the order of some members in the examples of RH2112-001, -004, and -005 and in changes 1 and 2. That is a different subject and is not mentioned there.
- A static class cannot declare a `protected`, `protected internal`, or `private protected` field (CS1057, run), but it can declare a nested `static` class with each of them (compiles). This is the output question below.
- `scripts/test.sh --project architecture`: 372 passed, 3 failed, each only because the rule and its tests do not exist yet: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType` (`RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalyzer`), and `EveryRequirementOfAnEnforcedSpecIsCovered` (the six new IDs).
- `RuleDocumentationConventionTests` and `RuleDocumentationExampleTests`: 4 passed, 1 failed, because no analyzer reports `RH2112` yet (`EveryNonOptedOutDocumentPassesVerification`).

## Output questions

**1 · RH2112 (new) · Types with extension blocks should only expose extensions — nested `static` class with a `protected` accessibility**

The answers name `public`, `internal`, and private members. A nested type is the one kind of member that can also be `protected` in such a class, so these three accessibilities are the complete rest.

Input:
```csharp
public static class Extensions
{
    extension(string value)
    {
        public bool IsEmptyText => value.Length == 0;
    }

    protected internal static class Helper
    {
    }

    protected static class Limits
    {
    }

    private protected static class Cache
    {
    }
}
```

Before (`main`): no nested-type rule reports them.

After, A (recommended): only `protected internal` is reported.
```csharp
public static class Extensions
{
    extension(string value)
    {
        public bool IsEmptyText => value.Length == 0;
    }

    protected internal static class {|RH2112:Helper|}
    {
    }

    protected static class Limits
    {
    }

    private protected static class Cache
    {
    }
}
```

After, B: everything that is not private is reported.
```csharp
public static class Extensions
{
    extension(string value)
    {
        public bool IsEmptyText => value.Length == 0;
    }

    protected internal static class {|RH2112:Helper|}
    {
    }

    protected static class {|RH2112:Limits|}
    {
    }

    private protected static class {|RH2112:Cache|}
    {
    }
}
```

After, C: none of the three is reported; only plain `public` and `internal` are.

Why A: the whole project can use a `protected internal` class like an `internal` one, while nothing outside the class can use the other two, because no class can derive from a static class.

Checked: another class of the project compiles when it uses `Helper` and fails with CS0122 when it uses `Limits` or `Cache`. Requirements it touches: RH2112-003 and RH2112-005, which do not mention the case until it is answered.

## Internal choices

- A change doc is required, because a rule is added.
- `RH21##` instead of `RH20##`: the range already holds the rules about types and nested types. Alternative: the next free number in `RH20##`.
- No code fix is a decision of the change doc and the header's `None`, not a requirement (`sdd/README.md`, *Analyzer specs*).
- A `partial` member in two parts is reported once, on the part SHARED-DIAG-012 selects; SHARED-DIAG-004 demands it. A nested `partial` `static` class is reported on each part, as SHARED-NESTED-002 gives for nested types. Both follow unchanged requirements.
- An extension block in a generated part counts for the hand-written parts. It follows the answer that the class is judged over all its parts and files.
- A nested type of another kind is not reported here even when its own rule is turned off. It follows the answer that nested types are those rules' matter; a rule does not depend on another rule's configuration.
- An extension block without members counts, since the answer asks for "at least one extension block".
- The rule page names what is reported and that private members and `this`-parameter methods are fine; the overlap with RH2005 and the partial and nested-type details stay in the spec.
- Left to the implementer, as its role file assigns: the two resource entries (title and message both `Types with extension blocks should only expose extensions.`), the package README row, and the page in `Reihitsu.sln`.

## Follow-up candidates

_None._
