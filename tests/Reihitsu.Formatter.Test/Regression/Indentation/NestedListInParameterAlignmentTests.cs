using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Indentation;

/// <summary>
/// A wrapped line inside a list nested in a declaration's type or attribute syntax - a tuple type, an attribute list, an
/// unmanaged calling convention list, or a named attribute argument - is aligned within that nested list instead of falling
/// back to an outer column
/// </summary>
[TestClass]
public class NestedListInParameterAlignmentTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that the value of a wrapped named attribute argument of a parameter is pulled up onto the argument name's line
    /// </summary>
    [TestMethod]
    public void WrappedNamedAttributeArgumentValueInParameterIsJoined()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example
                             {
                                 internal void M(int pair,
                                                 [Obsolete(message:
                                                               "x")] int value)
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                using System;

                                namespace Demo;

                                internal class Example
                                {
                                    internal void M(int pair,
                                                    [Obsolete(message: "x")] int value)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a tuple type used as a type argument, which a comment keeps wrapped, aligns its elements with its own first
    /// element
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-012")]
    public void WrappedTupleTypeInTypeArgumentIsAlignedWithItsOwnFirstElement()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     var pairs = new System.Collections.Generic.List<(int First, // keep
                                     int Second,
                                             int Third)>();
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        var pairs = new System.Collections.Generic.List<(int First, // keep
                                                                                         int Second,
                                                                                         int Third)>();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that each level of nested tuple types that a comment keeps wrapped aligns with its own first element
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-012")]
    public void NestedWrappedTupleTypesAreAlignedPerLevel()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal void M()
                                 {
                                     var pair = default(((int A, // keep
                                     int B) First,
                                     int Second));
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal void M()
                                    {
                                        var pair = default(((int A, // keep
                                                             int B) First,
                                                            int Second));
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a tuple type on one line is left unchanged
    /// </summary>
    [TestMethod]
    public void SingleLineTupleTypeIsUnchanged()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 private (int First, int Second) _pair;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the second attribute of a wrapped parameter attribute list is aligned with the first attribute
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-015")]
    public void WrappedAttributeListOfParameterIsAlignedWithTheFirstAttribute()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example
                             {
                                 internal void M([Obsolete,
                                                 CLSCompliant(false)] int value)
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                using System;

                                namespace Demo;

                                internal class Example
                                {
                                    internal void M([Obsolete,
                                                     CLSCompliant(false)] int value)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the second attribute of a wrapped attribute list with a target specifier is aligned with the first attribute
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-015")]
    public void WrappedTargetedAttributeListIsAlignedWithTheFirstAttribute()
    {
        // Arrange
        const string input = """
                             using System;

                             namespace Demo;

                             internal class Example
                             {
                                 [return: Obsolete, // keep
                                 CLSCompliant(false)]
                                 internal int M()
                                 {
                                     return 0;
                                 }
                             }
                             """;

        const string expected = """
                                using System;

                                namespace Demo;

                                internal class Example
                                {
                                    [return: Obsolete, // keep
                                             CLSCompliant(false)]
                                    internal int M()
                                    {
                                        return 0;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the second calling convention of a wrapped unmanaged calling convention list in the type of a cast is
    /// aligned with the first one
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-012")]
    public void WrappedUnmanagedCallingConventionListIsAlignedWithTheFirstConvention()
    {
        // Arrange
        const string input = """
                             namespace Demo;

                             internal class Example
                             {
                                 internal unsafe void M(void* p)
                                 {
                                     var callback = (delegate* unmanaged[Cdecl, // keep
                                     SuppressGCTransition]<void>)p;
                                 }
                             }
                             """;

        const string expected = """
                                namespace Demo;

                                internal class Example
                                {
                                    internal unsafe void M(void* p)
                                    {
                                        var callback = (delegate* unmanaged[Cdecl, // keep
                                                                            SuppressGCTransition]<void>)p;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}