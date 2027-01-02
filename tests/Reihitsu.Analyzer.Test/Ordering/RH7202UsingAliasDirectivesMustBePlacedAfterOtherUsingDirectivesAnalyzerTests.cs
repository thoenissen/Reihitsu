using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Ordering;

/// <summary>
/// Test methods for <see cref="RH7202UsingAliasDirectivesMustBePlacedAfterOtherUsingDirectivesAnalyzer"/> and <see cref="RH7202UsingAliasDirectivesMustBePlacedAfterOtherUsingDirectivesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH7202UsingAliasDirectivesMustBePlacedAfterOtherUsingDirectivesAnalyzerTests : BatchCodeFixTestsBase<RH7202UsingAliasDirectivesMustBePlacedAfterOtherUsingDirectivesAnalyzer, RH7202UsingAliasDirectivesMustBePlacedAfterOtherUsingDirectivesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying alias usings are reported and fixed when they appear before regular usings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7202-001")]
    [Requirement("RH7202-003")]
    [Requirement("RH7202-004")]
    public async Task AliasUsingsAreReportedAndFixedWhenTheyAppearBeforeRegularUsings()
    {
        const string testCode = """
                                using {|#0:TextAlias|} = System.String;
                                using Alpha;

                                namespace Alpha
                                {
                                    public class Helper
                                    {
                                    }
                                }

                                public class TestClass
                                {
                                }
                                """;

        const string fixedCode = """
                                 using Alpha;
                                 
                                 using TextAlias = System.String;

                                 namespace Alpha
                                 {
                                     public class Helper
                                     {
                                     }
                                 }

                                 public class TestClass
                                 {
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     Diagnostics(RH7202UsingAliasDirectivesMustBePlacedAfterOtherUsingDirectivesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a block whose excluded conditional group lies between two directives is reported as the build compiles it,
    /// without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7202-001")]
    [Requirement("RH7202-004")]
    [Requirement("SHARED-USING-009")]
    public async Task DisabledConditionalUsingBlockIsReportedWithoutCodeFix()
    {
        const string testCode = """
                                using {|RH7202:TextAlias|} = System.String;
                                #if FEATURE
                                using System.Text;
                                #endif
                                using System;
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies that every alias directive above a regular directive is reported on its alias name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7202-001")]
    [Requirement("RH7202-003")]
    public async Task EveryAliasAboveARegularDirectiveIsReportedOnItsAliasName()
    {
        const string testCode = """
                                using {|RH7202:A|} = System.Text;
                                using {|RH7202:B|} = System.IO;
                                using System;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a global alias is not compared with a local regular directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7202-001")]
    [Requirement("SHARED-USING-002")]
    public async Task GlobalAliasIsNotComparedWithALocalDirective()
    {
        const string testCode = """
                                global using A = System.Text;
                                using System;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the specification example: a block containing a preprocessor directive is reported in a build that does not
    /// define the conditional symbol, without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7202-001")]
    [Requirement("RH7202-004")]
    [Requirement("SHARED-USING-009")]
    public async Task BlockWithPreprocessorDirectiveIsReportedWithoutCodeFix()
    {
        const string testCode = """
                                using {|RH7202:A|} = System.Text;
                                #if DEBUG
                                using System.Diagnostics;
                                #endif
                                using System;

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
    [Requirement("RH7202-001")]
    [Requirement("RH7202-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task BlockWithADirectiveNextToSkippedTextIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                using {|RH7202:A|} = System.Text;
                                #pragma foo
                                )
                                using System;

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode.Replace("\r\n", "\n").Replace("\n", endOfLine));
    }

    /// <summary>
    /// Verifies that a block holding a <c>#region</c> directive is reported, without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7202-001")]
    [Requirement("RH7202-004")]
    [Requirement("SHARED-USING-009")]
    public async Task BlockWithRegionDirectiveIsReportedWithoutCodeFix()
    {
        const string testCode = """
                                using {|RH7202:A|} = System.Text;
                                #region Imports
                                using System;
                                #endregion

                                class C
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies that an alias followed only by static and alias directives is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7202-002")]
    public async Task AliasFollowedOnlyByStaticDirectivesIsNotReported()
    {
        const string testCode = """
                                using System;
                                using A = System.Text;
                                using static System.Math;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the code fix organizes the whole using block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7202-004")]
    [Requirement("SHARED-USING-003")]
    public async Task CodeFixOrganizesTheWholeBlock()
    {
        const string testCode = """
                                using {|RH7202:A|} = System.Text;
                                using System;

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 using A = System.Text;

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
    [Requirement("RH7202-004")]
    public async Task CodeFixLeavesTheCodeAfterTheBlockUnchanged()
    {
        const string testCode = """
                                using {|RH7202:A|} = System.Text;
                                using System;

                                class C
                                {
                                    void M( ) {   }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 using A = System.Text;

                                 class C
                                 {
                                     void M( ) {   }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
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
                                using {|RH7202:TextAlias|} = System.String;
                                using Alpha;

                                namespace Alpha
                                {
                                    public class Helper
                                    {
                                    }
                                }

                                public class TestClass
                                {
                                }
                                """;

        const string fixedCode = """
                                 /*
                                 # Header
                                 */
                                 using Alpha;

                                 using TextAlias = System.String;

                                 namespace Alpha
                                 {
                                     public class Helper
                                     {
                                     }
                                 }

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
    [Requirement("RH7202-004")]
    [Requirement("SHARED-USING-012")]
    [Requirement("SHARED-FIX-008")]
    [DataRow("\n", "\r\n")]
    [DataRow("\r\n", "\n")]
    public async Task BlockWithAnotherLineEndingIsReportedWithoutCodeFix(string endOfLine, string markedEndOfLine)
    {
        const string testCode = """
                                using {|RH7202:TextAlias|} = System.String;¶
                                using Alpha;

                                namespace Alpha
                                {
                                    public class Helper
                                    {
                                    }
                                }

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
    [Requirement("RH7202-004")]
    [Requirement("FMT-USING-011")]
    public async Task CodeFixKeepsNamespaceIndentationBelowAHeader()
    {
        const string testCode = """
                                namespace N
                                {
                                    // Header
                                    using {|RH7202:A|} = System.Text;
                                    using System;

                                    class C
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace N
                                 {
                                     // Header
                                     using System;

                                     using A = System.Text;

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
    [Requirement("RH7202-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task BlockLedByANullableDirectiveIsFixedWithTheDirectiveAtTheTop(string endOfLine)
    {
        const string testCode = """
                                #nullable enable
                                using {|RH7202:A|} = System.Text;
                                using System;

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 #nullable enable
                                 using System;

                                 using A = System.Text;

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
                                using {|#0:IntAlias|} = System.Int32;
                                using {|#1:TextAlias|} = System.String;
                                using Alpha;

                                namespace Alpha
                                {
                                    public class Helper
                                    {
                                    }
                                }

                                public class TestClass
                                {
                                }
                                """;

        const string fixedCode = """
                                 using Alpha;

                                 using IntAlias = System.Int32;
                                 using TextAlias = System.String;

                                 namespace Alpha
                                 {
                                     public class Helper
                                     {
                                     }
                                 }

                                 public class TestClass
                                 {
                                 }
                                 """;

        // Both aliases precede the same regular using, and each fix reorganizes the whole compilation-unit using
        // list, so the two text changes cover the identical span and the surviving one already clears both
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH7202UsingAliasDirectivesMustBePlacedAfterOtherUsingDirectivesAnalyzer.DiagnosticId,
                                              MessageFormat,
                                              2));
    }

    #endregion // BatchCodeFixTestsBase
}