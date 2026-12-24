using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Core.Test;

/// <summary>
/// Contains unit tests for <see cref="SyntaxNodeUtilities"/>
/// </summary>
[TestClass]
public class SyntaxNodeUtilitiesTests
{
    #region Tests

    /// <summary>
    /// Verifies that a node without comments or directives is not reported
    /// </summary>
    [TestMethod]
    public void ContainsCommentOrDirectiveReturnsFalseForCleanNode()
    {
        Assert.IsFalse(SyntaxNodeUtilities.ContainsCommentOrDirective(GetArgumentList("""Method("first", "second");""")));
    }

    /// <summary>
    /// Verifies that a single-line comment is reported
    /// </summary>
    [TestMethod]
    public void ContainsCommentOrDirectiveReturnsTrueForSingleLineComment()
    {
        Assert.IsTrue(SyntaxNodeUtilities.ContainsCommentOrDirective(GetArgumentList("""
                                                                                     Method("first", // note
                                                                                            "second");
                                                                                     """)));
    }

    /// <summary>
    /// Verifies that a multi-line comment is reported
    /// </summary>
    [TestMethod]
    public void ContainsCommentOrDirectiveReturnsTrueForMultiLineComment()
    {
        Assert.IsTrue(SyntaxNodeUtilities.ContainsCommentOrDirective(GetArgumentList("""
                                                                                     Method("first", /* note */
                                                                                            "second");
                                                                                     """)));
    }

    /// <summary>
    /// Verifies that a documentation comment is reported, so a guard protecting a reshape never lets it run
    /// over one and never offers a fix the formatter then declines
    /// </summary>
    [TestMethod]
    public void ContainsCommentOrDirectiveReturnsTrueForDocumentationComment()
    {
        Assert.IsTrue(SyntaxNodeUtilities.ContainsCommentOrDirective(GetArgumentList("""
                                                                                     Method(
                                                                                         /// note
                                                                                         "first",
                                                                                         "second");
                                                                                     """)));
    }

    /// <summary>
    /// Verifies that a preprocessor directive is reported
    /// </summary>
    [TestMethod]
    public void ContainsCommentOrDirectiveReturnsTrueForDirective()
    {
        Assert.IsTrue(SyntaxNodeUtilities.ContainsCommentOrDirective(GetArgumentList("""
                                                                                     Method("first",
                                                                                     #if FEATURE
                                                                                     #endif
                                                                                            "second");
                                                                                     """)));
    }

    /// <summary>
    /// Verifies that a node written on one line is single line
    /// </summary>
    [TestMethod]
    public void IsSingleLineReturnsTrueForSingleLineNode()
    {
        Assert.IsTrue(SyntaxNodeUtilities.IsSingleLine(GetArgumentList("""Method("first", "second");""")));
    }

    /// <summary>
    /// Verifies that a node spanning several lines is not single line
    /// </summary>
    [TestMethod]
    public void IsSingleLineReturnsFalseForMultiLineNode()
    {
        Assert.IsFalse(SyntaxNodeUtilities.IsSingleLine(GetArgumentList("""
                                                                        Method("first",
                                                                               "second");
                                                                        """)));
    }

    /// <summary>
    /// Verifies that a missing node is not single line instead of throwing
    /// </summary>
    [TestMethod]
    public void IsSingleLineReturnsFalseForMissingNode()
    {
        Assert.IsFalse(SyntaxNodeUtilities.IsSingleLine(null));
    }

    /// <summary>
    /// Verifies that a span contained in one line is reported as single line
    /// </summary>
    [TestMethod]
    public void IsSingleLineSpanReturnsTrueForSpanOnOneLine()
    {
        var argumentList = GetArgumentList("""Method("first", "second");""");

        Assert.IsTrue(SyntaxNodeUtilities.IsSingleLineSpan(argumentList.SyntaxTree, argumentList.Span));
    }

    /// <summary>
    /// Verifies that a span crossing a line break is not reported as single line
    /// </summary>
    [TestMethod]
    public void IsSingleLineSpanReturnsFalseForSpanCrossingLines()
    {
        var argumentList = GetArgumentList("""
                                           Method("first",
                                                  "second");
                                           """);

        Assert.IsFalse(SyntaxNodeUtilities.IsSingleLineSpan(argumentList.SyntaxTree,
                                                            TextSpan.FromBounds(argumentList.SpanStart, argumentList.Span.End)));
    }

    /// <summary>
    /// Verifies that a sequence of single-line nodes is accepted
    /// </summary>
    [TestMethod]
    public void AreAllSingleLineReturnsTrueWhenEveryNodeIsSingleLine()
    {
        var argumentList = GetArgumentList("""
                                           Method("first",
                                                  "second");
                                           """);

        Assert.IsTrue(SyntaxNodeUtilities.AreAllSingleLine(argumentList.Arguments));
    }

    /// <summary>
    /// Verifies that a sequence containing a multi-line node is rejected
    /// </summary>
    [TestMethod]
    public void AreAllSingleLineReturnsFalseWhenANodeSpansSeveralLines()
    {
        var argumentList = GetArgumentList("""
                                           Method("first",
                                                  Inner("second",
                                                        "third"));
                                           """);

        Assert.IsFalse(SyntaxNodeUtilities.AreAllSingleLine(argumentList.Arguments));
    }

    /// <summary>
    /// Verifies that an empty sequence is accepted
    /// </summary>
    [TestMethod]
    public void AreAllSingleLineReturnsTrueForEmptySequence()
    {
        Assert.IsTrue(SyntaxNodeUtilities.AreAllSingleLine(GetArgumentList("Method();").Arguments));
    }

    /// <summary>
    /// Verifies that an argument list is partly wrapped when it is multi-line by its arguments and two arguments start on the same line: arguments that start on two lines, or an argument that spans lines next to another one, also when every argument stands below the opening parenthesis, under LF and CRLF line endings
    /// </summary>
    /// <param name="statement">Statement whose outermost invocation holds the argument list, written with LF line endings</param>
    [TestMethod]
    [Requirement("RH5102-001")]
    [DataRow("Method(1, 2,\n       3);")]
    [DataRow("Method(\n    1, 2,\n    3);")]
    [DataRow("Method(1,\n       2, 3);")]
    [DataRow("Method(1, () =>\n{\n});")]
    [DataRow("Method(\n    1, () =>\n    {\n    });")]
    [DataRow("Method(\n    1, @\"a\nb\");")]
    [DataRow("Method(\n    1, Inner(2,\n             3));")]
    [DataRow("Method(\n    1, 2 /* a\n    b */ + 3);")]
    public void IsPartlyWrappedReturnsTrueForArgumentsSharingALineInAMultiLineList(string statement)
    {
        Assert.IsTrue(SyntaxNodeUtilities.IsPartlyWrapped(GetArgumentList(statement).Arguments));
        Assert.IsTrue(SyntaxNodeUtilities.IsPartlyWrapped(GetArgumentList(statement.Replace("\n", "\r\n")).Arguments));
    }

    /// <summary>
    /// Verifies that an argument list whose arguments all start on one line, none of them spanning lines, is not partly wrapped, wherever its parentheses stand and whatever comment or directive keeps the first argument off the line of the opening parenthesis, and that a multi-line argument list in which every argument starts its own line is not partly wrapped either, however many lines an argument spans, under LF and CRLF line endings
    /// </summary>
    /// <param name="statement">Statement whose outermost invocation holds the argument list, written with LF line endings</param>
    [TestMethod]
    [Requirement("RH5102-001")]
    [DataRow("Method(1, 2, 3);")]
    [DataRow("Method(\n    1, 2);")]
    [DataRow("Method(1, 2\n      );")]
    [DataRow("Method(\n    1, 2\n      );")]
    [DataRow("Method(1, 2 // c\n      );")]
    [DataRow("Method( // c\n    1, 2);")]
    [DataRow("Method(\n    /* c */ 1, 2);")]
    [DataRow("Method( /* a\n    b */ 1, 2);")]
    [DataRow("Method(\n#pragma warning disable CS0168\n    1, 2);")]
    [DataRow("Method(\n#region R\n    1, 2\n#endregion // R\n      );")]
    [DataRow("Method(1,\n       2);")]
    [DataRow("Method(\n    1,\n    2);")]
    [DataRow("Method(1,\n       () =>\n       {\n       });")]
    public void IsPartlyWrappedReturnsFalseForArgumentsThatAllStartOnOneLineOrEachOnTheirOwn(string statement)
    {
        Assert.IsFalse(SyntaxNodeUtilities.IsPartlyWrapped(GetArgumentList(statement).Arguments));
        Assert.IsFalse(SyntaxNodeUtilities.IsPartlyWrapped(GetArgumentList(statement.Replace("\n", "\r\n")).Arguments));
    }

    /// <summary>
    /// Verifies that a list with fewer than two elements is never partly wrapped, also when its only element spans lines
    /// </summary>
    /// <param name="statement">Statement whose outermost invocation holds the argument list</param>
    [TestMethod]
    [Requirement("RH5102-001")]
    [DataRow("Method();")]
    [DataRow("Method(1);")]
    [DataRow("Method(() =>\n{\n});")]
    [DataRow("Method(\n    1\n      );")]
    public void IsPartlyWrappedReturnsFalseForFewerThanTwoArguments(string statement)
    {
        Assert.IsFalse(SyntaxNodeUtilities.IsPartlyWrapped(GetArgumentList(statement).Arguments));
    }

    /// <summary>
    /// Verifies that a parameter list is partly wrapped when its parameters start on two lines, or when a parameter whose type spans lines shares its line with another one, also below the opening parenthesis, under LF and CRLF line endings
    /// </summary>
    /// <param name="declaration">Method declaration, written with LF line endings</param>
    [TestMethod]
    [Requirement("RH5109-001")]
    [DataRow("void M(int a, int b,\n       int c)\n{\n}")]
    [DataRow("void M(\n    int a, int b,\n    int c)\n{\n}")]
    [DataRow("void M(\n    int a, Dictionary<int,\n                      int> b)\n{\n}")]
    public void IsPartlyWrappedReturnsTrueForParametersSharingALineInAMultiLineList(string declaration)
    {
        Assert.IsTrue(SyntaxNodeUtilities.IsPartlyWrapped(GetParameterList(declaration).Parameters));
        Assert.IsTrue(SyntaxNodeUtilities.IsPartlyWrapped(GetParameterList(declaration.Replace("\n", "\r\n")).Parameters));
    }

    /// <summary>
    /// Verifies that a parameter list whose parameters all start on one line, none of them spanning lines, or in which every parameter starts its own line, is not partly wrapped, under LF and CRLF line endings
    /// </summary>
    /// <param name="declaration">Method declaration, written with LF line endings</param>
    [TestMethod]
    [Requirement("RH5109-001")]
    [DataRow("void M(int a, int b)\n{\n}")]
    [DataRow("void M(\n    int a, int b)\n{\n}")]
    [DataRow("void M(int a, int b\n      )\n{\n}")]
    [DataRow("void M(int a, int b // c\n      )\n{\n}")]
    [DataRow("void M( // c\n    int a, int b)\n{\n}")]
    [DataRow("void M(\n#pragma warning disable CS0168\n    int a, int b)\n{\n}")]
    [DataRow("void M(int a,\n       int b)\n{\n}")]
    [DataRow("void M(int a,\n       Dictionary<int,\n                  int> b)\n{\n}")]
    public void IsPartlyWrappedReturnsFalseForParametersThatAllStartOnOneLineOrEachOnTheirOwn(string declaration)
    {
        Assert.IsFalse(SyntaxNodeUtilities.IsPartlyWrapped(GetParameterList(declaration).Parameters));
        Assert.IsFalse(SyntaxNodeUtilities.IsPartlyWrapped(GetParameterList(declaration.Replace("\n", "\r\n")).Parameters));
    }

    /// <summary>
    /// Verifies that the full-span predicate also counts the documentation comment attached in front of the
    /// node, which is the scope that makes it wrong for a guard over a node's interior
    /// </summary>
    [TestMethod]
    public void ContainsCommentOrDirectiveCountsLeadingDocumentationComment()
    {
        Assert.IsTrue(SyntaxNodeUtilities.ContainsCommentOrDirective(GetAttributeList("""
                                                                                      /// <summary>Documented.</summary>
                                                                                      [Serializable, Obsolete]
                                                                                      internal class TestClass;
                                                                                      """)));
    }

    /// <summary>
    /// Verifies that the interior predicate ignores the documentation comment attached in front of the node,
    /// so a documented member is not treated differently from an undocumented one
    /// </summary>
    [TestMethod]
    public void InteriorContainsCommentOrDirectiveIgnoresLeadingDocumentationComment()
    {
        Assert.IsFalse(SyntaxNodeUtilities.InteriorContainsCommentOrDirective(GetAttributeList("""
                                                                                               /// <summary>Documented.</summary>
                                                                                               [Serializable, Obsolete]
                                                                                               internal class TestClass;
                                                                                               """)));
    }

    /// <summary>
    /// Verifies that the interior predicate still reports a comment inside the node's own span
    /// </summary>
    [TestMethod]
    public void InteriorContainsCommentOrDirectiveReportsInteriorComment()
    {
        Assert.IsTrue(SyntaxNodeUtilities.InteriorContainsCommentOrDirective(GetAttributeList("""
                                                                                              [Serializable, /* note */ Obsolete]
                                                                                              internal class TestClass;
                                                                                              """)));
    }

    /// <summary>
    /// Verifies that the syntax-error predicate does not report a node without any diagnostic
    /// </summary>
    [TestMethod]
    public void InteriorContainsSyntaxErrorReturnsFalseForCleanNode()
    {
        Assert.IsFalse(SyntaxNodeUtilities.InteriorContainsSyntaxError(GetAttributeList("""
                                                                                        [Serializable, Obsolete]
                                                                                        internal class TestClass;
                                                                                        """)));
    }

    /// <summary>
    /// Verifies that the syntax-error predicate reports a token the parser inserted as missing inside the node
    /// </summary>
    [TestMethod]
    public void InteriorContainsSyntaxErrorReportsMissingToken()
    {
        var attributeList = GetAttributeList("""
                                             [Serializable, Obsolete internal class TestClass;
                                             """);

        Assert.IsTrue(attributeList.CloseBracketToken.IsMissing, "The list's closing bracket must be missing.");
        Assert.IsTrue(SyntaxNodeUtilities.InteriorContainsSyntaxError(attributeList));
    }

    /// <summary>
    /// Verifies that the syntax-error predicate reports a token the parser skipped inside the node
    /// </summary>
    [TestMethod]
    public void InteriorContainsSyntaxErrorReportsSkippedTokenInside()
    {
        Assert.IsTrue(SyntaxNodeUtilities.InteriorContainsSyntaxError(GetAttributeList("""
                                                                                       [Serializable, Obsolete ) ]
                                                                                       internal class TestClass;
                                                                                       """)));
    }

    /// <summary>
    /// Verifies that the syntax-error predicate reports an error on a node nested inside the node, here in an
    /// attribute's argument list
    /// </summary>
    [TestMethod]
    public void InteriorContainsSyntaxErrorReportsErrorInNestedNode()
    {
        Assert.IsTrue(SyntaxNodeUtilities.InteriorContainsSyntaxError(GetAttributeList("""
                                                                                       [Obsolete(1 +), Serializable]
                                                                                       internal class TestClass;
                                                                                       """)));
    }

    /// <summary>
    /// Verifies that the syntax-error predicate ignores an error in the trivia behind the node's last token, here a token
    /// the parser skipped behind the list's closing bracket
    /// </summary>
    [TestMethod]
    public void InteriorContainsSyntaxErrorIgnoresErrorInTrailingTrivia()
    {
        var attributeList = GetAttributeList("""
                                             internal class TestClass
                                             {
                                                 [method: Obsolete, Serializable] )
                                                 void Method()
                                                 {
                                                 }
                                             }
                                             """);

        Assert.Contains(trivia => trivia.IsKind(SyntaxKind.SkippedTokensTrivia),
                        attributeList.CloseBracketToken.TrailingTrivia,
                        "The token must be skipped behind the list's closing bracket.");
        Assert.Contains(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error,
                        attributeList.GetDiagnostics(),
                        "The skipped token must be reported as an error on the list's trivia.");
        Assert.IsFalse(SyntaxNodeUtilities.InteriorContainsSyntaxError(attributeList));
    }

    /// <summary>
    /// Verifies that the syntax-error predicate ignores an error in the trivia in front of the node's first token, here a
    /// merge-conflict marker above a field declaration
    /// </summary>
    [TestMethod]
    public void InteriorContainsSyntaxErrorIgnoresErrorInLeadingTrivia()
    {
        var field = CoreSyntaxTestHelper.ParseCompilationUnit("""
                                                              internal class TestClass
                                                              {
                                                              <<<<<<< HEAD
                                                                  private int _first;
                                                              =======
                                                              >>>>>>> other
                                                                  private int _second;
                                                              }
                                                              """)
                                        .DescendantNodes()
                                        .OfType<FieldDeclarationSyntax>()
                                        .Last();

        Assert.Contains(trivia => trivia.IsKind(SyntaxKind.ConflictMarkerTrivia),
                        field.GetLeadingTrivia(),
                        "The merge-conflict marker must lie in the field's leading trivia.");
        Assert.Contains(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error,
                        field.GetDiagnostics(),
                        "The merge-conflict marker must be reported as an error on the field's trivia.");
        Assert.IsFalse(SyntaxNodeUtilities.InteriorContainsSyntaxError(field));
    }

    /// <summary>
    /// Verifies that the syntax-error predicate ignores a parser warning inside the node, here the warning CS8848 on a
    /// <see langword="switch"/> expression behind an <see langword="is"/> pattern in an attribute's argument list
    /// </summary>
    [TestMethod]
    public void InteriorContainsSyntaxErrorIgnoresWarningInside()
    {
        var attributeList = GetAttributeList("""
                                             [Obsolete(1 is int switch { _ => "" }), Serializable]
                                             internal class TestClass;
                                             """);

        Assert.Contains(diagnostic => diagnostic.Id == "CS8848" && diagnostic.Severity == DiagnosticSeverity.Warning,
                        attributeList.GetDiagnostics(),
                        "The list must hold the parser warning.");
        Assert.IsFalse(SyntaxNodeUtilities.InteriorContainsSyntaxError(attributeList));
    }

    /// <summary>
    /// Verifies that the leading-and-interior predicate ignores a comment trailing the node, so a rewrite that
    /// reproduces everything after the node verbatim is not withheld by it
    /// </summary>
    [TestMethod]
    public void LeadingAndInteriorContainsCommentOrDirectiveIgnoresTrailingComment()
    {
        Assert.IsFalse(SyntaxNodeUtilities.LeadingAndInteriorContainsCommentOrDirective(GetArgumentList("""
                                                                                                            Method("first",
                                                                                                                   "second") /* note */;
                                                                                                        """)));
    }

    /// <summary>
    /// Verifies that the leading-and-interior predicate still reports a comment in the node's leading trivia, which
    /// is the region such a rewrite can still reach
    /// </summary>
    [TestMethod]
    public void LeadingAndInteriorContainsCommentOrDirectiveReportsLeadingComment()
    {
        Assert.IsTrue(SyntaxNodeUtilities.LeadingAndInteriorContainsCommentOrDirective(GetArgumentList("""
                                                                                                           Method
                                                                                                               /* note */ ("first",
                                                                                                                           "second");
                                                                                                       """)));
    }

    /// <summary>
    /// Verifies that the leading-and-interior predicate still reports a comment inside the node's own span
    /// </summary>
    [TestMethod]
    public void LeadingAndInteriorContainsCommentOrDirectiveReportsInteriorComment()
    {
        Assert.IsTrue(SyntaxNodeUtilities.LeadingAndInteriorContainsCommentOrDirective(GetArgumentList("""
                                                                                                           Method("first", /* note */
                                                                                                                  "second");
                                                                                                       """)));
    }

    /// <summary>
    /// Verifies that the group predicate ignores a comment in front of the first sibling, so a documented
    /// member is not treated differently from an undocumented one
    /// </summary>
    [TestMethod]
    public void GroupInteriorContainsCommentOrDirectiveIgnoresCommentBeforeTheGroup()
    {
        Assert.IsFalse(SyntaxNodeUtilities.GroupInteriorContainsCommentOrDirective(GetAttributeLists("""
                                                                                                     /// <summary>Documented.</summary>
                                                                                                     [Serializable]
                                                                                                     [Obsolete]
                                                                                                     internal class TestClass;
                                                                                                     """)));
    }

    /// <summary>
    /// Verifies that the group predicate reports a comment sitting between two siblings, which a fold would
    /// consume
    /// </summary>
    [TestMethod]
    public void GroupInteriorContainsCommentOrDirectiveReportsCommentBetweenSiblings()
    {
        Assert.IsTrue(SyntaxNodeUtilities.GroupInteriorContainsCommentOrDirective(GetAttributeLists("""
                                                                                                    [Serializable]
                                                                                                    // keep me
                                                                                                    [Obsolete]
                                                                                                    internal class TestClass;
                                                                                                    """)));
    }

    /// <summary>
    /// Verifies that the group predicate reports a comment trailing the last sibling, because a fold discards
    /// the trailing siblings whole, including the trivia that trails them
    /// </summary>
    [TestMethod]
    public void GroupInteriorContainsCommentOrDirectiveReportsCommentAfterTheLastSibling()
    {
        Assert.IsTrue(SyntaxNodeUtilities.GroupInteriorContainsCommentOrDirective(GetAttributeLists("""
                                                                                                    [Serializable]
                                                                                                    [Obsolete] // keep me
                                                                                                    internal class TestClass;
                                                                                                    """)));
    }

    /// <summary>
    /// Verifies that the group predicate reports a preprocessor directive between two siblings
    /// </summary>
    [TestMethod]
    public void GroupInteriorContainsCommentOrDirectiveReportsDirectiveBetweenSiblings()
    {
        Assert.IsTrue(SyntaxNodeUtilities.GroupInteriorContainsCommentOrDirective(GetAttributeLists("""
                                                                                                    [Serializable]
                                                                                                    #if true
                                                                                                    #endif
                                                                                                    [Obsolete]
                                                                                                    internal class TestClass;
                                                                                                    """)));
    }

    /// <summary>
    /// Verifies that the narrow predicate reports an ordinary comment
    /// </summary>
    [TestMethod]
    public void ContainsNonDocumentationCommentOrDirectiveReportsOrdinaryComment()
    {
        Assert.IsTrue(SyntaxNodeUtilities.ContainsNonDocumentationCommentOrDirective(GetArgumentList("""
                                                                                                     Method("first", // note
                                                                                                            "second");
                                                                                                     """)));
    }

    /// <summary>
    /// Verifies that the narrow predicate deliberately ignores a documentation comment, which is what lets a
    /// guard over a reshape that preserves one avoid withholding a fix that works
    /// </summary>
    [TestMethod]
    public void ContainsNonDocumentationCommentOrDirectiveIgnoresDocumentationComment()
    {
        Assert.IsFalse(SyntaxNodeUtilities.ContainsNonDocumentationCommentOrDirective(GetArgumentList("""
                                                                                                      Method(
                                                                                                          /// note
                                                                                                          "first",
                                                                                                          "second");
                                                                                                      """)));
    }

    /// <summary>
    /// Verifies that a directive in front of the group refuses the fold. It lies outside the group's span so
    /// that a documentation comment does not block, but a fold would move it off its own line
    /// </summary>
    [TestMethod]
    public void GroupInteriorContainsCommentOrDirectiveReportsDirectiveBeforeTheGroup()
    {
        Assert.IsTrue(SyntaxNodeUtilities.GroupInteriorContainsCommentOrDirective(GetAttributeLists("""
                                                                                                    #if true
                                                                                                    [Serializable]
                                                                                                    [Obsolete]
                                                                                                    #endif
                                                                                                    internal class TestClass;
                                                                                                    """)));
    }

    /// <summary>
    /// Verifies that a directive following the last sibling refuses the fold, because the fold rewrites the
    /// trivia after the group and would move the directive onto the merged line
    /// </summary>
    [TestMethod]
    public void GroupInteriorContainsCommentOrDirectiveReportsDirectiveAfterTheLastSibling()
    {
        Assert.IsTrue(SyntaxNodeUtilities.GroupInteriorContainsCommentOrDirective(GetAttributeLists("""
                                                                                                    [Serializable]
                                                                                                    [Obsolete]
                                                                                                    #pragma warning disable CS0618
                                                                                                    internal class TestClass;
                                                                                                    """)));
    }

    /// <summary>
    /// Verifies that a property with no attribute lists at all is single line when written on one line
    /// </summary>
    [TestMethod]
    public void IsSingleLineExcludingAttributeListsReturnsTrueForUnattributedSingleLineProperty()
    {
        Assert.IsTrue(SyntaxNodeUtilities.IsSingleLineExcludingAttributeLists(GetPropertyDeclaration("public int Value { get; set; }")));
    }

    /// <summary>
    /// Verifies that a property-level attribute on its own line does not make an otherwise single-line
    /// declaration look multi-line, which is the defect this predicate exists to close
    /// </summary>
    [TestMethod]
    public void IsSingleLineExcludingAttributeListsReturnsTrueWhenOnlyThePropertyAttributeIsOnItsOwnLine()
    {
        Assert.IsTrue(SyntaxNodeUtilities.IsSingleLineExcludingAttributeLists(GetPropertyDeclaration("""
                                                                                                     [Example]
                                                                                                     public int Value { get; set; }
                                                                                                     """)));
    }

    /// <summary>
    /// Verifies that a property whose declaration proper genuinely spans multiple lines is still reported as
    /// multi-line, even with a property-level attribute on its own line above it
    /// </summary>
    [TestMethod]
    public void IsSingleLineExcludingAttributeListsReturnsFalseForGenuinelyMultiLineDeclaration()
    {
        Assert.IsFalse(SyntaxNodeUtilities.IsSingleLineExcludingAttributeLists(GetPropertyDeclaration("""
                                                                                                      [Example]
                                                                                                      public int Value
                                                                                                      {
                                                                                                          get;
                                                                                                          set;
                                                                                                      }
                                                                                                      """)));
    }

    /// <summary>
    /// Verifies that a missing property declaration is not single line instead of throwing
    /// </summary>
    [TestMethod]
    public void IsSingleLineExcludingAttributeListsReturnsFalseForMissingNode()
    {
        Assert.IsFalse(SyntaxNodeUtilities.IsSingleLineExcludingAttributeLists(null));
    }

    /// <summary>
    /// Verifies that the bracketed argument list of an element access, of the element binding of a conditional element access, and of
    /// an implicit element access holds an index
    /// </summary>
    /// <param name="member">Member declaration source text holding exactly one bracketed argument list</param>
    [TestMethod]
    [DataRow("int M(int[,] m) => m[1, 2];")]
    [DataRow("int M(int[,] d) => d![1, 2];")]
    [DataRow("int? M(int[,] c) => c?[1, 2];")]
    [DataRow("object M() => new System.Collections.Generic.Dictionary<int, int> { [1] = 2 };")]
    [Requirement("FMT-BREAK-014")]
    public void IsIndexArgumentListReturnsTrueForIndexLists(string member)
    {
        Assert.IsTrue(SyntaxNodeUtilities.IsIndexArgumentList(GetBracketedArgumentList(member)));
    }

    /// <summary>
    /// Verifies that the bracketed argument list of a fixed-size buffer's declarator holds a size, not an index
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void IsIndexArgumentListReturnsFalseForFixedSizeBufferSize()
    {
        Assert.IsFalse(SyntaxNodeUtilities.IsIndexArgumentList(GetBracketedArgumentList("public fixed int b[3];")));
    }

    /// <summary>
    /// Verifies that an accessor list with only auto-accessors is recognized as an auto-property
    /// </summary>
    [TestMethod]
    public void IsAutoPropertyAccessorListReturnsTrueForAutoProperty()
    {
        // Arrange
        var accessorList = CoreSyntaxTestHelper.GetSingleNode<AccessorListSyntax>("class C { int P { get; set; } }");

        // Act
        var result = SyntaxNodeUtilities.IsAutoPropertyAccessorList(accessorList);

        // Assert
        Assert.IsTrue(result, "An accessor list with only auto-accessors should be detected as an auto-property.");
    }

    /// <summary>
    /// Verifies that an accessor list with a body is not recognized as an auto-property
    /// </summary>
    [TestMethod]
    public void IsAutoPropertyAccessorListReturnsFalseWhenAccessorHasBody()
    {
        // Arrange
        var accessorList = CoreSyntaxTestHelper.GetSingleNode<AccessorListSyntax>("class C { int P { get { return 0; } } }");

        // Act
        var result = SyntaxNodeUtilities.IsAutoPropertyAccessorList(accessorList);

        // Assert
        Assert.IsFalse(result, "An accessor list with a body accessor should not be detected as an auto-property.");
    }

    /// <summary>
    /// Verifies that an accessor list whose accessors carry no attribute list has no attributed accessor
    /// </summary>
    [TestMethod]
    [Requirement("RH5408-002")]
    [Requirement("FMT-BREAK-024")]
    public void HasAttributedAccessorReturnsFalseWithoutAccessorAttributes()
    {
        Assert.IsFalse(SyntaxNodeUtilities.HasAttributedAccessor(GetAccessorList("public int Value { get; set; }")));
    }

    /// <summary>
    /// Verifies that an attribute list of the property itself does not count as an attributed accessor
    /// </summary>
    [TestMethod]
    [Requirement("RH5408-002")]
    [Requirement("FMT-BREAK-024")]
    public void HasAttributedAccessorIgnoresPropertyAttributeList()
    {
        Assert.IsFalse(SyntaxNodeUtilities.HasAttributedAccessor(GetAccessorList("""
                                                                                 [Obsolete]
                                                                                 public int Value { get; set; }
                                                                                 """)));
    }

    /// <summary>
    /// Verifies that an attribute list on the first accessor makes the list hold an attributed accessor
    /// </summary>
    [TestMethod]
    [Requirement("RH5408-002")]
    [Requirement("FMT-BREAK-024")]
    public void HasAttributedAccessorReturnsTrueForAttributedFirstAccessor()
    {
        Assert.IsTrue(SyntaxNodeUtilities.HasAttributedAccessor(GetAccessorList("public int Value { [Obsolete] get; set; }")));
    }

    /// <summary>
    /// Verifies that an attribute list on the second accessor alone makes the list hold an attributed accessor
    /// </summary>
    [TestMethod]
    [Requirement("RH5408-002")]
    [Requirement("FMT-BREAK-024")]
    public void HasAttributedAccessorReturnsTrueForAttributedSecondAccessor()
    {
        Assert.IsTrue(SyntaxNodeUtilities.HasAttributedAccessor(GetAccessorList("""
                                                                                public int Value
                                                                                {
                                                                                    get;
                                                                                    [Obsolete]
                                                                                    set;
                                                                                }
                                                                                """)));
    }

    /// <summary>
    /// Verifies that attribute lists on both accessors make the list hold an attributed accessor
    /// </summary>
    [TestMethod]
    [Requirement("RH5408-002")]
    [Requirement("FMT-BREAK-024")]
    public void HasAttributedAccessorReturnsTrueForBothAccessorsAttributed()
    {
        Assert.IsTrue(SyntaxNodeUtilities.HasAttributedAccessor(GetAccessorList("public int Value { [Obsolete] get; [Obsolete] set; }")));
    }

    /// <summary>
    /// Verifies that an attributed accessor with a body still counts, so the answer does not depend on the accessor
    /// bodies
    /// </summary>
    [TestMethod]
    public void HasAttributedAccessorReturnsTrueForAttributedAccessorWithBody()
    {
        Assert.IsTrue(SyntaxNodeUtilities.HasAttributedAccessor(GetAccessorList("public int Value { [Obsolete] get => 1; }")));
    }

    /// <summary>
    /// Verifies that a single-line auto accessor list without trivia inside it is an auto accessor list without an
    /// interior comment or directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("SHARED-ATTR-006")]
    public void IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveReturnsTrueForSingleLineAutoList()
    {
        Assert.IsTrue(SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(GetAccessorList("public int Value { get; set; }")));
    }

    /// <summary>
    /// Verifies that an auto accessor list over several lines still qualifies: the predicate judges the accessors and
    /// the trivia inside the list, not the lines the list spans
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveReturnsTrueForMultiLineAutoList()
    {
        Assert.IsTrue(SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(GetAccessorList("""
                                                                                                                      public int Value
                                                                                                                      {
                                                                                                                          get;
                                                                                                                          private set;
                                                                                                                      }
                                                                                                                      """)));
    }

    /// <summary>
    /// Verifies that an attributed auto accessor does not disqualify the list: attributes are a separate question
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-ATTR-006")]
    public void IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveReturnsTrueForAttributedAutoAccessor()
    {
        Assert.IsTrue(SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(GetAccessorList("public int Value { [Obsolete] get; set; }")));
    }

    /// <summary>
    /// Verifies that a comment behind the closing brace sits outside the list and does not count
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("SHARED-ATTR-006")]
    public void IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveIgnoresCommentBehindClosingBrace()
    {
        Assert.IsTrue(SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(GetAccessorList("public int Value { get; set; } // note")));
    }

    /// <summary>
    /// Verifies that a comment in front of the opening brace sits outside the list and does not count; that gap
    /// belongs to the signature join, not to the list
    /// </summary>
    [TestMethod]
    public void IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveIgnoresCommentInFrontOfOpeningBrace()
    {
        Assert.IsTrue(SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(GetAccessorList("""
                                                                                                                      public int Value // note
                                                                                                                      {
                                                                                                                          get;
                                                                                                                      }
                                                                                                                      """)));
    }

    /// <summary>
    /// Verifies that the predicate returns true for the bodiless accessor list of an event declaration;
    /// it pins the current result for that input and does not state how event declarations are laid out
    /// </summary>
    [TestMethod]
    public void IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveReturnsTrueForEventAccessorList()
    {
        Assert.IsTrue(SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(GetAccessorList("public event Action Changed { add; remove; }")));
    }

    /// <summary>
    /// Verifies that an accessor with a block body disqualifies the list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("SHARED-ATTR-006")]
    public void IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveReturnsFalseForBlockBody()
    {
        Assert.IsFalse(SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(GetAccessorList("public int Value { get { return 1; } }")));
    }

    /// <summary>
    /// Verifies that an expression body on the second accessor disqualifies the list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("SHARED-ATTR-006")]
    public void IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveReturnsFalseForExpressionBodyOnSecondAccessor()
    {
        Assert.IsFalse(SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(GetAccessorList("public int Value { get; set => _ = value; }")));
    }

    /// <summary>
    /// Verifies that a block comment between the accessors disqualifies the list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("SHARED-ATTR-006")]
    public void IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveReturnsFalseForBlockCommentBetweenAccessors()
    {
        Assert.IsFalse(SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(GetAccessorList("public int Value { get; /* note */ set; }")));
    }

    /// <summary>
    /// Verifies that a line comment on a line of its own inside the list disqualifies the list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveReturnsFalseForLineCommentOnOwnLine()
    {
        Assert.IsFalse(SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(GetAccessorList("""
                                                                                                                       public int Value
                                                                                                                       {
                                                                                                                           // note
                                                                                                                           get;
                                                                                                                       }
                                                                                                                       """)));
    }

    /// <summary>
    /// Verifies that a line comment behind the opening brace, in its trailing trivia, counts as inside the list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveReturnsFalseForCommentBehindOpeningBrace()
    {
        Assert.IsFalse(SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(GetAccessorList("""
                                                                                                                       public int Value
                                                                                                                       { // note
                                                                                                                           get;
                                                                                                                       }
                                                                                                                       """)));
    }

    /// <summary>
    /// Verifies that a documentation comment inside the list disqualifies the list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveReturnsFalseForDocumentationComment()
    {
        Assert.IsFalse(SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(GetAccessorList("""
                                                                                                                       public int Value
                                                                                                                       {
                                                                                                                           /// <summary>Getter</summary>
                                                                                                                           get;
                                                                                                                       }
                                                                                                                       """)));
    }

    /// <summary>
    /// Verifies that a delimited documentation comment inside the list disqualifies the list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveReturnsFalseForDelimitedDocumentationComment()
    {
        Assert.IsFalse(SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(GetAccessorList("public int Value { get; /** <summary>Setter</summary> */ set; }")));
    }

    /// <summary>
    /// Verifies that a conditional directive whose group holds disabled text disqualifies the list, so the guard covers
    /// directives and not only comments
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveReturnsFalseForConditionalDirective()
    {
        Assert.IsFalse(SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(GetAccessorList("""
                                                                                                                       public int Value
                                                                                                                       {
                                                                                                                           get;
                                                                                                                       #if NEVER_DEFINED
                                                                                                                           set;
                                                                                                                       #endif
                                                                                                                       }
                                                                                                                       """)));
    }

    /// <summary>
    /// Verifies that a pragma directive inside the list disqualifies the list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveReturnsFalseForPragmaDirective()
    {
        Assert.IsFalse(SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(GetAccessorList("""
                                                                                                                       public int Value
                                                                                                                       {
                                                                                                                       #pragma warning disable CS0618
                                                                                                                           get;
                                                                                                                       #pragma warning restore CS0618
                                                                                                                           set;
                                                                                                                       }
                                                                                                                       """)));
    }

    /// <summary>
    /// Verifies that a comment between the brackets of an accessor's attribute list is inside the accessor list and
    /// disqualifies it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("SHARED-ATTR-006")]
    public void IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveReturnsFalseForCommentInsideAccessorAttributeList()
    {
        Assert.IsFalse(SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(GetAccessorList("public int Value { [Obsolete /* c */] get; set; }")));
    }

    /// <summary>
    /// Verifies that the signature of a property starts at its first modifier, behind its own attribute lists
    /// </summary>
    [TestMethod]
    [Requirement("RH5408-001")]
    public void GetSignatureStartTokenReturnsFirstModifierBehindPropertyAttributes()
    {
        var declaration = GetBasePropertyDeclaration("""
                                                     [Obsolete]
                                                     public static int Value { get; set; }
                                                     """);

        var token = SyntaxNodeUtilities.GetSignatureStartToken(declaration);

        Assert.AreEqual(declaration.Modifiers[0], token);
    }

    /// <summary>
    /// Verifies that the signature of a property without modifiers starts at the first token of its type, behind its
    /// own attribute lists
    /// </summary>
    [TestMethod]
    [Requirement("RH5408-001")]
    public void GetSignatureStartTokenReturnsFirstTypeTokenWithoutModifiers()
    {
        var declaration = GetBasePropertyDeclaration("""
                                                     [Obsolete]
                                                     System.Int32 Value { get; set; }
                                                     """);

        var token = SyntaxNodeUtilities.GetSignatureStartToken(declaration);

        Assert.AreEqual(declaration.Type.GetFirstToken(), token);
        Assert.AreEqual("System", token.ValueText);
    }

    /// <summary>
    /// Verifies that the signature of an indexer starts at its first modifier
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void GetSignatureStartTokenReturnsFirstModifierOfIndexer()
    {
        var declaration = GetBasePropertyDeclaration("public abstract int this[int index] { get; }");

        var token = SyntaxNodeUtilities.GetSignatureStartToken(declaration);

        Assert.AreEqual(declaration.Modifiers[0], token);
        Assert.AreEqual("public", token.ValueText);
    }

    /// <summary>
    /// Verifies that a declaration on one line can be joined: its signature is on one line and nothing blocks the gap in
    /// front of the opening brace
    /// </summary>
    [TestMethod]
    [Requirement("RH5408-001")]
    public void CanJoinSignatureOntoAccessorListReturnsTrueForSingleLineDeclaration()
    {
        Assert.IsTrue(SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList(GetBasePropertyDeclaration("public int Value { get; set; }")));
    }

    /// <summary>
    /// Verifies that a signature on one line can be joined onto an opening brace on the next line
    /// </summary>
    [TestMethod]
    [Requirement("RH5408-001")]
    public void CanJoinSignatureOntoAccessorListReturnsTrueForOpeningBraceOnNextLine()
    {
        Assert.IsTrue(SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList(GetBasePropertyDeclaration("""
                                                                                                      public int Value
                                                                                                      {
                                                                                                          get;
                                                                                                      }
                                                                                                      """)));
    }

    /// <summary>
    /// Verifies that a signature on one line can be joined onto an opening brace on the next line under CRLF line endings
    /// </summary>
    [TestMethod]
    [Requirement("RH5408-001")]
    public void CanJoinSignatureOntoAccessorListReturnsTrueForOpeningBraceOnNextLineWithCrLf()
    {
        Assert.IsTrue(SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList(GetBasePropertyDeclaration("public int Value\r\n{\r\n    get;\r\n}")));
    }

    /// <summary>
    /// Verifies that the declaration's own attribute list on a line of its own is not part of the signature, so the
    /// signature behind it can still be joined
    /// </summary>
    [TestMethod]
    [Requirement("RH5408-001")]
    public void CanJoinSignatureOntoAccessorListIgnoresPropertyAttributeOnOwnLine()
    {
        Assert.IsTrue(SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList(GetBasePropertyDeclaration("""
                                                                                                      [Obsolete]
                                                                                                      public int Value
                                                                                                      {
                                                                                                          get;
                                                                                                      }
                                                                                                      """)));
    }

    /// <summary>
    /// Verifies that a comment inside the accessor list is not part of this test; the interior of the list is judged by
    /// <see cref="SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective"/>
    /// </summary>
    [TestMethod]
    public void CanJoinSignatureOntoAccessorListIgnoresCommentInsideAccessorList()
    {
        Assert.IsTrue(SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList(GetBasePropertyDeclaration("public int Value { get; /* note */ set; }")));
    }

    /// <summary>
    /// Verifies that the signature test returns true for the signature of an event declaration whose accessors have bodies;
    /// it pins the current result for that input and does not state how event declarations are laid out
    /// </summary>
    [TestMethod]
    public void CanJoinSignatureOntoAccessorListReturnsTrueForEventDeclaration()
    {
        Assert.IsTrue(SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList(GetBasePropertyDeclaration("""
                                                                                                      public event Action Changed
                                                                                                      {
                                                                                                          add { }
                                                                                                          remove { }
                                                                                                      }
                                                                                                      """)));
    }

    /// <summary>
    /// Verifies that a declaration without an accessor list cannot be joined onto one
    /// </summary>
    [TestMethod]
    public void CanJoinSignatureOntoAccessorListReturnsFalseWithoutAccessorList()
    {
        Assert.IsFalse(SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList(GetBasePropertyDeclaration("public int Value => 1;")));
    }

    /// <summary>
    /// Verifies that an end-of-line comment behind the signature, in front of an opening brace on the next line, blocks
    /// the join
    /// </summary>
    [TestMethod]
    [Requirement("RH5408-003")]
    public void CanJoinSignatureOntoAccessorListReturnsFalseForLineCommentBehindSignature()
    {
        Assert.IsFalse(SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList(GetBasePropertyDeclaration("""
                                                                                                       public int Value // note
                                                                                                       {
                                                                                                           get;
                                                                                                       }
                                                                                                       """)));
    }

    /// <summary>
    /// Verifies that a block comment between the signature and an opening brace on the same line blocks the join
    /// </summary>
    [TestMethod]
    [Requirement("RH5408-003")]
    public void CanJoinSignatureOntoAccessorListReturnsFalseForBlockCommentInFrontOfOpeningBraceOnSameLine()
    {
        Assert.IsFalse(SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList(GetBasePropertyDeclaration("public int Value /* note */ { get; }")));
    }

    /// <summary>
    /// Verifies that a comment on a line of its own in front of the opening brace, in the brace's leading trivia, blocks
    /// the join
    /// </summary>
    [TestMethod]
    [Requirement("RH5408-003")]
    public void CanJoinSignatureOntoAccessorListReturnsFalseForCommentOnOwnLineInFrontOfOpeningBrace()
    {
        Assert.IsFalse(SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList(GetBasePropertyDeclaration("""
                                                                                                       public int Value
                                                                                                       // note
                                                                                                       {
                                                                                                           get;
                                                                                                       }
                                                                                                       """)));
    }

    /// <summary>
    /// Verifies that a delimited documentation comment in front of the opening brace blocks the join
    /// </summary>
    [TestMethod]
    [Requirement("RH5408-003")]
    public void CanJoinSignatureOntoAccessorListReturnsFalseForDelimitedDocumentationCommentInFrontOfOpeningBrace()
    {
        Assert.IsFalse(SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList(GetBasePropertyDeclaration("public int Value /** <summary>Note</summary> */ { get; }")));
    }

    /// <summary>
    /// Verifies that a conditional directive with disabled text in front of the opening brace blocks the join
    /// </summary>
    [TestMethod]
    [Requirement("RH5408-003")]
    public void CanJoinSignatureOntoAccessorListReturnsFalseForConditionalDirectiveInFrontOfOpeningBrace()
    {
        Assert.IsFalse(SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList(GetBasePropertyDeclaration("""
                                                                                                       public int Value
                                                                                                       #if false
                                                                                                           = 1
                                                                                                       #endif
                                                                                                       {
                                                                                                           get;
                                                                                                       }
                                                                                                       """)));
    }

    /// <summary>
    /// Verifies that a pragma directive in front of the opening brace blocks the join
    /// </summary>
    [TestMethod]
    [Requirement("RH5408-003")]
    public void CanJoinSignatureOntoAccessorListReturnsFalseForPragmaDirectiveInFrontOfOpeningBrace()
    {
        Assert.IsFalse(SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList(GetBasePropertyDeclaration("""
                                                                                                       public int Value
                                                                                                       #pragma warning disable CS0618
                                                                                                       {
                                                                                                           get;
                                                                                                       }
                                                                                                       """)));
    }

    /// <summary>
    /// Verifies that a branch that is a conditional is returned as the nested one, also when parentheses wrap it
    /// </summary>
    /// <param name="branch">Source text of the branch</param>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    [Requirement("RH5308-001")]
    [DataRow("b ? 1 : 2")]
    [DataRow("(b ? 1 : 2)")]
    [DataRow("((b ? 1 : 2))")]
    [DataRow("(\n(b\n? 1\n: 2))")]
    public void GetNestedConditionalReturnsTheConditionalABranchConsistsOf(string branch)
    {
        var inTrueBranch = ParseConditional($"a ? {branch} : 3");
        var inFalseBranch = ParseConditional($"a ? 3 : {branch}");

        Assert.AreSame(GetConditionalWithCondition(inTrueBranch, "b"), SyntaxNodeUtilities.GetNestedConditional(inTrueBranch.WhenTrue));
        Assert.AreSame(GetConditionalWithCondition(inFalseBranch, "b"), SyntaxNodeUtilities.GetNestedConditional(inFalseBranch.WhenFalse));
    }

    /// <summary>
    /// Verifies that a branch without a conditional, or with one that is only a piece of it, holds no nested conditional
    /// </summary>
    /// <param name="branch">Source text of the branch</param>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    [Requirement("RH5308-001")]
    [DataRow("1")]
    [DataRow("(1)")]
    [DataRow("(b ? 1 : 2) + 1")]
    [DataRow("((b ? 1 : 2) + 1)")]
    [DataRow("N(b ? 1 : 2)")]
    [DataRow("(int)(b ? 1 : 2)")]
    [DataRow("() => b ? 1 : 2")]
    [DataRow("delegate { return b ? 1 : 2; }")]
    public void GetNestedConditionalReturnsNullForABranchThatIsNoConditional(string branch)
    {
        Assert.IsNull(SyntaxNodeUtilities.GetNestedConditional(ParseConditional($"a ? {branch} : 3").WhenTrue));
        Assert.IsNull(SyntaxNodeUtilities.GetNestedConditional(ParseConditional($"a ? 3 : {branch}").WhenFalse));
    }

    /// <summary>
    /// Verifies that a conditional that is a branch of another one, with or without parentheses, is nested in that one
    /// </summary>
    /// <param name="source">Source text of the outer conditional, with the nested one on the condition <c>b</c></param>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    [Requirement("RH5308-001")]
    [DataRow("a ? b ? 1 : 2 : 3")]
    [DataRow("a ? 1 : b ? 2 : 3")]
    [DataRow("a ? (b ? 1 : 2) : 3")]
    [DataRow("a ? 1 : (b ? 2 : 3)")]
    [DataRow("a ? ((b ? 1 : 2)) : 3")]
    [DataRow("a ? 1 : ((b ? 2 : 3))")]
    public void GetOuterConditionalReturnsTheConditionalWithTheBranch(string source)
    {
        var outer = ParseConditional(source);

        Assert.AreSame(outer, SyntaxNodeUtilities.GetOuterConditional(GetConditionalWithCondition(outer, "b")));
    }

    /// <summary>
    /// Verifies that the conditional a nested one is directly nested in is returned, not the outermost one
    /// </summary>
    [TestMethod]
    [Requirement("RH5308-001")]
    public void GetOuterConditionalGoesOneLevelUp()
    {
        var outermost = ParseConditional("a ? 1 : (b ? (c ? 2 : 3) : 4)");
        var middle = GetConditionalWithCondition(outermost, "b");
        var innermost = GetConditionalWithCondition(outermost, "c");

        Assert.AreSame(middle, SyntaxNodeUtilities.GetOuterConditional(innermost));
        Assert.AreSame(outermost, SyntaxNodeUtilities.GetOuterConditional(middle));
    }

    /// <summary>
    /// Verifies that a conditional that stands alone, lies in the condition of another one, or is only a piece of a
    /// branch is an outermost one
    /// </summary>
    /// <param name="source">Source text of the expression, with the conditional to check on the condition <c>b</c></param>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    [Requirement("RH5308-001")]
    [DataRow("b ? 1 : 2")]
    [DataRow("((b ? 1 : 2))")]
    [DataRow("(b ? c : d) ? 1 : 2")]
    [DataRow("((b ? c : d)) ? 1 : 2")]
    [DataRow("a ? (b ? 1 : 2) + 1 : 3")]
    [DataRow("a ? 3 : ((b ? 1 : 2) + 1)")]
    [DataRow("a ? N(b ? 1 : 2) : 3")]
    [DataRow("a ? (int)(b ? 1 : 2) : 3")]
    [DataRow("a ? () => b ? 1 : 2 : null")]
    [DataRow("a ? delegate { return b ? 1 : 2; } : null")]
    public void GetOuterConditionalReturnsNullForAnOutermostConditional(string source)
    {
        Assert.IsNull(SyntaxNodeUtilities.GetOuterConditional(GetConditionalWithCondition(SyntaxFactory.ParseExpression(source), "b")));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Parses the source and returns all of its attribute lists
    /// </summary>
    /// <param name="source">Source text</param>
    /// <returns>The attribute lists</returns>
    private static List<AttributeListSyntax> GetAttributeLists(string source)
    {
        return CoreSyntaxTestHelper.ParseCompilationUnit("using System;\n\n" + source)
                                   .DescendantNodes()
                                   .OfType<AttributeListSyntax>()
                                   .ToList();
    }

    /// <summary>
    /// Parses the source and returns its first attribute list
    /// </summary>
    /// <param name="source">Source text</param>
    /// <returns>The attribute list</returns>
    private static AttributeListSyntax GetAttributeList(string source)
    {
        return CoreSyntaxTestHelper.ParseCompilationUnit("using System;\n\n" + source)
                                   .DescendantNodes()
                                   .OfType<AttributeListSyntax>()
                                   .First();
    }

    /// <summary>
    /// Parses the source and returns the first property declaration found in a wrapping class
    /// </summary>
    /// <param name="propertyDeclaration">Property declaration source text</param>
    /// <returns>The property declaration</returns>
    private static PropertyDeclarationSyntax GetPropertyDeclaration(string propertyDeclaration)
    {
        var source = $$"""
                       internal class ExampleAttribute : System.Attribute;

                       internal class TestClass
                       {
                       {{propertyDeclaration}}
                       }
                       """;

        return CoreSyntaxTestHelper.ParseCompilationUnit(source)
                                   .DescendantNodes()
                                   .OfType<PropertyDeclarationSyntax>()
                                   .First();
    }

    /// <summary>
    /// Parses the statement and returns the argument list of its outermost invocation
    /// </summary>
    /// <param name="statement">Statement source text</param>
    /// <returns>The argument list</returns>
    private static ArgumentListSyntax GetArgumentList(string statement)
    {
        var source = $$"""
                       internal class TestClass
                       {
                           private void TestMethod()
                           {
                       {{statement}}
                           }
                       }
                       """;

        return CoreSyntaxTestHelper.ParseCompilationUnit(source)
                                   .DescendantNodes()
                                   .OfType<InvocationExpressionSyntax>()
                                   .First()
                                   .ArgumentList;
    }

    /// <summary>
    /// Parses the member declaration inside a wrapping unsafe struct and returns its single bracketed argument list
    /// </summary>
    /// <param name="member">Member declaration source text</param>
    /// <returns>The bracketed argument list</returns>
    private static BracketedArgumentListSyntax GetBracketedArgumentList(string member)
    {
        var source = $$"""
                       internal unsafe struct TestStruct
                       {
                       {{member}}
                       }
                       """;

        return CoreSyntaxTestHelper.GetSingleNode<BracketedArgumentListSyntax>(source);
    }

    /// <summary>
    /// Parses the method declaration inside a wrapping class and returns its parameter list
    /// </summary>
    /// <param name="declaration">Method declaration source text</param>
    /// <returns>The parameter list</returns>
    private static ParameterListSyntax GetParameterList(string declaration)
    {
        var source = $$"""
                       using System.Collections.Generic;

                       internal class TestClass
                       {
                       {{declaration}}
                       }
                       """;

        return CoreSyntaxTestHelper.ParseCompilationUnit(source)
                                   .DescendantNodes()
                                   .OfType<MethodDeclarationSyntax>()
                                   .First()
                                   .ParameterList;
    }

    /// <summary>
    /// Parses the member declaration inside a wrapping class and returns its single accessor list
    /// </summary>
    /// <param name="member">Member declaration source text</param>
    /// <returns>The accessor list</returns>
    private static AccessorListSyntax GetAccessorList(string member)
    {
        return CoreSyntaxTestHelper.GetSingleNode<AccessorListSyntax>(WrapMember(member));
    }

    /// <summary>
    /// Parses the member declaration inside a wrapping class and returns its single property, indexer, or event
    /// declaration
    /// </summary>
    /// <param name="member">Member declaration source text</param>
    /// <returns>The declaration</returns>
    private static BasePropertyDeclarationSyntax GetBasePropertyDeclaration(string member)
    {
        return CoreSyntaxTestHelper.GetSingleNode<BasePropertyDeclarationSyntax>(WrapMember(member));
    }

    /// <summary>
    /// Wraps a member declaration in a class
    /// </summary>
    /// <param name="member">Member declaration source text</param>
    /// <returns>The source text</returns>
    private static string WrapMember(string member)
    {
        return $$"""
                 using System;

                 internal abstract class TestClass
                 {
                 {{member}}
                 }
                 """;
    }

    /// <summary>
    /// Parses an expression that is a conditional
    /// </summary>
    /// <param name="source">Source text of the conditional</param>
    /// <returns>The conditional</returns>
    private static ConditionalExpressionSyntax ParseConditional(string source)
    {
        return (ConditionalExpressionSyntax)SyntaxFactory.ParseExpression(source);
    }

    /// <summary>
    /// Gets the single conditional with the given condition
    /// </summary>
    /// <param name="root">Expression to search, itself included</param>
    /// <param name="condition">Source text of the condition</param>
    /// <returns>The conditional</returns>
    private static ConditionalExpressionSyntax GetConditionalWithCondition(ExpressionSyntax root, string condition)
    {
        return root.DescendantNodesAndSelf()
                   .OfType<ConditionalExpressionSyntax>()
                   .Single(conditional => conditional.Condition.ToString() == condition);
    }

    #endregion // Methods
}