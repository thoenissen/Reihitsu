using System;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for the places in which <see cref="RH7303DoNotPlaceRegionsWithinElementsAnalyzer"/> reports a region directive, and for the regions
/// <see cref="RH7303DoNotPlaceRegionsWithinElementsCodeFixProvider"/> removes there
/// </summary>
[TestClass]
public class RH7303DoNotPlaceRegionsWithinElementsPlacementTests : BatchCodeFixTestsBase<RH7303DoNotPlaceRegionsWithinElementsAnalyzer, RH7303DoNotPlaceRegionsWithinElementsCodeFixProvider>
{
    #region Methods

    /// <summary>
    /// Writes the region directives a source names by placeholders, each on a line of its own
    /// </summary>
    /// <param name="source">Source with the placeholders <c>[R]</c>, <c>[E]</c>, <c>[r]</c>, and <c>[e]</c></param>
    /// <param name="endOfLine">Line break of the result</param>
    /// <returns>The source with markup for every reported directive</returns>
    private static string WriteDirectives(string source, string endOfLine)
    {
        return ConvertEndOfLine(source.Replace("[R]", "\n{|RH7303:#region R|}\n")
                                      .Replace("[E]", "\n{|RH7303:#endregion|}\n")
                                      .Replace("[r]", "\n#region R\n")
                                      .Replace("[e]", "\n#endregion\n")
                                      .TrimStart('\n'),
                                endOfLine);
    }

    /// <summary>
    /// Verifies, under each line ending, that both directives of a region are reported and that the fix removes their two
    /// lines and leaves every other line as written, without a line break at the end of the file
    /// </summary>
    /// <param name="source">Source with the placeholders <c>[R]</c> and <c>[E]</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyRegionIsReportedAndRemoved(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var testData = WriteDirectives(source, endOfLine);
            var fixedData = ConvertEndOfLine(source.Replace("[R]", "\n").Replace("[E]", "\n").Trim('\n'), endOfLine);

            await Verify(testData,
                         fixedData,
                         static test =>
                                {
                                    // An extern alias without a reference is a compiler error, which the markup of both states names
                                    test.FixedState.MarkupHandling = MarkupMode.Allow;
                                    test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                                });

            Assert.AreEqual(RemoveMarkup(fixedData), await ApplyCodeFixAsync(RemoveMarkup(testData)));
        }
    }

    /// <summary>
    /// Writes a method body into a class, with markup for the region directives it names by placeholders
    /// </summary>
    /// <param name="body">Lines of the body with the placeholders <c>[R]</c> and <c>[E]</c></param>
    /// <returns>The source with markup for every reported directive</returns>
    private static string WriteMethodBody(string body)
    {
        return $"class C\n{{\n    void M()\n    {{\n{body}    }}\n}}".Replace("[R]", "{|RH7303:#region R|}")
                                                                     .Replace("[E]", "{|RH7303:#endregion|}");
    }

    /// <summary>
    /// Gets the location of the only occurrence of a text
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="text">Text to find</param>
    /// <returns>The location of the text</returns>
    private static Location GetLocation(SyntaxNode root, string text)
    {
        return Location.Create(root.SyntaxTree, new TextSpan(root.ToFullString().IndexOf(text, StringComparison.Ordinal), text.Length));
    }

    /// <summary>
    /// Verifies that no fix is offered for the given lines around the <c>#endregion</c>, under LF and CRLF
    /// </summary>
    /// <param name="above">Lines between the enclosed statement and the <c>#endregion</c></param>
    /// <param name="below">Lines below the <c>#endregion</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoFixIsOfferedAboveTheEndRegion(string above, string below)
    {
        var source = $"class C\n{{\n    void M()\n    {{\n        M();\n        {{|RH7303:#region Work|}}\n        M();\n{above}        {{|RH7303:#endregion|}}\n{below}    }}\n}}";

        await VerifyNoCodeFixIsOffered(source);
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\r\n"));
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the specification example: region directives in a base list, a collection expression, constructor-initializer
    /// arguments, an accessor list, an expression body, between attribute lists, in attribute arguments, a parameter list, a
    /// parameter default, a body, a constraint, and an enum value are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-005")]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-003")]
    public async Task RegionDirectivesInEveryPlaceInsideAnElementOfTheExampleAreReported()
    {
        const string testData = """
                                using System;
                                using System.ComponentModel;

                                interface IA
                                {
                                }

                                interface IB
                                {
                                }

                                class A(int value)
                                {
                                    public int Value => value;
                                }

                                class C : A,
                                          IA,
                                          {|RH7303:#region Interfaces|}
                                          IB
                                          {|RH7303:#endregion|}
                                {
                                    int[] _values =
                                    [
                                        {|RH7303:#region Values|}
                                        1,
                                        2
                                        {|RH7303:#endregion|}
                                    ];

                                    C(int a)
                                        : base(
                                            {|RH7303:#region Arguments|}
                                            a
                                            {|RH7303:#endregion|}
                                            )
                                    {
                                    }

                                    int P
                                    {
                                        {|RH7303:#region Accessors|}
                                        get { return 1; }
                                        {|RH7303:#endregion|}
                                    }

                                    int F() =>
                                        {|RH7303:#region Result|}
                                        1
                                        {|RH7303:#endregion|}
                                        ;

                                    [Obsolete]
                                    {|RH7303:#region Attributes|}
                                    [Description(
                                        {|RH7303:#region Text|}
                                        "x"
                                        {|RH7303:#endregion|}
                                        )]
                                    {|RH7303:#endregion|}
                                    void M(int a,
                                           {|RH7303:#region Optional|}
                                           int b =
                                               {|RH7303:#region Default|}
                                               1
                                               {|RH7303:#endregion|}
                                           {|RH7303:#endregion|}
                                           )
                                    {
                                        {|RH7303:#region Work|}
                                        M(a, b);
                                        {|RH7303:#endregion|}
                                    }
                                }

                                class D<T>
                                    {|RH7303:#region Constraints|}
                                    where T : class
                                    {|RH7303:#endregion|}
                                {
                                }

                                enum E
                                {
                                    A =
                                        {|RH7303:#region Value|}
                                        1
                                        {|RH7303:#endregion|}
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: region directives around usings, namespaces, types, and members, above the attribute
    /// list of a member, and between an enum member and its comma are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-005")]
    [Requirement("RH7303-002")]
    public async Task RegionDirectivesInEveryPlaceBetweenDeclarationsOfTheExampleAreNotReported()
    {
        const string testData = """
                                #region Usings
                                using System;
                                #endregion

                                #region Types
                                namespace N
                                {
                                    #region Classes
                                    class C
                                    {
                                        #region Fields
                                        int _a;
                                        #endregion

                                        #region Methods
                                        [Obsolete]
                                        void M()
                                        {
                                        }
                                        #endregion
                                    }
                                    #endregion

                                    enum E
                                    {
                                        #region Values
                                        A
                                        #endregion
                                        ,
                                        B
                                    }

                                    static class X
                                    {
                                        extension(int value)
                                        {
                                            #region Methods
                                            public int Twice() => value * 2;
                                            #endregion
                                        }
                                    }
                                }
                                #endregion
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that both directives of a region behind the first and in front of the last token of a field, an event, or an enum
    /// member are reported, and that the fix removes both lines and nothing else
    /// </summary>
    /// <param name="source">Source in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c> line, and <c>[r]</c> and <c>[e]</c> for one that is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C\n{\n    int[R] _a[E];\n}", DisplayName = "Field")]
    [DataRow("class C\n{\n    int _a = 1,[R] _b = 2[E];\n}", DisplayName = "Second declarator of a field")]
    [DataRow("class C\n{\n    private[R] static[E] int _a;\n}", DisplayName = "Between the modifiers of a field")]
    [DataRow("class C\n{\n    [System.Obsolete][R] [System.CLSCompliant(false)][E] int _a;\n}", DisplayName = "Between the attribute lists of a field")]
    [DataRow("class C\n{\n    event[R] System.Action E[E];\n}", DisplayName = "Event field")]
    [DataRow("class C\n{\n    event[R] System.Action E { add { } remove { } [E]}\n}", DisplayName = "Event with accessors")]
    [DataRow("enum E\n{\n    A[R] =[E] 1,\n    B\n}", DisplayName = "Enum member")]
    [Requirement("SHARED-TYPEREGION-005")]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-004")]
    public async Task RegionInsideAFieldAnEventOrAnEnumMemberIsReportedAndRemoved(string source)
    {
        await VerifyRegionIsReportedAndRemoved(source);
    }

    /// <summary>
    /// Verifies that both directives of a region behind the first and in front of the last token of a property or a member with a
    /// parameter list, or in front of its opening brace, are reported, and that the fix removes both lines and nothing else
    /// </summary>
    /// <param name="source">Source in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c> line, and <c>[r]</c> and <c>[e]</c> for one that is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C\n{\n    int[R] P { get; set; [E]}\n}", DisplayName = "Property")]
    [DataRow("class C\n{\n    int P { get; } =[R] 1[E];\n}", DisplayName = "Property initializer")]
    [DataRow("class C\n{\n    int[R] this[int i] => i[E];\n}", DisplayName = "Indexer")]
    [DataRow("class C\n{\n    void[R] M() { [E]}\n}", DisplayName = "Method with a body")]
    [DataRow("interface I\n{\n    void[R] M()[E];\n}", DisplayName = "Method without a body")]
    [DataRow("class C\n{\n    void M()[R] [E]{ }\n}", DisplayName = "Method in front of its body")]
    [DataRow("class C\n{\n    C[R]() { [E]}\n}", DisplayName = "Constructor")]
    [DataRow("class C\n{\n    ~[R]C() { [E]}\n}", DisplayName = "Finalizer")]
    [DataRow("class C\n{\n    public[R] static C operator +(C a, C b) => a[E];\n}", DisplayName = "Operator")]
    [DataRow("class C\n{\n    public[R] static implicit operator int(C a) => 1[E];\n}", DisplayName = "Conversion operator")]
    [Requirement("SHARED-TYPEREGION-005")]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-004")]
    public async Task RegionInsideAPropertyAMethodOrAnOperatorIsReportedAndRemoved(string source)
    {
        await VerifyRegionIsReportedAndRemoved(source);
    }

    /// <summary>
    /// Verifies that both directives of a region behind the first and in front of the last token of a using directive, an extern
    /// alias directive, or an attribute list of the file are reported, and that the fix removes both lines and nothing else
    /// </summary>
    /// <param name="source">Source in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c> line, and <c>[r]</c> and <c>[e]</c> for one that is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("using[R] System[E];", DisplayName = "Using directive")]
    [DataRow("global[R] using System[E];", DisplayName = "Global using directive")]
    [DataRow("using[R] A = System.Int32[E];", DisplayName = "Using alias")]
    [DataRow("namespace N\n{\n    using[R] System[E];\n}", DisplayName = "Using directive of a namespace")]
    [DataRow("extern[R] alias {|CS0430:A|}[E];", DisplayName = "Extern alias directive")]
    [DataRow("[assembly:[R] System.CLSCompliant(false)[E]]", DisplayName = "Attribute list of the file")]
    [Requirement("SHARED-TYPEREGION-005")]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-004")]
    public async Task RegionInsideAUsingDirectiveOrAnAttributeListOfTheFileIsReportedAndRemoved(string source)
    {
        await VerifyRegionIsReportedAndRemoved(source);
    }

    /// <summary>
    /// Verifies that both directives of a region behind the first and in front of the last token of the header of a class are
    /// reported, and that the fix removes both lines and nothing else
    /// </summary>
    /// <param name="source">Source in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c> line, and <c>[r]</c> and <c>[e]</c> for one that is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class[R] C[E]\n{\n}", DisplayName = "Header of a class")]
    [DataRow("class[R] C[E];", DisplayName = "Class without a body")]
    [DataRow("[System.Obsolete][R] class C[E]\n{\n}", DisplayName = "Attributes of a class")]
    [DataRow("class C<[R]T[E]>\n{\n}", DisplayName = "Type parameters of a class")]
    [DataRow("class C([R]int a[E])\n{\n    int B => a;\n}", DisplayName = "Primary-constructor parameters of a class")]
    [Requirement("SHARED-TYPEREGION-005")]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-004")]
    public async Task RegionInsideTheHeaderOfAClassIsReportedAndRemoved(string source)
    {
        await VerifyRegionIsReportedAndRemoved(source);
    }

    /// <summary>
    /// Verifies that both directives of a region behind the first and in front of the last token of the header of a type other than
    /// a class, or of a delegate, are reported, and that the fix removes both lines and nothing else
    /// </summary>
    /// <param name="source">Source in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c> line, and <c>[r]</c> and <c>[e]</c> for one that is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("delegate[R] void D()[E];", DisplayName = "Delegate")]
    [DataRow("struct[R] S[E]\n{\n}", DisplayName = "Header of a struct")]
    [DataRow("interface[R] I[E]\n{\n}", DisplayName = "Header of an interface")]
    [DataRow("record[R] R[E];", DisplayName = "Header of a record")]
    [DataRow("record[R] struct R[E];", DisplayName = "Header of a record struct")]
    [DataRow("union[R] U(int, string)[E];", DisplayName = "Header of a union")]
    [DataRow("enum E :[R] byte[E]\n{\n    A\n}", DisplayName = "Header of an enum")]
    [Requirement("SHARED-TYPEREGION-005")]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-004")]
    public async Task RegionInsideTheHeaderOfAnotherTypeIsReportedAndRemoved(string source)
    {
        await VerifyRegionIsReportedAndRemoved(source);
    }

    /// <summary>
    /// Verifies that both directives of a region behind the first and in front of the last token of the header of an extension
    /// block, or in front of its opening brace, of a method of one, or of the header of a namespace are reported, and that the fix
    /// removes both lines and nothing else
    /// </summary>
    /// <param name="source">Source in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c> line, and <c>[r]</c> and <c>[e]</c> for one that is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("static class X\n{\n    extension(int value)\n    {\n        public[R] int Twice() => value * 2[E];\n    }\n}", DisplayName = "Method of an extension block")]
    [DataRow("static class X\n{\n    extension([R]int value[E])\n    {\n    }\n}", DisplayName = "Header of an extension block")]
    [DataRow("static class X\n{\n    extension(int value)[R] [E]{\n    }\n}", DisplayName = "Header of an extension block in front of its opening brace")]
    [DataRow("namespace[R] N[E]\n{\n}", DisplayName = "Header of a namespace")]
    [DataRow("namespace[R] N[E];", DisplayName = "File-scoped namespace")]
    [Requirement("SHARED-TYPEREGION-005")]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-004")]
    public async Task RegionInsideAnExtensionBlockOrTheHeaderOfANamespaceIsReportedAndRemoved(string source)
    {
        await VerifyRegionIsReportedAndRemoved(source);
    }

    /// <summary>
    /// Verifies the specification example: both directives of a region that starts in a member, an enum member, or the header of
    /// a type and ends directly behind it are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-007")]
    [Requirement("RH7303-001")]
    public async Task RegionsThatEndDirectlyBehindTheirElementOfTheExampleAreReported()
    {
        const string testData = """
                                class C
                                {
                                    int F() =>
                                        {|RH7303:#region Value|}
                                        1;
                                        {|RH7303:#endregion|}

                                    int _a =
                                        {|RH7303:#region Start|}
                                        1;
                                        {|RH7303:#endregion|}

                                    void M()
                                    {
                                        {|RH7303:#region Work|}
                                        M();
                                    }
                                    {|RH7303:#endregion|}
                                }

                                enum E
                                {
                                    A =
                                        {|RH7303:#region First|}
                                        1,
                                        {|RH7303:#endregion|}
                                    B
                                        {|RH7303:#region Second|}
                                        = 2
                                        {|RH7303:#endregion|}
                                    ,
                                    D
                                }

                                class D
                                {|RH7303:#region Body|}
                                {
                                    int _a;
                                }
                                {|RH7303:#endregion|}
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: a member that <c>#if</c> excludes does not stand between a member and the
    /// <c>#endregion</c> behind it, so both directives are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-007")]
    public async Task ExcludedMemberDoesNotStandBetweenAnElementAndTheEndRegion()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        {|RH7303:#region Work|}
                                    }

                                #if DEBUG
                                    void N()
                                    {
                                    }
                                #endif
                                    {|RH7303:#endregion|}
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: where the symbol is defined, the member behind the <c>#if</c> stands between the two
    /// directives, so only the <c>#region</c> is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-007")]
    public async Task CompiledMemberStandsBetweenAnElementAndTheEndRegion()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        {|RH7303:#region Work|}
                                    }

                                #if DEBUG
                                    void N()
                                    {
                                    }
                                #endif
                                    #endregion
                                }
                                """;

        await VerifyWithPreprocessorSymbols(testData, "DEBUG");
    }

    /// <summary>
    /// Verifies the specification example: only the directive inside the element is reported for a region that ends behind the
    /// next member, starts above the member it ends in, ends behind the type around its member, or starts in the header of a type
    /// and ends between the members of the type, and no fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-007")]
    [Requirement("RH7303-005")]
    public async Task RegionsThatReachFurtherThanTheirElementOfTheExampleAreReportedAtOneDirective()
    {
        const string source = """
                              class C
                              {
                                  int F() =>
                                      {|RH7303:#region Rest|}
                                      1;

                                  int G() => 2;

                                  #endregion

                                  #region Above

                                  void M()
                                  {
                                      {|RH7303:#endregion|}
                                  }

                                  class D
                                  {
                                      void N()
                                      {
                                          {|RH7303:#region Work|}
                                      }
                                  }

                                  #endregion

                                  int _a;
                              }

                              class E
                              {|RH7303:#region Header|}
                              {
                                  #endregion

                                  int _a;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that both directives of a region that starts in a member of a type and ends directly behind it are reported, and
    /// that the fix removes both lines and nothing else
    /// </summary>
    /// <param name="source">Source in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c> line, and <c>[r]</c> and <c>[e]</c> for one that is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C\n{\n    int _a;\n    int F() =>[R] 1;[E]\n    int _b;\n}", DisplayName = "Member in front of another member")]
    [DataRow("class C\n{\n    int F() =>[R] 1;[E]}", DisplayName = "Last member of a type")]
    [DataRow("class C\n{\n    void M()\n    {[R]        M();\n    }[E]\n    int _a;\n}", DisplayName = "Member with a block body")]
    [DataRow("enum E\n{\n    A =[R] 1,[E]\n    B\n}", DisplayName = "Enum member with the end behind its comma")]
    [DataRow("enum E\n{\n    A =[R] 1[E]    ,\n    B\n}", DisplayName = "Enum member with the end in front of its comma")]
    [DataRow("enum E\n{\n    A =[R] 1[E]}", DisplayName = "Last enum member without a comma")]
    [DataRow("enum E\n{\n    A =[R] 1,[E]}", DisplayName = "Last enum member with a comma")]
    [Requirement("SHARED-TYPEREGION-007")]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-004")]
    public async Task RegionThatEndsDirectlyBehindItsMemberIsReportedAndRemoved(string source)
    {
        await VerifyRegionIsReportedAndRemoved(source);
    }

    /// <summary>
    /// Verifies that both directives of a region that starts in the header of a type, an extension block, or a namespace and ends
    /// directly behind it are reported, and that the fix removes both lines and nothing else
    /// </summary>
    /// <param name="source">Source in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c> line, and <c>[r]</c> and <c>[e]</c> for one that is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C\n{\n    class D[R]    {\n        int _a;\n    }[E]\n    int _b;\n}", DisplayName = "Header of a nested type")]
    [DataRow("class C[R]{\n    int _a;\n}[E]", DisplayName = "Header of the last type of the file")]
    [DataRow("static class X\n{\n    extension(int value)[R]    {\n        public int Twice() => value * 2;\n    }[E]}", DisplayName = "Header of an extension block")]
    [DataRow("enum E[R]{\n    A\n}[E]class C\n{\n}", DisplayName = "Header of an enum")]
    [DataRow("namespace N[R]{\n    class C\n    {\n    }\n}[E]namespace O\n{\n}", DisplayName = "Header of a namespace")]
    [DataRow("namespace[R] N;\nclass C\n{\n}[E]", DisplayName = "File-scoped namespace that ends with the file")]
    [DataRow("delegate void D([R]int a);[E]class C\n{\n}", DisplayName = "Delegate")]
    [Requirement("SHARED-TYPEREGION-007")]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-004")]
    public async Task RegionThatEndsDirectlyBehindItsTypeOrNamespaceIsReportedAndRemoved(string source)
    {
        await VerifyRegionIsReportedAndRemoved(source);
    }

    /// <summary>
    /// Verifies that both directives of a region that starts in a using directive, an extern alias directive, or an attribute list
    /// of the file and ends directly behind it are reported, and that the fix removes both lines and nothing else
    /// </summary>
    /// <param name="source">Source in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c> line, and <c>[r]</c> and <c>[e]</c> for one that is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("using[R] System;[E]class C\n{\n}", DisplayName = "Using directive")]
    [DataRow("extern[R] alias {|CS0430:A|};[E]class C\n{\n}", DisplayName = "Extern alias directive")]
    [DataRow("[assembly:[R] System.CLSCompliant(false)][E]class C\n{\n}", DisplayName = "Attribute list of the file")]
    [Requirement("SHARED-TYPEREGION-007")]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-004")]
    public async Task RegionThatEndsDirectlyBehindItsDirectiveOrAttributeListOfTheFileIsReportedAndRemoved(string source)
    {
        await VerifyRegionIsReportedAndRemoved(source);
    }

    /// <summary>
    /// Verifies that a region that starts inside one element and ends inside another is reported with both directives, each
    /// inside an element on its own, and removed
    /// </summary>
    /// <param name="source">Source in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c> line, and <c>[r]</c> and <c>[e]</c> for one that is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C\n{\n    int F() =>[R] 1;\n    int G() =>[E] 2;\n}", DisplayName = "In an expression body and in the next one")]
    [DataRow("class C[R]{\n    int F() =>[E] 1;\n}", DisplayName = "In a header and in an expression body")]
    [DataRow("class C[R]{\n    void M()\n    {[E]    }\n}", DisplayName = "In a header and in a block body")]
    [DataRow("using[R] System;\nusing[E] System.Text;", DisplayName = "In two using directives")]
    [DataRow("using[R] System;\nclass C\n{\n    void M()\n    {[E]    }\n}", DisplayName = "In a using directive and in a block body")]
    [Requirement("SHARED-TYPEREGION-005")]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-004")]
    public async Task RegionWithItsDirectivesInTwoElementsIsReportedAndRemoved(string source)
    {
        await VerifyRegionIsReportedAndRemoved(source);
    }

    /// <summary>
    /// Verifies that a region with one directive inside an element and one between declarations is reported at the directive
    /// inside the element only, and that no fix is offered
    /// </summary>
    /// <param name="source">Source in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c> line, and <c>[r]</c> and <c>[e]</c> for one that is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("enum E\n{\n    A =[R] 1,\n    B,[e]\n    D\n}", DisplayName = "Starts in an enum member and ends behind the next one")]
    [DataRow("enum E\n{[r]    A[E] = 1\n}", DisplayName = "Starts above an enum member and ends in it")]
    [DataRow("class C\n{[r]    int F() =>[E] 1;\n}", DisplayName = "Starts above a member and ends in its expression body")]
    [DataRow("class C[R]{\n    int _a;[e]}", DisplayName = "Starts in a header and ends in front of the closing brace")]
    [DataRow("class C[R]{\n}\nclass D\n{\n}[e]", DisplayName = "Starts in a header and ends behind the next type")]
    [DataRow("[r]class C[E]{\n}", DisplayName = "Starts above a type and ends in its header")]
    [DataRow("using[R] System;\nusing System.Text;[e]class C\n{\n}", DisplayName = "Starts in a using directive and ends behind the next one")]
    [DataRow("[r]using[E] System;", DisplayName = "Starts above a using directive and ends in it")]
    [DataRow("namespace[R] N;[e]class C\n{\n}", DisplayName = "Starts in a file-scoped namespace directive and ends in front of the first type")]
    [Requirement("SHARED-TYPEREGION-005")]
    [Requirement("SHARED-TYPEREGION-007")]
    [Requirement("RH7303-002")]
    [Requirement("RH7303-005")]
    public async Task RegionWithOneDirectiveBetweenDeclarationsIsReportedAtTheOtherOnlyWithoutAFix(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(WriteDirectives(source, endOfLine));
        }
    }

    /// <summary>
    /// Verifies that region directives in an excluded branch of a parameter list are reported, and those in the body of an
    /// excluded member, whose next compiled token starts another member, are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-005")]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-002")]
    public async Task DirectiveInExcludedCodeIsJudgedByTheNextCompiledToken()
    {
        const string testData = """
                                class C
                                {
                                    void M(int a
                                #if false
                                           {|RH7303:#region Excluded|}
                                           {|RH7303:#endregion|}
                                #endif
                                           )
                                    {
                                    }

                                #if false
                                    void N()
                                    {
                                        #region Work
                                        #endregion
                                    }
                                #endif

                                    int _a;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a <c>#region</c> inside a member is reported while nothing closes it yet, and that no fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-005")]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-005")]
    public async Task RegionWithoutAnEndRegionInAnExpressionBodyIsReportedWithoutAFix()
    {
        const string source = """
                              class C
                              {
                                  int F() =>
                                      {|RH7303:#region Value|}
                                      1;

                                  int _a;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source, static test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that an <c>#endregion</c> inside an element is reported when no <c>#region</c> opens it, and that no fix is offered
    /// </summary>
    /// <param name="source">Source in which <c>[E]</c> stands for a reported <c>#endregion</c> line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C\n{\n    void M()\n    {[E]        M();\n    }\n}", DisplayName = "Block body")]
    [DataRow("class C\n{\n    int F() =>[E]        1;\n}", DisplayName = "Expression body")]
    [DataRow("class C\n{\n    void M(int a,[E]           int b)\n    {\n    }\n}", DisplayName = "Parameter list")]
    [DataRow("class C[E]{\n}", DisplayName = "Header of a type")]
    [Requirement("SHARED-TYPEREGION-005")]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-005")]
    public async Task EndRegionThatNoRegionOpensInsideAnElementIsReportedWithoutAFix(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(WriteDirectives(source, endOfLine), static test => test.CompilerDiagnostics = CompilerDiagnostics.None);
        }
    }

    /// <summary>
    /// Verifies that a <c>#region</c> in a method body and an <c>#endregion</c> in a branch of an <c>#if</c> below it, which the
    /// compiler does not pair, are both reported, and that no fix is offered for either
    /// </summary>
    /// <param name="condition">Condition of the <c>#if</c>, which decides whether the branch is compiled</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("true", DisplayName = "Compiled branch")]
    [DataRow("false", DisplayName = "Excluded branch")]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-005")]
    public async Task EndRegionInABranchWhoseRegionStandsOutsideTheBranchIsReportedWithoutAFix(string condition)
    {
        var source = $"class C\n{{\n    void M()\n    {{[R]        M();\n#if {condition}[E]#endif\n        M();\n    }}\n}}";

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(WriteDirectives(source, endOfLine), static test => test.CompilerDiagnostics = CompilerDiagnostics.None);
        }
    }

    /// <summary>
    /// Verifies that an <c>#endregion</c> between two members that no <c>#region</c> opens is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-005")]
    [Requirement("RH7303-002")]
    public async Task EndRegionThatNoRegionOpensBetweenTwoMembersIsNotReported()
    {
        const string source = """
                              class C
                              {
                                  int F() => 1;

                                  #endregion

                                  int _a;
                              }
                              """;

        await Verify(source, static test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies the specification example: a region in a parameter list, and one that starts in an expression body and ends
    /// directly behind the member, are removed
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7303-004")]
    [Requirement("SHARED-TYPEREGION-007")]
    public async Task CodeFixRemovesTheRegionsInAnExpressionBodyAndAParameterList(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int F() =>
                                        {|RH7303:#region Value|}
                                        1;
                                        {|RH7303:#endregion|}

                                    void M(int a,
                                           {|RH7303:#region Optional|}
                                           int b
                                           {|RH7303:#endregion|}
                                           )
                                    {
                                    }
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     int F() =>
                                         1;

                                     void M(int a,
                                            int b
                                            )
                                     {
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine), ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: no fix is offered where a comment directly above the <c>#endregion</c>, or directly
    /// above a region that holds nothing, would stand directly above the code behind the region
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7303-006")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoCodeFixWhereACommentOfTheRegionWouldStandAboveTheCodeBehindIt(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int F() =>
                                      {|RH7303:#region Value|}
                                      1;
                                      // The value above is fixed
                                      {|RH7303:#endregion|}
                                  int G() => 2;

                                  void M()
                                  {
                                      G();
                                      // The setup follows
                                      {|RH7303:#region Setup|}
                                      {|RH7303:#endregion|}
                                      F();
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: the fix is offered with a blank line below the <c>#endregion</c>, for a comment above
    /// a <c>#region</c> that holds code, and in front of a closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7303-006")]
    public async Task CodeFixIsOfferedWhereNoCommentWouldStandAboveTheCodeBehindTheRegion(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int F() =>
                                        {|RH7303:#region Value|}
                                        1;
                                        // The value above is fixed
                                        {|RH7303:#endregion|}

                                    int G() => 2;

                                    void M()
                                    {
                                        // The setup
                                        {|RH7303:#region Setup|}
                                        G();
                                        {|RH7303:#endregion|}
                                        F();
                                        {|RH7303:#region End|}
                                        G();
                                        // The end
                                        {|RH7303:#endregion|}
                                    }
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     int F() =>
                                         1;
                                         // The value above is fixed

                                     int G() => 2;

                                     void M()
                                     {
                                         // The setup
                                         G();
                                         F();
                                         G();
                                         // The end
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine), ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered for each kind of comment that starts and ends on the line directly above the
    /// <c>#endregion</c>, with code, a comment, or a directive directly below
    /// </summary>
    /// <param name="above">Lines between the enclosed statement and the <c>#endregion</c></param>
    /// <param name="below">Lines below the <c>#endregion</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("        // a\n", "        M();\n", DisplayName = "Line comment")]
    [DataRow("        /* a */\n", "        M();\n", DisplayName = "Delimited comment")]
    [DataRow("        /** a */\n", "        M();\n", DisplayName = "Delimited documentation comment")]
    [DataRow("        /// a\n", "        M();\n", DisplayName = "Documentation comment")]
    [DataRow("        // a\n", "        // b\n        M();\n", DisplayName = "Comment below")]
    [DataRow("        // a\n", "#pragma warning disable CS0168\n        M();\n", DisplayName = "Directive below")]
    [Requirement("RH7303-006")]
    public async Task NoCodeFixForACommentOnTheLineAboveTheEndRegionInFrontOfALineThatIsNoClosingBrace(string above, string below)
    {
        await VerifyNoFixIsOfferedAboveTheEndRegion(above, below);
    }

    /// <summary>
    /// Verifies that no fix is offered for several comments, or a comment over two lines, directly above the <c>#endregion</c>, with
    /// code directly below
    /// </summary>
    /// <param name="above">Lines between the enclosed statement and the <c>#endregion</c></param>
    /// <param name="below">Lines below the <c>#endregion</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("        // a\n        // b\n", "        M();\n", DisplayName = "Two comment lines above")]
    [DataRow("        /* a\n           b */\n", "        M();\n", DisplayName = "Delimited comment over two lines")]
    [DataRow("        /** a\n            b */\n", "        M();\n", DisplayName = "Delimited documentation comment over two lines")]
    [DataRow("        /* a */ // b\n", "        M();\n", DisplayName = "Two comments on the line above")]
    [DataRow("        /* a\n           b */ // c\n", "        M();\n", DisplayName = "Comment behind the end of a comment over two lines")]
    [Requirement("RH7303-006")]
    public async Task NoCodeFixForSeveralCommentsOrCommentLinesAboveTheEndRegionInFrontOfALineThatIsNoClosingBrace(string above, string below)
    {
        await VerifyNoFixIsOfferedAboveTheEndRegion(above, below);
    }

    /// <summary>
    /// Verifies that the fix is offered, and keeps every other line, for a comment behind code, a blank line on either side of
    /// the <c>#endregion</c>, and a closing brace directly below it
    /// </summary>
    /// <param name="above">Lines between the enclosed statement and the <c>#endregion</c></param>
    /// <param name="below">Lines below the <c>#endregion</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("        M(); // a\n", "        M();\n", DisplayName = "Comment behind code")]
    [DataRow("        M(); /* a\n                b */\n", "        M();\n", DisplayName = "Comment over two lines that starts behind code")]
    [DataRow("        M(); /* a */ // b\n", "        M();\n", DisplayName = "Two comments behind code")]
    [DataRow("        M(); /* a\n                b */ // c\n", "        M();\n", DisplayName = "Two comments behind code, the first one over two lines")]
    [DataRow("        M(); /** a */\n", "        M();\n", DisplayName = "Documentation comment behind code")]
    [DataRow("        // a\n#pragma warning disable CS0168\n", "        M();\n", DisplayName = "Another directive between the comment and the #endregion")]
    [DataRow("        // a\n\n", "        M();\n", DisplayName = "Blank line between the comment and the #endregion")]
    [DataRow("        // a\n", "\n        M();\n", DisplayName = "Blank line below the #endregion")]
    [DataRow("        // a\n", "", DisplayName = "Closing brace below the #endregion")]
    [DataRow("", "        M();\n", DisplayName = "No comment")]
    [Requirement("RH7303-006")]
    [Requirement("RH7303-004")]
    public async Task CodeFixIsOfferedForACommentThatWouldNotStandDirectlyAboveCode(string above, string below)
    {
        var source = $"class C\n{{\n    void M()\n    {{\n        M();\n        {{|RH7303:#region Work|}}\n        M();\n{above}        {{|RH7303:#endregion|}}\n{below}    }}\n}}";
        var fixedSource = $"class C\n{{\n    void M()\n    {{\n        M();\n        M();\n{above}{below}    }}\n}}";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\n");
        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\r\n");
    }

    /// <summary>
    /// Verifies that the fix is offered for a comment above a region that holds only a blank line, for one above an empty region
    /// in front of a closing brace, and for one in front of the closing brace of an initializer
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7303-006")]
    public async Task CodeFixIsOfferedForACommentAboveAnEmptyRegionThatNoCodeFollowsDirectly(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        M();
                                        // The region follows
                                        {|RH7303:#region Empty|}

                                        {|RH7303:#endregion|}
                                        M();
                                    }

                                    void N()
                                    {
                                        M();
                                        // The end
                                        {|RH7303:#region End|}
                                        {|RH7303:#endregion|}
                                    }

                                    int[] _a =
                                             {
                                                 1,
                                                 {|RH7303:#region Values|}
                                                 2
                                                 // The last value
                                                 {|RH7303:#endregion|}
                                             };
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         M();
                                         // The region follows

                                         M();
                                     }

                                     void N()
                                     {
                                         M();
                                         // The end
                                     }

                                     int[] _a =
                                              {
                                                  1,
                                                  2
                                                  // The last value
                                              };
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine), ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies that a closing parenthesis below the <c>#endregion</c> is no closing brace, and that a comment that is all a
    /// region holds counts as the comment above its <c>#endregion</c>, so no fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7303-006")]
    public async Task NoCodeFixForACommentAboveAClosingParenthesisOrInARegionThatHoldsNothingElse()
    {
        const string source = """
                              class C
                              {
                                  void M(int a,
                                         {|RH7303:#region Optional|}
                                         int b
                                         // The last parameter
                                         {|RH7303:#endregion|}
                                         )
                                  {
                                      // The note follows
                                      {|RH7303:#region Note|}
                                      // A note
                                      {|RH7303:#endregion|}
                                      M(a, b);
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for any region when nothing but lines of region directives stands between a comment and
    /// the code behind them, for regions directly inside each other and for regions directly behind each other
    /// </summary>
    /// <param name="body">Lines of the method body, in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("        // c\n        [R]\n        [R]\n        [E]\n        [E]\n        M();\n", DisplayName = "Comment above two nested empty regions")]
    [DataRow("        [R]\n        M();\n        [R]\n        M();\n        // c\n        [E]\n        [E]\n        M();\n", DisplayName = "Comment above the #endregion lines of two nested regions")]
    [DataRow("        // c\n        [R]\n        [E]\n        [R]\n        [E]\n        M();\n", DisplayName = "Comment above two empty regions behind each other")]
    [Requirement("RH7303-006")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoCodeFixForRegionsWhoseDirectivesAloneSeparateACommentFromCode(string body)
    {
        var source = WriteMethodBody(body);

        await VerifyNoCodeFixIsOffered(source);
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\r\n"));
    }

    /// <summary>
    /// Verifies that the fix of both of two nested regions is offered, one after the other and in one Fix All application, when a
    /// closing brace or a blank line stands behind their directives, or a blank line between their <c>#endregion</c> lines
    /// </summary>
    /// <param name="body">Lines of the method body, in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("        M();\n        // c\n        [R]\n        [R]\n        [E]\n        [E]\n", DisplayName = "Empty regions in front of a closing brace")]
    [DataRow("        // c\n        [R]\n        [R]\n        [E]\n        [E]\n\n        M();\n", DisplayName = "Empty regions in front of a blank line")]
    [DataRow("        [R]\n        M();\n        [R]\n        M();\n        // c\n        [E]\n        [E]\n", DisplayName = "Regions with code in front of a closing brace")]
    [DataRow("        [R]\n        M();\n        [R]\n        M();\n        // c\n        [E]\n\n        [E]\n        M();\n", DisplayName = "Blank line between the #endregion lines")]
    [Requirement("RH7303-006")]
    [Requirement("RH7303-004")]
    [Requirement("SHARED-FIX-002")]
    public async Task CodeFixIsOfferedForNestedRegionsThatNoCodeFollowsDirectly(string body)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var source = ConvertEndOfLine(WriteMethodBody(body), endOfLine);
            var fixedSource = ConvertEndOfLine(WriteMethodBody(body.Replace("        [R]\n", string.Empty).Replace("        [E]\n", string.Empty)),
                                               endOfLine);

            await Verify(source, fixedSource, static test => test.NumberOfFixAllIterations = 1);

            var fixedByOuter = await ApplyCodeFixAsync(RemoveMarkup(source));

            Assert.AreEqual(fixedSource, await ApplyCodeFixAsync(fixedByOuter));
        }
    }

    /// <summary>
    /// Verifies that a comment above a region that holds code keeps the fix of that region, while the fix of an empty region
    /// directly below its <c>#region</c> line is withheld
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7303-006")]
    public async Task CodeFixIsWithheldOnlyForTheEmptyRegionAtTheStartOfARegionThatHoldsCode(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      // c
                                      {|RH7303:#region A|}
                                      {|RH7303:#region B|}
                                      {|RH7303:#endregion|}
                                      M();
                                      {|RH7303:#endregion|}
                                  }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           // c
                                           {|RH7303:#region B|}
                                           {|RH7303:#endregion|}
                                           M();
                                       }
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     static test =>
                            {
                                // The diagnostics whose fix is withheld stay and are marked in the expected source
                                test.FixedState.MarkupHandling = MarkupMode.Allow;
                                test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                            });
    }

    /// <summary>
    /// Verifies that a <c>#region</c> line directly below the <c>#endregion</c> withholds the fix, since the comment would become
    /// the heading of that region, and that the fix of the region below is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7303-006")]
    public async Task CodeFixIsWithheldForACommentThatWouldHeadTheRegionBelow(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      {|RH7303:#region A|}
                                      M();
                                      // c
                                      {|RH7303:#endregion|}
                                      {|RH7303:#region B|}

                                      M();
                                      {|RH7303:#endregion|}
                                  }
                              }
                              """;

        const string fixedByLowerRegion = """
                                          class C
                                          {
                                              void M()
                                              {
                                                  #region A
                                                  M();
                                                  // c
                                                  #endregion

                                                  M();
                                              }
                                          }
                                          """;

        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           M();
                                           // c

                                           M();
                                       }
                                   }
                                   """;

        var plainSource = RemoveMarkup(ConvertEndOfLine(source, endOfLine));

        Assert.AreEqual(ConvertEndOfLine(fixedByLowerRegion, endOfLine),
                        await TryApplyCodeFixAtAsync(plainSource,
                                                     RH7303DoNotPlaceRegionsWithinElementsAnalyzer.DiagnosticId,
                                                     static root => GetLocation(root, "#region B")));
        Assert.IsNull(await TryApplyCodeFixAtAsync(plainSource,
                                                   RH7303DoNotPlaceRegionsWithinElementsAnalyzer.DiagnosticId,
                                                   static root => GetLocation(root, "#region A")));

        // The fix of the lower region leaves its blank line below the #endregion of the upper one, whose fix is offered from then
        // on, so Fix All needs a second application
        await Verify(ConvertEndOfLine(source, endOfLine), ConvertEndOfLine(fixedSource, endOfLine), static test => test.NumberOfFixAllIterations = 2);
    }

    /// <summary>
    /// Verifies that an <c>#endregion</c> line between the comment and the code counts also when it is not reported, so the region in
    /// an expression body at the end of a group of members gets no fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7303-006")]
    public async Task NoCodeFixWhenTheEndRegionBelowThatIsNotReportedStandsDirectlyAboveCode(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  #region Members

                                  int F() =>
                                      {|RH7303:#region Value|}
                                      1;
                                      // c
                                      {|RH7303:#endregion|}
                                  #endregion
                                  int G() => 2;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that one Fix All application over two regions next to each other or inside each other in a method body leaves the
    /// blank lines the single fixes leave: none at the start and the end of the body, and no doubled one between two statements
    /// </summary>
    /// <param name="body">Lines of the method body, in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c></param>
    /// <param name="fixedBody">Lines of the method body after the removal</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("        [R]\n        [R]\n\n        M();\n\n        [E]\n        [E]\n", "        M();\n", DisplayName = "Nested around the whole body, directly below each other")]
    [DataRow("        [R]\n\n        [R]\n\n        M();\n\n        [E]\n\n        [E]\n", "        M();\n", DisplayName = "Nested around the whole body, blank lines between the directives")]
    [DataRow("        M();\n\n        [R]\n        [R]\n\n        M();\n\n        [E]\n        [E]\n\n        M();\n", "        M();\n\n        M();\n\n        M();\n", DisplayName = "Nested between statements, directly below each other")]
    [DataRow("        [R]\n        M();\n\n        [E]\n        [R]\n\n        M();\n        [E]\n", "        M();\n\n        M();\n", DisplayName = "Second region directly below the first")]
    [DataRow("        M();\n\n        [R]\n        [E]\n\n        [R]\n        [E]\n", "        M();\n", DisplayName = "Two empty regions at the end of the body")]
    [Requirement("RH7303-004")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixAllRemovesTwoRegionsInAMethodBodyInOneApplication(string body, string fixedBody)
    {
        var testData = WriteMethodBody(body);
        var fixedData = WriteMethodBody(fixedBody);

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(testData, endOfLine),
                         ConvertEndOfLine(fixedData, endOfLine),
                         static test => test.NumberOfFixAllIterations = 1);
        }
    }

    /// <summary>
    /// Verifies that one Fix All application over two regions inside a member, outside of a method body, leaves no blank line at the
    /// start and the end of the accessor list and of the type body
    /// </summary>
    /// <param name="members">Lines of the type body, in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c></param>
    /// <param name="fixedMembers">Lines of the type body after the removal</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    int P\n    {\n        [R]\n        [R]\n\n        get { return 1; }\n\n        [E]\n        [E]\n    }\n", "    int P\n    {\n        get { return 1; }\n    }\n", DisplayName = "Nested in an accessor list")]
    [DataRow("    int F() =>\n        [R]\n        [R]\n        1;\n\n        [E]\n\n        [E]\n", "    int F() =>\n        1;\n", DisplayName = "Nested in an expression body and ending behind it")]
    [Requirement("RH7303-004")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixAllRemovesTwoRegionsInsideAMemberOfATypeInOneApplication(string members, string fixedMembers)
    {
        var testData = $"class C\n{{\n{members}}}".Replace("[R]", "{|RH7303:#region R|}").Replace("[E]", "{|RH7303:#endregion|}");
        var fixedData = $"class C\n{{\n{fixedMembers}}}";

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(testData, endOfLine),
                         ConvertEndOfLine(fixedData, endOfLine),
                         static test => test.NumberOfFixAllIterations = 1);
        }
    }

    /// <summary>
    /// Verifies that Fix All removes a region and leaves another one, whose comment would stand above the code behind it, as
    /// written and reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7303-006")]
    public async Task FixAllRemovesTheRegionBesideOneWhoseCommentWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      {|RH7303:#region Kept|}
                                      M();
                                      // About the end
                                      {|RH7303:#endregion|}
                                      M();
                                      {|RH7303:#region Removed|}
                                      M();
                                      {|RH7303:#endregion|}
                                  }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           {|RH7303:#region Kept|}
                                           M();
                                           // About the end
                                           {|RH7303:#endregion|}
                                           M();
                                           M();
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         // The diagnostics whose fix is withheld stay and are marked in the expected source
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
                                interface IA
                                {
                                }

                                interface IB
                                {
                                }

                                class C : IA,
                                          {|#0:#region Interfaces|}
                                          IB
                                          {|#1:#endregion|}
                                {
                                    void M(int a,
                                           {|#2:#region Optional|}
                                           int b
                                           {|#3:#endregion|}
                                           )
                                    {
                                        {|#4:#region Outer|}
                                        M(a, b);
                                        {|#5:#region Inner|}
                                        M(b, a);
                                        {|#6:#endregion|}
                                        {|#7:#endregion|}
                                    }

                                    int F() =>
                                        {|#8:#region Value|}
                                        1;
                                        {|#9:#endregion|}
                                }
                                """;

        const string fixedData = """
                                 interface IA
                                 {
                                 }

                                 interface IB
                                 {
                                 }

                                 class C : IA,
                                           IB
                                 {
                                     void M(int a,
                                            int b
                                            )
                                     {
                                         M(a, b);
                                         M(b, a);
                                     }

                                     int F() =>
                                         1;
                                 }
                                 """;

        // The regions stand in a header, a parameter list, and an expression body they end behind, and two are nested, so their
        // fixes delete lines all over the document
        return new FixAllScenario(testData, fixedData, Diagnostics(RH7303DoNotPlaceRegionsWithinElementsAnalyzer.DiagnosticId, MessageFormat, 10));
    }

    #endregion // BatchCodeFixTestsBase
}