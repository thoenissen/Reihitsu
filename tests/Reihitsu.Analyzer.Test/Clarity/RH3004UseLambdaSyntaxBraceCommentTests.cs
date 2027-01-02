using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3004UseLambdaSyntaxCodeFixProvider"/> on a comment behind the closing brace of an anonymous method that is not written in parentheses: the comment is not part of the block, so a block that only returns a value becomes an expression body with the comment behind it, in every position, while a comment in front of the closing brace keeps a block body
/// </summary>
[TestClass]
public class RH3004UseLambdaSyntaxBraceCommentTests : BatchCodeFixTestsBase<RH3004UseLambdaSyntaxAnalyzer, RH3004UseLambdaSyntaxCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a comment behind the closing brace of a block that only returns a value stands
    /// behind the expression body, in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    public async Task SpecExampleCommentBehindTheClosingBraceStandsBehindTheExpressionBody(string endOfLine)
    {
        const string source = """"
                              using System;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M() => $"""
                                      {N({|RH3004:delegate|} () { return 1; } /* c */)}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M() => $"""
                                           {N(() => 1 /* c */)}
                                           """;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment in front of the closing brace keeps the block body, and a comment
    /// behind the closing brace of a block that does more than return a value stays behind the block body's closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    [Requirement("SHARED-FIX-017")]
    public async Task SpecExampleCommentInFrontOfTheClosingBraceOrBehindABlockThatDoesMoreKeepsTheBlockBody(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void N(Func<int> f)
                                  {
                                  }

                                  void M()
                                  {
                                      N({|RH3004:delegate|} ()
                                        {
                                            return 1;
                                            /* c */
                                        });
                                      N({|RH3004:delegate|} ()
                                        {
                                            Console.WriteLine(); return 2;
                                        } /* d */);
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void N(Func<int> f)
                                       {
                                       }

                                       void M()
                                       {
                                           N(() =>
                                             {
                                                 return 1;
                                                 /* c */
                                             });
                                           N(() =>
                                             {
                                                 Console.WriteLine(); return 2;
                                             } /* d */);
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment behind the closing brace shares its line with the code the fix rewrites,
    /// so no fix is offered in an argument, an assignment's value, a branch of a conditional expression, a variable initializer
    /// whose block spans lines, and a returned value
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task SpecExampleCommentBehindTheClosingBraceOnALineOfCodeWithholdsTheFixInEveryPosition(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void N(Func<int> f)
                                  {
                                  }

                                  Func<int> M(Func<int> p, bool b)
                                  {
                                      N({|RH3004:delegate|} () { return 1; } /* c */);
                                      p = {|RH3004:delegate|} () { return 2; } /* d */;
                                      Func<int> v = b ? {|RH3004:delegate|} () { return 3; } /* e */ : null;
                                      Func<int> w = {|RH3004:delegate|} ()
                                                    {
                                                        return 4;
                                                    } /* f */;

                                      return {|RH3004:delegate|} () { return 6; } /* h */;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies a comment behind the closing brace of an anonymous method that is the value of an assignment, <c>=</c>,
    /// <c>+=</c>, or <c>??=</c>, stands behind the expression body and no parentheses are added, in an interpolated string that
    /// spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    public async Task CommentBehindTheClosingBraceInAnAssignmentStandsBehindTheExpressionBody(string endOfLine)
    {
        const string source = """"
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int> p, bool b, int k) => $"""
                                      {N(() =>
                                      {
                                          p = {|RH3004:delegate|} () { return 1; } /* c */;
                                          p += {|RH3004:delegate|} () { return 2; } /* d */;
                                          p ??= {|RH3004:delegate|} () { return 3; } /* e */;

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int> p, bool b, int k) => $"""
                                           {N(() =>
                                           {
                                               p = () => 1 /* c */;
                                               p += () => 2 /* d */;
                                               p ??= () => 3 /* e */;

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies a comment behind the closing brace of an anonymous method in each branch of a conditional expression stands
    /// behind the expression body, in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    public async Task CommentBehindTheClosingBraceInABranchOfAConditionalStandsBehindTheExpressionBody(string endOfLine)
    {
        const string source = """"
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int> p, bool b, int k) => $"""
                                      {N(() =>
                                      {
                                          Func<int> v = b ? null : {|RH3004:delegate|} () { return 1; } /* c */;
                                          Func<int> w = b ? {|RH3004:delegate|} () { return 2; } /* d */ : null;

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int> p, bool b, int k) => $"""
                                           {N(() =>
                                           {
                                               Func<int> v = b ? null : () => 1 /* c */;
                                               Func<int> w = b ? () => 2 /* d */ : null;

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies an end-of-line comment behind the closing brace of an anonymous method in the true branch of a conditional
    /// expression stands behind the expression body, and the <c>:</c> on the next line stays where it stood, in an interpolated
    /// string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    public async Task EndOfLineCommentBehindTheClosingBraceInAConditionalBranchKeepsTheNextLineWhereItStood(string endOfLine)
    {
        const string source = """"
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int> p, bool b, int k) => $"""
                                      {N(() =>
                                      {
                                          Func<int> v = b ? {|RH3004:delegate|} () { return 1; } // c
                                                          : null;

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int> p, bool b, int k) => $"""
                                           {N(() =>
                                           {
                                               Func<int> v = b ? () => 1 // c
                                                               : null;

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies a comment behind the closing brace of an anonymous method that is an element of an array initializer or of a
    /// collection initializer stands behind the expression body, in an interpolated string that spans lines, where RH5104 does
    /// not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    public async Task CommentBehindTheClosingBraceInAnArrayAndACollectionInitializerStandsBehindTheExpressionBody(string endOfLine)
    {
        const string source = """"
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int> p, bool b, int k) => $"""
                                      {N(() =>
                                      {
                                          var a = new Func<int>[] { {|RH3004:delegate|} () { return 1; } /* c */, null };
                                          var l = new List<Func<int>> { {|RH3004:delegate|} () { return 2; } /* d */ };

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int> p, bool b, int k) => $"""
                                           {N(() =>
                                           {
                                               var a = new Func<int>[] { () => 1 /* c */, null };
                                               var l = new List<Func<int>> { () => 2 /* d */ };

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies a comment behind the closing brace of an anonymous method that is an element of a tuple stands behind the
    /// expression body, in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    public async Task CommentBehindTheClosingBraceInATupleElementStandsBehindTheExpressionBody(string endOfLine)
    {
        const string source = """"
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int> p, bool b, int k) => $"""
                                      {N(() =>
                                      {
                                          (Func<int>, int) t = ({|RH3004:delegate|} () { return 1; } /* c */, 2);

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int> p, bool b, int k) => $"""
                                           {N(() =>
                                           {
                                               (Func<int>, int) t = (() => 1 /* c */, 2);

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies a comment behind the closing brace of an anonymous method that is the expression body of a lambda stands behind
    /// the anonymous method's own expression body, in an interpolated string that spans lines, where RH5104 does not report the
    /// comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    public async Task CommentBehindTheClosingBraceInALambdaExpressionBodyStandsBehindTheExpressionBody(string endOfLine)
    {
        const string source = """"
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int> p, bool b, int k) => $"""
                                      {N(() =>
                                      {
                                          Func<Func<int>> g = () => {|RH3004:delegate|} () { return 1; } /* c */;

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int> p, bool b, int k) => $"""
                                           {N(() =>
                                           {
                                               Func<Func<int>> g = () => () => 1 /* c */;

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies a comment behind the closing brace of an anonymous method that is the result of a switch expression arm stands
    /// behind the expression body, in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    public async Task CommentBehindTheClosingBraceInASwitchExpressionArmStandsBehindTheExpressionBody(string endOfLine)
    {
        const string source = """"
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int> p, bool b, int k) => $"""
                                      {N(() =>
                                      {
                                          Func<int> s = k switch { 0 => {|RH3004:delegate|} () { return 1; } /* c */, _ => null };

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int> p, bool b, int k) => $"""
                                           {N(() =>
                                           {
                                               Func<int> s = k switch { 0 => () => 1 /* c */, _ => null };

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies a comment behind the closing brace of an anonymous method that stands inside parentheses which are the operand
    /// of a binary operator stands behind the expression body inside those parentheses, and no further pair is added, in an
    /// interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    [Requirement("RH3004-012")]
    public async Task CommentBehindTheClosingBraceInsideParenthesesThatAreABinaryOperandStandsBehindTheExpressionBody(string endOfLine)
    {
        const string source = """"
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int> p, bool b, int k) => $"""
                                      {N(() =>
                                      {
                                          var a = ({|RH3004:delegate|} () { return 1; } /* c */) + p;

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int> p, bool b, int k) => $"""
                                           {N(() =>
                                           {
                                               var a = (() => 1 /* c */) + p;

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the whitespace in front of a comment behind the closing brace is written as written: four spaces, two spaces,
    /// or none, in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    public async Task WhitespaceInFrontOfACommentBehindTheClosingBraceIsWrittenAsWritten(string endOfLine)
    {
        const string source = """"
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int> p, bool b, int k) => $"""
                                      {N(() =>
                                      {
                                          p = {|RH3004:delegate|} () { return 1; }    /* c */;
                                          p = {|RH3004:delegate|} () { return 2; }  /* d */;
                                          p = {|RH3004:delegate|} () { return 3; }/* e */;

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int> p, bool b, int k) => $"""
                                           {N(() =>
                                           {
                                               p = () => 1    /* c */;
                                               p = () => 2  /* d */;
                                               p = () => 3/* e */;

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies two comments behind the closing brace both stand behind the expression body, in their order, in an interpolated
    /// string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    public async Task TwoCommentsBehindTheClosingBraceStandBehindTheExpressionBody(string endOfLine)
    {
        const string source = """"
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int> p, bool b, int k) => $"""
                                      {N(() =>
                                      {
                                          p = {|RH3004:delegate|} () { return 1; } /* c */ /* d */;

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int> p, bool b, int k) => $"""
                                           {N(() =>
                                           {
                                               p = () => 1 /* c */ /* d */;

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that where documentation comments are parsed, a <c>/** */</c> comment written behind the closing brace is not
    /// the brace's trailing trivia but the leading trivia of the next token, so the block still only returns a value, becomes
    /// an expression body, and the comment stays in front of the next token, in an interpolated string that spans lines, where
    /// RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    public async Task ParsedDocumentationStyleCommentBehindTheClosingBraceBelongsToTheNextTokenAndStaysInFrontOfIt(string endOfLine)
    {
        const string source = """"
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int> p, bool b, int k) => $"""
                                      {N(() =>
                                      {
                                          p = {|RH3004:delegate|} () { return 1; } /** c */;

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int> p, bool b, int k) => $"""
                                           {N(() =>
                                           {
                                               p = () => 1 /** c */;

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that where documentation comments are not parsed, a <c>/** */</c> comment behind the closing brace is the
    /// brace's trailing trivia and stands behind the expression body, in an interpolated string that spans lines, where RH5104
    /// does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    public async Task UnparsedDelimitedDocumentationStyleCommentBehindTheClosingBraceStandsBehindTheExpressionBody(string endOfLine)
    {
        const string source = """"
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int> p, bool b, int k) => $"""
                                      {N(() =>
                                      {
                                          p = {|RH3004:delegate|} () { return 1; } /** c */;

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int> p, bool b, int k) => $"""
                                           {N(() =>
                                           {
                                               p = () => 1 /** c */;

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that where documentation comments are not parsed, a <c>///</c> comment behind the closing brace is the brace's
    /// trailing trivia and stands behind the expression body, and the next line stays where it stood, in an interpolated string
    /// that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    public async Task UnparsedSingleLineDocumentationStyleCommentBehindTheClosingBraceStandsBehindTheExpressionBody(string endOfLine)
    {
        const string source = """"
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int> p, bool b, int k) => $"""
                                      {N(() =>
                                      {
                                          _ = N({|RH3004:delegate|} () { return 1; } /// c
                                          );

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int> p, bool b, int k) => $"""
                                           {N(() =>
                                           {
                                               _ = N(() => 1 /// c
                                               );

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that where documentation comments are parsed, a <c>///</c> comment written behind the closing brace is not the
    /// brace's trailing trivia but the leading trivia of the next token, so the block still only returns a value, becomes an
    /// expression body, and the comment and the next line stay where they stood, in an interpolated string that spans lines,
    /// where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    public async Task ParsedSingleLineDocumentationStyleCommentBehindTheClosingBraceBelongsToTheNextTokenAndStaysInFrontOfIt(string endOfLine)
    {
        const string source = """"
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int> p, bool b, int k) => $"""
                                      {N(() =>
                                      {
                                          _ = N({|RH3004:delegate|} () { return 1; } /// c
                                          );

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int> p, bool b, int k) => $"""
                                           {N(() =>
                                           {
                                               _ = N(() => 1 /// c
                                               );

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies a delimited comment over two lines behind the closing brace stands behind the expression body, and its later
    /// line keeps its column, in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    public async Task DelimitedCommentOverTwoLinesBehindTheClosingBraceStandsBehindTheExpressionBody(string endOfLine)
    {
        const string source = """"
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int> p, bool b, int k) => $"""
                                      {N(() =>
                                      {
                                          p = {|RH3004:delegate|} () { return 1; } /* c
                                                     d */;

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int> p, bool b, int k) => $"""
                                           {N(() =>
                                           {
                                               p = () => 1 /* c
                                                          d */;

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies a delimited comment over two lines behind the closing brace whose later line starts with <c>#</c> does not
    /// withhold the fix, because it stands behind the closing brace, outside the span that a <c>#</c> line is looked for in;
    /// the comment stands behind the expression body, and its later line keeps its column, in an interpolated string that spans
    /// lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    [Requirement("RH3004-008")]
    public async Task DelimitedCommentWithAHashLineBehindTheClosingBraceDoesNotWithholdTheFix(string endOfLine)
    {
        const string source = """"
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int> p, bool b, int k) => $"""
                                      {N(() =>
                                      {
                                          p = {|RH3004:delegate|} () { return 1; } /* c
                              #d */;

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int> p, bool b, int k) => $"""
                                           {N(() =>
                                           {
                                               p = () => 1 /* c
                                   #d */;

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies a comment on the line after the closing brace, in front of the next token, is not touched: the block
    /// becomes an expression body and the comment line stays where it stood
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    public async Task CommentOnTheLineAfterTheClosingBraceStaysWhereItStood(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N(Func<int> f)
                                    {
                                    }

                                    void M()
                                    {
                                        N({|RH3004:delegate|} () { return 1; }
                                          /* c */);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void N(Func<int> f)
                                     {
                                     }

                                     void M()
                                     {
                                         N(() => 1
                                           /* c */);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a delimited comment over two lines in the parameter list withholds the fix only on the block-body path, so a
    /// block that only returns a value with a comment behind its closing brace is fixed to an expression body with the comment
    /// behind it, and the later line of the parameter list's comment keeps its column, in an interpolated string that spans
    /// lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    [Requirement("RH3004-008")]
    public async Task ParameterListCommentOverTwoLinesWithACommentBehindTheClosingBraceIsFixed(string endOfLine)
    {
        const string source = """"
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int, int, int> q) => $"""
                                      {N(() =>
                                      {
                                          q = {|RH3004:delegate|} (int a, /* x
                                                                       y */
                                                        int b) { return a; } /* c */;

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int, int, int> q) => $"""
                                           {N(() =>
                                           {
                                               q = (int a, /* x
                                                                            y */
                                                    int b) => a /* c */;

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies a block over two lines inside a hole of an interpolated string withholds the fix only on the block-body
    /// path, so a block that only returns a value with a comment behind its closing brace is fixed to an expression body
    /// with the comment behind it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    [Requirement("RH3004-008")]
    public async Task BlockOverTwoLinesInAnInterpolationHoleWithACommentBehindTheClosingBraceIsFixed(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    int N(Func<int> f)
                                    {
                                        return f();
                                    }

                                    string M()
                                    {
                                        return $"{N({|RH3004:delegate|} () {
                                            return 1; } /* c */)}";
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     int N(Func<int> f)
                                     {
                                         return f();
                                     }

                                     string M()
                                     {
                                         return $"{N(() => 1 /* c */)}";
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix is still withheld where the lambda with an expression body would bind to another overload: a
    /// comment behind the closing brace does not keep the block body the binding check would bind instead
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-013")]
    public async Task FixWithheldWhereTheExpressionBodyBindsToAnExpressionTreeOverloadWithACommentBehindTheClosingBrace()
    {
        const string testCode = """
                                using System;
                                using System.Linq.Expressions;

                                class C
                                {
                                    void N(Func<int> f)
                                    {
                                    }

                                    void N(Expression<Func<int>> e)
                                    {
                                    }

                                    void M()
                                    {
                                        N({|RH3004:delegate|} () { return 1; } /* c */);
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method nested in the block of another one, with a comment behind its closing brace, is fixed to an
    /// expression body with the comment behind it, while the outer fix stays withheld because the comment then stands in front
    /// of the <c>;</c> of the outer block's statement, in an interpolated string that spans lines, where RH5104 does not report
    /// the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-003")]
    public async Task NestedAnonymousMethodWithACommentBehindTheClosingBraceIsFixedWhileTheOuterFixStaysWithheld()
    {
        const string source = """"
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int> p, bool b, int k) => $"""
                                      {N(() =>
                                      {
                                          Func<Func<int>> g = {|RH3004:delegate|} () { return {|RH3004:delegate|} () { return 1; } /* c */; };

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int> p, bool b, int k) => $"""
                                           {N(() =>
                                           {
                                               Func<Func<int>> g = {|RH3004:delegate|} () { return () => 1 /* c */; };

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies an anonymous method returned from the block body of a lambda, with a comment behind its closing brace, is fixed
    /// to an expression body with the comment behind it, in an interpolated string that spans lines, where RH5104 does not
    /// report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-003")]
    public async Task AnonymousMethodReturnedFromALambdaBlockWithACommentBehindTheClosingBraceStandsBehindTheExpressionBody(string endOfLine)
    {
        const string source = """"
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int> p, bool b, int k) => $"""
                                      {N(() =>
                                      {
                                          Func<Func<int>> g = () => { return {|RH3004:delegate|} () { return 1; } /* c */; };

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int> p, bool b, int k) => $"""
                                           {N(() =>
                                           {
                                               Func<Func<int>> g = () => { return () => 1 /* c */; };

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies one Fix All application corrects two anonymous methods of one call, each with a comment behind its closing
    /// brace, to expression bodies with the comments behind them
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("RH3004-003")]
    public async Task FixAllWritesEveryCommentBehindTheClosingBraceBehindItsExpressionBodyInOneIteration(string endOfLine)
    {
        var scenario = GetFixAllScenario();
        var testCode = scenario.Source
                               .Replace("{|#0:", "{|RH3004:")
                               .Replace("{|#1:", "{|RH3004:");

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, scenario.FixedSource, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static int N(Func<int> f, Func<int> g) => f() + g();

                                    string M() => $"""
                                        {N({|#0:delegate|} () { return 1; } /* a */, {|#1:delegate|} () { return 2; } /* b */)}
                                        """;
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     static int N(Func<int> f, Func<int> g) => f() + g();

                                     string M() => $"""
                                         {N(() => 1 /* a */, () => 2 /* b */)}
                                         """;
                                 }
                                 """";

        // Verifying two anonymous methods of one call, each with a comment behind its closing brace, become expression bodies
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3004UseLambdaSyntaxAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}