using System.Text.RegularExpressions;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.LineBreaks;
using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.LineBreaks;

/// <summary>
/// Tests for the line-break subphase rewriters orchestrated by <see cref="LineBreakPhase"/>
/// </summary>
[TestClass]
public class LineBreakRewriterTests
{
    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that K&amp;R-style open braces are moved to their own line (Allman style)
    /// </summary>
    [TestMethod]
    public void PlacesOpenBraceOnNewLine()
    {
        // Arrange
        const string input = """
                             class Foo {
                                 void Bar() {
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — open braces must be on their own lines
        Assert.DoesNotContain("Foo {", result, "K&R-style class brace should be converted to Allman.");

        Assert.DoesNotContain("Bar() {", result, "K&R-style method brace should be converted to Allman.");
    }

    /// <summary>
    /// Verifies that close braces that are not on their own line are moved to a new line
    /// </summary>
    [TestMethod]
    public void PlacesCloseBraceOnNewLine()
    {
        // Arrange — close brace immediately follows a statement on the same line
        const string input = """
                             class Foo
                             {
                                 void Bar()
                                 { return; }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — close brace should be on its own line, not on the same line as "return;"
        Assert.DoesNotContain("return; }", result, "Close brace should not be on the same line as a statement.");
    }

    /// <summary>
    /// Verifies that code already in Allman brace style is preserved without modification
    /// </summary>
    [TestMethod]
    public void PreservesAllmanStyleBraces()
    {
        // Arrange
        const string input = """
                             class Foo
                             {
                                 void Bar()
                                 {
                                     var x = 1;
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — output should match input since braces are already Allman-style
        Assert.AreEqual(input, result, "Already Allman-style code should not be modified.");
    }

    /// <summary>
    /// Verifies that K&amp;R-style braces on a conversion operator are moved to their own line (Allman style)
    /// </summary>
    [TestMethod]
    public void PlacesConversionOperatorBraceOnNewLine()
    {
        // Arrange
        const string input = """
                             class Foo
                             {
                                 public static implicit operator int(Foo foo) {
                                     return 0;
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — open brace must be moved off the declaration line
        Assert.DoesNotContain("operator int(Foo foo) {", result, "K&R-style conversion operator brace should be converted to Allman.");
    }

    /// <summary>
    /// Verifies that a conversion operator's parameter list opener is collapsed onto the declaration line
    /// </summary>
    [TestMethod]
    public void CollapsesConversionOperatorParameterListOpener()
    {
        // Arrange — open parenthesis pushed onto its own line
        const string input = """
                             class Foo
                             {
                                 public static implicit operator int
                                 (Foo foo)
                                 {
                                     return 0;
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — the parameter list opener must rejoin the declaration line
        Assert.Contains("operator int(Foo foo)", result, "Conversion operator parameter list opener should be collapsed onto the declaration line.");
    }

    /// <summary>
    /// Verifies previous-token trailing line-break ownership for type, extension, and anonymous-method parameter lists
    /// under LF and CRLF, including second-pass stability
    /// </summary>
    [TestMethod]
    public void CollapsesSourceDerivedParameterListOpeningGapsAndIsIdempotent()
    {
        const string source = """
                              class ClassExample
                              (int value)
                              {
                              }

                              struct StructExample
                              (int value)
                              {
                              }

                              interface InterfaceExample
                              (int value)
                              {
                              }

                              static class Extensions
                              {
                                  extension
                                  (string value)
                                  {
                                  }
                              }

                              class AnonymousMethodExample
                              {
                                  System.Func<int, int> Transform = delegate
                                  (int value)
                                  {
                                      return value;
                                  };
                              }
                              """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var input = source.Replace("\r\n", "\n").Replace("\n", endOfLine);
            var formatted = ExecuteLineBreakPhase(input, endOfLine);
            var reformatted = ExecuteLineBreakPhase(formatted, endOfLine);

            Assert.Contains("class ClassExample(int value)", formatted);
            Assert.Contains("struct StructExample(int value)", formatted);
            Assert.Contains("interface InterfaceExample(int value)", formatted);
            Assert.Contains("extension(string value)", formatted);
            Assert.Contains("delegate(int value)", formatted);
            Assert.AreEqual(formatted, reformatted, "The opening-gap rewrite must be stable on a second pass.");
        }
    }

    /// <summary>
    /// Verifies that a comment and a directive in front of the opening parenthesis of a primary constructor's parameter list are
    /// refused as unsupported before the line-break phase runs, so the join of the parenthesis onto the declaration line never
    /// meets them; the input is returned unchanged under LF and CRLF
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void SourceDerivedParameterListOpeningGapsWithACommentOrDirectiveAreRefused()
    {
        const string source = """
                              class Commented // keep
                              (int value)
                              {
                              }

                              class Directed
                              #if true
                              #endif
                              (int value)
                              {
                              }
                              """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var input = source.Replace("\r\n", "\n").Replace("\n", endOfLine);

            foreach (var declaration in input.Split($"{endOfLine}{endOfLine}"))
            {
                var result = ReihitsuFormatter.FormatSyntaxTree(CSharpSyntaxTree.ParseText(declaration,
                                                                                           cancellationToken: TestContext.CancellationToken),
                                                                cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(declaration, result.Output.ToString(), "The formatter must return a refused input unchanged.");
                Assert.AreEqual("a comment or directive in front of the ( of a parameter list", result.Unsupported?.Reason);
            }
        }
    }

    /// <summary>
    /// Verifies closing-parenthesis parity for every direct parameter-list parent under LF and CRLF, including
    /// second-pass stability
    /// </summary>
    [TestMethod]
    public void CollapsesParameterListClosingGapsForEveryDirectParentAndIsIdempotent()
    {
        const string source = """
                              delegate void Handler(int value
                              );

                              record RecordExample(int value
                              );

                              record struct RecordStructExample(int value
                              );

                              class ClassExample(int value
                              )
                              {
                                  ClassExample(int value, bool enabled
                                  )
                                  {
                                  }

                                  ~ClassExample(
                                  )
                                  {
                                  }

                                  void Method(int value
                                  )
                                  {
                                      void Local(int item
                                      )
                                      {
                                      }

                                      System.Func<int, int> parenthesized = (int item
                                      ) => item;
                                      System.Func<int, int> anonymous = delegate(int item
                                      )
                                      {
                                          return item;
                                      };
                                  }

                                  public static ClassExample operator +(ClassExample left, ClassExample right
                                  ) => left;

                                  public static implicit operator int(ClassExample value
                                  ) => 0;
                              }

                              struct StructExample(int value
                              )
                              {
                              }

                              interface InterfaceExample(int value
                              )
                              {
                              }

                              static class Extensions
                              {
                                  extension(string value
                                  )
                                  {
                                  }
                              }
                              """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var input = source.Replace("\r\n", "\n").Replace("\n", endOfLine);
            var formatted = ExecuteLineBreakPhase(input, endOfLine);
            var reformatted = ExecuteLineBreakPhase(formatted, endOfLine);

            Assert.Contains("Handler(int value)", formatted);
            Assert.Contains("RecordExample(int value)", formatted);
            Assert.Contains("RecordStructExample(int value)", formatted);
            Assert.Contains("class ClassExample(int value)", formatted);
            Assert.Contains("ClassExample(int value, bool enabled)", formatted);
            Assert.Contains("~ClassExample()", formatted);
            Assert.Contains("Method(int value)", formatted);
            Assert.Contains("Local(int item)", formatted);
            Assert.Contains("(int item) => item", formatted);
            Assert.Contains("delegate(int item)", formatted);
            Assert.Contains("operator +(ClassExample left, ClassExample right)", formatted);
            Assert.Contains("operator int(ClassExample value)", formatted);
            Assert.Contains("struct StructExample(int value)", formatted);
            Assert.Contains("interface InterfaceExample(int value)", formatted);
            Assert.Contains("extension(string value)", formatted);
            Assert.AreEqual(formatted, reformatted, "The closing-gap rewrite must be stable on a second pass.");
        }
    }

    /// <summary>
    /// Verifies that K&amp;R-style braces on a destructor are moved to their own line (Allman style)
    /// </summary>
    [TestMethod]
    public void PlacesDestructorBraceOnNewLine()
    {
        // Arrange
        const string input = """
                             class Foo
                             {
                                 ~Foo() {
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — open brace must be moved off the declaration line
        Assert.DoesNotContain("~Foo() {", result, "K&R-style destructor brace should be converted to Allman.");
    }

    /// <summary>
    /// Verifies that empty blocks with K&amp;R-style braces are correctly reformatted
    /// </summary>
    [TestMethod]
    public void HandlesEmptyBlock()
    {
        // Arrange
        const string input = """
                             class Foo {
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — open brace should be on its own line
        Assert.DoesNotContain("Foo {", result, "Open brace of empty block should not remain on the declaration line.");
    }

    /// <summary>
    /// Verifies that nested braces are all converted to Allman style
    /// </summary>
    [TestMethod]
    public void HandlesNestedBraces()
    {
        // Arrange — K&R braces at multiple nesting levels
        const string input = """
                             namespace Ns {
                                 class Foo {
                                     void Bar() {
                                         if (true) {
                                         }
                                     }
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — no K&R braces should remain
        Assert.DoesNotContain("Ns {", result, "Namespace K&R brace should be converted.");

        Assert.DoesNotContain("Foo {", result, "Class K&R brace should be converted.");

        Assert.DoesNotContain("Bar() {", result, "Method K&R brace should be converted.");

        Assert.DoesNotContain("(true) {", result, "If-statement K&R brace should be converted.");
    }

    /// <summary>
    /// Verifies that a multi-line method chain collapses the first link to the root
    /// and keeps subsequent links on their own lines
    /// </summary>
    [TestMethod]
    public void BreaksLongMethodChain()
    {
        // Arrange — chain where the first dot is on a new line
        const string input = """
                             class Foo
                             {
                                 void Bar()
                                 {
                                     var x = source
                                         .Where(i => i > 0)
                                         .Select(i => i * 2)
                                         .ToList();
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — first chain link should be collapsed to the root line
        Assert.Contains("source.Where", result, "First chain link should be collapsed to the same line as the root.");
    }

    /// <summary>
    /// Verifies that conditional access chains with invocations are normalized
    /// so that the <c>?.</c> tokens are kept together
    /// </summary>
    [TestMethod]
    public void HandlesConditionalAccessChain()
    {
        // Arrange — conditional access with member binding on separate line
        const string input = """
                             class Foo
                             {
                                 void Bar()
                                 {
                                     var x = obj?
                                         .Method1()
                                         .Method2();
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — the ?. should be collapsed together (no line break between ? and .)
        Assert.Contains("obj?.Method1()", result, "Conditional access ?. should be collapsed onto the same line.");
    }

    /// <summary>
    /// Verifies that short single-line statements are not broken across lines
    /// </summary>
    [TestMethod]
    public void PreservesShortStatements()
    {
        // Arrange
        const string input = """
                             class Foo
                             {
                                 void Bar()
                                 {
                                     var x = 1;
                                     var y = x + 2;
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — short statements should remain unchanged
        Assert.AreEqual(input, result, "Short statements should not be modified.");
    }

    /// <summary>
    /// Verifies that property accessor lists with bodies have braces placed on their own lines,
    /// while auto-property accessor lists are preserved inline
    /// </summary>
    [TestMethod]
    public void HandlesPropertyAccessors()
    {
        // Arrange — auto-property should stay inline; bodied accessor should get Allman braces
        const string input = """
                             class Foo
                             {
                                 public int AutoProp { get; set; }

                                 public int BodyProp {
                                     get {
                                         return 42;
                                     }
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — auto-property stays inline
        Assert.Contains("{ get; set; }", result, "Auto-property accessor list should stay inline.");

        // Bodied property should have Allman-style braces
        Assert.DoesNotContain("BodyProp {", result, "Bodied property accessor should have Allman-style braces.");
    }

    /// <summary>
    /// Verifies that a multi-line auto-property with only <c>get;</c> collapses to one line, joined to the declaration without
    /// whitespace while the gaps already on one line keep theirs
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public void CollapsesGetOnlyAutoPropertyToSingleLine()
    {
        // Arrange
        const string input = """
                             class Foo
                             {
                                 public int Prop
                                 { get; }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert
        Assert.Contains("public int Prop{ get; }", result, "Get-only auto-property should be on one line.");
        Assert.DoesNotContain($"Prop{Environment.NewLine}                                 {{ get; }}",
                              result,
                              "Get-only auto-property should not remain split across lines.");
    }

    /// <summary>
    /// Verifies that a multi-line auto-property with <c>get;</c>/<c>set;</c> collapses to one line, joined to the declaration
    /// without whitespace while the gaps already on one line keep theirs
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public void CollapsesGetSetAutoPropertyToSingleLine()
    {
        // Arrange
        const string input = """
                             class Foo
                             {
                                 public int Prop
                                 { get; set; }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert
        Assert.Contains("public int Prop{ get; set; }", result, "Get/set auto-property should be on one line.");
        Assert.DoesNotContain($"Prop{Environment.NewLine}                                 {{ get; set; }}",
                              result,
                              "Get/set auto-property should not remain split across lines.");
    }

    /// <summary>
    /// Verifies that an auto-property whose initializer wraps onto multiple lines keeps the
    /// <c>{ get; set; }</c> accessor list on a single line.
    /// </summary>
    [TestMethod]
    public void KeepsAutoPropertyAccessorListInlineWhenInitializerWraps()
    {
        // Arrange
        const string input = """
                             public class C
                             {
                                 public System.Collections.Generic.List Items { get; set; } = new System.Collections.Generic.List { 1, 2, 3 };
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert
        Assert.Contains("Items { get; set; } =", result, "Auto-property accessor list should stay inline even when the initializer wraps.");
        Assert.DoesNotContain($"Items{Environment.NewLine}", result, "Auto-property accessor list should not be expanded onto its own lines.");
    }

    /// <summary>
    /// Verifies that a multi-line auto-property with property attributes collapses to one line, every join written without
    /// whitespace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public void CollapsesPropertyAttributedAutoPropertyToSingleLine()
    {
        // Arrange
        const string input = """
                             class TestAttribute : System.Attribute
                             {
                             }

                             class Foo
                             {
                                 [Test]
                                 public int Prop
                                 {
                                     get;
                                     set;
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert
        Assert.Contains("[Test]", result, "Property attribute should be preserved.");
        Assert.Contains("public int Prop{get;set;}", result, "Property-attributed auto-property should be on one line.");
    }

    /// <summary>
    /// Verifies that a multi-line auto-property with accessor attributes is left exactly as written. An
    /// accessor carrying its own attribute list is no longer simple, so RH5408's collapse must not force it
    /// onto one line.
    /// </summary>
    [TestMethod]
    public void LeavesAccessorAttributedAutoPropertyAsWritten()
    {
        // Arrange
        const string input = """
                             class TestAttribute : System.Attribute
                             {
                             }

                             class Foo
                             {
                                 public int Prop
                                 {
                                     [Test]
                                     get;
                                     [Test]
                                     set;
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert
        Assert.Contains("""
                        public int Prop
                            {
                                [Test]
                                get;
                                [Test]
                                set;
                            }
                        """,
                        result,
                        "Accessor-attributed auto-property should be left multi-line, as written.");
    }

    /// <summary>
    /// Verifies that a single-line auto-property with target-scoped accessor attributes stays on one line
    /// </summary>
    [TestMethod]
    public void KeepsSingleLineAccessorAttributedAutoPropertyOnOneLine()
    {
        // Arrange — already single-line; the attribute phase must not re-break it
        const string input = """
                             public class C
                             {
                                 public int Value { [field: System.Obsolete] get; set; }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert
        Assert.Contains("public int Value { [field: System.Obsolete] get; set; }",
                        result,
                        "Single-line accessor-attributed auto-property should stay on one line.");
    }

    /// <summary>
    /// Verifies that merging accessor attribute lists keeps a single-line auto-property on one line
    /// </summary>
    [TestMethod]
    public void KeepsSingleLineAutoPropertyOnOneLineWhenMergingAccessorAttributeLists()
    {
        // Arrange — two accessor attribute lists must merge without breaking the single-line property
        const string input = """
                             public class C
                             {
                                 public int Value { [First] [Second] get; set; }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — the line-break phase merges the lists; comma spacing is applied by a later phase
        Assert.Contains("public int Value { [First,Second] get; set; }",
                        result,
                        "Merging accessor attribute lists should keep the property on one line.");
    }

    /// <summary>
    /// Verifies that properties with bodied accessors are not collapsed to one line
    /// </summary>
    [TestMethod]
    public void DoesNotCollapsePropertyWithAccessorBody()
    {
        // Arrange
        const string input = """
                             class Foo
                             {
                                 public int Prop
                                 {
                                     get
                                     {
                                         return 1;
                                     }
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert
        Assert.DoesNotContain("public int Prop { get; }", result, "Properties with accessor bodies must not be treated as auto-properties.");
        Assert.Contains("return 1;", result, "Accessor body should be preserved.");
    }

    /// <summary>
    /// Verifies that auto-properties with comment trivia are not collapsed to one line
    /// </summary>
    [TestMethod]
    public void DoesNotCollapseAutoPropertyWithCommentTrivia()
    {
        // Arrange
        const string input = """
                             class Foo
                             {
                                 public int Prop
                                 {
                                     // Comment
                                     get;
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert
        Assert.DoesNotContain("public int Prop { get; }", result, "Commented auto-properties must not be collapsed by the formatter.");
        Assert.Contains("// Comment", result, "Comment trivia should be preserved.");
    }

    /// <summary>
    /// Verifies that an auto-property whose wrapped generic type refuses the join — an interior
    /// comment sits inside the type-argument list — keeps its signature wrapped, and that its
    /// accessor list collapses onto the line the declaration ends on, every join written without
    /// whitespace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-BREAK-031")]
    public void CollapsesAutoPropertyWithRefusedJoinSignatureOntoTheNameLine()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class Foo
                             {
                                 public Dictionary<string, // key
                                                   string> Prop
                                 {
                                     get;
                                     set;
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert
        Assert.Contains("Dictionary<string, // key", result, "The interior comment must refuse the join and stay in place.");
        Assert.Contains("string> Prop{get;set;}", result, "The accessor list must collapse onto the line the declaration ends on.");
    }

    /// <summary>
    /// Verifies that an auto-property whose wrapped generic type can safely join — no interior
    /// comment or directive — has its signature joined onto one line and its accessor list
    /// collapsed onto the line the declaration ends on.
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public void CollapsesAutoPropertyWithJoinableWrappedSignature()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class Foo
                             {
                                 public Dictionary<string,
                                                   string> Prop
                                 {
                                     get;
                                     set;
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert
        // No space after the comma and none at the joins of the accessor list: HorizontalSpacingPhase
        // runs after LineBreakPhase, so this phase-level result is unspaced. Only the join and the
        // accessor-list collapse belong to LineBreakPhase; the spaces belong to a later phase and are
        // covered separately by the full-pipeline regression tests.
        Assert.Contains("Dictionary<string,string> Prop{get;set;}", result, "A joinable signature should collapse onto one line.");
    }

    /// <summary>
    /// Verifies that expression-bodied properties are not converted into accessor-list auto-properties
    /// </summary>
    [TestMethod]
    public void DoesNotRewriteExpressionBodiedPropertyAsAccessorList()
    {
        // Arrange
        const string input = """
                             class Foo
                             {
                                 public int Prop => 1;
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert
        Assert.AreEqual(input, result, "Expression-bodied properties should remain expression-bodied.");
    }

    /// <summary>
    /// Verifies that switch expressions move braces onto their own lines
    /// </summary>
    [TestMethod]
    public void PlacesSwitchExpressionBracesOnOwnLines()
    {
        // Arrange
        const string input = """
                             class Foo
                             {
                                 string Bar(int x)
                                 {
                                     return x switch {
                                         1 => "one",
                                         2 => "two",
                                         _ => "other"
                                      };
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert
        Assert.DoesNotContain("x switch {", result, "Switch expression opening brace should be moved to its own line.");
        Assert.Contains("return x switch\n{",
                        result.Replace("\r\n", "\n").Replace(" \n", "\n"),
                        "Switch expression opening brace should be moved to the next line before indentation is applied.");
        Assert.Contains("1 => \"one\"", result, "Switch arms should be preserved.");
    }

    /// <summary>
    /// Verifies that LINQ query expressions are handled without errors and
    /// their surrounding block braces are correctly placed
    /// </summary>
    [TestMethod]
    public void HandlesLinqQueryExpressions()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class Foo
                             {
                                 void Bar()
                                 {
                                     var q = from x in new[] { 1, 2, 3 }
                                             where x > 1
                                             select x;
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — LINQ query should be preserved
        Assert.Contains("from x in", result, "LINQ from clause should be preserved.");

        Assert.Contains("where x > 1", result, "LINQ where clause should be preserved.");

        Assert.Contains("select x", result, "LINQ select clause should be preserved.");
    }

    /// <summary>
    /// Verifies that string literals are not altered by the line break phase
    /// </summary>
    [TestMethod]
    public void PreservesStringLiterals()
    {
        // Arrange — verbatim and raw string literals with embedded braces/newlines
        const string input = """
                             class Foo
                             {
                                 void Bar()
                                 {
                                     var s1 = "hello { world }";
                                     var s2 = @"multi
                             line
                             string";
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — string content should be unchanged
        Assert.Contains("\"hello { world }\"", result, "Regular string literal should be preserved.");

        Assert.Contains($"@\"multi{Environment.NewLine}line{Environment.NewLine}string\"", result, "Verbatim string literal should be preserved.");
    }

    /// <summary>
    /// Verifies that binary operators at the end of a line are moved to the beginning
    /// of the next line
    /// </summary>
    [TestMethod]
    public void NormalizesBinaryOperatorPosition()
    {
        // Arrange — operator at end of line
        const string input = """
                             class Foo
                             {
                                 void Bar()
                                 {
                                     var x = 1 +
                                         2;
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — operator should be at the start of the continuation line, not at end of previous
        Assert.DoesNotContain($"1 +{Environment.NewLine}", result, "Binary operator should not remain at end of line.");

        Assert.Contains($"1 {Environment.NewLine}", result, "Line break should be after the left operand.");
    }

    /// <summary>
    /// Verifies that constructor initializers are placed on new lines
    /// </summary>
    [TestMethod]
    public void EnsuresConstructorInitializerOnNewLine()
    {
        // Arrange — constructor initializer on same line
        const string input = """
                             class Foo
                             {
                                 Foo(int x) : base()
                                 {
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — colon should be on a new line
        Assert.DoesNotContain("(int x) : base()", result, "Constructor initializer should be moved to a new line.");

        Assert.Contains(": base()", result, "Constructor initializer colon should still be present.");
    }

    /// <summary>
    /// Verifies that generic constraint clauses (<c>where T :</c>) are placed on new lines
    /// </summary>
    [TestMethod]
    public void EnsuresGenericConstraintsOnNewLines()
    {
        // Arrange — where clause on same line as declaration
        const string input = """
                             class Foo<T> where T : class
                             {
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — where clause should be on its own line
        Assert.DoesNotContain("Foo<T> where", result, "Generic constraint should be moved to a new line.");

        Assert.Contains("where T : class", result, "Generic constraint content should be preserved.");
    }

    /// <summary>
    /// Verifies that multi-line expression-bodied properties collapse to a single line, the arrow joined to the name without
    /// whitespace while the gap behind it, already on one line, keeps its space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public void CollapsesExpressionBodiedProperty()
    {
        // Arrange — expression-bodied property split across lines
        const string input = """
                             class Foo
                             {
                                 public int Value
                                     => 42;
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — property should be collapsed to a single line
        Assert.Contains("Value=> 42;", result, "Expression-bodied property should be collapsed to a single line.");

        Assert.DoesNotContain($"Value{Environment.NewLine}",
                              result,
                              "Expression-bodied property should not keep the property name on a separate line.");
    }

    /// <summary>
    /// Verifies that single-line argument lists are not modified
    /// </summary>
    [TestMethod]
    public void PreservesSingleLineArgumentList()
    {
        // Arrange
        const string input = """
                             class Foo
                             {
                                 void Bar()
                                 {
                                     Call("a", "b", "c");
                                 }

                                 void Call(string a, string b, string c) { }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — single-line arguments should not be split
        Assert.Contains("""Call("a", "b", "c")""", result, "Single-line argument list should not be modified.");
    }

    /// <summary>
    /// Verifies that an argument list where each argument is already on its own line
    /// is not modified
    /// </summary>
    [TestMethod]
    public void PreservesArgumentsAlreadyOnSeparateLines()
    {
        // Arrange
        const string input = """
                             class Foo
                             {
                                 void Bar()
                                 {
                                     Call("a",
                                          "b",
                                          "c");
                                 }

                                 void Call(string a, string b, string c) { }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — already on separate lines should be preserved
        Assert.Contains("""Call("a",""", result, "First argument should stay on same line as call.");
    }

    /// <summary>
    /// Verifies that a multi-line argument list where some arguments share a line
    /// is split so each argument starts on its own line
    /// </summary>
    [TestMethod]
    public void SplitsMixedLineArguments()
    {
        // Arrange — "a" and "b" on same line, "c" on new line
        const string input = """
                             class Foo
                             {
                                 void Bar()
                                 {
                                     Call("a", "b",
                                          "c");
                                 }

                                 void Call(string a, string b, string c) { }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — the comma after "a" should now have an end-of-line
        Assert.DoesNotContain("""a", "b""", result, "Arguments sharing a line should be split to separate lines.");
    }

    /// <summary>
    /// Verifies that the first argument is collapsed to the same line as the opening parenthesis
    /// when it starts on a new line
    /// </summary>
    [TestMethod]
    public void CollapsesFirstArgumentToSameLine()
    {
        // Arrange — first argument on new line
        const string input = """
                             class Foo
                             {
                                 void Bar()
                                 {
                                     Call(
                                         "a",
                                         "b");
                                 }

                                 void Call(string a, string b) { }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — first argument should be on same line as Call(
        Assert.Contains("""Call("a",""", result, "First argument should be collapsed to same line as opening parenthesis.");
    }

    /// <summary>
    /// Verifies that single-line parameter lists are not modified
    /// </summary>
    [TestMethod]
    public void PreservesSingleLineParameterList()
    {
        // Arrange
        const string input = """
                             class Foo
                             {
                                 void Bar(int a, int b, int c)
                                 {
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — single-line parameter list should not be split
        Assert.Contains("Bar(int a, int b, int c)", result, "Single-line parameter list should not be modified.");
    }

    /// <summary>
    /// Verifies that a multi-line parameter list where some parameters share a line
    /// is split so each parameter starts on its own line
    /// </summary>
    [TestMethod]
    public void SplitsMixedLineParameters()
    {
        // Arrange — a and b on same line, c on new line
        const string input = """
                             class Foo
                             {
                                 void Bar(int a, int b,
                                          int c)
                                 {
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — parameters sharing a line should be split
        Assert.DoesNotContain("int a, int b,", result, "Parameters sharing a line should be split to separate lines.");
    }

    /// <summary>
    /// Verifies that inserted separator line breaks use the configured end-of-line sequence
    /// </summary>
    [TestMethod]
    public void SplitsMixedLineArgumentsUsingConfiguredLineFeed()
    {
        // Arrange
        const string input = "class Foo\n{\n    void Bar()\n    {\n        Call(\"a\", \"b\",\n             \"c\");\n    }\n\n    void Call(string a, string b, string c) { }\n}\n";

        // Act
        var result = ExecuteLineBreakPhase(input, "\n");

        // Assert
        // The line-break phase may leave whitespace in front of the line break it inserts; the cleanup phase removes it
        Assert.MatchesRegex(new Regex("Call\\(\"a\",[ ]*\n[ ]*\"b\",", RegexOptions.None, Regex.InfiniteMatchTimeout),
                            result,
                            "Inserted separator line breaks should use LF from the formatting context.");

        Assert.DoesNotContain("\r\n", result, "Inserted separator line breaks should not fall back to CRLF.");
    }

    /// <summary>
    /// Verifies that a variable declaration whose value starts on a new line after the equals sign
    /// is collapsed so the value begins on the same line as the equals sign; the join writes no whitespace, and a gap already on one line keeps its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public void CollapsesVariableValueToEqualsLine()
    {
        // Arrange — value on line after =
        const string input = """
                             class Foo
                             {
                                 void Bar()
                                 {
                                     var value =
                                         "test";
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — value must start on same line as =
        Assert.Contains("var value =\"test\";", result, "Value must start on the same line as the equals operator, joined without whitespace.");
    }

    /// <summary>
    /// Verifies that a variable declaration whose equals sign is on a new line after the variable name
    /// is collapsed so the equals sign is on the same line as the name; the join writes no whitespace, and a gap already on one line keeps its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public void CollapsesVariableEqualsToTargetLine()
    {
        // Arrange — = on line after variable name
        const string input = """
                             class Foo
                             {
                                 void Bar()
                                 {
                                     var value
                                         = "test";
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — = must be on the same line as the variable name
        Assert.Contains("var value= \"test\";", result, "Equals sign must be on the same line as the variable name, joined without whitespace.");
    }

    /// <summary>
    /// Verifies that a variable declaration where both the equals sign and the value
    /// are on separate lines is fully collapsed to a single assignment line; the join writes no whitespace, and a gap already on one line keeps its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public void CollapsesVariableEqualsAndValueToTargetLine()
    {
        // Arrange — = and value both on separate lines
        const string input = """
                             class Foo
                             {
                                 void Bar()
                                 {
                                     int x
                                         =
                                         42;
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — all three must end up on one line
        Assert.Contains("int x=42;", result, "Variable name, equals sign, and value must all be on the same line.");
    }

    /// <summary>
    /// Verifies that an assignment expression whose right-hand side starts on a new line
    /// after the equals sign is collapsed to the same line; the join writes no whitespace, and a gap already on one line keeps its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public void CollapsesAssignmentValueToEqualsLine()
    {
        // Arrange — right-hand side on line after =
        const string input = """
                             class Foo
                             {
                                 void Bar()
                                 {
                                     string result =
                                         CalculateValue();
                                 }

                                 string CalculateValue() { return "x"; }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — right-hand side must start on the same line as =
        Assert.Contains("string result =CalculateValue();", result, "Right-hand side must start on the same line as the equals operator.");
    }

    /// <summary>
    /// Verifies that an assignment expression whose equals sign is on a new line
    /// after the property target is collapsed so the equals sign is on the target line; the join writes no whitespace, and a gap already on one line keeps its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public void CollapsesPropertyAssignmentEqualsToTargetLine()
    {
        // Arrange — = on line after property name
        const string input = """
                             class Foo
                             {
                                 private string Value { get; set; }

                                 void Bar()
                                 {
                                     Value
                                         = "test";
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — = must be on the same line as the property target
        Assert.Contains("Value= \"test\";", result, "Equals sign must be on the same line as the assignment target.");
    }

    /// <summary>
    /// Verifies that a field declaration whose value starts on a new line after the equals sign
    /// is collapsed so the value begins on the same line as the equals sign; the join writes no whitespace, and a gap already on one line keeps its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public void CollapsesFieldValueToEqualsLine()
    {
        // Arrange — field with value on line after =
        const string input = """
                             class Foo
                             {
                                 private string _name =
                                     "default";
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — value must start on the same line as =
        Assert.Contains("_name =\"default\";", result, "Field value must start on the same line as the equals operator.");
    }

    /// <summary>
    /// Verifies that a member initialization whose value starts on a new line
    /// after the equals sign is collapsed to the same line; the join writes no whitespace, and a gap already on one line keeps its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public void CollapsesMemberInitializationValueToEqualsLine()
    {
        // Arrange — member init with value on new line
        const string input = """
                             class Foo
                             {
                                 void Bar()
                                 {
                                     var obj = new Foo
                                     {
                                         Name =
                                             "test"
                                     };
                                 }

                                 public string Name { get; set; }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — member init value must start on the same line as =
        Assert.Contains("Name =\"test\"", result, "Member initialization value must start on the same line as the equals operator.");
    }

    /// <summary>
    /// Verifies that an index assignment whose equals sign is on a new line
    /// after the index target is collapsed so the equals sign is on the target line; the join writes no whitespace, and a gap already on one line keeps its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public void CollapsesIndexAssignmentEqualsToTargetLine()
    {
        // Arrange — = on line after index target
        const string input = """
                             class Foo
                             {
                                 void Bar()
                                 {
                                     var values = new int[1];
                                     values[0]
                                         = 42;
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — = must be on the same line as the index target
        Assert.Contains("values[0]= 42;", result, "Equals sign must be on the same line as the index assignment target.");
    }

    /// <summary>
    /// Verifies that an already-correct single-line assignment is not modified
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    public void PreservesCorrectSingleLineAssignment()
    {
        // Arrange — already-correct assignment
        const string input = """
                             class Foo
                             {
                                 void Bar()
                                 {
                                     var value = "test";
                                     int x = 42;
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — nothing should change
        Assert.AreEqual(input, result, "Correct single-line assignments must not be modified.");
    }

    /// <summary>
    /// Verifies that an assignment whose value starts on the equals line but continues
    /// on subsequent lines is preserved without modification
    /// </summary>
    [TestMethod]
    public void PreservesMultilineValueStartingOnEqualsLine()
    {
        // Arrange — value starts on = line and continues below (allowed form)
        const string input = """
                             class Foo
                             {
                                 void Bar()
                                 {
                                     var result = SomeMethod("arg1",
                                                             "arg2");
                                 }

                                 string SomeMethod(string a, string b) { return a + b; }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — value already starts on = line; should not be altered
        Assert.Contains("var result = SomeMethod(\"arg1\",", result, "Value that starts on the equals line must not be moved.");
    }

    /// <summary>
    /// Verifies that a raw multiline string whose opening quotes start on the line after the equals sign
    /// is collapsed so the opening quotes begin on the same line as the equals sign; the join writes no whitespace, and a gap already on one line keeps its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public void CollapsesRawMultilineStringAssignmentToEqualsLine()
    {
        // Arrange — raw multiline string opening quotes on line after =
        const string input = "class Foo\n{\n    void Bar()\n    {\n        var text =\n            \"\"\"\n            Hello\n            \"\"\";\n    }\n}\n";

        // Act
        var result = ExecuteLineBreakPhase(input, "\n");

        // Assert — raw multiline string must start on the equals line
        Assert.Contains("var text =\"\"\"\n", result, "Raw multiline string opening quotes must be moved to the equals line.");
    }

    /// <summary>
    /// Verifies that an interpolated raw multiline string whose opening quotes start on the line after the equals sign
    /// is collapsed so the opening quotes begin on the same line as the equals sign; the join writes no whitespace, and a gap already on one line keeps its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-031")]
    public void CollapsesInterpolatedRawMultilineStringAssignmentToEqualsLine()
    {
        // Arrange — interpolated raw multiline string opening quotes on line after =
        const string input = "class Foo\n{\n    void Bar(string name)\n    {\n        var text =\n            $\"\"\"\n            Hello {name}\n            \"\"\";\n    }\n}\n";

        // Act
        var result = ExecuteLineBreakPhase(input, "\n");

        // Assert — interpolated raw multiline string must start on the equals line
        Assert.Contains("var text =$\"\"\"\n", result, "Interpolated raw multiline string opening quotes must be moved to the equals line.");
    }

    /// <summary>
    /// Verifies that a raw multiline string whose opening quotes already begin on the equals line is preserved
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    public void PreservesRawMultilineStringStartingOnEqualsLine()
    {
        // Arrange — raw multiline string opening quotes already on = line
        const string input = "class Foo\n{\n    void Bar()\n    {\n        var text = \"\"\"\n            Hello\n            \"\"\";\n    }\n}\n";

        // Act
        var result = ExecuteLineBreakPhase(input, "\n");

        // Assert — already-correct raw multiline string must not be modified
        Assert.AreEqual(input, result, "Raw multiline string opening quotes already on the equals line must be preserved.");
    }

    /// <summary>
    /// Verifies that collapsing extra blank lines before a control statement keeps a preceding line comment on its own line
    /// </summary>
    [TestMethod]
    public void CollapsingStatementGapPreservesCommentLineBeforeControlStatement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var value = 0;


                                     // Keep comment on its own line
                                     if (value > 0)
                                     {
                                     }
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert
        Assert.Contains("// Keep comment on its own line",
                        result,
                        "The line-break phase must preserve the comment text before the control statement.");
        Assert.DoesNotContain("// Keep comment on its own lineif",
                              result,
                              "The line-break phase must not merge the comment with the following control statement.");
    }

    /// <summary>
    /// Verifies that collapsing extra blank lines before a local declaration keeps a preceding line comment on its own line
    /// </summary>
    [TestMethod]
    public void CollapsingStatementGapPreservesCommentLineBeforeLocalDeclaration()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var value = 0;


                                     // Keep comment on its own line
                                     var next = value + 1;
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert
        Assert.Contains("// Keep comment on its own line", result, "The line-break phase must preserve the comment text before the declaration.");
        Assert.DoesNotContain("// Keep comment on its own linevar",
                              result,
                              "The line-break phase must not merge the comment with the following declaration.");
    }

    /// <summary>
    /// Verifies that a block brace in a switch section is moved to its own line even though the previous token lies outside the block node
    /// </summary>
    [TestMethod]
    public void PlacesSwitchSectionBlockBraceOnOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int value)
                                 {
                                     switch (value)
                                     {
                                         case 1: {
                                             break;
                                         }
                                     }
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert
        Assert.DoesNotContain("case 1: {", result, "Switch-section block braces should be moved onto their own line.");
    }

    /// <summary>
    /// Verifies that line-break normalization does not throw when braces are adjusted around a constructor base call containing a collection expression
    /// </summary>
    [TestMethod]
    public void PreservesConstructorBaseCallCollectionExpression()
    {
        // Arrange
        const string input = """
                             using System;

                             class ScheduledBatch : BatchBase
                             {
                                 public ScheduledBatch()
                                     : base([
                                                typeof(HealthCheckJob),
                                                typeof(IndexSyncJob),
                                                typeof(ReportAggregationJob)
                                            ])
                                 {
                                 }
                             }

                             class BatchBase
                             {
                                 public BatchBase(Type[] jobs)
                                 {
                                 }
                             }

                             class HealthCheckJob;
                             class IndexSyncJob;
                             class ReportAggregationJob;
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert
        Assert.AreEqual(input, result, "Constructor base calls with collection expressions should remain unchanged.");
    }

    /// <summary>
    /// Verifies that an opening parenthesis is collapsed onto the declaration line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-011")]
    public void CollapsesOpeningParenthesisToDeclarationLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M
                                 (int value)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int value)
                                    {
                                    }
                                }
                                """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert
        Assert.AreEqual(expected, result, "Opening parentheses should be collapsed onto the declaration line.");
    }

    /// <summary>
    /// Verifies that a comma moved onto the previous parameter line still keeps the next parameter on its own line
    /// </summary>
    [TestMethod]
    public void CollapsesMisplacedParameterCommaButKeepsListMultiline()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int first
                                        , int second)
                                 {
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert
        Assert.Contains("int first,", result, "The comma should be moved onto the previous parameter line.");
        Assert.DoesNotContain("int first, int second", result, "The parameter list should remain multiline after the comma is moved.");
    }

    /// <summary>
    /// Verifies that the outer argument list is split when a lambda argument wraps a
    /// multi-member anonymous object that the initializer rewriter already expanded to multiple lines
    /// </summary>
    [TestMethod]
    public void SplitsOuterArgumentsWhenLambdaContainsMultiMemberAnonymousObject()
    {
        // Arrange — single-line call; the initializer rewriter expands the anonymous object
        //           to multiple lines first, making the outer invocation multi-line,
        //           the list rewriter must then also split the outer arguments
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     table.PrimaryKey("PK_TableName", x => new { x.Column1, x.Column2 });
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — the comma after "PK_TableName" must be followed by a line break
        Assert.DoesNotContain("\"PK_TableName\", x =>",
                              result,
                              "When a lambda argument wraps a multi-member anonymous object, the outer argument list must be split.");
    }

    /// <summary>
    /// Verifies that the outer argument list is split when a lambda argument wraps an
    /// object initializer that the initializer rewriter expanded to multiple lines
    /// </summary>
    [TestMethod]
    public void SplitsOuterArgumentsWhenLambdaContainsMultiMemberObjectInitializer()
    {
        // Arrange — single-line call; the initializer rewriter expands the object initializer
        //           to multiple lines first, making the lambda body multi-line,
        //           the list rewriter must then also split the outer arguments
        const string input = """
                             using System;

                             class C
                             {
                                 void M()
                                 {
                                     Create("prefix", value => new Settings { Alpha = 1, Beta = 2 }, "suffix");
                                 }
                             }

                             class Settings
                             {
                                 public int Alpha { get; set; }

                                 public int Beta { get; set; }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — the comma after "prefix" must be followed by a line break
        Assert.DoesNotContain("\"prefix\", value =>",
                              result,
                              "When a lambda argument wraps a multi-member object initializer, the outer argument list must be split.");
    }

    /// <summary>
    /// Verifies that the outer argument list is split when a lambda argument wraps an
    /// invocation whose nested initializer becomes multi-line after child rewrites
    /// </summary>
    [TestMethod]
    public void SplitsOuterArgumentsWhenLambdaBodyInvocationBecomesMultiLine()
    {
        // Arrange — the nested anonymous object becomes multi-line first, causing the
        //           lambda expression body invocation to become multi-line as well,
        //           the list rewriter must then split the outer arguments
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     Call("first", value => Project(new { Alpha = 1, Beta = 2 }), "third");
                                 }

                                 object Project(object value)
                                 {
                                     return value;
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — the comma after "first" must be followed by a line break
        Assert.DoesNotContain("\"first\", value =>",
                              result,
                              "When a lambda body invocation becomes multi-line, the outer argument list must be split.");
    }

    /// <summary>
    /// Verifies that the outer argument list is split when a statement-lambda body becomes
    /// multi-line as the second argument
    /// </summary>
    [TestMethod]
    public void SplitsOuterArgumentsWhenStatementLambdaBodyBecomesMultiLine()
    {
        // Arrange — the statement lambda body is already multi-line, so the list rewriter
        //           must treat the whole argument as multi-line and split the outer arguments
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     Apply(entry => entry.Key == currentKey, entry =>
                                                                            {
                                                                                entry.State = nextState;
                                                                                entry.Payload = nextPayload;
                                                                            });
                                 }
                             }
                             """;

        // Act
        var result = ExecuteLineBreakPhase(input);

        // Assert — the comma after the first lambda argument must be followed by a line break
        Assert.DoesNotContain("currentKey, entry =>",
                              result,
                              "When a statement lambda argument is multi-line, the outer argument list must be split.");
    }

    /// <summary>
    /// Executes the <see cref="LineBreakPhase"/> on the given C# source text using the platform end-of-line sequence
    /// </summary>
    /// <param name="input">The C# source text to format</param>
    /// <returns>The formatted source text</returns>
    private string ExecuteLineBreakPhase(string input)
    {
        return ExecuteLineBreakPhase(input, Environment.NewLine);
    }

    /// <summary>
    /// Executes the <see cref="LineBreakPhase"/> on the given C# source text using an explicit end-of-line sequence
    /// </summary>
    /// <param name="input">The C# source text to format</param>
    /// <param name="endOfLine">The end-of-line sequence for the formatting context</param>
    /// <returns>The formatted source text</returns>
    private string ExecuteLineBreakPhase(string input,
                                         string endOfLine)
    {
        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);
        var context = new FormattingContext(endOfLine);
        var result = new LineBreakPhase().Execute(tree.GetRoot(TestContext.CancellationToken), context, TestContext.CancellationToken);

        return result.ToFullString();
    }

    #endregion // Methods
}