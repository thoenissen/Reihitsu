using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Design;
using Reihitsu.Analyzer.Rules.Design;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Design;

/// <summary>
/// Test methods for <see cref="RH2005FieldsMustBePrivateAnalyzer"/> and <see cref="RH2005FieldsMustBePrivateCodeFixProvider"/> with a
/// conditional directive inside or next to the field declaration
/// </summary>
[TestClass]
public class RH2005FieldsMustBePrivateConditionalDirectiveTests : BatchCodeFixTestsBase<RH2005FieldsMustBePrivateAnalyzer, RH2005FieldsMustBePrivateCodeFixProvider>
{
    #region Methods

    /// <summary>
    /// Gets the location of a field's name, at which the analyzer reports the field
    /// </summary>
    /// <param name="root">Root of the document</param>
    /// <param name="name">Name of the field</param>
    /// <returns>Location of the field's name</returns>
    private static Location GetFieldNameLocation(SyntaxNode root, string name)
    {
        return root.DescendantNodes()
                   .OfType<VariableDeclaratorSyntax>()
                   .Single(variable => variable.Identifier.ValueText == name)
                   .Identifier
                   .GetLocation();
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the specification example of a further field that only the build with <c>NEVER</c> declares, and that a named
    /// attribute argument sets there: the diagnostic is reported, and no code fix is offered in either build
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-008")]
    public async Task VerifyNoFixIsOfferedWhenAnotherBuildDeclaresAFurtherField(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class MyAttribute : Attribute
                                {
                                    public int {|RH2005:A|}
                                #if NEVER
                                        , B
                                #endif
                                        ;

                                #if NEVER
                                    [My(B = 1)]
                                #endif
                                    public void M()
                                    {
                                    }
                                }
                                """;

        var source = ConvertEndOfLine(testData, endOfLine);

        await VerifyNoCodeFixIsOffered(source);
        await VerifyNoCodeFixIsOffered(source, DocumentationMode.Parse, "NEVER");
    }

    /// <summary>
    /// Verifies the specification example of a field that has another name in the build with <c>NEVER</c>, where code outside
    /// the type reads it: the diagnostic is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-008")]
    public async Task VerifyNoFixIsOfferedWhenAnotherBuildGivesTheFieldAnotherName(string endOfLine)
    {
        const string testData = """
                                public class C
                                {
                                    public int
                                #if NEVER
                                        Value
                                #else
                                        {|RH2005:Other|}
                                #endif
                                        ;
                                }

                                public class User
                                {
                                #if NEVER
                                    public int Read(C c) => c.Value;
                                #endif
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of a second name in active code that belongs to the declaration only in the build
    /// with <c>NEVER</c>: the diagnostic is reported, and no code fix is offered in either build
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-008")]
    public async Task VerifyNoFixIsOfferedWhenOnlyTheCommaInFrontOfAnotherNameIsExcluded(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class MyAttribute : Attribute
                                {
                                    public int {|RH2005:A|}
                                #if NEVER
                                        ,
                                #else
                                        ;

                                    private int
                                #endif
                                        B;

                                #if NEVER
                                    [My(B = 1)]
                                #endif
                                    public void M()
                                    {
                                    }
                                }
                                """;

        var source = ConvertEndOfLine(testData, endOfLine);

        await VerifyNoCodeFixIsOffered(source);
        await VerifyNoCodeFixIsOffered(source, DocumentationMode.Parse, "NEVER");
    }

    /// <summary>
    /// Verifies the specification example of a whole declaration that another build writes behind <c>public</c>, and of a
    /// conditional initializer, with no reference to any of the fields: both are reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-008")]
    public async Task VerifyNoFixIsOfferedForADeclarationBehindPublicAndAConditionalInitializerWithoutReferences(string endOfLine)
    {
        const string testData = """
                                public class C
                                {
                                    public
                                #if NEVER
                                        int First; public
                                #endif
                                        int {|RH2005:Second|};

                                    public int {|RH2005:Third|} =
                                #if NEVER
                                        1;
                                #else
                                        2;
                                #endif
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies a whole declaration that another build writes between two modifiers of the analyzed build, and whose field a
    /// named attribute argument sets there: the diagnostic is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-008")]
    public async Task VerifyNoFixIsOfferedForADeclarationBetweenTwoModifiers(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class MyAttribute : Attribute
                                {
                                    public
                                #if NEVER
                                        int B; public
                                #endif
                                        static int {|RH2005:A|};

                                #if NEVER
                                    [My(B = 1)]
                                #endif
                                    public void M()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies a conditional directive at each place inside the declaration, with no reference to any field: the diagnostic is reported,
    /// and no code fix is offered in either build
    /// </summary>
    /// <param name="declaration">Declaration of the field</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("public\n#if NEVER\n        static\n#endif\n        int {|RH2005:A|};", "\n")]
    [DataRow("public\n#if NEVER\n        static\n#endif\n        int {|RH2005:A|};", "\r\n")]
    [DataRow("public static\n#if NEVER\n        volatile\n#endif\n        int {|RH2005:A|};", "\n")]
    [DataRow("public static\n#if NEVER\n        volatile\n#endif\n        int {|RH2005:A|};", "\r\n")]
    [DataRow("public\n#if NEVER\n        new\n#endif\n        static volatile int {|RH2005:A|};", "\n")]
    [DataRow("public\n#if NEVER\n        new\n#endif\n        static volatile int {|RH2005:A|};", "\r\n")]
    [DataRow("static\n#if NEVER\n        new\n#endif\n        volatile public int {|RH2005:A|};", "\n")]
    [DataRow("static\n#if NEVER\n        new\n#endif\n        volatile public int {|RH2005:A|};", "\r\n")]
    [DataRow("static public int {|RH2005:A|}\n#if NEVER\n        , B\n#endif\n        ;", "\n")]
    [DataRow("static public int {|RH2005:A|}\n#if NEVER\n        , B\n#endif\n        ;", "\r\n")]
    [DataRow("public\n#if NEVER\n        long\n#else\n        int\n#endif\n        {|RH2005:A|};", "\n")]
    [DataRow("public\n#if NEVER\n        long\n#else\n        int\n#endif\n        {|RH2005:A|};", "\r\n")]
    [DataRow("public int\n#if NEVER\n        []\n#endif\n        {|RH2005:A|};", "\n")]
    [DataRow("public int\n#if NEVER\n        []\n#endif\n        {|RH2005:A|};", "\r\n")]
    [DataRow("public int {|RH2005:A|}\n#if NEVER\n        , B\n#endif\n        = 1;", "\n")]
    [DataRow("public int {|RH2005:A|}\n#if NEVER\n        , B\n#endif\n        = 1;", "\r\n")]
    [DataRow("public int {|RH2005:A|},\n#if NEVER\n        B,\n#endif\n        D;", "\n")]
    [DataRow("public int {|RH2005:A|},\n#if NEVER\n        B,\n#endif\n        D;", "\r\n")]
    [DataRow("public int {|RH2005:A|} = 1\n#if NEVER\n        , B = 2\n#endif\n        ;", "\n")]
    [DataRow("public int {|RH2005:A|} = 1\n#if NEVER\n        , B = 2\n#endif\n        ;", "\r\n")]
    [DataRow("public int {|RH2005:A|} = 1\n#if NEVER\n        + 1\n#elif OTHER\n        + 2\n#endif\n        + 3;", "\n")]
    [DataRow("public int {|RH2005:A|} = 1\n#if NEVER\n        + 1\n#elif OTHER\n        + 2\n#endif\n        + 3;", "\r\n")]
    [DataRow("public int[] {|RH2005:A|} =\n    {\n        1,\n#if NEVER\n        2,\n#endif\n        3\n    };", "\n")]
    [DataRow("public int[] {|RH2005:A|} =\n    {\n        1,\n#if NEVER\n        2,\n#endif\n        3\n    };", "\r\n")]
    [DataRow("public Func<int> {|RH2005:A|} = () =>\n    {\n#if NEVER\n        return 1;\n#else\n        return 2;\n#endif\n    };", "\n")]
    [DataRow("public Func<int> {|RH2005:A|} = () =>\n    {\n#if NEVER\n        return 1;\n#else\n        return 2;\n#endif\n    };", "\r\n")]
    [Requirement("RH2005-008")]
    public async Task VerifyNoFixIsOfferedForAConditionalDirectiveAnywhereInsideTheDeclaration(string declaration, string endOfLine)
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    DECLARATION
                                }
                                """;

        var source = ConvertEndOfLine(testData.Replace("DECLARATION", declaration), endOfLine);

        await VerifyNoCodeFixIsOffered(source);
        await VerifyNoCodeFixIsOffered(source, DocumentationMode.Parse, "NEVER");
    }

    /// <summary>
    /// Verifies a conditional group that starts in front of the first modifier or ends behind the semicolon, so the first
    /// directive inside the declaration is an <c>#if</c>, an <c>#elif</c>, an <c>#else</c>, or an <c>#endif</c>: the diagnostic
    /// is reported, and no code fix is offered
    /// </summary>
    /// <param name="declaration">Declaration of the field</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    public int {|RH2005:A|}\n#if !NEVER\n        ;\n#else\n        , B;\n#endif", "\n")]
    [DataRow("    public int {|RH2005:A|}\n#if !NEVER\n        ;\n#else\n        , B;\n#endif", "\r\n")]
    [DataRow("#if !NEVER\n    public int {|RH2005:A|}\n#elif OTHER\n    public int B\n#else\n    public int D\n#endif\n        ;", "\n")]
    [DataRow("#if !NEVER\n    public int {|RH2005:A|}\n#elif OTHER\n    public int B\n#else\n    public int D\n#endif\n        ;", "\r\n")]
    [DataRow("#if !NEVER\n    public int {|RH2005:A|}\n#else\n    public int B\n#endif\n        ;", "\n")]
    [DataRow("#if !NEVER\n    public int {|RH2005:A|}\n#else\n    public int B\n#endif\n        ;", "\r\n")]
    [DataRow("#if !NEVER\n    public\n#endif\n        int {|RH2005:A|};", "\n")]
    [DataRow("#if !NEVER\n    public\n#endif\n        int {|RH2005:A|};", "\r\n")]
    [Requirement("RH2005-008")]
    public async Task VerifyNoFixIsOfferedForAConditionalGroupThatIsOnlyPartlyInsideTheDeclaration(string declaration, string endOfLine)
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                DECLARATION
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData.Replace("DECLARATION", declaration), endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of conditional directives in front of the first modifier and behind the semicolon,
    /// and of a <c>#pragma</c> inside the declaration: the fix is offered, and only the accessibility changes
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-008")]
    public async Task VerifyFixIsOfferedForConditionalDirectivesAroundTheDeclarationAndAPragmaInsideIt(string endOfLine)
    {
        const string testData = """
                                public class C
                                {
                                #if NEVER
                                    static
                                #endif
                                    public int {|RH2005:A|}
                                #pragma warning disable CS0414
                                        = 1;
                                #if NEVER
                                    public int B;
                                #endif
                                }
                                """;

        const string resultData = """
                                  public class C
                                  {
                                  #if NEVER
                                      static
                                  #endif
                                      private int A
                                  #pragma warning disable CS0414
                                          = 1;
                                  #if NEVER
                                      public int B;
                                  #endif
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testData, resultData, endOfLine);
    }

    /// <summary>
    /// Verifies a conditional directive inside or behind the attribute list of the field, in front of its first modifier: the
    /// fix is offered, and only the accessibility changes
    /// </summary>
    /// <param name="attribute">Attribute list and directives in front of the first modifier</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("[Obsolete]\n#if NEVER\n    static\n#endif", "\n")]
    [DataRow("[Obsolete]\n#if NEVER\n    static\n#endif", "\r\n")]
    [DataRow("[Obsolete(\n#if NEVER\n        \"First\"\n#else\n        \"Second\"\n#endif\n    )]", "\n")]
    [DataRow("[Obsolete(\n#if NEVER\n        \"First\"\n#else\n        \"Second\"\n#endif\n    )]", "\r\n")]
    [Requirement("RH2005-008")]
    public async Task VerifyFixIsOfferedForAConditionalDirectiveBetweenTheAttributesAndTheFirstModifier(string attribute, string endOfLine)
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    ATTRIBUTE
                                    public int {|RH2005:A|};
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public class C
                                  {
                                      ATTRIBUTE
                                      private int A;
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testData.Replace("ATTRIBUTE", attribute), resultData.Replace("ATTRIBUTE", attribute), endOfLine);
    }

    /// <summary>
    /// Verifies directives other than conditional ones, and the text of a conditional directive in a literal or a comment,
    /// inside the declaration: the fix is offered, and only the accessibility changes
    /// </summary>
    /// <param name="initializer">Text between the name of the field and the semicolon</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n#region Value\n        = \"1\"\n#endregion\n        ", "\n")]
    [DataRow("\n#region Value\n        = \"1\"\n#endregion\n        ", "\r\n")]
    [DataRow("\n#nullable disable\n        = \"1\"", "\n")]
    [DataRow("\n#nullable disable\n        = \"1\"", "\r\n")]
    [DataRow(" = @\"\n#if NEVER\n#endif\n\"", "\n")]
    [DataRow(" = @\"\n#if NEVER\n#endif\n\"", "\r\n")]
    [DataRow("\n        // #if NEVER\n        = \"1\"", "\n")]
    [DataRow("\n        // #if NEVER\n        = \"1\"", "\r\n")]
    [Requirement("RH2005-008")]
    public async Task VerifyFixIsOfferedForOtherDirectivesAndForDirectiveTextInsideTheDeclaration(string initializer, string endOfLine)
    {
        const string testData = """
                                public class C
                                {
                                    public string {|RH2005:A|}INITIALIZER;
                                }
                                """;

        const string resultData = """
                                  public class C
                                  {
                                      private string AINITIALIZER;
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testData.Replace("INITIALIZER", initializer), resultData.Replace("INITIALIZER", initializer), endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All corrects the fields in front of and behind a field whose declaration holds a conditional
    /// directive, and leaves that field as written and reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-008")]
    [Requirement("SHARED-FIX-002")]
    public async Task VerifyFixAllSkipsTheFieldWithAConditionalDirectiveInsideItsDeclaration(string endOfLine)
    {
        const string testData = """
                                public class C
                                {
                                    public int {|RH2005:First|};

                                    public int {|RH2005:Middle|} =
                                #if NEVER
                                        1;
                                #else
                                        2;
                                #endif

                                    public int {|RH2005:Last|};
                                }
                                """;

        const string resultData = """
                                  public class C
                                  {
                                      private int First;

                                      public int {|RH2005:Middle|} =
                                  #if NEVER
                                          1;
                                  #else
                                          2;
                                  #endif

                                      private int Last;
                                  }
                                  """;

        var source = ConvertEndOfLine(testData, endOfLine);
        var fixedSource = ConvertEndOfLine(resultData, endOfLine);

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 2;
                         test.NumberOfFixAllIterations = 1;
                     });

        // The withheld diagnostic stands between the corrected ones, so each single fix is applied at its own field
        var singleFixesResult = await ApplyCodeFixesAtInOrderAsync(RemoveMarkup(source),
                                                                   RH2005FieldsMustBePrivateAnalyzer.DiagnosticId,
                                                                   static root => GetFieldNameLocation(root, "First"),
                                                                   static root => GetFieldNameLocation(root, "Last"));

        Assert.AreEqual(RemoveMarkup(fixedSource), singleFixesResult);

        await VerifyNoCodeFixIsOffered(fixedSource);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                public class C
                                {
                                    public int {|#0:First|};

                                #if NEVER
                                    public int Excluded;
                                #endif

                                    public int {|#1:Second|};
                                }
                                """;

        const string resultData = """
                                  public class C
                                  {
                                      private int First;

                                  #if NEVER
                                      public int Excluded;
                                  #endif

                                      private int Second;
                                  }
                                  """;

        return new FixAllScenario(testData, resultData, Diagnostics(RH2005FieldsMustBePrivateAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}