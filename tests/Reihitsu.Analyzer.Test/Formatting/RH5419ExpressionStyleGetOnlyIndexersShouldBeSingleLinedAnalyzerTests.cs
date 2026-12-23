using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzer"/> and <see cref="RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzerTests : BatchCodeFixTestsBase<RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzer, RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that the diagnostic carries the rule's message and that the fix joins the arrow onto the line of the
    /// closing bracket
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5419-001")]
    [Requirement("RH5419-003")]
    public async Task VerifyWrappedArrowIsReportedWithTheRuleMessageAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    {|#0:int this[int i]
                                        => i;|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int this[int i] => i;
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     Diagnostics(RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: an indexer whose arrow, first expression token, or closing bracket is on a
    /// later line than the start of its parameter list is reported, while one on one line, one whose expression continues
    /// on later lines, and one with a line break only between <c>this</c> and the <c>[</c> are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5419-001")]
    public async Task VerifySpecificationExampleOfReportedAndUnreportedIndexers()
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this[int i]
                                        => i;|}

                                    {|RH5419:int this[long i] =>
                                        1;|}

                                    {|RH5419:int this[short a,
                                             short b]
                                        => a;|}

                                    {|RH5419:int this[byte a,
                                             byte b] => a;|}

                                    int this[uint a, uint b] => 1;

                                    int this[char a, char b] => a
                                                                + b;

                                    int this
                                        [ulong a, ulong b] => 1;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that an indexer whose parameter list, arrow, and first expression token stand on one line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5419-001")]
    public async Task VerifyIndexerOnOneLineIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    public int this[int i] => i;

                                    public int this[long a, long b] => 1;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that an indexer whose arrow stands on the line below its closing bracket is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5419-001")]
    public async Task VerifyArrowBelowTheClosingBracketIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this[int i]
                                        => i;|}
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that an indexer whose arrow stands on the line of its closing bracket, but whose expression starts on the
    /// next line, is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5419-001")]
    public async Task VerifyExpressionBelowTheArrowIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this[int i] =>
                                        i;|}
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that an indexer whose parameter list spans several lines is reported, also when its arrow and the start
    /// of its expression stand on the line of its closing bracket
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5419-001")]
    public async Task VerifyParameterListOnSeveralLinesIsReportedWithTheArrowOnTheClosingBracketLine()
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this[byte a,
                                             byte b] => a;|}
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that an indexer whose parameter list spans several lines only because its closing bracket stands on a
    /// line of its own is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5419-001")]
    public async Task VerifyClosingBracketOnALineOfItsOwnIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this[uint a, uint b
                                        ] => 1;|}
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that an indexer whose expression starts on the line of its closing bracket and continues on later lines
    /// is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5419-001")]
    public async Task VerifyExpressionContinuingOnLaterLinesIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    int this[char a, char b] => a
                                                                + b;

                                    int this[int i] => Foo(i,
                                                           i);

                                    int this[long i] => i switch
                                                        {
                                                            _ => 1,
                                                        };

                                    int Foo(int a, int b) => a;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a line break between <c>this</c> and the <c>[</c> of the parameter list is not reported when the
    /// parameter list, the arrow, and the start of the expression stand on one line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5419-001")]
    public async Task VerifyLineBreakBetweenThisAndTheOpeningBracketIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    int this
                                        [short i] => i;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a line break between <c>this</c> and the <c>[</c> of the parameter list does not keep an arrow below
    /// the closing bracket from being reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5419-001")]
    public async Task VerifyArrowBelowTheClosingBracketIsReportedBehindALineBreakBetweenThisAndTheOpeningBracket()
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this
                                        [short i]
                                        => i;|}
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that an indexer with an accessor list is not reported, also when its accessor has an expression body that
    /// wraps
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5419-001")]
    public async Task VerifyIndexerWithAnAccessorListIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    int this[int i]
                                    {
                                        get
                                            => i;
                                    }

                                    int this[long a,
                                             long b]
                                    {
                                        get
                                        {
                                            return 1;
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a wrapped expression-bodied property and a wrapped expression-bodied method are not reported by the
    /// indexer rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5419-001")]
    public async Task VerifyPropertiesAndMethodsAreNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    int P
                                        => 1;

                                    int M(int a,
                                          int b)
                                        => a;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the analyzer reports the same indexers under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-001")]
    public async Task VerifyReportedIndexersDoNotDependOnTheLineEnding(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this[int i]
                                        => i;|}

                                    {|RH5419:int this[byte a,
                                             byte b] => a;|}

                                    int this[uint a, uint b] => 1;
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: the diagnostic covers the whole indexer declaration, its attribute lists and
    /// modifiers included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5419-002")]
    public async Task VerifyDiagnosticCoversAttributeListsAndModifiers()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    {|RH5419:[Obsolete]
                                    public int this[int i]
                                        => i;|}
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that an indexer that is wrapped in its parameter list, in front of its arrow, and behind its arrow is
    /// reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5419-002")]
    public async Task VerifyIndexerWrappedInSeveralPlacesIsReportedOnce()
    {
        const string testCode = """
                                class C
                                {
                                    {|#0:int this[int a,
                                             int b]
                                        =>
                                        a;|}
                                }
                                """;

        await Verify(testCode, Diagnostics(RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: the fix puts each indexer on one line, joining its parameter list, its arrow,
    /// and the start of its expression, also behind a line break between <c>this</c> and the <c>[</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    public async Task VerifyFixPutsIndexersOnOneLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this[int i]
                                        => i;|}

                                    {|RH5419:int this[long i] =>
                                        1;|}

                                    {|RH5419:int this[
                                        uint a,
                                        uint b]
                                        => 1;|}

                                    {|RH5419:int this[short a,
                                             short b] => a;|}

                                    {|RH5419:int this
                                        [ulong a,
                                         ulong b] => 1;|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int this[int i] => i;

                                     int this[long i] => 1;

                                     int this[uint a, uint b] => 1;

                                     int this[short a, short b] => a;

                                     int this[ulong a, ulong b] => 1;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: the one-line documentation comment above the indexer the fix puts on one line
    /// stays as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixKeepsTheDocumentationCommentAboveTheIndexer(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    /// <summary>A</summary>
                                    {|RH5419:int this[int i]
                                        => i;|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     /// <summary>A</summary>
                                     int this[int i] => i;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: the fix puts an indexer with attribute lists on one line and lays its attribute
    /// lists out on lines of their own, one attribute per list
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    public async Task VerifyFixPutsAnIndexerWithAttributeListsOnOneLine(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    {|RH5419:[Obsolete] int this[int i]
                                        => i;|}

                                    {|RH5419:[Obsolete, CLSCompliant(false)]
                                    int this[long i]
                                        => 1;|}
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     [Obsolete]
                                     int this[int i] => i;

                                     [Obsolete]
                                     [CLSCompliant(false)]
                                     int this[long i] => 1;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies the change-document example: the fix joins the arrow, or the expression behind an arrow on the closing
    /// bracket's line, onto that line, with modifiers in front of the indexer
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    public async Task VerifyFixJoinsAPublicIndexerOverAField(string endOfLine)
    {
        const string testCode = """
                                public class Sample
                                {
                                    private readonly int[] _values = new int[3];

                                    {|RH5419:public int this[int index]
                                        => _values[index];|}

                                    {|RH5419:public int this[long index] =>
                                        _values[index];|}
                                }
                                """;
        const string fixedCode = """
                                 public class Sample
                                 {
                                     private readonly int[] _values = new int[3];

                                     public int this[int index] => _values[index];

                                     public int this[long index] => _values[index];
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies the change-document example: the fix joins a parameter list on several lines, also when the arrow
    /// stands on the closing bracket's line, and leaves an indexer on one line alone
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-001")]
    [Requirement("RH5419-003")]
    public async Task VerifyFixJoinsParameterListsOnSeveralLines(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this[short a,
                                             short b]
                                        => a;|}

                                    {|RH5419:int this[
                                        uint a,
                                        uint b]
                                        => 1;|}

                                    {|RH5419:int this[byte a,
                                             byte b] => a;|}

                                    int this[char a, char b] => a;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int this[short a, short b] => a;

                                     int this[uint a, uint b] => 1;

                                     int this[byte a, byte b] => a;

                                     int this[char a, char b] => a;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix removes the whitespace around every line break inside the parameter list, a line break in
    /// front of a comma and in front of the closing bracket included, and spaces the joined tokens as on any line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    public async Task VerifyFixRemovesTheWhitespaceAroundLineBreaksInsideTheParameterList(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this[ uint a
                                        , uint b
                                        ] => 1;|}

                                    {|RH5419:int this[int a,

                                             int b] => a;|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int this[uint a, uint b] => 1;

                                     int this[int a, int b] => a;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix joins a parameter list whose parameters carry an attribute, a modifier, and a default value
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    public async Task VerifyFixJoinsParametersWithAttributesModifiersAndDefaultValues(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    {|RH5419:int this[[CLSCompliant(false)] sbyte a,
                                             string s = "a, b",
                                             params int[] rest]
                                        => a;|}
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     int this[[CLSCompliant(false)] sbyte a, string s = "a, b", params int[] rest] => a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix spaces a tight arrow on both sides when it puts the indexer on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    public async Task VerifyFixSpacesATightArrow(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this[ulong i]
                                =>1;|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int this[ulong i] => 1;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix puts an explicit interface implementation of an indexer on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    public async Task VerifyFixPutsAnExplicitInterfaceImplementationOnOneLine(string endOfLine)
    {
        const string testCode = """
                                interface I
                                {
                                    int this[int i] { get; }
                                }

                                class C : I
                                {
                                    {|RH5419:int I.this[int i]
                                        => i;|}
                                }
                                """;
        const string fixedCode = """
                                 interface I
                                 {
                                     int this[int i] { get; }
                                 }

                                 class C : I
                                 {
                                     int I.this[int i] => i;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix puts a <see langword="ref"/>-returning indexer on one line, whose expression starts with
    /// <see langword="ref"/>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    public async Task VerifyFixPutsARefReturningIndexerOnOneLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    private int[] _a = new int[1];

                                    {|RH5419:public ref int this[long i]
                                        => ref _a[i];|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     private int[] _a = new int[1];

                                     public ref int this[long i] => ref _a[i];
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix puts the indexer of a struct and the default implementation of an interface indexer on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    public async Task VerifyFixPutsIndexersOfAStructAndAnInterfaceOnOneLine(string endOfLine)
    {
        const string testCode = """
                                struct S
                                {
                                    {|RH5419:int this[int i]
                                        => i;|}
                                }

                                interface J
                                {
                                    {|RH5419:int this[int a,
                                             int b]
                                        => a;|}
                                }
                                """;
        const string fixedCode = """
                                 struct S
                                 {
                                     int this[int i] => i;
                                 }

                                 interface J
                                 {
                                     int this[int a, int b] => a;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix puts an indexer of a nested type on one line in the column of the nested type's members
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    public async Task VerifyFixPutsAnIndexerOfANestedTypeOnOneLine(string endOfLine)
    {
        const string testCode = """
                                class D
                                {
                                    class E
                                    {
                                        {|RH5419:int this[
                                            uint a,
                                            uint b]
                                            => 1;|}
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class D
                                 {
                                     class E
                                     {
                                         int this[uint a, uint b] => 1;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix collapses an expression whose continuation the formatter joins, so the indexer ends up on
    /// one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixIsOfferedWhenTheFormatterJoinsTheExpression(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this[byte i]
                                        => Foo(
                                            i);|}

                                    int Foo(byte i) => i;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int this[byte i] => Foo(i);

                                     int Foo(byte i) => i;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a line comment behind <c>this</c> withholds the fix, while the diagnostic stays: it keeps the <c>[</c>
    /// of the parameter list on several lines on another line than <c>this</c>, so the indexer cannot be put on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    [Requirement("FMT-UNSUP-017")]
    public async Task VerifyFixIsWithheldForALineCommentBehindThis(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:int this // c
                                      [int a,
                                       int b] => a;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a block comment on a line of its own in front of the <c>[</c> of a parameter list on several lines,
    /// in the leading trivia of the <c>[</c>, withholds the fix, while the diagnostic stays: the line break in front of it
    /// stays, so the indexer cannot be put on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    [Requirement("FMT-UNSUP-017")]
    public async Task VerifyFixIsWithheldForACommentOnALineOfItsOwnInFrontOfTheOpeningBracket(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:int this
                                      /* c */ [int a,
                                               int b] => a;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a directive between <c>this</c> and the <c>[</c> of a parameter list on several lines withholds the
    /// fix, while the diagnostic stays: the directive keeps the <c>[</c> on a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    [Requirement("FMT-UNSUP-017")]
    public async Task VerifyFixIsWithheldForADirectiveBetweenThisAndTheOpeningBracket(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:int this
                              #if DEBUG
                              #endif
                                      [int a,
                                       int b] => a;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a line comment behind <c>this</c> withholds the fix also when the parameter list stands on one line
    /// and only the arrow is wrapped: the arrow could be joined, but the indexer would still span two lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    [Requirement("FMT-UNSUP-017")]
    public async Task VerifyFixIsWithheldForALineCommentBehindThisInFrontOfAParameterListOnOneLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:int this // c
                                      [int i]
                                      => i;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a line comment behind a modifier withholds the fix, while the diagnostic stays, because the formatter
    /// refuses an indexer with a comment behind one of its modifiers
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixIsWithheldForALineCommentBehindAModifier(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:public // c
                                  int this[int i]
                                      => i;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a bare line break between the type and <c>this</c>, which the formatter joins, does not withhold the fix,
    /// and that the fix puts the indexer on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixJoinsALineBreakBetweenTheTypeAndThis(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int
                                        this[int a,
                                             int b] => a;|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int this[int a, int b] => a;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a line comment between the type and <c>this</c>, which keeps the line break the formatter would
    /// otherwise join, withholds the fix, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    [Requirement("FMT-UNSUP-017")]
    public async Task VerifyFixIsWithheldForALineCommentBetweenTheTypeAndThis(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:int // note
                                      this[int a,
                                           int b] => a;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a directive between the type and <c>this</c>, which keeps the line break the formatter would otherwise
    /// join, withholds the fix, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    [Requirement("FMT-UNSUP-017")]
    public async Task VerifyFixIsWithheldForADirectiveBetweenTheTypeAndThis(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:int
                              #if DEBUG
                              #endif
                                      this[int a,
                                           int b] => a;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the change doc's example: a block comment between <c>this</c> and the <c>[</c> on one line withholds the fix,
    /// while the diagnostic stays, because the formatter refuses the indexer (FMT-UNSUP-017)
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    [Requirement("FMT-UNSUP-017")]
    [Requirement("SHARED-FIX-010")]
    public async Task VerifyFixIsWithheldForABlockCommentBetweenThisAndTheOpeningBracketOnOneLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:int this /* c */ [sbyte a,
                                                    sbyte b] => a;|}

                                  {|RH5419:int this /* c */ [int i]
                                      => i;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a block comment between the type and <c>this</c> on one line withholds the fix, while the diagnostic stays,
    /// because the formatter refuses the indexer (FMT-UNSUP-017)
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    [Requirement("FMT-UNSUP-017")]
    public async Task VerifyFixIsWithheldForABlockCommentBetweenTheTypeAndThisOnOneLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:int /* c */ this[int a,
                                                       int b] => a;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a block comment inside the indexer's type and inside a parameter's type withholds the fix, while the
    /// diagnostic stays, because the formatter refuses the indexer (FMT-UNSUP-024)
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    [Requirement("FMT-UNSUP-024")]
    public async Task VerifyFixIsWithheldForABlockCommentInsideTheTypeOrAParameterType(string endOfLine)
    {
        const string source = """
                              using System.Collections.Generic;

                              class C
                              {
                                  {|RH5419:List<int /* c */> this[int a,
                                                             int b] => null;|}

                                  {|RH5419:int this[List<int /* c */> a]
                                      => 1;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a line break between a modifier and the type, which the formatter joins, does not withhold the fix, and
    /// that the fix puts the indexer on one line with the modifier on its line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixJoinsALineBreakBetweenAModifierAndTheType(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:public
                                        int this[int a,
                                                 int b] => a;|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     public int this[int a, int b] => a;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a line break behind a modifier is joined, and the fix puts the indexer on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    public async Task VerifySpecificationExampleFixJoinsALineBreakBehindAModifier(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:public
                                    virtual int this[int a,
                                                     int b] => a;|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     public virtual int this[int a, int b] => a;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a block comment behind a modifier on the modifier's line withholds the fix, while the diagnostic stays,
    /// because the formatter refuses the indexer
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixIsWithheldForABlockCommentBehindAModifierOnOneLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:public /* note */ int this[nint a,
                                                             nint b] => 1;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a bare line break between the type and an explicit interface name, which the formatter joins, does not
    /// withhold the fix, and that the fix puts the indexer on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixJoinsALineBreakBetweenTheTypeAndAnExplicitInterfaceName(string endOfLine)
    {
        const string testCode = """
                                interface I
                                {
                                    int this[int a, int b] { get; }
                                }

                                class C : I
                                {
                                    {|RH5419:int
                                        I.this[int a,
                                               int b] => a;|}
                                }
                                """;
        const string fixedCode = """
                                 interface I
                                 {
                                     int this[int a, int b] { get; }
                                 }

                                 class C : I
                                 {
                                     int I.this[int a, int b] => a;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a bare line break between the type and <c>this</c>, and one between the type and an
    /// explicit interface specifier, do not withhold the fix, and the fix puts each indexer on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    public async Task VerifySpecificationExampleLineBreakBehindTheTypeDoesNotWithholdTheFix(string endOfLine)
    {
        const string testCode = """
                                interface I
                                {
                                    int this[decimal a, decimal b] { get; }
                                }

                                class C : I
                                {
                                    {|RH5419:int
                                        this[double a,
                                             double b] => 1;|}

                                    {|RH5419:int
                                        I.this[decimal a,
                                               decimal b] => 1;|}
                                }
                                """;
        const string fixedCode = """
                                 interface I
                                 {
                                     int this[decimal a, decimal b] { get; }
                                 }

                                 class C : I
                                 {
                                     int this[double a, double b] => 1;

                                     int I.this[decimal a, decimal b] => 1;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a line break between an explicit interface name's <c>.</c> and <c>this</c>, which the formatter joins
    /// (FMT-BREAK-052), does not withhold the fix, and the fix puts the indexer on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    [Requirement("FMT-BREAK-052")]
    public async Task VerifyFixJoinsALineBreakBetweenAnExplicitInterfaceNameAndThis(string endOfLine)
    {
        const string testCode = """
                                interface I
                                {
                                    int this[int a, int b] { get; }
                                }

                                class C : I
                                {
                                    {|RH5419:int I.
                                        this[int a,
                                             int b] => a;|}
                                }
                                """;
        const string fixedCode = """
                                 interface I
                                 {
                                     int this[int a, int b] { get; }
                                 }

                                 class C : I
                                 {
                                     int I.this[int a, int b] => a;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a line break between an explicit interface name and the <c>.</c> in front of <c>this</c>, which the
    /// formatter joins (FMT-BREAK-052), does not withhold the fix, and the fix puts the indexer on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    [Requirement("FMT-BREAK-052")]
    public async Task VerifyFixJoinsALineBreakBetweenAnExplicitInterfaceNameAndItsDot(string endOfLine)
    {
        const string testCode = """
                                interface I
                                {
                                    int this[int a, int b] { get; }
                                }

                                class C : I
                                {
                                    {|RH5419:int I
                                        .this[int a,
                                              int b] => a;|}
                                }
                                """;
        const string fixedCode = """
                                 interface I
                                 {
                                     int this[int a, int b] { get; }
                                 }

                                 class C : I
                                 {
                                     int I.this[int a, int b] => a;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment next to the <c>.</c> of an explicit interface specifier, which the formatter refuses
    /// (FMT-UNSUP-017), withholds the fix, also on one line, while the diagnostic stays
    /// </summary>
    /// <param name="specifier">The explicit interface specifier with the comment, in front of <c>this</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("I. /* c */ this", DisplayName = "Block comment behind the dot")]
    [DataRow("I /* c */ .this", DisplayName = "Block comment in front of the dot")]
    [DataRow("I. // c\n        this", DisplayName = "Line comment behind the dot")]
    [Requirement("RH5419-004")]
    [Requirement("SHARED-FIX-010")]
    public async Task VerifyNoFixIsOfferedForACommentNextToTheDotOfAnExplicitInterfaceSpecifier(string specifier)
    {
        var source = $$"""
                       interface I
                       {
                           int this[int a, int b] { get; }
                       }

                       class C : I
                       {
                           {|RH5419:int {{specifier}}[int a,
                                    int b] => a;|}
                       }
                       """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that an indexer the fix puts on one line, which shares its line with a member behind it, keeps its own
    /// line, and that the member behind it starts on the next line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixGivesTheIndexerAndTheMemberBehindItLinesOfTheirOwn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this[int a,
                                             int b]
                                        => a;|} int _b;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int this[int a, int b] => a;
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that an attributed indexer the fix puts on one line, which shares its line with a member in front of it,
    /// starts on the next line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixGivesAnAttributedIndexerBehindAMemberALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    int _f; {|RH5419:[Obsolete] int this[int i]
                                        => i;|}
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     int _f;
                                     [Obsolete]
                                     int this[int i] => i;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind the semicolon of the indexer does not keep the fix from being offered, and that it
    /// stays behind the semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixIsOfferedForACommentBehindTheSemicolon(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this[int a,
                                             int b]
                                        => a;|} // a
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int this[int a, int b] => a; // a
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that one blank line between an attribute list and the indexer stays as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixKeepsOneBlankLineBetweenAnAttributeListAndTheIndexer(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    {|RH5419:[Obsolete]

                                    int this[int a,
                                             int b]
                                        => 1;|}
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     [Obsolete]

                                     int this[int a, int b] => 1;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is not offered in a file with a syntax error, while the diagnostic is still reported, and that
    /// it is offered once the syntax error is gone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-011")]
    public async Task NoFixIsOfferedInAFileWithASyntaxError()
    {
        const string source = """
                              class C
                              {
                                  int this[int a,
                                           int b]
                                      => a;
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifies the specification example: a <c>;</c> on a line of its own joins the line of the expression, as the formatter
    /// joins it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5419-003")]
    [Requirement("FMT-BREAK-009")]
    public async Task VerifySpecificationExampleSemicolonOnALineOfItsOwnJoinsTheExpressionsLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this[int i]
                                        => i
                                        ;|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int this[int i] => i;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: the fix is withheld, while the diagnostic stays, when the expression stays
    /// wrapped, when a comment or a directive stands inside a parameter list on several lines, when a literal spans lines
    /// inside the parameter list, when a comment or a directive stands in front of the <c>[</c>, also a block comment between
    /// <c>this</c> and the <c>[</c> on one line, when a comment stands in front of or behind the arrow, behind a modifier, or in
    /// front of the semicolon, and in the attribute-list cases of a property
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-001")]
    [Requirement("RH5419-004")]
    [Requirement("FMT-UNSUP-017")]
    public async Task VerifySpecificationExampleOfWithheldFixes(string endOfLine)
    {
        const string source = """"
                              using System;

                              class C
                              {
                                  {|RH5419:int this[int i] =>
                                      i
                                      + 1;|}

                                  {|RH5419:int this[char a,
                                           char b] => Foo(a,
                                                          b);|}

                                  {|RH5419:int this[byte a, // note
                                           byte b] => a;|}

                                  {|RH5419:int this[
                              #if DEBUG
                                      uint a
                              #else
                                      ulong a
                              #endif
                                      ] => 1;|}

                                  {|RH5419:int this[string s = """
                                                      a
                                                      """] => 1;|}

                                  {|RH5419:int this // note
                                      [sbyte a,
                                       sbyte b] => a;|}

                                  {|RH5419:int this
                                      /* note */ [ushort a,
                                                  ushort b] => a;|}

                                  {|RH5419:int this
                              #if DEBUG
                              #endif
                                      [float a,
                                       float b] => 1;|}

                                  {|RH5419:int this // note
                                      [double d]
                                      => 1;|}

                                  {|RH5419:int this[decimal d]
                                      => 1 /* note */;|}

                                  {|RH5419:int // note
                                      this[decimal a,
                                           decimal b] => 1;|}

                                  {|RH5419:int this[long i] // note
                                      => 1;|}

                                  {|RH5419:int this[short i] => // note
                                      1;|}

                                  {|RH5419:public /* note */ int this[nint a,
                                                             nint b] => 1;|}

                                  {|RH5419:int this /* note */ [nuint a,
                                                       nuint b] => 1;|}

                                  {|RH5419:[Obsolete]
                                  // note
                                  int this[byte i]
                                      => 1;|}

                                  {|RH5419:[Obsolete,

                                   CLSCompliant(false)]
                                  int this[char c]
                                      => 1;|}

                                  int Foo(char a, char b) => a;
                              }
                              """";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a block comment inside a parameter list on one line and a documentation comment in
    /// front of the indexer do not withhold the fix, and the comments stay where they are
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    [Requirement("RH5419-004")]
    public async Task VerifySpecificationExampleOfBlockCommentsThatDoNotWithholdTheFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this[byte a /* c */]
                                        => a;|}

                                    /// <summary>A</summary>
                                    {|RH5419:int this[short a,
                                             short b] => a;|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int this[byte a /* c */] => a;

                                     /// <summary>A</summary>
                                     int this[short a, short b] => a;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a block comment inside a parameter list on several lines withholds the fix, next to the same comment
    /// inside a parameter list on one line, which does not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixIsWithheldForABlockCommentInsideAParameterListOnSeveralLines(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:int this[byte a, /* c */
                                           byte b] => a;|}

                                  {|RH5419:int this[short a /* c */,
                                           short b] => a;|}

                                  {|RH5419:int this[int a,
                                           /* c */ int b] => a;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment inside a parameter list on several lines withholds the fix wherever it stands between the
    /// <c>[</c> and the <c>]</c>: behind the <c>[</c>, on a line of its own, and in front of the <c>]</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixIsWithheldForACommentAtEitherEndOfAParameterListOnSeveralLines(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:int this[ // c
                                      int a] => a;|}

                                  {|RH5419:int this[
                                      // lead
                                      uint a,
                                      uint b] => 1;|}

                                  {|RH5419:int this[long a
                                      // c
                                      ] => 1;|}

                                  {|RH5419:int this[short a
                                      /* c */ ] => a;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a block comment spanning several lines inside a parameter list makes the list span several lines,
    /// which is reported, and withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-001")]
    [Requirement("RH5419-004")]
    public async Task VerifyMultiLineBlockCommentInsideTheParameterListIsReportedWithoutAFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:int this[byte a /* x
                                      y */] => a;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a directive or disabled text inside a parameter list withholds the fix, while the diagnostic stays:
    /// a pragma, a region, and an inactive conditional group
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-001")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixIsWithheldForADirectiveOrDisabledTextInsideTheParameterList(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:int this[int a,
                              #pragma warning disable CS0618
                                           int b] => a;|}
                              #pragma warning restore CS0618

                                  {|RH5419:int this[long a,
                              #region R
                                           long b
                              #endregion
                                           ] => 1;|}

                                  {|RH5419:int this[short a
                              #if false
                                           , short b
                              #endif
                                           ] => a;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of parameters that span lines through a line break the formatter keeps inside
    /// them: a binary operator wrap, a tuple type over several lines, an attribute list over several lines, and a
    /// conditional wrap keep the parameter list on several lines, so each indexer is reported and the fix is withheld
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    public async Task VerifySpecificationExampleOfParametersThatSpanLinesWithholdTheFix(string endOfLine)
    {
        const string source = """
                              using System;

                              class A : Attribute;

                              class B : Attribute;

                              class C
                              {
                                  {|RH5419:int this[int a,
                                           int b = 1 +
                                                   2] => a;|}

                                  {|RH5419:int this[long a, (int X,
                                                    int Y) b] => 1;|}

                                  {|RH5419:int this[uint a, [A,
                                                    B] uint b] => 1;|}

                                  {|RH5419:int this[short a,
                                           short b = true ?
                                               1 : 2] => a;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a parameter that spans lines through a binary operator wrap withholds the fix wherever it stands in the
    /// list: as the only parameter, as the first and as the middle one, and as the last one in a list whose parameters all
    /// start on the line of the <c>[</c> while the arrow is wrapped
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixIsWithheldForAParameterThatSpansLinesInEveryPositionOfTheList(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:int this[sbyte b = 1 +
                                                     2] => b;|}

                                  {|RH5419:int this[ulong a = 1 +
                                                     2, ulong b = 3] => 1;|}

                                  {|RH5419:int this[ushort a, ushort b = 1 +
                                                                2, ushort c = 3] => 1;|}

                                  {|RH5419:int this[char a, int b = 1 +
                                                           2]
                                      => 1;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a parameter that spans lines through further line breaks the formatter keeps inside it withholds the
    /// fix: a binary operator wrap in front of the operator, one inside parentheses, one inside <c>checked</c>, and an
    /// attribute argument list over several lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixIsWithheldForAParameterThatSpansLinesThroughOtherLineBreaksTheFormatterKeeps(string endOfLine)
    {
        const string source = """
                              using System;

                              class A : Attribute
                              {
                                  public A(int x, int y)
                                  {
                                  }
                              }

                              class C
                              {
                                  {|RH5419:int this[double a,
                                           int b = 1
                                                   + 2] => 1;|}

                                  {|RH5419:int this[float a,
                                           int b = (1 +
                                                    2)] => 1;|}

                                  {|RH5419:int this[nint a,
                                           int b = checked(1
                                                           + 2)] => 1;|}

                                  {|RH5419:int this[decimal a,
                                           [A(1,
                                              2)] int b] => 1;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of line breaks inside a parameter that the formatter joins: one inside a member
    /// access and one between the parameter's type and its name do not withhold the fix, which puts each indexer on one line
    /// in one pass
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    [Requirement("RH5419-004")]
    public async Task VerifySpecificationExampleLineBreakInsideAParameterThatTheFormatterJoinsDoesNotWithholdTheFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this[byte a, byte b = byte
                                                     .MaxValue] => 1;|}

                                    {|RH5419:int this[uint
                                                     a,
                                                 uint b = 1] => 1;|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int this[byte a, byte b = byte.MaxValue] => 1;

                                     int this[uint a, uint b = 1] => 1;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that further line breaks inside a parameter that the formatter joins do not withhold the fix: one behind a
    /// parameter's <c>=</c>, one between two attribute lists of a parameter, which the formatter merges, and one behind a
    /// parameter modifier
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixJoinsFurtherLineBreaksInsideAParameterThatTheFormatterJoins(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class A : Attribute;

                                class B : Attribute;

                                class C
                                {
                                    {|RH5419:int this[nuint a, nuint b =
                                                     1] => 1;|}

                                    {|RH5419:int this[object a, [A]
                                                       [B] object b] => 1;|}

                                    {|RH5419:int this[string a, in
                                                     int b] => 1;|}
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class A : Attribute;

                                 class B : Attribute;

                                 class C
                                 {
                                     int this[nuint a, nuint b = 1] => 1;

                                     int this[object a, [A, B] object b] => 1;

                                     int this[string a, in int b] => 1;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a block comment inside a wrapped parameter list whose every line break the
    /// formatter removes, behind the <c>[</c>, in front of the <c>]</c>, or inside a parameter: the fix is offered, puts each
    /// indexer on one line in one pass, and keeps the comment between the same two tokens
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    [Requirement("RH5419-004")]
    public async Task VerifySpecificationExampleBlockCommentInsideAListTheFormatterPutsOnOneLineDoesNotWithholdTheFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this[
                                        int a, /* c */ int b] => a;|}

                                    {|RH5419:int this[long a /* c */, long b
                                        ] => 1;|}

                                    {|RH5419:int this[short /* c */ a, uint
                                                     b] => a;|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int this[int a, /* c */ int b] => a;

                                     int this[long a /* c */, long b] => 1;

                                     int this[short /* c */ a, uint b] => a;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a block comment inside a wrapped parameter list does not withhold the fix where every line break of the
    /// list is one the formatter removes: a line break in front of the <c>]</c> only, line breaks on both ends, the same with
    /// a wrapped arrow, a line break behind the <c>[</c> with the comment inside the only parameter, and a line break inside a
    /// member access behind a comment in front of a comma
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixIsOfferedForABlockCommentInsideAWrappedListWhoseLineBreaksTheFormatterAllRemoves(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this[int a, /* c */ int b
                                        ] => a;|}

                                    {|RH5419:int this[
                                        long a, /* c */ long b
                                        ] => 1;|}

                                    {|RH5419:int this[
                                        short a, /* c */ short b
                                        ]
                                        => a;|}

                                    {|RH5419:int this[
                                        uint /* c */ a] => 1;|}

                                    {|RH5419:int this[byte a /* c */, byte b = byte
                                                     .MaxValue] => 1;|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int this[int a, /* c */ int b] => a;

                                     int this[long a, /* c */ long b] => 1;

                                     int this[short a, /* c */ short b] => a;

                                     int this[uint /* c */ a] => 1;

                                     int this[byte a /* c */, byte b = byte.MaxValue] => 1;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment inside a wrapped parameter list does not withhold the fix where the
    /// formatter puts the list on one line, with the comment between the same two tokens
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixIsOfferedForADocumentationCommentInsideAWrappedListTheFormatterPutsOnOneLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this[long a /** c */, long b
                                        ] => 1;|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int this[long a /** c */, long b] => 1;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment inside a wrapped parameter list withholds the fix where the formatter
    /// keeps the list on several lines: it places the comment on a line of its own in front of its parameter
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixIsWithheldForADocumentationCommentInsideAWrappedListTheFormatterKeepsOnSeveralLines(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:int this[
                                      int a, /** c */ int b] => a;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of a block comment inside a wrapped parameter list next to a line break the
    /// formatter keeps: one between two parameters, and one in a gap that also holds the comment, in front of the
    /// <c>]</c> and behind the <c>[</c>; each indexer is reported and the fix is withheld
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    public async Task VerifySpecificationExampleBlockCommentNextToALineBreakTheFormatterKeepsWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:int this[int a /* c */,
                                           int b] => a;|}

                                  {|RH5419:int this[long a, long b /* c */
                                      ] => 1;|}

                                  {|RH5419:int this[ /* c */
                                      short a, short b] => a;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix is withheld, while the diagnostic stays, when the formatter keeps the expression on several
    /// lines: a switch expression and a raw string literal over several lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixIsWithheldWhenTheExpressionStaysOnSeveralLines(string endOfLine)
    {
        const string source = """"
                              class C
                              {
                                  {|RH5419:int this[char i] =>
                                      i switch
                                      {
                                          _ => 1,
                                      };|}

                                  {|RH5419:int this[string s]
                                      => """
                                         a
                                         """.Length;|}

                                  {|RH5419:int this[long a,
                                           long b] => a switch
                                                      {
                                                          _ => 1,
                                                      };|}
                              }
                              """";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment or a directive in front of the arrow, which makes the formatter refuse the indexer,
    /// withholds the fix while the diagnostic stays: a comment line, a block comment, and a pragma directive
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    [Requirement("SHARED-FIX-010")]
    public async Task VerifyFixIsWithheldForACommentOrDirectiveInFrontOfTheArrow(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:int this[int i]
                                      // note
                                      => 1;|}

                                  {|RH5419:int this[long i]
                                  /* note */ => 1;|}

                                  {|RH5419:int this[short i]
                              #pragma warning disable CS0618
                                      => 1;|}
                              #pragma warning restore CS0618

                                  {|RH5419:int this[byte a,
                                           byte b] /* note */ => a;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment or a directive behind the arrow, which makes the formatter refuse the indexer, withholds the
    /// fix while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    [Requirement("SHARED-FIX-010")]
    public async Task VerifyFixIsWithheldForACommentOrDirectiveBehindTheArrow(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:int this[int i] =>
                                      // note
                                      1;|}

                                  {|RH5419:int this[long i]
                                      => /* note */
                                      1;|}

                                  {|RH5419:int this[short i] =>
                              #pragma warning disable CS0618
                                      1;|}
                              #pragma warning restore CS0618
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix is withheld, while the diagnostic stays, when formatting would change the blank lines behind
    /// an attribute list: a blank line inserted in front of a comment behind it, and several blank lines collapsed into one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixIsWithheldWhenFormattingWouldChangeTheBlankLinesBehindAnAttributeList(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  {|RH5419:[Obsolete]
                                  // note
                                  int this[int i]
                                      => 1;|}

                                  {|RH5419:[Obsolete]
                                  // note
                                  [CLSCompliant(false)]
                                  int this[long i]
                                      => 1;|}

                                  {|RH5419:[Obsolete]


                                  int this[short a,
                                           short b] => 1;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix is withheld, while the diagnostic stays, for an attribute list that holds a blank line, a
    /// directive, disabled text, or a comment on its own line between its brackets
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixIsWithheldForABlankLineADirectiveDisabledTextOrACommentOnItsOwnLineBetweenTheBracketsOfAnAttributeList(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  {|RH5419:[Obsolete,

                                   CLSCompliant(false)]
                                  int this[int i]
                                      => 1;|}

                                  {|RH5419:[Obsolete("a",
                                            // why
                                            false)]
                                  int this[long i]
                                      => 1;|}

                                  {|RH5419:[Obsolete("a",
                              #if DEBUG
                                            false
                              #else
                                            true
                              #endif
                                            )]
                                  int this[short i]
                                      => 1;|}

                                  {|RH5419:[Obsolete,
                              #region R
                                   CLSCompliant(false)
                              #endregion
                                  ]
                                  int this[byte i]
                                      => 1;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the change-document example: Fix All puts the indexers it can put on one line on one line, and leaves the
    /// ones whose fix is withheld as written and reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixAllLeavesTheIndexersWhoseFixIsWithheld(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    {|RH5419:int this[byte a, // note
                                             byte b] => a;|}

                                    {|RH5419:int this[
                                #if DEBUG
                                        uint a
                                #else
                                        ulong a
                                #endif
                                        ] => 1;|}

                                    {|RH5419:int this[short a /* c */]
                                        => a;|}

                                    {|RH5419:[Obsolete] int this[int i]
                                        => i;|}

                                    {|RH5419:[Obsolete]
                                    // note
                                    int this[sbyte i]
                                        => 1;|}

                                    {|RH5419:int this[long a,
                                             long b]
                                        => 1;|}
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     {|RH5419:int this[byte a, // note
                                              byte b] => a;|}

                                     {|RH5419:int this[
                                 #if DEBUG
                                         uint a
                                 #else
                                         ulong a
                                 #endif
                                         ] => 1;|}

                                     int this[short a /* c */] => a;

                                     [Obsolete]
                                     int this[int i] => i;

                                     {|RH5419:[Obsolete]
                                     // note
                                     int this[sbyte i]
                                         => 1;|}

                                     int this[long a, long b] => 1;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test =>
                     {
                         // The diagnostics whose fix is withheld stay and are marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies that Fix All puts every indexer whose fix is offered on one line in one iteration — a plain wrapped list, a
    /// wrapped list with a block comment the formatter keeps on one line, and a line break inside a member access — while
    /// it leaves the indexers whose parameter spans lines through a line break the formatter keeps reported and as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixAllLeavesTheIndexersWithAParameterThatSpansLines(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int this[int a,
                                             int b = 1 +
                                                     2] => a;|}

                                    {|RH5419:int this[long a,
                                             long b]
                                        => 1;|}

                                    {|RH5419:int this[
                                        short a, /* c */ short b] => a;|}

                                    {|RH5419:int this[long a, (int X,
                                                      int Y) b] => 1;|}

                                    {|RH5419:int this[byte a, byte b = byte
                                                     .MaxValue] => 1;|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     {|RH5419:int this[int a,
                                              int b = 1 +
                                                      2] => a;|}

                                     int this[long a, long b] => 1;

                                     int this[short a, /* c */ short b] => a;

                                     {|RH5419:int this[long a, (int X,
                                                       int Y) b] => 1;|}

                                     int this[byte a, byte b = byte.MaxValue] => 1;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test =>
                     {
                         // The diagnostics whose fix is withheld stay and are marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that Fix All of two reported indexers, the second starting on the last line of the first and a third member
    /// starting on the last line of the second, gives the result of the single fixes one after another, in one iteration, with
    /// every member on a line of its own, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixAllOfTwoIndexersChainedAcrossLinesBeforeAThirdMemberEqualsTheSingleFixesInOneIteration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5419:int this[int a]
                                        => a;|} {|RH5419:int this[long a]
                                        => 2;|} int this[short a] => 3;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int this[int a] => a;
                                     int this[long a] => 2;
                                     int this[short a] => 3;
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's code-fix result: an indexer whose <c>ref readonly</c> return type is wrapped is offered the fix,
    /// because the formatter joins the line break behind the <c>readonly</c>, and the fixed indexer stands on one line, under LF and
    /// CRLF line endings
    /// </summary>
    /// <param name="endOfLine">The line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    [Requirement("FMT-BREAK-066")]
    public async Task VerifyIndexerWithAWrappedRefReadonlyReturnTypeIsFixed(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    static int s_f;

                                    {|RH5419:ref readonly
                                        int this[int i] =>
                                        ref s_f;|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     static int s_f;

                                     ref readonly int this[int i] => ref s_f;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of an expression-bodied indexer keeps its <c>param:</c> list on a line of its own, with the indexer on
    /// the line behind it
    /// </summary>
    /// <param name="endOfLine">The line ending of the source and of the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyParamListOfAnExpressionBodiedIndexerStaysOnItsOwnLineAfterTheFix(string endOfLine)
    {
        const string testData = """
                                using System;

                                class A : Attribute;
                                class B : Attribute;

                                class C
                                {
                                    {|RH5419:[param: A]
                                    int this[int i] =>
                                        i;|}
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class A : Attribute;
                                 class B : Attribute;

                                 class C
                                 {
                                     [param: A]
                                     int this[int i] => i;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which formats the indexer as the formatter does, places an attribute list with a comment between
    /// its brackets on a line of its own, like every other list, with the comment between the same two tokens
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    public async Task VerifyFixPlacesAnAttributeListWithACommentBetweenItsBracketsOnALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    {|RH5419:[A /* c */] int this[int a]
                                        => a;|}
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class A : Attribute;

                                 class C
                                 {
                                     [A /* c */]
                                     int this[int a] => a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a line break in front of the <c>?</c> or the <c>&lt;</c> of the indexer's type and in front
    /// of the <c>&lt;</c> of its explicit interface specifier, which the formatter joins, does not withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5419-004")]
    [Requirement("FMT-BREAK-076")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifySpecificationExampleLineBreakInFrontOfAPartOfATypeDoesNotWithholdTheFix(string endOfLine)
    {
        const string testCode = """
                                using System.Collections.Generic;

                                interface I<T>
                                {
                                    T this[int a, int b] { get; }
                                }

                                class C : I<int>
                                {
                                    {|RH5419:int
                                        ? this[byte a]
                                        => a;|}

                                    {|RH5419:List
                                        <int> this[int a,
                                                   int b] => null;|}

                                    {|RH5419:int I
                                        <int>.this[int a,
                                                   int b] => 1;|}
                                }
                                """;
        const string fixedCode = """
                                 using System.Collections.Generic;

                                 interface I<T>
                                 {
                                     T this[int a, int b] { get; }
                                 }

                                 class C : I<int>
                                 {
                                     int? this[byte a] => a;

                                     List<int> this[int a, int b] => null;

                                     int I<int>.this[int a, int b] => 1;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is offered when the line break in front of the brace of a one-line array initializer inside an
    /// argument is all that kept the result on several lines
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5419-004")]
    [Requirement("FMT-BREAK-046")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixIsOfferedWhenTheFormatterJoinsTheBraceOfAnArrayInitializer(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:object this[int i]
                                        => Use(new[]
                                                   { 1 });|}

                                    static object Use(params object[] values)
                                    {
                                        return values;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     object this[int i] => Use(new[] { 1 });

                                     static object Use(params object[] values)
                                     {
                                         return values;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class C
                                {
                                    {|#0:public int this[int i]
                                            => 1;|}
                                    {|#1:public int this[long a,
                                                    long b]
                                            => 2;|}
                                }
                                """;

        const string fixedCode = """
                                 internal class C
                                 {
                                     public int this[int i] => 1;
                                     public int this[long a, long b] => 2;
                                 }
                                 """;

        // The two indexers are adjacent with no blank line between them, so the first fix's replacement span directly
        // abuts the second occurrence's leading trivia
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}