using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for the gaps <see cref="TriviaFreeCommand"/> counts as accepted rather than as failures. A <c>blank-missing</c> gap
/// is accepted between two statements of a block, two switch-expression arms, or two collection elements. A
/// <c>break-missing</c> gap is accepted when the line of the trivia-free output that holds the joined gap and both lines of
/// the formatted written file next to the gap fit the line limit of 150 characters, and, when the written gap holds a blank
/// line, only where that blank line stands at a position a <c>blank-missing</c> gap is accepted at. A file whose only
/// differing gaps are accepted passes; the report lists the accepted gaps per class apart from the differing gap classes,
/// and the quotable line ends with the number of accepted gaps
/// </summary>
[TestClass]
public sealed class TriviaFreeCommandAcceptedGapTests
{
    #region Constants

    /// <summary>
    /// Header of the list of the differing gap classes, which fail a file
    /// </summary>
    private const string DifferingHeader = "differing gap classes:";

    /// <summary>
    /// Header of the list of the accepted gap classes
    /// </summary>
    private const string AcceptedHeader = "accepted gap classes:";

    /// <summary>
    /// A blank line between two statements of a block, which the formatter keeps and does not insert
    /// </summary>
    private const string BlockStatementsSource = "class C\n{\n    void M()\n    {\n        a = 1;\n\n        b = 2;\n    }\n}\n";

    /// <summary>
    /// Blank lines between the first and the second and between the second and the third statement of a block
    /// </summary>
    private const string TwoBlockStatementGapsSource = "class C\n{\n    void M()\n    {\n        a = 1;\n\n        b = 2;\n\n        c = 3;\n    }\n}\n";

    /// <summary>
    /// A blank line between two arms of a switch expression
    /// </summary>
    private const string SwitchExpressionArmsSource = "class C\n{\n    int M(int x)\n    {\n        return x switch\n               {\n                   1 => 2,\n\n                   _ => 3\n               };\n    }\n}\n";

    /// <summary>
    /// A blank line between two elements of a collection expression, whose elements the formatter puts on lines of their own
    /// in both outputs because each holds an object initializer
    /// </summary>
    private const string CollectionExpressionElementsSource = "class C\n{\n    Item[] a = [\n                   new Item { A = 1 },\n\n                   new Item { A = 2 }\n               ];\n}\n";

    /// <summary>
    /// A blank line between two elements of a collection initializer
    /// </summary>
    private const string CollectionInitializerElementsSource = "class C\n{\n    List<int> b = new List<int>\n                  {\n                      1,\n\n                      2\n                  };\n}\n";

    /// <summary>
    /// A blank line between two members of an enum, which the formatter keeps and does not insert: a <c>blank-missing</c> gap
    /// that is not between statements, arms, or collection elements
    /// </summary>
    private const string EnumMembersSource = "enum E\n{\n    A,\n\n    B\n}\n";

    /// <summary>
    /// A blank line between two assignments of an object initializer, whose members are not collection elements
    /// </summary>
    private const string ObjectInitializerMembersSource = "class C\n{\n    Item a = new Item\n             {\n                 A = 1,\n\n                 B = 2\n             };\n}\n";

    /// <summary>
    /// A blank line behind the opening bracket of a collection expression, in front of its first element: a
    /// <c>blank-missing</c> gap owned by the collection expression, but not between two of its elements
    /// </summary>
    private const string CollectionExpressionOpeningBracketSource = "class C\n{\n    Item[] a = [\n\n                   new Item { A = 1 },\n                   new Item { A = 2 }\n               ];\n}\n";

    /// <summary>
    /// A blank line between two enum members next to a blank line between two statements of a block
    /// </summary>
    private const string MixedSource = "enum E\n{\n    A,\n\n    B\n}\n\nclass C\n{\n    void M()\n    {\n        a = 1;\n\n        b = 2;\n    }\n}\n";

    /// <summary>
    /// An array initializer whose elements hold object initializers. The trivia-free form joins the two elements on one short
    /// line, a <c>break-missing</c> gap within the limit, and lays out the second element's initializer at another column, two
    /// <c>indent</c> gaps and one more in its object creation. Should the formatter start to decide these gaps, the test needs
    /// another input that holds an accepted <c>break-missing</c> gap next to a differing gap of another kind.
    /// </summary>
    private const string IndentNextToShortWrapSource = "class C\n{\n    Item[] a = new Item[]\n               {\n                   new Item { A = 1 },\n\n                   new Item { A = 2 }\n               };\n}\n";

    /// <summary>
    /// A blank line behind the opening bracket of a collection expression whose elements the trivia-free output joins on one
    /// line: a <c>break-missing</c> gap that holds a blank line in front of the first element, next to two
    /// <c>break-missing</c> gaps without one
    /// </summary>
    private const string JoinedCollectionExpressionOpeningBracketSource = "class C\n{\n    int[] a = [\n\n        1,\n        2\n    ];\n}\n";

    /// <summary>
    /// A blank line between two elements of a collection expression whose elements the trivia-free output joins on one line:
    /// a <c>break-missing</c> gap that holds a blank line between two elements, next to two <c>break-missing</c> gaps without
    /// one
    /// </summary>
    private const string JoinedCollectionExpressionElementsSource = "class C\n{\n    int[] a = [\n        1,\n\n        2\n    ];\n}\n";

    /// <summary>
    /// A blank line between two arguments that the trivia-free output joins on one line: a <c>break-missing</c> gap that holds
    /// a blank line
    /// </summary>
    private const string JoinedArgumentsSource = "class C\n{\n    void M()\n    {\n        Foo(a,\n\n            b);\n    }\n}\n";

    /// <summary>
    /// A blank line inside a member-access chain that the trivia-free output joins on one line: a <c>break-missing</c> gap
    /// that holds a blank line
    /// </summary>
    private const string JoinedMemberAccessChainSource = "class C\n{\n    void M()\n    {\n        var a = b\n            .C()\n\n            .D();\n    }\n}\n";

    /// <summary>
    /// Length of the first element type of <see cref="CreateTupleTypeWrapSource"/> and of the first argument of
    /// <see cref="CreateArgumentListWrapSource"/>
    /// </summary>
    private const int FirstElementLength = 63;

    /// <summary>
    /// Length of the joined line of <see cref="CreateTupleTypeWrapSource"/> without its second element type:
    /// <c>        (</c>, the first element type, <c> a, </c>, and <c> b) x = c;</c>
    /// </summary>
    private const int TupleTypeLineLengthWithoutSecondElement = 23 + FirstElementLength;

    /// <summary>
    /// Length of the joined line of <see cref="CreateArgumentListWrapSource"/> without its second argument:
    /// <c>        var x = Foo(</c>, the first argument, <c>, </c>, and <c>);</c>
    /// </summary>
    private const int ArgumentListLineLengthWithoutSecondArgument = 24 + FirstElementLength;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that a file whose only differing gap is an authored blank line between two statements of a block, two
    /// switch-expression arms, or two collection elements passes, counts the gap as accepted under its class, and lists no
    /// differing gap class, under LF and CRLF
    /// </summary>
    /// <param name="source">The written file</param>
    /// <param name="gapClass">Class of the accepted gap</param>
    /// <param name="lineEnding">Line ending of the written file</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(BlockStatementsSource, "blank-missing in Block", "\n")]
    [DataRow(BlockStatementsSource, "blank-missing in Block", "\r\n")]
    [DataRow(SwitchExpressionArmsSource, "blank-missing in SwitchExpression", "\n")]
    [DataRow(SwitchExpressionArmsSource, "blank-missing in SwitchExpression", "\r\n")]
    [DataRow(CollectionExpressionElementsSource, "blank-missing in CollectionExpression", "\n")]
    [DataRow(CollectionExpressionElementsSource, "blank-missing in CollectionExpression", "\r\n")]
    [DataRow(CollectionInitializerElementsSource, "blank-missing in CollectionInitializerExpression", "\n")]
    [DataRow(CollectionInitializerElementsSource, "blank-missing in CollectionInitializerExpression", "\r\n")]
    public async Task ExecuteAsyncAcceptsAnAuthoredBlankLineBetweenStatementsArmsOrCollectionElements(string source,
                                                                                                      string gapClass,
                                                                                                      string lineEnding)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("C.cs", source.Replace("\n", lineEnding, StringComparison.Ordinal));

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("passed: 1 / 1 (100.0 %)", output);
            Assert.Contains("TRIVIA-FREE: 1 / 1 passed (100.0 %), 1 accepted gaps", output);
            Assert.AreEqual($"{DifferingHeader} 0", GetSection(output, DifferingHeader));
            Assert.AreEqual($"{AcceptedHeader} 1\n  {gapClass}: 1 occurrence(s) in 1 file(s)", GetFirstLines(GetSection(output, AcceptedHeader), 2));
        }
    }

    /// <summary>
    /// Verifies that an authored blank line in a gap that is neither between two statements of a block, two switch-expression
    /// arms, nor two collection elements still fails the file and is listed as a differing gap class, not as accepted: between
    /// two enum members, between two members of an object initializer, and behind the opening bracket of a collection
    /// expression, in front of its first element
    /// </summary>
    /// <param name="source">The written file</param>
    /// <param name="gapClass">Class of the differing gap</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(EnumMembersSource, "blank-missing in EnumDeclaration")]
    [DataRow(ObjectInitializerMembersSource, "blank-missing in ObjectInitializerExpression")]
    [DataRow(CollectionExpressionOpeningBracketSource, "blank-missing in CollectionExpression")]
    public async Task ExecuteAsyncDoesNotAcceptAnAuthoredBlankLineOutsideStatementsArmsAndCollectionElements(string source, string gapClass)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("C.cs", source);

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("passed: 0 / 1 (0.0 %)", output);
            Assert.Contains("TRIVIA-FREE: 0 / 1 passed (0.0 %), 0 accepted gaps", output);
            Assert.AreEqual($"{DifferingHeader} 1\n  {gapClass}: 1 occurrence(s) in 1 file(s)",
                            GetFirstLines(GetSection(output, DifferingHeader), 2));
            Assert.AreEqual($"{AcceptedHeader} 0", GetSection(output, AcceptedHeader));
        }
    }

    /// <summary>
    /// Verifies that the accepted count of the quotable line counts gaps, not classes or files: two accepted gaps of one class
    /// in one file count twice
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncCountsEveryAcceptedGap()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("C.cs", TwoBlockStatementGapsSource);

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("TRIVIA-FREE: 1 / 1 passed (100.0 %), 2 accepted gaps", output);
            Assert.AreEqual($"{AcceptedHeader} 1\n  blank-missing in Block: 2 occurrence(s) in 1 file(s)",
                            GetFirstLines(GetSection(output, AcceptedHeader), 2));
        }
    }

    /// <summary>
    /// Verifies that a file with an accepted gap and a differing gap fails, that the differing gap is listed only among the
    /// differing gap classes and the accepted gap only among the accepted ones, and that the accepted gap is still counted
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncFailsAFileWithAnAcceptedGapAndADifferingGap()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("C.cs", MixedSource);

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("passed: 0 / 1 (0.0 %)", output);
            Assert.Contains("TRIVIA-FREE: 0 / 1 passed (0.0 %), 1 accepted gaps", output);

            var differing = GetSection(output, DifferingHeader);
            var accepted = GetSection(output, AcceptedHeader);

            Assert.StartsWith($"{DifferingHeader} 1\n  blank-missing in EnumDeclaration: ", differing);
            Assert.DoesNotContain("in Block", differing);
            Assert.AreEqual($"{AcceptedHeader} 1\n  blank-missing in Block: 1 occurrence(s) in 1 file(s)", GetFirstLines(accepted, 2));
            Assert.DoesNotContain("EnumDeclaration", accepted);
        }
    }

    /// <summary>
    /// Verifies that an authored wrap is accepted when the line of the trivia-free output that holds the joined gap fits the
    /// line limit of 150 characters, the limit itself included, and is a differing gap when that line is longer, under LF and
    /// CRLF; the line's length counts its indentation and not its line ending. The wrap stands between two elements of a
    /// tuple type, which the formatter does not wrap because of the line's length
    /// </summary>
    /// <param name="lineLength">Length of the line of the trivia-free output that holds the gap</param>
    /// <param name="lineEnding">Line ending of the written file</param>
    /// <param name="isAccepted">Whether the gap is accepted</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(97, "\n", true)]
    [DataRow(150, "\n", true)]
    [DataRow(150, "\r\n", true)]
    [DataRow(151, "\n", false)]
    [DataRow(151, "\r\n", false)]
    [DataRow(187, "\n", false)]
    public async Task ExecuteAsyncAcceptsAnAuthoredWrapOnlyWhereTheJoinedLineFitsTheLimit(int lineLength, string lineEnding, bool isAccepted)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("C.cs",
                               CreateTupleTypeWrapSource(lineLength - TupleTypeLineLengthWithoutSecondElement).Replace("\n",
                                                                                                                       lineEnding,
                                                                                                                       StringComparison.Ordinal));

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);

            var gapClassLine = "  break-missing in TupleType: 1 occurrence(s) in 1 file(s)";

            if (isAccepted)
            {
                Assert.Contains("TRIVIA-FREE: 1 / 1 passed (100.0 %), 1 accepted gaps", output);
                Assert.AreEqual($"{DifferingHeader} 0", GetSection(output, DifferingHeader));
                Assert.AreEqual($"{AcceptedHeader} 1\n{gapClassLine}", GetFirstLines(GetSection(output, AcceptedHeader), 2));
            }
            else
            {
                Assert.Contains("TRIVIA-FREE: 0 / 1 passed (0.0 %), 0 accepted gaps", output);
                Assert.AreEqual($"{DifferingHeader} 1\n{gapClassLine}", GetFirstLines(GetSection(output, DifferingHeader), 2));
                Assert.AreEqual($"{AcceptedHeader} 0", GetSection(output, AcceptedHeader));
            }
        }
    }

    /// <summary>
    /// Verifies that an authored wrap of an argument list is an accepted gap only up to the line limit of 150 characters, the
    /// limit itself included: the formatter wraps a longer argument list in the trivia-free form as well, in the same way, so
    /// the file passes without any gap, under LF and CRLF
    /// </summary>
    /// <param name="lineLength">Length of the line that holds the whole argument list</param>
    /// <param name="lineEnding">Line ending of the written file</param>
    /// <param name="isAcceptedGap">Whether the wrap is an accepted gap; otherwise there is no gap</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(150, "\n", true)]
    [DataRow(150, "\r\n", true)]
    [DataRow(151, "\n", false)]
    [DataRow(151, "\r\n", false)]
    [DataRow(187, "\n", false)]
    public async Task ExecuteAsyncFindsNoGapInAnAuthoredArgumentListWrapOverTheLimit(int lineLength, string lineEnding, bool isAcceptedGap)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("C.cs",
                               CreateArgumentListWrapSource(lineLength - ArgumentListLineLengthWithoutSecondArgument).Replace("\n",
                                                                                                                              lineEnding,
                                                                                                                              StringComparison.Ordinal));

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.AreEqual($"{DifferingHeader} 0", GetSection(output, DifferingHeader));

            if (isAcceptedGap)
            {
                Assert.Contains("TRIVIA-FREE: 1 / 1 passed (100.0 %), 1 accepted gaps", output);
                Assert.AreEqual($"{AcceptedHeader} 1\n  break-missing in ArgumentList: 1 occurrence(s) in 1 file(s)",
                                GetFirstLines(GetSection(output, AcceptedHeader), 2));
            }
            else
            {
                Assert.Contains("TRIVIA-FREE: 1 / 1 passed (100.0 %), 0 accepted gaps", output);
                Assert.AreEqual($"{AcceptedHeader} 0", GetSection(output, AcceptedHeader));
            }
        }
    }

    /// <summary>
    /// Verifies that an authored blank line in a gap the trivia-free output joins, a <c>break-missing</c> gap within the line
    /// limit, is not accepted where a blank line is not accepted: behind the opening bracket of a collection expression, between
    /// two arguments, and inside a member-access chain. The file fails, the gap is listed as a differing gap class, and the
    /// joined gaps of the file without a blank line stay accepted, under LF and CRLF
    /// </summary>
    /// <param name="source">The written file</param>
    /// <param name="gapClass">Class of the differing gap</param>
    /// <param name="acceptedGaps">Number of the accepted gaps of the file, which have no blank line</param>
    /// <param name="lineEnding">Line ending of the written file</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(JoinedCollectionExpressionOpeningBracketSource, "break-missing in CollectionExpression", 2, "\n")]
    [DataRow(JoinedCollectionExpressionOpeningBracketSource, "break-missing in CollectionExpression", 2, "\r\n")]
    [DataRow(JoinedArgumentsSource, "break-missing in ArgumentList", 0, "\n")]
    [DataRow(JoinedArgumentsSource, "break-missing in ArgumentList", 0, "\r\n")]
    [DataRow(JoinedMemberAccessChainSource, "break-missing in SimpleMemberAccessExpression", 0, "\n")]
    [DataRow(JoinedMemberAccessChainSource, "break-missing in SimpleMemberAccessExpression", 0, "\r\n")]
    public async Task ExecuteAsyncDoesNotAcceptAJoinedBlankLineOutsideStatementsArmsAndCollectionElements(string source,
                                                                                                          string gapClass,
                                                                                                          int acceptedGaps,
                                                                                                          string lineEnding)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("C.cs", source.Replace("\n", lineEnding, StringComparison.Ordinal));

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("passed: 0 / 1 (0.0 %)", output);
            Assert.Contains($"TRIVIA-FREE: 0 / 1 passed (0.0 %), {acceptedGaps} accepted gaps", output);
            Assert.AreEqual($"{DifferingHeader} 1\n  {gapClass}: 1 occurrence(s) in 1 file(s)",
                            GetFirstLines(GetSection(output, DifferingHeader), 2));

            if (acceptedGaps == 0)
            {
                Assert.AreEqual($"{AcceptedHeader} 0", GetSection(output, AcceptedHeader));
            }
            else
            {
                Assert.AreEqual($"{AcceptedHeader} 1\n  {gapClass}: {acceptedGaps} occurrence(s) in 1 file(s)",
                                GetFirstLines(GetSection(output, AcceptedHeader), 2));
            }
        }
    }

    /// <summary>
    /// Verifies that an authored blank line between two elements of a collection expression is accepted also where the
    /// trivia-free output joins the elements on one line, a <c>break-missing</c> gap within the line limit: the file passes and
    /// all three joined gaps are accepted, under LF and CRLF
    /// </summary>
    /// <param name="lineEnding">Line ending of the written file</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ExecuteAsyncAcceptsAJoinedBlankLineBetweenCollectionElements(string lineEnding)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("C.cs", JoinedCollectionExpressionElementsSource.Replace("\n", lineEnding, StringComparison.Ordinal));

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("passed: 1 / 1 (100.0 %)", output);
            Assert.Contains("TRIVIA-FREE: 1 / 1 passed (100.0 %), 3 accepted gaps", output);
            Assert.AreEqual($"{DifferingHeader} 0", GetSection(output, DifferingHeader));
            Assert.AreEqual($"{AcceptedHeader} 1\n  break-missing in CollectionExpression: 3 occurrence(s) in 1 file(s)",
                            GetFirstLines(GetSection(output, AcceptedHeader), 2));
        }
    }

    /// <summary>
    /// Verifies that only a <c>break-missing</c> gap is accepted for fitting the line limit: in a file whose trivia-free output
    /// joins two elements on a short line and lays out an initializer at another column, the joined gap is accepted and the
    /// <c>indent</c> gaps on short lines stay differing
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncAcceptsNoGapOfAnotherKindForFittingTheLimit()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("C.cs", IndentNextToShortWrapSource);

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("TRIVIA-FREE: 0 / 1 passed (0.0 %), 1 accepted gaps", output);

            var differing = GetSection(output, DifferingHeader);
            var accepted = GetSection(output, AcceptedHeader);

            Assert.StartsWith($"{DifferingHeader} 2\n", differing);
            Assert.Contains("  indent in ObjectInitializerExpression: 2 occurrence(s) in 1 file(s)", differing);
            Assert.Contains("  indent in ObjectCreationExpression: 1 occurrence(s) in 1 file(s)", differing);
            Assert.DoesNotContain("break-missing", differing);
            Assert.AreEqual($"{AcceptedHeader} 1\n  break-missing in ArrayInitializerExpression: 1 occurrence(s) in 1 file(s)",
                            GetFirstLines(accepted, 2));
        }
    }

    /// <summary>
    /// Verifies that the quotable line sums the accepted gaps over all corpora, a corpus without an accepted gap among them
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncSumsTheAcceptedGapsOverAllCorpora()
    {
        // Arrange
        using (var first = new TemporaryDirectoryFixture())
        {
            using (var second = new TemporaryDirectoryFixture())
            {
                using (var third = new TemporaryDirectoryFixture())
                {
                    first.CreateFile("C.cs", BlockStatementsSource);
                    second.CreateFile("C.cs", TwoBlockStatementGapsSource);
                    third.CreateFile("A.cs", "using System;\nusing System.IO;\n");

                    // Act
                    var (exitCode, output, error) = await RunAsync([first.Path, second.Path, third.Path]);

                    // Assert
                    Assert.AreEqual(ExitCodes.Success, exitCode, error);
                    Assert.Contains("TRIVIA-FREE: 3 / 3 passed (100.0 %), 3 accepted gaps", output);
                }
            }
        }
    }

    /// <summary>
    /// Creates a file whose single statement wraps a tuple type behind its first element; on one line, the statement has
    /// <see cref="TupleTypeLineLengthWithoutSecondElement"/> characters plus the length of the second element type, and both
    /// lines of the written file stay within the limit for every second element type the tests use
    /// </summary>
    /// <param name="secondElementTypeLength">Length of the type of the second element</param>
    /// <returns>The written file, with line feeds</returns>
    private static string CreateTupleTypeWrapSource(int secondElementTypeLength)
    {
        return $"class C\n{{\n    void M()\n    {{\n        ({new string('a', FirstElementLength)} a,\n         {new string('b', secondElementTypeLength)} b) x = c;\n    }}\n}}\n";
    }

    /// <summary>
    /// Creates a file whose single statement wraps an argument list behind its first argument; on one line, the statement has
    /// <see cref="ArgumentListLineLengthWithoutSecondArgument"/> characters plus the length of the second argument, and both
    /// lines of the written file stay within the limit for every second argument the tests use
    /// </summary>
    /// <param name="secondArgumentLength">Length of the second argument</param>
    /// <returns>The written file, with line feeds</returns>
    private static string CreateArgumentListWrapSource(int secondArgumentLength)
    {
        return $"class C\n{{\n    void M()\n    {{\n        var x = Foo({new string('a', FirstElementLength)},\n                    {new string('b', secondArgumentLength)});\n    }}\n}}\n";
    }

    /// <summary>
    /// Gets the lines of the report from the first line that starts with a header up to the last indented line in front of the
    /// next line that is neither indented nor empty; an example may hold empty lines
    /// </summary>
    /// <param name="output">The report</param>
    /// <param name="header">The header, such as <c>accepted gap classes:</c></param>
    /// <returns>The lines, joined with line feeds, or <see langword="null"/> when no line starts with the header</returns>
    private static string GetSection(string output, string header)
    {
        var lines = output.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        var start = Array.FindIndex(lines, line => line.StartsWith(header, StringComparison.Ordinal));

        if (start < 0)
        {
            return null;
        }

        var section = lines.Skip(start + 1)
                           .TakeWhile(line => line.Length == 0 || line.StartsWith(' '))
                           .Prepend(lines[start]);

        return string.Join('\n', section).TrimEnd('\n');
    }

    /// <summary>
    /// Gets the first lines of a section
    /// </summary>
    /// <param name="section">The section</param>
    /// <param name="count">Number of lines</param>
    /// <returns>The lines, joined with line feeds</returns>
    private static string GetFirstLines(string section, int count)
    {
        Assert.IsNotNull(section);

        return string.Join('\n', section.Split('\n').Take(count));
    }

    /// <summary>
    /// Runs the command and captures its exit code and both streams
    /// </summary>
    /// <param name="arguments">Command arguments</param>
    /// <returns>The exit code, the standard output, and the standard error</returns>
    private async Task<(int ExitCode, string Output, string Error)> RunAsync(string[] arguments)
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var exitCode = await TriviaFreeCommand.ExecuteAsync(arguments, output, error, TestContext.CancellationToken);

        return (exitCode, output.ToString(), error.ToString());
    }

    #endregion // Methods
}