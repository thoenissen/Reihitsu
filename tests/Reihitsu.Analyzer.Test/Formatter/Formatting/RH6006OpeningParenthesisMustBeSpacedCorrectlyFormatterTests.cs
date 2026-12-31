using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer"/>
/// </summary>
[TestClass]
public class RH6006OpeningParenthesisMustBeSpacedCorrectlyFormatterTests : FormatterTestsBase<RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter fixes the targeted violation and clears the analyzer diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    int Method()
                                    {
                                        return ({|#0: |}0);
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     int Method()
                                     {
                                         return (0);
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData,
                              fixedData,
                              Diagnostics(RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter deletes the whitespace in front of the parenthesis of a declaration, a constructor
    /// initializer, an attribute, and a constraint, so that its output raises no diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6006-004")]
    [Requirement("FMT-SPACE-034")]
    [Requirement("FMT-SPACE-043")]
    public async Task VerifyFormatterFixesWhitespaceInFrontOfDeclarationParentheses()
    {
        const string testData = """
                                using System;

                                class B
                                {
                                    public B(int a)
                                    {
                                    }

                                    ~B{|RH6006: |}()
                                    {
                                    }

                                    public static B operator +{|RH6006: |}(B a, B b)
                                    {
                                        return a;
                                    }

                                    public static implicit operator int{|RH6006: |}(B b)
                                    {
                                        return 0;
                                    }
                                }

                                class D : B
                                {
                                    [Obsolete{|RH6006: |}("old")]
                                    public D{|RH6006: |}()
                                        : base{|RH6006: |}(1)
                                    {
                                    }

                                    int M{|RH6006:  |}(int a)
                                    {
                                        return a;
                                    }
                                }

                                class E{|RH6006: |}(int a) : B{|RH6006: |}(a);

                                class G<T>
                                    where T : new{|RH6006: |}();

                                static class H
                                {
                                    extension{|RH6006: |}(string s)
                                    {
                                        public int N => 1;
                                    }
                                }

                                union U{|RH6006: |}(int, string);

                                delegate void F{|RH6006: |}(int x);
                                """;
        const string fixedData = """
                                 using System;

                                 class B
                                 {
                                     public B(int a)
                                     {
                                     }

                                     ~B()
                                     {
                                     }

                                     public static B operator +(B a, B b)
                                     {
                                         return a;
                                     }

                                     public static implicit operator int(B b)
                                     {
                                         return 0;
                                     }
                                 }

                                 class D : B
                                 {
                                     [Obsolete("old")]
                                     public D()
                                         : base(1)
                                     {
                                     }

                                     int M(int a)
                                     {
                                         return a;
                                     }
                                 }

                                 class E(int a) : B(a);

                                 class G<T>
                                     where T : new();

                                 static class H
                                 {
                                     extension(string s)
                                     {
                                         public int N => 1;
                                     }
                                 }

                                 union U(int, string);

                                 delegate void F(int x);
                                 """;

        await VerifyFormatter(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter deletes the whitespace in front of the parenthesis of an argument list and of a keyword, and
    /// keeps the space in front of the parentheses the rule does not report, so that its output raises no diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6006-004")]
    [Requirement("RH6006-005")]
    [Requirement("RH6006-006")]
    [Requirement("FMT-SPACE-034")]
    [Requirement("FMT-SPACE-035")]
    public async Task VerifyFormatterFixesWhitespaceInFrontOfExpressionParentheses()
    {
        const string testData = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    C(int a)
                                    {
                                    }

                                    int M(int a)
                                    {
                                        var l = new List<int>{|RH6006: |}();
                                        var s = nameof{|RH6006: |}(a);
                                        C b = new{|RH6006: |}(2);
                                        List<int> w = [with{|RH6006: |}(4), 1];
                                        var t = typeof{|RH6006: |}(C);
                                        var d = default{|RH6006: |}(int);
                                        var z = sizeof{|RH6006: |}(int);
                                        var c = checked{|RH6006: |}(a + 1);
                                        var u = unchecked{|RH6006: |}(a + 1);
                                        var x = 2 * (a + 1);

                                        Action<int> q = delegate{|RH6006: |}(int y)
                                                        {
                                                        };
                                        Func<int, int> f = static (y) => y;

                                        void L{|RH6006: |}(int y)
                                        {
                                        }

                                        return M{|RH6006:  |}(a);
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     C(int a)
                                     {
                                     }

                                     int M(int a)
                                     {
                                         var l = new List<int>();
                                         var s = nameof(a);
                                         C b = new(2);
                                         List<int> w = [with(4), 1];
                                         var t = typeof(C);
                                         var d = default(int);
                                         var z = sizeof(int);
                                         var c = checked(a + 1);
                                         var u = unchecked(a + 1);
                                         var x = 2 * (a + 1);

                                         Action<int> q = delegate(int y)
                                                         {
                                                         };
                                         Func<int, int> f = static (y) => y;

                                         void L(int y)
                                         {
                                         }

                                         return M(a);
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData, fixedData);
    }

    #endregion // Tests
}