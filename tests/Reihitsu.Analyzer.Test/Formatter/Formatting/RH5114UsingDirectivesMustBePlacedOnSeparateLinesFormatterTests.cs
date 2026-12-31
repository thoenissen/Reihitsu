using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzer"/>
/// </summary>
[TestClass]
public class RH5114UsingDirectivesMustBePlacedOnSeparateLinesFormatterTests : FormatterTestsBase<RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter splits same-group directives separated by a space
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterSplitsSpaceSeparatedDirectives()
    {
        const string input = """
                             using System.Collections.Generic; {|#0:using System.Linq;|}

                             internal class TestClass
                             {
                                 private int _value;
                             }
                             """;
        const string fixedData = """
                                 using System.Collections.Generic;
                                 using System.Linq;

                                 internal class TestClass
                                 {
                                     private int _value;
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter keeps a block comment on the line of the previous directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterKeepsBlockCommentOnThePreviousLine()
    {
        const string input = """
                             using System; /* core */ {|#0:using System.Linq;|}

                             internal class TestClass
                             {
                                 private int _value;
                             }
                             """;
        const string fixedData = """
                                 using System; /* core */
                                 using System.Linq;

                                 internal class TestClass
                                 {
                                     private int _value;
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter splits directives of different groups and separates the groups by a blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterSplitsCrossGroupDirectivesWithBlankLine()
    {
        const string input = """
                             using System; {|#0:using Microsoft.Win32;|}

                             internal class TestClass
                             {
                                 private int _value;
                             }
                             """;
        const string fixedData = """
                                 using System;

                                 using Microsoft.Win32;

                                 internal class TestClass
                                 {
                                     private int _value;
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter splits directives sharing a line inside a block namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterSplitsDirectivesInsideNamespace()
    {
        const string input = """
                             namespace Example
                             {
                                 using System; {|#0:using System.Linq;|}

                                 internal class TestClass
                                 {
                                     private int _value;
                                 }
                             }
                             """;
        const string fixedData = """
                                 namespace Example
                                 {
                                     using System;
                                     using System.Linq;

                                     internal class TestClass
                                     {
                                         private int _value;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter splits directives sharing a line in a block that a preprocessor directive keeps from being reordered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterSplitsDirectivesInBlockWithPreprocessorDirective()
    {
        const string input = """
                             using System.Linq; {|#0:using System;|}
                             #pragma warning disable CS8019
                             using System.IO;
                             #pragma warning restore CS8019

                             internal class TestClass
                             {
                                 private int _value;
                             }
                             """;
        const string fixedData = """
                                 using System.Linq;
                                 using System;
                                 #pragma warning disable CS8019
                                 using System.IO;
                                 #pragma warning restore CS8019

                                 internal class TestClass
                                 {
                                     private int _value;
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter splits the using directives from an extern alias directive in front of them, in the file and in a block
    /// namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public async Task VerifyFormatterSplitsDirectivesBehindExternAliasDirective()
    {
        const string input = """
                             extern alias X; {|RH5114:using System;|}

                             namespace N
                             {
                                 extern alias Y; {|RH5114:using System.IO;|}

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;
        const string fixedData = """
                                 extern alias X;

                                 using System;

                                 namespace N
                                 {
                                     extern alias Y;

                                     using System.IO;

                                     class C
                                     {
                                         int x;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the formatter splits the using directives from a file-scoped namespace's head in front of them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public async Task VerifyFormatterSplitsDirectivesBehindFileScopedNamespaceHead()
    {
        const string input = """
                             namespace N; {|RH5114:using System;|} {|RH5114:using System.Linq;|}
                             class C
                             {
                                 int x;
                             }
                             """;
        const string fixedData = """
                                 namespace N;

                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    #endregion // Tests
}