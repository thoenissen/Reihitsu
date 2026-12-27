using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Structural;

/// <summary>
/// Full-pipeline tests for the structural-transform behavior no narrower test pins: the comments of a braced
/// body, the language-version independence of the expression-body conversion, the expression bodies and empty
/// bodies that are kept, the trailing commas that stay, and the declarations the field split leaves alone
/// </summary>
[TestClass]
public class StructuralTransformRequirementTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that a comment above an unbraced body moves into the new block in front of the statement, and that
    /// a line or block comment trailing the statement stays on its line, for an <c>if</c> and an <c>else</c> body
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-002")]
    public void CommentsOfBracedIfAndElseBodiesStayWithTheirStatements()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a)
                                 {
                                     if (a)
                                         // leading
                                         Foo(); // trailing
                                     else
                                         Bar(); /* block */
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a)
                                    {
                                        if (a)
                                        {
                                            // leading
                                            Foo(); // trailing
                                        }
                                        else
                                        {
                                            Bar(); /* block */
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an <c>if</c> body whose trivia carries a conditional group with an active and a disabled
    /// branch is not braced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void IfBodyInsideConditionalGroupWithDisabledBranchIsNotBraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a)
                                 {
                                     if (a)
                             #if DEBUG
                                         Foo();
                             #else
                                         Bar();
                             #endif
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that expression-bodied methods and local functions are converted under the oldest language version
    /// that can express them, so the conversion is not gated by a version
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-004")]
    public void ExpressionBodiedMethodsAndLocalFunctionsConvertUnderTheirOldestLanguageVersion()
    {
        // Arrange
        const string methodInput = """
                                   class C
                                   {
                                       int Get() => 42;
                                   }
                                   """;
        const string methodExpected = """
                                      class C
                                      {
                                          int Get()
                                          {
                                              return 42;
                                          }
                                      }
                                      """;
        const string localFunctionInput = """
                                          class C
                                          {
                                              void M()
                                              {
                                                  int Local() => 42;
                                              }
                                          }
                                          """;
        const string localFunctionExpected = """
                                             class C
                                             {
                                                 void M()
                                                 {
                                                     int Local()
                                                     {
                                                         return 42;
                                                     }
                                                 }
                                             }
                                             """;

        // Act & Assert
        AssertRuleResult(methodInput, methodExpected, new CSharpParseOptions(LanguageVersion.CSharp6));
        AssertRuleResult(localFunctionInput, localFunctionExpected, new CSharpParseOptions(LanguageVersion.CSharp7));
    }

    /// <summary>
    /// Verifies the specification example: an expression written on a later line than the arrow joins the created
    /// <c>return</c> keyword, also across a blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-006")]
    public void ConvertedBodyJoinsNextLineExpression()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int Get() => 42;

                                 int Other() =>
                                     Compute(1, 2);

                                 int Third() =>

                                     3;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int Get()
                                    {
                                        return 42;
                                    }

                                    int Other()
                                    {
                                        return Compute(1, 2);
                                    }

                                    int Third()
                                    {
                                        return 3;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that expression-bodied properties, indexers, and lambdas are left unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-008")]
    public void ExpressionBodiedPropertyIndexerAndLambdaAreKept()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 int P => 1;

                                 int this[int i] => i;

                                 Func<int> F = () => 1;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that an accessor whose only statement carries an attribute keeps its block; the statement behind the attribute
    /// list is a continuation line, because only the attribute lists of a member, an accessor, or a local function are placed by
    /// their scope
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-010")]
    public void AccessorWithAttributedStatementKeepsBlock()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 private int _value;

                                 int Value
                                 {
                                     get
                                     {
                                         [Obsolete]
                                         return _value;
                                     }
                                     set => _value = value;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    private int _value;

                                    int Value
                                    {
                                        get
                                        {
                                            [Obsolete]
                                                return _value;
                                        }
                                        set => _value = value;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an empty enum keeps its braces while the other empty types beside it use the semicolon form
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-017")]
    public void EmptyEnumKeepsItsBraces()
    {
        // Arrange
        const string input = """
                             class Empty
                             {
                             }

                             enum E
                             {
                             }
                             """;
        const string expected = """
                                class Empty;

                                enum E
                                {
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that only the two records are converted under C# 11
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-017")]
    public void OnlyRecordsUseTheSemicolonFormUnderCSharp11()
    {
        // Arrange
        const string input = """
                             class Empty
                             {
                             }

                             struct EmptyStruct
                             {
                             }

                             interface IEmpty
                             {
                             }

                             record EmptyRecord(int Value)
                             {
                             }

                             record struct EmptyRecordStruct
                             {
                             }
                             """;
        const string expected = """
                                class Empty
                                {
                                }

                                struct EmptyStruct
                                {
                                }

                                interface IEmpty
                                {
                                }

                                record EmptyRecord(int Value);

                                record struct EmptyRecordStruct;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, new CSharpParseOptions(LanguageVersion.CSharp11));
    }

    /// <summary>
    /// Verifies the example of FMT-STRUCT-017 for a semicolon behind the closing brace: a multi-line and a one-line empty
    /// body followed by a semicolon, an empty body whose semicolon stands on the next line, and one whose semicolon carries a
    /// comment become one semicolon behind the header, with the comment behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-017")]
    public void EmptyTypeBodyFollowedByASemicolonBecomesOneSemicolon()
    {
        // Arrange
        const string input = """
                             class A
                             {
                             };

                             class B { };

                             class C
                             {
                             }
                             ;

                             class D
                             {
                             }; // note
                             """;
        const string expected = """
                                class A;

                                class B;

                                class C;

                                class D; // note
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the first example of FMT-STRUCT-018: an empty type body with a comment behind its header, a comment inside it,
    /// or a directive inside it keeps its braces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    public void EmptyTypeBodyWithCommentOrDirectiveInsideKeepsItsBraces()
    {
        // Arrange
        const string input = """
                             class Commented // note
                             {
                             }

                             class Inside
                             {
                                 // reserved
                             }

                             class Directive
                             {
                             #if DEBUG
                             #endif
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the second example of FMT-STRUCT-018: a comment between the closing brace and the semicolon behind it does not
    /// keep the braces; the semicolon goes, the body becomes a semicolon, and the comment follows it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    [Requirement("FMT-STRUCT-031")]
    public void CommentBetweenClosingBraceAndSemicolonDoesNotKeepTheBraces()
    {
        // Arrange
        const string input = """
                             class Behind
                             {
                             } /* note */;
                             """;
        const string expected = """
                                class Behind; /* note */
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of enum trailing commas: the comma after the last member is removed, a comment
    /// behind it stays on the last member, and the comma in front of an <c>#if</c> and the comma in front of an
    /// <c>#endif</c> behind an active <c>#else</c> branch are both kept
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-019")]
    public void SpecificationExampleOfEnumTrailingCommasKeepsCommasInFrontOfConditionalDirectives()
    {
        // Arrange
        const string input = """
                             enum Color
                             {
                                 Red,
                                 Green,
                             }

                             enum Size
                             {
                                 Small,
                                 Large, // largest
                             }

                             enum Mode
                             {
                                 A,
                             #if DEBUG
                                 B,
                             #endif
                             }

                             enum Level
                             {
                                 Low,
                             #if DEBUG
                                 Trace,
                             #else
                                 High,
                             #endif
                             }
                             """;
        const string expected = """
                                enum Color
                                {
                                    Red,
                                    Green
                                }

                                enum Size
                                {
                                    Small,
                                    Large // largest
                                }

                                enum Mode
                                {
                                    A,
                                #if DEBUG
                                    B,
                                #endif
                                }

                                enum Level
                                {
                                    Low,
                                #if DEBUG
                                    Trace,
                                #else
                                    High,
                                #endif
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the trailing comma of an object initializer, an anonymous object creation, and a collection
    /// expression is kept, while the one of an array initializer beside them is removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-020")]
    public void ObjectInitializerAnonymousObjectAndCollectionExpressionKeepTheirTrailingComma()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int[] _numbers = new[] { 1, 2, 3, };

                                 Point _point = new Point
                                                {
                                                    X = 1,
                                                    Y = 2,
                                                };

                                 object _anonymous = new
                                                     {
                                                         A = 1,
                                                     };

                                 int[] _expression = [1, 2, 3,];
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int[] _numbers = new[] { 1, 2, 3 };
                                    Point _point = new Point
                                                   {
                                                       X = 1,
                                                       Y = 2,
                                                   };
                                    object _anonymous = new
                                                        {
                                                            A = 1,
                                                        };
                                    int[] _expression = [1, 2, 3,];
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that every generated field repeats the attributes, modifiers, and type in source order and keeps
    /// its own initializer
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-021")]
    public void SplitFieldsRepeatAttributesModifiersAndTypeAndKeepTheirInitializers()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 private int _x, _y = 1, _z;

                                 [NonSerialized]
                                 private static readonly string _a = "a", _b = "b";
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    private int _x;
                                    private int _y = 1;
                                    private int _z;

                                    [NonSerialized]
                                    private static readonly string _a = "a";
                                    [NonSerialized]
                                    private static readonly string _b = "b";
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that combined fields in a struct and a record are split
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-021")]
    public void CombinedStructAndRecordFieldsAreSplit()
    {
        // Arrange
        const string input = """
                             struct S
                             {
                                 private int _a, _b;
                             }

                             record R
                             {
                                 private int _c, _d;
                             }
                             """;
        const string expected = """
                                struct S
                                {
                                    private int _a;
                                    private int _b;
                                }

                                record R
                                {
                                    private int _c;
                                    private int _d;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an event field declaration and a local variable declaration with several declarators are not
    /// split
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-021")]
    public void EventFieldAndLocalDeclarationsAreNotSplit()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 public event EventHandler First, Second;

                                 void M()
                                 {
                                     int a = 1, b = 2;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the leading trivia of a split declaration, here an ordinary comment above it, stays on the first
    /// generated field
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-022")]
    public void LeadingCommentOfSplitDeclarationStaysOnTheFirstField()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 // The coordinates
                                 private int _x, _y;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    // The coordinates
                                    private int _x;
                                    private int _y;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specified example: a conditional group whose <c>#if</c> stands in front of the member and whose <c>#else</c>
    /// stands between the arrow and the semicolon would be split by the conversion, so <c>M</c> keeps its expression body, in
    /// every build
    /// </summary>
    /// <param name="defineDebug">Whether <c>DEBUG</c> is defined</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-024")]
    [DataRow(false, DisplayName = "DEBUG not defined")]
    [DataRow(true, DisplayName = "DEBUG defined")]
    public void ExpressionBodyWhoseConversionWouldSplitAConditionalGroupIsKept(bool defineDebug)
    {
        // Arrange
        const string input = """
                             class C
                             {
                             #if DEBUG
                                 int M() => 1
                             #else
                                 int M() => 0
                             #endif
                                     ;
                             }
                             """;

        var parseOptions = defineDebug ? CSharpParseOptions.Default.WithPreprocessorSymbols("DEBUG") : CSharpParseOptions.Default;

        // Act
        var output = ReihitsuFormatter.FormatSyntaxTree(CSharpSyntaxTree.ParseText(input,
                                                                                   parseOptions,
                                                                                   cancellationToken: TestContext.CancellationToken),
                                                        cancellationToken: TestContext.CancellationToken).Output;
        var method = output.GetRoot(TestContext.CancellationToken).DescendantNodes().OfType<MethodDeclarationSyntax>().Single();

        // Assert
        Assert.IsNotNull(method.ExpressionBody, $"M must keep its expression body:{Environment.NewLine}{output}");
        Assert.IsNull(method.Body, $"M must not be converted:{Environment.NewLine}{output}");
        AssertSecondPassIsStable(input, parseOptions);
    }

    /// <summary>
    /// Verifies that an accessor block whose comment would describe other code after the conversion is kept, while
    /// the accessor whose comment stays next to the same code is converted
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-024")]
    public void AccessorConversionIsAppliedOnlyWhereEachCommentStaysNextToItsCode()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 private int _value;

                                 int Value
                                 {
                                     get
                                     {
                                         // cached
                                         return _value;
                                     }
                                     set
                                     {
                                         _value = value; // store
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    private int _value;

                                    int Value
                                    {
                                        get
                                        {
                                            // cached
                                            return _value;
                                        }
                                        set => _value = value; // store
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}