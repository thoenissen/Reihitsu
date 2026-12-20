using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the whitespace on both sides of the <c>::</c> of an alias-qualified name: none, whichever alias stands
/// in front of it and wherever the name stands
/// </summary>
[TestClass]
public class AliasQualifierSpacingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a space on either side of <c>::</c>, or on both, is removed in a using alias, an
    /// expression, and a <c>typeof</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-036")]
    public void SpecExampleAliasQualifierIsTight()
    {
        // Arrange
        const string input = """
                             using X = global ::System.IO;

                             class C
                             {
                                 void M()
                                 {
                                     var s = global :: System.String.Empty;
                                     var t = typeof(global:: System.Int32);
                                 }
                             }
                             """;
        const string expected = """
                                using X = global::System.IO;

                                class C
                                {
                                    void M()
                                    {
                                        var s = global::System.String.Empty;
                                        var t = typeof(global::System.Int32);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the alias qualifier behind an extern alias and behind <c>global</c> in the places the specification example does
    /// not show: a using directive, a using static directive, an attribute name, a base type, a type argument, a parameter type,
    /// and a <c>nameof</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-036")]
    public void AliasQualifierInEveryPlaceIsTight()
    {
        // Arrange
        const string input = """
                             extern alias E;

                             using global :: System;
                             using static global ::System.Math;
                             using F = E :: N.T;

                             [global :: System.Obsolete]
                             class C : global:: System.Object
                             {
                                 System.Collections.Generic.List<global :: System.Int32> _l;

                                 void M(E :: N.T t)
                                 {
                                     var n = nameof(global  ::  System);
                                 }
                             }
                             """;
        const string expected = """
                                extern alias E;

                                using global::System;

                                using static global::System.Math;

                                using F = E::N.T;

                                [global::System.Obsolete]
                                class C : global::System.Object
                                {
                                    System.Collections.Generic.List<global::System.Int32> _l;

                                    void M(E::N.T t)
                                    {
                                        var n = nameof(global::System);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}