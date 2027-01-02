using System.Collections.Generic;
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
/// field that is, or may be in another build, the name of a named attribute argument inside its type
/// </summary>
[TestClass]
public class RH2005FieldsMustBePrivateNamedAttributeArgumentTests : BatchCodeFixTestsBase<RH2005FieldsMustBePrivateAnalyzer, RH2005FieldsMustBePrivateCodeFixProvider>
{
    #region Properties

    /// <summary>
    /// Members of the attribute class that hold the attribute with the named argument, each with both line breaks of the document
    /// </summary>
    private static IEnumerable<object[]> MembersWithTheNamedArgument
    {
        get
        {
            string[] cases = [
                                 "[My(Value = 1)] public MyAttribute() { }",
                                 "[My(Value = 1)] ~MyAttribute() { }",
                                 "[My(Value = 1)] public static MyAttribute operator +(MyAttribute a) => a;",
                                 "[My(Value = 1)] public static implicit operator int(MyAttribute a) => 0;",
                                 "[My(Value = 1)] public int Count { get; set; }",
                                 "public int Count { [My(Value = 1)] get; set; }",
                                 "[My(Value = 1)] public int this[int index] => index;",
                                 "[My(Value = 1)] private int _count;",
                                 "[My(Value = 1)] public event EventHandler Changed;",
                                 "[My(Value = 1)] public event EventHandler Changed { add { } remove { } }",
                                 "public void M([My(Value = 1)] int number) { }",
                                 "[return: My(Value = 1)] public int M() => 0;",
                                 "public void M<[My(Value = 1)] T>() { }",
                                 "public void M() { [My(Value = 1)] void Local() { } }",
                                 "public Action Create() => [My(Value = 1)] () => { };",
                                 "[My(Value = 1)] private class Nested { }",
                                 "[My(Value = 1)] private struct Nested { }",
                                 "[My(Value = 1)] private interface INested { }",
                                 "[My(Value = 1)] private enum Kind { }",
                                 "private enum Kind { [My(Value = 1)] First }",
                                 "[My(Value = 1)] private delegate void Callback();",
                                 "private record Nested([property: My(Value = 1)] int Number);",
                                 "private class Nested { [My(Value = 1)] public void M() { } }"
                             ];

            foreach (var member in cases)
            {
                yield return [member, "\n"];
                yield return [member, "\r\n"];
            }
        }
    }

    /// <summary>
    /// Attribute lists with the named argument in every spelling, each with both line breaks of the document
    /// </summary>
    private static IEnumerable<object[]> SpellingsOfTheNamedArgument
    {
        get
        {
            string[] cases = [
                                 "[My(@Value = 1)]",
                                 "[My(V\\u0061lue = 1)]",
                                 "[My(1, Value = 2)]",
                                 "[My(Other = 1, Value = 2)]",
                                 "[My(/* note */ Value /* note */ = 1)]",
                                 "[My(\n        Value\n        =\n        1)]",
                                 "[MyAttribute(Value = 1)]",
                                 "[global::MyAttribute(Value = 1)]",
                                 "[Alias(Value = 1)]"
                             ];

            foreach (var attribute in cases)
            {
                yield return [attribute, "\n"];
                yield return [attribute, "\r\n"];
            }
        }
    }

    /// <summary>
    /// Attribute lists with the named argument that a conditional directive excludes, each with both line breaks of the document
    /// </summary>
    private static IEnumerable<object[]> ExcludedNamedArguments
    {
        get
        {
            string[] cases = [
                                 "[My(Value = 1)]",
                                 "[My(@Value = 1)]",
                                 "[My(V\\u0061lue = 1)]",
                                 "[Derived(Value = 1)]",
                                 "[My(Value /* note */ = 1)]",
                                 "[My(Value // note\n        = 1)]",
                                 "[My(Value\n#if NEVER\n        = 1\n#else\n        = 2\n#endif\n        )]",
                                 "[My(Value // note\n#pragma warning disable CS0618\n        = 1)]"
                             ];

            foreach (var attribute in cases)
            {
                yield return [attribute, "\n"];
                yield return [attribute, "\r\n"];
            }
        }
    }

    /// <summary>
    /// Excluded code that holds no name in front of an equals sign, each with both line breaks of the document
    /// </summary>
    private static IEnumerable<object[]> ExcludedCodeWithoutTheNameInFrontOfAnEqualsSign
    {
        get
        {
            string[] cases = [
                                 "Value += 1;",
                                 "M(Value: 1);",
                                 "M(nameof(Value));",
                                 "Values = 1;",
                                 "// Value = 1",
                                 "M(\"Value = 1\");"
                             ];

            foreach (var code in cases)
            {
                yield return [code, "\n"];
                yield return [code, "\r\n"];
            }
        }
    }

    #endregion // Properties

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

    /// <summary>
    /// Verifies that the field is reported and that no code fix is offered, both in the build without <c>NEVER</c> and in
    /// the one that defines it
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoFixIsOfferedInEitherBuild(string source, string endOfLine)
    {
        var sourceWithEndOfLine = ConvertEndOfLine(source, endOfLine);

        await VerifyNoCodeFixIsOffered(sourceWithEndOfLine);
        await VerifyNoCodeFixIsOffered(sourceWithEndOfLine, DocumentationMode.Parse, "NEVER");
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the specification example of a named attribute argument on a member of the attribute class that
    /// declares the field: the diagnostic is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForAFieldThatANamedAttributeArgumentSets(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class MyAttribute : Attribute
                                {
                                    public int {|RH2005:Value|};

                                    [My(Value = 1)]
                                    public void M()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of a named argument, written <c>@Value</c>, of a derived attribute on a
    /// member of a type nested in another part of the attribute class: the diagnostic is reported, and no code fix is
    /// offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForANamedArgumentOfADerivedAttributeInANestedTypeOfAnotherPart(string endOfLine)
    {
        const string testData = """
                                using System;

                                public partial class MyAttribute : Attribute
                                {
                                    public int {|RH2005:Value|};
                                }

                                public partial class MyAttribute
                                {
                                    private class Nested
                                    {
                                        [Derived(@Value = 1)]
                                        public void M()
                                        {
                                        }
                                    }
                                }

                                public class DerivedAttribute : MyAttribute
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that what the attribute with the named argument belongs to plays no part: the diagnostic is reported,
    /// and no code fix is offered
    /// </summary>
    /// <param name="member">Member of the attribute class that holds the attribute</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(MembersWithTheNamedArgument))]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedWhateverTheAttributeWithTheNamedArgumentBelongsTo(string member, string endOfLine)
    {
        const string testData = """
                                using System;

                                public class MyAttribute : Attribute
                                {
                                    public int {|RH2005:Value|};

                                    MEMBER
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData.Replace("MEMBER", member), endOfLine));
    }

    /// <summary>
    /// Verifies a named argument in an attribute of the reported field itself: the diagnostic is reported, and no code
    /// fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForANamedArgumentOnTheReportedFieldItself(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class MyAttribute : Attribute
                                {
                                    [My(Value = 1)]
                                    public int {|RH2005:Value|};
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that how the name is spelled, what stands around it, and how the attribute class is written play no
    /// part: the diagnostic is reported, and no code fix is offered
    /// </summary>
    /// <param name="attribute">Attribute list with the named argument</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(SpellingsOfTheNamedArgument))]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForAnySpellingOfTheNamedArgument(string attribute, string endOfLine)
    {
        const string testData = """
                                using System;

                                using Alias = MyAttribute;

                                public class MyAttribute : Attribute
                                {
                                    public int {|RH2005:Value|};

                                    public MyAttribute()
                                    {
                                    }

                                    public MyAttribute(int number)
                                    {
                                    }

                                    public int Other { get; set; }

                                    ATTRIBUTE
                                    public void M()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData.Replace("ATTRIBUTE", attribute), endOfLine));
    }

    /// <summary>
    /// Verifies a named argument of a generic attribute class: the diagnostic is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForANamedArgumentOfAGenericAttribute(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class MyAttribute<T> : Attribute
                                {
                                    public int {|RH2005:Value|};

                                    [My<int>(Value = 1)]
                                    public void M()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies a named argument of an attribute class that is nested in an abstract base class and derives from it
    /// through another class: the diagnostic is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForANamedArgumentOfAnIndirectlyDerivedNestedAttribute(string endOfLine)
    {
        const string testData = """
                                using System;

                                public abstract class BaseAttribute : Attribute
                                {
                                    public int {|RH2005:Value|};

                                    [Leaf(Value = 1)]
                                    public void M()
                                    {
                                    }

                                    private class LeafAttribute : MiddleAttribute
                                    {
                                    }
                                }

                                public class MiddleAttribute : BaseAttribute
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies a named argument inside an attribute class that is itself nested in another type: the diagnostic is
    /// reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForANamedArgumentOfAnAttributeClassNestedInAnotherType(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class Outer
                                {
                                    private class MyAttribute : Attribute
                                    {
                                        public int {|RH2005:Value|};

                                        [My(Value = 1)]
                                        public void M()
                                        {
                                        }
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of one declaration with two fields, of which a named argument sets only the
    /// second: the diagnostic is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedWhenANamedArgumentSetsAnyFieldOfTheDeclaration(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class MyAttribute : Attribute
                                {
                                    public int {|RH2005:A|}, B;

                                    [My(B = 1)]
                                    public void M()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies a named argument in another part of the type in another document: the diagnostic is reported, and no
    /// code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForANamedArgumentInAnotherPartInAnotherDocument(string endOfLine)
    {
        const string testData = """
                                using System;

                                public partial class MyAttribute : Attribute
                                {
                                    public int {|RH2005:Value|};
                                }
                                """;

        const string otherPart = """
                                 public partial class MyAttribute
                                 {
                                     [My(Value = 1)]
                                     public void M()
                                     {
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(testData, endOfLine),
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", ConvertEndOfLine(otherPart, endOfLine)));
                         test.FixedState.Sources.Add(("/0/Test1.cs", ConvertEndOfLine(otherPart, endOfLine)));
                     });
    }

    /// <summary>
    /// Verifies the specification example of Fix All over three fields of which a named argument sets the middle one:
    /// the other two become <see langword="private"/>, and the one the argument sets stays and is still reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    [Requirement("SHARED-FIX-002")]
    public async Task VerifyFixAllSkipsTheFieldThatANamedAttributeArgumentSets(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class MyAttribute : Attribute
                                {
                                    public int {|RH2005:First|};

                                    public int {|RH2005:Value|};

                                    public int {|RH2005:Last|};

                                    [My(Value = 1)]
                                    public void M()
                                    {
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public class MyAttribute : Attribute
                                  {
                                      private int First;

                                      public int {|RH2005:Value|};

                                      private int Last;

                                      [My(Value = 1)]
                                      public void M()
                                      {
                                      }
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

    /// <summary>
    /// Verifies that Fix All corrects a field of another type that has the name of the argument, and leaves the field
    /// the argument sets
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    [Requirement("SHARED-FIX-002")]
    public async Task VerifyFixAllCorrectsAFieldOfAnotherTypeWithTheNameOfTheArgument(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    public int {|RH2005:Value|};
                                }

                                public class MyAttribute : Attribute
                                {
                                    public int {|RH2005:Value|};

                                    [My(Value = 1)]
                                    public void M()
                                    {
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public class C
                                  {
                                      private int Value;
                                  }

                                  public class MyAttribute : Attribute
                                  {
                                      public int {|RH2005:Value|};

                                      [My(Value = 1)]
                                      public void M()
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine(testData, resultData, endOfLine, 1);
    }

    /// <summary>
    /// Verifies the specification example of the field in the value of an attribute argument and of a constructor
    /// parameter with the name of the field: the fix is offered, and only the accessibility changes
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyFixIsOfferedForAFieldInTheValueOfAnArgumentAndForAConstructorParameterOfItsName(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class MyAttribute : Attribute
                                {
                                    public int {|RH2005:Value|};

                                    public MyAttribute(int Value)
                                    {
                                    }

                                    [Obsolete(nameof(Value))]
                                    [My(Value: 1)]
                                    public void M()
                                    {
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public class MyAttribute : Attribute
                                  {
                                      private int Value;

                                      public MyAttribute(int Value)
                                      {
                                      }

                                      [Obsolete(nameof(Value))]
                                      [My(Value: 1)]
                                      public void M()
                                      {
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testData, resultData, endOfLine);
    }

    /// <summary>
    /// Verifies the field in the value of a named argument that sets another member: the fix is offered, and only the
    /// accessibility changes
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyFixIsOfferedForAFieldInTheValueOfANamedArgument(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class MyAttribute : Attribute
                                {
                                    public int {|RH2005:Value|};

                                    public string Text { get; set; }

                                    [My(Text = nameof(Value))]
                                    public void M()
                                    {
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public class MyAttribute : Attribute
                                  {
                                      private int Value;

                                      public string Text { get; set; }

                                      [My(Text = nameof(Value))]
                                      public void M()
                                      {
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testData, resultData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a named argument that sets a property of another attribute class, in a
    /// file without a conditional directive: the fix is offered, and only the accessibility changes
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyFixIsOfferedForANamedArgumentOfAnotherAttributeClass(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    public int {|RH2005:Value|};

                                    [Other(Value = 1)]
                                    public void M()
                                    {
                                    }
                                }

                                public class OtherAttribute : Attribute
                                {
                                    public int Value { get; set; }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public class C
                                  {
                                      private int Value;

                                      [Other(Value = 1)]
                                      public void M()
                                      {
                                      }
                                  }

                                  public class OtherAttribute : Attribute
                                  {
                                      public int Value { get; set; }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testData, resultData, endOfLine);
    }

    /// <summary>
    /// Verifies that directives other than conditional ones do not make a named argument of another attribute class
    /// count: the fix is offered, and only the accessibility changes
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyFixIsOfferedForANamedArgumentOfAnotherAttributeClassNextToOtherDirectives(string endOfLine)
    {
        const string testData = """
                                #nullable disable
                                using System;

                                public class C
                                {
                                    public int {|RH2005:Value|};

                                    #region Methods

                                #pragma warning disable CS0618
                                    [Other(Value = 1)]
                                    public void M()
                                    {
                                    }

                                    #endregion
                                }

                                public class OtherAttribute : Attribute
                                {
                                    public int Value { get; set; }
                                }
                                """;

        const string resultData = """
                                  #nullable disable
                                  using System;

                                  public class C
                                  {
                                      private int Value;

                                      #region Methods

                                  #pragma warning disable CS0618
                                      [Other(Value = 1)]
                                      public void M()
                                      {
                                      }

                                      #endregion
                                  }

                                  public class OtherAttribute : Attribute
                                  {
                                      public int Value { get; set; }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testData, resultData, endOfLine);
    }

    /// <summary>
    /// Verifies an assignment and an object initializer in active code of the attribute class: the fix is offered, and
    /// only the accessibility changes
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyFixIsOfferedForAssignmentsInsideTheAttributeClass(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class MyAttribute : Attribute
                                {
                                    public int {|RH2005:Value|};

                                    public MyAttribute Create()
                                    {
                                        Value = 1;

                                        return new MyAttribute { Value = 1 };
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public class MyAttribute : Attribute
                                  {
                                      private int Value;

                                      public MyAttribute Create()
                                      {
                                          Value = 1;

                                          return new MyAttribute { Value = 1 };
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testData, resultData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a named argument of an alias that names the attribute class of the field
    /// only in another build, in every spelling: the diagnostic is reported, and no code fix is offered
    /// </summary>
    /// <param name="name">Spelling of the name</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("Value", "\n")]
    [DataRow("Value", "\r\n")]
    [DataRow("@Value", "\n")]
    [DataRow("@Value", "\r\n")]
    [DataRow("V\\u0061lue", "\n")]
    [DataRow("V\\u0061lue", "\r\n")]
    [DataRow("Value /* note */", "\n")]
    [DataRow("Value /* note */", "\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForANamedArgumentWhoseAttributeClassAnotherBuildChooses(string name, string endOfLine)
    {
        const string testData = """
                                using System;
                                #if NEVER
                                using X = MyAttribute;
                                #else
                                using X = OtherAttribute;
                                #endif

                                public class MyAttribute : Attribute
                                {
                                    public int {|RH2005:Value|};

                                    [X(NAME = 1)]
                                    public void M()
                                    {
                                    }
                                }

                                public class OtherAttribute : Attribute
                                {
                                    public int Value { get; set; }
                                }
                                """;

        await VerifyNoFixIsOfferedInEitherBuild(testData.Replace("NAME", name), endOfLine);
    }

    /// <summary>
    /// Verifies a named argument behind a conditional group that chooses the name of the attribute: the diagnostic is
    /// reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForANamedArgumentWhoseAttributeNameIsInAConditionalGroup(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class MyAttribute : Attribute
                                {
                                    public int {|RH2005:Value|};

                                #if NEVER
                                    [My(
                                #else
                                    [Other(
                                #endif
                                        Value = 1)]
                                    public void M()
                                    {
                                    }
                                }

                                public class OtherAttribute : Attribute
                                {
                                    public int Value { get; set; }
                                }
                                """;

        await VerifyNoFixIsOfferedInEitherBuild(testData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of an active name in an attribute, here of a constant, behind which only
    /// another build writes the equals sign: the diagnostic is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForAnActiveNameWhoseEqualsSignOnlyAnotherBuildWrites(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class MyAttribute : Attribute
                                {
                                    public int {|RH2005:Value|};

                                    public MyAttribute(int number = 0)
                                    {
                                    }

                                    private class Nested
                                    {
                                        private const int Value = 2;

                                        [My(Value
                                #if NEVER
                                            = 1
                                #endif
                                            )]
                                        public void M()
                                        {
                                        }
                                    }
                                }
                                """;

        await VerifyNoFixIsOfferedInEitherBuild(testData, endOfLine);
    }

    /// <summary>
    /// Verifies that an active named argument counts whatever it refers to in a file with a conditional directive, also
    /// when the directive excludes nothing: the diagnostic is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForANamedArgumentOfAnotherAttributeClassInAFileWithAConditionalDirective(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    public int {|RH2005:Value|};

                                    [Other(Value = 1)]
                                    public void M()
                                    {
                                #if !NEVER
                                        Console.WriteLine();
                                #endif
                                    }
                                }

                                public class OtherAttribute : Attribute
                                {
                                    public int Value { get; set; }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the field in the value of an attribute argument with a conditional directive behind the name: the
    /// diagnostic is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForAFieldInTheValueOfAnArgumentInFrontOfAConditionalDirective(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    public int {|RH2005:Value|};

                                    [Obsolete(nameof(Value
                                #if NEVER
                                        )
                                #else
                                        )
                                #endif
                                        )]
                                    public void M()
                                    {
                                    }
                                }
                                """;

        await VerifyNoFixIsOfferedInEitherBuild(testData, endOfLine);
    }

    /// <summary>
    /// Verifies the field in the value of an attribute argument with a directive behind the name that is not a
    /// conditional one, in a file with a conditional directive: the fix is offered, and only the accessibility changes
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyFixIsOfferedForAFieldInTheValueOfAnArgumentInFrontOfAnotherDirective(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    public int {|RH2005:Value|};

                                    [Obsolete(nameof(Value
                                #pragma warning disable CS0618
                                        ))]
                                    public void M()
                                    {
                                #if !NEVER
                                        Console.WriteLine();
                                #endif
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public class C
                                  {
                                      private int Value;

                                      [Obsolete(nameof(Value
                                  #pragma warning disable CS0618
                                          ))]
                                      public void M()
                                      {
                                  #if !NEVER
                                          Console.WriteLine();
                                  #endif
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testData, resultData, endOfLine);
    }

    /// <summary>
    /// Verifies the name of a constructor parameter and the field in the value of a named argument, in a file with a
    /// conditional directive: the fix is offered, and only the accessibility changes
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyFixIsOfferedForAConstructorParameterOfItsNameInAFileWithAConditionalDirective(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class MyAttribute : Attribute
                                {
                                    public int {|RH2005:Value|};

                                    public MyAttribute(int Value)
                                    {
                                    }

                                    public string Text { get; set; }

                                    [My(Value: 1, Text = nameof(Value))]
                                    public void M()
                                    {
                                #if !NEVER
                                        Console.WriteLine();
                                #endif
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public class MyAttribute : Attribute
                                  {
                                      private int Value;

                                      public MyAttribute(int Value)
                                      {
                                      }

                                      public string Text { get; set; }

                                      [My(Value: 1, Text = nameof(Value))]
                                      public void M()
                                      {
                                  #if !NEVER
                                          Console.WriteLine();
                                  #endif
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testData, resultData, endOfLine);
    }

    /// <summary>
    /// Verifies active mentions of the field outside an attribute that a conditional directive or an equals sign
    /// follows: the fix is offered, and only the accessibility changes
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyFixIsOfferedForAnActiveReadOutsideAnAttributeInFrontOfAConditionalDirective(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    public int {|RH2005:Value|};

                                    public int Read()
                                    {
                                        Value = 1;

                                        return Value
                                #if NEVER
                                               + 1
                                #endif
                                               ;
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public class C
                                  {
                                      private int Value;

                                      public int Read()
                                      {
                                          Value = 1;

                                          return Value
                                  #if NEVER
                                                 + 1
                                  #endif
                                                 ;
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testData, resultData, endOfLine);
    }

    /// <summary>
    /// Verifies a named argument of another attribute class that stands outside the type of the field, in a file with a
    /// conditional directive: the fix is offered, and only the accessibility changes
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyFixIsOfferedForANamedArgumentOfItsNameOutsideItsType(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    public int {|RH2005:Value|};

                                #if NEVER
                                    private int _count;
                                #endif
                                }

                                public class User
                                {
                                    [Other(Value = 1)]
                                    public void M()
                                    {
                                    }
                                }

                                public class OtherAttribute : Attribute
                                {
                                    public int Value { get; set; }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public class C
                                  {
                                      private int Value;

                                  #if NEVER
                                      private int _count;
                                  #endif
                                  }

                                  public class User
                                  {
                                      [Other(Value = 1)]
                                      public void M()
                                      {
                                      }
                                  }

                                  public class OtherAttribute : Attribute
                                  {
                                      public int Value { get; set; }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testData, resultData, endOfLine);
    }

    /// <summary>
    /// Verifies that the file that holds the name decides about the conditional directive, here the file of another
    /// part: the diagnostic is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForANamedArgumentInAnotherFileThatHoldsAConditionalDirective(string endOfLine)
    {
        const string testData = """
                                using System;

                                public partial class C
                                {
                                    public int {|RH2005:Value|};
                                }

                                public class OtherAttribute : Attribute
                                {
                                    public int Value { get; set; }
                                }
                                """;

        const string otherPart = """
                                 public partial class C
                                 {
                                 #if NEVER
                                     private int _count;
                                 #endif

                                     [Other(Value = 1)]
                                     public void M()
                                     {
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(testData, endOfLine),
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", ConvertEndOfLine(otherPart, endOfLine)));
                         test.FixedState.Sources.Add(("/0/Test1.cs", ConvertEndOfLine(otherPart, endOfLine)));
                     });
    }

    /// <summary>
    /// Verifies that a conditional directive in the file of the field does not make a named argument count in another
    /// file: the fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyFixIsOfferedForANamedArgumentInAnotherFileWithoutAConditionalDirective(string endOfLine)
    {
        const string testData = """
                                using System;

                                public partial class C
                                {
                                    public int {|RH2005:Value|};

                                #if NEVER
                                    private int _count;
                                #endif
                                }

                                public class OtherAttribute : Attribute
                                {
                                    public int Value { get; set; }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public partial class C
                                  {
                                      private int Value;

                                  #if NEVER
                                      private int _count;
                                  #endif
                                  }

                                  public class OtherAttribute : Attribute
                                  {
                                      public int Value { get; set; }
                                  }
                                  """;

        const string otherPart = """
                                 public partial class C
                                 {
                                     [Other(Value = 1)]
                                     public void M()
                                     {
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(resultData, endOfLine),
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", ConvertEndOfLine(otherPart, endOfLine)));
                         test.FixedState.Sources.Add(("/0/Test1.cs", ConvertEndOfLine(otherPart, endOfLine)));
                     });
    }

    /// <summary>
    /// Verifies a named argument in an attribute list that a conditional directive excludes, in every spelling and with
    /// a directive between the name and the equals sign: the diagnostic is reported, and no code fix is offered
    /// </summary>
    /// <param name="attribute">Excluded attribute list</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(ExcludedNamedArguments))]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForAnExcludedNamedArgument(string attribute, string endOfLine)
    {
        const string testData = """
                                using System;

                                public class MyAttribute : Attribute
                                {
                                    public int {|RH2005:Value|};

                                #if NEVER
                                    ATTRIBUTE
                                #endif
                                    public void M()
                                    {
                                    }
                                }

                                public class DerivedAttribute : MyAttribute
                                {
                                }
                                """;

        await VerifyNoFixIsOfferedInEitherBuild(testData.Replace("ATTRIBUTE", attribute), endOfLine);
    }

    /// <summary>
    /// Verifies an attribute of which a conditional directive excludes only the named argument: the diagnostic is
    /// reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForANamedArgumentExcludedInsideItsAttribute(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class MyAttribute : Attribute
                                {
                                    public int {|RH2005:Value|};

                                    [My(
                                #if NEVER
                                        Value = 1
                                #endif
                                        )]
                                    public void M()
                                    {
                                    }
                                }
                                """;

        await VerifyNoFixIsOfferedInEitherBuild(testData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of excluded code that ends behind the name, with the equals sign in active
    /// code: the diagnostic is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForAnExcludedNameInFrontOfAnActiveEqualsSign(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class MyAttribute : Attribute
                                {
                                    public int {|RH2005:Value|};

                                    public int Other { get; set; }

                                    [My(
                                #if NEVER
                                        Value
                                #else
                                        Other
                                #endif
                                        = 1)]
                                    public void M()
                                    {
                                    }
                                }
                                """;

        await VerifyNoFixIsOfferedInEitherBuild(testData, endOfLine);
    }

    /// <summary>
    /// Verifies one declaration with two fields, of which an excluded named argument sets only the second: the
    /// diagnostic is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForAnExcludedNamedArgumentOfAnyFieldOfTheDeclaration(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class MyAttribute : Attribute
                                {
                                    public int {|RH2005:A|}, B;

                                #if NEVER
                                    [My(B = 1)]
                                #endif
                                    public void M()
                                    {
                                    }
                                }
                                """;

        await VerifyNoFixIsOfferedInEitherBuild(testData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of an excluded named argument in a type that is an attribute class only in
    /// the build that compiles it, also when a base class, another part, or a class name without the suffix makes it
    /// one: the diagnostic is reported, and no code fix is offered
    /// </summary>
    /// <param name="header">Declarations in front of the body of the type</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("public class MyAttribute\n#if NEVER\n    : Attribute\n#endif", "\n")]
    [DataRow("public class MyAttribute\n#if NEVER\n    : Attribute\n#endif", "\r\n")]
    [DataRow("public class Base\n#if NEVER\n    : Attribute\n#endif\n{\n}\n\npublic class MyAttribute : Base", "\n")]
    [DataRow("public class Base\n#if NEVER\n    : Attribute\n#endif\n{\n}\n\npublic class MyAttribute : Base", "\r\n")]
    [DataRow("#if NEVER\npublic partial class MyAttribute : Attribute\n{\n}\n#endif\n\npublic partial class MyAttribute", "\n")]
    [DataRow("#if NEVER\npublic partial class MyAttribute : Attribute\n{\n}\n#endif\n\npublic partial class MyAttribute", "\r\n")]
    [DataRow("public class My\n#if NEVER\n    : Attribute\n#endif", "\n")]
    [DataRow("public class My\n#if NEVER\n    : Attribute\n#endif", "\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForAnExcludedNamedArgumentInATypeThatIsAnAttributeClassOnlyInAnotherBuild(string header, string endOfLine)
    {
        const string testData = """
                                using System;

                                HEADER
                                {
                                    public int {|RH2005:Value|};

                                #if NEVER
                                    [My(Value = 1)]
                                #endif
                                    public void M()
                                    {
                                    }
                                }
                                """;

        await VerifyNoFixIsOfferedInEitherBuild(testData.Replace("HEADER", header), endOfLine);
    }

    /// <summary>
    /// Verifies an excluded named argument that sets a field which is <see langword="readonly"/> only in the analyzed
    /// build: the diagnostic is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForAnExcludedNamedArgumentOfAFieldThatIsReadonlyInTheAnalyzedBuild(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class MyAttribute : Attribute
                                {
                                    public
                                #if !NEVER
                                        readonly
                                #endif
                                        int {|RH2005:Value|};

                                #if NEVER
                                    [My(Value = 1)]
                                #endif
                                    public void M()
                                    {
                                    }
                                }
                                """;

        await VerifyNoFixIsOfferedInEitherBuild(testData, endOfLine);
    }

    /// <summary>
    /// Verifies an excluded named argument in another part of the type in another document: the diagnostic is reported,
    /// and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForAnExcludedNamedArgumentInAnotherPartInAnotherDocument(string endOfLine)
    {
        const string testData = """
                                using System;

                                public partial class MyAttribute : Attribute
                                {
                                    public int {|RH2005:Value|};
                                }
                                """;

        const string otherPart = """
                                 public partial class MyAttribute
                                 {
                                 #if NEVER
                                     [My(Value = 1)]
                                 #endif
                                     public void M()
                                     {
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(testData, endOfLine),
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", ConvertEndOfLine(otherPart, endOfLine)));
                         test.FixedState.Sources.Add(("/0/Test1.cs", ConvertEndOfLine(otherPart, endOfLine)));
                     });
    }

    /// <summary>
    /// Verifies the specification example of an excluded assignment of the field, which counts although no attribute
    /// holds it: the diagnostic is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForAnExcludedAssignment(string endOfLine)
    {
        const string testData = """
                                public class C
                                {
                                    public int {|RH2005:Value|};

                                    public void Reset()
                                    {
                                #if NEVER
                                        Value = 1;
                                #endif
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies an excluded second declaration of the field with an initializer: the diagnostic is reported, and no
    /// code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyNoFixIsOfferedForAnExcludedDeclarationWithAnInitializer(string endOfLine)
    {
        const string testData = """
                                public class C
                                {
                                #if NEVER
                                    public int Value = 1;
                                #else
                                    public int {|RH2005:Value|};
                                #endif
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of excluded mentions of the field that neither an equals sign nor a directive
    /// follows, next to an active <c>nameof</c> and an active assignment: the fix is offered, and only the
    /// accessibility changes
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH2005-007")]
    public async Task VerifyFixIsOfferedForMentionsThatNeitherAnEqualsSignNorADirectiveFollows(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    public int {|RH2005:Value|};

                                    [Obsolete(nameof(Value))]
                                    public int Read()
                                    {
                                        Value = 1;
                                #if NEVER
                                        if (Value == 1)
                                        {
                                            return Value;
                                        }
                                #endif
                                        return 0;
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public class C
                                  {
                                      private int Value;

                                      [Obsolete(nameof(Value))]
                                      public int Read()
                                      {
                                          Value = 1;
                                  #if NEVER
                                          if (Value == 1)
                                          {
                                              return Value;
                                          }
                                  #endif
                                          return 0;
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testData, resultData, endOfLine);
    }

    /// <summary>
    /// Verifies excluded code in which another token follows the name, or which holds the text only in a comment, in a
    /// literal, or as part of a longer name: the fix is offered, and only the accessibility changes
    /// </summary>
    /// <param name="code">Excluded code</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(ExcludedCodeWithoutTheNameInFrontOfAnEqualsSign))]
    [Requirement("RH2005-007")]
    public async Task VerifyFixIsOfferedForExcludedCodeThatHoldsNoNameInFrontOfAnEqualsSign(string code, string endOfLine)
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    public int {|RH2005:Value|};

                                    public void M()
                                    {
                                #if NEVER
                                        CODE
                                #endif
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public class C
                                  {
                                      private int Value;

                                      public void M()
                                      {
                                  #if NEVER
                                          CODE
                                  #endif
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testData.Replace("CODE", code), resultData.Replace("CODE", code), endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                using System;

                                public class MyAttribute : Attribute
                                {
                                    public int {|#0:First|};

                                    public int {|#1:Second|};

                                    [Obsolete(nameof(First))]
                                    public void M()
                                    {
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  public class MyAttribute : Attribute
                                  {
                                      private int First;

                                      private int Second;

                                      [Obsolete(nameof(First))]
                                      public void M()
                                      {
                                      }
                                  }
                                  """;

        return new FixAllScenario(testData, resultData, Diagnostics(RH2005FieldsMustBePrivateAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}