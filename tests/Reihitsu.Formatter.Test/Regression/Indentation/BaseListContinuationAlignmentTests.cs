using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Indentation;

/// <summary>
/// Full-pipeline tests for a line inside a type of a base list, which a comment inside the type's type argument list keeps
/// from being joined: it aligns with that type's first token, whatever the number of types in the list (FMT-INDENT-013)
/// </summary>
[TestClass]
public class BaseListContinuationAlignmentTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a line inside the only type of a class base list, kept there by a comment inside
    /// its type argument list, aligns with that type's first token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-013")]
    public void LineInsideOnlyBaseTypeAlignsWithTheType()
    {
        const string input = """
                             using System;

                             class B : IEquatable< // c
                                 B>
                             {
                                 public bool Equals(B other)
                                 {
                                     return true;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class B : IEquatable< // c
                                          B>
                                {
                                    public bool Equals(B other)
                                    {
                                        return true;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a line inside the later type of a base list with two types, kept there by a
    /// comment inside its type argument list, aligns with that type's first token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-013")]
    public void LineInsideLaterBaseTypeAlignsWithTheType()
    {
        const string input = """
                             using System;

                             class C : IDisposable,
                                       IEquatable< // c
                                 C>
                             {
                                 public void Dispose()
                                 {
                                 }

                                 public bool Equals(C other)
                                 {
                                     return true;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C : IDisposable,
                                          IEquatable< // c
                                          C>
                                {
                                    public void Dispose()
                                    {
                                    }

                                    public bool Equals(C other)
                                    {
                                        return true;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line inside the later type of a base list inside a namespace aligns with that type's first token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-013")]
    public void LineInsideLaterBaseTypeInNamespaceAlignsWithTheType()
    {
        const string input = """
                             namespace N
                             {
                                 class C : System.IDisposable,
                                           System.IEquatable< // c
                                 C>
                                 {
                                     public void Dispose()
                                     {
                                     }

                                     public object Clone()
                                     {
                                         return null;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    class C : System.IDisposable,
                                              System.IEquatable< // c
                                              C>
                                    {
                                        public void Dispose()
                                        {
                                        }

                                        public object Clone()
                                        {
                                            return null;
                                        }
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line inside the first type of a base list with two types aligns with that type's first token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-013")]
    public void LineInsideFirstOfTwoBaseTypesAlignsWithTheType()
    {
        const string input = """
                             class D : System.IEquatable< // c
                                 D>, System.ICloneable
                             {
                                 public void Dispose()
                                 {
                                 }

                                 public object Clone()
                                 {
                                     return null;
                                 }
                             }
                             """;
        const string expected = """
                                class D : System.IEquatable< // c
                                          D>, System.ICloneable
                                {
                                    public void Dispose()
                                    {
                                    }

                                    public object Clone()
                                    {
                                        return null;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line inside the only type of an interface base list aligns with that type's first token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-013")]
    public void LineInsideInterfaceBaseTypeAlignsWithTheType()
    {
        const string input = """
                             interface J : System.IEquatable< // c
                                 J>
                             {
                                 void M();
                             }
                             """;
        const string expected = """
                                interface J : System.IEquatable< // c
                                              J>
                                {
                                    void M();
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line inside the only type of a struct base list aligns with that type's first token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-013")]
    public void LineInsideStructBaseTypeAlignsWithTheType()
    {
        const string input = """
                             struct S : System.IEquatable< // c
                                 S>
                             {
                                 public void Dispose()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                struct S : System.IEquatable< // c
                                           S>
                                {
                                    public void Dispose()
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line inside the only type of a record base list aligns with that type's first token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-013")]
    public void LineInsideRecordBaseTypeAlignsWithTheType()
    {
        const string input = """
                             record R : System.IEquatable< // c
                                 R>
                             {
                                 public void Dispose()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                record R : System.IEquatable< // c
                                           R>
                                {
                                    public void Dispose()
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the argument line of a primary-constructor base argument list keeps its alignment after the opening
    /// parenthesis
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-012")]
    public void PrimaryConstructorBaseArgumentStaysAlignedAfterParenthesis()
    {
        const string input = """
                             class Base(int x);

                             class P(int x) : Base( // c
                                                   x);
                             """;

        AssertRuleResult(input);
    }

    #endregion // Tests
}