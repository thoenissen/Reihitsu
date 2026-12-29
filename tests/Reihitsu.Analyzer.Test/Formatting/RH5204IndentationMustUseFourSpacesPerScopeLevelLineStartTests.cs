using System;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for <see cref="RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer"/> and <see cref="RH5204IndentationMustUseFourSpacesPerScopeLevelCodeFixProvider"/>
/// that decide which lines are judged: the scope around a line decides its indentation, not the token the line starts with
/// </summary>
[TestClass]
public class RH5204IndentationMustUseFourSpacesPerScopeLevelLineStartTests : BatchCodeFixTestsBase<RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer, RH5204IndentationMustUseFourSpacesPerScopeLevelCodeFixProvider>
{
    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that a member, an accessor, and a statement are reported whatever token they start with, that every attribute list and the token behind the last one are reported on their own, and that the fix moves each line to its level
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-005")]
    [Requirement("RH5204-006")]
    public async Task MisindentedMembersAccessorsAndStatementsAndTheirAttributeListsAreReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                  {|RH5204:[|}Obsolete]
                                    {|RH5204:class|} C
                                {
                                      {|RH5204:int|} _a;

                                  {|RH5204:[|}Obsolete]
                                      {|RH5204:public|} int _b;

                                      {|RH5204:[|}Obsolete]
                                    int P
                                    {
                                          {|RH5204:[|}Obsolete]
                                      {|RH5204:get|};
                                    }

                                    void M(int x, int y)
                                    {
                                          {|RH5204:M|}(1, 2);
                                      {|RH5204:var|} z = 1;
                                          {|RH5204:(|}x, y) = (y, z);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 [Obsolete]
                                 class C
                                 {
                                     int _a;

                                     [Obsolete]
                                     public int _b;

                                     [Obsolete]
                                     int P
                                     {
                                         [Obsolete]
                                         get;
                                     }

                                     void M(int x, int y)
                                     {
                                         M(1, 2);
                                         var z = 1;
                                         (x, y) = (y, z);
                                     }
                                 }
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a statement that starts with an identifier, a type, an operator, or a parenthesis, an unbraced embedded statement, a local function, and an enum member behind an attribute list are reported and moved to their levels
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-006")]
    public async Task StatementsThatStartWithATypeAnOperatorOrAParenthesisAndEnumMembersAreReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int x, int y)
                                    {
                                          {|RH5204:M|}(1, 2);
                                      {|RH5204:var|} z = 1;
                                          {|RH5204:++|}x;
                                        while (x < z)
                                        {|RH5204:M|}(x, y);
                                          {|RH5204:(|}x, y) = (y, x);

                                      {|RH5204:int|} N() => x;
                                    }
                                }

                                enum E
                                {
                                      {|RH5204:[|}Obsolete]
                                  {|RH5204:A|}
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(int x, int y)
                                     {
                                         M(1, 2);
                                         var z = 1;
                                         ++x;
                                         while (x < z)
                                             M(x, y);
                                         (x, y) = (y, x);

                                         int N() => x;
                                     }
                                 }

                                 enum E
                                 {
                                     [Obsolete]
                                     A
                                 }
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that every attribute list of a type and the token behind the last one are reported and fixed, in the file and in another type, and that an attribute list in the right column is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-006")]
    public async Task AttributeListsOfATypeInTheFileAndInAnotherTypeAreReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                  {|RH5204:[|}Obsolete]
                                    {|RH5204:[|}Serializable]
                                      {|RH5204:public|} class C
                                {
                                    [Obsolete]
                                    [CLSCompliant(false)]
                                      {|RH5204:class|} D
                                    {
                                    }

                                      {|RH5204:[|}Obsolete]
                                    delegate void E();
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 [Obsolete]
                                 [Serializable]
                                 public class C
                                 {
                                     [Obsolete]
                                     [CLSCompliant(false)]
                                     class D
                                     {
                                     }

                                     [Obsolete]
                                     delegate void E();
                                 }
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the attribute list of a struct, an enum, an interface, a record, and a delegate in a namespace, and the token behind it, are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-006")]
    public async Task AttributeListsOfEveryKindOfTypeInANamespaceAreReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                namespace N
                                {
                                  {|RH5204:[|}Obsolete]
                                      {|RH5204:struct|} A
                                    {
                                    }

                                  {|RH5204:[|}Obsolete]
                                      {|RH5204:enum|} B
                                    {
                                    }

                                  {|RH5204:[|}Obsolete]
                                      {|RH5204:interface|} I
                                    {
                                    }

                                  {|RH5204:[|}Obsolete]
                                      {|RH5204:record|} R;

                                  {|RH5204:[|}Obsolete]
                                      {|RH5204:delegate|} void D();
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 namespace N
                                 {
                                     [Obsolete]
                                     struct A
                                     {
                                     }

                                     [Obsolete]
                                     enum B
                                     {
                                     }

                                     [Obsolete]
                                     interface I
                                     {
                                     }

                                     [Obsolete]
                                     record R;

                                     [Obsolete]
                                     delegate void D();
                                 }
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a constructor and a finalizer without modifiers, a member that returns a tuple, an indexer, and an event are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-006")]
    public async Task MembersThatStartWithANameATildeOrAParenthesisAreReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                      {|RH5204:C|}()
                                    {
                                    }

                                  {|RH5204:~|}C()
                                    {
                                    }

                                      {|RH5204:(|}int, int) T() => (1, 2);

                                  {|RH5204:int|} this[int i] => i;

                                      {|RH5204:event|} Action F;

                                  {|RH5204:C|}[] G() => null;
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     C()
                                     {
                                     }

                                     ~C()
                                     {
                                     }

                                     (int, int) T() => (1, 2);

                                     int this[int i] => i;

                                     event Action F;

                                     C[] G() => null;
                                 }
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the members of an extension block are reported and moved to one level below its braces, together with the block itself
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-006")]
    public async Task MembersOfAnExtensionBlockAreReportedAndFixed()
    {
        const string testCode = """
                                static class S
                                {
                                      {|RH5204:extension|}(int value)
                                    {
                                      {|RH5204:int|} Twice() => value * 2;

                                          {|RH5204:[|}System.Obsolete]
                                      {|RH5204:int|} Thrice => value * 3;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 static class S
                                 {
                                     extension(int value)
                                     {
                                         int Twice() => value * 2;

                                         [System.Obsolete]
                                         int Thrice => value * 3;
                                     }
                                 }
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that an attribute list, a comment behind it, and the declaration are each reported on their own, also where a directive stands between them, and that a declaration behind a list in disabled text is reported as one without a list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-002")]
    [Requirement("RH5204-006")]
    public async Task CommentAndConditionalCodeBetweenAttributeListsAndTheDeclarationAreEachJudgedOnTheirOwn()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                  {|RH5204:[|}Obsolete]
                                      {|RH5204:// c|}
                                  {|RH5204:static|} void I()
                                    {
                                    }

                                #if !X
                                      {|RH5204:[|}Obsolete]
                                #endif
                                  {|RH5204:int|} _a;

                                #if X
                                      [Obsolete]
                                #endif
                                      {|RH5204:int|} _b;
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     [Obsolete]
                                     // c
                                     static void I()
                                     {
                                     }

                                 #if !X
                                     [Obsolete]
                                 #endif
                                     int _a;

                                 #if X
                                       [Obsolete]
                                 #endif
                                     int _b;
                                 }
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the attribute list of a local function, the first token behind it, and a local function without attributes are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-006")]
    public async Task AttributeListOfALocalFunctionIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                      {|RH5204:[|}Obsolete]
                                          {|RH5204:static|} int N() => 1;

                                      {|RH5204:[|}Obsolete]
                                          {|RH5204:[|}CLSCompliant(false)]
                                      {|RH5204:C|} O() => null;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         [Obsolete]
                                         static int N() => 1;

                                         [Obsolete]
                                         [CLSCompliant(false)]
                                         C O() => null;
                                     }
                                 }
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a statement behind a label, a statement in nested unbraced loops, one in a switch section and in its braces, one behind an <c>else</c>, and an empty statement are reported and moved to the level their owner gives them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-006")]
    public async Task StatementsInUnbracedBodiesSwitchSectionsAndBehindLabelsAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        if (x == 0)
                                        {
                                          {|RH5204:goto|} a;
                                        }

                                      {|RH5204:a|}:
                                          {|RH5204:M|}(1);
                                        for (; x > 5;)
                                        {|RH5204:for|} (; x > 6;)
                                            {|RH5204:M|}(2);
                                        switch (x)
                                        {
                                            case 1:
                                            {|RH5204:M|}(1);
                                                break;
                                            case 2:
                                                {
                                                {|RH5204:M|}(1);
                                                    break;
                                                }
                                        }

                                        if (x > 1)
                                        {
                                        }
                                        else
                                          {|RH5204:M|}(3);
                                        while (x > 9)
                                          {|RH5204:;|}
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         if (x == 0)
                                         {
                                             goto a;
                                         }

                                         a:
                                         M(1);
                                         for (; x > 5;)
                                             for (; x > 6;)
                                                 M(2);
                                         switch (x)
                                         {
                                             case 1:
                                                 M(1);
                                                 break;
                                             case 2:
                                                 {
                                                     M(1);
                                                     break;
                                                 }
                                         }

                                         if (x > 1)
                                         {
                                         }
                                         else
                                             M(3);
                                         while (x > 9)
                                             ;
                                     }
                                 }
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that top-level statements stand at the level of the file, whatever token they start with
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-006")]
    public async Task TopLevelStatementsAreReportedAndFixed()
    {
        const string testCode = """
                                  {|RH5204:System|}.Console.WriteLine();
                                    {|RH5204:int|} x = 1;
                                 {|RH5204:x|}++;
                                """;
        const string fixedCode = """
                                 System.Console.WriteLine();
                                 int x = 1;
                                 x++;
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode, static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies that a <c>using</c> directive in the file and in a namespace, an attribute list of the file, and a comment above one are reported and fixed, and that a wrapped argument in a method body is neither reported nor moved
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-002")]
    [Requirement("RH5204-006")]
    public async Task UsingDirectivesAndAttributeListsOfTheFileAreReportedAndFixed()
    {
        const string testCode = """
                                using System;
                                  {|RH5204:using|} System.Text;

                                  {|RH5204:// for the assembly|}
                                  {|RH5204:[|}assembly: CLSCompliant(false)]

                                namespace N
                                {
                                  {|RH5204:using|} System.IO;

                                    class C
                                    {
                                        void M(int x, int y)
                                        {
                                            M(1,
                                                  2);
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;
                                 using System.Text;

                                 // for the assembly
                                 [assembly: CLSCompliant(false)]

                                 namespace N
                                 {
                                     using System.IO;

                                     class C
                                     {
                                         void M(int x, int y)
                                         {
                                             M(1,
                                                   2);
                                         }
                                     }
                                 }
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that an <c>[assembly: …]</c> and a <c>[module: …]</c> list are reported, that the wrapped argument of the second one is not, and that it keeps its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-006")]
    public async Task ModuleAttributeListIsReportedAndItsWrappedArgumentIsNot()
    {
        const string testCode = """
                                using System;
                                  {|RH5204:using|} System.Text;

                                  {|RH5204:[|}assembly: CLSCompliant(false)]
                                    {|RH5204:[|}module: System.Diagnostics.CodeAnalysis.SuppressMessage("a",
                                           "b")]

                                namespace N
                                {
                                  {|RH5204:using|} System.IO;

                                    class C
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;
                                 using System.Text;

                                 [assembly: CLSCompliant(false)]
                                 [module: System.Diagnostics.CodeAnalysis.SuppressMessage("a",
                                            "b")]

                                 namespace N
                                 {
                                     using System.IO;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a global, a static, and an alias <c>using</c> directive are reported, and that a <c>using</c> directive and a type in a file-scoped namespace stand at the level of the file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-006")]
    public async Task EveryKindOfUsingDirectiveIsReportedAndFixed()
    {
        const string testCode = """
                                  {|RH5204:global|} using System;
                                    {|RH5204:using|} static System.Math;
                                  {|RH5204:using|} L = System.Int32;

                                namespace N;

                                    {|RH5204:using|} System.IO;

                                  {|RH5204:class|} C
                                {
                                }
                                """;
        const string fixedCode = """
                                 global using System;
                                 using static System.Math;
                                 using L = System.Int32;

                                 namespace N;

                                 using System.IO;

                                 class C
                                 {
                                 }
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that an extern alias directive and the comment above it are reported and fixed, in the file and in a namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-002")]
    [Requirement("RH5204-006")]
    public async Task ExternAliasDirectivesAreReportedAndFixed()
    {
        const string testCode = """
                                    {|RH5204:// a|}
                                  {|RH5204:extern|} alias A;

                                namespace N
                                {
                                  {|RH5204:// b|}
                                      {|RH5204:extern|} alias B;

                                    class C
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 // a
                                 extern alias A;

                                 namespace N
                                 {
                                     // b
                                     extern alias B;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode, static test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the <c>while</c> of a <c>do</c> statement on a line of its own and a comment line above one are reported and moved to the column of the <c>do</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-002")]
    [Requirement("RH5204-006")]
    public async Task WhileOfADoStatementAndTheCommentAboveItAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a)
                                    {
                                        do
                                        {
                                            a = false;
                                        }
                                          {|RH5204:while|} (a);

                                        do
                                        {
                                            a = false;
                                        }
                                          {|RH5204:// repeat|}
                                        while (a);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a)
                                     {
                                         do
                                         {
                                             a = false;
                                         }
                                         while (a);

                                         do
                                         {
                                             a = false;
                                         }
                                         // repeat
                                         while (a);
                                     }
                                 }
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the <c>while</c> behind an unbraced body stands in the column of its <c>do</c>, also where the <c>do</c> statement itself is the unbraced body of an <c>if</c>, and that a <c>while</c> on the line of the closing brace is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-006")]
    public async Task WhileOfADoStatementStandsAtTheLevelOfItsDoInUnbracedStatements()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a)
                                    {
                                        do
                                        {|RH5204:M|}(a);
                                            {|RH5204:while|} (a);

                                        if (a)
                                            do
                                            {
                                                a = false;
                                            }
                                        {|RH5204:while|} (a);

                                        do
                                        {
                                            a = false;
                                        }   while (a);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a)
                                     {
                                         do
                                             M(a);
                                         while (a);

                                         if (a)
                                             do
                                             {
                                                 a = false;
                                             }
                                             while (a);

                                         do
                                         {
                                             a = false;
                                         }   while (a);
                                     }
                                 }
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: a line that starts with an alias target, a declarator, an attribute argument, a parameter, an argument, an operand, an assigned value, the name behind a type, or a brace or an element of an initializer is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    public async Task TokensInsideAConstructThatStartsOnAnEarlierLineAreNotReported()
    {
        const string testCode = """
                                using System;
                                using L = System.Collections.Generic
                                          .List<int>;

                                class C
                                {
                                    int _a = 1,
                                      _b;

                                    [Obsolete("a",
                                      false)]
                                    void M(
                                      int x,
                                         int y)
                                    {
                                        M(x,
                                              2);
                                        var z = x
                                          + y;
                                        z
                                          = 1;
                                        var d = new[]
                                           {
                                             1
                                          };
                                    }

                                    int
                                      Q
                                    {
                                        get;
                                    }
                                }
                                """;

        await VerifyNothingIsReported(testCode);
    }

    /// <summary>
    /// Verifies that a line that starts with a base list, a constraint, a constructor initializer, an expression body, an initializer value, a query clause, or a <c>when</c> clause is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    public async Task ClausesOfADeclarationOrAStatementAreNotReported()
    {
        const string testCode = """
                                using System;
                                using System.Linq;

                                class B
                                {
                                    public B(int x)
                                    {
                                    }
                                }

                                class C<T>
                                  : B
                                      where T : class
                                {
                                    const bool D
                                  = true;

                                    C()
                                  : base(1)
                                    {
                                    }

                                    int P
                                  => 1;

                                    int M(int x)
                                    {
                                        var q = from y in new[] { 1 }
                                  where y > 1
                                                select y;
                                        try
                                        {
                                        }
                                        catch (Exception)
                                  when (x > 1)
                                        {
                                        }

                                        switch (x)
                                        {
                                            case int y
                                  when y > 1:
                                                break;
                                        }

                                        return q.First()
                                  + x;
                                    }
                                }
                                """;

        await VerifyNothingIsReported(testCode);
    }

    /// <summary>
    /// Verifies that an attribute list of a parameter, a type parameter, or a lambda, and the token behind it, are not reported, because they stand inside a construct that starts on an earlier line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    public async Task AttributeListsInsideAParameterListOrALambdaAreNotReported()
    {
        const string testCode = """
                                using System;

                                [AttributeUsage(AttributeTargets.All)]
                                class A : Attribute
                                {
                                }

                                class C
                                {
                                    void M<
                                  [A]
                                 T>(
                                  [A]
                                 int x)
                                    {
                                        Action<int> a =
                                  [A]
                                 (y) => { };
                                    }
                                }
                                """;

        await VerifyNothingIsReported(testCode);
    }

    /// <summary>
    /// Verifies that the type behind a modifier that conditional code chooses is not reported, because the member starts at the modifier
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    public async Task TokenBehindAConditionalModifierIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                #if X
                                    public
                                #else
                                    internal
                                #endif
                                      int _b;
                                }
                                """;

        await VerifyNothingIsReported(testCode);
    }

    /// <summary>
    /// Verifies the specification example: the semicolon that conditional code keeps behind the closing brace of a type is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    public async Task SemicolonBehindTheClosingBraceOfATypeIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    class E
                                    {
                                    }
                                #if X
                                    ;
                                #endif
                                      ;
                                }
                                """;

        await VerifyNothingIsReported(testCode);
    }

    /// <summary>
    /// Verifies that a line inside a <c>using</c> directive, inside an attribute list of the file, or at the semicolon behind the closing brace of a type is not reported, and neither is the comment above it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-002")]
    public async Task WrappedLinesOfDirectivesAndFileAttributeListsAndTheirCommentsAreNotReported()
    {
        const string testCode = """
                                using System;
                                using
                                  // a
                                      System.Text;

                                [assembly:
                                      // b
                                  CLSCompliant(false)]

                                class C
                                {
                                    class E
                                    {
                                    }
                                #if X
                                    ;
                                #endif
                                      // c
                                      ;
                                }
                                """;

        await VerifyNothingIsReported(testCode);
    }

    /// <summary>
    /// Verifies that a line inside an extern alias directive is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    public async Task WrappedLineOfAnExternAliasDirectiveIsNotReported()
    {
        const string testCode = """
                                extern
                                  alias A;

                                class C
                                {
                                }
                                """;

        await VerifyNothingIsReported(testCode, static test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that no statement, attribute list, local function, or <c>while</c> of a <c>do</c> statement in the block body of a lambda or an anonymous method is reported, and neither is a comment in front of one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-002")]
    [Requirement("RH5204-004")]
    public async Task LinesInsideTheBlockBodyOfALambdaOrAnAnonymousMethodAreNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int x)
                                    {
                                        Action a = () =>
                                                   {
                                               M(1);
                                                       // c
                                                 int y = 1;
                                                       do
                                                       {
                                                       }
                                                 while (x > 1);
                                            [Obsolete]
                                              int N() => 1;
                                                   };
                                        Action b = delegate
                                                   {
                                           M(2);
                                                   };
                                        Action c = () => { M(1);
                                    M(2); };
                                    }
                                }
                                """;

        await VerifyNothingIsReported(testCode);
    }

    /// <summary>
    /// Verifies that a type, an attribute list, or an identifier behind the closing line of a multi-line comment that starts its line in the right column is not reported, because it does not start its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("SHARED-BLANK-008")]
    public async Task TokenBehindTheClosingLineOfAMultiLineCommentIsNotReportedWhateverItIs()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    /* a
                                 */ int _a;

                                    /* b
                                 */ [Obsolete]
                                    int _b;

                                    void M()
                                    {
                                        /* c
                                 */ M();
                                    }
                                }
                                """;

        await VerifyNothingIsReported(testCode);
    }

    /// <summary>
    /// Verifies that a statement or a member that starts with an identifier or a type behind a comment that starts the line is reported when the comment stands in the wrong column, and not when it stands in the right one, and that the fix moves the line with its comment and keeps the space between them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-006")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task StatementAndMemberBehindACommentThatStartsTheLineAreJudgedByTheComment()
    {
        const string testCode = """
                                class C
                                {
                                  /* a */   {|RH5204:int|} _a;
                                    /* b */   int _b;

                                    void M(int x)
                                    {
                                          /* c */ {|RH5204:M|}(1);
                                        /* d */   M(2);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     /* a */   int _a;
                                     /* b */   int _b;

                                     void M(int x)
                                     {
                                         /* c */ M(1);
                                         /* d */   M(2);
                                     }
                                 }
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a member, an attribute list, and a statement on a line whose indentation contains a tab are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-004")]
    public async Task TabIndentedLineThatStartsWithATypeOrAnIdentifierIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                →  int _a;

                                  →[Obsolete]
                                →int _b;

                                    void M()
                                    {
                                →  M();
                                    }
                                }
                                """;

        await VerifyNothingIsReported(WriteTabs(testCode));
    }

    /// <summary>
    /// Verifies that a line of code that holds a literal, or the start of one, is reported and fixed, that a line that starts inside a literal is neither reported nor moved, and that a comment that looks like a literal changes nothing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-004")]
    [Requirement("RH5204-006")]
    public async Task LinesOnWhichALiteralStandsOrStartsAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                      {|RH5204:private|} string _a = "a";
                                  {|RH5204:string|} _b = @"b
                                      b";

                                    [System.Obsolete("c")]
                                    void M(string s)
                                    {
                                          {|RH5204:M|}("d");
                                          {|RH5204:return|}; // "e"
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     private string _a = "a";
                                     string _b = @"b
                                       b";

                                     [System.Obsolete("c")]
                                     void M(string s)
                                     {
                                         M("d");
                                         return; // "e"
                                     }
                                 }
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the line on which a verbatim, a raw, an interpolated verbatim, or an interpolated raw string starts is reported and moved alone, also where the literal itself starts the statement, and that the lines inside the literal keep their columns
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-004")]
    [Requirement("RH5204-006")]
    [Requirement("SHARED-DIAG-003")]
    public async Task StartLinesOfEveryKindOfMultiLineLiteralAreReportedAndTheLinesInsideAreKept()
    {
        const string testCode = """"
                                class C
                                {
                                    void M(int x)
                                    {
                                      {|RH5204:var|} a = @"a
                                  b";
                                      {|RH5204:var|} b = """
                                                  c
                                                """;
                                          {|RH5204:var|} c = $"{x}";
                                      {|RH5204:var|} d = $@"{x}
                                 e";
                                          {|RH5204:var|} e = $"""
                                                {x}
                                                """;
                                      {|RH5204:"f"|}.ToString();
                                          {|RH5204:$"|}{x}".ToString();
                                    }
                                }
                                """";
        const string fixedCode = """"
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         var a = @"a
                                   b";
                                         var b = """
                                                   c
                                                 """;
                                         var c = $"{x}";
                                         var d = $@"{x}
                                  e";
                                         var e = $"""
                                                 {x}
                                                 """;
                                         "f".ToString();
                                         $"{x}".ToString();
                                     }
                                 }
                                 """";

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a line inside an interpolation hole, a comment in one, and a statement behind the end of a verbatim string on the string's last line are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-002")]
    [Requirement("RH5204-004")]
    public async Task LinesThatStartInsideALiteralOrInItsHoleAreNotReported()
    {
        const string testCode = """"
                                class C
                                {
                                    void M(string s, int x)
                                    {
                                        var a = @"b
                                 c"; M("d", 1);
                                        var e = $@"{
                                  x
                                   // f
                                    + 1}";
                                        var g = $"""
                                                {
                                  x
                                                }
                                                """;
                                    }
                                }
                                """";

        await VerifyNothingIsReported(testCode);
    }

    /// <summary>
    /// Verifies that a documentation comment, an attribute list with a string, and the constant with a string below it are three misindented lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-002")]
    [Requirement("RH5204-006")]
    public async Task DocumentationCommentAttributeListAndMemberWithLiteralsAreReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                      {|RH5204:/// <summary>S</summary>|}
                                  {|RH5204:[|}Obsolete("x")]
                                      {|RH5204:const|} string S = "s";
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     /// <summary>S</summary>
                                     [Obsolete("x")]
                                     const string S = "s";
                                 }
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the fix on the first line of a raw string or of a wrapped call leaves the literal's content and closing line and the wrapped argument in their columns
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-006")]
    public async Task FixKeepsTheLaterLinesOfARawStringAndOfAWrappedCall()
    {
        const string testCode = """"
                                class C
                                {
                                    void M(string s, int y)
                                    {
                                          {|RH5204:var|} t = """
                                                    a
                                                    """;
                                          {|RH5204:M|}(t,
                                            y);
                                    }
                                }
                                """";
        const string fixedCode = """"
                                 class C
                                 {
                                     void M(string s, int y)
                                     {
                                         var t = """
                                                     a
                                                     """;
                                         M(t,
                                             y);
                                     }
                                 }
                                 """";

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: an attribute list of the file, a <c>using</c> directive, an attribute list with the field behind it, a statement, the <c>while</c> of a <c>do</c> statement, and a comment at the end of the file move alone, and the wrapped argument and the spacing behind the field's type stay
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-002")]
    [Requirement("RH5204-006")]
    public async Task FixMovesFileAttributeListsAndLastCommentAlone()
    {
        const string testCode = """
                                using System;
                                  {|RH5204:using|} System.Diagnostics.CodeAnalysis;

                                    {|RH5204:[|}module: SuppressMessage("a",
                                           "b")]

                                class C
                                {
                                      {|RH5204:[|}Obsolete]
                                  {|RH5204:int|}  _a;

                                    void M(bool a)
                                    {
                                        do
                                        {
                                          {|RH5204:M|}(a);
                                        }
                                          {|RH5204:while|} (a);
                                    }
                                }
                                  {|RH5204:// end of file|}
                                """;
        const string fixedCode = """
                                 using System;
                                 using System.Diagnostics.CodeAnalysis;

                                 [module: SuppressMessage("a",
                                            "b")]

                                 class C
                                 {
                                     [Obsolete]
                                     int  _a;

                                     void M(bool a)
                                     {
                                         do
                                         {
                                             M(a);
                                         }
                                         while (a);
                                     }
                                 }
                                 // end of file
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a documentation comment and an ordinary comment above a member that starts with a type, and a comment above a statement that starts with an identifier, are reported and fixed whether or not documentation comments are parsed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-002")]
    [Requirement("RH5204-006")]
    public async Task CommentsAboveLinesThatStartWithATypeOrAnIdentifierAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                      {|RH5204:/// <summary>P</summary>|}
                                    int P { get; set; }

                                      {|RH5204:// Q|}
                                    bool Q { get; }

                                    void M()
                                    {
                                      {|RH5204:// call|}
                                        M();
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     /// <summary>P</summary>
                                     int P { get; set; }

                                     // Q
                                     bool Q { get; }

                                     void M()
                                     {
                                         // call
                                         M();
                                     }
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: a comment above a <c>using</c> directive, an attribute list of the file, a member that starts with a type, a statement that starts with an identifier, and the <c>while</c> of a <c>do</c> statement is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-002")]
    [Requirement("RH5204-006")]
    public async Task CommentsAboveUsingDirectivesFileAttributeListsAndWhileAreReportedAndFixed()
    {
        const string testCode = """
                                  {|RH5204:// Usings|}
                                using System;

                                  {|RH5204:// for the assembly|}
                                [assembly: CLSCompliant(false)]

                                class C
                                {
                                      {|RH5204:/// <summary>P</summary>|}
                                    int P { get; set; }

                                      {|RH5204:// Q|}
                                    bool Q { get; }

                                    void M(bool a)
                                    {
                                        do
                                        {
                                      {|RH5204:// call|}
                                            M(a);
                                        }

                                          {|RH5204:// repeat|}
                                        while (a);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 // Usings
                                 using System;

                                 // for the assembly
                                 [assembly: CLSCompliant(false)]

                                 class C
                                 {
                                     /// <summary>P</summary>
                                     int P { get; set; }

                                     // Q
                                     bool Q { get; }

                                     void M(bool a)
                                     {
                                         do
                                         {
                                             // call
                                             M(a);
                                         }

                                         // repeat
                                         while (a);
                                     }
                                 }
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a misindented comment at the end of a file that does not end with a line break is reported and moved to the first column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-002")]
    [Requirement("RH5204-006")]
    public async Task CommentAtTheEndOfTheFileIsReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                }
                                  {|RH5204:// end of file|}
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                 }
                                 // end of file
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that every comment that starts its own line at the end of a file that ends with a line break is reported and moved to the first column, whatever kind it is, whether or not documentation comments are parsed, that the later line of a delimited comment keeps its column, and that a comment behind another one on its line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-002")]
    [Requirement("RH5204-005")]
    [Requirement("RH5204-006")]
    public async Task EveryKindOfCommentAtTheEndOfTheFileIsReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                }
                                  {|RH5204:// a|}
                                    {|RH5204:/* b
                                      c */|}
                                  {|RH5204:/* d */|} // e

                                    {|RH5204:/** f */|}

                                  {|RH5204:/// g|}

                                """;
        const string fixedCode = """
                                 class C
                                 {
                                 }
                                 // a
                                 /* b
                                       c */
                                 /* d */ // e

                                 /** f */

                                 /// g

                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a run of <c>///</c> lines at the end of the file is one diagnostic and that the fix moves every line of it to the first column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-002")]
    [Requirement("RH5204-005")]
    [Requirement("RH5204-006")]
    public async Task RunOfDocumentationCommentLinesAtTheEndOfTheFileMovesAsAWhole()
    {
        const string testCode = """
                                class C
                                {
                                }

                                  {|RH5204:/// g
                                    /// h|}
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                 }

                                 /// g
                                 /// h
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a comment behind the last directive of the file is reported and fixed, while a comment in disabled text is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-002")]
    [Requirement("RH5204-006")]
    public async Task CommentAtTheEndOfTheFileBehindADirectiveIsReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                }
                                #if X
                                  // disabled
                                #endif
                                  {|RH5204:// c|}
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                 }
                                 #if X
                                   // disabled
                                 #endif
                                 // c
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the comments of a file that holds nothing else are reported and moved to the first column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-002")]
    [Requirement("RH5204-006")]
    public async Task CommentsInAFileWithoutCodeAreReportedAndFixed()
    {
        const string testCode = """
                                  {|RH5204:// a|}

                                    {|RH5204:/* b */|}
                                """;
        const string fixedCode = """
                                 // a

                                 /* b */
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a comment at the end of a file with a file-scoped namespace belongs in the first column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-002")]
    [Requirement("RH5204-006")]
    public async Task CommentAtTheEndOfAFileWithAFileScopedNamespaceIsReportedAndFixed()
    {
        const string testCode = """
                                namespace N;

                                class C
                                {
                                }

                                    {|RH5204:// end|}
                                """;
        const string fixedCode = """
                                 namespace N;

                                 class C
                                 {
                                 }

                                 // end
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a comment behind the last brace on its line, one in the first column, and one on a line indented with a tab are not reported at the end of the file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-002")]
    [Requirement("RH5204-004")]
    public async Task CommentsInPlaceAtTheEndOfTheFileAreNotReported()
    {
        const string testCode = """
                                class C
                                {
                                }   // a
                                // b
                                →// c
                                  →/* d */
                                """;

        await VerifyNothingIsReported(WriteTabs(testCode));
    }

    /// <summary>
    /// Verifies that a misindented comment that ends on the line of the token behind it is reported, also where that token is a type or an identifier, although the token's own line is not judged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-002")]
    [Requirement("RH5204-006")]
    public async Task CommentThatEndsOnTheLineOfTheTokenBehindItIsReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                  {|RH5204:/* a
                                 */|} int _a;

                                    int M()
                                    {
                                      {|RH5204:/* f
                                     g */|} return 1;
                                    }

                                    void N()
                                    {
                                      {|RH5204:/* h
                                     i */|} N();
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     /* a
                                  */ int _a;

                                     int M()
                                     {
                                         /* f
                                      g */ return 1;
                                     }

                                     void N()
                                     {
                                         /* h
                                      i */ N();
                                     }
                                 }
                                 """;

        await VerifyEveryLineIsFixed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a comment above a line whose indentation contains a tab is reported, also where that line starts with a type, although the line itself is not judged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-002")]
    [Requirement("RH5204-004")]
    public async Task CommentAboveALineIndentedWithATabIsReported()
    {
        const string testCode = """
                                class C
                                {
                                  {|RH5204:// a|}
                                →  int _a;

                                    int M()
                                    {
                                      {|RH5204:// f|}
                                →       return 1;
                                    }
                                }
                                """;

        await VerifyMarkedLinesAreReported(WriteTabs(testCode));
    }

    /// <summary>
    /// Verifies the specification example: a comment above a wrapped argument and one above the block body of a lambda are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-002")]
    public async Task CommentAboveAWrappedArgumentOrALambdaBodyIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int x, int y)
                                    {
                                        M(x,
                                            // y
                                          2);
                                        Action a = () =>
                                          // body
                                        {
                                        };
                                    }
                                }
                                """;

        await VerifyNothingIsReported(testCode);
    }

    /// <summary>
    /// Verifies that the fix on a comment on the first line of a file moves the comment to the first column and keeps the byte order mark in front of it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-002")]
    [Requirement("RH5204-006")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentBehindAByteOrderMarkIsFixedAndTheMarkIsKept(string endOfLine)
    {
        await VerifyCodeFixWithEndOfLine("\uFEFF  {|RH5204:// header|}\nusing System;", "\uFEFF// header\nusing System;", endOfLine);
    }

    /// <summary>
    /// Verifies that a statement that starts with a long chain of calls, each on its own line and nested one level deeper than the next one, is analyzed in time proportional to the length of the chain
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task StatementThatStartsWithALongWrappedChainIsAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer>(TestContext,
                                                                                                                             DocumentationMode.Parse,
                                                                                                                             250,
                                                                                                                             static size => $"class C\n{{\n    C M(C c)\n    {{\n      c{AnalysisCostVerifier.Repeat(".M(null)\n", size)};\n    }}\n}}",
                                                                                                                             static size => 1);
    }

    /// <summary>
    /// Verifies that a member behind many attribute lists is analyzed in time proportional to their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task MemberBehindManyAttributeListsIsAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer>(TestContext,
                                                                                                                             DocumentationMode.Parse,
                                                                                                                             500,
                                                                                                                             static size => $"class C\n{{\n{AnalysisCostVerifier.Repeat("  [A]\n", size)}  int _a;\n}}",
                                                                                                                             static size => size + 1);
    }

    /// <summary>
    /// Verifies that a long run of comment lines above a type and another one at the end of the file are analyzed in time proportional to their length
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task LongRunsOfCommentLinesAreAnalyzedInLinearTime()
    {
        await AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync<RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer>(TestContext,
                                                                                                                             DocumentationMode.Parse,
                                                                                                                             1000,
                                                                                                                             static size => $"{AnalysisCostVerifier.Repeat("// c\n", size)}  // c\nclass C\n{{\n}}\n{AnalysisCostVerifier.Repeat("// c\n", size)}",
                                                                                                                             static size => 1);
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and that the single fixes, applied one after another, and one Fix All
    /// application give the expected text, under LF and CRLF
    /// </summary>
    /// <param name="testCode">The source with markup and LF line endings</param>
    /// <param name="fixedCode">The fixed source with LF line endings</param>
    /// <param name="onConfigure">Additional configuration of the test, for a source with several diagnostics</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyEveryLineIsFixed(string testCode,
                                                     string fixedCode,
                                                     Action<CSharpCodeFixVerifierTest<RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer, RH5204IndentationMustUseFourSpacesPerScopeLevelCodeFixProvider>> onConfigure = null)
    {
        var isSingleDiagnostic = testCode.Split("{|RH5204:").Length == 2;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            if (isSingleDiagnostic)
            {
                await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
            }
            else
            {
                await VerifyEachCodeFixWithEndOfLine(testCode,
                                                     fixedCode,
                                                     endOfLine,
                                                     test =>
                                                     {
                                                         test.NumberOfFixAllIterations = 1;
                                                         onConfigure?.Invoke(test);
                                                     });
            }
        }
    }

    /// <summary>
    /// Verifies that exactly the diagnostics marked in the source are reported, under LF and CRLF. Used where no fix is offered, such as in a file that holds a tab RH5601 reports (SHARED-FIX-015)
    /// </summary>
    /// <param name="testCode">The source with markup and LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyMarkedLinesAreReported(string testCode)
    {
        await Verify(ConvertEndOfLine(testCode, "\n"));
        await Verify(ConvertEndOfLine(testCode, "\r\n"));
    }

    /// <summary>
    /// Verifies that nothing is reported in the source, under LF and CRLF
    /// </summary>
    /// <param name="testCode">The source with LF line endings</param>
    /// <param name="onConfigure">Additional configuration of the test</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNothingIsReported(string testCode,
                                                      Action<CSharpAnalyzerVerifierTest<RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer>> onConfigure = null)
    {
        await Verify(ConvertEndOfLine(testCode, "\n"), onConfigure);
        await Verify(ConvertEndOfLine(testCode, "\r\n"), onConfigure);
    }

    /// <summary>
    /// Writes a tab for every <c>→</c> of the text
    /// </summary>
    /// <param name="text">Text</param>
    /// <returns>The text with tabs</returns>
    private static string WriteTabs(string text)
    {
        return text.Replace('→', '\t');
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                using System;

                                  {|#0:// for the assembly|}
                                  {|#1:[|}assembly: CLSCompliant(false)]

                                namespace N
                                {
                                  {|#2:using|} System.IO;

                                  {|#3:// c|}
                                  {|#4:class|} C
                                  {|#5:{|}
                                    {|#6:/// <summary>A</summary>|}
                                    {|#7:int|} _a;

                                    {|#8:[|}Obsolete("p")]
                                    {|#9:int|} P
                                    {|#10:{|}
                                      {|#11:get|};
                                    {|#12:}|}

                                    {|#13:void|} M(bool a)
                                    {|#14:{|}
                                      {|#15:do|}
                                      {|#16:{|}
                                        {|#17:M|}(a);
                                      {|#18:}|}
                                      {|#19:while|} (a);
                                    {|#20:}|}
                                  {|#21:}|}
                                }
                                  {|#22:// end|}
                                """;
        const string fixedData = """
                                 using System;

                                 // for the assembly
                                 [assembly: CLSCompliant(false)]

                                 namespace N
                                 {
                                     using System.IO;

                                     // c
                                     class C
                                     {
                                         /// <summary>A</summary>
                                         int _a;

                                         [Obsolete("p")]
                                         int P
                                         {
                                             get;
                                         }

                                         void M(bool a)
                                         {
                                             do
                                             {
                                                 M(a);
                                             }
                                             while (a);
                                         }
                                     }
                                 }
                                 // end
                                 """;

        // Verifies that a file indented by two spaces, with every kind of line in it, converges to four spaces in one application
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer.DiagnosticId, MessageFormat, 23),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}