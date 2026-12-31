using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Ordering;

/// <summary>
/// Test methods for <see cref="RH7206UsingStaticDirectivesMustBeOrderedAlphabeticallyAnalyzer"/> and <see cref="RH7206UsingStaticDirectivesMustBeOrderedAlphabeticallyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH7206UsingStaticDirectivesMustBeOrderedAlphabeticallyAnalyzerTests : BatchCodeFixTestsBase<RH7206UsingStaticDirectivesMustBeOrderedAlphabeticallyAnalyzer, RH7206UsingStaticDirectivesMustBeOrderedAlphabeticallyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying static usings are reported and fixed when they are not alphabetically ordered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-001")]
    [Requirement("RH7206-003")]
    [Requirement("RH7206-004")]
    public async Task StaticUsingsAreReportedAndFixedWhenTheyAreNotAlphabeticallyOrdered()
    {
        const string testCode = """
                                using static System.Math;
                                using static {|#0:System.Console|};

                                public class TestClass
                                {
                                }
                                """;

        const string fixedCode = """
                                 using static System.Console;
                                 using static System.Math;

                                 public class TestClass
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH7206UsingStaticDirectivesMustBeOrderedAlphabeticallyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that static imports in ordinal-distinct roots are not compared across their group boundary
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-002")]
    [Requirement("SHARED-USING-004")]
    public async Task OrdinalDistinctStaticRootGroupsDoNotProduceCrossGroupDiagnostics()
    {
        const string testCode = """
                                using static SYSTEM.Alpha;
                                using static SYSTEM.Zulu;

                                using static system.Bravo;

                                namespace SYSTEM
                                {
                                    public class Alpha;
                                    public class Zulu;
                                }

                                namespace system
                                {
                                    public class Bravo;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a block whose excluded conditional group lies between two directives is reported as the build compiles it,
    /// without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-001")]
    [Requirement("RH7206-004")]
    [Requirement("SHARED-USING-009")]
    public async Task DisabledConditionalUsingBlockIsReportedWithoutCodeFix()
    {
        const string testCode = """
                                using static System.String;
                                #if FEATURE
                                using static System.Console;
                                #endif
                                using static {|RH7206:System.Math|};
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies that every static directive sorted before the static directive of its group directly above it is reported on its type name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-001")]
    [Requirement("RH7206-003")]
    public async Task EveryStaticDirectiveSortedBeforeItsNeighborIsReportedOnItsTypeName()
    {
        const string testCode = """
                                using static System.Math;
                                using static {|RH7206:System.Console|};

                                using static Microsoft.CodeAnalysis.CSharp.SyntaxFacts;
                                using static {|RH7206:Microsoft.CodeAnalysis.CSharp.SyntaxFactory|};

                                class C
                                {
                                }
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies the specification example: a block containing a preprocessor directive is reported in a build that does not
    /// define the conditional symbol, without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-001")]
    [Requirement("RH7206-004")]
    [Requirement("SHARED-USING-009")]
    public async Task BlockWithPreprocessorDirectiveIsReportedWithoutCodeFix()
    {
        const string testCode = """
                                using static System.Math;
                                #if DEBUG
                                using System.Diagnostics;
                                #endif
                                using static {|RH7206:System.Console|};

                                class C
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies that a block with a directive that the parser keeps with skipped text behind one of its directives is reported, without a code fix
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-001")]
    [Requirement("RH7206-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task BlockWithADirectiveNextToSkippedTextIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                using static System.Math;
                                #pragma foo
                                )
                                using static {|RH7206:System.Console|};

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode.Replace("\r\n", "\n").Replace("\n", endOfLine));
    }

    /// <summary>
    /// Verifies that a static directive inside a conditional group is compared with the earlier static directives of its block
    /// in a build that defines the symbol, and reported without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-001")]
    [Requirement("RH7206-004")]
    [Requirement("SHARED-USING-009")]
    public async Task CompiledConditionalStaticDirectiveIsReportedWithoutCodeFix()
    {
        const string testCode = """
                                using static System.Math;
                                #if DEBUG
                                using static {|RH7206:System.Console|};
                                #endif

                                class C
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode, null, "DEBUG");
    }

    /// <summary>
    /// Verifies that a static directive of another group and alias directives are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-002")]
    [Requirement("SHARED-USING-004")]
    public async Task StaticDirectivesOfOtherGroupsAndOtherKindsAreNotReported()
    {
        const string testCode = """
                                using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;
                                using static System.Console;

                                using B = System.Text;
                                using A = System.IO;

                                class C
                                {
                                }
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the code fix organizes the whole using block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-004")]
    public async Task CodeFixOrganizesTheWholeBlock()
    {
        const string testCode = """
                                using static System.Math;
                                using static {|RH7206:System.Console|};

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 using static System.Console;
                                 using static System.Math;

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the code fix leaves the code after the using block unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-004")]
    public async Task CodeFixLeavesTheCodeAfterTheBlockUnchanged()
    {
        const string testCode = """
                                using static System.Math;
                                using static {|RH7206:System.Console|};

                                class C
                                {
                                    void M( ) {   }
                                }
                                """;

        const string fixedCode = """
                                 using static System.Console;
                                 using static System.Math;

                                 class C
                                 {
                                     void M( ) {   }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a static directive is compared with an earlier static directive of its group across a static
    /// directive of another root
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-001")]
    public async Task StaticDirectiveIsComparedWithAnEarlierOneOfItsGroupAcrossAStaticDirectiveOfAnotherRoot()
    {
        const string testCode = """
                                using static Microsoft.CodeAnalysis.CSharp.SyntaxFacts;
                                using static Reihitsu.Core.CasingUtilities;
                                using static {|RH7206:Microsoft.CodeAnalysis.CSharp.SyntaxFactory|};

                                class C
                                {
                                }
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the code fix organizes a block whose static directive is out of order with an earlier one of its
    /// group across a static directive of another root, in one pass
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-001")]
    [Requirement("RH7206-004")]
    public async Task CodeFixOrganizesABlockOutOfOrderAcrossAStaticDirectiveOfAnotherRoot()
    {
        const string testCode = """
                                using static Microsoft.CodeAnalysis.CSharp.SyntaxFacts;
                                using static Reihitsu.Core.CasingUtilities;
                                using static {|RH7206:Microsoft.CodeAnalysis.CSharp.SyntaxFactory|};

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;
                                 using static Microsoft.CodeAnalysis.CSharp.SyntaxFacts;

                                 using static Reihitsu.Core.CasingUtilities;

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a static directive is compared with every earlier static directive of its group, not only with the
    /// one directly above it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-001")]
    public async Task StaticDirectiveIsComparedWithEveryEarlierOneOfItsGroup()
    {
        const string testCode = """
                                using static System.Math;
                                using static {|RH7206:System.Console|};
                                using static {|RH7206:System.Convert|};

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a static directive of the global section is compared with an earlier one of its group across a
    /// static directive of another root
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-001")]
    [Requirement("SHARED-USING-002")]
    public async Task GlobalStaticDirectiveIsComparedWithAnEarlierOneOfItsGroupAcrossAnotherRoot()
    {
        const string testCode = """
                                global using static Microsoft.CodeAnalysis.CSharp.SyntaxFacts;
                                global using static Reihitsu.Core.CasingUtilities;
                                global using static {|RH7206:Microsoft.CodeAnalysis.CSharp.SyntaxFactory|};

                                class C
                                {
                                }
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that static directives of one group in order are not reported across a static directive of another root
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-002")]
    public async Task OrderedStaticDirectivesOfAGroupAreNotReportedAcrossAnotherRoot()
    {
        const string testCode = """
                                using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;
                                using static Reihitsu.Core.CasingUtilities;
                                using static Microsoft.CodeAnalysis.CSharp.SyntaxFacts;

                                class C
                                {
                                }
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a static directive whose type name holds whitespace between its tokens is grouped and sorted by its
    /// value
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-001")]
    public async Task StaticDirectiveWithWhitespaceInItsTypeNameIsComparedByItsValue()
    {
        const string testCode = """
                                using static System . Math;
                                using static {|RH7206:System.Console|};

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a static directive whose type name has a verbatim prefix is grouped and sorted by its value
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-001")]
    public async Task VerbatimStaticDirectiveIsComparedByItsValue()
    {
        const string testCode = """
                                using static @System.Math;
                                using static {|RH7206:System.Console|};

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that whitespace inside a type-argument list is not part of the sort key, so <c>Comparer&lt;byte&gt;</c>
    /// is reported after <c>Comparer&lt; int &gt;</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-001")]
    public async Task TypeArgumentWhitespaceIsNotPartOfTheSortKey()
    {
        const string testCode = """
                                using static System.Collections.Generic.Comparer< int >;
                                using static {|RH7206:System.Collections.Generic.Comparer<byte>|};

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that static directives in order by their value are not reported, although the whitespace inside a
    /// type-argument list would sort them the other way by spelling
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-002")]
    public async Task StaticDirectivesInOrderByTheirValueAreNotReported()
    {
        const string testCode = """
                                using static System.Collections.Generic.Comparer<byte>;
                                using static System.Collections.Generic.Comparer< int >;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the specification example: a leading <c>global::</c> is not part of the sort key, so a static directive
    /// sorted before <c>global::System.Math</c> by its value is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-001")]
    public async Task GlobalQualifierIsNotPartOfTheSortKey()
    {
        const string testCode = """
                                using static global::System.Math;
                                using static {|RH7206:System.Console|};

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that <c>global::System.Math</c> after <c>System.Console</c> is in order by its value and is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-002")]
    public async Task GlobalQualifiedStaticDirectiveThatSortsAfterByItsValueIsNotReported()
    {
        const string testCode = """
                                using static System.Console;
                                using static global::System.Math;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a line that starts with <c>#</c> inside a comment before the first directive is comment text,
    /// so the block is reported and fixed
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task HashLineInCommentDoesNotPreventReportAndFix(string endOfLine)
    {
        const string testCode = """
                                /*
                                # Header
                                */
                                using static System.Math;
                                using static {|RH7206:System.Console|};

                                public class TestClass
                                {
                                }
                                """;

        const string fixedCode = """
                                 /*
                                 # Header
                                 */
                                 using static System.Console;
                                 using static System.Math;

                                 public class TestClass
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that no code fix is offered for a block that holds another line break than the document's line ending
    /// </summary>
    /// <param name="endOfLine">Line ending of the document</param>
    /// <param name="markedEndOfLine">Line break behind the first directive</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-004")]
    [Requirement("SHARED-USING-012")]
    [Requirement("SHARED-FIX-008")]
    [DataRow("\n", "\r\n")]
    [DataRow("\r\n", "\n")]
    public async Task BlockWithAnotherLineEndingIsReportedWithoutCodeFix(string endOfLine, string markedEndOfLine)
    {
        const string testCode = """
                                using static System.Math;¶
                                using static {|RH7206:System.Console|};

                                public class TestClass
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(WriteMarkedEndOfLines(testCode, endOfLine, markedEndOfLine));
    }

    /// <summary>
    /// Verifies that the fix keeps the indentation of a namespace with a body when a header without a blank line stands above
    /// the first directive and that directive moves away from the top
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-004")]
    [Requirement("FMT-USING-011")]
    public async Task CodeFixKeepsNamespaceIndentationBelowAHeader()
    {
        const string testCode = """
                                namespace N
                                {
                                    // Header
                                    using static System.Math;
                                    using static {|RH7206:System.Console|};

                                    class C
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace N
                                 {
                                     // Header
                                     using static System.Console;
                                     using static System.Math;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: a block with a preprocessor directive in front of its first directive is fixed, with the directive at the top
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7206-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task BlockLedByANullableDirectiveIsFixedWithTheDirectiveAtTheTop(string endOfLine)
    {
        const string testCode = """
                                #nullable enable
                                using static System.Math;
                                using static {|RH7206:System.Console|};

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 #nullable enable
                                 using static System.Console;
                                 using static System.Math;

                                 class C
                                 {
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
                                using static System.String;
                                using static {|#0:System.Math|};
                                using static {|#1:System.Console|};

                                public class TestClass
                                {
                                }
                                """;

        const string fixedCode = """
                                 using static System.Console;
                                 using static System.Math;
                                 using static System.String;

                                 public class TestClass
                                 {
                                 }
                                 """;

        // All three static directives share the System root group, so each one is compared against every
        // earlier one of the group and two of them are reported. Both fixes reorganize the same using list, so
        // their text changes cover the identical span and the surviving one already clears both
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH7206UsingStaticDirectivesMustBeOrderedAlphabeticallyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}