using System;
using System.Linq;
using System.Reflection;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.ArchitectureTests.General;

/// <summary>
/// Guards the <c>Cost</c> test category, which the default test run leaves out and the cost workflow runs: in the test
/// projects that hold cost tests, a test is in the category exactly when it runs serially
/// </summary>
[TestClass]
public sealed class CostTestCategoryTests
{
    #region Constants

    /// <summary>
    /// The test category of the cost tests
    /// </summary>
    private const string CostCategory = "Cost";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The test classes whose tests are in the cost category: the serial cost and scaling tests. The parallel precheck cost
    /// tests of the formatter stay in the default run
    /// </summary>
    private static readonly string[] _expectedCostClasses = [
                                                                "Reihitsu.Analyzer.Test.Base.ChainedMemberFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Base.TargetAttributePlacementCodeFixProviderBaseCostTests",
                                                                "Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Clarity.RH3004UseLambdaSyntaxCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.ParameterListLayoutCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5101FirstArgumentShouldBeOnSameLineCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5404ElementMustNotBeOnSingleLineCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH7004UsingDeclarationsShouldNotBeUsedCodeFixCostTests",
                                                                "Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests"
                                                            ];

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Verifies that every test that runs serially is in the cost category, so no serial test stays in the default run,
    /// where it would run alone after all the parallel tests
    /// </summary>
    /// <param name="assemblyName">Test assembly</param>
    [TestMethod]
    [DataRow("Reihitsu.Analyzer.Test")]
    [DataRow("Reihitsu.Formatter.Test")]
    public void EverySerialTestIsInTheCostCategory(string assemblyName)
    {
        // Act
        var missing = TestMethods(assemblyName).Where(method => RunsSerially(method) && IsCostTest(method) == false)
                                               .Select(Describe)
                                               .ToArray();

        // Assert
        Assert.IsEmpty(missing, $"Serial tests outside the '{CostCategory}' category: {string.Join(", ", missing)}");
    }

    /// <summary>
    /// Verifies that every test in the cost category runs serially, because its ratios and budgets are measured on an
    /// otherwise idle machine
    /// </summary>
    /// <param name="assemblyName">Test assembly</param>
    [TestMethod]
    [DataRow("Reihitsu.Analyzer.Test")]
    [DataRow("Reihitsu.Formatter.Test")]
    public void EveryCostTestRunsSerially(string assemblyName)
    {
        // Act
        var parallel = TestMethods(assemblyName).Where(method => IsCostTest(method) && RunsSerially(method) == false)
                                                .Select(Describe)
                                                .ToArray();

        // Assert
        Assert.IsEmpty(parallel, $"Tests in the '{CostCategory}' category that run in parallel: {string.Join(", ", parallel)}");
    }

    /// <summary>
    /// Verifies that the cost category holds every test of the serial cost classes and nothing else; the parallel precheck
    /// cost classes stay in the default run
    /// </summary>
    [TestMethod]
    public void CostCategoryHoldsExactlyTheSerialCostClasses()
    {
        // Arrange
        var methods = TestMethods("Reihitsu.Analyzer.Test").Concat(TestMethods("Reihitsu.Formatter.Test"))
                                                           .ToArray();

        // Act
        var costClasses = methods.Where(IsCostTest)
                                 .Select(method => method.ReflectedType.FullName)
                                 .Distinct()
                                 .ToArray();
        var partlyCost = methods.Where(method => _expectedCostClasses.Contains(method.ReflectedType.FullName) && IsCostTest(method) == false)
                                .Select(Describe)
                                .ToArray();

        // Assert
        Assert.AreSequenceEqual(_expectedCostClasses, costClasses, SequenceOrder.InAnyOrder, "The classes in the cost category changed.");
        Assert.IsEmpty(partlyCost, $"Tests of a cost class outside the '{CostCategory}' category: {string.Join(", ", partlyCost)}");
    }

    /// <summary>
    /// Returns every test method of the test classes of one assembly
    /// </summary>
    /// <param name="assemblyName">Test assembly</param>
    /// <returns>The test methods, each reflected from the test class it runs in</returns>
    private static MethodInfo[] TestMethods(string assemblyName)
    {
        var methods = Assembly.Load(assemblyName)
                              .GetTypes()
                              .Where(type => type.IsClass && type.IsAbstract == false && type.GetCustomAttribute<TestClassAttribute>(inherit: true) != null)
                              .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Instance))
                              .Where(method => method.GetCustomAttribute<TestMethodAttribute>(inherit: true) != null)
                              .ToArray();

        Assert.IsNotEmpty(methods, $"No test methods found in {assemblyName}.");

        return methods;
    }

    /// <summary>
    /// Determines whether a test is in the cost category, through a category on its method or on its class
    /// </summary>
    /// <param name="method">Test method</param>
    /// <returns><see langword="true"/> when the test is in the cost category</returns>
    private static bool IsCostTest(MethodInfo method)
    {
        return method.GetCustomAttributes<TestCategoryBaseAttribute>(inherit: true)
                     .Concat(method.ReflectedType.GetCustomAttributes<TestCategoryBaseAttribute>(inherit: true))
                     .SelectMany(attribute => attribute.TestCategories)
                     .Contains(CostCategory, StringComparer.Ordinal);
    }

    /// <summary>
    /// Determines whether a test runs serially, through <see cref="DoNotParallelizeAttribute"/> on its method or its class
    /// </summary>
    /// <param name="method">Test method</param>
    /// <returns><see langword="true"/> when the test runs serially</returns>
    private static bool RunsSerially(MethodInfo method)
    {
        return method.GetCustomAttribute<DoNotParallelizeAttribute>(inherit: true) != null
               || method.ReflectedType.GetCustomAttribute<DoNotParallelizeAttribute>(inherit: true) != null;
    }

    /// <summary>
    /// Names a test method by its class and method
    /// </summary>
    /// <param name="method">Test method</param>
    /// <returns>The full class name and the method name</returns>
    private static string Describe(MethodInfo method)
    {
        return $"{method.ReflectedType.FullName}.{method.Name}";
    }

    #endregion // Methods
}