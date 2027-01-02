using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7304RegionDirectivesMustUseConsistentIndentationAnalyzer"/> and <see cref="RH7304RegionDirectivesMustUseConsistentIndentationCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH7304RegionDirectivesMustUseConsistentIndentationAnalyzerTests : BatchCodeFixTestsBase<RH7304RegionDirectivesMustUseConsistentIndentationAnalyzer, RH7304RegionDirectivesMustUseConsistentIndentationCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that correctly indented region directives do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-001")]
    public async Task VerifyNoDiagnosticsWhenRegionDirectivesMatchContainingScope()
    {
        const string testData = """
                                namespace Sample
                                {
                                    #region Types

                                    internal class Example
                                    {
                                        #region Fields

                                        private string _name;

                                        #endregion // Fields

                                        internal interface INested
                                        {
                                            #region Tests
                                            void DoWork();

                                            #endregion // Tests
                                        }

                                        internal record NestedRecord
                                        {
                                            #region Properties

                                            internal int Value { get; init; }

                                            #endregion // Properties
                                        }
                                    }

                                    internal struct ExampleStruct
                                    {
                                        #region Methods

                                        internal void DoWork()
                                        {
                                        }

                                        #endregion // Methods
                                    }

                                    #endregion // Types
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that misindented type-level region directives are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-001")]
    [Requirement("RH7304-003")]
    [Requirement("RH7304-004")]
    public async Task VerifyMisindentedTypeLevelRegionDirectivesAreDetectedAndFixed()
    {
        const string testData = """
                                internal class Example
                                {
                                {|#0:#region Fields|}

                                    private string _name;

                                {|#1:#endregion // Fields|}
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     #region Fields

                                     private string _name;

                                     #endregion // Fields
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH7304RegionDirectivesMustUseConsistentIndentationAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that misindented nested type region directives are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-001")]
    [Requirement("RH7304-004")]
    public async Task VerifyMisindentedNestedTypeRegionDirectivesAreDetectedAndFixed()
    {
        const string testData = """
                                internal class Outer
                                {
                                    internal class Inner
                                    {
                                    {|#0:#region Fields|}

                                        private string _name;

                                    {|#1:#endregion // Fields|}
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class Outer
                                 {
                                     internal class Inner
                                     {
                                         #region Fields

                                         private string _name;

                                         #endregion // Fields
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH7304RegionDirectivesMustUseConsistentIndentationAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that misindented nested region directives are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-001")]
    [Requirement("RH7304-004")]
    public async Task VerifyMisindentedNestedRegionDirectivesAreDetectedAndFixed()
    {
        const string testData = """
                                internal class Example
                                {
                                    #region Outer

                                {|#0:#region Inner|}

                                    private string _name;

                                {|#1:#endregion // Inner|}

                                    #endregion // Outer
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     #region Outer

                                     #region Inner

                                     private string _name;

                                     #endregion // Inner

                                     #endregion // Outer
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH7304RegionDirectivesMustUseConsistentIndentationAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that the code fix only changes directive indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-004")]
    public async Task VerifyCodeFixOnlyChangesDirectiveIndentation()
    {
        const string testData = """
                                internal class Example
                                {
                                {|#0:#region fields|}

                                    private string _name;

                                {|#1:#endregion // fields|}
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     #region fields

                                     private string _name;

                                     #endregion // fields
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH7304RegionDirectivesMustUseConsistentIndentationAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that indentation is inferred from the containing code instead of a fixed indentation width
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-001")]
    public async Task VerifyIndentationIsInferredFromContainingCode()
    {
        const string testData = """
                                internal class Example
                                {
                                {|#0:#region Fields|}

                                  private string _name;

                                {|#1:#endregion // Fields|}
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                   #region Fields

                                   private string _name;

                                   #endregion // Fields
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH7304RegionDirectivesMustUseConsistentIndentationAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that region directives within element bodies are ignored by this rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-001")]
    public async Task VerifyRegionDirectivesWithinElementBodiesAreIgnored()
    {
        const string testData = """
                                internal class Example
                                {
                                    internal void DoWork()
                                    {
                                #region Inner

                                #endregion // Inner
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that neither a region opened inside an element body and closed between declarations, nor the type-level
    /// region that holds it, is reported, because a region directive of each lies inside executable code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-005")]
    public async Task VerifyExcludedElementBodyDirectiveCannotPairWithContainingTypeDirective()
    {
        const string testData = """
                                internal class Example
                                {
                                #region Outer

                                    internal void DoWork()
                                    {
                                #region Body
                                    }

                                #endregion // Body
                                #endregion // Outer
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region directive split across an <c>#if</c>/<c>#endif</c> boundary is rejected by the
    /// compiler's own conditional-compilation nesting rule before this rule ever sees a live token to report on
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyRegionSplitAcrossEndIfBoundaryFailsToCompileAndIsIgnored()
    {
        const string testData = """
                                public class Example
                                {
                                #if false
                                #region Disabled
                                #endif
                                    public bool Value => true;
                                #endregion
                                }
                                """;

        await Verify(testData, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// CRLF counterpart of <see cref="VerifyRegionSplitAcrossEndIfBoundaryFailsToCompileAndIsIgnored"/>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyRegionSplitAcrossEndIfBoundaryFailsToCompileAndIsIgnoredCarriageReturnLineFeed()
    {
        var testData = NormalizeToCarriageReturnLineFeed("""
                                                         public class Example
                                                         {
                                                         #if false
                                                         #region Disabled
                                                         #endif
                                                             public bool Value => true;
                                                         #endregion
                                                         }
                                                         """);

        await Verify(testData, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a region directive split across an <c>#if</c>/<c>#else</c> boundary still fails to compile
    /// (the compiler's own conditional-compilation nesting rule rejects it), but that this rule and RH5204
    /// report identically on the error-recovered pair rather than diverging - confirmed by running the
    /// equivalent input through <c>RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer</c> directly, which
    /// reports at the same two spans despite already applying the <c>IsInactiveDirective</c> guard
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyRegionSplitAcrossElseBoundaryStillReportsInParityWithRH5204()
    {
        const string testData = """
                                public class Example
                                {
                                #if true
                                {|#0:#region Split|}

                                    public bool Value => true;

                                #else
                                {|#1:#endregion|}
                                #endif
                                }
                                """;

        await Verify(testData,
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None,
                     Diagnostics(RH7304RegionDirectivesMustUseConsistentIndentationAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that a region directive split across an <c>#if false</c>/<c>#elif</c> boundary is likewise
    /// rejected by the compiler before this rule can report on it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyRegionSplitAcrossElifBoundaryFailsToCompileAndIsIgnored()
    {
        const string testData = """
                                public class Example
                                {
                                #if false
                                #region Disabled
                                #elif true
                                    public bool Value => true;
                                #endregion
                                #endif
                                }
                                """;

        await Verify(testData, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a region wholly containing a nested <c>#if false</c> block leaves no live token for the
    /// pair to anchor on, so the directive is ignored just like the formatter and RH5204 ignore it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyRegionWhollyContainingSkippedBranchStaysSilent()
    {
        const string testData = """
                                public class Example
                                {
                                #if true
                                #region Disabled
                                #if false
                                    public bool Value => true;
                                #endif
                                #endregion
                                #endif
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an inactive region pair stays silent even while a differently-indented active region pair
    /// in the same file is still reported, so the compiler's own skip of disabled text - not a policy this rule
    /// applies - is what keeps inactive directives out of its report
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyInactiveRegionPairStaysSilentBesideReportedActivePair()
    {
        const string testData = """
                                public class Example
                                {
                                #if true
                                {|#0:#region Active|}

                                    public bool Value => true;

                                {|#1:#endregion // Active|}
                                #else
                                #region Inactive

                                    public bool OtherValue => true;

                                #endregion // Inactive
                                #endif
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7304RegionDirectivesMustUseConsistentIndentationAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that each region directive indented unlike the first token of its region is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-001")]
    [Requirement("RH7304-003")]
    [Requirement("SHARED-TYPEREGION-005")]
    public async Task DirectivesIndentedUnlikeTheFirstTokenOfTheRegionAreReported()
    {
        const string testData = """
                                namespace N
                                {
                                {|RH7304:#region Types|}
                                    class C
                                    {
                                    {|RH7304:#region Fields|}

                                          private int _a;

                                    {|RH7304:#endregion // Fields|}
                                    }
                                {|RH7304:#endregion|}
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that only the misaligned directive of a pair is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-001")]
    [Requirement("RH7304-003")]
    public async Task OnlyTheMisalignedDirectiveOfAPairIsReported()
    {
        const string testData = """
                                class C
                                {
                                    #region Fields

                                    private int _a;

                                  {|RH7304:#endregion // Fields|}
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the directives of a region without code are not reported, whatever their indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-002")]
    public async Task RegionWithoutCodeIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                #region Empty
                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the code fix indents both directives of the region like its first token
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-004")]
    public async Task CodeFixIndentsBothDirectivesLikeTheFirstToken()
    {
        const string testData = """
                                class C
                                {
                                {|RH7304:#region Fields|}

                                    private int _a;

                                  {|RH7304:#endregion // Fields|}
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     #region Fields

                                     private int _a;

                                     #endregion // Fields
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies the specification example: a region that holds a region of a method body, and a region closed inside a
    /// method body, are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-005")]
    public async Task RegionsWithADirectiveInsideExecutableCodeAreNotReported()
    {
        const string source = """
                              class C
                              {
                              #region Outer
                                  void M()
                                  {
                                      #region Inner
                                      M();
                                      #endregion
                                  }
                              #endregion

                              #region Members
                                  void N()
                                  {
                                      #endregion
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a misindented type-level region that holds a region of a method body is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-005")]
    public async Task RegionThatHoldsARegionOfAMethodBodyIsNotReported()
    {
        const string source = """
                              class C
                              {
                              #region Outer
                                  void M()
                                  {
                                      #region Inner
                                      M();
                                      #endregion
                                  }
                              #endregion
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a misindented type-level <c>#region</c> whose <c>#endregion</c> lies inside a method body is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-005")]
    public async Task RegionClosedInsideAMethodBodyIsNotReported()
    {
        const string source = """
                              class C
                              {
                              #region Members
                                  void N()
                                  {
                                      #endregion
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that every code fix offered for a region whose first code has a comment in front of the first token of the region on its line produces code
    /// without a syntax error
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    public async Task OfferedFixKeepsTheCodeParseableWhenACommentPrecedesTheFirstToken()
    {
        const string source = """
                              class C
                              {
                              #region Fields
                                  /* c */ int _a;
                              #endregion
                              }
                              """;

        await AssertEveryOfferedFixParses(source);
    }

    /// <summary>
    /// Verifies that every code fix offered for a region whose first code has the last line of a comment that spans lines in front of the first token of the region produces code
    /// without a syntax error
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    public async Task OfferedFixKeepsTheCodeParseableWhenACommentThatSpansLinesEndsInFrontOfTheFirstToken()
    {
        const string source = """
                              class C
                              {
                              #region Fields
                                  /* a
                                  b */ int _a;
                              #endregion
                              }
                              """;

        await AssertEveryOfferedFixParses(source);
    }

    /// <summary>
    /// Verifies the spec example: the directives of a region whose first line of code starts with a comment are compared with the column where that comment starts, not with the token behind it, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-001")]
    [Requirement("SHARED-COMMENT-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyDirectivesAreComparedWithTheCommentThatLeadsTheFirstLineOfCode(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    #region Fields

                                    /* c */ int _a;

                                    #endregion // Fields

                                  {|RH7304:#region Values|}

                                    /* d */ int _b;

                                  {|RH7304:#endregion // Values|}

                                    {|RH7304:#region Names|}

                                      /* e */ int _c;

                                    {|RH7304:#endregion // Names|}

                                            {|RH7304:#region Others|}

                                    /* f */ int _d;

                                            {|RH7304:#endregion // Others|}

                                    #region Lines

                                    /* g
                                     */ int _e;

                                    #endregion // Lines
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that the directives of a region whose first line of code starts with two comments are compared with the column of the comment that starts the line, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-001")]
    [Requirement("SHARED-COMMENT-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyDirectivesAreComparedWithTheFirstOfSeveralCommentsThatLeadTheFirstLineOfCode(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    #region Pairs

                                    /* a */ /* b */ int _a;

                                    #endregion // Pairs

                                  {|RH7304:#region Others|}

                                    /* a */ /* b */ int _b;

                                  {|RH7304:#endregion // Others|}
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment on a line of its own above the region's first token does not change the column the directives are compared with: the token's, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCommentOnItsOwnLineAboveTheFirstTokenDoesNotChangeTheComparedColumn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    #region Fields

                                        // c
                                    int _a;

                                    #endregion // Fields

                                        {|RH7304:#region Values|}

                                        // d
                                    int _b;

                                        {|RH7304:#endregion // Values|}
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the spec example: the fix indents the directives of a region whose first line of code starts with a comment, on one line or across two, to the column where that comment starts, and the action of one diagnostic changes only the reported directive and its pair, under LF and CRLF line endings, line endings included
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixIndentsDirectivesToTheCommentThatLeadsTheFirstLineOfCode(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                  {|RH7304:#region Fields|}

                                    /* c */ int _a;

                                  {|RH7304:#endregion // Fields|}

                                  {|RH7304:#region Lines|}

                                    /* g
                                     */ int _e;

                                  {|RH7304:#endregion // Lines|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     #region Fields

                                     /* c */ int _a;

                                     #endregion // Fields

                                     #region Lines

                                     /* g
                                      */ int _e;

                                     #endregion // Lines
                                 }
                                 """;
        const string singleActionData = """
                                        class C
                                        {
                                            #region Fields

                                            /* c */ int _a;

                                            #endregion // Fields

                                          #region Lines

                                            /* g
                                             */ int _e;

                                          #endregion // Lines
                                        }
                                        """;

        var source = ConvertEndOfLine(testData, endOfLine);

        await Verify(source, ConvertEndOfLine(fixedData, endOfLine));

        TestFileMarkupParser.GetSpans(source, out var plainSource, out ImmutableDictionary<string, ImmutableArray<TextSpan>> _);

        Assert.AreEqual(ConvertEndOfLine(singleActionData, endOfLine), await ApplyCodeFixAsync(plainSource));
    }

    /// <summary>
    /// Verifies that the fix indents the directives of a region whose first line of code starts with a comment that is itself out of column to the column where that comment starts, and leaves the comment and the token where they are, under LF and CRLF line endings, line endings included
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixIndentsDirectivesToAMisplacedCommentThatLeadsTheFirstLineOfCode(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH7304:#region Names|}

                                      /* e */ int _c;

                                    {|RH7304:#endregion // Names|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                       #region Names

                                       /* e */ int _c;

                                       #endregion // Names
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a region directive among the members of an extension block, indented unlike the block's members, is
    /// reported and that the code fix indents it like them
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-001")]
    [Requirement("SHARED-TYPEREGION-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task MisindentedRegionDirectiveInAnExtensionBlockIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                public static class E
                                {
                                    extension(int value)
                                    {
                                    {|RH7304:#region Methods|}

                                        public int Twice() => value * 2;

                                        #endregion
                                    }
                                }
                                """;
        const string fixedData = """
                                 public static class E
                                 {
                                     extension(int value)
                                     {
                                         #region Methods

                                         public int Twice() => value * 2;

                                         #endregion
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a region in front of the first top-level statement lies between declarations, so its
    /// misaligned directives are reported and fixed
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7304-001")]
    [Requirement("RH7304-004")]
    [Requirement("SHARED-TYPEREGION-008")]
    public async Task MisalignedRegionAroundTheUsingsOfAFileWithTopLevelStatementsIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                  {|RH7304:#region Usings|}
                                using System;
                                  {|RH7304:#endregion|}

                                Console.WriteLine(1);
                                """;

        const string fixedData = """
                                 #region Usings
                                 using System;
                                 #endregion

                                 Console.WriteLine(1);
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies the specification example: a region that starts in an expression body and ends behind the member, the region around
    /// that member, and a region in a parameter list are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-005")]
    [Requirement("SHARED-TYPEREGION-005")]
    [Requirement("SHARED-TYPEREGION-007")]
    public async Task RegionsWithADirectiveInAnExpressionBodyOrAParameterListAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                  #region Outer
                                    int F() =>
                                      #region Value
                                        1;
                                      #endregion
                                  #endregion

                                    void M(int a,
                                        #region Optional
                                           int b
                                        #endregion
                                           )
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a misaligned region that holds a top-level statement and a type is inside an element with both directives, so
    /// it is not reported, while a misaligned region behind the last statement is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7304-005")]
    [Requirement("SHARED-TYPEREGION-008")]
    public async Task RegionAroundATopLevelStatementIsNotReported()
    {
        const string testData = """
                                  #region Setup
                                System.Console.WriteLine(1);

                                class D
                                {
                                }
                                  #endregion

                                class F
                                {
                                  {|RH7304:#region Fields|}
                                    int _a;
                                  {|RH7304:#endregion|}
                                }
                                """;

        await Verify(testData, static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Applies every code fix offered for each region directive of the source and asserts that each result parses
    /// without a syntax error
    /// </summary>
    /// <param name="source">Source text without markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task AssertEveryOfferedFixParses(string source)
    {
        foreach (var directiveIndex in new[] { 0, 1 })
        {
            var actions = await GetCodeFixActionsAsync(source,
                                                       RH7304RegionDirectivesMustUseConsistentIndentationAnalyzer.DiagnosticId,
                                                       root => root.DescendantTrivia()
                                                                   .Where(trivia => trivia.IsKind(SyntaxKind.RegionDirectiveTrivia)
                                                                                    || trivia.IsKind(SyntaxKind.EndRegionDirectiveTrivia))
                                                                   .ElementAt(directiveIndex)
                                                                   .GetLocation());

            foreach (var action in actions)
            {
                var operations = await action.GetOperationsAsync(CancellationToken.None);
                var changedDocument = operations.OfType<ApplyChangesOperation>()
                                                .Single()
                                                .ChangedSolution
                                                .Projects
                                                .Single()
                                                .Documents
                                                .Single();
                var text = (await changedDocument.GetTextAsync(CancellationToken.None)).ToString();
                var errors = CSharpSyntaxTree.ParseText(text)
                                             .GetDiagnostics()
                                             .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
                                             .ToList();

                Assert.IsEmpty(errors, $"The fix result must parse. Result:\n{text}");
            }
        }
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class Example
                                {
                                {|#0:#region Fields|}

                                    private string _name;

                                {|#1:#endregion // Fields|}
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     #region Fields

                                     private string _name;

                                     #endregion // Fields
                                 }
                                 """;

        // The #region and #endregion directives of the same region pair are the rule's minimal reporting unit.
        // Each fix only re-indents its own directive line, so the batch fixer converges in one pass
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH7304RegionDirectivesMustUseConsistentIndentationAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}