using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Indentation;

/// <summary>
/// Full-pipeline tests for the block of an anonymous method in an interpolation hole of a multi-line raw string literal whose anchor stands on a hole line that does not move with the literal, in the column that block indentation gives the block's opening brace — the column of the statement around the literal
/// </summary>
[TestClass]
public class HoleAnchorInStatementColumnAlignmentTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies that the block of an anonymous method whose anchor stands on the continuation line of a <c>$@</c> string nested in a hole, a line that does not move, in column 8, the column block indentation gives its opening brace, starts under <c>delegate</c> with its body one level deeper when the literal moves 13 columns to the right
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AnonymousMethodOnVerbatimContinuationLineInStatementColumnInLiteralMovedRightIsAlignedUnderItsAnchor()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                 V {$@"first
                             aaaaa{M(delegate { return 1; })} end"}
                                 """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 V {$@"first
                                aaaaa{M(delegate
                                        {
                                            return 1;
                                        })} end"}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an anonymous method whose anchor stands on the continuation line of a <c>$@</c> string nested in a hole, a line that does not move, in column 8, the column block indentation gives its opening brace, starts under <c>delegate</c> with its body one level deeper in an already aligned literal
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AnonymousMethodOnVerbatimContinuationLineInStatementColumnInAlignedLiteralIsAlignedUnderItsAnchor()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                              V {$@"first
                             aaaaa{M(delegate { return 1; })} end"}
                                              """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 V {$@"first
                                aaaaa{M(delegate
                                        {
                                            return 1;
                                        })} end"}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an anonymous method whose anchor stands on the continuation line of a <c>$@</c> string nested in a hole, a line that does not move, in column 8, the column block indentation gives its opening brace, starts under <c>delegate</c> with its body one level deeper when the literal moves 8 columns to the left
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AnonymousMethodOnVerbatimContinuationLineInStatementColumnInLiteralMovedLeftIsAlignedUnderItsAnchor()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                                      V {$@"first
                             aaaaa{M(delegate { return 1; })} end"}
                                                      """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 V {$@"first
                                aaaaa{M(delegate
                                        {
                                            return 1;
                                        })} end"}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an anonymous method whose anchor stands on the continuation line of an <c>@$</c> string nested in a hole, a line that does not move, in column 8, the column block indentation gives its opening brace, starts under <c>delegate</c> with its body one level deeper when the literal moves 13 columns to the right
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AnonymousMethodOnInterpolatedVerbatimContinuationLineInStatementColumnInLiteralMovedRightIsAlignedUnderItsAnchor()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                 V {@$"first
                             aaaaa{M(delegate { return 1; })} end"}
                                 """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 V {@$"first
                                aaaaa{M(delegate
                                        {
                                            return 1;
                                        })} end"}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an anonymous method whose anchor stands on the continuation line of an <c>@$</c> string nested in a hole, a line that does not move, in column 8, the column block indentation gives its opening brace, starts under <c>delegate</c> with its body one level deeper in an already aligned literal
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AnonymousMethodOnInterpolatedVerbatimContinuationLineInStatementColumnInAlignedLiteralIsAlignedUnderItsAnchor()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                              V {@$"first
                             aaaaa{M(delegate { return 1; })} end"}
                                              """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 V {@$"first
                                aaaaa{M(delegate
                                        {
                                            return 1;
                                        })} end"}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an anonymous method whose anchor stands on the continuation line of an <c>@$</c> string nested in a hole, a line that does not move, in column 8, the column block indentation gives its opening brace, starts under <c>delegate</c> with its body one level deeper when the literal moves 8 columns to the left
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AnonymousMethodOnInterpolatedVerbatimContinuationLineInStatementColumnInLiteralMovedLeftIsAlignedUnderItsAnchor()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                                      V {@$"first
                             aaaaa{M(delegate { return 1; })} end"}
                                                      """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 V {@$"first
                                aaaaa{M(delegate
                                        {
                                            return 1;
                                        })} end"}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an <c>async</c> anonymous method whose anchor stands on the continuation line of a <c>$@</c> string nested in a hole, a line that does not move, in column 8, the column block indentation gives its opening brace, starts under <c>async</c> with its body one level deeper when the literal moves 13 columns to the right
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AsyncAnonymousMethodOnVerbatimContinuationLineInStatementColumnInLiteralMovedRightIsAlignedUnderItsAnchor()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                 V {$@"first
                             aaaaa{M(async delegate { return 1; })} end"}
                                 """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 V {$@"first
                                aaaaa{M(async delegate
                                        {
                                            return 1;
                                        })} end"}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an <c>async</c> anonymous method whose anchor stands on the continuation line of a <c>$@</c> string nested in a hole, a line that does not move, in column 8, the column block indentation gives its opening brace, starts under <c>async</c> with its body one level deeper in an already aligned literal
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AsyncAnonymousMethodOnVerbatimContinuationLineInStatementColumnInAlignedLiteralIsAlignedUnderItsAnchor()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                              V {$@"first
                             aaaaa{M(async delegate { return 1; })} end"}
                                              """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 V {$@"first
                                aaaaa{M(async delegate
                                        {
                                            return 1;
                                        })} end"}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an <c>async</c> anonymous method whose anchor stands on the continuation line of a <c>$@</c> string nested in a hole, a line that does not move, in column 8, the column block indentation gives its opening brace, starts under <c>async</c> with its body one level deeper when the literal moves 8 columns to the left
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AsyncAnonymousMethodOnVerbatimContinuationLineInStatementColumnInLiteralMovedLeftIsAlignedUnderItsAnchor()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                                      V {$@"first
                             aaaaa{M(async delegate { return 1; })} end"}
                                                      """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 V {$@"first
                                aaaaa{M(async delegate
                                        {
                                            return 1;
                                        })} end"}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an <c>async</c> anonymous method whose anchor stands on the continuation line of an <c>@$</c> string nested in a hole, a line that does not move, in column 8, the column block indentation gives its opening brace, starts under <c>async</c> with its body one level deeper when the literal moves 13 columns to the right
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AsyncAnonymousMethodOnInterpolatedVerbatimContinuationLineInStatementColumnInLiteralMovedRightIsAlignedUnderItsAnchor()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                 V {@$"first
                             aaaaa{M(async delegate { return 1; })} end"}
                                 """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 V {@$"first
                                aaaaa{M(async delegate
                                        {
                                            return 1;
                                        })} end"}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an <c>async</c> anonymous method whose anchor stands on the continuation line of an <c>@$</c> string nested in a hole, a line that does not move, in column 8, the column block indentation gives its opening brace, starts under <c>async</c> with its body one level deeper in an already aligned literal
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AsyncAnonymousMethodOnInterpolatedVerbatimContinuationLineInStatementColumnInAlignedLiteralIsAlignedUnderItsAnchor()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                              V {@$"first
                             aaaaa{M(async delegate { return 1; })} end"}
                                              """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 V {@$"first
                                aaaaa{M(async delegate
                                        {
                                            return 1;
                                        })} end"}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an <c>async</c> anonymous method whose anchor stands on the continuation line of an <c>@$</c> string nested in a hole, a line that does not move, in column 8, the column block indentation gives its opening brace, starts under <c>async</c> with its body one level deeper when the literal moves 8 columns to the left
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AsyncAnonymousMethodOnInterpolatedVerbatimContinuationLineInStatementColumnInLiteralMovedLeftIsAlignedUnderItsAnchor()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                                      V {@$"first
                             aaaaa{M(async delegate { return 1; })} end"}
                                                      """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 V {@$"first
                                aaaaa{M(async delegate
                                        {
                                            return 1;
                                        })} end"}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an anonymous method whose anchor stands behind the end of a verbatim string literal over two lines in a hole, a line that does not move, in column 7, next to the column block indentation gives its opening brace, starts under <c>delegate</c> when the literal moves 13 columns to the right
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AnonymousMethodBehindVerbatimStringEndLineOneColumnLeftOfStatementColumnInLiteralMovedRightIsAlignedUnderItsAnchor()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                 K {@"one
                             aaa".N(delegate { return 1; })}
                                 """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 K {@"one
                                aaa".N(delegate
                                       {
                                           return 1;
                                       })}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an anonymous method whose anchor stands behind the end of a verbatim string literal over two lines in a hole, a line that does not move, in column 7, next to the column block indentation gives its opening brace, starts under <c>delegate</c> in an already aligned literal
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AnonymousMethodBehindVerbatimStringEndLineOneColumnLeftOfStatementColumnInAlignedLiteralIsAlignedUnderItsAnchor()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                              K {@"one
                             aaa".N(delegate { return 1; })}
                                              """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 K {@"one
                                aaa".N(delegate
                                       {
                                           return 1;
                                       })}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an anonymous method whose anchor stands behind the end of a verbatim string literal over two lines in a hole, a line that does not move, in column 9, next to the column block indentation gives its opening brace, starts under <c>delegate</c> when the literal moves 13 columns to the right
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AnonymousMethodBehindVerbatimStringEndLineOneColumnRightOfStatementColumnInLiteralMovedRightIsAlignedUnderItsAnchor()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                 K {@"one
                             aaaaa".N(delegate { return 1; })}
                                 """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 K {@"one
                                aaaaa".N(delegate
                                         {
                                             return 1;
                                         })}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an anonymous method whose anchor stands behind the end of a verbatim string literal over two lines in a hole, a line that does not move, in column 9, next to the column block indentation gives its opening brace, starts under <c>delegate</c> in an already aligned literal
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AnonymousMethodBehindVerbatimStringEndLineOneColumnRightOfStatementColumnInAlignedLiteralIsAlignedUnderItsAnchor()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                              K {@"one
                             aaaaa".N(delegate { return 1; })}
                                              """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 K {@"one
                                aaaaa".N(delegate
                                         {
                                             return 1;
                                         })}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an anonymous method whose anchor stands behind the end of a verbatim string literal over two lines in a hole, a line that does not move, in column 12, the column block indentation gives its opening brace when the statement stands one block deeper, starts under <c>delegate</c> when the literal moves 13 columns to the right
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AnonymousMethodBehindVerbatimStringEndLineInColumnOfStatementOneBlockDeeperInLiteralMovedRightIsAlignedUnderItsAnchor()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     if (f != null)
                                     {
                                         var a = $"""
                                     K {@"one
                             aaaaaaaa".N(delegate { return 1; })}
                                     """;
                                     }

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        if (f != null)
                                        {
                                            var a = $"""
                                                     K {@"one
                                aaaaaaaa".N(delegate
                                            {
                                                return 1;
                                            })}
                                                     """;
                                        }

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an anonymous method whose anchor stands behind the end of a verbatim string literal over two lines in a hole, a line that does not move, in column 12, the column block indentation gives its opening brace when the statement stands one block deeper, starts under <c>delegate</c> in an already aligned literal
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AnonymousMethodBehindVerbatimStringEndLineInColumnOfStatementOneBlockDeeperInAlignedLiteralIsAlignedUnderItsAnchor()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     if (f != null)
                                     {
                                         var a = $"""
                                                  K {@"one
                             aaaaaaaa".N(delegate { return 1; })}
                                                  """;
                                     }

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        if (f != null)
                                        {
                                            var a = $"""
                                                     K {@"one
                                aaaaaaaa".N(delegate
                                            {
                                                return 1;
                                            })}
                                                     """;
                                        }

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an anonymous method whose anchor stands behind the end of a verbatim string literal over two lines in a hole, a line that does not move, in column 8, starts under <c>delegate</c> when the literal moves 8 columns to the left, and that a wrapped member-access chain inside the block aligns to its own anchor in the block, stable on a second pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    [Requirement("FMT-INDENT-029")]
    public void AnonymousMethodWithInnerChainBehindVerbatimStringEndLineInStatementColumnInLiteralMovedLeftIsAlignedAndStable()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                                      K {@"one
                             aaaa".N(delegate { return q.A()
                             .B()
                             .C(); })}
                                                      """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 K {@"one
                                aaaa".N(delegate
                                        {
                                            return q.A()
                                                    .B()
                                                    .C();
                                        })}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an anonymous method whose anchor stands behind the end of a verbatim string literal over two lines in a hole, a line that does not move, in column 8, starts under <c>delegate</c> when the literal moves 8 columns to the left, and that a wrapped argument list inside the block aligns to its own anchor in the block, stable on a second pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    [Requirement("FMT-INDENT-012")]
    public void AnonymousMethodWithInnerWrappedArgumentsBehindVerbatimStringEndLineInStatementColumnInLiteralMovedLeftIsAlignedAndStable()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                                      K {@"one
                             aaaa".N(delegate { return N(1,
                             2); })}
                                                      """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 K {@"one
                                aaaa".N(delegate
                                        {
                                            return N(1,
                                                     2);
                                        })}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an anonymous method whose anchor stands behind the end of a verbatim string literal over two lines in a hole, a line that does not move, in column 8, starts under <c>delegate</c> when the literal moves 8 columns to the left, and that a nested multi-line raw string literal inside the block aligns to its own anchor in the block, stable on a second pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    [Requirement("FMT-RAW-001")]
    public void AnonymousMethodWithInnerNestedRawLiteralBehindVerbatimStringEndLineInStatementColumnInLiteralMovedLeftIsAlignedAndStable()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                                      K {@"one
                             aaaa".N(delegate { return """
                             x
                             """.Length; })}
                                                      """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 K {@"one
                                aaaa".N(delegate
                                        {
                                            return """
                                                   x
                                                   """.Length;
                                        })}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an anonymous method whose anchor stands behind the end of a verbatim string literal over two lines in a hole, a line that does not move, in column 8, starts under <c>delegate</c> when the literal moves 8 columns to the left, and that a nested block lambda inside the block aligns to its own anchor in the block, stable on a second pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    [Requirement("FMT-INDENT-028")]
    public void AnonymousMethodWithInnerNestedBlockLambdaBehindVerbatimStringEndLineInStatementColumnInLiteralMovedLeftIsAlignedAndStable()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                                      K {@"one
                             aaaa".N(delegate { return N(() => { return 1; }); })}
                                                      """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 K {@"one
                                aaaa".N(delegate
                                        {
                                            return N(() =>
                                                     {
                                                         return 1;
                                                     });
                                        })}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an anonymous method whose anchor stands behind the end of a verbatim string literal over two lines in a hole, a line that does not move, in column 8, the column block indentation gives its opening brace, starts under <c>delegate</c> with its body one level deeper in an already aligned literal, and that a member-access chain around the block whose anchor link <c>.A</c> stands on the block's closing line, written in column 6, aligns its next link under <c>.A</c> as measured after the block is placed, stable on a second pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-029")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AnonymousMethodClosingLineInInputColumn6WithOuterChainBehindVerbatimStringEndLineInStatementColumnInAlignedLiteralAlignsTheChainUnderItsAnchorLink()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                              K {M[@"one
                             aaaaa"](delegate { return 1;
                                   }).A()
                             .B()}
                                              """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 K {M[@"one
                                aaaaa"](delegate
                                        {
                                            return 1;
                                        }).A()
                                          .B()}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an anonymous method whose anchor stands behind the end of a verbatim string literal over two lines in a hole, a line that does not move, in column 8, the column block indentation gives its opening brace, starts under <c>delegate</c> with its body one level deeper in an already aligned literal, and that a member-access chain around the block whose anchor link <c>.A</c> stands on the block's closing line, written in column 8, aligns its next link under <c>.A</c> as measured after the block is placed, stable on a second pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-029")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AnonymousMethodClosingLineInInputColumn8WithOuterChainBehindVerbatimStringEndLineInStatementColumnInAlignedLiteralAlignsTheChainUnderItsAnchorLink()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                              K {M[@"one
                             aaaaa"](delegate { return 1;
                                     }).A()
                             .B()}
                                              """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 K {M[@"one
                                aaaaa"](delegate
                                        {
                                            return 1;
                                        }).A()
                                          .B()}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an anonymous method whose anchor stands behind the end of a verbatim string literal over two lines in a hole, a line that does not move, in column 8, the column block indentation gives its opening brace, starts under <c>delegate</c> with its body one level deeper when the literal moves 8 columns to the left, and that a member-access chain around the block whose anchor link <c>.A</c> stands on the block's closing line, written in column 14, aligns its next link under <c>.A</c> as measured after the block is placed, stable on a second pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-029")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AnonymousMethodClosingLineInInputColumn14WithOuterChainBehindVerbatimStringEndLineInStatementColumnInLiteralMovedLeftAlignsTheChainUnderItsAnchorLink()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                                      K {M[@"one
                             aaaaa"](delegate { return 1;
                                           }).A()
                             .B()}
                                                      """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 K {M[@"one
                                aaaaa"](delegate
                                        {
                                            return 1;
                                        }).A()
                                          .B()}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the block of an anonymous method whose anchor stands behind the end of a verbatim string literal over two lines in a hole, a line that does not move, in column 8, the column block indentation gives its opening brace, starts under <c>delegate</c> with its body one level deeper when the literal moves 8 columns to the left, and that a member-access chain around the block whose anchor link <c>.A</c> stands on the block's closing line, written in column 16, aligns its next link under <c>.A</c> as measured after the block is placed, stable on a second pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    [Requirement("FMT-INDENT-029")]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-007")]
    public void AnonymousMethodClosingLineInInputColumn16WithOuterChainBehindVerbatimStringEndLineInStatementColumnInLiteralMovedLeftAlignsTheChainUnderItsAnchorLink()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(System.Func<int> f)
                                 {
                                     var a = $"""
                                                      K {M[@"one
                             aaaaa"](delegate { return 1;
                                             }).A()
                             .B()}
                                                      """;

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(System.Func<int> f)
                                    {
                                        var a = $"""
                                                 K {M[@"one
                                aaaaa"](delegate
                                        {
                                            return 1;
                                        }).A()
                                          .B()}
                                                 """;

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}