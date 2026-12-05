using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Indentation;

/// <summary>
/// A line that starts inside a parameter of a wrapped parameter-like list at a token other than the parameter's own
/// first token - because a comment, directive, or disabled text forbids joining it to the previous line - is aligned
/// with that first token instead of the enclosing declaration's block column
/// </summary>
[TestClass]
public class ParameterContinuationLineAlignmentTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that a positional record parameter type stays aligned after an attribute list followed by a line comment
    /// </summary>
    [TestMethod]
    public void RecordParameterTypeAfterAttributeListAndLineCommentStaysAligned()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal sealed record Example([Obsolete] // keep
                                                            int Id);
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a parameter type that was placed at the base indentation is moved under its attribute list
    /// </summary>
    [TestMethod]
    public void RecordParameterTypeAtBaseIndentationIsAlignedWithItsAttributeList()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal sealed record Example([Obsolete] // keep
                             int Id);
                             """;
        const string expected = """
                                using System;

                                namespace Demo;

                                internal sealed record Example([Obsolete] // keep
                                                               int Id);
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a targeted attribute list followed by a line comment keeps the parameter type aligned
    /// </summary>
    [TestMethod]
    public void RecordParameterTypeAfterTargetedAttributeListAndLineCommentStaysAligned()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal sealed record Example([property: Obsolete] // keep
                                                            int Id);
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a later record parameter type stays aligned after an attribute list and a line comment, and that
    /// the parameter following it is unaffected
    /// </summary>
    [TestMethod]
    public void SecondRecordParameterTypeAfterAttributeListAndLineCommentStaysAligned()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal sealed record Example(int Other,
                                                            [Obsolete] // keep
                                                            int Id,
                                                            string Name);
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that an ordinary method parameter type stays aligned after an attribute list and a line comment
    /// </summary>
    [TestMethod]
    public void MethodParameterTypeAfterAttributeListAndLineCommentStaysAligned()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example
                             {
                                 internal void M([Obsolete] // keep
                                                 int value)
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a local function parameter type stays aligned after an attribute list and a line comment
    /// </summary>
    [TestMethod]
    public void LocalFunctionParameterTypeAfterAttributeListAndLineCommentStaysAligned()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     void Local([Obsolete] // keep
                                                int value)
                                     {
                                     }

                                     Local(1);
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a parameter type stays aligned after an attribute list followed by a pragma directive
    /// </summary>
    [TestMethod]
    public void RecordParameterTypeAfterAttributeListAndPragmaStaysAligned()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal sealed record Example([Obsolete]
                             #pragma warning disable CS0618
                                                            int Id);
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a block comment that starts the line of the parameter type gets no blank line above it, and that the
    /// comment and the type are aligned with the attribute list
    /// </summary>
    [TestMethod]
    public void RecordParameterTypeAfterAttributeListAndBlockCommentLineIsAligned()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal sealed record Example([param: Obsolete]
                                                            /* keep */ int Id);
                             """;
        const string expected = """
                                using System;

                                namespace Demo;

                                internal sealed record Example([param: Obsolete]
                                                               /* keep */ int Id);
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a parameter type stays aligned after an attribute list whose following list sits in disabled text
    /// </summary>
    [TestMethod]
    public void RecordParameterTypeAfterDisabledAttributeListStaysAligned()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal sealed record Example([Obsolete]
                             #if DEBUG
                                                            [CLSCompliant(false)]
                             #endif
                                                            int Id);
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a second attribute list inside an active conditional block and the parameter type after it stay
    /// aligned with the parameter's first attribute list
    /// </summary>
    [TestMethod]
    public void SecondAttributeListInActiveConditionalBlockStaysAligned()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal sealed record Example([Obsolete]
                             #if true
                                                            [CLSCompliant(false)]
                             #endif
                                                            int Id);
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a second attribute list after a line comment stays aligned with the first one
    /// </summary>
    [TestMethod]
    public void SecondAttributeListAfterLineCommentStaysAligned()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Diagnostics.CodeAnalysis;

                             namespace Demo;

                             internal class Example
                             {
                                 internal void M([Obsolete] // keep
                                                 [NotNull] string value)
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a parameter modifier after an attribute list and a line comment stays aligned
    /// </summary>
    [TestMethod]
    public void ModifierAfterAttributeListAndLineCommentStaysAligned()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example
                             {
                                 internal void M([Obsolete] // keep
                                                 ref int value)
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a line comment behind a parameter's modifier refuses the input as unsupported, because the gap behind a
    /// modifier is one the line-break phase joins
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void LineCommentBehindAParameterModifierIsUnsupported()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M(ref // keep
                                                 int value)
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(ModifierCommentReason, input, "// keep");
    }

    /// <summary>
    /// Verifies that a parameter name after its type and a line comment stays aligned
    /// </summary>
    [TestMethod]
    public void IdentifierAfterTypeAndLineCommentStaysAligned()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M(int // keep
                                                 value)
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a line comment behind the <c>=</c> of a parameter's default value refuses the input, which is returned
    /// unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-020")]
    public void DefaultValueBehindEqualsAndLineCommentIsUnsupported()
    {
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M(int value = // keep
                                                 1)
                                 {
                                 }
                             }
                             """;

        AssertUnsupportedFor(AssignmentCommentReason, input, "// keep");
    }

    /// <summary>
    /// Verifies that a line comment behind the <c>.</c> of a qualified parameter type refuses the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void LineCommentInsideAQualifiedParameterTypeIsUnsupported()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M(System. // keep
                                                 Int32 value)
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(NameSeparatorCommentReason, input, "// keep");
    }

    /// <summary>
    /// Verifies that the lines of a multi-line attribute argument list keep their alignment and the parameter type
    /// after it is aligned with the attribute list
    /// </summary>
    [TestMethod]
    public void TypeAfterMultiLineAttributeArgumentsStaysAligned()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example
                             {
                                 internal void M([Obsolete("first",
                                                           true)] // keep
                                                 int value)
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the block of a lambda default value keeps its own alignment
    /// </summary>
    [TestMethod]
    public void LambdaBlockInDefaultValueKeepsItsAlignment()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example
                             {
                                 internal void M(Func<int> factory = () =>
                                                                     {
                                                                         return 1;
                                                                     },
                                                 int other = 0)
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the block of a lambda default value follows its parameter when the parameter's type is moved
    /// under the attribute list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-030")]
    public void LambdaBlockInDefaultValueFollowsMovedParameter()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example
                             {
                                 internal void M([Obsolete] // keep
                                 Func<int> factory = () =>
                                 {
                                     return 1;
                                 })
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                namespace Demo;

                                internal class Example
                                {
                                    internal void M([Obsolete] // keep
                                                    Func<int> factory = () =>
                                                                        {
                                                                            return 1;
                                                                        })
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the content and closing marker of a raw-string default value follow their parameter when the
    /// parameter's type is moved under the attribute list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-RAW-005")]
    public void RawStringDefaultValueFollowsMovedParameter()
    {
        // Arrange
        const string input = """"
                             using System;

                             namespace Demo;

                             internal class Example
                             {
                                 internal void M([Obsolete] // keep
                                 string text = """
                                     raw
                                     """)
                                 {
                                 }
                             }
                             """";
        const string expected = """"
                                using System;

                                namespace Demo;

                                internal class Example
                                {
                                    internal void M([Obsolete] // keep
                                                    string text = """
                                                                  raw
                                                                  """)
                                    {
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a parameter of a lambda passed as a wrapped argument stays aligned with its attribute list
    /// </summary>
    [TestMethod]
    public void LambdaParameterInWrappedArgumentStaysAligned()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     Run(0,
                                         (int first,
                                          [Obsolete] // keep
                                          int second) => first);
                                 }

                                 internal void Run(int value, Func<int, int, int> function)
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that an indexer parameter sharing its line with a previous parameter in a wrapped list moves onto its own
    /// line, and that its continuation stays under its own first token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-012")]
    public void IndexerParameterOnSharedLineMovesToItsOwnLineAndKeepsContinuationUnderItsFirstToken()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example
                             {
                                 internal int this[int first, [Obsolete] // keep
                                                              int second] => first;
                             }
                             """;
        const string expected = """
                                using System;

                                namespace Demo;

                                internal class Example
                                {
                                    internal int this[int first,
                                                      [Obsolete] // keep
                                                      int second] => first;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a type parameter name after an attribute list and a line comment stays aligned
    /// </summary>
    [TestMethod]
    public void TypeParameterAfterAttributeListAndLineCommentStaysAligned()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example<[Obsolete] // keep
                                                    T>
                             {
                                 internal T Value { get; set; }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a type parameter sharing its line with a previous type parameter keeps its continuation under its
    /// own first token
    /// </summary>
    [TestMethod]
    public void TypeParameterOnSharedLineKeepsContinuationUnderItsFirstToken()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example<TFirst, [Obsolete] // keep
                                                            TSecond>
                             {
                                 internal TSecond Value { get; set; }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a line comment behind a function-pointer parameter's modifier in a property's type refuses the input as
    /// unsupported, because the gap behind a modifier is one the line-break phase joins
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void LineCommentBehindAFunctionPointerParameterModifierIsUnsupported()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal unsafe class Example
                             {
                                 private delegate*<ref // keep
                                                   int, void> Pointer => null;
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(ModifierCommentReason, input, "// keep");
    }

    /// <summary>
    /// Verifies that a lambda expression body a parameter's author wrapped without any comment is joined onto the
    /// parameter's line
    /// </summary>
    [TestMethod]
    public void WrappedLambdaExpressionBodyInDefaultValueIsJoinedOntoItsParameter()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example
                             {
                                 internal void M(Func<int> factory = () =>
                                 1)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                namespace Demo;

                                internal class Example
                                {
                                    internal void M(Func<int> factory = () => 1)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a leading comma of an indexer parameter list moves to the end of the previous parameter's line, and
    /// that the parameter behind it stays aligned with the first parameter
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-011")]
    public void IndexerLeadingCommaMovesToTheEndOfThePreviousParameterLine()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal int this[int first
                                                   , int second] => first;
                             }
                             """;
        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal int this[int first,
                                                      int second] => first;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the leading comma in front of an indexer parameter moves to the end of the previous parameter's line,
    /// and that the continuation of the parameter behind it is aligned with that parameter's first token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-011")]
    public void ContinuationOfParameterAfterMovedLeadingCommaIsAlignedWithItsFirstToken()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example
                             {
                                 internal int this[int first
                                                   , [Obsolete] // keep
                                                     int second] => first;
                             }
                             """;
        const string expected = """
                                using System;

                                namespace Demo;

                                internal class Example
                                {
                                    internal int this[int first,
                                                      [Obsolete] // keep
                                                      int second] => first;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}