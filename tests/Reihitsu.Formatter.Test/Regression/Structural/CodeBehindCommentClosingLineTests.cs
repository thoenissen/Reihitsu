using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Structural;

/// <summary>
/// Full-pipeline tests for the line break a structural transform writes between a comment that spans several lines and the code it
/// puts behind the comment (FMT-UNSUP-005): the code behind an accessor block that becomes an expression body, and the closing brace
/// the brace transform creates at the end of a program with top-level statements. The inputs are formatted under LF and CRLF line
/// endings, and a second run neither refuses nor changes the output
/// </summary>
[TestClass]
public class CodeBehindCommentClosingLineTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: the code behind a removed accessor block and behind the removed braces of a get-only
    /// property starts the line below a comment that spans several lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-012")]
    [Requirement("FMT-STRUCT-015")]
    [Requirement("FMT-UNSUP-005")]
    public void SpecExampleCodeBehindARemovedAccessorBlockStartsTheLineBelowTheComment()
    {
        const string input = """
                             class C
                             {
                                 private int _value;

                                 int Value
                                 {
                                     get { return _value; }
                                     set { _value = value; /* stored
                                         as given */
                                     } }

                                 int Count { get { return _value; /* read
                                     only */
                                 } } int Size => 1;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    private int _value;

                                    int Value
                                    {
                                        get => _value;
                                        set => _value = value; /* stored
                                            as given */
                                    }

                                    int Count => _value; /* read
                                        only */

                                    int Size => 1;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the closing brace of the accessor list starts the line below every kind of comment behind the statement of the
    /// removed block; behind a comment on one line and behind a line comment it does as well
    /// </summary>
    /// <param name="comments">The comments behind the statement of the block</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-012")]
    [Requirement("FMT-UNSUP-005")]
    [DataRow("/* a\n   b */", DisplayName = "Comment")]
    [DataRow("/* w */ /* a\n   b */", DisplayName = "Comment on one line in front of it")]
    [DataRow("/* a\n   b */ /* c */", DisplayName = "Comment on one line behind it")]
    [DataRow("/* a\n   b */ // c", DisplayName = "Line comment behind it")]
    [DataRow("/* a */", DisplayName = "Comment on one line")]
    public void ClosingBraceOfTheAccessorListStartsTheLineBelowTheComments(string comments)
    {
        var input = $"class C\n{{\n    private int _value;\n\n    int Value\n    {{\n        get {{ return _value; }}\n        set {{ _value = value; {comments}\n        }} }}\n}}";
        var expected = $"class C\n{{\n    private int _value;\n\n    int Value\n    {{\n        get => _value;\n        set => _value = value; {comments}\n    }}\n}}";

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the accessor behind a removed accessor block starts the line below a comment that spans several lines, with and
    /// without an attribute list, and where line-break trivia stands behind the comment already, no second line break is written
    /// </summary>
    /// <param name="gap">The text between the comment and the accessor behind the block, the block's closing brace included</param>
    /// <param name="attributes">The attribute list in front of the accessor behind the block</param>
    /// <param name="expectedAttributes">The formatted attribute list</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-012")]
    [Requirement("FMT-UNSUP-005")]
    [DataRow("\n        } ", "", "", DisplayName = "Accessor on the line of the closing brace")]
    [DataRow("\n        }\n        ", "", "", DisplayName = "Accessor on the line below the closing brace")]
    [DataRow("\n        } ", "[System.Obsolete] ", "[System.Obsolete]\n        ", DisplayName = "Accessor with an attribute list")]
    public void AccessorBehindARemovedAccessorBlockStartsTheLineBelowTheComment(string gap, string attributes, string expectedAttributes)
    {
        var input = $"class C\n{{\n    private int _value;\n\n    int Value\n    {{\n        get {{ return _value; /* a\n            b */{gap}{attributes}set {{ _value = value; }}\n    }}\n}}";
        var expected = $"class C\n{{\n    private int _value;\n\n    int Value\n    {{\n        get => _value; /* a\n            b */\n        {expectedAttributes}set => _value = value;\n    }}\n}}";

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the member behind a get-only property that becomes an expression-bodied one starts the line below a comment that
    /// spans several lines, wherever in the property's braces the comment stands
    /// </summary>
    /// <param name="accessors">The accessor list</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-015")]
    [Requirement("FMT-UNSUP-005")]
    [DataRow("{ get { return _value; /* a\n        b */\n    } }", DisplayName = "Behind the statement")]
    [DataRow("{ get { return _value; } /* a\n        b */\n    }", DisplayName = "Behind the accessor's closing brace")]
    [DataRow("{ get => _value; /* a\n        b */\n    }", DisplayName = "Behind the semicolon of an expression-bodied accessor")]
    public void MemberBehindAConvertedPropertyStartsTheLineBelowTheComment(string accessors)
    {
        AssertRuleResult($"class C\n{{\n    private int _value;\n\n    int Count {accessors} int Size => 1;\n}}",
                         "class C\n{\n    private int _value;\n\n    int Count => _value; /* a\n        b */\n\n    int Size => 1;\n}");
    }

    /// <summary>
    /// Verifies the specification example: the closing brace created around the body of an <c>if</c> at the end of a file without a
    /// final line break starts the line below a comment that spans several lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-005")]
    [Requirement("FMT-STRUCT-026")]
    public void SpecExampleCreatedClosingBraceStartsTheLineBelowTheComment()
    {
        const string input = """
                             if (args.Length > 0)
                                 System.Console.Write(2); /* a
                                            b */
                             """;
        const string expected = """
                                if (args.Length > 0)
                                {
                                    System.Console.Write(2); /* a
                                               b */
                                }
                                """;

        AssertRuleResult(input, expected);
        AssertRuleResult($"{input}\n", expected);
    }

    /// <summary>
    /// Verifies the specification example: the line break stands behind the comment on one line that follows the comment that spans
    /// several lines, at the end of an <c>else</c> body
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-026")]
    [Requirement("FMT-UNSUP-005")]
    public void SpecExampleClosingBraceOfAnElseBodyStartsTheLineBelowTheComments()
    {
        const string input = """
                             if (args.Length > 0)
                                 System.Console.Write(2);
                             else
                                 System.Console.Write(3); /* a
                                            b */ /* c */
                             """;
        const string expected = """
                                if (args.Length > 0)
                                {
                                    System.Console.Write(2);
                                }
                                else
                                {
                                    System.Console.Write(3); /* a
                                               b */ /* c */
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: both closing braces created behind the comment of a nested <c>if</c> start their lines, with
    /// one line break between the comment and the first
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-026")]
    [Requirement("FMT-UNSUP-005")]
    public void SpecExampleClosingBracesOfANestedIfStartTheLinesBelowTheComment()
    {
        const string input = """
                             if (args.Length > 0)
                                 if (args.Length > 1)
                                     System.Console.Write(2); /* a
                                            b */
                             """;
        const string expected = """
                                if (args.Length > 0)
                                {
                                    if (args.Length > 1)
                                    {
                                        System.Console.Write(2); /* a
                                               b */
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the created closing brace starts the line below every kind of comment at the end of the file; behind a comment on
    /// one line and behind a line comment it does as well
    /// </summary>
    /// <param name="comments">The comments at the end of the file</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-026")]
    [Requirement("FMT-UNSUP-005")]
    [DataRow("/* a\n   b */", DisplayName = "Comment")]
    [DataRow("/** a\n   b */", DisplayName = "Documentation comment")]
    [DataRow("/* w */ /* a\n   b */", DisplayName = "Comment on one line in front of it")]
    [DataRow("/* a\n   b */ /* c */", DisplayName = "Comment on one line behind it")]
    [DataRow("/* a\n   b */ // c", DisplayName = "Line comment behind it")]
    [DataRow("/* a */", DisplayName = "Comment on one line")]
    public void CreatedClosingBraceStartsTheLineBelowTheComments(string comments)
    {
        AssertRuleResult($"if (args.Length > 0)\n    System.Console.Write(2); {comments}",
                         $"if (args.Length > 0)\n{{\n    System.Console.Write(2); {comments}\n}}");
    }

    /// <summary>
    /// Verifies that the created closing brace starts the line below the comment where the <c>if</c> is the body of a loop and where it
    /// stands behind a label
    /// </summary>
    /// <param name="input">The program</param>
    /// <param name="expected">The formatted program</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-026")]
    [Requirement("FMT-UNSUP-005")]
    [DataRow("while (args.Length > 0)\n    if (args.Length > 1)\n        System.Console.Write(2); /* a\n           b */", "while (args.Length > 0)\n    if (args.Length > 1)\n    {\n        System.Console.Write(2); /* a\n           b */\n    }", DisplayName = "While")]
    [DataRow("for (;;)\n    if (args.Length > 1)\n        System.Console.Write(2); /* a\n           b */", "for (;;)\n    if (args.Length > 1)\n    {\n        System.Console.Write(2); /* a\n           b */\n    }", DisplayName = "For")]
    [DataRow("L: if (args.Length > 0)\n    goto L; /* a\n       b */", "L: if (args.Length > 0)\n{\n    goto L; /* a\n       b */\n}", DisplayName = "Label")]
    public void CreatedClosingBraceInsideAnotherStatementStartsTheLineBelowTheComment(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}