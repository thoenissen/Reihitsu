# RH8501 reports `UnconditionalSuppressMessage` and the IDE's placeholder justification

| | |
|---|---|
| Status | Accepted |
| Date | 2026-11 |
| Affected requirements | RH8501-001, RH8501-002, RH8501-004 |

## What

- RH8501-001 covered `SuppressMessageAttribute` only. It now covers `System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessageAttribute` as well, however it is written; RH8501-002 (justification without text) and RH8501-003 (location) apply to it unchanged.
- RH8501-002 covered every justification except `<Pending>`. It now points to the new requirement for it.
- The new requirement RH8501-004: a `Justification` whose value is exactly the placeholder that Roslyn's suppression code fix writes — `<Pending>` or one of its 13 translations — is reported, compared ordinally. A value that only contains a placeholder, or differs in case or surrounding white space, is not.
- The rule page names `UnconditionalSuppressMessage` and the IDE's placeholder.

## Why

`UnconditionalSuppressMessage` is a suppression like `SuppressMessage` — it differs only in being kept in the compiled assembly — so a missing reason is the same gap (round 8 item 15 of thoenissen/Reihitsu#912, for thoenissen/Reihitsu#1317 Q1). The placeholder is written by a tool, not a person, and states no reason (round 8 item 16, for thoenissen/Reihitsu#1317 Q2).

Roslyn's C# suppression code fix (`CSharpSuppressionCodeFixProvider` in dotnet/roslyn) writes `Justification = "<Pending>"` from the localized resource `FeaturesResources.Pending`, whose translations are `<Čeká>` (cs), `<Ausstehend>` (de), `<pendiente>` (es), `<En attente>` (fr), `<In sospeso>` (it), `<保留中>` (ja), `<보류 중>` (ko), `<Oczekujące>` (pl), `<Pendente>` (pt-BR), `<Ожидание>` (ru), `<bekleyen>` (tr), `<挂起>` (zh-Hans), and `<暫止>` (zh-Hant), read from `src/Features/Core/Portable/xlf/FeaturesResources.<language>.xlf` at dotnet/roslyn commit `e164690274becbc5c503382ad1897efc21012bf2` (`main`, 2026-11). The trimming analyzer's code fix in dotnet/runtime (`UnconditionalSuppressMessageCodeFixProvider`) writes the English `<Pending>` on `UnconditionalSuppressMessage` in every display language, so the placeholder reaches both attribute types.

## Visible output changes

### RH8501 · Code analysis suppressions must have a justification — `UnconditionalSuppressMessage`

Input:

```csharp
using System.Diagnostics.CodeAnalysis;

class C
{
    [UnconditionalSuppressMessage("Trimming", "IL2026")]
    void Q()
    {
    }

    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "")]
    void R()
    {
    }

    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The type is preserved by the caller.")]
    void S()
    {
    }
}
```

Before (`main`): not reported.

After:

```csharp
using System.Diagnostics.CodeAnalysis;

class C
{
    [{|RH8501:UnconditionalSuppressMessage|}("Trimming", "IL2026")]
    void Q()
    {
    }

    [{|RH8501:UnconditionalSuppressMessage|}("Trimming", "IL2026", Justification = "")]
    void R()
    {
    }

    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The type is preserved by the caller.")]
    void S()
    {
    }
}
```

### RH8501 · Code analysis suppressions must have a justification — the IDE's placeholder

Input:

```csharp
using System.Diagnostics.CodeAnalysis;

class C
{
    [SuppressMessage("Design", "CA1000", Justification = "<Pending>")]
    void M()
    {
    }

    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "<Pending>")]
    void N()
    {
    }

    [SuppressMessage("Design", "CA1000", Justification = "<Ausstehend>")]
    void T()
    {
    }

    [SuppressMessage("Design", "CA1000", Justification = "<pending>")]
    void P()
    {
    }

    [SuppressMessage("Design", "CA1000", Justification = " <Pending> ")]
    void Q()
    {
    }

    [SuppressMessage("Design", "CA1000", Justification = "<Pending> Validated by the caller.")]
    void R()
    {
    }
}
```

Before (`main`): not reported.

After:

```csharp
using System.Diagnostics.CodeAnalysis;

class C
{
    [{|RH8501:SuppressMessage|}("Design", "CA1000", Justification = "<Pending>")]
    void M()
    {
    }

    [{|RH8501:UnconditionalSuppressMessage|}("Trimming", "IL2026", Justification = "<Pending>")]
    void N()
    {
    }

    [{|RH8501:SuppressMessage|}("Design", "CA1000", Justification = "<Ausstehend>")]
    void T()
    {
    }

    [SuppressMessage("Design", "CA1000", Justification = "<pending>")]
    void P()
    {
    }

    [SuppressMessage("Design", "CA1000", Justification = " <Pending> ")]
    void Q()
    {
    }

    [SuppressMessage("Design", "CA1000", Justification = "<Pending> Validated by the caller.")]
    void R()
    {
    }
}
```

### Rule page of RH8501

Before: "Every `SuppressMessage` attribute must carry a `Justification` value, and that value must not be empty or consist only of white space."

After: "Every `SuppressMessage` and `UnconditionalSuppressMessage` attribute must carry a `Justification` value. That value must not be empty, consist only of white space, or be the placeholder the IDE writes when it adds a suppression, such as `<Pending>`."

## Decisions

### `UnconditionalSuppressMessage` is the rule's own gap

Round 8 item 15 of thoenissen/Reihitsu#912, option a, confirmed by the maintainer in this run (answer 6A of the output-question batch): `UnconditionalSuppressMessage` is reported exactly like `SuppressMessage`. It is the same construct — a suppression attribute — so it widens RH8501-001 instead of becoming a rule of its own.

### `<Pending>` is no justification

Round 8 item 16 of thoenissen/Reihitsu#912, option a, confirmed by the maintainer in this run together with the placeholder list below (answer 7A).

### The translated placeholders count as well

Decided by the maintainer in this run (answer 7A of the output-question batch, option A): the placeholder is `<Pending>` or one of its 13 Roslyn translations, and the list is complete. The decision's reason — the placeholder is a tool's text, not a reason — holds in every display language of the IDE. The list is a snapshot of an external resource; RH8501-004's `Why` names the Roslyn commit it was read from, and the trimming analyzer's code fix as a second source of `<Pending>`.

### Exact match

Decided by the maintainer in this run with answer 7A: only the whole value, compared ordinally, is a placeholder, with no case or white-space folding. A different case, surrounding white space, or added text was typed by a person.

## Alternatives considered

- **A separate rule for `UnconditionalSuppressMessage`** — rejected by the maintainer's decision (option b of thoenissen/Reihitsu#1317 Q1).
- **Any text counts** — rejected by the maintainer's decision (option b of thoenissen/Reihitsu#1317 Q2).
- **Only the English `<Pending>`** — the literal reading of the decision; rejected by the maintainer (option B of the run's placeholder question, answer 7A chose A).
- **Trimmed or case-insensitive comparison** — rejected by the maintainer (option C of the same question).
