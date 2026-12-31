using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer"/>
/// </summary>
[TestClass]
public class RH7207UsingDirectivesShouldBeOrganizedIntoGroupsFormatterTests : FormatterTestsBase<RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter sorts and groups using directives
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string input = """
                             using {|#0:Bravo|};
                             using Alpha.Sub;
                             using static System.Math;
                             using System;
                             using Alpha;
                             using TextAlias = System.String;
                             
                             internal class Example;
                             
                             namespace Alpha
                             {
                                 internal class Placeholder;
                             }
                             
                             namespace Alpha.Sub
                             {
                                 internal class Placeholder;
                             }
                             
                             namespace Bravo
                             {
                                 internal class Placeholder;
                             }
                             """;
        const string fixedData = """
                                 using System;
                                 
                                 using Alpha;
                                 using Alpha.Sub;
                                 
                                 using Bravo;
                                 
                                 using static System.Math;
                                 
                                 using TextAlias = System.String;
                                 
                                 internal class Example;
                                 
                                 namespace Alpha
                                 {
                                     internal class Placeholder;
                                 }
                                 
                                 namespace Alpha.Sub
                                 {
                                     internal class Placeholder;
                                 }
                                 
                                 namespace Bravo
                                 {
                                     internal class Placeholder;
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter separates a global-qualified case variant from the exact System group without detaching its comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task GlobalQualifiedCaseVariantMatchesAnalyzerGroupingAndIsIdempotent()
    {
        const string input = """
                             using {|#0:global::SYSTEM.Text|}; // Keep with the case variant
                             using System.Text;

                             namespace SYSTEM.Text
                             {
                                 internal class Placeholder;
                             }
                             """;
        const string fixedData = """
                                 using System.Text;

                                 using global::SYSTEM.Text; // Keep with the case variant

                                 namespace SYSTEM.Text
                                 {
                                     internal class Placeholder;
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the analyzer and the formatter treat the directives of the compilation unit and of a namespace as separate blocks
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-001")]
    public async Task FormatterOrdersEveryUsingBlockOnItsOwn()
    {
        const string input = """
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

                             namespace Reihitsu.Core
                             {
                                 internal class Placeholder;
                             }
                             """;
        const string fixedData = """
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

                                 namespace Reihitsu.Core
                                 {
                                     internal class Placeholder;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the analyzer and the formatter order regular, then static, then alias directives
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-003")]
    public async Task FormatterPlacesRegularThenStaticThenAliasDirectives()
    {
        const string input = """
                             using static {|RH7207:System.Math|};
                             using A = System.Text;
                             using System;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string fixedData = """
                                 using System;

                                 using static System.Math;

                                 using A = System.Text;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the analyzer and the formatter group directives by section, kind, and root namespace, and aliases by their target
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-004")]
    public async Task FormatterGroupsBySectionKindAndRootNamespace()
    {
        const string input = """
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

                             namespace Microsoft.CodeAnalysis
                             {
                                 internal class SyntaxNode;
                             }

                             namespace Reihitsu.Core
                             {
                                 internal class CasingUtilities;
                             }
                             """;
        const string fixedData = """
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

                                 namespace Microsoft.CodeAnalysis
                                 {
                                     internal class SyntaxNode;
                                 }

                                 namespace Reihitsu.Core
                                 {
                                     internal class CasingUtilities;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the analyzer and the formatter place only the exact System root first and treat a case variant as an ordinary root
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-005")]
    public async Task FormatterPlacesOnlyTheExactSystemRootFirst()
    {
        const string input = """
                             using {|RH7207:System.Linq|};
                             using SYSTEM.Text;
                             using System;

                             class C
                             {
                                 int x;
                             }

                             namespace SYSTEM.Text
                             {
                                 internal class Placeholder;
                             }
                             """;
        const string fixedData = """
                                 using System;
                                 using System.Linq;

                                 using SYSTEM.Text;

                                 class C
                                 {
                                     int x;
                                 }

                                 namespace SYSTEM.Text
                                 {
                                     internal class Placeholder;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the analyzer and the formatter order the other roots alphabetically and keep roots that differ only in case as separate groups
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-006")]
    public async Task FormatterOrdersOtherRootsAlphabetically()
    {
        const string input = """
                             using {|RH7207:Systematic|};
                             using system.Text;
                             using foo.Bar;
                             using Foo.Baz;
                             using System;

                             class C
                             {
                                 int x;
                             }

                             namespace Systematic
                             {
                                 internal class Placeholder;
                             }

                             namespace system.Text
                             {
                                 internal class Placeholder;
                             }

                             namespace foo.Bar
                             {
                                 internal class Placeholder;
                             }

                             namespace Foo.Baz
                             {
                                 internal class Placeholder;
                             }
                             """;
        const string fixedData = """
                                 using System;

                                 using Foo.Baz;

                                 using foo.Bar;

                                 using system.Text;

                                 using Systematic;

                                 class C
                                 {
                                     int x;
                                 }

                                 namespace Systematic
                                 {
                                     internal class Placeholder;
                                 }

                                 namespace system.Text
                                 {
                                     internal class Placeholder;
                                 }

                                 namespace foo.Bar
                                 {
                                     internal class Placeholder;
                                 }

                                 namespace Foo.Baz
                                 {
                                     internal class Placeholder;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the analyzer and the formatter sort aliases by alias name within the group of their target root
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-007")]
    public async Task FormatterSortsAliasesByAliasNameWithinTheirGroup()
    {
        const string input = """
                             using Zeta = {|RH7207:System.Text.StringBuilder|};
                             using Beta = Microsoft.CodeAnalysis.SyntaxNode;
                             using Alpha = Microsoft.CodeAnalysis.SyntaxToken;
                             using Gamma = System.Console;

                             class C
                             {
                                 int x;
                             }

                             namespace Microsoft.CodeAnalysis
                             {
                                 internal class SyntaxNode;
                             }

                             namespace Microsoft.CodeAnalysis
                             {
                                 internal class SyntaxToken;
                             }
                             """;
        const string fixedData = """
                                 using Gamma = System.Console;
                                 using Zeta = System.Text.StringBuilder;

                                 using Alpha = Microsoft.CodeAnalysis.SyntaxToken;
                                 using Beta = Microsoft.CodeAnalysis.SyntaxNode;

                                 class C
                                 {
                                     int x;
                                 }

                                 namespace Microsoft.CodeAnalysis
                                 {
                                     internal class SyntaxNode;
                                 }

                                 namespace Microsoft.CodeAnalysis
                                 {
                                     internal class SyntaxToken;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the analyzer and the formatter keep directives whose keys differ only in case in their source order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-007")]
    public async Task FormatterKeepsEqualKeysInTheirSourceOrder()
    {
        const string input = """
                             using {|RH7207:System.Xml|};
                             using System.collections;
                             using System.Collections;

                             class C
                             {
                                 int x;
                             }

                             namespace System.collections
                             {
                                 internal class Placeholder;
                             }
                             """;
        const string fixedData = """
                                 using System.collections;
                                 using System.Collections;
                                 using System.Xml;

                                 class C
                                 {
                                     int x;
                                 }

                                 namespace System.collections
                                 {
                                     internal class Placeholder;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the analyzer and the formatter expect a blank line between two groups and none within a group
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-008")]
    public async Task FormatterPlacesABlankLineBetweenGroupsAndNoneWithinAGroup()
    {
        const string input = """
                             using {|RH7207:System|};

                             using System.Linq;
                             using Microsoft.CodeAnalysis;

                             class C
                             {
                                 int x;
                             }

                             namespace Microsoft.CodeAnalysis
                             {
                                 internal class Placeholder;
                             }
                             """;
        const string fixedData = """
                                 using System;
                                 using System.Linq;

                                 using Microsoft.CodeAnalysis;

                                 class C
                                 {
                                     int x;
                                 }

                                 namespace Microsoft.CodeAnalysis
                                 {
                                     internal class Placeholder;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the analyzer reports and the formatter does not reorder a block containing a conditional directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    public async Task FormatterKeepsAReportedBlockWithAConditionalDirective()
    {
        const string input = """
                             using {|RH7207:System.Linq|};
                             #if DEBUG
                             using System.Diagnostics;
                             #endif
                             using System;

                             class C
                             {
                                 int x;
                             }
                             """;

        await VerifyFormatterKeepsReportedShape(input);
    }

    /// <summary>
    /// Verifies that the formatter keeps a reported block with a directive that the parser keeps with skipped text behind one of its directives
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    public async Task FormatterKeepsAReportedBlockWithADirectiveNextToSkippedText()
    {
        const string input = """
                             using {|RH7207:System.Linq|};
                             #pragma foo
                             )
                             using System;

                             class C
                             {
                                 int x;
                             }
                             """;

        await VerifyFormatterKeepsReportedShape(input);
    }

    /// <summary>
    /// Verifies the specification example: the analyzer reports a block whose first directive is led by a nullable directive, and the formatter reorders it with the directive at the top so that it is no longer reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    public async Task FormatterOrganizesAReportedBlockLedByANullableDirective()
    {
        const string input = """
                             #nullable enable
                             using {|RH7207:System.Linq|};
                             using System;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string fixedData = """
                                 #nullable enable
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies the specification example: the analyzer reports a block led by a nullable directive in canonical order without its group blank line, and the formatter adds the blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    public async Task FormatterAddsTheGroupBlankLineToABlockLedByANullableDirective()
    {
        const string input = """
                             #nullable enable
                             using {|RH7207:System|};
                             using Microsoft.Win32;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string fixedData = """
                                 #nullable enable
                                 using System;

                                 using Microsoft.Win32;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies the change doc's region case: the analyzer reports a block opened by a region, and the formatter reorders it and frames the region so that it is no longer reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    public async Task FormatterOrganizesAReportedBlockOpenedByARegion()
    {
        const string input = """
                             #region Usings
                             using {|RH7207:System.Linq|};
                             using System;
                             #endregion

                             class C
                             {
                                 int x;
                             }
                             """;
        const string fixedData = """
                                 #region Usings

                                 using System;
                                 using System.Linq;

                                 #endregion // Usings

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies the change doc's case of a comment behind a blank line below a header directive: the formatter keeps the directive, the blank line, and the comment at the top, and the result is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    public async Task FormatterKeepsTheHeaderOfAReportedBlockLedByANullableDirectiveAtTheTop()
    {
        const string input = """
                             #nullable enable

                             // About Linq
                             using {|RH7207:System.Linq|};
                             using System;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string fixedData = """
                                 #nullable enable

                                 // About Linq
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies the specification example: the analyzer reports a block behind a conditional group, and the formatter does not reorder it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    public async Task FormatterKeepsAReportedBlockBehindAConditionalGroup()
    {
        const string input = """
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

        await VerifyFormatterKeepsReportedShape(input);
    }

    /// <summary>
    /// Verifies the specification example: the analyzer reports a block that a conditional group encloses, and the formatter does not reorder it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    public async Task FormatterKeepsAReportedBlockEnclosedByAConditionalGroup()
    {
        const string input = """
                             #if !LEGACY
                             using {|RH7207:System.Linq|};
                             using System;
                             #endif

                             class C
                             {
                                 int x;
                             }
                             """;

        await VerifyFormatterKeepsReportedShape(input);
    }

    /// <summary>
    /// Verifies that the blank lines the formatter writes around a region inside a block in canonical order are not reported,
    /// before or after formatting
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    public async Task FormattedBlankLinesAroundARegionInsideAGroupAreNotReported()
    {
        const string input = """
                             using System;
                             #region Extra
                             using System.Linq;
                             #endregion
                             using Microsoft.Win32;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string fixedData = """
                                 using System;

                                 #region Extra

                                 using System.Linq;

                                 #endregion // Extra

                                 using Microsoft.Win32;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that a conditional directive after the last using directive does not keep the analyzer and the formatter from organizing the block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    public async Task FormatterOrganizesABlockFollowedByAConditionalDirective()
    {
        const string input = """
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
        const string fixedData = """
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

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter's output for a single-line comment that leads a directive of the same group, with the
    /// blank line above it, stays unchanged and is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    public async Task FormattedBlankLineAboveSingleLineCommentIsNotReported()
    {
        const string input = """
                             using System;

                             // About Linq
                             using System.Linq;

                             internal class Example;
                             """;

        await VerifyFormatter(input);
    }

    /// <summary>
    /// Verifies that the formatter's output for a delimited documentation comment that leads a directive of the same group,
    /// with the blank line above it, stays unchanged and is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    public async Task FormattedBlankLineAboveDelimitedDocumentationCommentIsNotReported()
    {
        const string input = """
                             using System;

                             /** About Text */
                             using System.Text;

                             internal class Example;
                             """;

        await VerifyFormatter(input);
    }

    /// <summary>
    /// Verifies that the formatter keeps the blank line above an ordinary comment on the directive's line and that the
    /// analyzer does not report it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    public async Task FormattedBlankLineAboveOrdinaryCommentOnTheDirectivesLineIsNotReported()
    {
        const string input = """
                             using System;

                             /* c */ using System.Linq;

                             internal class Example;
                             """;

        await VerifyFormatter(input);
    }

    /// <summary>
    /// Verifies that the formatter adds the blank line above a comment that leads a directive of the same group and that
    /// the analyzer does not report its output
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    public async Task FormatterOutputWithBlankLineAddedAboveCommentIsNotReported()
    {
        const string input = """
                             using System;
                             // About Linq
                             using System.Linq;

                             internal class Example;
                             """;
        const string fixedData = """
                                 using System;

                                 // About Linq
                                 using System.Linq;

                                 internal class Example;
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter keeps the blank line above the comment of a directive it moves and that the analyzer
    /// does not report its output
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-002")]
    public async Task FormatterOutputOfReorderWithBlankLineAboveCommentIsNotReported()
    {
        const string input = """
                             using {|#0:Alpha|};

                             // About Linq
                             using System.Linq;
                             using System;

                             internal class Example;

                             namespace Alpha
                             {
                                 internal class Placeholder;
                             }
                             """;
        const string fixedData = """
                                 using System;

                                 // About Linq
                                 using System.Linq;

                                 using Alpha;

                                 internal class Example;

                                 namespace Alpha
                                 {
                                     internal class Placeholder;
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the analyzer and the formatter agree that a verbatim directive belongs to the <c>System</c> group
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-004")]
    public async Task FormatterPlacesAVerbatimDirectiveInTheSystemGroup()
    {
        const string input = """
                             using {|RH7207:Microsoft.Win32|};
                             using @System.IO;
                             using System;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string fixedData = """
                                 using System;
                                 using @System.IO;

                                 using Microsoft.Win32;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the analyzer and the formatter agree that an alias of a predefined type forms the last group of its
    /// section
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-004")]
    public async Task FormatterPlacesAnAliasOfAPredefinedTypeInTheLastGroup()
    {
        const string input = """
                             using {|RH7207:System|};

                             using B = int;

                             using A = System.Text;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string fixedData = """
                                 using System;

                                 using A = System.Text;

                                 using B = int;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that a block that ends with an alias of a predefined type stays unchanged and unreported after formatting
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-004")]
    public async Task FormatterKeepsAnAliasOfAPredefinedTypeInTheLastGroup()
    {
        const string input = """
                             using A = System.Text;

                             using B = int;

                             class C
                             {
                                 int x;
                             }
                             """;

        await VerifyFormatter(input);
    }

    /// <summary>
    /// Verifies that the rule reports nothing in the result where sorting puts a <c>///</c> comment directly below the one behind the
    /// opening brace of a namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-BLANK-007")]
    public async Task FormatterOutputWithSortedCommentsBelowANamespaceBraceIsNotReported()
    {
        const string source = """
                              namespace N
                              { /// t
                                  using {|RH7207:Microsoft.Win32|};
                                  /// v
                                  using System.Text;

                                  class C
                                  {
                                      int x;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   namespace N
                                   { /// t
                                       /// v
                                       using System.Text;

                                       using Microsoft.Win32;

                                       class C
                                       {
                                           int x;
                                       }
                                   }
                                   """;

        await VerifyFormatter(source, fixedSource);
    }

    #endregion // Tests
}