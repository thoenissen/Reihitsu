using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer"/> and <see cref="RH7207UsingDirectivesShouldBeOrganizedIntoGroupsCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzerTests : BatchCodeFixTestsBase<RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer, RH7207UsingDirectivesShouldBeOrganizedIntoGroupsCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that no diagnostic is reported when there is only a single using directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    public async Task NoDiagnosticForSingleUsing()
    {
        const string testCode = """
                                using System;

                                public class TestClass
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that no diagnostic is reported when all usings belong to the same root namespace and no blank line separates them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    public async Task NoDiagnosticForSingleGroupAlreadySorted()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;
                                using System.Linq;

                                public class TestClass
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a comment line between same-group usings is not treated as a blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-011")]
    public async Task NoDiagnosticWhenCommentSeparatesSameGroupUsings()
    {
        const string testCode = """
                                using System;
                                // I/O helpers
                                using System.IO;

                                public class TestClass
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a comment line without a preceding blank line does not separate different using groups
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task DiagnosticWhenCommentSeparatesDifferentGroupsWithoutBlankLine()
    {
        const string testCode = """
                                using {|#0:System|};
                                // Alpha helpers
                                using Alpha;

                                public class TestClass
                                {
                                }

                                namespace Alpha
                                {
                                    public class Placeholder
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 // Alpha helpers
                                 using Alpha;

                                 public class TestClass
                                 {
                                 }

                                 namespace Alpha
                                 {
                                     public class Placeholder
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a block holding a <c>#region</c> directive whose directives are in canonical order is not reported for the
    /// missing blank line between its groups
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("SHARED-USING-009")]
    public async Task BlockWithRegionDirectiveInCanonicalOrderIsNotReportedForItsBlankLines()
    {
        const string testCode = """
                                using System;
                                #region Alpha helpers
                                using Alpha;
                                #endregion

                                public class TestClass
                                {
                                }

                                namespace Alpha
                                {
                                    public class Placeholder
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that no diagnostic is reported when usings are already organized into groups with correct blank lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    public async Task NoDiagnosticWhenAlreadyOrganized()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;
                                using System.Linq;

                                using Alpha;
                                using Alpha.Sub;

                                using Bravo;

                                public class TestClass
                                {
                                }

                                namespace Alpha
                                {
                                    public class Placeholder
                                    {
                                    }
                                }

                                namespace Alpha.Sub
                                {
                                    public class Placeholder
                                    {
                                    }
                                }

                                namespace Bravo
                                {
                                    public class Placeholder
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that no diagnostic is reported when regular, static, and alias usings are already grouped correctly
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    public async Task NoDiagnosticWhenUsingTypesAreAlreadyGrouped()
    {
        const string testCode = """
                                using System;

                                using Alpha;
                                using Alpha.Sub;

                                using static System.Math;

                                using static Bravo.Helper;

                                using TextAlias = System.String;

                                using BravoAlias = Bravo.Helper;

                                public class TestClass
                                {
                                }

                                namespace Alpha
                                {
                                    public class Placeholder
                                    {
                                    }
                                }

                                namespace Alpha.Sub
                                {
                                    public class Placeholder
                                    {
                                    }
                                }

                                namespace Bravo
                                {
                                    public class Helper
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a diagnostic is reported on the first using when groups are missing blank line separators
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-003")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-008")]
    public async Task DiagnosticWhenMissingBlankLineBetweenGroups()
    {
        const string testCode = """
                                using {|#0:System|};
                                using System.Collections.Generic;
                                using System.Linq;
                                using Alpha;
                                using Alpha.Sub;
                                using Bravo;

                                public class TestClass
                                {
                                }

                                namespace Alpha
                                {
                                    public class Placeholder
                                    {
                                    }
                                }

                                namespace Alpha.Sub
                                {
                                    public class Placeholder
                                    {
                                    }
                                }

                                namespace Bravo
                                {
                                    public class Placeholder
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Collections.Generic;
                                 using System.Linq;

                                 using Alpha;
                                 using Alpha.Sub;

                                 using Bravo;

                                 public class TestClass
                                 {
                                 }

                                 namespace Alpha
                                 {
                                     public class Placeholder
                                     {
                                     }
                                 }

                                 namespace Alpha.Sub
                                 {
                                     public class Placeholder
                                     {
                                     }
                                 }

                                 namespace Bravo
                                 {
                                     public class Placeholder
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix also sorts usings alphabetically within each group
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-007")]
    public async Task CodeFixSortsUsingWithinGroups()
    {
        const string testCode = """
                                using {|#0:System.Linq|};
                                using System;
                                using System.Collections.Generic;
                                using Alpha.Sub;
                                using Alpha;

                                public class TestClass
                                {
                                }

                                namespace Alpha
                                {
                                    public class Placeholder
                                    {
                                    }
                                }

                                namespace Alpha.Sub
                                {
                                    public class Placeholder
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Collections.Generic;
                                 using System.Linq;

                                 using Alpha;
                                 using Alpha.Sub;

                                 public class TestClass
                                 {
                                 }

                                 namespace Alpha
                                 {
                                     public class Placeholder
                                     {
                                     }
                                 }

                                 namespace Alpha.Sub
                                 {
                                     public class Placeholder
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix moves a case-variant global using ahead of a local exact-System using and separates the sections
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-002")]
    public async Task CodeFixPlacesGlobalSectionBeforeLocalExactSystemSection()
    {
        const string testCode = """
                                using {|#0:System.Text|};
                                global using SYSTEM.Text;

                                namespace SYSTEM.Text
                                {
                                    public class Placeholder;
                                }
                                """;
        const string fixedCode = """
                                 global using SYSTEM.Text;

                                 using System.Text;

                                 namespace SYSTEM.Text
                                 {
                                     public class Placeholder;
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None,
                     Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that global status alone creates a group boundary for otherwise matching regular System roots
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-002")]
    public async Task CodeFixSeparatesGlobalAndLocalDirectivesWithSameRoot()
    {
        const string testCode = """
                                global using {|#0:System.Collections|};
                                using System.Text;

                                public class TestClass;
                                """;
        const string fixedCode = """
                                 global using System.Collections;

                                 using System.Text;

                                 public class TestClass;
                                 """;

        await Verify(testCode,
                     fixedCode,
                     Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix only changes using directives in the reported scope
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    public async Task CodeFixDoesNotFormatFollowingType()
    {
        const string testCode = """
                                using {|#0:Alpha.Sub|};
                                using System;

                                internal class Example
                                {
                                    internal int Method()
                                    {
                                        var value=1;return value;
                                    }
                                }

                                namespace Alpha.Sub
                                {
                                    internal static class Placeholder
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 using Alpha.Sub;

                                 internal class Example
                                 {
                                     internal int Method()
                                     {
                                         var value=1;return value;
                                     }
                                 }

                                 namespace Alpha.Sub
                                 {
                                     internal static class Placeholder
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a diagnostic is reported when an extra blank line exists within a group
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-008")]
    public async Task DiagnosticWhenExtraBlankLineWithinGroup()
    {
        const string testCode = """
                                using {|#0:System|};

                                using System.Collections.Generic;

                                public class TestClass
                                {
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Collections.Generic;

                                 public class TestClass
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix preserves an attached comment when reordering
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task CodeFixPreservesAttachedCommentWhenReordering()
    {
        const string testCode = """
                                using {|#0:System.Linq|};
                                // Keep with collections
                                using System.Collections;

                                public class TestClass
                                {
                                }
                                """;

        const string fixedCode = """
                                 // Keep with collections
                                 using System.Collections;
                                 using System.Linq;

                                 public class TestClass
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that System group is placed before other groups in the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-005")]
    public async Task CodeFixPlacesSystemGroupFirst()
    {
        const string testCode = """
                                using {|#0:Alpha|};
                                using System;
                                using System.Linq;

                                public class TestClass
                                {
                                }

                                namespace Alpha
                                {
                                    public class Placeholder
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Linq;

                                 using Alpha;

                                 public class TestClass
                                 {
                                 }

                                 namespace Alpha
                                 {
                                     public class Placeholder
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that static usings are separated from regular usings and grouped by root namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-003")]
    public async Task StaticUsingsAreSeparatedFromRegularUsings()
    {
        const string testCode = """
                                using {|#0:System|};
                                using static Alpha.Helper;
                                using Alpha;
                                using static System.Math;

                                public class TestClass
                                {
                                }

                                namespace Alpha
                                {
                                    public class Helper
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 using Alpha;

                                 using static System.Math;

                                 using static Alpha.Helper;

                                 public class TestClass
                                 {
                                 }

                                 namespace Alpha
                                 {
                                     public class Helper
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that alias usings are grouped by root namespace of their target and kept after other using types
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-004")]
    public async Task AliasUsingsAreGroupedByRootNamespace()
    {
        const string testCode = """
                                using {|#0:System|};
                                using SysLinq = System.Linq;
                                using AlphaAlias = Alpha.Something;

                                public class TestClass
                                {
                                }

                                namespace Alpha
                                {
                                    public class Something
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 using SysLinq = System.Linq;

                                 using AlphaAlias = Alpha.Something;

                                 public class TestClass
                                 {
                                 }

                                 namespace Alpha
                                 {
                                     public class Something
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that alias usings are placed after static usings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-003")]
    public async Task AliasUsingsAreSeparatedFromStaticUsings()
    {
        const string testCode = """
                                using {|#0:System|};
                                using Alias = Alpha.Helper;
                                using static System.Math;

                                public class TestClass
                                {
                                }

                                namespace Alpha
                                {
                                    public class Helper
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 using static System.Math;

                                 using Alias = Alpha.Helper;

                                 public class TestClass
                                 {
                                 }

                                 namespace Alpha
                                 {
                                     public class Helper
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that global using directives are organized by root namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-002")]
    public async Task GlobalUsingDirectivesAreOrganized()
    {
        const string testCode = """
                                global using {|#0:System|};
                                global using System.Linq;
                                global using Alpha;

                                public class TestClass
                                {
                                }

                                namespace Alpha
                                {
                                    public class Placeholder
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 global using System;
                                 global using System.Linq;

                                 global using Alpha;

                                 public class TestClass
                                 {
                                 }

                                 namespace Alpha
                                 {
                                     public class Placeholder
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that using groups inside a file-scoped namespace are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-001")]
    public async Task FileScopedNamespaceUsingGroupsAreReportedAndFixed()
    {
        const string testCode = """
                                namespace Example;

                                using {|#0:Microsoft.Win32|};
                                using System;

                                public class TestClass
                                {
                                }
                                """;

        const string fixedCode = """
                                 namespace Example;

                                 using System;

                                 using Microsoft.Win32;

                                 public class TestClass
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that no diagnostic is reported when using directives are zero in a compilation unit
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    public async Task NoDiagnosticForNoUsings()
    {
        const string testCode = """
                                public class TestClass
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that non-System groups are ordered alphabetically by root namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-006")]
    public async Task NonSystemGroupsAreOrderedAlphabetically()
    {
        const string testCode = """
                                using {|#0:Zebra.Something|};
                                using Alpha.Something;
                                using System;

                                public class TestClass
                                {
                                }

                                namespace Alpha.Something
                                {
                                }

                                namespace Zebra.Something
                                {
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 using Alpha.Something;

                                 using Zebra.Something;

                                 public class TestClass
                                 {
                                 }

                                 namespace Alpha.Something
                                 {
                                 }

                                 namespace Zebra.Something
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that no code fix is offered when a conditional directive would be moved
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    public async Task NoCodeFixWhenConditionalDirectiveWouldBeMoved()
    {
        const string testCode = """
                                using System;
                                #if DEBUG
                                using Alpha;
                                #endif

                                public class TestClass
                                {
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testCode,
                                                   RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId,
                                                   root =>
                                                   {
                                                       var usingDirective = root.DescendantNodes()
                                                                                .OfType<UsingDirectiveSyntax>()
                                                                                .First();

                                                       return usingDirective.Name?.GetLocation() ?? usingDirective.GetLocation();
                                                   },
                                                   "DEBUG");

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a block whose excluded conditional group lies between two directives is reported as the build compiles it,
    /// without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    public async Task DisabledConditionalUsingBlockIsReportedWithoutCodeFix()
    {
        const string testCode = """
                                using {|RH7207:System.Text|};
                                #if FEATURE
                                using System.Web;
                                #endif
                                using System;
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies that reordering the only using directives in a file into different groups converges on a
    /// single application of the code fix instead of needing a second pass to add the missing blank-line
    /// separator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task UsingOnlyFileCrossGroupReorderConvergesInOneApplication()
    {
        const string testCode = """
                                using Microsoft.Win32;
                                using System.Linq;
                                """;
        const string expected = """
                                using System.Linq;

                                using Microsoft.Win32;
                                """;

        var actual = await ApplyCodeFixAsync(testCode);

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that a cross-group pair sharing one line behind a space is separated by a blank line in a
    /// single application of the code fix, without leaving the space behind as trailing whitespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-008")]
    public async Task CrossGroupPairSharingOneLineConvergesInOneApplication()
    {
        const string testCode = """
                                using System; using Microsoft.Win32;
                                """;
        const string expected = """
                                using System;

                                using Microsoft.Win32;
                                """;

        var actual = await ApplyCodeFixAsync(testCode);

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that reordering a block keeps a delimited documentation comment on the line of the directive
    /// it trails when its source neighbor stays next to it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ReorderKeepsDelimitedDocumentationCommentOnItsLine()
    {
        const string testCode = "using System.Text;\nusing System; /** first */\nusing System.Linq;\n";
        const string expected = "using System; /** first */\nusing System.Linq;\nusing System.Text;\n";

        var actual = await ApplyCodeFixAsync(testCode);

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that reordering a block keeps a delimited documentation comment on the line of the directive
    /// it trails when a paragraph separator already ends that line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ReorderKeepsDelimitedDocumentationCommentBeforeParagraphSeparatorOnItsLine()
    {
        const string testCode = "using System.Text;\nusing System; /** first */\u2029using System.Linq;\n";
        const string expected = "using System; /** first */\u2029using System.Linq;\nusing System.Text;\n";

        var actual = await ApplyCodeFixAsync(testCode);

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that a block whose directives are not in the canonical order is reported on its first directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-003")]
    public async Task BlockOutOfCanonicalOrderIsReported()
    {
        const string testCode = """
                                using {|RH7207:System.Linq|};
                                using System;
                                using Microsoft.CodeAnalysis;

                                class C
                                {
                                }
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a block without a blank line between two groups is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("SHARED-USING-008")]
    public async Task MissingBlankLineBetweenGroupsIsReported()
    {
        const string testCode = """
                                using {|RH7207:System|};
                                using Microsoft.CodeAnalysis;

                                class C
                                {
                                }
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that two directives of different groups on one line are reported as a missing blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("SHARED-USING-008")]
    public async Task GroupsSharingOneLineAreReported()
    {
        const string testCode = """
                                using {|RH7207:System|}; using Microsoft.CodeAnalysis;

                                class C
                                {
                                }
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a blank line inside a group is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("SHARED-USING-008")]
    [Requirement("SHARED-USING-011")]
    public async Task BlankLineInsideAGroupIsReported()
    {
        const string testCode = """
                                using {|RH7207:System|};

                                using System.Linq;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that only the block that is not organized is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("SHARED-USING-001")]
    public async Task OnlyTheBlockThatIsNotOrganizedIsReported()
    {
        const string testCode = """
                                using System;

                                using Microsoft.CodeAnalysis;

                                namespace N
                                {
                                    using {|RH7207:System.Linq|};
                                    using System;

                                    class C
                                    {
                                    }
                                }
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies the specification example: a block containing a preprocessor directive whose order differs from the canonical
    /// order is reported in a build that does not define the conditional symbol, without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    public async Task BlockWithPreprocessorDirectiveIsReportedWithoutCodeFix()
    {
        const string testCode = """
                                using {|RH7207:System.Linq|};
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
    /// Verifies that a block containing a preprocessor directive whose order differs from the canonical order is reported once
    /// in a build that defines the conditional symbol, without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-003")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    public async Task BlockWithCompiledConditionalGroupIsReportedOnceWithoutCodeFix()
    {
        const string testCode = """
                                using {|RH7207:System.Linq|};
                                #if DEBUG
                                using System.Diagnostics;
                                #endif
                                using System;

                                class C
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode, null, "DEBUG");
    }

    /// <summary>
    /// Verifies the specification example: a block containing a preprocessor directive in canonical order is not reported for
    /// the missing blank line in front of a new group
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("SHARED-USING-009")]
    public async Task BlockWithPreprocessorDirectiveInCanonicalOrderIsNotReportedForAMissingBlankLine()
    {
        const string testCode = """
                                using System;
                                #if DEBUG
                                using System.Diagnostics;
                                #endif
                                using Microsoft.Win32;

                                class C
                                {
                                    int x;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a block containing a preprocessor directive in canonical order is not reported for the missing blank line
    /// in front of a new group in a build that compiles the conditional group either
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("SHARED-USING-009")]
    public async Task BlockWithCompiledConditionalGroupInCanonicalOrderIsNotReportedForAMissingBlankLine()
    {
        const string testCode = """
                                using System;
                                #if DEBUG
                                using System.Diagnostics;
                                #endif
                                using Microsoft.Win32;

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyWithPreprocessorSymbols(testCode, "DEBUG");
    }

    /// <summary>
    /// Verifies that a block containing a preprocessor directive in canonical order is not reported for blank lines inside a
    /// group
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("SHARED-USING-009")]
    public async Task BlockWithPreprocessorDirectiveInCanonicalOrderIsNotReportedForABlankLineInsideAGroup()
    {
        const string testCode = """
                                using System;

                                #if DEBUG
                                using System.Diagnostics;
                                #endif

                                using System.Linq;

                                class C
                                {
                                    int x;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a block containing a preprocessor directive whose order and blank lines both differ from the organized
    /// block is reported once, without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-003")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    public async Task BlockWithPreprocessorDirectiveOutOfOrderAndWithoutBlankLineIsReportedOnceWithoutCodeFix()
    {
        const string testCode = """
                                using {|RH7207:Microsoft.Win32|};
                                #region Imports
                                using System;
                                #endregion

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> directive between the tokens of a using directive makes the block unsafe, so its order is
    /// reported without a code fix
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task PragmaBetweenTokensOfDirectiveIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                using {|RH7207:System.Linq|};
                                using System
                                #pragma warning disable CS0105
                                    .Text;
                                using System;

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a conditional group at the end of a block is compared with the rest of the block in a build that defines
    /// the symbol, so the block is reported without a code fix, whether a blank line separates its groups or not
    /// </summary>
    /// <param name="blankLine">Text between the first two directives</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("")]
    [DataRow("\n")]
    public async Task CompiledConditionalGroupAtTheEndOfTheBlockIsReportedWithoutCodeFix(string blankLine)
    {
        var testCode = $$"""
                         using {|RH7207:System|};
                         {{blankLine}}using Microsoft.Win32;
                         #if DEBUG
                         using System.Diagnostics;
                         #endif

                         class C
                         {
                             int x;
                         }
                         """;

        await VerifyNoCodeFixIsOffered(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None, "DEBUG");
    }

    /// <summary>
    /// Verifies that a conditional group at the end of a block that the build excludes belongs to the next declaration, so the
    /// missing blank line in front of a new group is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    public async Task ExcludedConditionalGroupAtTheEndOfTheBlockDoesNotPreventReportAndFix()
    {
        const string testCode = """
                                using {|RH7207:System|};
                                using Microsoft.Win32;
                                #if DEBUG
                                using System.Diagnostics;
                                #endif

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 using Microsoft.Win32;
                                 #if DEBUG
                                 using System.Diagnostics;
                                 #endif

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that alternative usings of an <c>#if</c>/<c>#else</c> group are judged as the build compiles them: in the build
    /// that compiles the first alternative, the block's order differs from the canonical order and is reported without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    public async Task ConditionalAlternativeOutOfOrderInTheCompiledBuildIsReportedWithoutCodeFix()
    {
        const string testCode = """
                                using {|RH7207:System|};
                                #if NETFRAMEWORK
                                using Newtonsoft.Json;
                                #else
                                using System.Text.Json;
                                #endif
                                using Microsoft.Extensions.Logging;

                                class C
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None, "NETFRAMEWORK");
    }

    /// <summary>
    /// Verifies that alternative usings of an <c>#if</c>/<c>#else</c> group are judged as the build compiles them: in the build
    /// that compiles the second alternative, the block is in canonical order and not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("SHARED-USING-009")]
    public async Task ConditionalAlternativeInOrderInTheCompiledBuildIsNotReported()
    {
        const string testCode = """
                                using System;
                                #if NETFRAMEWORK
                                using Newtonsoft.Json;
                                #else
                                using System.Text.Json;
                                #endif
                                using Microsoft.Extensions.Logging;

                                class C
                                {
                                }
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that an organized block is not reported, also when a group boundary has more than one blank line before it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    public async Task OrganizedBlockWithSeveralBlankLinesAtABoundaryIsNotReported()
    {
        const string testCode = """
                                using System;


                                using Microsoft.CodeAnalysis;

                                using static System.Math;

                                using A = System.Text;

                                class C
                                {
                                }
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a block with a single directive is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    public async Task BlockWithASingleDirectiveIsNotReported()
    {
        const string testCode = """
                                using static System.Math;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the diagnostic of a block starting with an alias is on the alias target
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-003")]
    public async Task DiagnosticOfABlockStartingWithAnAliasIsOnTheAliasTarget()
    {
        const string testCode = """
                                using A = {|RH7207:System.Text|};
                                using System;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the diagnostic of a block starting with an alias of a keyword type covers the whole directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-003")]
    public async Task DiagnosticOfABlockStartingWithAnAliasOfAKeywordTypeCoversTheDirective()
    {
        const string testCode = """
                                {|RH7207:using B = int;|}
                                using System;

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
    [Requirement("RH7207-004")]
    public async Task CodeFixOrganizesTheWholeBlock()
    {
        const string testCode = """
                                using {|RH7207:System.Linq|};
                                using System;
                                using Microsoft.CodeAnalysis;

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Linq;

                                 using Microsoft.CodeAnalysis;

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the using directives of the compilation unit and of a namespace are organized as separate blocks
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-001")]
    public async Task EveryUsingBlockIsOrganizedOnItsOwn()
    {
        const string testCode = """
                                using {|RH7207:System.Linq|};
                                using System;

                                namespace N
                                {
                                    using {|RH7207:Reihitsu.Core|};
                                    using System.Text;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Linq;

                                 namespace N
                                 {
                                     using System.Text;

                                     using Reihitsu.Core;

                                     class C
                                     {
                                         int x;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that global directives are placed before every non-global directive in a section of their own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-002")]
    public async Task GlobalDirectivesComeFirst()
    {
        const string testCode = """
                                using {|RH7207:System|};
                                global using Microsoft.CodeAnalysis;
                                global using System.Linq;

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 global using System.Linq;

                                 global using Microsoft.CodeAnalysis;

                                 using System;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that regular directives come before static directives, and static directives before alias directives
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-003")]
    public async Task RegularThenStaticThenAliasDirectives()
    {
        const string testCode = """
                                using static {|RH7207:System.Math|};
                                using A = System.Text;
                                using System;

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 using static System.Math;

                                 using A = System.Text;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a group is made of section, kind, and root namespace, and that aliases are grouped by their target
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-004")]
    public async Task GroupIsSectionKindAndRootNamespace()
    {
        const string testCode = """
                                using Zeta = {|RH7207:Microsoft.CodeAnalysis.SyntaxNode|};
                                using static System.Math;
                                using Reihitsu.Core;
                                using Alpha = System.Text.StringBuilder;
                                using Microsoft.CodeAnalysis;
                                using System.Linq;
                                using static Reihitsu.Core.CasingUtilities;
                                using System;

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Linq;

                                 using Microsoft.CodeAnalysis;

                                 using Reihitsu.Core;

                                 using static System.Math;

                                 using static Reihitsu.Core.CasingUtilities;

                                 using Alpha = System.Text.StringBuilder;

                                 using Zeta = Microsoft.CodeAnalysis.SyntaxNode;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that only the exact System root is placed first, while case variants are ordinary roots
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-005")]
    public async Task ExactSystemRootComesFirst()
    {
        const string testCode = """
                                using {|RH7207:System.Linq|};
                                using SYSTEM.Text;
                                using System;

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Linq;

                                 using SYSTEM.Text;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the other roots are ordered alphabetically ignoring case, with roots that differ only in case kept as separate groups
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-006")]
    public async Task OtherRootsAreOrderedAlphabetically()
    {
        const string testCode = """
                                using {|RH7207:Systematic|};
                                using system.Text;
                                using foo.Bar;
                                using Foo.Baz;
                                using System;

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 using Foo.Baz;

                                 using foo.Bar;

                                 using system.Text;

                                 using Systematic;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that aliases are sorted by alias name within the group of their target root
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-007")]
    public async Task AliasesAreSortedByAliasNameWithinTheirGroup()
    {
        const string testCode = """
                                using Zeta = {|RH7207:System.Text.StringBuilder|};
                                using Beta = Microsoft.CodeAnalysis.SyntaxNode;
                                using Alpha = Microsoft.CodeAnalysis.SyntaxToken;
                                using Gamma = System.Console;

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 using Gamma = System.Console;
                                 using Zeta = System.Text.StringBuilder;

                                 using Alpha = Microsoft.CodeAnalysis.SyntaxToken;
                                 using Beta = Microsoft.CodeAnalysis.SyntaxNode;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that directives whose keys differ only in case keep their source order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-007")]
    public async Task EqualKeysKeepTheirSourceOrder()
    {
        const string testCode = """
                                using {|RH7207:System.Xml|};
                                using System.collections;
                                using System.Collections;

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 using System.collections;
                                 using System.Collections;
                                 using System.Xml;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a blank line is placed between two groups and removed inside a group
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-008")]
    public async Task BlankLineBetweenGroupsAndNoneWithinAGroup()
    {
        const string testCode = """
                                using {|RH7207:System|};

                                using System.Linq;
                                using Microsoft.CodeAnalysis;

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Linq;

                                 using Microsoft.CodeAnalysis;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies the specification example: a <c>#nullable</c> directive in front of the first directive does not make the block unsafe, so its order is reported and the code fix reorders it with the directive at the top
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task BlockLedByANullableDirectiveIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                #nullable enable
                                using {|RH7207:System.Linq|};
                                using System;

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
    /// Verifies the specification example: a block led by a <c>#nullable</c> directive is checked for its blank lines, so a block in canonical order without the blank line between its groups is reported, and the code fix adds the blank line
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task BlockLedByANullableDirectiveInCanonicalOrderIsReportedForAMissingBlankLineAndFixed(string endOfLine)
    {
        const string testCode = """
                                #nullable enable
                                using {|RH7207:System|};
                                using Microsoft.Win32;

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 #nullable enable
                                 using System;

                                 using Microsoft.Win32;

                                 class C
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a block opened by a <c>#region</c> whose <c>#endregion</c> stands behind it is checked for its blank lines, and the code fix adds the blank line between its groups and keeps the region as written
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task BlockOpenedByARegionInCanonicalOrderIsReportedForAMissingBlankLineAndFixed(string endOfLine)
    {
        const string testCode = """
                                #region Usings
                                using {|RH7207:System|};
                                using Microsoft.Win32;
                                #endregion

                                class C
                                {
                                    int x;
                                }
                                """;

        const string fixedCode = """
                                 #region Usings
                                 using System;

                                 using Microsoft.Win32;
                                 #endregion

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that an organized block led by a <c>#nullable</c> directive is not reported
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task OrganizedBlockLedByANullableDirectiveIsNotReported(string endOfLine)
    {
        const string testCode = """
                                #nullable enable
                                using System;

                                using Microsoft.Win32;

                                class C
                                {
                                    int x;
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a header directive does not make a block checked for its blank lines when the block also holds a directive in front of a later directive
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task BlockLedByANullableDirectiveWithADirectiveInFrontOfALaterDirectiveIsNotReportedForAMissingBlankLine(string endOfLine)
    {
        const string testCode = """
                                #nullable enable
                                using System;
                                #pragma warning disable CS0105
                                using Microsoft.Win32;

                                class C
                                {
                                    int x;
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a block behind a conditional group is not checked for its blank lines, so a block in canonical order without the blank line between its groups is not reported
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ConditionalGroupInFrontOfABlockInCanonicalOrderIsNotReportedForAMissingBlankLine(string endOfLine)
    {
        const string testCode = """
                                #if DEBUG
                                using System.Diagnostics;
                                #endif
                                using System;
                                using Microsoft.Win32;

                                class C
                                {
                                    int x;
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a block a conditional group encloses is not checked for its blank lines, so a block in canonical order without the blank line between its groups is not reported
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ConditionalGroupEnclosingABlockInCanonicalOrderIsNotReportedForAMissingBlankLine(string endOfLine)
    {
        const string testCode = """
                                #if !LEGACY
                                using System;
                                using Microsoft.Win32;
                                #endif

                                class C
                                {
                                    int x;
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: in a build that does not define the symbol, a conditional group in front of the block makes it unsafe, so its order is reported without a code fix
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ConditionalGroupInFrontOfTheBlockIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                #if DEBUG
                                using System.Diagnostics;
                                #endif
                                using {|RH7207:System.Linq|};
                                using System;

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: an <c>#if</c> in front of the block whose <c>#endif</c> stands behind it makes the block unsafe, so its order is reported without a code fix
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ConditionalGroupEnclosingTheBlockIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                #if !LEGACY
                                using {|RH7207:System.Linq|};
                                using System;
                                #endif

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a directive between the tokens of the block's first directive makes the block unsafe, so its order is reported without a code fix
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task PragmaBetweenTokensOfTheFirstDirectiveIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                using
                                #pragma warning disable CS0105
                                    {|RH7207:System.Linq|};
                                using System;

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that Fix All adds the missing group blank line to a compilation-unit block and a namespace block that are both led by a header directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    public async Task FixAllAddsTheGroupBlankLinesOfTwoBlocksLedByHeaderDirectives()
    {
        const string testCode = """
                                #nullable enable
                                using {|RH7207:System|};
                                using Microsoft.Win32;

                                namespace N
                                {
                                    #pragma warning disable CS0105
                                    using {|RH7207:System.IO|};
                                    using Microsoft.Win32;

                                    class C
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 #nullable enable
                                 using System;

                                 using Microsoft.Win32;

                                 namespace N
                                 {
                                     #pragma warning disable CS0105
                                     using System.IO;

                                     using Microsoft.Win32;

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
    /// Verifies that a preprocessor directive after the last using directive does not prevent the block from being organized
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    public async Task DirectiveAfterTheBlockDoesNotPreventOrganizing()
    {
        const string testCode = """
                                using {|RH7207:System.Linq|};
                                using System;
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

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a blank line above a single-line comment that leads a directive of the same group is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    [Requirement("SHARED-USING-011")]
    public async Task BlankLineAboveSingleLineCommentLeadingDirectiveOfTheSameGroupIsNotReported()
    {
        const string testCode = """
                                using System;

                                // About Linq
                                using System.Linq;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a blank line above a delimited documentation comment that leads a directive of the same group is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    [Requirement("SHARED-USING-011")]
    public async Task BlankLineAboveDelimitedDocumentationCommentLeadingDirectiveOfTheSameGroupIsNotReported()
    {
        const string testCode = """
                                using System;

                                /** About Text */
                                using System.Text;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that blank lines above a single-line comment and a documentation comment that lead directives of the same
    /// group are not reported in one block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    public async Task BlankLinesAboveSeveralCommentsLeadingDirectivesOfTheSameGroupAreNotReported()
    {
        const string testCode = """
                                using System;

                                // About Linq
                                using System.Linq;

                                /** About Text */
                                using System.Text;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a blank line above a single-line documentation comment that leads a directive of the same group is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-011")]
    public async Task BlankLineAboveSingleLineDocumentationCommentLeadingDirectiveOfTheSameGroupIsNotReported()
    {
        const string testCode = """
                                using System;

                                /// About Linq
                                using System.Linq;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a blank line above a delimited comment on its own line that leads a directive of the same group is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-011")]
    public async Task BlankLineAboveDelimitedCommentLeadingDirectiveOfTheSameGroupIsNotReported()
    {
        const string testCode = """
                                using System;

                                /* About Linq */
                                using System.Linq;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that several blank lines above a comment that leads a directive of the same group are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    [Requirement("SHARED-USING-011")]
    public async Task SeveralBlankLinesAboveCommentLeadingDirectiveOfTheSameGroupAreNotReported()
    {
        const string testCode = """
                                using System;



                                // About Linq
                                using System.Linq;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a blank line above an ordinary comment on the directive's line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    [Requirement("SHARED-USING-011")]
    public async Task BlankLineAboveOrdinaryCommentOnTheDirectivesLineIsNotReported()
    {
        const string testCode = """
                                using System;

                                /* c */ using System.Linq;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a blank line above a delimited documentation comment that spans lines and ends on the directive's
    /// line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-011")]
    public async Task BlankLineAboveMultiLineDocumentationCommentOnTheDirectivesLineIsNotReported()
    {
        const string testCode = """
                                using System;

                                /** first
                                   second */ using System.Linq;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a blank line below a comment that leads a directive of the same group is not reported, with and
    /// without a blank line above the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    [Requirement("SHARED-USING-011")]
    public async Task BlankLineBelowCommentLeadingDirectiveOfTheSameGroupIsNotReported()
    {
        const string withBlankLineAbove = """
                                          using System;

                                          // About Linq

                                          using System.Linq;

                                          class C
                                          {
                                          }
                                          """;
        const string withoutBlankLineAbove = """
                                             using System;
                                             // About Linq

                                             using System.Linq;

                                             class C
                                             {
                                             }
                                             """;

        await Verify(withBlankLineAbove);
        await Verify(withoutBlankLineAbove);
    }

    /// <summary>
    /// Verifies that a blank line between two comments that lead a directive of the same group is not reported, with and
    /// without a blank line above the first comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-011")]
    public async Task BlankLineBetweenTwoCommentsLeadingDirectiveOfTheSameGroupIsNotReported()
    {
        const string withoutBlankLineAbove = """
                                             using System;
                                             // A

                                             // B
                                             using System.Linq;

                                             class C
                                             {
                                             }
                                             """;
        const string withBlankLineAbove = """
                                          using System;

                                          // A

                                          // B
                                          using System.Linq;

                                          class C
                                          {
                                          }
                                          """;

        await Verify(withoutBlankLineAbove);
        await Verify(withBlankLineAbove);
    }

    /// <summary>
    /// Verifies that a blank line above a comment that leads a directive of the same group behind a predecessor with a
    /// trailing comment is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-011")]
    public async Task BlankLineAboveCommentBehindPredecessorWithTrailingCommentIsNotReported()
    {
        const string testCode = """
                                using System; // trailing

                                // About Linq
                                using System.Linq;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a blank line above a comment that leads a directive of the same group is not reported inside a
    /// block-scoped namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-011")]
    public async Task BlankLineAboveCommentInsideBlockScopedNamespaceIsNotReported()
    {
        const string testCode = """
                                namespace N
                                {
                                    using System;

                                    // About Linq
                                    using System.Linq;

                                    class C
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a blank line above a comment that leads a directive of the same group is not reported inside a
    /// file-scoped namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-011")]
    public async Task BlankLineAboveCommentInsideFileScopedNamespaceIsNotReported()
    {
        const string testCode = """
                                namespace N;

                                using System;

                                // About Linq
                                using System.Linq;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a blank line above a directive of the same group that a comment does not lead is still reported,
    /// also when a comment leads another directive of the block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("SHARED-USING-011")]
    public async Task BlankLineAboveDirectiveWithoutCommentNextToCommentLedDirectiveIsReported()
    {
        const string testCode = """
                                using {|RH7207:System|};

                                // About Linq
                                using System.Linq;

                                using System.Text;

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 // About Linq
                                 using System.Linq;
                                 using System.Text;

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the code fix keeps the blank line above the comment of a directive it moves
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    public async Task CodeFixKeepsBlankLineAboveCommentOfMovedDirective()
    {
        const string testCode = """
                                using {|RH7207:Microsoft.CodeAnalysis|};

                                // About Linq
                                using System.Linq;
                                using System;

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 // About Linq
                                 using System.Linq;

                                 using Microsoft.CodeAnalysis;

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the code fix keeps the blank line above the comment of a directive that stays in place
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    public async Task CodeFixKeepsBlankLineAboveCommentOfDirectiveThatStaysInPlace()
    {
        const string testCode = """
                                using {|RH7207:Microsoft.CodeAnalysis|};
                                using System;

                                // About Linq
                                using System.Linq;

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 // About Linq
                                 using System.Linq;

                                 using Microsoft.CodeAnalysis;

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the code fix writes one blank line where several stood above the comment of a directive of the same
    /// group
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    public async Task CodeFixWritesOneBlankLineWhereSeveralStoodAboveComment()
    {
        const string testCode = """
                                using {|RH7207:System.Linq|};
                                using System;



                                // About Text
                                using System.Text;

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Linq;

                                 // About Text
                                 using System.Text;

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the code fix keeps the blank line that ends a file header above a comment that moves away from the top
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    public async Task CodeFixKeepsHeaderBlankLineAboveCommentThatMovesAwayFromTheTop()
    {
        const string testCode = """
                                // Header

                                // About Linq
                                using {|RH7207:System.Linq|};
                                using System;

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 // Header

                                 using System;

                                 // About Linq
                                 using System.Linq;

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the code fix keeps the blank line above an ordinary comment on the directive's line through a reorder
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    public async Task CodeFixKeepsBlankLineAboveOrdinaryCommentOnTheDirectivesLine()
    {
        const string testCode = """
                                using {|RH7207:Microsoft.CodeAnalysis|};
                                using System;

                                /* c */ using System.Linq;

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 /* c */ using System.Linq;

                                 using Microsoft.CodeAnalysis;

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the code fix writes no blank line above a comment that had none in the source, also when it moves the
    /// directive into the middle of its group
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    public async Task CodeFixWritesNoBlankLineAboveCommentThatHadNone()
    {
        const string testCode = """
                                using {|RH7207:System|};
                                using Microsoft.CodeAnalysis;
                                // About Linq
                                using System.Linq;

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 // About Linq
                                 using System.Linq;

                                 using Microsoft.CodeAnalysis;

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the code fix keeps the blank line above the comment of a moved directive under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    public async Task CodeFixKeepsBlankLineAboveCommentOfMovedDirectiveUnderCarriageReturnLineFeed()
    {
        var testCode = NormalizeToCarriageReturnLineFeed("""
                                                         using Microsoft.CodeAnalysis;

                                                         // About Linq
                                                         using System.Linq;
                                                         using System;

                                                         class C
                                                         {
                                                         }
                                                         """);
        var expected = NormalizeToCarriageReturnLineFeed("""
                                                         using System;

                                                         // About Linq
                                                         using System.Linq;

                                                         using Microsoft.CodeAnalysis;

                                                         class C
                                                         {
                                                         }
                                                         """);

        var actual = await ApplyCodeFixAsync(testCode);

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that the code fix writes one blank line where several stood above a comment under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    public async Task CodeFixWritesOneBlankLineWhereSeveralStoodAboveCommentUnderCarriageReturnLineFeed()
    {
        var testCode = NormalizeToCarriageReturnLineFeed("""
                                                         using System.Linq;
                                                         using System;



                                                         // About Text
                                                         using System.Text;

                                                         class C
                                                         {
                                                         }
                                                         """);
        var expected = NormalizeToCarriageReturnLineFeed("""
                                                         using System;
                                                         using System.Linq;

                                                         // About Text
                                                         using System.Text;

                                                         class C
                                                         {
                                                         }
                                                         """);

        var actual = await ApplyCodeFixAsync(testCode);

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that Fix All keeps the blank line above a comment that leads a directive of the same group in every block
    /// it organizes
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    public async Task FixAllKeepsBlankLineAboveCommentInEveryBlock()
    {
        const string testCode = """
                                using {|RH7207:System.Linq|};
                                using System;

                                // About Text
                                using System.Text;

                                namespace N
                                {
                                    using {|RH7207:System.Linq|};
                                    using System;

                                    /* c */ using System.IO;

                                    class C
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Linq;

                                 // About Text
                                 using System.Text;

                                 namespace N
                                 {
                                     using System;

                                     /* c */ using System.IO;
                                     using System.Linq;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a blank line in front of a verbatim <c>System</c> directive is inside the <c>System</c> group and
    /// is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    public async Task BlankLineInFrontOfAVerbatimSystemDirectiveIsReported()
    {
        const string testCode = """
                                using {|RH7207:System|};

                                using @System.IO;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a blank line in front of a <c>System</c> directive with whitespace between the tokens of its name is
    /// inside the <c>System</c> group and is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    public async Task BlankLineInFrontOfASystemDirectiveWithWhitespaceInItsNameIsReported()
    {
        const string testCode = """
                                using {|RH7207:System|};

                                using System . IO;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a directive whose name holds a Unicode escape belongs to the <c>System</c> group, so a block that
    /// places it behind another root is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    public async Task UnicodeEscapedSystemDirectiveBehindAnotherRootIsReported()
    {
        const string testCode = """
                                using {|RH7207:System|};

                                using Microsoft.Win32;

                                using \u0053ystem.IO;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a block whose names are grouped and ordered by their value is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    public async Task BlockGroupedAndOrderedByTheValueOfItsNamesIsNotReported()
    {
        const string testCode = """
                                using System;
                                using @System.IO;
                                using System/* x */.Linq;
                                using \u0053ystem.Text;
                                using global :: System.Xml;

                                using Microsoft.Win32;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that an alias of a predefined type in front of an alias group of names is reported on the whole directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-003")]
    public async Task AliasOfAPredefinedTypeInFrontOfAnAliasGroupOfNamesIsReported()
    {
        const string testCode = """
                                {|RH7207:using B = int;|}

                                using A = System.Text;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that an alias of a tuple type in front of an alias group of names is reported on the whole directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-003")]
    public async Task AliasOfATupleTypeInFrontOfAnAliasGroupOfNamesIsReported()
    {
        const string testCode = """
                                {|RH7207:using P = (int X, int Y);|}

                                using A = System.Text;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a block that ends with an alias of a predefined type as a group of its own is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    public async Task BlockEndingWithAnAliasOfAPredefinedTypeIsNotReported()
    {
        const string testCode = """
                                using A = System.Text;

                                using B = int;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a block that ends with an alias of a tuple type as a group of its own is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    public async Task BlockEndingWithAnAliasOfATupleTypeIsNotReported()
    {
        const string testCode = """
                                using System;

                                using A = System.Text;

                                using P = (int X, int Y);

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a global section that ends with an alias of a predefined type as a group of its own is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    [Requirement("SHARED-USING-002")]
    public async Task GlobalSectionEndingWithAnAliasOfAPredefinedTypeIsNotReported()
    {
        const string testCode = """
                                global using A = System.Text;

                                global using B = int;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the code fix moves an alias of a predefined type behind the alias groups of names
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-004")]
    public async Task CodeFixMovesAnAliasOfAPredefinedTypeBehindTheAliasGroupsOfNames()
    {
        const string testCode = """
                                {|RH7207:using B = int;|}

                                using A = System.Text;

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 using A = System.Text;

                                 using B = int;

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the code fix that moves an alias of a predefined type behind the alias groups of names under CRLF line
    /// endings, line endings of the result included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-004")]
    public async Task CodeFixMovesAnAliasOfAPredefinedTypeBehindTheAliasGroupsOfNamesWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                {|RH7207:using B = int;|}

                                using A = System.Text;

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 using A = System.Text;

                                 using B = int;

                                 class C
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies that Fix All moves the alias of a predefined type behind the alias groups of names in every block of the
    /// document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-004")]
    public async Task FixAllMovesAliasesOfPredefinedTypesInEveryBlock()
    {
        const string testCode = """
                                {|RH7207:using B = int;|}

                                using A = System.Text;

                                namespace N
                                {
                                    {|RH7207:using P = (int X, int Y);|}

                                    using A = System.Text;

                                    class C
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using A = System.Text;

                                 using B = int;

                                 namespace N
                                 {
                                     using A = System.Text;

                                     using P = (int X, int Y);

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the code fix removes the blank line in front of a verbatim <c>System</c> directive, which belongs
    /// to the <c>System</c> group
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-004")]
    public async Task CodeFixRemovesTheBlankLineInFrontOfAVerbatimSystemDirective()
    {
        const string testCode = """
                                using {|RH7207:System|};

                                using @System.IO;

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using @System.IO;

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a line that starts with <c>#</c> inside a comment between two groups is comment text,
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
                                using {|RH7207:System|};
                                /*
                                # Alpha helpers
                                */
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
                                 using System;

                                 /*
                                 # Alpha helpers
                                 */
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

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the indentation of a namespace with a body when a header without a blank line stands above
    /// the first directive and that directive moves away from the top
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-004")]
    [Requirement("FMT-USING-011")]
    public async Task CodeFixKeepsNamespaceIndentationBelowAHeader()
    {
        const string testCode = """
                                namespace N
                                {
                                    // Header
                                    using {|RH7207:Zeta.Alpha|};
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

                                     using Zeta.Alpha;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a blank line inside a group is reported also when a documentation comment stands behind the first
    /// directive, which it trails, and that the fix removes the blank line and keeps the comment there
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("SHARED-USING-008")]
    [Requirement("FMT-USING-005")]
    public async Task BlankLineInsideAGroupBehindATrailingDocumentationCommentIsReportedAndFixed()
    {
        const string testData = """
                                using {|RH7207:System|}; /// x

                                using System.Linq;

                                class C
                                {
                                }
                                """;
        const string fixedData = """
                                 using System; /// x
                                 using System.Linq;

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that a blank line between two groups behind a documentation comment that trails the directive in front of it is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    [Requirement("SHARED-USING-008")]
    public async Task NoDiagnosticForGroupsBehindTrailingDocumentationComments()
    {
        const string testData = """
                                using System; /// x
                                using System.Linq; /** y */

                                using Microsoft.Win32;

                                class C
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a missing blank line between two groups is reported when a delimited documentation comment stands behind
    /// the first group's directive, and that the fix inserts the blank line behind the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("SHARED-USING-008")]
    [Requirement("FMT-USING-005")]
    public async Task MissingBlankLineBetweenGroupsBehindATrailingDocumentationCommentIsReportedAndFixed()
    {
        const string testData = """
                                using {|RH7207:System|}; /** x */
                                using Microsoft.Win32;

                                class C
                                {
                                }
                                """;
        const string fixedData = """
                                 using System; /** x */

                                 using Microsoft.Win32;

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies the change of a block with a documentation comment behind each directive: the blank line inside the first group
    /// is what the rule reports, and the fix removes it, while the one between the groups stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("SHARED-USING-008")]
    public async Task BlankLineInsideAGroupIsReportedNextToAGroupBehindATrailingDocumentationComment()
    {
        const string testData = """
                                using {|RH7207:System|}; /// x

                                using System.Linq; /** y */

                                using Microsoft.Win32;

                                class C
                                {
                                    int _a;
                                }
                                """;
        const string fixedData = """
                                 using System; /// x
                                 using System.Linq; /** y */

                                 using Microsoft.Win32;

                                 class C
                                 {
                                     int _a;
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix places both documentation comments around an ordinary comment above their directive when the directive
    /// becomes the last one in front of a type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-DOC-015")]
    public async Task FixPlacesBothCommentsAroundAnOrdinaryCommentAboveTheirDirective()
    {
        const string testData = """
                                using {|RH7207:System.Text|}; /** a */ /* b */ /// c
                                using System.Linq;

                                class C
                                {
                                }
                                """;
        const string fixedData = """
                                 using System.Linq;

                                 /** a */
                                 /// c
                                 using System.Text; /* b */

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix places both <c>/** */</c> comments around an ordinary comment above their directive when the directive
    /// becomes the last one in front of a type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-DOC-015")]
    public async Task FixPlacesBothDelimitedCommentsAroundAnOrdinaryCommentAboveTheirDirective()
    {
        const string testData = """
                                using {|RH7207:System.Text|}; /** a */ /* b */ /** c */
                                using System.Linq;

                                class C
                                {
                                }
                                """;
        const string fixedData = """
                                 using System.Linq;

                                 /** a */
                                 /** c */
                                 using System.Text; /* b */

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that one space stands in front of the ordinary comment that stays behind the directive when the fix places the
    /// documentation comment in front of it above the directive, whether one or several spaces stand in front of the latter
    /// </summary>
    /// <param name="spaces">The spaces in front of the documentation comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" ", DisplayName = "One space")]
    [DataRow("    ", DisplayName = "Several spaces")]
    [Requirement("FMT-USING-006")]
    public async Task FixKeepsOneSpaceInFrontOfTheOrdinaryCommentBehindACommentThatMoves(string spaces)
    {
        var testData = $$"""
                         using {|RH7207:System.Text|};{{spaces}}/** a */ // b
                         using System.Linq;

                         class C
                         {
                         }
                         """;
        const string fixedData = """
                                 using System.Linq;

                                 /** a */
                                 using System.Text; // b

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                using {|#0:SYSTEM|};
                                using System;

                                namespace Example
                                {
                                    using {|#1:system.Text|};
                                    using System.Text;

                                    public class TestClass
                                    {
                                    }
                                }

                                namespace SYSTEM
                                {
                                    public class Helper
                                    {
                                    }
                                }

                                namespace system.Text
                                {
                                    public class Helper
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 using SYSTEM;

                                 namespace Example
                                 {
                                     using System.Text;

                                     using system.Text;

                                     public class TestClass
                                     {
                                     }
                                 }

                                 namespace SYSTEM
                                 {
                                     public class Helper
                                     {
                                     }
                                 }

                                 namespace system.Text
                                 {
                                     public class Helper
                                     {
                                     }
                                 }
                                 """;

        // Verifies that exact and case-variant System roots form separate groups across compilation-unit and block-namespace scopes
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}