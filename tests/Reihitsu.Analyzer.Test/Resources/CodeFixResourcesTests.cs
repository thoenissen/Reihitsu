using System;
using System.Collections;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Text.RegularExpressions;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes;
using Reihitsu.Analyzer.Test.SelfHosting.Utilities;

namespace Reihitsu.Analyzer.Test.Resources;

/// <summary>
/// Tests for <see cref="CodeFixResources"/>
/// </summary>
[TestClass]
public class CodeFixResourcesTests
{
    #region Tests

    /// <summary>
    /// Verifies that all non-public static string properties of the CodeFixResources type are not null or empty
    /// </summary>
    [TestMethod]
    public void AllPropertiesShouldNotBeNullOrEmpty()
    {
        var properties = typeof(CodeFixResources).GetProperties(BindingFlags.NonPublic | BindingFlags.Static);

        Assert.IsGreaterThan(0, properties.Length);

        foreach (var property in properties.Where(property => property.PropertyType == typeof(string)))
        {
            var value = property.GetValue(null) as string;

            Assert.IsFalse(string.IsNullOrEmpty(value), $"Property {property.Name} is null or empty.");
        }
    }

    /// <summary>
    /// Verifies that every code-fix title, as a resource entry and as a property, belongs to a rule with a shipped
    /// code-fix provider, so no title is left behind that no code fix can show
    /// </summary>
    [TestMethod]
    public void EveryCodeFixTitleBelongsToAShippedCodeFixProvider()
    {
        // Arrange
        var fixedDiagnosticIds = AnalyzerMetadataDiscovery.DiscoverCodeFixProviders()
                                                          .Select(codeFixProvider => codeFixProvider.DiagnosticId)
                                                          .ToHashSet(StringComparer.Ordinal);
        var resourceManager = new ResourceManager("Reihitsu.Analyzer.CodeFixes.CodeFixResources", typeof(CodeFixResources).Assembly);
        var resourceKeys = resourceManager.GetResourceSet(CultureInfo.InvariantCulture, true, true)
                                          .Cast<DictionaryEntry>()
                                          .Select(entry => (string)entry.Key);
        var propertyNames = typeof(CodeFixResources).GetProperties(BindingFlags.NonPublic | BindingFlags.Static)
                                                    .Where(property => property.PropertyType == typeof(string))
                                                    .Select(property => property.Name);

        // Act
        var orphans = resourceKeys.Union(propertyNames, StringComparer.Ordinal)
                                  .Select(name => (Name: name, Match: Regex.Match(name, "^(?<id>RH[0-9]+[A-Z]?)Title$", RegexOptions.CultureInvariant, Regex.InfiniteMatchTimeout)))
                                  .Where(entry => entry.Match.Success == false
                                                  || fixedDiagnosticIds.Contains(entry.Match.Groups["id"].Value) == false)
                                  .Select(entry => entry.Name)
                                  .Order(StringComparer.Ordinal)
                                  .ToList();

        // Assert
        Assert.IsGreaterThan(0, fixedDiagnosticIds.Count);
        Assert.IsEmpty(orphans, $"Code-fix resources no shipped code-fix provider reads: {string.Join(", ", orphans)}");
    }

    #endregion // Tests
}