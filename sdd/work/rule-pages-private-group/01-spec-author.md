Role: spec author
Commit: 64c1b19a (statements derived from the tree with this handover's rule-page edits on top)
Verdict: text written

## Changed requirements

_None._ No intended behavior changes, so there is no spec diff and no change doc. The text derives from SHARED-DOC-002, SHARED-DOC-003, RH8017-001, and RH8018-001.

Changed: `documentation/rules/RH8001.md` to `RH8018.md`, one added paragraph each at the end of `## Description`. Nothing else on the pages changed; `general-notes.md` is unchanged.

## Examples for the tests

_None._ Docs lane.

## Examples checked

- Text of RH8001 to RH8016: one fixture file per kind (class, struct, interface, record, record struct, enum with a member, delegate), each with a top-level, `file`, and `internal` declaration, and declarations nested in a class, struct, record, record struct, and interface: without a modifier, `private`, `public`, and, outside structs, `protected` and `private protected`; plus a `public` one nested in a `private` class. `scripts/apply-fix.sh --diagnostics-only` ran for each of the 16 rules; every declaration was reported by exactly the rule the text names.
- Text of RH8017 and RH8018: a class, struct, record, and record struct with a static constructor and constructors without a modifier, `private`, `internal`, and, outside structs, `private protected`. RH8017 reported only `internal` and `private protected`; RH8018 reported only the other three.
- `scripts/compile-fixture.sh` on all eight fixtures: 8 compiled, 0 with errors.
- Not run: a declaration directly in a union. The text covers it as "nested in any other type"; SHARED-DOC-002 states it.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"` (footer, no formatter mention, page examples): 7 passed.
- `LANE CHECK: confirmed — claimed docs, diff needs docs`. No C# file changed.

## Output questions

**1 · Rule pages RH8001 to RH8018 · which declarations count as private**

Input: a user opens the page from the help link of, for example, RH8002 on a nested class without an access modifier, or RH8001 on a `private protected` class.

Before (`main`): no page and no general note says which declarations count as private. The description of RH8001 is, in full:

```text
This rule requires non-private class declarations to have XML documentation. A declaration counts as documented when it has a `<summary>` tag or uses `<inheritdoc/>`.
```

The other 17 pages have the same description for their own kind and group.

After, A (recommended, written in the tree): each page keeps its description and gains one paragraph below it.

`RH8001.md`:

```text
A class with any access modifier other than `private` alone is non-private, including a `private protected` one. A class without an access modifier is non-private when it is not nested or is nested in an interface; nested in any other type, it is private and handled by RH8002 instead. The accessibility of the containing type does not change this.
```

`RH8002.md`:

```text
A class is private when it is declared `private`, or when it has no access modifier and is nested in a type other than an interface. A `private protected` class is non-private and handled by RH8001 instead. The accessibility of the containing type does not change this.
```

`RH8013.md`:

```text
An enum member has no access modifier of its own, so its enum decides. An enum with any access modifier other than `private` alone is non-private, including a `private protected` one. An enum without an access modifier is non-private when it is not nested or is nested in an interface; nested in any other type, it is private and its members are handled by RH8014 instead. The accessibility of the containing type does not change this.
```

`RH8014.md`:

```text
An enum member has no access modifier of its own, so its enum decides. An enum is private when it is declared `private`, or when it has no access modifier and is nested in a type other than an interface. A `private protected` enum is non-private and its members are handled by RH8013 instead. The accessibility of the containing type does not change this.
```

`RH8017.md`:

```text
A constructor with any access modifier other than `private` alone is non-private, including a `private protected` one. In a class, struct, or record, a constructor without an access modifier, including a static constructor, is private and handled by RH8018 instead. The accessibility of the containing type does not change this.
```

`RH8018.md`:

```text
In a class, struct, or record, a constructor is private when it is declared `private` or has no access modifier, which includes a static constructor. A `private protected` constructor is non-private and handled by RH8017 instead. The accessibility of the containing type does not change this.
```

RH8003 to RH8012, RH8015, and RH8016 carry the text of RH8001 (odd numbers) or RH8002 (even numbers) with their own kind of declaration and the number of the paired rule. That list is complete.

After, B: one shared section at the end of `general-notes.md`, and one linking sentence on each of the 18 pages.

Page, as a paragraph below the description, identical on all 18:

```text
See [Private and non-private declarations](general-notes.md#private-and-non-private-declarations) for which declarations count as private.
```

First paragraph of `general-notes.md`, today "These notes apply to every Reihitsu rule. The individual rule pages only describe what is specific to that rule.":

```text
These notes apply to every Reihitsu rule, except the last section, which applies to RH8001 to RH8018. The individual rule pages only describe what is specific to that rule.
```

New last section of `general-notes.md`:

```text
## Private and non-private declarations

The rules RH8001 to RH8018 come in pairs: one rule for the non-private declarations of a kind, and one for the private ones. The declaration itself decides which rule applies; the accessibility of the type that contains it does not change this.

- A declaration with any access modifier other than `private` alone is non-private, including a `private protected` one. A declaration that is only `private` is private.
- A type without an access modifier is non-private when it is not nested or is nested in an interface. Nested in any other type, it is private.
- In a class, struct, or record, a constructor without an access modifier, including a static constructor, is private.
- An enum member has no access modifier of its own, so its enum decides.
```

After, C: no text; the pages stay as they are.

Why A: the answer is on the page the help link opens, worded for that one kind of declaration, and `general-notes.md` keeps holding only what applies to every rule.

Cost of A: the same statement stands on 18 pages, so a later change of the split edits up to 18 files; B edits one.

## Internal choices

- The paragraph names the paired rule by its bare ID, as RH4106 and RH4111 do; the alternative is a link to its page.
- "Nested in a type other than an interface" stands for the class, struct, record, record struct, and union of SHARED-DOC-002, instead of listing them.
- An extension block (it holds no types or constructors) and `file` (such a type is never nested, so the "not nested" case covers it) are not named.
- The constructor text is limited to "in a class, struct, or record", so it makes no statement about an interface's static constructor. No page mentions partial types.
- The text applies to a partial type's part as written, which is what the rules do today. Once thoenissen/Reihitsu#1092 changes that, the sentences about a type without an access modifier on RH8001 to RH8016 need a second look. thoenissen/Reihitsu#1448 leaves every sentence on RH8017 and RH8018 true.

## Follow-up candidates

- Documentation, no code behavior: twelve more pages use the same split of SHARED-DOC-002 and do not say which declarations count as private: RH8020 to RH8029 (methods, properties, indexers, fields, events) and RH8035 and RH8036 (unions). Their descriptions read "This rule requires non-private method declarations to have XML documentation. ..." with their own kind and group. They are outside the issue, which names RH8001 to RH8018, and are unchanged. RH8019 (destructors) and RH8034 (operators) do not use the split and say so.
