using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7310EmptyRegionsShouldBeRemovedAnalyzer"/> and <see cref="RH7310EmptyRegionsShouldBeRemovedCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH7310EmptyRegionsShouldBeRemovedAnalyzerTests : BatchCodeFixTestsBase<RH7310EmptyRegionsShouldBeRemovedAnalyzer, RH7310EmptyRegionsShouldBeRemovedCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// Input of the SHARED-FIX-007 example of regions removed between two members: the removal of <c>Fields</c> leaves
    /// one blank line, the removal of <c>Methods</c> leaves two
    /// </summary>
    private const string RegionsBetweenMembersTestCode = """
                                                         class C
                                                         {
                                                             const int A = 1;

                                                             {|RH7310:#region Fields|}
                                                             #endregion // Fields
                                                             static int s_b;

                                                             {|RH7310:#region Methods|}

                                                             #endregion // Methods

                                                             int _c;
                                                         }
                                                         """;

    /// <summary>
    /// Result of the SHARED-FIX-007 example of regions removed between two members
    /// </summary>
    private const string RegionsBetweenMembersFixedCode = """
                                                          class C
                                                          {
                                                              const int A = 1;

                                                              static int s_b;

                                                              int _c;
                                                          }
                                                          """;

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies that a region containing only blank lines is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-001")]
    [Requirement("RH7310-003")]
    public async Task VerifyEmptyRegionIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    {|#0:#region Methods|}

                                    #endregion // Methods
                                }
                                """;

        await Verify(testData, Diagnostics(RH7310EmptyRegionsShouldBeRemovedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a region containing only a single-line comment is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-002")]
    public async Task VerifyRegionContainingOnlyCommentIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Properties

                                    // TODO: add properties later

                                    #endregion // Properties
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region whose body is only rationale comments is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-002")]
    public async Task VerifyRegionContainingRationaleCommentsIsNotReported()
    {
        const string testData = """
                                public class C
                                {
                                    #region Notes

                                    // rationale for the design below
                                    // (kept for the next maintainer)

                                    #endregion // Notes

                                    public void M()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region containing only a multi-line comment is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-002")]
    public async Task VerifyRegionContainingMultiLineCommentIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Notes

                                    /* rationale for the design below */

                                    #endregion // Notes
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that two adjacent empty regions are both reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-001")]
    public async Task VerifyMultipleEmptyRegionsAreReported()
    {
        const string testData = """
                                public class Widget
                                {
                                    {|#0:#region Methods|}

                                    #endregion // Methods

                                    {|#1:#region Properties|}

                                    #endregion // Properties
                                }
                                """;

        await Verify(testData, Diagnostics(RH7310EmptyRegionsShouldBeRemovedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that only the innermost region is reported when an empty region nests another empty region
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-002")]
    public async Task VerifyNestedEmptyRegionReportsInnermostOnly()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Outer

                                    {|#0:#region Inner|}

                                    #endregion // Inner

                                    #endregion // Outer
                                }
                                """;

        await Verify(testData, Diagnostics(RH7310EmptyRegionsShouldBeRemovedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a region containing a field declaration is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-002")]
    public async Task VerifyRegionContainingFieldIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Fields

                                    private int _value;

                                    #endregion // Fields
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region containing a method declaration is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-002")]
    public async Task VerifyRegionContainingMethodIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Methods

                                    public void Run()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region containing a nested type declaration is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-002")]
    public async Task VerifyRegionContainingNestedTypeIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Types

                                    private class Nested
                                    {
                                    }

                                    #endregion // Types
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region wrapping a non-empty nested region is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-002")]
    public async Task VerifyRegionWrappingNonEmptyNestedRegionIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Outer

                                    #region Inner

                                    private int _value;

                                    #endregion // Inner

                                    #endregion // Outer
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region wrapping only conditionally-excluded code is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-002")]
    public async Task VerifyRegionWrappingDisabledCodeIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Methods
                                #if false
                                    public void Run()
                                    {
                                    }
                                #endif
                                    #endregion // Methods
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region wrapping only a non-region directive is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-002")]
    public async Task VerifyRegionWrappingDirectiveIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Nullable
                                #nullable enable
                                    #endregion // Nullable
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an empty region inside a method body is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-002")]
    public async Task VerifyEmptyRegionInsideMethodBodyIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private void Run()
                                    {
                                        #region Body

                                        #endregion // Body
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an empty region is removed by the code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyEmptyRegionIsRemoved()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    {|#0:#region Methods|}

                                    #endregion // Methods
                                }
                                """;

        const string resultData = """
                                  internal class TestClass
                                  {
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH7310EmptyRegionsShouldBeRemovedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment-bearing region and its comments are preserved when an adjacent empty region is removed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyCommentBearingRegionIsPreservedWhenRemovingEmptyRegion()
    {
        const string testData = """
                                public class Widget
                                {
                                    {|#0:#region Methods|}

                                    #endregion // Methods

                                    #region Properties

                                    // TODO: add properties later

                                    #endregion // Properties
                                }
                                """;

        const string resultData = """
                                  public class Widget
                                  {
                                      #region Properties

                                      // TODO: add properties later

                                      #endregion // Properties
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH7310EmptyRegionsShouldBeRemovedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that only the empty region is removed while populated regions are preserved
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyPopulatedRegionsArePreservedWhenRemovingEmptyRegion()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Fields

                                    private int _value;

                                    #endregion // Fields

                                    {|#0:#region Methods|}

                                    #endregion // Methods

                                    #region Properties

                                    public int Value => _value;

                                    #endregion // Properties
                                }
                                """;

        const string resultData = """
                                  internal class TestClass
                                  {
                                      #region Fields

                                      private int _value;

                                      #endregion // Fields

                                      #region Properties

                                      public int Value => _value;

                                      #endregion // Properties
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH7310EmptyRegionsShouldBeRemovedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that nested empty regions collapse into an empty type after repeated application
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNestedEmptyRegionsAreRemoved()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Outer

                                    {|#0:#region Inner|}

                                    #endregion // Inner

                                    #endregion // Outer
                                }
                                """;

        const string resultData = """
                                  internal class TestClass
                                  {
                                  }
                                  """;

        // The outer region is reported only once the inner one is gone, so it is not among the diagnostics of the starting
        // code that one Fix All application corrects (SHARED-FIX-002); the second pass corrects the diagnostic the first
        // one produces
        await Verify(testData,
                     resultData,
                     onConfigure: config =>
                                  {
                                      config.NumberOfIncrementalIterations = 2;
                                      config.NumberOfFixAllIterations = 2;
                                  },
                     Diagnostics(RH7310EmptyRegionsShouldBeRemovedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that one Fix All application over two empty regions at the end of the file leaves the last code as the end of the
    /// file, as the single fixes do, whether or not a line break follows the last <c>#endregion</c>
    /// </summary>
    /// <param name="between">Lines between the two regions</param>
    /// <param name="end">Text behind the last <c>#endregion</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("", "", DisplayName = "Directly below each other")]
    [DataRow("\n", "", DisplayName = "Blank line between the regions")]
    [DataRow("", "\n", DisplayName = "Directly below each other, with a line break at the end")]
    [DataRow("\n", "\n", DisplayName = "Blank line between the regions, with a line break at the end")]
    [Requirement("RH7310-004")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixAllRemovesTwoEmptyRegionsAtTheEndOfTheFileInOneApplication(string between, string end)
    {
        var testData = $"class C\n{{\n}}\n\n{{|RH7310:#region First|}}\n#endregion\n{between}{{|RH7310:#region Second|}}\n#endregion{end}";
        const string fixedData = "class C\n{\n}";

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(testData, endOfLine),
                         ConvertEndOfLine(fixedData, endOfLine),
                         static test => test.NumberOfFixAllIterations = 1);
        }
    }

    /// <summary>
    /// Verifies that one Fix All application over two empty regions next to each other inside a type leaves the blank lines the single
    /// fixes leave in document order: none at the start and the end of the body, and a single one between two members
    /// </summary>
    /// <param name="body">Lines of the type body, in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and its <c>#endregion</c></param>
    /// <param name="fixedBody">Lines of the type body after the removal</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    int _a;\n\n    [R]\n    [E]\n\n    [R]\n    [E]\n", "    int _a;\n", DisplayName = "End of the body, blank line between the regions")]
    [DataRow("    int _a;\n\n    [R]\n    [E]\n    [R]\n    [E]\n", "    int _a;\n", DisplayName = "End of the body, directly below each other")]
    [DataRow("    int _a;\n\n    [R]\n    [E]\n\n    [R]\n    [E]\n\n", "    int _a;\n", DisplayName = "End of the body, blank line in front of the closing brace")]
    [DataRow("    [R]\n    [E]\n    [R]\n    [E]\n\n    int _a;\n", "    int _a;\n", DisplayName = "Start of the body, directly below each other")]
    [DataRow("    [R]\n    [E]\n\n    [R]\n    [E]\n\n    int _a;\n", "    int _a;\n", DisplayName = "Start of the body, blank line between the regions")]
    [DataRow("    int _a;\n\n    [R]\n    [E]\n    [R]\n    [E]\n\n    int _b;\n", "    int _a;\n\n    int _b;\n", DisplayName = "Between two members, directly below each other")]
    [DataRow("    int _a;\n\n    [R]\n    [E]\n\n    [R]\n    [E]\n\n    int _b;\n", "    int _a;\n\n    int _b;\n", DisplayName = "Between two members, blank line between the regions")]
    [DataRow("    int _a;\n    [R]\n    [E]\n\n    [R]\n    [E]\n    int _b;\n", "    int _a;\n\n    int _b;\n", DisplayName = "Between two members, blank line only between the regions")]
    [Requirement("RH7310-004")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixAllRemovesTwoEmptyRegionsInsideATypeInOneApplication(string body, string fixedBody)
    {
        var testData = $"class C\n{{\n{body}}}".Replace("[R]", "{|RH7310:#region R|}").Replace("[E]", "#endregion");
        var fixedData = $"class C\n{{\n{fixedBody}}}";

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(testData, endOfLine),
                         ConvertEndOfLine(fixedData, endOfLine),
                         static test => test.NumberOfFixAllIterations = 1);
        }
    }

    /// <summary>
    /// Verifies that regions holding only whitespace and line breaks are reported on their region directive, also at the top level of a file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-001")]
    [Requirement("RH7310-003")]
    [Requirement("SHARED-TYPEREGION-005")]
    public async Task RegionsWithNothingInsideAreReported()
    {
        const string testData = """
                                {|RH7310:#region Types|}

                                #endregion

                                class C
                                {
                                    int _a;

                                    {|RH7310:#region Methods|}

                                    #endregion // Methods

                                    {|RH7310:#region Events|}
                                    #endregion

                                    int _b;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that regions holding a comment, a nested region, a directive, or excluded code, and a region inside an element, are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-002")]
    [Requirement("SHARED-TYPEREGION-005")]
    public async Task RegionsWithContentOrInsideAnElementAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                    #region Properties

                                    // Added later

                                    #endregion // Properties

                                    #region Outer

                                    {|RH7310:#region Inner|}

                                    #endregion // Inner

                                    #endregion // Outer

                                    #region Fields

                                #pragma warning disable CS0169

                                    #endregion // Fields

                                    #region Legacy

                                #if false
                                    void Old()
                                    {
                                    }
                                #endif

                                    #endregion // Legacy

                                    void M()
                                    {
                                        #region Body
                                        #endregion
                                    }

                                    void N(
                                        #region Parameters
                                        #endregion
                                        int a)
                                    {
                                    }
                                }

                                class D
                                #region Header
                                #endregion
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the code fix removes an empty region between two sibling members and the blank lines after it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-004")]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixRemovesTheRegionAndTheBlankLinesAfterIt()
    {
        const string testData = """
                                class C
                                {
                                    const int A = 1;

                                    {|RH7310:#region Methods|}

                                    #endregion // Methods

                                    int _b;
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     const int A = 1;

                                     int _b;
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifying that, where the removal joins the blank line in front of <c>#region</c> with the blank lines behind it,
    /// the blank line in front stays as written and those behind go; the blank lines hold different whitespace, so the
    /// result shows which one stayed
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixKeepsTheBlankLineInFrontOfTheRemovedRegionWhereTheRemovalJoinsBlankLines(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _a;
                                ··
                                    {|RH7310:#region Methods|}
                                ········
                                    #endregion // Methods
                                ······
                                    int _b;
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     int _a;
                                 ··
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData.Replace("·", " "), fixedData.Replace("·", " "), endOfLine);
    }

    /// <summary>
    /// Verifies that the code fix removes the region and the blank lines after it with their carriage-return line-feed line breaks and leaves every other line unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-004")]
    [Requirement("SHARED-FIX-008")]
    public async Task CodeFixRemovesTheRegionWithCarriageReturnLineFeed()
    {
        const string testData = """
                                class C
                                {
                                    const int A = 1;

                                    #region Methods

                                    #endregion // Methods

                                    int _b;
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     const int A = 1;

                                     int _b;
                                 }
                                 """;

        var actual = await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testData));

        Assert.AreEqual(NormalizeToCarriageReturnLineFeed(fixedData), actual);
    }

    /// <summary>
    /// Verifies that removing a region between two members keeps the single blank line the removal leaves, removes one
    /// of the two blank lines another removal leaves, and leaves code that formatting does not change
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixKeepsASingleBlankLineAndRemovesADoubledOneBetweenMembers()
    {
        await Verify(RegionsBetweenMembersTestCode, RegionsBetweenMembersFixedCode);

        AssertFormattingChangesNothing(RegionsBetweenMembersFixedCode);
    }

    /// <summary>
    /// Verifies that removing a region between two members keeps the single blank line the removal leaves and removes
    /// one of the two blank lines another removal leaves, with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixKeepsASingleBlankLineAndRemovesADoubledOneBetweenMembersWithCarriageReturnLineFeed()
    {
        await Verify(NormalizeToCarriageReturnLineFeed(RegionsBetweenMembersTestCode),
                     NormalizeToCarriageReturnLineFeed(RegionsBetweenMembersFixedCode));

        AssertFormattingChangesNothing(NormalizeToCarriageReturnLineFeed(RegionsBetweenMembersFixedCode));
    }

    /// <summary>
    /// Verifying the specification example: removing a region at the start and one at the end of a type body removes the
    /// blank lines the removals leave there
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixRemovesTheBlankLinesTheRemovalLeavesAtTheStartAndTheEndOfABody(string endOfLine)
    {
        const string testData = """
                                class C
                                {

                                    {|RH7310:#region Fields|}
                                    #endregion // Fields
                                    int _a;

                                    {|RH7310:#region Methods|}

                                    #endregion // Methods
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     int _a;
                                 }
                                 """;

        await Verify(testData.Replace("\r\n", "\n").Replace("\n", endOfLine), fixedData.Replace("\r\n", "\n").Replace("\n", endOfLine));
    }

    /// <summary>
    /// Verifying the reported example: removing the last region of a type body removes the blank line the removal leaves in
    /// front of the closing brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixRemovesTheBlankLineTheRemovalLeavesInFrontOfTheClosingBrace()
    {
        const string testData = """
                                class C
                                {
                                    int _a;

                                    {|RH7310:#region Methods|}

                                    #endregion // Methods
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     int _a;
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that an empty region in front of the closing brace of a class with a primary constructor is reported
    /// once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-001")]
    [Requirement("RH7310-003")]
    public async Task VerifyEmptyRegionInFrontOfClosingBraceOfClassWithPrimaryConstructorIsReportedOnce()
    {
        const string testData = """
                                public class Service(int value)
                                {
                                    #region Properties
                                    public int Value => value;
                                    #endregion // Properties

                                    {|#0:#region Empty|}
                                    #endregion // Empty
                                }
                                """;

        await Verify(testData, Diagnostics(RH7310EmptyRegionsShouldBeRemovedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an empty region in front of a positional record is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-001")]
    [Requirement("RH7310-003")]
    public async Task VerifyEmptyRegionInFrontOfPositionalRecordIsReportedOnce()
    {
        const string testData = """
                                {|#0:#region Empty|}
                                #endregion // Empty
                                public record R(int A);
                                """;

        await Verify(testData, Diagnostics(RH7310EmptyRegionsShouldBeRemovedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: a comment directly above the <c>#region</c> would stand directly above the member
    /// below the <c>#endregion</c> after the removal, so no fix is offered and the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task NoFixIsOfferedForACommentAboveTheRegionWhenCodeFollowsTheEndRegionDirectly(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _a;

                                  // The methods follow
                                  {|RH7310:#region Methods|}
                                  #endregion
                                  int _b;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a closing brace directly below the <c>#endregion</c> is no code a comment directly
    /// above the <c>#region</c> could describe, so the fix is offered and the comment stays directly above the closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixIsOfferedForACommentAboveTheRegionWhenTheClosingBraceFollowsTheEndRegionDirectly(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _a;

                                  // The methods follow
                                  {|RH7310:#region Methods|}
                                  #endregion
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       int _a;

                                       // The methods follow
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine), ConvertEndOfLine(fixedSource, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a closing brace behind a blank line below the <c>#endregion</c> keeps the fix, the
    /// removal also removes that blank line, and the output equals the one for a closing brace directly below the
    /// <c>#endregion</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixIsOfferedForACommentAboveTheRegionWhenABlankLineAndTheClosingBraceFollowTheEndRegion(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _a;

                                  // The methods follow
                                  {|RH7310:#region Methods|}
                                  #endregion

                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       int _a;

                                       // The methods follow
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine), ConvertEndOfLine(fixedSource, endOfLine));
    }

    /// <summary>
    /// Verifies that the closing brace of a namespace directly below the <c>#endregion</c> keeps the fix for a comment directly
    /// above the <c>#region</c>, as the closing brace of a type does
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-005")]
    public async Task FixIsOfferedForACommentAboveTheRegionWhenTheClosingBraceOfANamespaceFollowsTheEndRegionDirectly()
    {
        const string source = """
                              namespace N
                              {
                                  class C
                                  {
                                  }

                                  // The types follow
                                  {|RH7310:#region Types|}
                                  #endregion
                              }
                              """;

        const string fixedSource = """
                                   namespace N
                                   {
                                       class C
                                       {
                                       }

                                       // The types follow
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the closing brace of a namespace behind two blank lines below the <c>#endregion</c> keeps the fix for a
    /// comment directly above the <c>#region</c>, and the removal also removes both blank lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-005")]
    public async Task FixIsOfferedForACommentAboveTheRegionWhenTwoBlankLinesAndTheClosingBraceOfANamespaceFollowTheEndRegion()
    {
        const string source = """
                              namespace N
                              {
                                  class C
                                  {
                                  }

                                  // The types follow
                                  {|RH7310:#region Types|}
                                  #endregion


                              }
                              """;

        const string fixedSource = """
                                   namespace N
                                   {
                                       class C
                                       {
                                       }

                                       // The types follow
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a comment line directly below the <c>#endregion</c>, in front of the closing brace, withholds the fix for a
    /// comment directly above the <c>#region</c>, since that line holds more than whitespace and does not start with a closing
    /// brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-005")]
    public async Task NoFixIsOfferedForACommentAboveTheRegionWhenACommentLineFollowsTheEndRegionInFrontOfTheClosingBrace()
    {
        const string source = """
                              class C
                              {
                                  int _a;

                                  // The methods follow
                                  {|RH7310:#region Methods|}
                                  #endregion
                                  // The end of the type
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that Fix All removes a region whose comment above it ends up directly above the closing brace, and leaves a
    /// region with a comment directly above it and code directly below it as written and reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-005")]
    public async Task FixAllRemovesTheRegionWhoseCommentEndsUpAboveTheClosingBraceBesideAWithheldRegion()
    {
        const string source = """
                              class C
                              {
                                  // The fields follow
                                  {|RH7310:#region Fields|}
                                  #endregion
                                  int _a;

                                  // The methods follow
                                  {|RH7310:#region Methods|}
                                  #endregion
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       // The fields follow
                                       {|RH7310:#region Fields|}
                                       #endregion
                                       int _a;

                                       // The methods follow
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies the specification example: with a blank line directly below the <c>#endregion</c>, a comment directly above
    /// the <c>#region</c> keeps the fix, and the blank line stays between the comment and the member below it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixIsOfferedForACommentAboveTheRegionWhenABlankLineFollowsTheEndRegion(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _a;

                                  // The methods follow
                                  {|RH7310:#region Methods|}
                                  #endregion

                                  int _b;
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       int _a;

                                       // The methods follow

                                       int _b;
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine), ConvertEndOfLine(fixedSource, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment behind code at the end of the line above the <c>#region</c> keeps the fix, since it stands with
    /// that code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-005")]
    public async Task FixIsOfferedForACommentBehindCodeOnTheLineAboveTheRegion()
    {
        const string source = """
                              class C
                              {
                                  int _a; // the first field
                                  {|RH7310:#region Methods|}
                                  #endregion
                                  int _b;
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       int _a; // the first field
                                       int _b;
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a comment with a blank line between it and the <c>#region</c> keeps the fix, since it stood with no code
    /// before the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-005")]
    public async Task FixIsOfferedForACommentSeparatedFromTheRegionByABlankLine()
    {
        const string source = """
                              class C
                              {
                                  int _a;

                                  // The methods follow

                                  {|RH7310:#region Methods|}
                                  #endregion
                                  int _b;
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       int _a;

                                       // The methods follow

                                       int _b;
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that Fix All leaves a region with a comment directly above it and code directly below it as written and
    /// reported, and removes the empty region beside it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-005")]
    public async Task FixAllRemovesTheRegionBesideARegionWithACommentDirectlyAboveIt()
    {
        const string source = """
                              class C
                              {
                                  int _a;

                                  // The methods follow
                                  {|RH7310:#region Methods|}
                                  #endregion
                                  int _b;

                                  {|RH7310:#region Properties|}
                                  #endregion

                                  int _c;
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       int _a;

                                       // The methods follow
                                       {|RH7310:#region Methods|}
                                       #endregion
                                       int _b;

                                       int _c;
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies that a delimited comment that starts the line directly above the <c>#region</c> withholds the fix as a
    /// single-line comment does, when code follows the <c>#endregion</c> directly
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-005")]
    public async Task NoFixIsOfferedForADelimitedCommentAboveTheRegionWhenCodeFollowsTheEndRegionDirectly()
    {
        const string source = """
                              class C
                              {
                                  int _a;

                                  /* The methods follow */
                                  {|RH7310:#region Methods|}
                                  #endregion
                                  int _b;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a comment over several lines and a line that holds two comments withhold the fix like one comment on one
    /// line, when code follows the <c>#endregion</c> directly
    /// </summary>
    /// <param name="comment">Text directly above the <c>#region</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/* a\n       b */", DisplayName = "Delimited comment over two lines")]
    [DataRow("/** a\n        b */", DisplayName = "Delimited documentation comment over two lines")]
    [DataRow("/* a */ // b", DisplayName = "Two comments on the line above")]
    [DataRow("/* a\n       b */ // c", DisplayName = "Comment behind the end of a comment over two lines")]
    [Requirement("RH7310-005")]
    public async Task NoFixIsOfferedForEveryCommentFormThatStandsDirectlyAboveTheRegion(string comment)
    {
        var source = $"class C\n{{\n    int _a;\n\n    {comment}\n    {{|RH7310:#region Methods|}}\n    #endregion\n    int _b;\n}}";

        await VerifyNoCodeFixIsOffered(source);
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\r\n"));
    }

    /// <summary>
    /// Verifies that the fix is offered, and keeps the comments, when the first comment above the <c>#region</c> starts behind code
    /// </summary>
    /// <param name="comment">Text behind the code above the <c>#region</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/* a\n               b */", DisplayName = "Comment over two lines")]
    [DataRow("/* a */ // b", DisplayName = "Two comments")]
    [DataRow("/* a\n               b */ // c", DisplayName = "Two comments, the first one over two lines")]
    [DataRow("/** a */", DisplayName = "Documentation comment")]
    [Requirement("RH7310-005")]
    public async Task FixIsOfferedForEveryCommentFormThatStartsBehindCodeAboveTheRegion(string comment)
    {
        var source = $"class C\n{{\n    int _a; {comment}\n    {{|RH7310:#region Methods|}}\n    #endregion\n    int _b;\n}}";
        var fixedSource = $"class C\n{{\n    int _a; {comment}\n    int _b;\n}}";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\n");
        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\r\n");
    }

    /// <summary>
    /// Verifies that an empty region among the members of an extension block is reported and that the code fix removes
    /// it with the blank line after it
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-001")]
    [Requirement("SHARED-TYPEREGION-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task EmptyRegionInAnExtensionBlockIsReportedAndRemoved(string endOfLine)
    {
        const string testData = """
                                public static class E
                                {
                                    extension(int value)
                                    {
                                        public int Twice() => value * 2;

                                        {|RH7310:#region Empty|}

                                        #endregion

                                        public int Thrice() => value * 3;
                                    }
                                }
                                """;
        const string fixedData = """
                                 public static class E
                                 {
                                     extension(int value)
                                     {
                                         public int Twice() => value * 2;

                                         public int Thrice() => value * 3;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifying that removing an empty region below an opening brace also removes the blank line this leaves directly below the
    /// brace when a comment behind the brace spans lines
    /// </summary>
    /// <param name="comment">Text behind the opening brace</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/* a\n     b */")]
    [DataRow("/* a\n\n     b */")]
    [DataRow("/* a\n     b */ // c")]
    [DataRow("/* a\n     b */ /** c */")]
    [DataRow("/** a\n     b */")]
    [DataRow("/** a\n     b */ // c")]
    [DataRow("/** a */ /* b\n     c */")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("SHARED-BLANK-010")]
    public async Task CodeFixRemovesTheBlankLineLeftBelowABraceWithACommentThatSpansLines(string comment)
    {
        var testData = $$"""
                         class C
                         { {{comment}}

                             {|RH7310:#region R|}

                             #endregion // R

                             int _x;
                         }
                         """;
        var fixedData = $$"""
                          class C
                          { {{comment}}
                              int _x;
                          }
                          """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\n");
        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\r\n");
    }

    /// <summary>
    /// Verifying that removing an empty region keeps the blank line below a comment on a line of its own that stands between the
    /// opening brace and the region
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    [Requirement("SHARED-BLANK-010")]
    public async Task CodeFixKeepsTheBlankLineBelowACommentOnItsOwnLineBelowTheBrace()
    {
        const string testData = """
                                class C
                                { // note
                                    // own line

                                    {|RH7310:#region R|}

                                    #endregion // R

                                    int _x;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 { // note
                                     // own line

                                     int _x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\n");
        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\r\n");
    }

    /// <summary>
    /// Verifying that removing an empty region below an opening brace keeps the blank line in front of the region where the comments
    /// behind the brace make it necessary and a directive or a comment follows the region
    /// </summary>
    /// <param name="comment">Text behind the opening brace</param>
    /// <param name="content">Line behind the region</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/** a */ /* b */ /// c", "#pragma warning disable CS0169")]
    [DataRow("/** a\n     b */ /* c */ /// d", "#pragma warning disable CS0169")]
    [DataRow("/** a */ /* b\n     c */ /// d", "#pragma warning disable CS0169")]
    [DataRow("/** a */ /* b */ /// c", "    // d")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("SHARED-BLANK-011")]
    public async Task CodeFixKeepsTheBlankLineThatTheLineBehindTheRegionNeeds(string comment, string content)
    {
        var testData = $$"""
                         class C
                         { {{comment}}

                             {|RH7310:#region R|}

                             #endregion // R

                         {{content}}
                             int _x;
                         }
                         """;
        var fixedData = $$"""
                          class C
                          { {{comment}}

                          {{content}}
                              int _x;
                          }
                          """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\n");
        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\r\n");
    }

    /// <summary>
    /// Verifying that removing an empty region below an opening brace leaves no blank line where, without the removed directive
    /// lines, code follows, whatever comments stand behind the brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    [Requirement("SHARED-BLANK-011")]
    public async Task CodeFixRemovesTheBlankLineInFrontOfCodeBelowADocumentationCommentBehindAnOrdinaryComment()
    {
        const string testData = """
                                class C
                                { /** a */ /* b */ /// c

                                    {|RH7310:#region R|}

                                    #endregion // R

                                    int _x;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 { /** a */ /* b */ /// c
                                     int _x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\n");
        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\r\n");
    }

    /// <summary>
    /// Verifies the specification example: an empty region in front of the first top-level statement lies between declarations, so
    /// it is reported and removed with the blank lines behind it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7310-001")]
    [Requirement("RH7310-004")]
    [Requirement("SHARED-TYPEREGION-008")]
    public async Task EmptyRegionInFrontOfTheFirstTopLevelStatementIsReportedAndRemoved(string endOfLine)
    {
        const string testData = """
                                using System;

                                {|RH7310:#region Setup|}
                                #endregion

                                Console.WriteLine(1);
                                """;

        const string fixedData = """
                                 using System;

                                 Console.WriteLine(1);
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies that an empty region between two top-level statements is inside an element and not reported, while one behind the
    /// last statement is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7310-002")]
    [Requirement("SHARED-TYPEREGION-008")]
    public async Task EmptyRegionBetweenTopLevelStatementsIsNotReported()
    {
        const string testData = """
                                System.Console.WriteLine(1);

                                #region Setup
                                #endregion

                                System.Console.WriteLine(2);

                                {|RH7310:#region Types|}
                                #endregion

                                class D
                                {
                                }
                                """;

        await Verify(testData, static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies the specification example: an empty region on the last lines of a file is removed with the line breaks in front of
    /// it, whether or not a line break follows the <c>#endregion</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("RH7310-004")]
    public async Task CodeFixLeavesNoLineBreakAtTheEndOfTheFile(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                }

                                {|RH7310:#region Types|}

                                #endregion
                                """;

        const string fixedData = """
                                 class C
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
        await VerifyCodeFixWithEndOfLine($"{testData}\n", fixedData, endOfLine);
        await VerifyCodeFixWithEndOfLine($"{testData}\n\n", fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: an empty region on the first lines of a file is removed with the blank line below it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("RH7310-004")]
    public async Task CodeFixLeavesNoBlankLineAtTheStartOfTheFile(string endOfLine)
    {
        const string testData = """
                                {|RH7310:#region Types|}

                                #endregion

                                class C
                                {
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that, where a directive of any kind or a comment ends the file after the removal, the file ends with that line,
    /// without its line break, whether or not a blank line stands in front of the region or a line break behind it
    /// </summary>
    /// <param name="keptText">Text of the file after the removal</param>
    /// <param name="lineBreaks">Line breaks between that text and the region</param>
    /// <param name="end">Text behind the <c>#endregion</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C\n{\n}\n\n#pragma warning restore CS1591 // end", "\n\n", "", DisplayName = "Pragma with a comment")]
    [DataRow("class C\n{\n}\n\n#pragma warning restore CS1591 // end", "\n\n", "\n", DisplayName = "Pragma with a comment, line break behind the region")]
    [DataRow("class C\n{\n}\n#if A\n#endif", "\n\n", "", DisplayName = "End of an empty conditional block")]
    [DataRow("class C\n{\n}\n#if A\nint x;\n#endif", "\n", "", DisplayName = "End of disabled text, no blank line")]
    [DataRow("class C\n{\n}\n#if A\nint x;\n#endif", "\n", "\n", DisplayName = "End of disabled text, no blank line, line break behind the region")]
    [DataRow("#region Types\nclass C\n{\n}\n#endregion // Types", "\n\n", "", DisplayName = "End of another region")]
    [DataRow("#nullable enable", "\n\n", "", DisplayName = "File without code")]
    [DataRow("class C\n{\n}\n// The end", "\n\n", "", DisplayName = "Comment")]
    [Requirement("RH7310-004")]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixLeavesNoLineBreakBehindADirectiveOrCommentThatEndsTheFile(string keptText, string lineBreaks, string end)
    {
        var testData = $"{keptText}{lineBreaks}{{|RH7310:#region Empty|}}\n\n#endregion{end}";

        await VerifyCodeFixWithEndOfLine(testData, keptText, "\n");
        await VerifyCodeFixWithEndOfLine(testData, keptText, "\r\n");
    }

    /// <summary>
    /// Verifies that the end of the file stays as written where the removed region stands in front of the directive that ends it
    /// </summary>
    /// <param name="end">Text behind the last directive</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "With a line break")]
    [DataRow("", DisplayName = "Without a line break")]
    [Requirement("RH7310-004")]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixKeepsTheEndOfTheFileBehindADirectiveThatFollowsTheRegion(string end)
    {
        var testData = $"class C\n{{\n}}\n\n{{|RH7310:#region Empty|}}\n\n#endregion\n\n#pragma warning restore CS1591{end}";
        var fixedData = $"class C\n{{\n}}\n\n#pragma warning restore CS1591{end}";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\n");
        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\r\n");
    }

    /// <summary>
    /// Verifies that one Fix All application over two empty regions behind the directive that then ends the file leaves no line
    /// break behind it, as the single fixes do
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7310-004")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixAllLeavesNoLineBreakBehindADirectiveThatEndsTheFile(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                }

                                #pragma warning restore CS1591

                                {|RH7310:#region First|}
                                #endregion

                                {|RH7310:#region Second|}
                                #endregion
                                """;

        const string fixedData = """
                                 class C
                                 {
                                 }

                                 #pragma warning restore CS1591
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     static test => test.NumberOfFixAllIterations = 1);
    }

    /// <summary>
    /// Verifies that a tab in the code, which RH5601 reports, withholds the fix, also on a line the fix does not remove and on the
    /// line of a region directive, whose name and comment are code for RH5601
    /// </summary>
    /// <param name="written">Text of the document that the row changes</param>
    /// <param name="withTab">The same text with <c>→</c> for each tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    int _y;", "→int _y;", DisplayName = "In another member")]
    [DataRow("S|}\n\n", "S|}\n→\n", DisplayName = "On the blank line in the region")]
    [DataRow("    {|RH7310:#region", "→{|RH7310:#region", DisplayName = "In front of the region directive")]
    [DataRow("#region R", "#region→R", DisplayName = "Behind the region keyword")]
    [DataRow("#region R S", "#region R→S", DisplayName = "In the region name")]
    [DataRow("// R S", "// R→S", DisplayName = "In the comment of the end-region directive")]
    [Requirement("SHARED-FIX-015")]
    public async Task ATabInTheCodeWithholdsTheFix(string written, string withTab)
    {
        const string source = """
                              class C
                              {
                                  string _x = "a b"; // c d

                                  {|RH7310:#region R S|}

                                  #endregion // R S

                                  int _y;
                              }
                              """;

        var sourceWithTab = ExpandWhitespaceMarkers(source.Replace("\r\n", "\n").Replace(written, withTab));

        Assert.Contains("\t", sourceWithTab, "The row must put a tab into the document.");

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(sourceWithTab, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(sourceWithTab, "\r\n"));
    }

    /// <summary>
    /// Verifies that a tab in a literal or in a comment that is on no directive's line, which RH5601 does not report, does not
    /// withhold the single fix or Fix All, and that both keep the tab
    /// </summary>
    /// <param name="written">Text of the document that the row changes</param>
    /// <param name="withTab">The same text with <c>→</c> for the tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("a b", "a→b", DisplayName = "In a literal")]
    [DataRow("c d", "c→d", DisplayName = "In a comment")]
    [Requirement("SHARED-FIX-015")]
    public async Task ATabInALiteralOrACommentKeepsTheFix(string written, string withTab)
    {
        const string source = """
                              class C
                              {
                                  string _x = "a b"; // c d

                                  {|RH7310:#region R S|}

                                  #endregion // R S

                                  int _y;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       string _x = "a b"; // c d

                                       int _y;
                                   }
                                   """;

        var sourceWithTab = ExpandWhitespaceMarkers(source.Replace(written, withTab));
        var fixedSourceWithTab = ExpandWhitespaceMarkers(fixedSource.Replace(written, withTab));

        Assert.Contains("\t", sourceWithTab, "The row must put a tab into the document.");

        await VerifyCodeFixWithEndOfLine(sourceWithTab, fixedSourceWithTab, "\n");
        await VerifyCodeFixWithEndOfLine(sourceWithTab, fixedSourceWithTab, "\r\n");
    }

    /// <summary>
    /// Verifies that a Fix All over several documents corrects the document without a tab and leaves the one that holds a tab
    /// in the code unchanged, with its diagnostics still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-015")]
    public async Task FixAllLeavesADocumentWithATabInTheCodeUnchanged()
    {
        const string source = """
                              class C
                              {
                                  string _x = "a b"; // c d

                                  {|RH7310:#region R S|}

                                  #endregion // R S

                                  int _y;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       string _x = "a b"; // c d

                                       int _y;
                                   }
                                   """;
        const string otherSource = """
                                   class D
                                   {
                                       string _x = "a b"; // c d

                                       {|RH7310:#region R S|}

                                       #endregion // R S

                                   →int _y;
                                   }
                                   """;

        var otherSourceWithTab = ExpandWhitespaceMarkers(otherSource);

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", otherSourceWithTab));
                         test.FixedState.Sources.Add(("/0/Test1.cs", otherSourceWithTab));

                         // The diagnostics in the document that holds the tab stay and are marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                         test.NumberOfFixAllInDocumentIterations = 1;
                         test.NumberOfFixAllInProjectIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that comments behind the code above and below an empty region, whose directives the fix removes, do not
    /// withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentOnTheLinesNextToAnEmptyRegionDoesNotWithholdTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _a; // a

                                  {|RH7310:#region Empty|}

                                  #endregion

                                  int _b; // b
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int _a; // a

                                       int _b; // b
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: an empty region in the uncompiled code of a file with an <c>@"</c> there is reported, and no fix
    /// is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-018")]
    public async Task NoFixIsOfferedOnADirectiveLineNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  string _s = @"C:\temp";
                                  {|RH7310:#region Empty|}
                                  #endregion // Empty
                              #endif
                                  int _a;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered for an empty region that is text of a string in the build that compiles the branch, also
    /// where a tab, which is not reported there, stands on the line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-018")]
    public async Task NoFixIsOfferedOnADirectiveLineInsideAStringOfAnotherBuild(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  string _s = @"
                              {|RH7310:#region Na→me|}
                              #endregion // Na→me
                              ";
                              #endif
                                  int _a;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine));
    }

    /// <summary>
    /// Verifies that the opening of a string withholds the fix in the uncompiled branch only: the fix, also as Fix All, corrects
    /// the directive in compiled code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-018")]
    public async Task FixAllCorrectsTheCompiledDirectiveAndKeepsTheOneNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  string _s = @"C:\temp";
                                  {|RH7310:#region Empty|}
                                  #endregion // Empty
                              #endif
                                  int _a;
                                  {|RH7310:#region None|}
                                  #endregion // None
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   #if NEVER
                                       string _s = @"C:\temp";
                                       {|RH7310:#region Empty|}
                                       #endregion // Empty
                                   #endif
                                       int _a;
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     static test =>
                            {
                                test.FixedState.MarkupHandling = MarkupMode.Allow;
                                test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                            });
    }

    /// <summary>
    /// Verifies the other side: a regular string is no opening, so the directive in the uncompiled branch is corrected as well
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-018")]
    public async Task FixIsOfferedOnADirectiveLineOfAnUncompiledBranchNextToARegularString(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  string _s = "C";
                                  {|RH7310:#region Empty|}
                                  #endregion // Empty
                              #endif
                                  int _a;
                                  {|RH7310:#region None|}
                                  #endregion // None
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   #if NEVER
                                       string _s = "C";
                                   #endif
                                       int _a;
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine), ConvertEndOfLine(fixedSource, endOfLine));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                public class Widget
                                {
                                    {|#0:#region Methods|}

                                    #endregion // Methods

                                    {|#1:#region Properties|}

                                    #endregion // Properties
                                }
                                """;

        const string resultData = """
                                  public class Widget
                                  {
                                  }
                                  """;

        // Two adjacent empty region pairs, so removing the first shifts the span of the second. The document is
        // the one VerifyMultipleEmptyRegionsAreReported already asserts both diagnostics on; the expected result
        // follows the single-removal behaviour of VerifyEmptyRegionIsRemoved, which takes the separating blank
        // lines with the region pair
        return new FixAllScenario(testData,
                                  resultData,
                                  Diagnostics(RH7310EmptyRegionsShouldBeRemovedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}