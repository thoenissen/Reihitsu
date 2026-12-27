using System;
using System.Linq;

using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Base;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// Test methods for <see cref="TargetAttributeListShapeCodeFixProviderBase"/> that hold for every provider derived from it
/// </summary>
[TestClass]
public class TargetAttributeListShapeCodeFixProviderBaseTests
{
    #region Tests

    /// <summary>
    /// Verifies that the Fix All of every list-shape rule is offered for the document, the project, the solution, the
    /// containing member, and the containing type
    /// </summary>
    [TestMethod]
    public void EveryListShapeFixAllSupportsTheScopesFromTheContainingMemberToTheSolution()
    {
        FixAllScope[] expectedScopes = [
                                           FixAllScope.Document,
                                           FixAllScope.Project,
                                           FixAllScope.Solution,
                                           FixAllScope.ContainingMember,
                                           FixAllScope.ContainingType
                                       ];
        var providerTypes = typeof(TargetAttributeListShapeCodeFixProviderBase).Assembly
                                                                               .GetTypes()
                                                                               .Where(static type => type.IsAbstract == false
                                                                                                     && type.IsSubclassOf(typeof(TargetAttributeListShapeCodeFixProviderBase)))
                                                                               .ToArray();

        Assert.IsNotEmpty(providerTypes, "The code-fix assembly must hold list-shape providers.");

        foreach (var providerType in providerTypes)
        {
            var provider = (CodeFixProvider)Activator.CreateInstance(providerType);
            var fixAllProvider = provider?.GetFixAllProvider();

            Assert.IsNotNull(fixAllProvider, $"{providerType.Name} must support Fix All.");
            Assert.AreSequenceEqual(expectedScopes.Order(),
                                    fixAllProvider.GetSupportedFixAllScopes().Order(),
                                    $"The Fix All scopes of {providerType.Name} are {string.Join(", ", fixAllProvider.GetSupportedFixAllScopes())}.");
        }
    }

    #endregion // Tests
}