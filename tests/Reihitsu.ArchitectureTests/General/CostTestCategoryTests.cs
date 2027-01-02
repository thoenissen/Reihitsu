using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.ArchitectureTests.Helpers;

namespace Reihitsu.ArchitectureTests.General;

/// <summary>
/// Guards the <c>Cost</c> test category, which the default test run leaves out and the cost workflow runs: in the test
/// projects that hold cost tests, a test is in the category exactly when it runs serially, and no other project of the
/// default run holds a test in the category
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
    /// The test assemblies that hold cost tests: the projects of the cost selection of <c>scripts/test.sh</c>
    /// </summary>
    private static readonly string[] _costAssemblies = [
                                                           "Reihitsu.Analyzer.Test",
                                                           "Reihitsu.Formatter.Test"
                                                       ];

    /// <summary>
    /// The test classes whose tests are in the cost category: the serial cost and scaling tests. The parallel precheck cost
    /// tests of the formatter stay in the default run
    /// </summary>
    private static readonly string[] _expectedCostClasses = [
                                                                "Reihitsu.Analyzer.Test.Base.ChainedMemberFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Base.CommentOnChangedLineCheckCostTests",
                                                                "Reihitsu.Analyzer.Test.Base.CommentPositionAnalyzerBaseCostTests",
                                                                "Reihitsu.Analyzer.Test.Base.ReportedTabCheckCostTests",
                                                                "Reihitsu.Analyzer.Test.Base.TargetAttributePlacementCodeFixProviderBaseCostTests",
                                                                "Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Clarity.RH3004UseLambdaSyntaxCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Clarity.RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Clarity.RH3201CommentsMustContainTextAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Clarity.RH3201CommentsMustContainTextCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Design.RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Design.RH2011TestsShouldNotUseTheSystemTemporaryDirectoryAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Design.RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Documentation.DocumentationElementRemovalRulesAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Documentation.DocumentationTextAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Documentation.MarkedPartDocumentationAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Documentation.RH8203InheritdocMustBeUsedWithInheritingClassBaseConstructorCostTests",
                                                                "Reihitsu.Analyzer.Test.Documentation.RH8205XmlDocumentationTagsMustBeLowerCaseAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Documentation.RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Documentation.RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Documentation.RH8309XmlDocumentationElementsMustFollowPrescribedOrderCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Documentation.RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Documentation.RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Documentation.RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.AttributeArgumentListLayoutCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.ConstraintClauseLayoutCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.EmbeddedStatementRuleCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.ParameterListLayoutCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5051UsingDirectivesShouldBeFollowedByABlankLineCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5101FirstArgumentShouldBeOnSameLineCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5104CommentsMustBeOnTheirOwnLineAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5104CommentsMustBeOnTheirOwnLineCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5118ClosingParenthesisMustBeOnLineOfLastArgumentCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5124OpeningParenthesisOfArgumentListMustNotStartLineCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5125CommaMustBeOnSameLineAsPreviousArgumentCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5204IndentationMustUseFourSpacesPerScopeLevelAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5404ElementMustNotBeOnSingleLineCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH5517FieldAttributesMustFollowPlacementRulesAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH6025CommentsMustNotTouchCodeCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RH7004UsingDeclarationsShouldNotBeUsedCodeFixCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.RegionDirectivePlacementCostTests",
                                                                "Reihitsu.Analyzer.Test.Formatting.WrappedListAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Shared.KeptDirectiveLineCostTests",
                                                                "Reihitsu.Analyzer.Test.Shared.RegionNameAnalysisCostTests",
                                                                "Reihitsu.Analyzer.Test.Shared.SpacingAnalysisCostTests",
                                                                "Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests"
                                                            ];

    #endregion // Fields

    #region Properties

    /// <summary>
    /// The test assemblies that hold cost tests, as test data
    /// </summary>
    public static IEnumerable<object[]> CostAssemblies => _costAssemblies.Select(assemblyName => new object[] { assemblyName });

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that every test that runs serially is in the cost category, so no serial test stays in the default run,
    /// where it would run alone after all the parallel tests
    /// </summary>
    /// <param name="assemblyName">Test assembly</param>
    [TestMethod]
    [DynamicData(nameof(CostAssemblies))]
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
    [DynamicData(nameof(CostAssemblies))]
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
        var methods = _costAssemblies.SelectMany(TestMethods)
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
    /// Verifies that the test assemblies this class treats as the cost projects are exactly the projects the cost
    /// selection of <c>scripts/test.sh</c> runs, so the guards above inspect every project the cost selection runs. The guard
    /// does not cover a project outside that selection, such as <c>Reihitsu.SelfHosting.Test</c>
    /// </summary>
    [TestMethod]
    public void CostAssembliesAreTheProjectsOfTheCostSelection()
    {
        // Arrange
        var script = File.ReadAllText(Path.Combine(RepositoryRoot.Find(), "scripts", "test.sh"));

        // Act
        var selected = AssemblyNames(BranchBody(script, "cost"));

        // Assert
        Assert.AreSequenceEqual(_costAssemblies,
                                selected,
                                SequenceOrder.InAnyOrder,
                                "The cost selection of scripts/test.sh and the cost assemblies of this guard differ.");
    }

    /// <summary>
    /// Verifies that no test of a default-run project outside the cost selection is in the cost category: the default
    /// run leaves the category out of every project, and the cost selection runs only its own projects, so such a test
    /// would run nowhere in CI
    /// </summary>
    [TestMethod]
    public void NoTestOutsideTheCostSelectionIsInTheCostCategory()
    {
        // Arrange
        var script = File.ReadAllText(Path.Combine(RepositoryRoot.Find(), "scripts", "test.sh"));
        var otherAssemblies = AssemblyNames(BranchBody(script, "all")).Except(_costAssemblies, StringComparer.Ordinal)
                                                                      .ToArray();

        Assert.IsNotEmpty(otherAssemblies, "The default run of scripts/test.sh selects no project outside the cost selection.");

        // Act
        var stranded = otherAssemblies.SelectMany(TestMethods)
                                      .Where(IsCostTest)
                                      .Select(Describe)
                                      .ToArray();

        // Assert
        Assert.IsEmpty(stranded,
                       $"Tests in the '{CostCategory}' category outside the projects of the cost selection, which no CI run executes: {string.Join(", ", stranded)}");
    }

    /// <summary>
    /// Returns every test method of the test classes of one assembly
    /// </summary>
    /// <param name="assemblyName">Test assembly</param>
    /// <returns>The test methods, each reflected from the test class it runs in</returns>
    private static MethodInfo[] TestMethods(string assemblyName)
    {
        var methods = LoadTestAssembly(assemblyName).GetTypes()
                                                    .Where(type => type.IsClass
                                                                   && type.IsAbstract == false
                                                                   && type.GetCustomAttribute<TestClassAttribute>(inherit: true) != null)
                                                    .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Instance))
                                                    .Where(method => method.GetCustomAttribute<TestMethodAttribute>(inherit: true) != null)
                                                    .ToArray();

        Assert.IsNotEmpty(methods, $"No test methods found in {assemblyName}.");

        return methods;
    }

    /// <summary>
    /// Loads a test assembly: by name when this project references it, and otherwise from the build output of its own
    /// project, in the configuration and target framework this assembly was built in. A test project this project does not
    /// reference, such as <c>Reihitsu.Playground.Test</c>, is only ordered before it in the build: the self-hosting scan cannot
    /// model a compile reference to a project that references the Playground
    /// </summary>
    /// <param name="assemblyName">Test assembly, named as its project under <c>tests/</c></param>
    /// <returns>The loaded assembly</returns>
    private static Assembly LoadTestAssembly(string assemblyName)
    {
        try
        {
            return Assembly.Load(assemblyName);
        }
        catch (FileNotFoundException)
        {
            // Not referenced by this project: loaded from its own build output below
        }

        var ownAssembly = typeof(CostTestCategoryTests).Assembly;
        var outputDirectory = Path.GetDirectoryName(ownAssembly.Location);
        var testsDirectory = Path.Combine(RepositoryRoot.Find(), "tests");
        var ownProjectDirectory = Path.Combine(testsDirectory, ownAssembly.GetName().Name);
        var relativeOutputDirectory = Path.GetRelativePath(ownProjectDirectory, outputDirectory);
        var assemblyPath = Path.Combine(testsDirectory, assemblyName, relativeOutputDirectory, assemblyName + ".dll");

        Assert.IsTrue(File.Exists(assemblyPath), $"The test assembly '{assemblyPath}' is not built; build the solution first.");

#pragma warning disable S3885 // Assembly.Load cannot load by path, and LoadFrom also finds the dependencies next to the assembly
        return Assembly.LoadFrom(assemblyPath);
#pragma warning restore S3885
    }

    /// <summary>
    /// Determines whether a test is in the cost category, through a category on its method, its class, or its assembly
    /// </summary>
    /// <param name="method">Test method</param>
    /// <returns><see langword="true"/> when the test is in the cost category</returns>
    private static bool IsCostTest(MethodInfo method)
    {
        return method.GetCustomAttributes<TestCategoryBaseAttribute>(inherit: true)
                     .Concat(method.ReflectedType.GetCustomAttributes<TestCategoryBaseAttribute>(inherit: true))
                     .Concat(method.ReflectedType.Assembly.GetCustomAttributes<TestCategoryBaseAttribute>())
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
    /// Extracts the body of one project selection of <c>scripts/test.sh</c>
    /// </summary>
    /// <param name="script">Script text</param>
    /// <param name="selection">Selection name</param>
    /// <returns>The branch body</returns>
    private static string BranchBody(string script, string selection)
    {
        var branch = Regex.Match(script, $@"(?ms)^\s*{Regex.Escape(selection)}\)\s*\r?\n(?<body>.*?)^\s*;;\s*$");

        Assert.IsTrue(branch.Success, $"Could not locate the '{selection}' selection of scripts/test.sh.");

        return branch.Groups["body"].Value;
    }

    /// <summary>
    /// Names the test assemblies of the test projects a selection body lists
    /// </summary>
    /// <param name="body">Selection body</param>
    /// <returns>The assembly names, in selection order</returns>
    private static string[] AssemblyNames(string body)
    {
        var names = Regex.Matches(body, @"[""']tests/[^/""']+/(?<name>[^/""']+)\.csproj[""']")
                         .Select(match => match.Groups["name"].Value)
                         .ToArray();

        Assert.IsNotEmpty(names, "The selection lists no test project.");

        return names;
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