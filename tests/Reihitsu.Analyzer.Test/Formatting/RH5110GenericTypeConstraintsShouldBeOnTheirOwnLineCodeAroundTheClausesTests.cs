using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer"/> and <see cref="RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider"/>
/// that verify the fix lays out only the constraint clauses and keeps the code in front of the first clause and behind the last one
/// </summary>
[TestClass]
public class RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeAroundTheClausesTests : BatchCodeFixTestsBase<RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer, RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the RH5110-003 example: the fix lays out only the clause, so the code in front of it keeps its spacing and the
    /// body behind it keeps its code, with no blank line inserted in front of a statement
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifySpecificationExampleOfCodeAroundTheClauseIsKept(string endOfLine)
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void  M<T>( List<T>  items ) {|RH5110:where|} T : class
                                    {
                                        var count = 0;
                                        foreach (var item in items)
                                        {
                                            count++;
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     void  M<T>( List<T>  items )
                                         where T : class
                                     {
                                         var count = 0;
                                         foreach (var item in items)
                                         {
                                             count++;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's example of code around the clause: the code in front of the clause keeps its spacing, and the
    /// statements of the body keep their lines, with no blank line inserted in front of the <c>foreach</c> and the <c>if</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyFixKeepsTheStatementsOfTheBodyWithoutBlankLines(string endOfLine)
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void  M<T>( List<T>  items ) {|RH5110:where|} T : class
                                    {
                                        var count = 0;
                                        foreach (var item in items)
                                        {
                                            count++;
                                        }
                                        if (count > 0)
                                        {
                                            count--;
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     void  M<T>( List<T>  items )
                                         where T : class
                                     {
                                         var count = 0;
                                         foreach (var item in items)
                                         {
                                             count++;
                                         }
                                         if (count > 0)
                                         {
                                             count--;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5110-003 example: the <c>=&gt;</c> of an expression body behind the last clause on its line, of a method and
    /// of a local function, starts a line of its own below the clause, one level deeper than the declaration, and the expression
    /// stays an expression body on the arrow's line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifySpecificationExampleOfAnArrowOnTheClausesLineStartsALineBelowTheClause(string endOfLine)
    {
        const string testCode = """
                                class D
                                {
                                    int M<T>() {|RH5110:where|} T : class => 1+2;

                                    void N()
                                    {
                                        int L<T>() {|RH5110:where|} T : class => 1+2;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class D
                                 {
                                     int M<T>()
                                         where T : class
                                         => 1+2;

                                     void N()
                                     {
                                         int L<T>()
                                             where T : class
                                             => 1+2;
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5110-003 example: a body whose opening brace stands on the last clause's line, also a body written on one
    /// line behind an attribute list, is reported and gets no code fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifySpecificationExampleOfAnOpeningBraceOnTheClausesLineIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                using System;

                                [Obsolete]  class C<T> {|RH5110:where|} T : class { int  _x  =  1; }

                                class E<T> {|RH5110:where|} T : class {
                                    T _x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that an opening brace on the last clause's line behind a comment is reported and gets no code fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyNoFixIsOfferedForAnOpeningBraceBehindACommentOnTheClausesLine(string endOfLine)
    {
        const string testCode = """
                                class C<T> {|RH5110:where|} T : class /* c */ {
                                    T _x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that an opening brace on the line of the last of two clauses is reported and gets no code fix, while an opening
    /// brace on a later line behind two clauses on the declaration's line leaves the fix offered, which starts each clause on a
    /// line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyAnOpeningBraceOnTheLineOfTheLastOfTwoClausesWithholdsTheFixOnlyThere(string endOfLine)
    {
        const string withheldCode = """
                                    class C<T, U> {|RH5110:where|} T : class where U : struct {
                                        T _x;
                                    }
                                    """;
        const string testCode = """
                                class C<T, U> {|RH5110:where|} T : class where U : struct
                                {
                                    T _x;
                                }
                                """;
        const string fixedCode = """
                                 class C<T, U>
                                     where T : class
                                     where U : struct
                                 {
                                     T _x;
                                 }
                                 """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(withheldCode, endOfLine));
        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5110-003 example: a body on a later line behind a blank line, or with its opening brace in another column
    /// than the declaration's, starts where the formatter puts it, and moves as one piece with its opening brace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifySpecificationExampleOfABodyOnALaterLineIsPlacedAsTheFormatterPlacesIt(string endOfLine)
    {
        const string testCode = """
                                class C<T> {|RH5110:where|} T : class

                                {
                                    T _x;
                                }

                                class D
                                {
                                    void M<T>() {|RH5110:where|} T : class
                                        {
                                        }
                                }
                                """;
        const string fixedCode = """
                                 class C<T>
                                     where T : class
                                 {
                                     T _x;
                                 }

                                 class D
                                 {
                                     void M<T>()
                                         where T : class
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a body on a later line in another column than the declaration's moves as one piece with its opening brace:
    /// the statements keep their offset to the brace and their own code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyFixMovesABodyInAnotherColumnAsOnePieceWithItsOpeningBrace(string endOfLine)
    {
        const string testCode = """
                                class D
                                {
                                    void M<T>() {|RH5110:where|} T : class
                                        {
                                            int  a  =  1;
                                              a++;
                                        }
                                }
                                """;
        const string fixedCode = """
                                 class D
                                 {
                                     void M<T>()
                                         where T : class
                                     {
                                         int  a  =  1;
                                           a++;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5110-003 example of the other side: code behind the last clause on a later line, where the formatter places
    /// it, keeps its lines; an empty class keeps its braces, and a semicolon behind a closing brace stays, also behind a comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifySpecificationExampleOfAnEmptyClassAndAKeptSemicolonIsFixed(string endOfLine)
    {
        const string testCode = """
                                class E<T> {|RH5110:where|} T : class
                                {
                                }

                                class F<T> {|RH5110:where|} T : class
                                {
                                    T _x;
                                } // c
                                ;
                                """;
        const string fixedCode = """
                                 class E<T>
                                     where T : class
                                 {
                                 }

                                 class F<T>
                                     where T : class
                                 {
                                     T _x;
                                 } // c
                                 ;
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's example of an empty type, a semicolon behind a closing brace, and a nested type: the attribute
    /// list and the modifiers keep their spacing, the empty class keeps its braces, the semicolon stays, and the nested enum stays
    /// on its line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyFixKeepsTheHeaderAndTheBodiesOfAnEmptyClassAClassWithASemicolonAndANestedEnum(string endOfLine)
    {
        const string testCode = """
                                using System;

                                [Obsolete]  public  sealed  class E<T> {|RH5110:where|} T : class
                                {
                                }

                                class F<T> {|RH5110:where|} T : class
                                {
                                    T _x;
                                };

                                class G<T> {|RH5110:where|} T : class
                                {
                                    enum H { A, B }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 [Obsolete]  public  sealed  class E<T>
                                     where T : class
                                 {
                                 }

                                 class F<T>
                                     where T : class
                                 {
                                     T _x;
                                 };

                                 class G<T>
                                     where T : class
                                 {
                                     enum H { A, B }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5110-003 example: shapes the formatter refuses in the code the fix keeps — a comment inside a variable
    /// declaration in the body, a comment between a return type and a name, and a directive inside a field declaration with
    /// several declarators — withhold the fix as well, because the formatter refuses the whole declaration; the clauses are
    /// reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    [Requirement("SHARED-FIX-010")]
    public async Task VerifySpecificationExampleOfShapesTheFormatterRefusesInTheKeptCodeIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M<T>() {|RH5110:where|} T : class
                                    {
                                        int /* c */ x = 1;
                                    }

                                    void /* d */ N<U>() {|RH5110:where|} U : struct
                                    {
                                    }
                                }

                                class E<T> {|RH5110:where|} T : class
                                {
                                    private int _a,
                                #pragma warning disable CS0169
                                        _b;
                                #pragma warning restore CS0169
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment between the last clause and the arrow of an expression body on the clause's line, a shape the
    /// formatter refuses in the gap behind the last clause (FMT-UNSUP-013), withholds the fix, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    [Requirement("SHARED-FIX-010")]
    public async Task VerifyNoFixIsOfferedForACommentInFrontOfTheArrowOnTheClausesLine(string endOfLine)
    {
        const string testCode = """
                                class D
                                {
                                    int M<T>() {|RH5110:where|} T : class /* c */ => 1+2;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered for a declaration whose semicolon stands behind a comment on the last clause's line,
    /// because the formatter refuses a comment in front of the <c>;</c> of a declaration
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-UNSUP-017")]
    public async Task VerifyNoFixIsOfferedForASemicolonBehindACommentOnTheClausesLine(string endOfLine)
    {
        const string testCode = """
                                namespace N
                                {
                                    delegate void D<T>(T x) {|RH5110:where|} T : class /* c */;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a declaration's semicolon on a line of its own behind the last clause joins the
    /// clause's line, as the formatter joins it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    [Requirement("FMT-BREAK-009")]
    public async Task VerifySpecificationExampleOfASemicolonOnALineOfItsOwnBehindTheLastClause(string endOfLine)
    {
        const string testCode = """
                                abstract class C
                                {
                                    public abstract void M<T>() {|RH5110:where|} T : class
                                        ;
                                }

                                class D<T> {|RH5110:where|} T : class
                                    ;
                                """;
        const string fixedCode = """
                                 abstract class C
                                 {
                                     public abstract void M<T>()
                                         where T : class;
                                 }

                                 class D<T>
                                     where T : class;
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a line comment behind the last clause stays behind it, and the body below keeps its lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyFixKeepsALineCommentBehindTheLastClause(string endOfLine)
    {
        const string testCode = """
                                class C<T> {|RH5110:where|} T : class // c
                                {
                                    T  _x;
                                }
                                """;
        const string fixedCode = """
                                 class C<T>
                                     where T : class // c
                                 {
                                     T  _x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a delimited comment and a delimited documentation comment on a line of their own between the last clause and
    /// the body stay, with the gap in front of them laid out as the formatter lays it out, and the body keeps its code
    /// </summary>
    /// <param name="comment">The comment between the last clause and the body</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/* c */", "\n", DisplayName = "Block comment, LF")]
    [DataRow("/* c */", "\r\n", DisplayName = "Block comment, CRLF")]
    [DataRow("/** c */", "\n", DisplayName = "Delimited documentation comment, LF")]
    [DataRow("/** c */", "\r\n", DisplayName = "Delimited documentation comment, CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyFixKeepsADelimitedCommentOnALineOfItsOwnInFrontOfTheBody(string comment, string endOfLine)
    {
        var testCode = $$"""
                         class C<T> {|RH5110:where|} T : class
                         {{comment}}
                         {
                             T  _x;
                         }
                         """;
        var fixedCode = $$"""
                          class C<T>
                              where T : class

                          {{comment}}
                          {
                              T  _x;
                          }
                          """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a conditional directive pair and a <c>#pragma</c> between the last clause and the body stay on their lines,
    /// and the body keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyFixKeepsDirectivesInFrontOfTheBody(string endOfLine)
    {
        const string testCode = """
                                class C<T> {|RH5110:where|} T : class
                                #if X
                                #endif
                                {
                                    T  _x;
                                }

                                class D<T> {|RH5110:where|} T : class
                                #pragma warning disable CS0169
                                {
                                    T  _y;
                                }
                                #pragma warning restore CS0169
                                """;
        const string fixedCode = """
                                 class C<T>
                                     where T : class
                                 #if X
                                 #endif
                                 {
                                     T  _x;
                                 }

                                 class D<T>
                                     where T : class
                                 #pragma warning disable CS0169
                                 {
                                     T  _y;
                                 }
                                 #pragma warning restore CS0169
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's example of an attribute list that holds several attributes: the fix moves only the clause and
    /// neither splits the list nor puts it on a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyFixKeepsAnAttributeListThatHoldsSeveralAttributes(string endOfLine)
    {
        const string testCode = """
                                using System;

                                [Obsolete, Serializable] class C<T> {|RH5110:where|} T : class
                                {
                                    T _x;
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 [Obsolete, Serializable] class C<T>
                                     where T : class
                                 {
                                     T _x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the RH5404 fix's result for a type with a constraint clause on its header's line gets the RH5110 fix, which
    /// starts the clause on a line of its own and lays out its constraints, while the attribute list, the modifiers, the base
    /// list, and the member keep their code, so the two fixes converge
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyFixKeepsTheHeaderInFrontOfTheClauseAndLaysOutTheConstraints(string endOfLine)
    {
        const string testCode = """
                                using System;

                                [Obsolete]  public  sealed  class A<T>  :  IDisposable {|RH5110:where|} T:class
                                {
                                    public void Dispose() { }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 [Obsolete]  public  sealed  class A<T>  :  IDisposable
                                     where T : class
                                 {
                                     public void Dispose() { }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's RH5110 example: fixing a class whose semicolon stands on a line of its own behind its closing
    /// brace moves only the clause and keeps that semicolon, which belongs to the code behind the last clause
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixKeepsTheSemicolonOnALineOfItsOwnBehindTheClass(string endOfLine)
    {
        const string testData = """
                                class C<T> {|RH5110:where|} T : class
                                {
                                    T _x;
                                }
                                ;
                                """;
        const string fixedData = """
                                 class C<T>
                                     where T : class
                                 {
                                     T _x;
                                 }
                                 ;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's RH5110 example of a type that holds an enum: the fix moves only the clause, so the nested enum
    /// keeps its members on its line
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixKeepsTheMembersOfANestedEnumOnTheirLine(string endOfLine)
    {
        const string testData = """
                                class C<T> {|RH5110:where|} T : class
                                {
                                    enum E { A, B }
                                }
                                """;
        const string fixedData = """
                                 class C<T>
                                     where T : class
                                 {
                                     enum E { A, B }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a one-line class whose opening brace stands on the clause's line, with a semicolon on its brace's line, is
    /// reported and gets no code fix
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyNoFixIsOfferedForAOneLineClassWithASemicolonOnItsBraceLine(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class C<T> {|RH5110:where|} T : class { T _x; };
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the change doc's RH5110 example with a comment between the closing brace and the semicolon: both classes are
    /// fixed, and each fix moves only its clause and keeps the comment and the semicolon behind the closing brace as written
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixKeepsTheCommentsInFrontOfTheSemicolonsOfTwoClasses(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class C<T> {|RH5110:where|} T : class
                                    {
                                        T _x;
                                    }
                                    // c
                                    ;
                                }

                                class D<T> {|RH5110:where|} T : class
                                {
                                    T _x;
                                } // c
                                ;
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class C<T>
                                         where T : class
                                     {
                                         T _x;
                                     }
                                     // c
                                     ;
                                 }

                                 class D<T>
                                     where T : class
                                 {
                                     T _x;
                                 } // c
                                 ;
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on a line of its own between a class's closing brace and its semicolon does not withhold the fix,
    /// which moves only the clause and keeps the comment and the semicolon on their lines
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixKeepsAnOwnLineCommentInFrontOfTheSemicolon(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class C<T> {|RH5110:where|} T : class
                                    {
                                        T _x;
                                    }
                                    // c
                                    ;
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class C<T>
                                         where T : class
                                     {
                                         T _x;
                                     }
                                     // c
                                     ;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a line comment behind a class's closing brace with the semicolon on the next line:
    /// the fix moves only the clause and keeps the comment and the semicolon as written
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfLineCommentBehindTheBraceIsFixedAndKept(string endOfLine)
    {
        const string testData = """
                                class D<T> {|RH5110:where|} T : class
                                {
                                    T _x;
                                } // c
                                ;
                                """;
        const string fixedData = """
                                 class D<T>
                                     where T : class
                                 {
                                     T _x;
                                 } // c
                                 ;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a block comment between a class's closing brace and its semicolon on the same line does not withhold the
    /// fix, which moves only the clause and keeps the comment and the semicolon as written
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixKeepsABlockCommentInFrontOfTheSemicolon(string endOfLine)
    {
        const string testData = """
                                class E<T> {|RH5110:where|} T : class
                                {
                                    T _x;
                                } /* c */;
                                """;
        const string fixedData = """
                                 class E<T>
                                     where T : class
                                 {
                                     T _x;
                                 } /* c */;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a directive between a class's closing brace and its semicolon does not withhold the fix, which moves only the
    /// clause and keeps the directives and the semicolon on their lines
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixKeepsADirectiveInFrontOfTheSemicolon(string endOfLine)
    {
        const string testData = """
                                class F<T> {|RH5110:where|} T : class
                                {
                                    T _x;
                                }
                                #if X
                                #endif
                                ;
                                """;
        const string fixedData = """
                                 class F<T>
                                     where T : class
                                 {
                                     T _x;
                                 }
                                 #if X
                                 #endif
                                 ;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that disabled text between a class's closing brace and its semicolon does not withhold the fix, which moves only
    /// the clause and keeps the disabled text and the semicolon as written
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixKeepsDisabledTextInFrontOfTheSemicolon(string endOfLine)
    {
        const string testData = """
                                class F<T> {|RH5110:where|} T : class
                                {
                                    T _x;
                                }
                                #if X
                                class G { }
                                #endif
                                ;
                                """;
        const string fixedData = """
                                 class F<T>
                                     where T : class
                                 {
                                     T _x;
                                 }
                                 #if X
                                 class G { }
                                 #endif
                                 ;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind the class's semicolon does not withhold the fix, which moves only the clause and keeps the
    /// semicolon and the comment behind the closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixKeepsTheSemicolonWithACommentBehindIt(string endOfLine)
    {
        const string testData = """
                                class D<T> {|RH5110:where|} T : class
                                {
                                    T _x;
                                }; // c
                                """;
        const string fixedData = """
                                 class D<T>
                                     where T : class
                                 {
                                     T _x;
                                 }; // c
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on a line of its own in front of the semicolon of a class nested inside the fixed class does not
    /// withhold the fix, which moves only the clause and keeps the nested class, the comment, and the semicolon as written
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixKeepsTheCommentInFrontOfTheSemicolonOfANestedClass(string endOfLine)
    {
        const string testData = """
                                class O<T> {|RH5110:where|} T : class
                                {
                                    class I
                                    {
                                        int _x;
                                    }
                                    // c
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class O<T>
                                     where T : class
                                 {
                                     class I
                                     {
                                         int _x;
                                     }
                                     // c
                                     ;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a class nested in another class whose opening brace stands on the clause's line, with a semicolon on a line
    /// of its own behind its closing brace, is reported and gets no code fix
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyNoFixIsOfferedForANestedOneLineClassWithASemicolonBehindIt(string endOfLine)
    {
        const string testData = """
                                class O
                                {
                                    class I<T> {|RH5110:where|} T : class { T _x; }
                                    ;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the RH5110-003 example: an expression body on a later line behind the last clause stays an expression body and
    /// keeps its code: its arrow is placed as the formatter places it, one level deeper than the declaration, where it was written
    /// there and where it was written further right, and the expression joins the arrow's line where the arrow stood alone on its
    /// line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyFixKeepsAnExpressionBodyOnALaterLineAndPlacesItsArrow(string endOfLine)
    {
        const string testCode = """
                                class D
                                {
                                    int M<T>() {|RH5110:where|} T : class
                                        => 1+2;

                                    int N<T>() {|RH5110:where|} T : class
                                                => 3+4;

                                    int O<T>() {|RH5110:where|} T : class
                                        =>
                                        5+6;
                                }
                                """;
        const string fixedCode = """
                                 class D
                                 {
                                     int M<T>()
                                         where T : class
                                         => 1+2;

                                     int N<T>()
                                         where T : class
                                         => 3+4;

                                     int O<T>()
                                         where T : class
                                         => 5+6;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a blank line between the last clause and an arrow that starts a later line is removed: the <c>=&gt;</c> starts
    /// the line below the clause, one level deeper than the declaration
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyFixRemovesABlankLineInFrontOfTheArrow(string endOfLine)
    {
        const string testCode = """
                                class D
                                {
                                    int M<T>() {|RH5110:where|} T : class

                                        => 1+2;
                                }
                                """;
        const string fixedCode = """
                                 class D
                                 {
                                     int M<T>()
                                         where T : class
                                         => 1+2;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that an arrow at the end of the last clause's line, with its expression on the next line, starts a line of its own
    /// below the clause, and the expression joins the arrow's line and stays an expression body, for a method returning
    /// <c>int</c> and for an <c>async</c> method returning an alias
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyFixPlacesAnArrowAtTheEndOfTheClausesLineBelowTheClause(string endOfLine)
    {
        const string testCode = """
                                using T = System.Threading.Tasks.Task;

                                class D
                                {
                                    int M<U>() {|RH5110:where|} U : class =>
                                        1+2;

                                    async T N<U>() {|RH5110:where|} U : class =>
                                        await T.Delay(1);
                                }
                                """;
        const string fixedCode = """
                                 using T = System.Threading.Tasks.Task;

                                 class D
                                 {
                                     int M<U>()
                                         where U : class
                                         => 1+2;

                                     async T N<U>()
                                         where U : class
                                         => await T.Delay(1);
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that an expression over several lines behind an arrow alone on its line joins the arrow's line, and its later line
    /// keeps its offset to the expression's first token: <c>Foo</c> moves from column 8 to column 11, so <c>2);</c> moves from
    /// column 12 to column 15
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyFixKeepsTheOffsetOfALaterLineToTheFirstTokenOfAnExpressionBehindALoneArrow(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M<T>() {|RH5110:where|} T : class
                                        =>
                                        Foo(1,
                                            2);

                                    int Foo(int a, int b) => a;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M<T>()
                                         where T : class
                                         => Foo(1,
                                                2);

                                     int Foo(int a, int b) => a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a documentation comment between the attribute list and the first modifier of a method whose clause the fix
    /// moves stays where it is, with the modifier it stands in front of, and that the code in front of the clause keeps its
    /// spacing, whether documentation comments are parsed or not
    /// </summary>
    /// <param name="parseDocumentation">Whether documentation comments are parsed as structured trivia</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(true, "\n", DisplayName = "Parsed, LF")]
    [DataRow(true, "\r\n", DisplayName = "Parsed, CRLF")]
    [DataRow(false, "\n", DisplayName = "Not parsed, LF")]
    [DataRow(false, "\r\n", DisplayName = "Not parsed, CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyFixKeepsADocumentationCommentInFrontOfTheFirstModifier(bool parseDocumentation, string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [Obsolete]
                                    /// <summary>x</summary>
                                    public  void M<T>() {|RH5110:where|} T : class
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     [Obsolete]
                                     /// <summary>x</summary>
                                     public  void M<T>()
                                         where T : class
                                     {
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test =>
                     {
                         if (parseDocumentation == false)
                         {
                             test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject);
                         }
                     });
    }

    /// <summary>
    /// Verifies the RH5110-003 example: the code in front of the clause and the body keep their lines, also the line break
    /// behind an attribute list in the parameter list and the line break inside an argument list of the body, which formatting
    /// the document would join
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifySpecificationExampleOfTheCodeInFrontOfTheClauseAndTheBodyKeepTheirLines(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class A : Attribute
                                {
                                }

                                class C
                                {
                                    void P<T>([A]
                                        int a, T b) {|RH5110:where|} T : class
                                    {
                                        M(
                                            1, 2);
                                    }

                                    void M(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class A : Attribute
                                 {
                                 }

                                 class C
                                 {
                                     void P<T>([A]
                                         int a, T b)
                                         where T : class
                                     {
                                         M(
                                             1, 2);
                                     }

                                     void M(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5110-003 example of code that cannot keep its lines: an expression body on the clause's line that moves with
    /// the clause and whose later line would start left of the declaration's line is laid out as formatting the declaration lays
    /// it out, so it becomes a block body and its wrapped argument list is aligned
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifySpecificationExampleOfAnExpressionBodyThatCannotKeepItsLinesIsLaidOut(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M<T>() {|RH5110:where|} T : class => Foo(1,
                                        2);

                                    int Foo(int a, int b) => a;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M<T>()
                                         where T : class
                                     {
                                         return Foo(1,
                                                    2);
                                     }

                                     int Foo(int a, int b) => a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the other side of the RH5110-003 example of code that cannot keep its lines: where the later line of the expression
    /// body stays right of the declaration's line once the expression moves with its first token behind the arrow, which starts a
    /// line below the clause, the expression body keeps its code and its lines, and its later line moves by as many columns as the
    /// expression's first token
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifySpecificationExampleOfAnExpressionBodyThatKeepsItsLinesMovesWithTheClause(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M<T>() {|RH5110:where|} T : class => Foo(1,
                                                                      2);

                                    int Foo(int a, int b) => a;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M<T>()
                                         where T : class
                                         => Foo(1,
                                                2);

                                     int Foo(int a, int b) => a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5110-003 rule for code that cannot keep its lines as written: a later line of the code in front of the clause
    /// that starts left of the declaration's line is laid out as formatting lays it out, so the parameter is aligned under the first
    /// one, while the body behind the clause keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyAHeaderLineWrittenLeftOfTheDeclarationsLineIsLaidOutAndTheBodyKeepsItsCode(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void P<T>(int a,
                                int b) {|RH5110:where|} T : class
                                    {
                                        int  x  =  a;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void P<T>(int a,
                                               int b)
                                         where T : class
                                     {
                                         int  x  =  a;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5110-003 example of a tab in front of a line that moves, in the code in front of the clause: the whitespace in
    /// front of <c>U&gt;</c> is one tab, so the fix is withheld, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyNoFixIsOfferedForCodeInFrontOfTheClauseWithATabInFrontOfALine(string endOfLine)
    {
        const string testCode = """
                                class C<T,
                                →U> {|RH5110:where|} T : class
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies the RH5110-003 example of a tab in front of a line that moves, in the body behind the clause: the whitespace in front
    /// of the member <c>T _x;</c> is one tab, so the fix is withheld, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyNoFixIsOfferedForABodyWithATabInFrontOfAMember(string endOfLine)
    {
        const string testCode = """
                                class D<T> {|RH5110:where|} T : class
                                {
                                →T _x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies the RH5110-003 tab rule for a method that does not start in column 0: a tab in front of a statement of its block body
    /// withholds the fix, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyNoFixIsOfferedForAMethodBodyWithATabInFrontOfAStatement(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void P<T>() {|RH5110:where|} T : class
                                    {
                                →int x = 1;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies the other side of the RH5110-003 tab rule: a tab in front of a <c>#pragma</c> line in the body, a line that keeps its
    /// column, leaves the fix offered, and the line keeps its tab
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifySpecificationExampleOfATabInFrontOfAPragmaLineIsKept(string endOfLine)
    {
        const string testCode = """
                                class E<T> {|RH5110:where|} T : class
                                {
                                →#pragma warning disable CS0169
                                    T _x;
                                }
                                """;
        const string fixedCode = """
                                 class E<T>
                                     where T : class
                                 {
                                 →#pragma warning disable CS0169
                                     T _x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testCode), ExpandWhitespaceMarkers(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies the other side of the RH5110-003 tab rule for tabs between two tokens: a tab inside the code in front of the clause
    /// and a tab inside a member of the body withhold nothing, and both stay
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyATabBetweenTwoTokensWithholdsNothingAndIsKept(string endOfLine)
    {
        const string testCode = """
                                class G<T,→U> {|RH5110:where|} T : class
                                {
                                    T→_x;
                                }
                                """;
        const string fixedCode = """
                                 class G<T,→U>
                                     where T : class
                                 {
                                     T→_x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testCode), ExpandWhitespaceMarkers(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies the other side of the RH5110-003 tab rule for the lines above the code: a tab in front of a comment line above the
    /// declaration withholds nothing, and the comment line keeps its tab
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyATabInFrontOfACommentLineAboveTheDeclarationWithholdsNothingAndIsKept(string endOfLine)
    {
        const string testCode = """
                                namespace N
                                {
                                →// c
                                    class F<T> {|RH5110:where|} T : class
                                    {
                                        T _x;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 namespace N
                                 {
                                 →// c
                                     class F<T>
                                         where T : class
                                     {
                                         T _x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testCode), ExpandWhitespaceMarkers(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies the RH5110-003 example of a tab on the line of the first token of an expression that spans lines: in front of the
    /// <c>=&gt;</c> that starts the line (<c>M</c>), in front of the <c>where</c> keyword that starts it (<c>N</c>), and between the
    /// <c>=&gt;</c> and the expression (<c>O</c>) each withhold the fix, while the diagnostics stay
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifySpecificationExampleOfATabOnTheFirstLineOfAnExpressionThatSpansLinesWithholdsTheFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M<T>() {|RH5110:where|} T : class
                                →=> Foo(1,
                                               2);

                                    int N<T>()
                                →{|RH5110:where|} T : class => Foo(1,
                                                              2);

                                    int O<T>() {|RH5110:where|} T : class
                                        =>→Foo(1,
                                               2);

                                    int Foo(int a, int b) => a;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies the RH5110-003 tab rule for a tab between two tokens of the declaration in front of the expression, on the line of
    /// the expression's first token: the tab between <c>)</c> and the <c>where</c> keyword withholds the fix, while the diagnostic
    /// stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyNoFixIsOfferedForATabInFrontOfTheClauseOnTheLineOfTheFirstTokenOfAnExpressionThatSpansLines(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int R<T>()→{|RH5110:where|} T : class => Foo(1,
                                                                      2);

                                    int Foo(int a, int b) => a;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies the RH5110-003 tab rule for a tab inside a comment in front of the first token of an expression that spans lines, on
    /// that token's line: a tab anywhere on that line in front of the token withholds the fix, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyNoFixIsOfferedForATabInsideACommentOnTheLineOfTheFirstTokenOfAnExpressionThatSpansLines(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M<T>() /*→*/ {|RH5110:where|} T : class => Foo(1,
                                                                            2);

                                    int Foo(int a, int b) => a;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies the RH5110-003 tab rule for a tab inside a string literal in front of the first token of an expression that spans
    /// lines, on that token's line: a tab anywhere on that line in front of the token withholds the fix, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyNoFixIsOfferedForATabInsideALiteralOnTheLineOfTheFirstTokenOfAnExpressionThatSpansLines(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    [System.Obsolete("a→b")] int M<T>() {|RH5110:where|} T : class => Foo(1,
                                                                                               2);

                                    int Foo(int a, int b) => a;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies the RH5110-003 tab rule for an expression that spans lines and starts a line of its own behind an arrow alone on its
    /// line: a tab in front of the expression's first token withholds the fix, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyNoFixIsOfferedForATabInFrontOfAnExpressionThatSpansLinesBehindALoneArrow(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M<T>() {|RH5110:where|} T : class
                                        =>
                                →Foo(1,
                                            2);

                                    int Foo(int a, int b) => a;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies the RH5110-003 tab rule for the code in front of the first clause: a tab in front of the declaration's first token,
    /// on the line of the first token of a header that spans lines, withholds the fix, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyNoFixIsOfferedForATabInFrontOfTheFirstTokenOfAHeaderThatSpansLines(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                →void P<T>(int a,
                                           int b) {|RH5110:where|} T : class
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies the RH5110-003 example of a tab on the line of the first token of the code in front of the clause or of a body that
    /// spans lines: a tab between a member and the declaration that shares its line (<c>B</c>), and a tab inside a comment in front
    /// of the opening brace of a method body (<c>D</c>) and of a type body (<c>E</c>) each withhold the fix, while the diagnostics
    /// stay
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifySpecificationExampleOfATabOnTheFirstLineOfAHeaderOrABodyThatSpansLinesWithholdsTheFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int x;→int B<T>(int a,
                                                   int b) {|RH5110:where|} T : class => a;

                                    void D<T>() {|RH5110:where|} T : class
                                    /*→*/ {
                                        Foo();
                                    }

                                    void Foo() { }
                                }

                                class E<T> {|RH5110:where|} T : class
                                /*→*/ {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies the RH5110-003 tab rule for the code in front of the clause when the declaration starts behind another member on
    /// its line: the tab between <c>int x;</c> and the header that spans lines withholds the fix, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyNoFixIsOfferedForATabInFrontOfAHeaderThatSpansLinesBehindAMemberOnItsLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int x;→int B<T>(int a,
                                                   int b) {|RH5110:where|} T : class => a;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies the RH5110-003 tab rule for a method body: a tab inside a comment in front of the body's opening brace, on the line
    /// of the body's first token, withholds the fix, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyNoFixIsOfferedForATabInsideACommentInFrontOfTheOpeningBraceOfAMethodBody(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void D<T>() {|RH5110:where|} T : class
                                    /*→*/ {
                                        Foo();
                                    }

                                    void Foo() { }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies the RH5110-003 tab rule for a type body: a tab inside a comment in front of the body's opening brace, on the line of
    /// the body's first token, withholds the fix, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyNoFixIsOfferedForATabInsideACommentInFrontOfTheOpeningBraceOfATypeBody(string endOfLine)
    {
        const string testCode = """
                                class E<T> {|RH5110:where|} T : class
                                /*→*/ {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies the other side of the RH5110-003 tab rule from its example: an expression on one line keeps the fix offered, also
    /// with a tab in front of the <c>=&gt;</c> (<c>P</c>) or in front of the expression's first token (<c>Q</c>), and the tab is laid
    /// out with the arrow's gaps
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifySpecificationExampleOfATabAroundTheArrowOfAnExpressionOnOneLineIsLaidOut(string endOfLine)
    {
        const string testCode = """
                                class D
                                {
                                    int P<T>() {|RH5110:where|} T : class
                                →=> 1+2;

                                    int Q<T>() {|RH5110:where|} T : class =>
                                →1+2;
                                }
                                """;
        const string fixedCode = """
                                 class D
                                 {
                                     int P<T>()
                                         where T : class
                                         => 1+2;

                                     int Q<T>()
                                         where T : class
                                         => 1+2;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testCode), fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the other side of the RH5110-003 tab rule on the line of the first token of an expression that spans lines: a tab
    /// between two tokens behind that first token is the expression's own, withholds nothing, and stays, while the later line keeps
    /// its offset to <c>Foo</c>, which moves from column 34 to column 11
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyATabBehindTheFirstTokenOfAnExpressionThatSpansLinesWithholdsNothingAndIsKept(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M<T>() {|RH5110:where|} T : class => Foo(1,→2,
                                                                      3);

                                    int Foo(int a, int b, int c) => a;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M<T>()
                                         where T : class
                                         => Foo(1,→2,
                                                3);

                                     int Foo(int a, int b, int c) => a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testCode), ExpandWhitespaceMarkers(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies the other side of the RH5110-003 tab rule on a later line of an expression that spans lines: a tab between two
    /// tokens of that line is the expression's own, withholds nothing, and stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyATabBetweenTwoTokensOfALaterLineOfAnExpressionWithholdsNothingAndIsKept(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M<T>() {|RH5110:where|} T : class => Foo(1,
                                                                      2,→3);

                                    int Foo(int a, int b, int c) => a;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M<T>()
                                         where T : class
                                         => Foo(1,
                                                2,→3);

                                     int Foo(int a, int b, int c) => a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testCode), ExpandWhitespaceMarkers(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies the other side of the RH5110-003 tab rule for a line above the expression: a tab in front of the <c>where</c> keyword
    /// on a line above the line of an expression that spans lines withholds nothing, and the gap in front of the keyword is laid out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    public async Task VerifyATabInFrontOfAClauseAboveAnExpressionThatSpansLinesWithholdsNothing(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M<T>()
                                →{|RH5110:where|} T : class
                                        => Foo(1,
                                               2);

                                    int Foo(int a, int b) => a;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M<T>()
                                         where T : class
                                         => Foo(1,
                                                2);

                                     int Foo(int a, int b) => a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testCode), fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's example: a comment in front of the opening brace of a list of auto accessors in the type withholds
    /// the fix, because the formatter refuses the type the fix formats (FMT-UNSUP-025), while the diagnostic stays, under LF and
    /// CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-025")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task NoFixIsOfferedInATypeThatHoldsACommentInFrontOfTheOpeningBraceOfAnAccessorList(string endOfLine)
    {
        const string source = """
                              class C<T> {|RH5110:where|} T : class
                              {
                                  int P /* p */ { get; set; }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    void  M<T>( T  item ) {|#0:where|} T : class
                                    {
                                        var  x  =  item;
                                    }

                                    int N<U>() {|#1:where|} U : struct => 1+2;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void  M<T>( T  item )
                                         where T : class
                                     {
                                         var  x  =  item;
                                     }

                                     int N<U>()
                                         where U : struct
                                         => 1+2;
                                 }
                                 """;

        // Each fix moves only its clause, so the code around the clauses keeps its spacing and the expression body stays one
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}