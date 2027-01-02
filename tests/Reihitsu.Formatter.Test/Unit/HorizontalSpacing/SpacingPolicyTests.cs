using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Pipeline.HorizontalSpacing.Utilities;
using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.HorizontalSpacing;

/// <summary>
/// Tests for <see cref="SpacingPolicy"/>, the policy half of the horizontal spacing phase. These
/// pin the spacing decisions and the rule precedence independently of the trivia mechanics
/// </summary>
[TestClass]
public class SpacingPolicyTests
{
    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that the closing bracket of an attribute list is followed by a single space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-003")]
    public void AttributeListCloseBracketRequiresSingleSpace()
    {
        AssertDesiredSpaces("[System.Obsolete]void M(){}", SyntaxKind.CloseBracketToken, 1);
    }

    /// <summary>
    /// Verifies that an opening parenthesis is followed by no space
    /// </summary>
    [TestMethod]
    public void OpenParenthesisRequiresNoSpace()
    {
        AssertDesiredSpaces("class C{void M(){M( 1);}}", SyntaxKind.OpenParenToken, 0, secondOccurrence: true);
    }

    /// <summary>
    /// Verifies that a comma in an argument list is followed by a single space
    /// </summary>
    [TestMethod]
    public void CommaRequiresSingleSpace()
    {
        AssertDesiredSpaces("class C{void M(int a,int b){}}", SyntaxKind.CommaToken, 1);
    }

    /// <summary>
    /// Verifies that commas in a rank-only array specifier stay compact
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-008")]
    public void RankOnlyArrayCommaRequiresNoSpace()
    {
        AssertDesiredSpaces("class C{int[,] _t;}", SyntaxKind.CommaToken, 0);
    }

    /// <summary>
    /// Verifies that a binary operator is surrounded by single spaces
    /// </summary>
    [TestMethod]
    public void BinaryOperatorRequiresSingleSpace()
    {
        AssertDesiredSpaces("class C{void M(){var x=1+2;}}", SyntaxKind.PlusToken, 1);
    }

    /// <summary>
    /// Verifies that a semicolon in a for-loop header is followed by a single space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-011")]
    public void ForLoopSemicolonRequiresSingleSpace()
    {
        AssertDesiredSpaces("class C{void M(){for(var i=0;i<1;i++){}}}", SyntaxKind.SemicolonToken, 1);
    }

    /// <summary>
    /// Verifies that a spaced keyword such as <c>if</c> is followed by a single space
    /// </summary>
    [TestMethod]
    public void SpacedKeywordRequiresSingleSpace()
    {
        AssertDesiredSpaces("class C{void M(){if(true){}}}", SyntaxKind.IfKeyword, 1);
    }

    /// <summary>
    /// Verifies that the <c>return</c> keyword sits directly before its semicolon
    /// </summary>
    [TestMethod]
    public void ReturnBeforeSemicolonRequiresNoSpace()
    {
        AssertDesiredSpaces("class C{void M(){return;}}", SyntaxKind.ReturnKeyword, 0);
    }

    /// <summary>
    /// Verifies that the declared-name rule decides the gap between a variable declaration's type and its name, so the policy
    /// returns one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-021")]
    public void DeclaredNameRuleAppliesBetweenTypeAndIdentifier()
    {
        var tree = CSharpSyntaxTree.ParseText("class C{void M(){Foo bar=null;}}", cancellationToken: TestContext.CancellationToken);
        var left = tree.GetRoot(TestContext.CancellationToken)
                       .DescendantTokens()
                       .First(token => token.IsKind(SyntaxKind.IdentifierToken) && token.Text == "Foo");
        var right = left.GetNextToken();

        var result = SpacingPolicy.GetDesiredSpacesAfter(left, right);

        Assert.AreEqual(1, result);
    }

    /// <summary>
    /// Verifies that no rule applies between a cast's closing parenthesis and its operand, so the policy returns
    /// <see langword="null"/> and only the collapse-multiple-spaces fallback applies
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-002")]
    public void NoRuleAppliesBetweenCastAndOperand()
    {
        var tree = CSharpSyntaxTree.ParseText("class C{void M(object o){var s=(string)o;}}", cancellationToken: TestContext.CancellationToken);
        var left = tree.GetRoot(TestContext.CancellationToken)
                       .DescendantNodes()
                       .OfType<CastExpressionSyntax>()
                       .Single()
                       .CloseParenToken;
        var right = left.GetNextToken();

        var result = SpacingPolicy.GetDesiredSpacesAfter(left, right);

        Assert.IsFalse(result.HasValue);
    }

    /// <summary>
    /// Verifies that the no-space rule wins over the keyword rule: a <c>new[]</c> implicit array
    /// keeps the bracket adjacent even though <c>new</c> is a spaced keyword
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-002")]
    [Requirement("FMT-SPACE-012")]
    public void NoSpaceRuleTakesPrecedenceOverKeywordForImplicitArray()
    {
        AssertDesiredSpaces("class C{void M(){var a=new[]{1};}}", SyntaxKind.NewKeyword, 0);
    }

    /// <summary>
    /// Verifies that the label-colon rule decides the gap between a labeled statement's colon and the <c>;</c> of the empty
    /// statement it labels before the no-space rule does, so the policy returns one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    [Requirement("FMT-SPACE-002")]
    public void LabeledStatementColonInFrontOfEmptyStatementRequiresSingleSpace()
    {
        AssertDesiredSpaces("class C{void M(){goto L;L:;}}", SyntaxKind.ColonToken, 1);
    }

    /// <summary>
    /// Verifies that the label-colon rule decides the gap between a <c>case</c> label's colon and the <c>;</c> of the empty
    /// statement behind it before the no-space rule does, so the policy returns one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    [Requirement("FMT-SPACE-002")]
    public void CaseLabelColonInFrontOfEmptyStatementRequiresSingleSpace()
    {
        AssertDesiredSpaces("class C{void M(int x){switch(x){case 1:;break;}}}", SyntaxKind.ColonToken, 1);
    }

    /// <summary>
    /// Verifies that the label-colon rule decides the gap between the colon of a pattern <c>case</c> label with <c>when</c>
    /// and the <c>;</c> of the empty statement behind it before the no-space rule does, so the policy returns one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    [Requirement("FMT-SPACE-002")]
    public void PatternCaseLabelColonInFrontOfEmptyStatementRequiresSingleSpace()
    {
        AssertDesiredSpaces("class C{void M(int x){switch(x){case int n when n>9:;break;}}}", SyntaxKind.ColonToken, 1);
    }

    /// <summary>
    /// Verifies that the label-colon rule decides the gap between a <c>default</c> label's colon and the <c>;</c> of the empty
    /// statement behind it before the no-space rule does, so the policy returns one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    [Requirement("FMT-SPACE-002")]
    public void DefaultLabelColonInFrontOfEmptyStatementRequiresSingleSpace()
    {
        AssertDesiredSpaces("class C{void M(int x){switch(x){default:;break;}}}", SyntaxKind.ColonToken, 1);
    }

    /// <summary>
    /// Verifies that the label-colon rule decides the gap between a labeled statement's colon and the first token of a
    /// non-empty statement behind it, so the policy returns one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    public void LabeledStatementColonInFrontOfExpressionStatementRequiresSingleSpace()
    {
        AssertDesiredSpaces("class C{void M(){goto J;J:M();}}", SyntaxKind.ColonToken, 1);
    }

    /// <summary>
    /// Verifies that the label-colon rule decides the gap between the colon of an outer label and the first token of the
    /// labeled statement it labels, so the policy returns one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-042")]
    public void LabeledStatementColonInFrontOfLabeledStatementRequiresSingleSpace()
    {
        AssertDesiredSpaces("class C{void M(){goto D;D:C:;}}", SyntaxKind.ColonToken, 1);
    }

    /// <summary>
    /// Verifies that the <c>;</c> of an empty statement that stands behind no label's colon is still decided by the no-space
    /// rule, so the policy returns no space behind the closing parenthesis of a <c>while</c> condition
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-004")]
    [Requirement("FMT-SPACE-002")]
    public void EmptyStatementBehindNoLabelColonRequiresNoSpace()
    {
        AssertDesiredSpaces("class C{void M(bool b){while(b);}}", SyntaxKind.CloseParenToken, 0, secondOccurrence: true);
    }

    /// <summary>
    /// Verifies that the <c>;</c> of an empty statement behind the <c>;</c> of another statement is still decided by the
    /// no-space rule, so the policy returns no space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-004")]
    [Requirement("FMT-SPACE-002")]
    public void EmptyStatementBehindAnotherStatementRequiresNoSpace()
    {
        AssertDesiredSpaces("class C{void M(){M();;}}", SyntaxKind.SemicolonToken, 0);
    }

    /// <summary>
    /// Asserts that the spacing policy returns the expected desired space count after the first
    /// (or second) token of the given kind
    /// </summary>
    /// <param name="code">The C# code to parse</param>
    /// <param name="leftKind">The kind of the left token of the pair</param>
    /// <param name="expected">The expected desired space count</param>
    /// <param name="secondOccurrence">Whether to use the second occurrence of the token kind</param>
    private void AssertDesiredSpaces(string code, SyntaxKind leftKind, int expected, bool secondOccurrence = false)
    {
        var (left, right) = FindPair(code, leftKind, secondOccurrence);

        var result = SpacingPolicy.GetDesiredSpacesAfter(left, right);

        Assert.AreEqual(expected, result);
    }

    /// <summary>
    /// Finds the first (or second) token of the given kind in the parsed code and returns it paired
    /// with the token that immediately follows it
    /// </summary>
    /// <param name="code">The C# code to parse</param>
    /// <param name="leftKind">The kind of the left token of the pair</param>
    /// <param name="secondOccurrence">Whether to use the second occurrence of the token kind</param>
    /// <returns>The matching token and the token that follows it</returns>
    private (SyntaxToken Left, SyntaxToken Right) FindPair(string code, SyntaxKind leftKind, bool secondOccurrence = false)
    {
        var tree = CSharpSyntaxTree.ParseText(code, cancellationToken: TestContext.CancellationToken);
        var matches = tree.GetRoot(TestContext.CancellationToken)
                          .DescendantTokens()
                          .Where(token => token.IsKind(leftKind))
                          .ToList();

        var left = secondOccurrence ? matches[1] : matches[0];

        return (left, left.GetNextToken());
    }

    #endregion // Methods
}