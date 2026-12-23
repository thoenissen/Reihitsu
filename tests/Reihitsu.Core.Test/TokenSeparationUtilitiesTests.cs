using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Core.Test;

/// <summary>
/// Contains unit tests for <see cref="TokenSeparationUtilities"/>
/// </summary>
[TestClass]
public class TokenSeparationUtilitiesTests
{
    #region Tests

    /// <summary>
    /// Verifies that two <c>..</c> tokens need a separating space: written together as <c>....</c>, their dots touch and the
    /// parser composes them across the gap, rejecting the text with CS8635
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    [Requirement("RH3002-008")]
    public void WouldMergeReturnsTrueForTwoRangeOperators()
    {
        Assert.IsTrue(TokenSeparationUtilities.WouldMergeIntoOneToken("..", ".."),
                      "Two '..' written together do not parse back as the same two tokens, so they need a space.");
    }

    /// <summary>
    /// Verifies that a <c>..</c> in front of a real literal written without its integer part needs a separating space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    [Requirement("RH3002-008")]
    public void WouldMergeReturnsTrueForRangeOperatorInFrontOfRealLiteralWithoutIntegerPart()
    {
        Assert.IsTrue(TokenSeparationUtilities.WouldMergeIntoOneToken("..", ".5"),
                      "'..' and '.5' written together do not read back as the same two tokens, so they need a space.");
    }

    /// <summary>
    /// Verifies that a <c>..</c> in front of a token that does not start with a dot needs no separating space
    /// </summary>
    /// <param name="right">The text of the token behind the <c>..</c></param>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    [Requirement("RH3002-008")]
    [DataRow("5", DisplayName = "Integer literal")]
    [DataRow("x", DisplayName = "Identifier")]
    [DataRow("^", DisplayName = "Hat operator")]
    public void WouldMergeReturnsFalseForRangeOperatorInFrontOfTokenWithoutDot(string right)
    {
        Assert.IsFalse(TokenSeparationUtilities.WouldMergeIntoOneToken("..", right),
                       $"'..' and '{right}' written together parse back as the same two tokens.");
    }

    /// <summary>
    /// Verifies that the token overload answers for the two <c>..</c> tokens of a range whose right operand is a range without a
    /// left operand, as the parser builds them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public void WouldMergeReturnsTrueForTheOperatorTokensOfARangeInsideARange()
    {
        // Arrange
        var outerRange = (RangeExpressionSyntax)SyntaxFactory.ParseExpression("1 .. ..2");
        var innerRange = (RangeExpressionSyntax)outerRange.RightOperand;

        // Act
        var result = TokenSeparationUtilities.WouldMergeIntoOneToken(outerRange.OperatorToken, innerRange.OperatorToken);

        // Assert
        Assert.IsTrue(result, "The operator tokens of the outer and the inner range need a space.");
        Assert.IsFalse(outerRange.ContainsDiagnostics, "The fixture should parse without an error.");
    }

    #endregion // Tests
}