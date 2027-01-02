using System;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3102CodeMustNotContainEmptyStatementsAnalyzer"/> and <see cref="RH3102CodeMustNotContainEmptyStatementsCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH3102CodeMustNotContainEmptyStatementsAnalyzerTests : BatchCodeFixTestsBase<RH3102CodeMustNotContainEmptyStatementsAnalyzer, RH3102CodeMustNotContainEmptyStatementsCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying empty statement in method body is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3102-001")]
    [Requirement("RH3102-002")]
    [Requirement("RH3102-003")]
    public async Task EmptyStatementInMethodBodyIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run()
                                    {
                                        {|#0:;|}
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public void Run()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3102CodeMustNotContainEmptyStatementsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying empty statement after valid statement is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3102-001")]
    [Requirement("RH3102-002")]
    [Requirement("RH3102-003")]
    public async Task EmptyStatementAfterValidStatementIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run()
                                    {
                                        int x = 5;
                                        {|#0:;|}
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public void Run()
                                     {
                                         int x = 5;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3102CodeMustNotContainEmptyStatementsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying empty statement in if block is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3102-001")]
    [Requirement("RH3102-002")]
    [Requirement("RH3102-003")]
    public async Task EmptyStatementInIfBlockIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run(bool condition)
                                    {
                                        if (condition)
                                        {
                                            {|#0:;|}
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public void Run(bool condition)
                                     {
                                         if (condition)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3102CodeMustNotContainEmptyStatementsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying empty statement in while loop is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3102-001")]
    [Requirement("RH3102-002")]
    [Requirement("RH3102-003")]
    public async Task EmptyStatementInWhileLoopIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run()
                                    {
                                        while (true)
                                        {
                                            {|#0:;|}
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public void Run()
                                     {
                                         while (true)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3102CodeMustNotContainEmptyStatementsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying empty statement in for loop is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3102-001")]
    [Requirement("RH3102-002")]
    [Requirement("RH3102-003")]
    public async Task EmptyStatementInForLoopIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run()
                                    {
                                        for (int i = 0; i < 10; i++)
                                        {
                                            {|#0:;|}
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public void Run()
                                     {
                                         for (int i = 0; i < 10; i++)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3102CodeMustNotContainEmptyStatementsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying empty statement in switch case is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3102-001")]
    [Requirement("RH3102-002")]
    [Requirement("RH3102-003")]
    public async Task EmptyStatementInSwitchCaseIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run(int value)
                                    {
                                        switch (value)
                                        {
                                            case 1:
                                                {|#0:;|}
                                                break;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public void Run(int value)
                                     {
                                         switch (value)
                                         {
                                             case 1:
                                                 break;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3102CodeMustNotContainEmptyStatementsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying empty statement in try block is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3102-001")]
    [Requirement("RH3102-002")]
    [Requirement("RH3102-003")]
    public async Task EmptyStatementInTryBlockIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                public class Test
                                {
                                    public void Run()
                                    {
                                        try
                                        {
                                            {|#0:;|}
                                        }
                                        catch (Exception)
                                        {
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 public class Test
                                 {
                                     public void Run()
                                     {
                                         try
                                         {
                                         }
                                         catch (Exception)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3102CodeMustNotContainEmptyStatementsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying the fix is not offered for an embedded empty statement that cannot be removed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3102-004")]
    public async Task FixIsNotOfferedForEmbeddedEmptyStatement()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run(bool condition)
                                    {
                                        if (condition)
                                            ;
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testCode,
                                                   RH3102CodeMustNotContainEmptyStatementsAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<EmptyStatementSyntax>()
                                                               .Single()
                                                               .SemicolonToken
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying the fix is not offered when a comment is attached to the empty statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3102-004")]
    public async Task FixIsNotOfferedWhenCommentIsAttachedToEmptyStatement()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run()
                                    {
                                        ; // why
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testCode,
                                                   RH3102CodeMustNotContainEmptyStatementsAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<EmptyStatementSyntax>()
                                                               .Single()
                                                               .SemicolonToken
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying that no code fix is offered when a documentation comment is attached to the empty statement,
    /// because removing the statement would discard it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3102-004")]
    public async Task VerifyDocumentationCommentedEmptyStatementIsNotOfferedACodeFix()
    {
        const string codeFixData = """
                                   internal class TestClass
                                   {
                                       private static void Method()
                                       {
                                           /// <summary>Deliberate no-op placeholder.</summary>
                                           ;
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH3102CodeMustNotContainEmptyStatementsAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<EmptyStatementSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies empty statements in a block, as the body of a loop, and after a label are reported on the semicolon
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3102-001")]
    [Requirement("RH3102-002")]
    public async Task EmptyStatementsInBlockLoopBodyAndLabelAreReportedOnTheSemicolon()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        {|RH3102:;|}
                                        while (b) {|RH3102:;|}
                                        L: {|RH3102:;|}
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the fix removes empty statements of a block and of a switch section together with their lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3102-003")]
    public async Task FixRemovesTheLinesOfEmptyStatementsInBlockAndSwitchSection()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        {|RH3102:;|}
                                        a++;
                                        switch (a)
                                        {
                                            case 1:
                                                {|RH3102:;|}
                                                break;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;
                                         switch (a)
                                         {
                                             case 1:
                                                 break;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies embedded and labeled empty statements, and an empty statement with a trailing comment, are reported
    /// without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3102-004")]
    public async Task EmbeddedLabeledAndCommentedEmptyStatementsAreReportedWithoutACodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool b)
                                    {
                                        while (b) {|RH3102:;|}
                                        for (;;) {|RH3102:;|}
                                    }

                                    void N()
                                    {
                                        L: {|RH3102:;|}
                                        {|RH3102:;|} // done
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies that removing an empty statement behind another statement on the same line leaves the next statement on
    /// its own line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task FixOfEmptyStatementBehindAStatementKeepsTheNextLineOnItsOwn()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++; ;
                                        a++;
                                    }
                                }
                                """;

        const string expectedCode = """
                                    class C
                                    {
                                        void M(int a)
                                        {
                                            a++;
                                            a++;
                                        }
                                    }
                                    """;

        Assert.AreEqual(expectedCode, await ApplyCodeFixAsync(testCode));
    }

    /// <summary>
    /// Verifies that removing an empty statement behind a statement keeps the line break in front of the next statement,
    /// under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsTheNextStatementOnItsLine()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++; {|RH3102:;|}
                                        a++;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;
                                         a++;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
        AssertFormattingChangesNothing(fixedCode);
    }

    /// <summary>
    /// Verifies that a Fix All in the project, which applies the fixes in document order, started from a document without a
    /// hiding carrier, removes the empty statement in that document and leaves a second document that holds one as it is, with
    /// its diagnostic still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-012")]
    public async Task FixAllInTheProjectLeavesADocumentWithAHidingCarrierUnchanged()
    {
        const string source = """
                              public class Test
                              {
                                  public void Run()
                                  {
                                      {|RH3102:;|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   public class Test
                                   {
                                       public void Run()
                                       {
                                       }
                                   }
                                   """;
        const string otherSource = """
                                   public class Other
                                   {
                                       public void Run(int a)
                                       {
                                   #if !X
                                           /*
                                   #else
                                           var s = @"
                                           */
                                           a = 1; //";
                                   #endif
                                           {|RH3102:;|}
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", otherSource));
                         test.FixedState.Sources.Add(("/0/Test1.cs", otherSource));

                         // The diagnostic in the carrier document stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                         test.NumberOfFixAllInDocumentIterations = 1;
                         test.NumberOfFixAllInProjectIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies the example of RH3102-004: a <c>///</c> or <c>/** */</c> comment behind the <c>;</c>, a comment line above it, and a
    /// <c>///</c> comment behind the statement in front of it withhold the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3102-004")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task CommentThatStartsBehindTheStatementOrInFrontOfItWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void O()
                                    {
                                        {|RH3102:;|} /// done
                                        {|RH3102:;|} /** done */
                                        // above
                                        {|RH3102:;|}
                                        O(); /// behind the call
                                        {|RH3102:;|}
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testCode);
    }

    /// <summary>
    /// Verifies that a <c>///</c> comment behind the opening brace in front of the empty statement withholds the fix, because removing
    /// the statement would remove the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3102-004")]
    public async Task DocumentationCommentBehindTheOpeningBraceAboveTheStatementWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    { /// c
                                        {|RH3102:;|}
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testCode);
    }

    /// <summary>
    /// Verifies that the fix is offered where documentation comments are not parsed, and that a <c>///</c> or <c>/** */</c> comment behind the code on
    /// the line above the empty statement stays there, as a <c>//</c> or <c>/* */</c> comment does
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3102-004")]
    public async Task DocumentationCommentsBehindTheCodeAboveTheStatementStayWithoutDocumentationParsing()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    { /// c
                                        {|RH3102:;|}
                                        M(); /// behind
                                        {|RH3102:;|}
                                        M(); /** behind */
                                        {|RH3102:;|}
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     { /// c
                                         M(); /// behind
                                         M(); /** behind */
                                     }
                                 }
                                 """;

        await VerifyCodeFixWhereDocumentationIsNotParsed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a <c>///</c> or <c>/** */</c> comment behind the <c>;</c>, and one on the line above it, withholds the fix in every
    /// documentation mode, as a <c>//</c> or <c>/* */</c> comment does
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3102-004")]
    public async Task DocumentationCommentBehindOrAboveTheStatementWithholdsTheFixInEveryDocumentationMode()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        {|RH3102:;|} /// done
                                        {|RH3102:;|} /** done */
                                        /// above
                                        {|RH3102:;|}
                                        /** above */
                                        {|RH3102:;|}
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies the example of RH3102-004: a <c>//</c> comment behind the call in front and a <c>///</c> comment on a line of its own below
    /// the empty statement stay as written, and the fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3102-004")]
    public async Task CommentLineBelowTheStatementAndOrdinaryCommentInFrontKeepTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        M(); // call
                                        {|RH3102:;|}
                                        M();
                                        {|RH3102:;|}
                                        /// next
                                        M();
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                         M(); // call
                                         M();
                                         /// next
                                         M();
                                     }
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a <c>///</c> or <c>/** */</c> comment behind the <c>;</c> withholds the fix inside an interpolated string that
    /// spans lines, where RH5104 does not report the comment, under LF and CRLF
    /// </summary>
    /// <param name="comment">Comment under test</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// note")]
    [DataRow("/** note */")]
    [Requirement("RH3102-004")]
    public async Task DocumentationCommentBehindTheStatementInsideAnInterpolatedStringWithholdsTheFix(string comment)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"""
                                        {F(() =>
                                        {
                                            {|RH3102:;|} COMMENT
                                            return 1;
                                        })}
                                        """;
                                }
                                """";

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode.Replace("COMMENT", comment, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and the fix result under LF and under CRLF
    /// </summary>
    /// <param name="testCode">The source with markup and LF line endings</param>
    /// <param name="fixedCode">The fixed source with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyUnderBothLineEndings(string testCode, string fixedCode)
    {
        await Verify(testCode, fixedCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run()
                                    {
                                        {|#0:;|}
                                        {|#1:;|}
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public void Run()
                                     {
                                     }
                                 }
                                 """;

        // Verifying multiple consecutive empty statements are reported and fixed
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3102CodeMustNotContainEmptyStatementsAnalyzer.DiagnosticId, MessageFormat, 2),
                                  config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}