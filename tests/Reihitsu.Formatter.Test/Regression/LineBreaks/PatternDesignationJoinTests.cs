using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the gap between a recursive or list pattern and its designation: the line breaks and the blank lines of
/// the gap are removed wherever the pattern stands, the pattern keeps its layout, and a <c>case</c> label's <c>when</c> guard is
/// judged on the joined line, each under LF and CRLF line endings and on a second pass
/// </summary>
[TestClass]
public class PatternDesignationJoinTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The source of the nesting test
    /// </summary>
    private const string EnclosingPatternsInput = """
                                                  class C
                                                  {
                                                      record R(int X, int Y)
                                                      {
                                                          public object P => null;
                                                      }

                                                      void M(object o, int[] a, R n, (int, int) p2)
                                                      {
                                                          if (o is { }
                                                              _)
                                                          {
                                                          }

                                                          if (n is { P: { }
                                                              x })
                                                          {
                                                          }

                                                          if (a is [{ }
                                                              y, ..])
                                                          {
                                                          }

                                                          if (o is ({ }
                                                              z))
                                                          {
                                                          }

                                                          if (o is { }
                                                              w and not null)
                                                          {
                                                          }

                                                          if (p2 is (1, 2)
                                                              t)
                                                          {
                                                          }

                                                          if (o is R(1, 2) { X: 1 }
                                                              u)
                                                          {
                                                          }

                                                          if (a is [1, .. []
                                                              v])
                                                          {
                                                          }

                                                          switch (o)
                                                          {
                                                              case { }
                                                                  c when c != null:
                                                                  break;
                                                          }

                                                          var k = o switch
                                                                  {
                                                                      { }
                                                                          s when s != null => 1,
                                                                      _ => 0,
                                                                  };
                                                      }
                                                  }
                                                  """;

    /// <summary>
    /// The expected result of the nesting test
    /// </summary>
    private const string EnclosingPatternsExpected = """
                                                     class C
                                                     {
                                                         record R(int X, int Y)
                                                         {
                                                             public object P => null;
                                                         }

                                                         void M(object o, int[] a, R n, (int, int) p2)
                                                         {
                                                             if (o is { } _)
                                                             {
                                                             }

                                                             if (n is
                                                                   {
                                                                       P: { } x
                                                                   })
                                                             {
                                                             }

                                                             if (a is [
                                                                          { } y,
                                                                          ..
                                                                      ])
                                                             {
                                                             }

                                                             if (o is
                                                                   (
                                                                       { } z
                                                                   ))
                                                             {
                                                             }

                                                             if (o is { } w and not null)
                                                             {
                                                             }

                                                             if (p2 is (1, 2) t)
                                                             {
                                                             }

                                                             if (o is R(1, 2) { X: 1 } u)
                                                             {
                                                             }

                                                             if (a is [
                                                                          1,
                                                                          .. [] v
                                                                      ])
                                                             {
                                                             }

                                                             switch (o)
                                                             {
                                                                 case { } c when c != null:
                                                                     break;
                                                             }

                                                             var k = o switch
                                                                     {
                                                                         { } s when s != null => 1,
                                                                         _ => 0,
                                                                     };
                                                         }
                                                     }
                                                     """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: the designation joins a property pattern, a list pattern, a positional pattern with a
    /// type, a multi-line property pattern, which keeps its layout, a pattern in a <c>case</c> label, and a pattern in a switch arm
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-067")]
    public void SpecExampleDesignationJoinsTheRecursiveOrListPatternInFrontOfIt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 record R(int X);

                                 void M(object o, R n, int[] a)
                                 {
                                     if (o is { }
                                         r)
                                     {
                                     }

                                     if (a is []
                                         l)
                                     {
                                     }

                                     if (o is R(1)
                                         p)
                                     {
                                     }

                                     if (n is
                                         {
                                             X: 1,
                                         }
                                         q)
                                     {
                                     }

                                     switch (o)
                                     {
                                         case { }
                                             c:
                                             break;
                                     }

                                     var x = o switch
                                             {
                                                 { }
                                                     s => 1,
                                                 _ => 0,
                                             };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    record R(int X);

                                    void M(object o, R n, int[] a)
                                    {
                                        if (o is { } r)
                                        {
                                        }

                                        if (a is [] l)
                                        {
                                        }

                                        if (o is R(1) p)
                                        {
                                        }

                                        if (n is
                                              {
                                                  X: 1,
                                              } q)
                                        {
                                        }

                                        switch (o)
                                        {
                                            case { } c:
                                                break;
                                        }

                                        var x = o switch
                                                {
                                                    { } s => 1,
                                                    _ => 0,
                                                };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a pattern written on one line stays on one line, with or without a type, so a list
    /// pattern is not laid out element by element, and the gap is joined inside an argument as well
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-067")]
    public void SpecExampleOneLinePatternStaysOnOneLineAndTheGapJoinsInsideAnArgument()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 record R(int X, int Y);

                                 void M(int[] a, object o)
                                 {
                                     if (a is [1, 2]
                                         l)
                                     {
                                     }

                                     if (o is R { X: 1, Y: 2 }
                                         q)
                                     {
                                     }

                                     N(o is { }
                                         r);
                                 }

                                 void N(bool b)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    record R(int X, int Y);

                                    void M(int[] a, object o)
                                    {
                                        if (a is [1, 2] l)
                                        {
                                        }

                                        if (o is R { X: 1, Y: 2 } q)
                                        {
                                        }

                                        N(o is { } r);
                                    }

                                    void N(bool b)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a <c>case</c> label's <c>when</c> guard stays on the label's line behind a joined
    /// designation, and starts its own line behind a pattern laid out over several lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-067")]
    [Requirement("FMT-BREAK-028")]
    public void SpecExampleWhenGuardStaysOnTheLabelsLineBehindAJoinedDesignation()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 record R(object P);

                                 void M(R o)
                                 {
                                     switch (o)
                                     {
                                         case { }
                                             c when c.P != null:
                                             break;

                                         case { P: { }
                                             x } when x != null:
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    record R(object P);

                                    void M(R o)
                                    {
                                        switch (o)
                                        {
                                            case { } c when c.P != null:
                                                break;

                                            case {
                                                     P: { } x
                                                 }
                                                when x != null:
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of FMT-BREAK-028: a designation joined onto its type keeps the <c>when</c> guard on the
    /// label's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-028")]
    public void SpecExampleWhenGuardStaysOnTheLabelsLineBehindADesignationJoinedOntoItsType()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object o)
                                 {
                                     switch (o)
                                     {
                                         case int
                                             i when i > 0:
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(object o)
                                    {
                                        switch (o)
                                        {
                                            case int i when i > 0:
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the parents and the nesting of the pattern: a discard designation, a designation inside a property subpattern, a
    /// list element, and a parenthesized pattern, each of which keeps the enclosing pattern's layout, a designation in front of a
    /// combinator, behind a tuple's positional pattern, behind a positional pattern with a property clause, behind a slice's list
    /// pattern, and in front of the <c>when</c> of a <c>case</c> label and of a switch arm
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-067")]
    [Requirement("FMT-BREAK-063")]
    public void DesignationJoinsInEveryParentAndEnclosingPatternsKeepTheirLayout()
    {
        // Arrange
        const string input = EnclosingPatternsInput;
        const string expected = EnclosingPatternsExpected;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the blank lines in the gap in front of a designation go with the join
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-067")]
    public void BlankLinesInFrontOfTheDesignationGoWithTheJoin()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object o)
                                 {
                                     if (o is { }

                                         r)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(object o)
                                    {
                                        if (o is { } r)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the pattern condition: a declaration pattern whose array type ends in <c>]</c> is no list
    /// pattern, and its designation joins the type as every declaration pattern's does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-056")]
    public void DesignationBehindAnArrayTypeOfADeclarationPatternJoinsTheType()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object o)
                                 {
                                     if (o is int[]
                                         x)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(object o)
                                    {
                                        if (o is int[] x)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}