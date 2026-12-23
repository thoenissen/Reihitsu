using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Design;
using Reihitsu.Analyzer.Rules.Design;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Design;

/// <summary>
/// Test methods for <see cref="RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer"/> on properties that use the
/// <see langword="field"/> keyword: which accessors add no logic, which keep the property from being reported, the
/// <c>partial</c> exemption, and the withheld fix
/// </summary>
[TestClass]
public class RH2001PrivateAutoPropertiesShouldNotBeUsedFieldKeywordTests : BatchCodeFixTestsBase<RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer, RH2001PrivateAutoPropertiesShouldNotBeUsedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example of properties whose accessors only read and write <see langword="field"/>: each
    /// is reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    [Requirement("RH2001-014")]
    public async Task VerifySpecificationExampleOfPropertiesWithoutLogicIsReportedWithoutFix()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Other|} { get => field; }

                                    private int {|RH2001:Plain|} => field;

                                    private int {|RH2001:Mixed|} { get; set => field = value; }

                                    private int {|RH2001:Blocks|}
                                    {
                                        get
                                        {
                                            return field;
                                        }
                                        set
                                        {
                                            field = value;
                                        }
                                    }

                                    private string {|RH2001:Name|} { get => field; init => field = value; } = "";
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies the specification example of properties with accessors that have logic of their own: none is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifySpecificationExampleOfPropertiesWithLogicIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    private int _other;

                                    private int Value { get => field; set => field = value * 2; }

                                    private string Text { get => field ?? ""; set; }

                                    private int Ignored { get; set { } }

                                    private int Guarded
                                    {
                                        get => field;
                                        set
                                        {
                                            if (value > 0)
                                            {
                                                field = value;
                                            }
                                        }
                                    }

                                    private int Shared { get => field + _other; set => field = value; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example of <see langword="field"/> or <see langword="value"/> in parentheses or behind
    /// the null-forgiving operator: none is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifySpecificationExampleOfOtherFormsIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    private int Wrapped { get => (field); set => field = (value); }

                                    private string Forgiven { get => field!; set => field = value; } = "";
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example of the setter's parameter written <c>@value</c> or with a Unicode escape: both
    /// properties are reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    [Requirement("RH2001-014")]
    [Requirement("SHARED-DIAG-002")]
    public async Task VerifySpecificationExampleOfTheEscapedSetterParameterIsReportedWithoutFix()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Escaped|} { get => field; set => field = @value; }

                                    private int {|RH2001:Unicode|} { get => field; set { field = \u0076alue; } }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that the setter's parameter written <c>@value</c> counts as <see langword="value"/> in the expression and
    /// block bodies of <see langword="set"/> and <see langword="init"/> accessors: every property is reported, and no
    /// code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    [Requirement("SHARED-DIAG-002")]
    public async Task VerifyVerbatimSetterParameterIsReportedInEveryAccessorBody()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:SetExpression|} { get => field; set => field = @value; }

                                    private int {|RH2001:SetBlock|} { get; set { field = @value; } }

                                    private int {|RH2001:InitExpression|} { get => field; init => field = @value; }

                                    private int {|RH2001:InitBlock|} { get; init { field = @value; } }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that the setter's parameter written with a Unicode escape for its first letter counts as
    /// <see langword="value"/> in the expression and block bodies of <see langword="set"/> and <see langword="init"/>
    /// accessors: every property is reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    [Requirement("SHARED-DIAG-002")]
    public async Task VerifyUnicodeEscapedSetterParameterIsReportedInEveryAccessorBody()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:SetExpression|} { get => field; set => field = \u0076alue; }

                                    private int {|RH2001:SetBlock|} { get; set { field = \u0076alue; } }

                                    private int {|RH2001:InitExpression|} { get => field; init => field = \u0076alue; }

                                    private int {|RH2001:InitBlock|} { get; init { field = \u0076alue; } }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies the other spellings of the setter's parameter: an escape inside the name, the eight-digit escape, and
    /// <c>@</c> together with an escape all count as <see langword="value"/> in <see langword="set"/> and
    /// <see langword="init"/> accessors with an expression or a block body: every property is reported, and no code fix
    /// is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    [Requirement("SHARED-DIAG-002")]
    public async Task VerifyOtherSpellingsOfTheSetterParameterAreReported()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:InnerEscape|} { get => field; set => field = v\u0061lue; }

                                    private int {|RH2001:LongEscape|} { get; set { field = \U00000076alue; } }

                                    private int {|RH2001:VerbatimAndEscape|} { get => field; init => field = @\u0076alue; }

                                    private int {|RH2001:EveryLetterEscaped|} { get; init { field = \u0076\u0061\u006C\u0075\u0065; } }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that the setter's parameter written <c>@value</c> or with a Unicode escape does not hide logic: an
    /// operator on it, parentheses around it, and the null-forgiving operator behind it keep the property from being
    /// reported, in <see langword="set"/> and <see langword="init"/> accessors with an expression or a block body
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifyEscapedSetterParameterWithLogicOrInAnotherFormIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    private int VerbatimOperator { get => field; set => field = @value * 2; }

                                    private int UnicodeOperator { get; set { field = \u0076alue + 1; } }

                                    private int VerbatimParentheses { get => field; init => field = (@value); }

                                    private string UnicodeForgiven { get; init { field = \u0076alue!; } } = "";
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a setter that assigns a member named <c>value</c>, reached through <c>this</c>, is not the setter's
    /// parameter and adds logic: the property is not reported, written <c>value</c>, <c>@value</c>, or with a Unicode
    /// escape
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifySetterAssigningAMemberNamedValueIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    private int value;

                                    private int Plain { get => field; set => field = this.value; }

                                    private int Verbatim { get => field; set => field = this.@value; }

                                    private int Unicode { get; init { field = this.\u0076alue; } }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example of the withheld fix: a property with an accessor body and an expression-bodied
    /// property are reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-014")]
    public async Task VerifySpecificationExampleOfTheWithheldFixIsReportedWithoutFix()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Value|} { get; set => field = value; }

                                    private int {|RH2001:Plain|} => field;

                                    int Read() => Value + Plain;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that a property whose getter and setter are both expression bodies that only read and write
    /// <see langword="field"/> is reported, and that no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    [Requirement("RH2001-014")]
    public async Task VerifyExpressionBodiedGetterAndSetterWithoutLogicAreReported()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Value|} { get => field; set => field = value; }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that a getter without logic next to a setter without a body is reported, the getter written as an
    /// expression body and as a block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifyGetterWithoutLogicNextToBodilessSetterIsReported()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Expression|} { get => field; set; }

                                    private int {|RH2001:Block|} { get { return field; } set; }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that a get-only property whose getter is a block holding only <c>return field;</c> is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifyGetOnlyBlockGetterWithoutLogicIsReported()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Value|} { get { return field; } }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that a block setter holding only <c>field = value;</c> next to a bodiless getter is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifyBlockSetterWithoutLogicNextToBodilessGetterIsReported()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Value|} { get; set { field = value; } }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that an <see langword="init"/> accessor without logic is reported, written as an expression body and as a
    /// block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifyInitAccessorWithoutLogicIsReported()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Expression|} { get; init => field = value; }

                                    private int {|RH2001:Block|} { get => field; init { field = value; } }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that a set-only property whose setter only writes <see langword="field"/> is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifySetOnlyPropertyWithoutLogicIsReported()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Value|} { set => field = value; }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that properties without logic are reported when written across several lines: a property expression body
    /// on its own line and accessor expression bodies on their own lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifyMultiLinePropertiesWithoutLogicAreReported()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Plain|}
                                        => field;

                                    private int {|RH2001:Value|}
                                    {
                                        get
                                            => field;
                                        set
                                            => field = value;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that a property without logic is reported when it is static, private by default, or has an initializer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifyStaticImplicitlyPrivateAndInitializedPropertiesWithoutLogicAreReported()
    {
        const string testData = """
                                class C
                                {
                                    private static int {|RH2001:Shared|} { get => field; set => field = value; }

                                    int {|RH2001:Implicit|} { get => field; set => field = value; }

                                    private int {|RH2001:Initialized|} { get => field; set => field = value; } = 1;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that a property without logic is reported in every kind of type that can declare it: a class, a struct, a
    /// record, a record struct, an interface, and a nested type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifyPropertiesWithoutLogicAreReportedInEveryKindOfType()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:InClass|} { get => field; set => field = value; }

                                    class Nested
                                    {
                                        private int {|RH2001:InNested|} { get => field; set => field = value; }
                                    }
                                }

                                struct S
                                {
                                    private int {|RH2001:InStruct|} { get => field; set => field = value; }
                                }

                                record R
                                {
                                    private int {|RH2001:InRecord|} { get => field; set => field = value; }
                                }

                                record struct RS
                                {
                                    private int {|RH2001:InRecordStruct|} { get => field; set => field = value; }
                                }

                                interface I
                                {
                                    private static int {|RH2001:InInterface|} { get => field; set => field = value; }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that a <see langword="readonly"/> modifier on a getter without logic is not logic: the property is
    /// reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifyReadonlyGetterWithoutLogicIsReported()
    {
        const string testData = """
                                struct S
                                {
                                    private int {|RH2001:Value|} { readonly get => field; set => field = value; }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that a comment in an accessor body is not logic, whether it is a <c>/* */</c> or a <c>/** */</c> comment
    /// inside an expression body, a <c>//</c> comment on a line of its own in a block, or an end-of-line comment behind
    /// the statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifyCommentsInAccessorBodiesAreNotLogic()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Inline|} { get => /* reads */ field; set => field = /* writes */ value; }

                                    private int {|RH2001:Documentation|} { get => /** reads */ field; set; }

                                    private int {|RH2001:OwnLine|}
                                    {
                                        get
                                        {
                                            // reads
                                            return field;
                                        }
                                        set
                                        {
                                            // writes
                                            field = value;
                                        }
                                    }

                                    private int {|RH2001:EndOfLine|}
                                    {
                                        get
                                        {
                                            return field; // reads
                                        }
                                        set
                                        {
                                            field = value; // writes
                                        }
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> directive inside a getter block without logic does not keep the property from being
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyPragmaInsideAccessorBodyWithoutLogicIsReported()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Value|}
                                    {
                                        get
                                        {
                                #pragma warning disable CS0162
                                            return field;
                                #pragma warning restore CS0162
                                        }
                                        set => field = value;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that an <c>#if false</c> block with disabled text inside a getter block without logic does not keep the
    /// property from being reported: the excluded code counts as absent
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyDisabledTextInsideAccessorBodyWithoutLogicIsReported()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Value|}
                                    {
                                        get
                                        {
                                #if false
                                            field++;
                                #endif
                                            return field;
                                        }
                                        set => field = value;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that a getter whose conditional branches return <see langword="field"/> in one build and add logic in the
    /// other is reported in the build that compiles only <c>return field;</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyConditionalAccessorBodyIsReportedInTheBuildWithoutLogic()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:Value|}
                                    {
                                        get
                                        {
                                #if DEBUG
                                            return field;
                                #else
                                            return field + 1;
                                #endif
                                        }
                                        set => field = value;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData, DocumentationMode.Parse, "DEBUG");
    }

    /// <summary>
    /// Verifies that a getter whose conditional branches return <see langword="field"/> in one build and add logic in the
    /// other is not reported in the build that compiles the logic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyConditionalAccessorBodyIsNotReportedInTheBuildWithLogic()
    {
        const string testData = """
                                class C
                                {
                                    private int Value
                                    {
                                        get
                                        {
                                #if DEBUG
                                            return field;
                                #else
                                            return field + 1;
                                #endif
                                        }
                                        set => field = value;
                                    }
                                }
                                """;

        await VerifyWithPreprocessorSymbols(testData);
    }

    /// <summary>
    /// Verifies that a getter or a property expression body that is anything else than the <see langword="field"/>
    /// keyword keeps the property from being reported: an operator, a call, another member, and a lambda that reads
    /// <see langword="field"/>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifyGetterExpressionsOtherThanFieldAreNotReported()
    {
        const string testData = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    private int _other;

                                    private static int Run(Func<int> function) => function();

                                    private int Sum { get => field + 1; set => field = value; }

                                    private string Called { get => field.Trim(); set => field = value; } = "";

                                    private int Another { get => _other; set => field = value; }

                                    private int Lambda { get => Run(() => field); set => field = value; }

                                    private List<int> Lazy => field ??= new List<int>();

                                    private int Parenthesized => (field);
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a getter or setter block that holds anything else than the one statement of RH2001-013 keeps the
    /// property from being reported: a second statement, a nested block, and an empty block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifyAccessorBlocksOtherThanOneStatementAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                    private int TwoGetterStatements
                                    {
                                        get
                                        {
                                            var current = field;
                                            return current;
                                        }
                                        set => field = value;
                                    }

                                    private int NestedGetterBlock
                                    {
                                        get
                                        {
                                            {
                                                return field;
                                            }
                                        }
                                        set => field = value;
                                    }

                                    private int TwoSetterStatements
                                    {
                                        get => field;
                                        set
                                        {
                                            field = value;
                                            return;
                                        }
                                    }

                                    private int NestedSetterBlock
                                    {
                                        get => field;
                                        set
                                        {
                                            {
                                                field = value;
                                            }
                                        }
                                    }

                                    private int EmptySetterBlock { get => field; set { } }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a setter or <see langword="init"/> accessor that is anything else than <c>field = value</c> keeps the
    /// property from being reported: a compound assignment, another value, another target, <see langword="value"/>
    /// behind the null-forgiving operator, and an <see langword="init"/> accessor with an operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifySetterExpressionsOtherThanFieldAssignedValueAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                    private int _other;

                                    private int Compound { get => field; set => field += value; }

                                    private int OtherValue { get => field; set => field = _other; }

                                    private int OtherTarget { get => field; set => _other = value; }

                                    private string Forgiven { get => field; set => field = value!; } = "";

                                    private int Initialized { get => field; init => field = value * 2; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an accessor with logic keeps the property from being reported wherever it stands: written first or
    /// second, and next to an accessor without a body
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifyAccessorWithLogicIsNotReportedInEveryPosition()
    {
        const string testData = """
                                class C
                                {
                                    private int SetterFirst { set => field = value * 2; get => field; }

                                    private int GetterFirst { get => field * 2; set => field = value; }

                                    private int BodilessGetter { get; set => field = value * 2; }

                                    private int BodilessSetter { get => field * 2; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a getter that reads a member named <c>field</c>, through <c>@field</c> or <c>this.field</c>, adds
    /// logic: the property is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifyGetterReadingAMemberNamedFieldIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    private int field;

                                    private int Escaped { get => @field; set => field = value; }

                                    private int Qualified { get => this.field; set => field = value; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that, under C# 13, where <c>field</c> is an identifier and the property has no backing field, a property
    /// whose accessors read and write a member named <c>field</c> is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    public async Task VerifyFieldIdentifierUnderCSharp13IsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    private int field;

                                    private int Value { get => field; set => field = value; }
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp13)));
    }

    /// <summary>
    /// Verifies that, under C# 14, the same property next to a member named <c>field</c> uses the <see langword="field"/>
    /// keyword and is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-013")]
    public async Task VerifyFieldKeywordNextToAMemberNamedFieldIsReported()
    {
        const string testData = """
                                class C
                                {
                                    private int field;

                                    private int {|RH2001:Value|} { get => field; set => field = value; }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData, LanguageVersion.CSharp14);
    }

    /// <summary>
    /// Verifies that properties that use the <see langword="field"/> keyword without logic are not reported when they are
    /// not private or implement an interface member explicitly, and that an extern property without a backing field is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    public async Task VerifyNonPrivateExplicitAndExternPropertiesAreNotReported()
    {
        const string testData = """
                                interface I
                                {
                                    int X { get; set; }
                                }

                                class C : I
                                {
                                    public int Visible { get => field; set => field = value; }

                                    protected int Derived { get => field; set => field = value; }

                                    internal int Assembly { get => field; set => field = value; }

                                    private protected int Narrow { get => field; set => field = value; }

                                    int I.X { get => field; set => field = value; }

                                    private static extern int External { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example of <c>partial</c> properties: neither the one without logic nor the one with
    /// logic is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    public async Task VerifySpecificationExampleOfPartialPropertiesIsNotReported()
    {
        const string testData = """
                                partial class C
                                {
                                    private partial int Value { get; set; }

                                    private partial int Value { get => field; set => field = value; }

                                    private partial int Doubled { get; set; }

                                    private partial int Doubled { get => field; set => field = value * 2; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a <c>partial</c> property without logic is not reported when its two parts stand in two documents
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    public async Task VerifyPartialPropertyInTwoDocumentsIsNotReported()
    {
        const string testData = """
                                partial class C
                                {
                                    private partial int Value { get; set; }
                                }
                                """;

        const string otherData = """
                                 partial class C
                                 {
                                     private partial int Value { get => field; set => field = value; }
                                 }
                                 """;

        await Verify(testData, test => test.TestState.Sources.Add(("/0/Test1.cs", otherData)));
    }

    /// <summary>
    /// Verifies that a <c>partial</c> property is not reported when an attribute list stands on its defining part, on its
    /// implementing part, or on an accessor of its defining part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    public async Task VerifyAttributedPartialPropertiesAreNotReported()
    {
        const string testData = """
                                using System;
                                using System.Diagnostics.CodeAnalysis;

                                partial class C
                                {
                                    [Obsolete]
                                    private partial int OnDefinition { get; set; }

                                    private partial int OnDefinition { get => field; set => field = value; }

                                    private partial int OnImplementation { get; set; }

                                    [Obsolete]
                                    private partial int OnImplementation { get => field; set => field = value; }

                                    private partial int OnAccessor { [ExcludeFromCodeCoverage] get; set; }

                                    private partial int OnAccessor { get => field; set => field = value; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the <c>partial</c> modifier of the containing type does not exempt a property that is not itself
    /// <c>partial</c>: next to an exempt <c>partial</c> property, a property without logic is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    [Requirement("RH2001-013")]
    public async Task VerifyPropertyOfAPartialTypeIsReportedNextToAPartialProperty()
    {
        const string testData = """
                                partial class C
                                {
                                    private partial int Exempt { get; set; }

                                    private partial int Exempt { get => field; set => field = value; }

                                    private int {|RH2001:Reported|} { get => field; set => field = value; }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that Fix All replaces the auto-implemented properties and leaves a property whose accessors only read and
    /// write <see langword="field"/> reported without a fix, and a property with logic unreported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-014")]
    [Requirement("SHARED-FIX-002")]
    public async Task VerifyFixAllSkipsThePropertiesWithAnAccessorBody()
    {
        const string testData = """
                                class C
                                {
                                    private int {|RH2001:First|} { get; set; }

                                    private int {|RH2001:Kept|} { get => field; set => field = value; }

                                    private int Logic { get => field; set => field = value * 2; }

                                    private int {|RH2001:Second|} { get; set; }

                                    int Read() => First + Kept + Logic + Second;
                                }
                                """;

        const string resultData = """
                                  class C
                                  {
                                      private int _first;

                                      private int {|RH2001:Kept|} { get => field; set => field = value; }

                                      private int Logic { get => field; set => field = value * 2; }

                                      private int _second;

                                      int Read() => _first + Kept + Logic + _second;
                                  }
                                  """;

        await Verify(testData,
                     resultData,
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    private int {|#0:Alpha|} { get; set; }

                                    private int Logic { get => field; set => field = value * 2; }

                                    private int {|#1:Beta|} { get; set; }

                                    int Sum() => Alpha + Logic + Beta;
                                }
                                """;

        const string resultData = """
                                  class C
                                  {
                                      private int _alpha;

                                      private int Logic { get => field; set => field = value * 2; }

                                      private int _beta;

                                      int Sum() => _alpha + Logic + _beta;
                                  }
                                  """;

        return new FixAllScenario(testData,
                                  resultData,
                                  Diagnostics(RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}