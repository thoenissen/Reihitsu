using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.SelfHosting.Test.Utilities;

namespace Reihitsu.SelfHosting.Test.Repository;

/// <summary>
/// Verifies the Reihitsu rule severities of the root <c>.editorconfig</c> the repository's own build uses
/// </summary>
[TestClass]
public sealed class RuleSeverityTests
{
    #region Fields

    /// <summary>
    /// Shipped rules that deliberately have an entry that switches them off, or none at all, so the analyzer's own
    /// default applies to them: RH7305A is the alternative to RH7305, which the <c>.editorconfig</c> enables, and stays off
    /// </summary>
    private static readonly string[] _rulesWithoutEnablingEntry = ["RH7305A"];

    /// <summary>
    /// Matches a rule severity entry of an <c>.editorconfig</c>
    /// </summary>
    private static readonly Regex _severityEntry = new(@"^\s*dotnet_diagnostic\.(?<id>[A-Za-z0-9]+)\.severity\s*=\s*(?<severity>\w+)\s*$",
                                                       RegexOptions.Multiline | RegexOptions.CultureInvariant,
                                                       Regex.InfiniteMatchTimeout);

    #endregion // Fields

    #region Tests

    /// <summary>
    /// Verifies that every Reihitsu entry of the <c>.editorconfig</c> names a rule the analyzer assembly ships, so no
    /// entry is silently ignored
    /// </summary>
    [TestMethod]
    public void EveryReihitsuEntryNamesAShippedRule()
    {
        // Arrange
        var shippedRuleIds = GetShippedRuleIds();

        // Act
        var unknownRuleIds = LoadReihitsuEntries().Keys
                                                  .Where(ruleId => shippedRuleIds.Contains(ruleId) == false)
                                                  .Order(StringComparer.Ordinal)
                                                  .ToList();

        // Assert
        Assert.IsGreaterThan(0, shippedRuleIds.Count, "No shipped rule was found.");
        Assert.IsEmpty(unknownRuleIds, $".editorconfig names rules that no analyzer ships: {string.Join(", ", unknownRuleIds)}");
    }

    /// <summary>
    /// Verifies that the <c>.editorconfig</c> lists every rule the analyzer assembly ships, so the severity of every
    /// shipped rule in the repository's own build is written out explicitly and does not depend on the default severity
    /// </summary>
    [TestMethod]
    public void EditorConfigListsEveryShippedRule()
    {
        // Arrange
        var shippedRuleIds = GetShippedRuleIds();
        var entries = LoadReihitsuEntries();

        // Act
        var missingRuleIds = shippedRuleIds.Where(ruleId => entries.ContainsKey(ruleId) == false)
                                           .Where(ruleId => _rulesWithoutEnablingEntry.Contains(ruleId, StringComparer.Ordinal) == false)
                                           .Order(StringComparer.Ordinal)
                                           .ToList();

        // Assert
        Assert.IsGreaterThan(0, shippedRuleIds.Count, "No shipped rule was found.");
        Assert.IsEmpty(missingRuleIds, $".editorconfig has no entry for these shipped rules: {string.Join(", ", missingRuleIds)}");
    }

    /// <summary>
    /// Verifies that every Reihitsu entry of the <c>.editorconfig</c> is either <c>warning</c> or <c>none</c>, because
    /// the build reports a rule as a warning and the Release configuration turns every warning into an error
    /// </summary>
    [TestMethod]
    public void EveryReihitsuEntryIsAWarningOrOff()
    {
        // Act
        var violations = LoadReihitsuEntries().Where(entry => string.Equals(entry.Value, "warning", StringComparison.OrdinalIgnoreCase) == false
                                                              && string.Equals(entry.Value, "none", StringComparison.OrdinalIgnoreCase) == false)
                                              .Select(entry => $"{entry.Key} = {entry.Value}")
                                              .Order(StringComparer.Ordinal)
                                              .ToList();

        // Assert
        Assert.IsEmpty(violations, $".editorconfig sets rules to a severity other than warning or none: {string.Join(", ", violations)}");
    }

    /// <summary>
    /// Verifies that every rule exempted from the enabling entries is a shipped rule the <c>.editorconfig</c> does not
    /// enable, so the exemption list cannot go stale
    /// </summary>
    [TestMethod]
    public void ExemptionsNameShippedRulesThatAreNotEnabled()
    {
        // Arrange
        var shippedRuleIds = GetShippedRuleIds();
        var entries = LoadReihitsuEntries();

        // Act
        var staleRuleIds = _rulesWithoutEnablingEntry.Where(ruleId => shippedRuleIds.Contains(ruleId) == false
                                                                      || string.Equals(entries.GetValueOrDefault(ruleId),
                                                                                       "warning",
                                                                                       StringComparison.OrdinalIgnoreCase))
                                                     .Order(StringComparer.Ordinal)
                                                     .ToList();

        // Assert
        Assert.IsEmpty(staleRuleIds, $"These exemptions are not shipped rules that .editorconfig leaves off: {string.Join(", ", staleRuleIds)}");
    }

    /// <summary>
    /// Verifies that the <c>.editorconfig</c> enables the limit rules RH2008, RH2009, RH2010, and RH2111 as warnings, like
    /// every other rule it enables
    /// </summary>
    /// <param name="ruleId">Rule ID</param>
    [TestMethod]
    [DataRow("RH2008")]
    [DataRow("RH2009")]
    [DataRow("RH2111")]
    public void EditorConfigReportsDesignRuleAsWarning(string ruleId)
    {
        AssertEditorConfigReportsRuleAsWarning(ruleId);
    }

    /// <summary>
    /// Verifies that the <c>.editorconfig</c> enables the shipped layout and spacing rules it once had no entry for as
    /// warnings, like every other rule it enables
    /// </summary>
    /// <param name="ruleId">Rule ID</param>
    [TestMethod]
    [DataRow("RH5113")]
    [DataRow("RH5308")]
    [DataRow("RH5417")]
    [DataRow("RH6023")]
    [DataRow("RH6024")]
    [DataRow("RH6025")]
    public void EditorConfigReportsLayoutOrSpacingRuleAsWarning(string ruleId)
    {
        AssertEditorConfigReportsRuleAsWarning(ruleId);
    }

    /// <summary>
    /// Verifies that the <c>.editorconfig</c> enables the shipped organization rules it once had no entry for as warnings,
    /// like every other rule it enables
    /// </summary>
    /// <param name="ruleId">Rule ID</param>
    [TestMethod]
    [DataRow("RH7110")]
    [DataRow("RH7308")]
    [DataRow("RH7309")]
    [DataRow("RH7310")]
    [DataRow("RH7311")]
    [DataRow("RH7409")]
    [DataRow("RH7410")]
    [DataRow("RH7411")]
    [DataRow("RH7412")]
    public void EditorConfigReportsOrganizationRuleAsWarning(string ruleId)
    {
        AssertEditorConfigReportsRuleAsWarning(ruleId);
    }

    /// <summary>
    /// Verifies that the <c>.editorconfig</c> switches RH8402 off
    /// </summary>
    [TestMethod]
    public void EditorConfigSwitchesOffRH8402()
    {
        // Act
        var entries = LoadReihitsuEntries();

        // Assert
        Assert.AreEqual("none", entries.GetValueOrDefault("RH8402"), true, "Severity of RH8402 in .editorconfig");
    }

    /// <summary>
    /// Verifies that the <c>.editorconfig</c> switches RH2010 off as long as the repository's own test methods exceed its
    /// limit
    /// </summary>
    [TestMethod]
    public void EditorConfigSwitchesOffRH2010()
    {
        // Act
        var entries = LoadReihitsuEntries();

        // Assert
        Assert.AreEqual("none", entries.GetValueOrDefault("RH2010"), true, "Severity of RH2010 in .editorconfig");
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Asserts that the <c>.editorconfig</c> enables a rule as a warning
    /// </summary>
    /// <param name="ruleId">Rule ID</param>
    private static void AssertEditorConfigReportsRuleAsWarning(string ruleId)
    {
        // Act
        var entries = LoadReihitsuEntries();

        // Assert
        Assert.AreEqual("warning", entries.GetValueOrDefault(ruleId), true, $"Severity of {ruleId} in .editorconfig");
    }

    /// <summary>
    /// Gets the IDs of every rule the analyzer assembly ships
    /// </summary>
    /// <returns>The shipped rule IDs</returns>
    private static HashSet<string> GetShippedRuleIds()
    {
        return AnalyzerCatalog.DiscoverAnalyzerTypes()
                              .Select(type => (DiagnosticAnalyzer)Activator.CreateInstance(type))
                              .SelectMany(analyzer => analyzer.SupportedDiagnostics)
                              .Select(descriptor => descriptor.Id)
                              .ToHashSet(StringComparer.Ordinal);
    }

    /// <summary>
    /// Loads the Reihitsu rule severities the root <c>.editorconfig</c> lists
    /// </summary>
    /// <returns>The severity of each listed rule, by rule ID</returns>
    private static Dictionary<string, string> LoadReihitsuEntries()
    {
        var content = File.ReadAllText(Path.Combine(RepositoryRoot.Find(), ".editorconfig"));

        return _severityEntry.Matches(content)
                             .Where(match => match.Groups["id"].Value.StartsWith("RH", StringComparison.Ordinal))
                             .ToDictionary(match => match.Groups["id"].Value,
                                           match => match.Groups["severity"].Value,
                                           StringComparer.Ordinal);
    }

    #endregion // Methods
}