using System;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

namespace Reihitsu.Analyzer.Test.Ordering;

/// <summary>
/// Test methods for <see cref="RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzer"/> and <see cref="RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzerTests : BatchCodeFixTestsBase<RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzer, RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying regular usings are reported and fixed when they are not alphabetically ordered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-003")]
    [Requirement("RH7203-004")]
    public async Task RegularUsingsAreReportedAndFixedWhenTheyAreNotAlphabeticallyOrdered()
    {
        const string testCode = """
                                using System.Linq;
                                using {|#0:System.Collections.Generic|};

                                public class TestClass
                                {
                                }
                                """;

        const string fixedCode = """
                                 using System.Collections.Generic;
                                 using System.Linq;

                                 public class TestClass
                                 {
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     Diagnostics(RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that System namespace usings stay isolated from other groups
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task SystemNamespaceUsingsDoNotProduceDiagnosticsWhenSorted()
    {
        const string testCode = """
                                using System.Collections.Generic;
                                using System.Linq;
                                using System.Threading;
                                using System.Threading.Tasks;

                                using TestNamespace;
                                using TestNamespace.Subnamespace;

                                namespace TestNamespace
                                {
                                    public class Helper
                                    {
                                    }
                                }

                                namespace TestNamespace.Subnamespace
                                {
                                    public class NestedHelper
                                    {
                                    }
                                }

                                public class TestClass
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a sorted System group followed by a sorted Microsoft group does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-002")]
    public async Task SystemAndMicrosoftGroupsDoNotProduceDiagnosticsWhenIndividuallySorted()
    {
        const string testCode = """
                                using System.Collections.Immutable;
                                using System.Threading;
                                using System.Threading.Tasks;

                                using Microsoft.CodeAnalysis;
                                using Microsoft.CodeAnalysis.CodeActions;
                                using Microsoft.CodeAnalysis.CodeFixes;
                                using Microsoft.CodeAnalysis.CSharp;

                                namespace Microsoft.CodeAnalysis
                                {
                                    public class Placeholder
                                    {
                                    }
                                }

                                namespace Microsoft.CodeAnalysis.CodeActions
                                {
                                    public class Placeholder
                                    {
                                    }
                                }

                                namespace Microsoft.CodeAnalysis.CodeFixes
                                {
                                    public class Placeholder
                                    {
                                    }
                                }

                                namespace Microsoft.CodeAnalysis.CSharp
                                {
                                    public class Placeholder
                                    {
                                    }
                                }

                                namespace Reihitsu.Analyzer.Base
                                {
                                    public class TestClass
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that Microsoft usings are fixed without disturbing the sorted System group
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    public async Task MicrosoftUsingsAreFixedWithoutMovingSortedSystemGroup()
    {
        const string testCode = """
                                using System.Collections.Immutable;
                                using System.Threading;
                                using System.Threading.Tasks;

                                using Microsoft.CodeAnalysis.CSharp;
                                using {|#0:Microsoft.CodeAnalysis|};
                                using {|#1:Microsoft.CodeAnalysis.CodeActions|};
                                using {|#2:Microsoft.CodeAnalysis.CodeFixes|};

                                namespace Microsoft.CodeAnalysis
                                {
                                    public class Placeholder
                                    {
                                    }
                                }

                                namespace Microsoft.CodeAnalysis.CodeActions
                                {
                                    public class Placeholder
                                    {
                                    }
                                }

                                namespace Microsoft.CodeAnalysis.CodeFixes
                                {
                                    public class Placeholder
                                    {
                                    }
                                }

                                namespace Microsoft.CodeAnalysis.CSharp
                                {
                                    public class Placeholder
                                    {
                                    }
                                }

                                namespace Reihitsu.Analyzer.Base
                                {
                                    public class TestClass
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System.Collections.Immutable;
                                 using System.Threading;
                                 using System.Threading.Tasks;

                                 using Microsoft.CodeAnalysis;
                                 using Microsoft.CodeAnalysis.CodeActions;
                                 using Microsoft.CodeAnalysis.CodeFixes;
                                 using Microsoft.CodeAnalysis.CSharp;

                                 namespace Microsoft.CodeAnalysis
                                 {
                                     public class Placeholder
                                     {
                                     }
                                 }

                                 namespace Microsoft.CodeAnalysis.CodeActions
                                 {
                                     public class Placeholder
                                     {
                                     }
                                 }

                                 namespace Microsoft.CodeAnalysis.CodeFixes
                                 {
                                     public class Placeholder
                                     {
                                     }
                                 }

                                 namespace Microsoft.CodeAnalysis.CSharp
                                 {
                                     public class Placeholder
                                     {
                                     }
                                 }

                                 namespace Reihitsu.Analyzer.Base
                                 {
                                     public class TestClass
                                     {
                                     }
                                 }
                                 """;

        // Microsoft.CodeAnalysis.CodeActions and Microsoft.CodeAnalysis.CodeFixes sort before the earlier
        // Microsoft.CodeAnalysis.CSharp of their group, so they are reported although the directive right before each sorts lower
        await Verify(testCode,
                     fixedCode,
                     Diagnostics(RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that member names in a following ordinal-distinct root cannot create a cross-group diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-002")]
    [Requirement("SHARED-USING-004")]
    public async Task OrdinalDistinctRootGroupsDoNotProduceCrossGroupDiagnostics()
    {
        const string testCode = """
                                using SYSTEM.Alpha;
                                using SYSTEM.Zulu;

                                using system.Bravo;

                                namespace SYSTEM.Alpha
                                {
                                    public class Placeholder;
                                }

                                namespace SYSTEM.Zulu
                                {
                                    public class Placeholder;
                                }

                                namespace system.Bravo
                                {
                                    public class Placeholder;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the shared using-ordering code fix does not format the following type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    public async Task CodeFixDoesNotFormatFollowingType()
    {
        const string testCode = """
                                using System.Linq;
                                using {|#0:System.Collections.Generic|};

                                public class TestClass
                                {
                                    public int Count()
                                    {
                                        var values = new List<int>();
                                        return values.Count;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Collections.Generic;
                                 using System.Linq;

                                 public class TestClass
                                 {
                                     public int Count()
                                     {
                                         var values = new List<int>();
                                         return values.Count;
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     Diagnostics(RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a file-header banner above the original first using directive stays at the top of
    /// the scope when the code fix demotes that directive, instead of moving into the middle of the
    /// using block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task CodeFixKeepsBannerAtTopWhenFirstUsingIsDemoted()
    {
        const string testCode = """
                                // Copyright (c) Example Corp. All rights reserved.

                                using System.Linq;
                                using {|#0:System.Collections.Generic|};

                                public class TestClass
                                {
                                }
                                """;

        const string fixedCode = """
                                 // Copyright (c) Example Corp. All rights reserved.

                                 using System.Collections.Generic;
                                 using System.Linq;

                                 public class TestClass
                                 {
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     Diagnostics(RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a block whose excluded conditional group lies between two directives is reported as the build compiles it,
    /// without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    public async Task DisabledConditionalUsingBlockIsReportedWithoutCodeFix()
    {
        const string testCode = """
                                using System.Text;
                                #if FEATURE
                                using System.Web;
                                #endif
                                using {|RH7203:System|};
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the separator between two same-group reordered usings is preserved when the using block is
    /// the only content in the file (no following declaration)
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task UsingOnlyFileSameGroupReorderKeepsNewlineSeparator()
    {
        const string testCode = """
                                using System.Linq;
                                using {|#0:System.Collections.Generic|};
                                """;

        const string fixedCode = """
                                 using System.Collections.Generic;
                                 using System.Linq;
                                 """;

        await Verify(testCode,
                     fixedCode,
                     Diagnostics(RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the code-fix example of FMT-USING-003: the fix keeps the file attribute list that shares a line with the block's
    /// last directive behind the block's new last directive, and starts no line in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-003")]
    public async Task CodeFixKeepsAttributeListBehindTheBlocksEnding()
    {
        const string testCode = """
                                using System.Text;
                                using {|#0:System|};[assembly: CLSCompliant(true)]

                                public class TestClass
                                {
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Text;[assembly: CLSCompliant(true)]

                                 public class TestClass
                                 {
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     Diagnostics(RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that every regular directive sorted before the directive of its group directly above it is reported on its name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-003")]
    public async Task EveryDirectiveSortedBeforeItsNeighborIsReportedOnItsName()
    {
        const string testCode = """
                                using System.Linq;
                                using {|RH7203:System|};
                                using Microsoft.CodeAnalysis.CSharp;
                                using {|RH7203:Microsoft.CodeAnalysis|};

                                class C
                                {
                                }
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the order within a group ignores case
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("SHARED-USING-007")]
    public async Task CaseDoesNotDecideTheOrder()
    {
        const string testCode = """
                                using System.Xml;
                                using {|RH7203:System.collections|};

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
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    public async Task BlockWithPreprocessorDirectiveIsReportedWithoutCodeFix()
    {
        const string testCode = """
                                using System.Linq;
                                #if DEBUG
                                using System.Diagnostics;
                                #endif
                                using {|RH7203:System|};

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
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task BlockWithADirectiveNextToSkippedTextIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                using System.Linq;
                                #pragma foo
                                )
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode.Replace("\r\n", "\n").Replace("\n", endOfLine));
    }

    /// <summary>
    /// Verifies the other side: a block is reported and fixed where the directive and the skipped text belong to the token in front of the block
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task BlockBehindSkippedTextIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                namespace N;
                                #pragma foo
                                )
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;
        const string fixedCode = """
                                 namespace N;
                                 #pragma foo
                                 )
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: in a build that defines the conditional symbol, the compiled directive inside the
    /// conditional group is compared with the earlier directives of the block as well, and both are reported without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    public async Task BlockWithCompiledConditionalGroupIsReportedWithoutCodeFix()
    {
        const string testCode = """
                                using System.Linq;
                                #if DEBUG
                                using {|RH7203:System.Diagnostics|};
                                #endif
                                using {|RH7203:System|};

                                class C
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode, null, "DEBUG");
    }

    /// <summary>
    /// Verifies the specification example: a <c>#nullable</c> directive in front of the first directive does not make the block unsafe, so it is reported and the code fix reorders it with the directive at the top
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task BlockLedByANullableDirectiveIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                #nullable enable
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 #nullable enable
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a block of a namespace with a body that holds a preprocessor directive is reported without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    public async Task BlockOfANamespaceWithPreprocessorDirectiveIsReportedWithoutCodeFix()
    {
        const string testCode = """
                                namespace N
                                {
                                    using System.Linq;
                                #if DEBUG
                                    using System.Diagnostics;
                                #endif
                                    using {|RH7203:System|};

                                    class C
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies that a block of a file-scoped namespace that holds a preprocessor directive is reported without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    public async Task BlockOfAFileScopedNamespaceWithPreprocessorDirectiveIsReportedWithoutCodeFix()
    {
        const string testCode = """
                                namespace N;

                                using System.Linq;
                                #region Imports
                                using {|RH7203:System|};
                                #endregion

                                class C
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies that the global section of a block whose local section holds a preprocessor directive is reported as well,
    /// both sections without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-002")]
    [Requirement("SHARED-USING-009")]
    public async Task GlobalSectionOfABlockWithPreprocessorDirectiveIsReportedWithoutCodeFix()
    {
        const string testCode = """
                                global using System.Linq;
                                global using {|RH7203:System|};
                                using System.Text;
                                #if DEBUG
                                using System.Diagnostics;
                                #endif
                                using {|RH7203:System.IO|};

                                class C
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies that the code fix for a block led by a <c>#nullable</c> directive lays the block out as the formatter does
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    public async Task CodeFixOfABlockLedByANullableDirectiveMatchesTheFormatter()
    {
        const string testCode = """
                                #nullable enable
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyCodeFixMatchesFormatter(testCode);
    }

    /// <summary>
    /// Verifies that a blank line behind a header directive stays behind it at the top of the fixed block
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task BlockLedByANullableDirectiveAndABlankLineIsFixed(string endOfLine)
    {
        const string testCode = """
                                #nullable enable

                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 #nullable enable

                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>#pragma warning disable</c> directive in front of the first directive does not keep the code fix away, and stays at the top
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task BlockLedByAPragmaDirectiveIsFixed(string endOfLine)
    {
        const string testCode = """
                                #pragma warning disable CS0105
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 #pragma warning disable CS0105
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>#define</c> directive in front of the first directive does not keep the code fix away, and stays in front of the file's first token
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task BlockLedByADefineDirectiveIsFixed(string endOfLine)
    {
        const string testCode = """
                                #define TRACE_X
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 #define TRACE_X
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's region case: a <c>#region</c> in front of the block does not keep the code fix away, and the fix keeps the region as written, directly above and below the block
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task BlockOpenedByARegionIsFixedWithTheRegionAsWritten(string endOfLine)
    {
        const string testCode = """
                                #region Usings
                                using System.Linq;
                                using {|RH7203:System|};
                                #endregion

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 #region Usings
                                 using System;
                                 using System.Linq;
                                 #endregion

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's case of a comment header above a directive: the header, its blank line, and the directive stay at the top of the fixed block
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentHeaderAboveAHeaderDirectiveStaysAtTheTop(string endOfLine)
    {
        const string testCode = """
                                // Header

                                #nullable enable
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 // Header

                                 #nullable enable
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's case of a comment directly below a header directive: the comment stays at the top with the directive, and no blank line is added
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentDirectlyBelowAHeaderDirectiveStaysAtTheTop(string endOfLine)
    {
        const string testCode = """
                                #nullable enable
                                // About Linq
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 #nullable enable
                                 // About Linq
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's case of a comment behind a blank line below a header directive: the directive, the blank line, and the comment stay at the top
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentBehindABlankLineBelowAHeaderDirectiveStaysAtTheTop(string endOfLine)
    {
        const string testCode = """
                                #nullable enable

                                // About Linq
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 #nullable enable

                                 // About Linq
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a copyright header, a blank line, and two directives stay at the top of the fixed block, and that a directive behind the block stays behind it
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CopyrightHeaderAndTwoDirectivesStayAtTheTopOfTheFixedBlock(string endOfLine)
    {
        const string testCode = """
                                // <copyright file="C.cs">
                                // Header
                                // </copyright>

                                #nullable enable
                                #pragma warning disable CS0105
                                using System.Linq;
                                using {|RH7203:System|};
                                #pragma warning restore CS0105

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 // <copyright file="C.cs">
                                 // Header
                                 // </copyright>

                                 #nullable enable
                                 #pragma warning disable CS0105
                                 using System;
                                 using System.Linq;
                                 #pragma warning restore CS0105

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a header directive in front of the block of a namespace with a body does not keep the code fix away; the directive stays at the top as written and the directives keep the namespace's indentation
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task HeaderDirectiveOfANamespaceWithABodyIsFixed(string endOfLine)
    {
        const string testCode = """
                                namespace N
                                {
                                    #nullable enable
                                    using System.Linq;
                                    using {|RH7203:System|};

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace N
                                 {
                                     #nullable enable
                                     using System;
                                     using System.Linq;

                                     class C
                                     {
                                         int x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a header directive in front of the block of a file-scoped namespace does not keep the code fix away
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task HeaderDirectiveOfAFileScopedNamespaceIsFixed(string endOfLine)
    {
        const string testCode = """
                                namespace N;

                                #nullable enable
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 namespace N;

                                 #nullable enable
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a header directive in front of a block of global directives does not keep the code fix away
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task HeaderDirectiveInFrontOfGlobalDirectivesIsFixed(string endOfLine)
    {
        const string testCode = """
                                #nullable enable
                                global using System.Linq;
                                global using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 #nullable enable
                                 global using System;
                                 global using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a header directive does not make a block safe that also holds a directive in front of a later directive, so it is reported without a code fix
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task HeaderDirectiveWithADirectiveInFrontOfALaterDirectiveIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                #nullable enable
                                using System.Linq;
                                #pragma warning disable CS0105
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a directive between the tokens of the block's first directive makes the block unsafe, so it is reported without a code fix
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task PragmaBetweenTokensOfTheFirstDirectiveIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                using
                                #pragma warning disable CS0105
                                    System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a header directive does not make a block safe that also holds a directive between the tokens of its first directive
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task HeaderDirectiveWithPragmaBetweenTokensOfTheFirstDirectiveIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                #nullable enable
                                using
                                #pragma warning disable CS0105
                                    System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: in a build that does not define the symbol, a conditional group in front of the block makes it unsafe, so it is reported without a code fix
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ConditionalGroupInFrontOfTheBlockIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                #if DEBUG
                                using System.Diagnostics;
                                #endif
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: in a build that defines the symbol, the conditional group's directive is the block's first directive and its <c>#endif</c> stands between two directives, so the block is reported without a code fix
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ConditionalGroupInFrontOfTheBlockIsReportedWithoutCodeFixInABuildThatCompilesIt(string endOfLine)
    {
        const string testCode = """
                                #if DEBUG
                                using System.Diagnostics;
                                #endif
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), null, "DEBUG");
    }

    /// <summary>
    /// Verifies the specification example: an <c>#if</c> in front of the block whose <c>#endif</c> stands behind it makes the block unsafe, so it is reported without a code fix
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ConditionalGroupEnclosingTheBlockIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                #if !LEGACY
                                using System.Linq;
                                using {|RH7203:System|};
                                #endif

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a conditional group in front of the block makes it unsafe also when a non-conditional directive stands in front of the group
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task HeaderDirectiveInFrontOfAConditionalGroupInFrontOfTheBlockIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                #nullable enable
                                #if DEBUG
                                using System.Diagnostics;
                                #endif
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that fixing a document whose compilation-unit block is led by a header directive and whose namespace block holds a directive between its directives organizes only the compilation-unit block, one diagnostic at a time and with Fix All, while the diagnostic of the other block stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    public async Task FixAllOrganizesTheHeaderDirectiveBlockAndKeepsTheBlockWithADirectiveBetweenItsDirectives()
    {
        const string testCode = """
                                #nullable enable
                                using System.Linq;
                                using {|RH7203:System|};

                                namespace N
                                {
                                    using System.Text;
                                #pragma warning disable CS0105
                                    using {|RH7203:System.IO|};

                                    class C
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 #nullable enable
                                 using System;
                                 using System.Linq;

                                 namespace N
                                 {
                                     using System.Text;
                                 #pragma warning disable CS0105
                                     using {|RH7203:System.IO|};

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;

                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies that Fix All organizes a compilation-unit block and a namespace block that are both led by a header directive, each with its directive at the top
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    public async Task FixAllOrganizesTwoBlocksLedByHeaderDirectives()
    {
        const string testCode = """
                                #nullable enable
                                using System.Linq;
                                using {|RH7203:System|};

                                namespace N
                                {
                                    #pragma warning disable CS0105
                                    using System.Text;
                                    using {|RH7203:System.IO|};

                                    class C
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 #nullable enable
                                 using System;
                                 using System.Linq;

                                 namespace N
                                 {
                                     #pragma warning disable CS0105
                                     using System.IO;
                                     using System.Text;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 2;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies the specification example: a preprocessor directive after the last directive belongs to the next declaration,
    /// so the block is reported and the code fix reorders it
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task DirectiveAfterTheBlockDoesNotPreventReportAndFix(string endOfLine)
    {
        const string testCode = """
                                using System.Linq;
                                using {|RH7203:System|};
                                #if DEBUG
                                class D
                                {
                                    int y;
                                }
                                #endif

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Linq;
                                 #if DEBUG
                                 class D
                                 {
                                     int y;
                                 }
                                 #endif

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that fixing a document whose compilation-unit block holds a preprocessor directive and whose namespace block
    /// does not organizes only the namespace block, one diagnostic at a time and with Fix All, while the diagnostic of the
    /// other block stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    public async Task FixAllOrganizesOnlyTheBlockWithoutPreprocessorDirective()
    {
        const string testCode = """
                                using System.Linq;
                                #if DEBUG
                                using System.Diagnostics;
                                #endif
                                using {|RH7203:System|};

                                namespace N
                                {
                                    using System.Text;
                                    using {|RH7203:System.IO|};

                                    class C
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Linq;
                                 #if DEBUG
                                 using System.Diagnostics;
                                 #endif
                                 using {|RH7203:System|};

                                 namespace N
                                 {
                                     using System.IO;
                                     using System.Text;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;

                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies that equal keys, directives of other groups, and static and alias directives are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-002")]
    [Requirement("SHARED-USING-004")]
    [Requirement("SHARED-USING-007")]
    public async Task EqualKeysOtherGroupsAndOtherKindsAreNotReported()
    {
        const string testCode = """
                                using System.collections;
                                using System.Collections;

                                using Microsoft.B;
                                using microsoft.A;

                                using static System.Math;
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
    [Requirement("RH7203-004")]
    public async Task CodeFixOrganizesTheWholeBlock()
    {
        const string testCode = """
                                using System.Linq;
                                using {|RH7203:System|};
                                using Microsoft.CodeAnalysis.CSharp;
                                using {|RH7203:Microsoft.CodeAnalysis|};

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Linq;

                                 using Microsoft.CodeAnalysis;
                                 using Microsoft.CodeAnalysis.CSharp;

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies the specification example of a group that is not contiguous: <c>Microsoft.A</c> is compared with the
    /// earlier <c>Microsoft.B</c> of its group and reported, although a directive of the <c>System</c> group lies between
    /// them, and the code fix organizes the block in one pass
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-007")]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    public async Task DirectiveIsComparedWithAnEarlierDirectiveOfItsGroupAcrossAnotherGroup()
    {
        const string testCode = """
                                using Microsoft.B;
                                using System;
                                using {|RH7203:Microsoft.A|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 using Microsoft.A;
                                 using Microsoft.B;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies a directive is compared with an earlier directive of its group across a directive of another kind:
    /// <c>Microsoft.A</c> is reported after <c>Microsoft.B</c>, although a <see langword="using"/> <see langword="static"/>
    /// directive lies between them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-007")]
    [Requirement("RH7203-001")]
    public async Task DirectiveIsComparedWithAnEarlierDirectiveOfItsGroupAcrossAnotherKind()
    {
        const string testCode = """
                                using Microsoft.B;
                                using static System.Math;
                                using {|RH7203:Microsoft.A|};

                                class C
                                {
                                    int x;
                                }
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies directives of one group that are in order are not reported when a directive of another group lies
    /// between them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-007")]
    [Requirement("RH7203-001")]
    public async Task OrderedDirectivesOfAGroupAreNotReportedAcrossAnotherGroup()
    {
        const string testCode = """
                                using Microsoft.A;
                                using System;
                                using Microsoft.B;

                                class C
                                {
                                    int x;
                                }
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the code fix writes one blank line where several stood above a comment that leads a directive of the
    /// same group
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    public async Task CodeFixWritesOneBlankLineWhereSeveralStoodAboveCommentLeadingDirectiveOfTheSameGroup()
    {
        const string testCode = """
                                using System.Linq;
                                using {|#0:System|};



                                // About Text
                                using System.Text;

                                public class TestClass
                                {
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Linq;

                                 // About Text
                                 using System.Text;

                                 public class TestClass
                                 {
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     Diagnostics(RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix of a block in a namespace that does not start its line moves a directive onto a line of its
    /// own with the indentation of the line the block's first directive starts on, and leaves the code behind the block on its
    /// line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    public async Task CodeFixOfABlockInANamespaceThatDoesNotStartItsLineKeepsTheLineIndentation()
    {
        const string testCode = """
                                namespace A { namespace B { using System.Linq; using {|RH7203:System|}; class C { } } }
                                """;

        const string fixedCode = """
                                 namespace A { namespace B { using System;
                                 using System.Linq; class C { } } }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the code fix of a block in an indented namespace puts each directive on a line of its own at the
    /// namespace's indentation and does not format the class behind the block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    public async Task CodeFixOfANamespaceBlockPlacesSplitDirectivesAtTheScopeIndentation()
    {
        const string testCode = """
                                namespace N
                                {
                                    using System.Linq; using {|RH7203:System|};

                                    class C{ }
                                }
                                """;

        const string fixedCode = """
                                 namespace N
                                 {
                                     using System;
                                     using System.Linq;

                                     class C{ }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a directive is compared with an earlier directive of its group across a regular directive of
    /// another root
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    public async Task DirectiveIsComparedWithAnEarlierDirectiveOfItsGroupAcrossARegularDirectiveOfAnotherRoot()
    {
        const string testCode = """
                                using Microsoft.B;
                                using Alpha.X;
                                using {|RH7203:Microsoft.A|};

                                class C
                                {
                                }
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the code fix organizes a block whose directive is out of order with an earlier directive of its
    /// group across a regular directive of another root, in one pass
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    public async Task CodeFixOrganizesABlockOutOfOrderAcrossARegularDirectiveOfAnotherRoot()
    {
        const string testCode = """
                                using Microsoft.B;
                                using Alpha.X;
                                using {|RH7203:Microsoft.A|};

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 using Alpha.X;

                                 using Microsoft.A;
                                 using Microsoft.B;

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a directive is compared with every earlier directive of its group, not only with the one directly
    /// above it: <c>Microsoft.B</c> is reported after <c>Microsoft.C</c>, although <c>Microsoft.A</c> lies between them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    public async Task DirectiveIsComparedWithEveryEarlierDirectiveOfItsGroup()
    {
        const string testCode = """
                                using Microsoft.C;
                                using {|RH7203:Microsoft.A|};
                                using {|RH7203:Microsoft.B|};

                                class C
                                {
                                }
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a directive of the <c>System</c> group is compared with every earlier directive of that group
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    public async Task SystemDirectiveIsComparedWithEveryEarlierDirectiveOfTheSystemGroup()
    {
        const string testCode = """
                                using System.Text;
                                using {|RH7203:System.Collections|};
                                using {|RH7203:System.IO|};

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a directive of the global section is compared with an earlier directive of its group across a
    /// regular directive of another root
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("SHARED-USING-002")]
    public async Task GlobalDirectiveIsComparedWithAnEarlierDirectiveOfItsGroupAcrossAnotherRoot()
    {
        const string testCode = """
                                global using Microsoft.B;
                                global using Alpha.X;
                                global using {|RH7203:Microsoft.A|};

                                class C
                                {
                                }
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that directives of one group in order are not reported across a regular directive of another root
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-002")]
    public async Task OrderedDirectivesOfAGroupAreNotReportedAcrossARegularDirectiveOfAnotherRoot()
    {
        const string testCode = """
                                using Microsoft.A;
                                using Alpha.X;
                                using Microsoft.B;

                                class C
                                {
                                }
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a directive with whitespace between the tokens of its name is compared by its value
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    public async Task DirectiveWithWhitespaceInItsNameIsComparedByItsValue()
    {
        const string testCode = """
                                using System.Linq;
                                using {|RH7203:System . IO|};

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a directive written with a verbatim prefix is compared by its value
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    public async Task VerbatimDirectiveIsComparedByItsValue()
    {
        const string testCode = """
                                using System.Linq;
                                using {|RH7203:@System.IO|};

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a directive with a comment between the tokens of its name is compared by its value
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    public async Task DirectiveWithCommentInItsNameIsComparedByItsValue()
    {
        const string testCode = """
                                using System.Linq;
                                using {|RH7203:System/* x */.IO|};

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a directive whose name holds a Unicode escape is compared by its value
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    public async Task UnicodeEscapedDirectiveIsComparedByItsValue()
    {
        const string testCode = """
                                using System.Linq;
                                using {|RH7203:\u0053ystem.IO|};

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a directive whose value sorts after the one above it is not reported, although its spelling with a
    /// verbatim prefix would sort before it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-002")]
    public async Task VerbatimSegmentThatSortsAfterByItsValueIsNotReported()
    {
        const string testCode = """
                                using System.Collections;
                                using System.@Linq;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the specification example: a leading <c>global::</c> is not part of the sort key, so a directive sorted
    /// before <c>global::System.IO</c> by its value is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    public async Task GlobalQualifierIsNotPartOfTheSortKey()
    {
        const string testCode = """
                                using global::System.IO;
                                using {|RH7203:System.Collections|};

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the code fix places a directive before <c>global::System.IO</c> when its value sorts first, and
    /// keeps the spelling of the qualified directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    public async Task CodeFixPlacesADirectiveBeforeAGlobalQualifiedDirectiveThatSortsAfterIt()
    {
        const string testCode = """
                                using global::System.IO;
                                using {|#0:System.Collections|};

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 using System.Collections;
                                 using global::System.IO;

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     Diagnostics(RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: <c>global::System.IO</c> after <c>System.Collections</c> is in order by its
    /// value and is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-002")]
    public async Task GlobalQualifiedDirectiveThatSortsAfterByItsValueIsNotReported()
    {
        const string testCode = """
                                using System.Collections;
                                using global::System.IO;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the specification example: a line that starts with <c>#</c> inside a file header comment is comment text,
    /// so the block is reported and the code fix reorders it with the header kept on top
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task HashLineInFileHeaderCommentDoesNotPreventReportAndFix(string endOfLine)
    {
        const string testCode = """
                                /*
                                # Header
                                */
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 /*
                                 # Header
                                 */
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that an indented line that starts with <c>#</c> inside a comment between two directives does not prevent the
    /// report, and that the comment moves with the directive it leads
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task HashLineInCommentBetweenDirectivesDoesNotPreventReportAndFix(string endOfLine)
    {
        const string testCode = """
                                using System.Linq;
                                /*
                                    # Note
                                */
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 /*
                                     # Note
                                 */
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a line that starts with <c>#</c> inside a comment that starts behind a directive's semicolon does not
    /// prevent the report, and that the comment stays behind its directive
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task HashLineInTrailingCommentDoesNotPreventReportAndFix(string endOfLine)
    {
        const string testCode = """
                                using System.Linq; /*
                                # Note
                                */
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Linq; /*
                                 # Note
                                 */

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a line that starts with <c>#</c> inside a delimited documentation comment before the first directive
    /// does not prevent the report and the fix
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task HashLineInDelimitedDocumentationCommentDoesNotPreventReportAndFix(string endOfLine)
    {
        const string testCode = """
                                /**
                                # Header
                                */
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 /**
                                 # Header
                                 */
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a line that starts with <c>#</c> inside a comment between the tokens of a directive does not prevent the
    /// report and the fix
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task HashLineInCommentBetweenTokensOfDirectiveDoesNotPreventReportAndFix(string endOfLine)
    {
        const string testCode = """
                                using System.Linq;
                                using /*
                                # Note
                                */ {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 using /*
                                 # Note
                                 */ System;
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a line that starts with <c>#</c> inside a comment before the first directive of a block-scoped namespace
    /// does not prevent the report
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task HashLineInCommentOfBlockNamespaceDoesNotPreventReport(string endOfLine)
    {
        const string testCode = """
                                namespace N
                                {
                                    /*
                                    # Header
                                    */
                                    using System.Linq;
                                    using {|RH7203:System|};

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a line that starts with <c>#</c> inside a comment before the first directive of a file-scoped namespace
    /// does not prevent the report and the fix
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task HashLineInCommentOfFileScopedNamespaceDoesNotPreventReportAndFix(string endOfLine)
    {
        const string testCode = """
                                namespace N;

                                /*
                                # Header
                                */
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 namespace N;

                                 /*
                                 # Header
                                 */
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a commented-out conditional block of directives is comment text and does not prevent the report and the
    /// fix
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentedOutConditionalDirectivesDoNotPreventReportAndFix(string endOfLine)
    {
        const string testCode = """
                                /*
                                #if DEBUG
                                using System.Diagnostics;
                                #endif
                                */
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 /*
                                 #if DEBUG
                                 using System.Diagnostics;
                                 #endif
                                 */
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that every diagnostic of a block behind a file header comment with a line that starts with <c>#</c> is
    /// reported and that one fix, applied one at a time or with Fix All, organizes the whole block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    public async Task HashLineInFileHeaderCommentDoesNotPreventFixAll()
    {
        const string testCode = """
                                /*
                                # Header
                                */
                                using System.Text;
                                using {|RH7203:System.Linq|};
                                using {|RH7203:System.Collections.Generic|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 /*
                                 # Header
                                 */
                                 using System.Collections.Generic;
                                 using System.Linq;
                                 using System.Text;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a comment with a line that reads as <c>#else</c> in another build, started inside a conditional group that
    /// closes behind the block of a namespace, does not prevent the report, while no code fix is offered in a document that
    /// holds such a comment
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    [Requirement("SHARED-FIX-012")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task HashLineReadAsDirectiveByAnotherBuildIsReportedWithoutFix(string endOfLine)
    {
        const string testCode = """
                                #if !A
                                namespace N
                                {
                                    /*
                                #else
                                namespace M
                                {
                                    // */
                                    using System.Linq;
                                    using {|RH7203:System|};
                                #endif

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a <c>#pragma</c> directive between the tokens of a using directive makes the block
    /// unsafe, so it is reported without a code fix
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task PragmaBetweenTokensOfDirectiveIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                using System.Linq;
                                using System
                                #pragma warning disable CS0105
                                    .Text;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a directive whose name is split by a <c>#pragma</c> directive is reported on the whole name, the
    /// directive's line included, without a code fix
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-003")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task NameSplitByPragmaIsReportedOnTheWholeNameWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                using System.Text;
                                using {|RH7203:System
                                #pragma warning disable CS0105
                                    .Linq|};

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that an <c>#if</c> and its <c>#endif</c> between the tokens of one using directive make the block unsafe, so
    /// in a build that does not define the symbol, where the directive imports <c>System</c>, it is reported without a code fix
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ConditionalGroupBetweenTokensOfDirectiveIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                using System.Linq;
                                using {|RH7203:System|}
                                #if A
                                .Text
                                #endif
                                ;

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that an <c>#if</c> and its <c>#endif</c> between the tokens of one using directive are judged as the build
    /// compiles them: in a build that defines the symbol, the directive imports <c>System.Text</c>, and the block is in order
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ConditionalGroupBetweenTokensOfDirectiveIsNotReportedWhenTheBuildCompilesAnOrderedBlock(string endOfLine)
    {
        const string testCode = """
                                using System.Linq;
                                using System
                                #if A
                                .Text
                                #endif
                                ;

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyWithPreprocessorSymbols(ConvertEndOfLine(testCode, endOfLine), "A");
    }

    /// <summary>
    /// Verifies that an <c>#if</c> between the tokens of one using directive and its <c>#endif</c> between the tokens of the
    /// next make the block unsafe, so in a build that does not define the symbol, which compiles three directives, the two
    /// sorted before an earlier one are reported without a code fix
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ConditionalGroupAcrossTokensOfTwoDirectivesIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                using System
                                #if !A
                                .Text;
                                using {|RH7203:System.Collections|}
                                #endif
                                ;
                                using {|RH7203:System.Buffers|};

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that an <c>#if</c> between the tokens of one using directive and its <c>#endif</c> between the tokens of the
    /// next are judged as the build compiles them: in a build that defines the symbol, the block holds <c>System</c> and
    /// <c>System.Buffers</c>, which are in order
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-001")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ConditionalGroupAcrossTokensOfTwoDirectivesIsNotReportedWhenTheBuildCompilesAnOrderedBlock(string endOfLine)
    {
        const string testCode = """
                                using System
                                #if !A
                                .Text;
                                using System.Collections
                                #endif
                                ;
                                using System.Buffers;

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyWithPreprocessorSymbols(ConvertEndOfLine(testCode, endOfLine), "A");
    }

    /// <summary>
    /// Verifies that the fix keeps the indentation of a namespace with a body when a header without a blank line stands above the
    /// first directive and that directive moves away from the top
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixKeepsNamespaceIndentationBelowAHeaderWithoutBlankLine(string endOfLine)
    {
        const string testCode = """
                                namespace N
                                {
                                    // Header
                                    using System.Linq;
                                    using {|RH7203:System|};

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
                                     using System.Linq;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the indentation of a namespace with a body when a blank line separates the header from the
    /// first directive and that directive moves away from the top
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixKeepsNamespaceIndentationBelowAHeaderWithBlankLine(string endOfLine)
    {
        const string testCode = """
                                namespace N
                                {
                                    // Header

                                    using System.Linq;
                                    using {|RH7203:System|};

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
                                     using System.Linq;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix places the comment that leads the new first directive at the indentation of a namespace with a body
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixKeepsNamespaceIndentationOfTheCommentLeadingTheNewFirstDirective(string endOfLine)
    {
        const string testCode = """
                                namespace N
                                {
                                    // Header

                                    using System.Linq;
                                    // About System
                                    using {|RH7203:System|};

                                    class C
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace N
                                 {
                                     // Header

                                     // About System
                                     using System;
                                     using System.Linq;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the indentation of a namespace with a body when a comment that moves with the original first
    /// directive stands below the header's blank line
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixKeepsNamespaceIndentationOfACommentMovingWithTheOriginalFirstDirective(string endOfLine)
    {
        const string testCode = """
                                namespace N
                                {
                                    // Header

                                    // About Linq
                                    using System.Linq;
                                    using {|RH7203:System|};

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

                                     // About Linq
                                     using System.Linq;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the indentation of a namespace with a body below a delimited header
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixKeepsNamespaceIndentationBelowADelimitedHeader(string endOfLine)
    {
        const string testCode = """
                                namespace N
                                {
                                    /* Header */
                                    using System.Linq;
                                    using {|RH7203:System|};

                                    class C
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace N
                                 {
                                     /* Header */
                                     using System;
                                     using System.Linq;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the indentation of a namespace with a body below a documentation comment header
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixKeepsNamespaceIndentationBelowADocumentationHeader(string endOfLine)
    {
        const string testCode = """
                                namespace N
                                {
                                    /// Header
                                    using System.Linq;
                                    using {|RH7203:System|};

                                    class C
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace N
                                 {
                                     /// Header
                                     using System;
                                     using System.Linq;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the indentation of a namespace with a body when the original first directive moves behind a
    /// directive that keeps its middle position
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixKeepsNamespaceIndentationWhenTheOriginalFirstDirectiveMovesToTheEnd(string endOfLine)
    {
        const string testCode = """
                                namespace N
                                {
                                    // Header
                                    using System.Text;
                                    using {|RH7203:System.Linq|};
                                    using {|RH7203:System|};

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
                                     using System.Linq;
                                     using System.Text;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the indentation of a namespace nested in another namespace with a body below a header
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixKeepsNestedNamespaceIndentationBelowAHeader(string endOfLine)
    {
        const string testCode = """
                                namespace A
                                {
                                    namespace B
                                    {
                                        // Header
                                        using System.Linq;
                                        using {|RH7203:System|};

                                        class C
                                        {
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace A
                                 {
                                     namespace B
                                     {
                                         // Header
                                         using System;
                                         using System.Linq;

                                         class C
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the two spaces that indent a namespace with a body in front of every directive below
    /// a header
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixKeepsAnIndentationOfTwoSpacesBelowAHeader(string endOfLine)
    {
        const string testCode = """
                                namespace N
                                {
                                    // Header
                                    using System.Linq;
                                    using {|RH7203:System|};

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
                                     using System.Linq;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode.Replace("    ", "  "), fixedCode.Replace("    ", "  "), endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the indentation of indented directives in a file-scoped namespace below a header
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixKeepsIndentationOfIndentedFileScopedNamespaceDirectivesBelowAHeader(string endOfLine)
    {
        const string testCode = """
                                namespace N;

                                    // Header
                                    using System.Linq;
                                    using {|RH7203:System|};

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 namespace N;

                                     // Header
                                     using System;
                                     using System.Linq;

                                 class C
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the indentation of indented directives in a compilation unit below a header
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixKeepsIndentationOfIndentedCompilationUnitDirectivesBelowAHeader(string endOfLine)
    {
        const string testCode = """
                                    // Header
                                    using System.Linq;
                                    using {|RH7203:System|};

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                     // Header
                                     using System;
                                     using System.Linq;

                                 class C
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the indentation of a namespace with a body when no comment stands above the block
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixKeepsNamespaceIndentationWithoutHeader(string endOfLine)
    {
        const string testCode = """
                                namespace N
                                {
                                    using System.Linq;
                                    using {|RH7203:System|};

                                    class C
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace N
                                 {
                                     using System;
                                     using System.Linq;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All organizes the blocks of two namespaces with a body, each below a header, at the namespaces' indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("FMT-USING-011")]
    public async Task FixAllKeepsNamespaceIndentationOfTwoBlocksBelowHeaders()
    {
        const string testCode = """
                                namespace N
                                {
                                    // Header
                                    using System.Linq;
                                    using {|RH7203:System|};

                                    class C
                                    {
                                    }
                                }

                                namespace M
                                {
                                    // Header

                                    using System.Text;
                                    using {|RH7203:System.Collections|};

                                    class D
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace N
                                 {
                                     // Header
                                     using System;
                                     using System.Linq;

                                     class C
                                     {
                                     }
                                 }

                                 namespace M
                                 {
                                     // Header

                                     using System.Collections;
                                     using System.Text;

                                     class D
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the reported input: a line of four spaces below the header ends it, so the code fix keeps the header, with
    /// the spaces as written, at the top and moves the comment below it with its directive, a blank line above the comment.
    /// In this and the following fixtures, <c>·</c> stands for a space and <c>→</c> for a tab
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-009")]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixTakesLineOfSpacesAsEndOfHeader(string endOfLine)
    {
        const string testCode = """
                                // Header
                                ····
                                // About Linq
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 // Header
                                 ····
                                 using System;

                                 // About Linq
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ReplacePlaceholders(testCode), ReplacePlaceholders(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered where a line below the header holds only a tab, because RH5601 reports the tab
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-015")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task NoCodeFixIsOfferedForALineOfATabBelowAHeader(string endOfLine)
    {
        const string testCode = """
                                // Header
                                →
                                // About Linq
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies that the code fix takes a line of spaces below an empty line as the last blank line of the header and keeps
    /// both lines at the top
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-009")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixKeepsLineOfSpacesBelowEmptyLineInTheHeader(string endOfLine)
    {
        const string testCode = """
                                // Header

                                ····
                                // About Linq
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 // Header

                                 ····
                                 using System;

                                 // About Linq
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ReplacePlaceholders(testCode), ReplacePlaceholders(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies that the code fix takes an empty line below a line of spaces as the end of the header, the side of the
    /// boundary that already holds
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-009")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixTakesEmptyLineBelowLineOfSpacesAsEndOfHeader(string endOfLine)
    {
        const string testCode = """
                                // Header
                                ····

                                // About Linq
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 // Header
                                 ····

                                 using System;

                                 // About Linq
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ReplacePlaceholders(testCode), ReplacePlaceholders(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies that the code fix keeps a header comment above a line of spaces at the top when an empty line separates it
    /// from an earlier header comment
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-009")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixKeepsHeaderCommentAboveLineOfSpacesAtTheTop(string endOfLine)
    {
        const string testCode = """
                                // A

                                // B
                                ····
                                // About Linq
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 // A

                                 // B
                                 ····
                                 using System;

                                 // About Linq
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ReplacePlaceholders(testCode), ReplacePlaceholders(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies that the code fix keeps a header ending in a line of spaces, with no comment below it, at the top
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-009")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixKeepsHeaderEndingInLineOfSpacesAtTheTop(string endOfLine)
    {
        const string testCode = """
                                // Header
                                ····
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 // Header
                                 ····
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ReplacePlaceholders(testCode), ReplacePlaceholders(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies that the code fix takes the empty line below a single-line documentation comment, parsed as documentation,
    /// as the end of the header
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-009")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixTakesEmptyLineBelowDocumentationCommentAsEndOfHeader(string endOfLine)
    {
        await VerifyDocumentationCommentHeaderFix(endOfLine, test => test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject));
    }

    /// <summary>
    /// Verifies that the code fix takes the empty line below a single-line documentation comment as the end of the header
    /// also when the comment is not parsed as documentation
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-009")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixTakesEmptyLineBelowUnparsedDocumentationCommentAsEndOfHeader(string endOfLine)
    {
        await VerifyDocumentationCommentHeaderFix(endOfLine, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies the specification example: a comment directly above the block's first directive, with no blank line between them,
    /// stays at the top as the block's header when the fix moves that directive away, and the fix is offered
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentDirectlyAboveTheFirstDirectiveStaysAtTheTopAsTheHeaderOfTheBlock(string endOfLine)
    {
        const string testCode = """
                                // about Linq
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 // about Linq
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a Fix All, at every scope, which rewrites a document without registering its fixes, corrects the
    /// diagnostic of the document without a tab and leaves the one of the document that holds a tab, with its diagnostic
    /// still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-015")]
    public async Task FixAllLeavesADocumentWithATabUnchanged()
    {
        const string source = """
                              using System.Linq;
                              using {|RH7203:System.Collections.Generic|};

                              class C
                              {
                              }
                              """;
        const string fixedSource = """
                                   using System.Collections.Generic;
                                   using System.Linq;

                                   class C
                                   {
                                   }
                                   """;
        const string otherSource = """
                                   using System.Linq;
                                   using {|RH7203:System.Collections.Generic|};

                                   class D
                                   {
                                   →int _x;
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", ExpandWhitespaceMarkers(otherSource)));
                         test.FixedState.Sources.Add(("/0/Test1.cs", ExpandWhitespaceMarkers(otherSource)));

                         // The diagnostic in the document that holds the tab stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                         test.NumberOfFixAllInDocumentIterations = 1;
                         test.NumberOfFixAllInProjectIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that the fix writes a line break behind a comment that spans several lines where it puts the next directive or the
    /// code behind the block behind the comment, and that no other line of the comment changes, so the fix is offered
    /// </summary>
    /// <param name="testCode">The source text</param>
    /// <param name="fixedCode">The fixed text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("FMT-USING-005")]
    [Requirement("FMT-USING-007")]
    [Requirement("FMT-UNSUP-005")]
    [DataRow("using System.Linq;\nusing {|RH7203:System|}; /* core\n                 types */", "using System; /* core\n                 types */\nusing System.Linq;", DisplayName = "Last directive that moves up")]
    [DataRow("using System.Linq; /* queries\n                      only */\nusing {|RH7203:System|}; class C\n{\n    int x;\n}", "using System;\nusing System.Linq; /* queries\n                      only */\n class C\n{\n    int x;\n}", DisplayName = "Directive that becomes the last")]
    [DataRow("using System.Linq; /* queries\n                      only */\nusing {|RH7203:System|}; /** d */ class C\n{\n    int x;\n}", "using System;\nusing System.Linq; /* queries\n                      only */\n /** d */ class C\n{\n    int x;\n}", DisplayName = "Directive that becomes the last in front of a documented type")]
    public async Task FixStartsTheLineBelowACommentOverSeveralLinesWithTheCodeItPutsThere(string testCode, string fixedCode)
    {
        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies that a directive that stood behind the closing line of its neighbor's comment stays there when the two stay
    /// neighbors, and starts its own line behind another directive with its own comment in front of it
    /// </summary>
    /// <param name="testCode">The source text</param>
    /// <param name="fixedCode">The fixed text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("FMT-USING-005")]
    [DataRow("using System.Text;\nusing {|RH7203:System|}; /* a\n   b */ using {|RH7203:System.Linq|};\n\nclass C;", "using System; /* a\n   b */ using System.Linq;\nusing System.Text;\n\nclass C;", DisplayName = "Neighbors of the source")]
    [DataRow("using System; using System.Text;\n/** x\n   y */ using {|RH7203:System.Linq|};\n\nclass C;", "using System;\n/** x\n   y */ using System.Linq;\nusing System.Text;\n\nclass C;", DisplayName = "Directives brought together")]
    public async Task FixKeepsADirectiveBehindTheClosingLineOfItsComment(string testCode, string fixedCode)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
        }
    }

    /// <summary>
    /// Verifies that no code fix is offered where it would take the directive off the closing line of the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task DirectiveThatWouldLeaveTheClosingLineOfACommentIsReportedWithoutFix()
    {
        const string testCode = "using System.Linq; /* a\n   b */ using {|RH7203:System|};\nusing System.Text;\n\nclass C;";

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\r\n"));
    }

    /// <summary>
    /// Verifies that no code fix is offered where a comment that spans several lines and the documentation of the type behind the block
    /// share a line behind the last directive: the directive would move up without the documentation, which changes that line
    /// </summary>
    /// <param name="documentation">The documentation comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("/** d */", DisplayName = "Delimited documentation comment")]
    [DataRow("/// d", DisplayName = "Single-line documentation comment")]
    public async Task CommentOverSeveralLinesInFrontOfTheDocumentationOfATypeIsReportedWithoutFix(string documentation)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed($"using System.Linq;\nusing {{|RH7203:System|}}; /* a\n   b */ {documentation}\nclass C;");
    }

    /// <summary>
    /// Verifies the other sides: the fix moves the comment that spans several lines up with its directive, together with a documentation
    /// comment on its line that documents nothing, and leaves the documentation of the type on a line of its own where it is
    /// </summary>
    /// <param name="testCode">The source text</param>
    /// <param name="fixedCode">The fixed text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7203-004")]
    [Requirement("FMT-USING-005")]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-USING-007")]
    [DataRow("using System.Linq;\nusing {|RH7203:System|}; /* a\n   b */ /** d */\nnamespace N;", "using System; /* a\n   b */ /** d */\nusing System.Linq;\nnamespace N;", DisplayName = "Documentation comment that documents nothing")]
    [DataRow("using System.Linq;\nusing {|RH7203:System|}; /* a\n   b */\n/** d */\nclass C;", "using System; /* a\n   b */\nusing System.Linq;\n/** d */\nclass C;", DisplayName = "Documentation of the type on the line below")]
    public async Task FixMovesACommentOverSeveralLinesUpNextToADocumentationComment(string testCode, string fixedCode)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
        }
    }

    /// <summary>
    /// Verifies the code fix for a single-line documentation comment, an empty line, and a comment above the original first
    /// directive, in the documentation mode the configuration sets
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <param name="onConfigure">Sets the documentation mode of the test project</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyDocumentationCommentHeaderFix(string endOfLine,
                                                                  Action<CSharpCodeFixVerifierTest<RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzer, RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceCodeFixProvider>> onConfigure)
    {
        const string testCode = """
                                /// Doc

                                // About Linq
                                using System.Linq;
                                using {|RH7203:System|};

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 /// Doc

                                 using System;

                                 // About Linq
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test =>
                     {
                         test.CompilerDiagnostics = CompilerDiagnostics.None;
                         onConfigure(test);
                     });
    }

    /// <summary>
    /// Replaces the visible placeholders of a fixture with the whitespace they stand for: <c>·</c> with a space and
    /// <c>→</c> with a tab, so a line that holds only whitespace stays visible in the source of the test
    /// </summary>
    /// <param name="text">Fixture text with placeholders</param>
    /// <returns>The fixture text with whitespace</returns>
    private static string ReplacePlaceholders(string text)
    {
        return text.Replace('·', ' ')
                   .Replace('→', '\t');
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                using System.Text;
                                using {|#0:System.Linq|};
                                using {|#1:System.Collections.Generic|};

                                public class TestClass
                                {
                                }
                                """;

        const string fixedCode = """
                                 using System.Collections.Generic;
                                 using System.Linq;
                                 using System.Text;

                                 public class TestClass
                                 {
                                 }
                                 """;

        // All three directives share the System root group, so each one is compared against every earlier
        // one of the group and two of them are reported. Both fixes reorganize the same using list, so their text
        // changes cover the identical span and the surviving one already clears both
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}