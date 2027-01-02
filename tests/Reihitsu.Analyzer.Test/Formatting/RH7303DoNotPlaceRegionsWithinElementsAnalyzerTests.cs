using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7303DoNotPlaceRegionsWithinElementsAnalyzer"/> and <see cref="RH7303DoNotPlaceRegionsWithinElementsCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH7303DoNotPlaceRegionsWithinElementsAnalyzerTests : BatchCodeFixTestsBase<RH7303DoNotPlaceRegionsWithinElementsAnalyzer, RH7303DoNotPlaceRegionsWithinElementsCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that type-level regions do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7303-002")]
    public async Task VerifyNoDiagnosticsForTypeLevelRegions()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Fields
                                    private int field;
                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that regions within elements are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-003")]
    public async Task VerifyRegionsWithinMethodBodiesAreDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        {|#0:#region Helper|}
                                        var value = 1;
                                        {|#1:#endregion|}
                                    }
                                }
                                """;

        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         var value = 1;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH7303DoNotPlaceRegionsWithinElementsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that region directives in an accessor list, a lambda body, an excluded branch of a method body, and a parameter list are each reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-003")]
    [Requirement("SHARED-TYPEREGION-005")]
    public async Task RegionDirectivesInsideAnElementAreReported()
    {
        const string testData = """
                                class C
                                {
                                    int P
                                    {
                                        {|RH7303:#region Accessors|}
                                        get { return 1; }
                                        {|RH7303:#endregion|}
                                    }

                                    System.Func<int> F = () =>
                                    {
                                        {|RH7303:#region Body|}
                                        return 1;
                                        {|RH7303:#endregion|}
                                    };

                                    void M()
                                    {
                                #if false
                                        {|RH7303:#region Inactive|}
                                        {|RH7303:#endregion|}
                                #endif
                                    }

                                    void N(int a,
                                           {|RH7303:#region Optional|}
                                           int b
                                           {|RH7303:#endregion|}
                                           )
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that region directives in an accessor list and a block are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7303-001")]
    [Requirement("SHARED-TYPEREGION-005")]
    public async Task RegionDirectivesInAnAccessorListAndABlockAreReported()
    {
        const string testData = """
                                class C
                                {
                                    int P
                                    {
                                        {|RH7303:#region Accessors|}
                                        get { return 1; }
                                        {|RH7303:#endregion|}
                                    }

                                    void M()
                                    {
                                        {|RH7303:#region Work|}
                                        M();
                                        {|RH7303:#endregion|}
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that region directives between members, enum members, the members of an extension block, namespace declarations, and at the top level of a file are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7303-002")]
    [Requirement("SHARED-TYPEREGION-005")]
    public async Task RegionDirectivesBetweenDeclarationsAreNotReported()
    {
        const string testData = """
                                #region Types
                                namespace N
                                {
                                    #region Classes
                                    class C
                                    {
                                        #region Fields
                                        int _a;
                                        #endregion
                                    }
                                    #endregion

                                    enum E
                                    {
                                        #region Values
                                        A,
                                        #endregion
                                    }

                                    static class X
                                    {
                                        extension(int value)
                                        {
                                            #region Methods
                                            public int Twice() => value * 2;
                                            #endregion
                                        }
                                    }
                                }
                                #endregion
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the code fix removes both directive lines of a region between two statements and keeps the enclosed code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7303-004")]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixRemovesBothDirectiveLinesBetweenStatements()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        var x = 1;
                                        {|RH7303:#region Work|}
                                        x++;
                                        {|RH7303:#endregion // Work|}
                                        x--;
                                    }
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         var x = 1;
                                         x++;
                                         x--;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the code fix removes both directive lines with their carriage-return line-feed line breaks and leaves every other line unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7303-004")]
    [Requirement("SHARED-FIX-008")]
    public async Task CodeFixRemovesBothDirectiveLinesWithCarriageReturnLineFeed()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        var x = 1;
                                        #region Work
                                        x++;
                                        #endregion // Work
                                        x--;
                                    }
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         var x = 1;
                                         x++;
                                         x--;
                                     }
                                 }
                                 """;

        var actual = await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testData));

        Assert.AreEqual(NormalizeToCarriageReturnLineFeed(fixedData), actual);
    }

    /// <summary>
    /// Verifying the specification example: no code fix is offered for a reported directive whose partner lies between
    /// declarations, in either direction
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7303-005")]
    public async Task NoCodeFixForRegionsThatReachBetweenDeclarations()
    {
        const string source = """
                              class C
                              {
                                  #region Members

                                  void M()
                                  {
                                      {|RH7303:#endregion|}
                                  }

                                  void N()
                                  {
                                      {|RH7303:#region Work|}
                                      N();
                                  }

                                  int _a;

                                  #endregion
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifying that no code fix is offered for an <c>#endregion</c> in a body whose <c>#region</c> lies between
    /// declarations
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7303-005")]
    public async Task NoCodeFixForAnEndRegionInABodyWhoseRegionLiesBetweenDeclarations()
    {
        const string source = """
                              class C
                              {
                                  #region Members

                                  void M()
                                  {
                                      {|RH7303:#endregion|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a region that starts in a body and ends directly behind the member is reported with both directives, and that
    /// the fix removes both lines and the blank line this leaves in front of the closing brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7303-004")]
    [Requirement("SHARED-TYPEREGION-007")]
    public async Task CodeFixRemovesARegionInABodyThatEndsDirectlyBehindItsMember()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        {|RH7303:#region Work|}
                                        M();
                                    }

                                    {|RH7303:#endregion|}
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         M();
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifying the specification example: the blank lines the removal leaves doubled, or at the start and the end of a
    /// body, go
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7303-004")]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixRemovesTheBlankLinesTheRemovalLeavesDoubledOrAtTheEdgesOfABody(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        var x = 1;

                                        {|RH7303:#region Work|}

                                        x++;
                                        {|RH7303:#endregion // Work|}
                                        x--;
                                    }

                                    void N()
                                    {

                                        {|RH7303:#region Work|}
                                        var y = 1;
                                        {|RH7303:#endregion // Work|}

                                    }
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         var x = 1;

                                         x++;
                                         x--;
                                     }

                                     void N()
                                     {
                                         var y = 1;
                                     }
                                 }
                                 """;

        await Verify(testData.Replace("\r\n", "\n").Replace("\n", endOfLine), fixedData.Replace("\r\n", "\n").Replace("\n", endOfLine));
    }

    /// <summary>
    /// Verifying the specification example: the start and the end of the body of an initializer are the lines behind its
    /// opening and in front of its closing brace, and the blank lines the removal leaves there go
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7303-004")]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixRemovesTheBlankLinesTheRemovalLeavesInsideTheBracesOfAnInitializer()
    {
        const string testData = """
                                class C
                                {
                                    int[] M()
                                    {
                                        return new[]
                                               {

                                                   {|RH7303:#region Values|}
                                                   1,
                                                   2
                                                   {|RH7303:#endregion|}

                                               };
                                    }
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     int[] M()
                                     {
                                         return new[]
                                                {
                                                    1,
                                                    2
                                                };
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifying that the blank lines the removal leaves at the start and the end of an accessor list go
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixRemovesTheBlankLinesTheRemovalLeavesInsideAnAccessorList()
    {
        const string testData = """
                                class C
                                {
                                    private int _a;

                                    public int A
                                    {

                                        {|RH7303:#region Accessors|}
                                        get { return _a; }
                                        set { _a = value; }
                                        {|RH7303:#endregion|}

                                    }
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     private int _a;

                                     public int A
                                     {
                                         get { return _a; }
                                         set { _a = value; }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifying that the blank lines the removal leaves behind the opening and in front of the closing brace of a switch
    /// statement go
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixRemovesTheBlankLinesTheRemovalLeavesInsideTheBracesOfASwitchStatement()
    {
        const string testData = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {

                                            {|RH7303:#region Cases|}
                                            case 1:
                                                break;
                                            {|RH7303:#endregion|}

                                        }
                                    }
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 break;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifying that a single blank line the removal leaves behind a <c>case</c> label is not at a brace and stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixKeepsASingleBlankLineBehindACaseLabel()
    {
        const string testData = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:

                                                {|RH7303:#region Work|}
                                                x++;
                                                {|RH7303:#endregion|}
                                                break;
                                        }
                                    }
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:

                                                 x++;
                                                 break;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifying that two blank lines that hold only whitespace and that the removal leaves next to each other count as a
    /// doubled blank line, of which one goes
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixRemovesOneOfTwoWhitespaceOnlyBlankLinesTheRemovalLeavesDoubled()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        var x = 1;
                                ········
                                        {|RH7303:#region Work|}
                                ········
                                        x++;
                                        {|RH7303:#endregion|}
                                        x--;
                                    }
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         var x = 1;
                                 ········
                                         x++;
                                         x--;
                                     }
                                 }
                                 """;

        await VerifyCodeFixIsWithheldOrProducesOneOf(testData.Replace("·", " "),
                                                     false,
                                                     fixedData.Replace("·", " "),
                                                     fixedData.Replace("·", string.Empty));
    }

    /// <summary>
    /// Verifying that, where the removal joins the blank line in front of <c>#region</c> with the blank line behind it,
    /// the blank line in front stays as written and the one behind goes; the two blank lines hold different whitespace,
    /// so the result shows which one stayed
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixKeepsTheBlankLineInFrontOfTheRemovedRegionWhereTheRemovalJoinsTwoBlankLines(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        var x = 1;
                                ··
                                        {|RH7303:#region Work|}
                                ········
                                        x++;
                                        {|RH7303:#endregion|}
                                        x--;
                                    }
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         var x = 1;
                                 ··
                                         x++;
                                         x--;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData.Replace("·", " "), fixedData.Replace("·", " "), endOfLine);
    }

    /// <summary>
    /// Verifying the specification example: no blank line is inserted behind a statement that ends with a closing brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7303-004")]
    public async Task CodeFixInsertsNoBlankLineBehindAStatementThatEndsWithAClosingBrace()
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a)
                                    {
                                        if (a)
                                        {
                                        }
                                        {|RH7303:#region Work|}
                                        a = !a;
                                        {|RH7303:#endregion // Work|}
                                    }
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a)
                                     {
                                         if (a)
                                         {
                                         }
                                         a = !a;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that region directives in a method body inside an extension block are reported and that the code fix
    /// removes both directive lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7303-001")]
    [Requirement("SHARED-TYPEREGION-005")]
    public async Task RegionDirectivesInAMethodBodyOfAnExtensionBlockAreReported()
    {
        const string testData = """
                                public static class E
                                {
                                    extension(int value)
                                    {
                                        public int Twice()
                                        {
                                            {|RH7303:#region Body|}
                                            return value * 2;
                                            {|RH7303:#endregion|}
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 public static class E
                                 {
                                     extension(int value)
                                     {
                                         public int Twice()
                                         {
                                             return value * 2;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that removing a region below an opening brace also removes the blank line this leaves directly below the brace when
    /// a comment behind the brace spans lines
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
    public async Task VerifyFixRemovesBlankLineLeftBelowBraceWithCommentThatSpansLines(string comment)
    {
        var testData = $$"""
                         class C
                         {
                             void M(int a)
                             { {{comment}}

                                 {|RH7303:#region R|}

                                 a++;

                                 {|RH7303:#endregion // R|}
                             }
                         }
                         """;
        var fixedData = $$"""
                          class C
                          {
                              void M(int a)
                              { {{comment}}
                                  a++;
                              }
                          }
                          """;

        await Verify(ConvertEndOfLine(testData, "\n"), ConvertEndOfLine(fixedData, "\n"));
        await Verify(ConvertEndOfLine(testData, "\r\n"), ConvertEndOfLine(fixedData, "\r\n"));
    }

    /// <summary>
    /// Verifies that removing a region keeps the blank line below a comment on a line of its own, or below code, that stands between
    /// the opening brace and the region
    /// </summary>
    /// <param name="firstLines">Text from behind the opening brace to the blank line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("// note\n        // own line")]
    [DataRow("/// a\n      /// b")]
    [DataRow("/* a\n         b */ a--;")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("SHARED-BLANK-010")]
    public async Task VerifyFixKeepsBlankLineThatIsNotDirectlyBelowTheBraceLine(string firstLines)
    {
        var testData = $$"""
                         class C
                         {
                             void M(int a)
                             { {{firstLines}}

                                 {|RH7303:#region R|}

                                 a++;

                                 {|RH7303:#endregion // R|}
                             }
                         }
                         """;
        var fixedData = $$"""
                          class C
                          {
                              void M(int a)
                              { {{firstLines}}

                                  a++;
                              }
                          }
                          """;

        await Verify(ConvertEndOfLine(testData, "\n"), ConvertEndOfLine(fixedData, "\n"));
        await Verify(ConvertEndOfLine(testData, "\r\n"), ConvertEndOfLine(fixedData, "\r\n"));
    }

    /// <summary>
    /// Verifies that removing a region below an opening brace keeps the blank line in front of the region where the comments behind
    /// the brace make it necessary and a directive or a comment follows the region
    /// </summary>
    /// <param name="comment">Text behind the opening brace</param>
    /// <param name="content">Line behind the region</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/** a */ /* b */ /// c", "#pragma warning disable CS0168")]
    [DataRow("/** a\n     b */ /* c */ /// d", "#pragma warning disable CS0168")]
    [DataRow("/** a */ /* b\n     c */ /// d", "#pragma warning disable CS0168")]
    [DataRow("/** a */ /* b */ /// c", "        // d")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("SHARED-BLANK-011")]
    public async Task VerifyFixKeepsBlankLineThatTheLineBehindTheRegionNeeds(string comment, string content)
    {
        var testData = $$"""
                         class C
                         {
                             void M(int a)
                             { {{comment}}

                                 {|RH7303:#region R|}

                                 {|RH7303:#endregion // R|}

                         {{content}}
                                 a++;
                             }
                         }
                         """;
        var fixedData = $$"""
                          class C
                          {
                              void M(int a)
                              { {{comment}}

                          {{content}}
                                  a++;
                              }
                          }
                          """;

        await Verify(ConvertEndOfLine(testData, "\n"), ConvertEndOfLine(fixedData, "\n"));
        await Verify(ConvertEndOfLine(testData, "\r\n"), ConvertEndOfLine(fixedData, "\r\n"));
    }

    /// <summary>
    /// Verifies that removing a region below an opening brace leaves no blank line where, without the removed directive lines, code
    /// follows, whatever comments stand behind the brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    [Requirement("SHARED-BLANK-011")]
    public async Task VerifyFixRemovesBlankLineInFrontOfCodeBelowDocumentationCommentBehindOrdinaryComment()
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    { /** a */ /* b */ /// c

                                        {|RH7303:#region R|}

                                        {|RH7303:#endregion // R|}

                                        a++;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a)
                                     { /** a */ /* b */ /// c
                                         a++;
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, "\n"), ConvertEndOfLine(fixedData, "\n"));
        await Verify(ConvertEndOfLine(testData, "\r\n"), ConvertEndOfLine(fixedData, "\r\n"));
    }

    /// <summary>
    /// Verifies that a tab in the code, which RH5601 reports, withholds the fix, also on a line the fix does not remove and on the
    /// line of a region directive, whose name and comment are code for RH5601
    /// </summary>
    /// <param name="written">Text of the document that the row changes</param>
    /// <param name="withTab">The same text with <c>→</c> for each tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    int _x;", "→int _x;", DisplayName = "In another member")]
    [DataRow("        var text", "→→var text", DisplayName = "On a line in the region")]
    [DataRow("S|}\n\n        var", "S|}\n→\n        var", DisplayName = "On a blank line the fix removes")]
    [DataRow("        {|RH7303:#region", "→→{|RH7303:#region", DisplayName = "In front of the region directive")]
    [DataRow("#region R", "#region→R", DisplayName = "Behind the region keyword")]
    [DataRow("#region R S", "#region R→S", DisplayName = "In the region name")]
    [DataRow("// R S", "// R→S", DisplayName = "In the comment of the end-region directive")]
    [Requirement("SHARED-FIX-015")]
    public async Task ATabInTheCodeWithholdsTheFix(string written, string withTab)
    {
        const string source = """
                              class C
                              {
                                  int _x;

                                  void M()
                                  {
                                      {|RH7303:#region R S|}

                                      var text = "a b"; // c d

                                      {|RH7303:#endregion // R S|}
                                  }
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
                                  int _x;

                                  void M()
                                  {
                                      {|RH7303:#region R S|}

                                      var text = "a b"; // c d

                                      {|RH7303:#endregion // R S|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int _x;

                                       void M()
                                       {
                                           var text = "a b"; // c d
                                       }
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
                                  void M()
                                  {
                                      {|RH7303:#region R S|}

                                      var text = "a b"; // c d

                                      {|RH7303:#endregion // R S|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           var text = "a b"; // c d
                                       }
                                   }
                                   """;
        const string otherSource = """
                                   class D
                                   {
                                   →int _x;

                                       void M()
                                       {
                                           {|RH7303:#region R S|}

                                           var text = "a b"; // c d

                                           {|RH7303:#endregion // R S|}
                                       }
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
    /// Verifies the spec example: a region inside a method in the uncompiled code of a file with an <c>@"</c> there is reported,
    /// and no fix is offered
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
                                  void M()
                                  {
                              #if NEVER
                                      {|RH7303:#region Names|}
                                      var s = @"C:\temp";
                                      {|RH7303:#endregion // Names|}
                              #endif
                                      M();
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered for a region inside a method that is text of a string in the build that compiles the branch,
    /// also where a tab, which is not reported there, stands on the line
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
                                  void M()
                                  {
                              #if NEVER
                                      var s = @"
                              {|RH7303:#region Na→me|}
                              x
                              {|RH7303:#endregion // Na→me|}
                              ";
                              #endif
                                      M();
                                  }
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
                                  void M()
                                  {
                              #if NEVER
                                      {|RH7303:#region Names|}
                                      var s = @"C:\temp";
                                      {|RH7303:#endregion // Names|}
                              #endif
                                      M();
                                  }

                                  void N()
                                  {
                                      {|RH7303:#region Calls|}
                                      M();
                                      {|RH7303:#endregion // Calls|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                   #if NEVER
                                           {|RH7303:#region Names|}
                                           var s = @"C:\temp";
                                           {|RH7303:#endregion // Names|}
                                   #endif
                                           M();
                                       }

                                       void N()
                                       {
                                           M();
                                       }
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
                                  void M()
                                  {
                              #if NEVER
                                      {|RH7303:#region Names|}
                                      var s = "C";
                                      {|RH7303:#endregion // Names|}
                              #endif
                                      M();
                                  }

                                  void N()
                                  {
                                      {|RH7303:#region Calls|}
                                      M();
                                      {|RH7303:#endregion // Calls|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                   #if NEVER
                                           var s = "C";
                                   #endif
                                           M();
                                       }

                                       void N()
                                       {
                                           M();
                                       }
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
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        {|#0:#region Helper|}
                                        var value = 1;
                                        {|#1:#endregion|}
                                    }
                                }
                                """;

        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         var value = 1;
                                     }
                                 }
                                 """;

        // Both diagnostics belong to the same misplaced #region/#endregion pair, and the fix registered for
        // either one removes both directive lines: the two computed fixes target the exact same span, the
        // strongest form of interference in this batch, and the batch fixer must still converge to removing
        // them once
        return new FixAllScenario(testData, fixedData, Diagnostics(RH7303DoNotPlaceRegionsWithinElementsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}