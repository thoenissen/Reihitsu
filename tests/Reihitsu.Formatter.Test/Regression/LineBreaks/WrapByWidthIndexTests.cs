using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests for operators in an index or in the size of an array on a line over the maximum line length (FMT-BREAK-101)
/// </summary>
[TestClass]
public class WrapByWidthIndexTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The maximum line length of the tests with short statements
    /// </summary>
    private const int MaximumLineLength = 40;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: the operators in an index stay, a call in it breaks, and the operators around an index break
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-101")]
    public void SpecExampleOperatorsInAnIndexStayAndACallInItBreaks()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(dynamic tokens, dynamic module, dynamic access, int column)
                                 {
                                     tokens[tokens.Count - 1] = module.DescriptionOfTheModuleAndOfEveryOwnerItHad;

                                     var entry = tokens[module.FirstPosition + module.Owner.Offset + module.Width + column];
                                     var found = tokens[access.Find(module.Name, module.Owner, module.Revision) - 1];
                                     var total = tokens[module.Count - 1] + tokens[module.Owner.Count - 1] + column;
                                     var width = access.GetWidthOfTheLongestLineOf(module.Name, module.Owner) - 1;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(dynamic tokens, dynamic module, dynamic access, int column)
                                    {
                                        tokens[tokens.Count - 1] = module.DescriptionOfTheModuleAndOfEveryOwnerItHad;

                                        var entry = tokens[module.FirstPosition + module.Owner.Offset + module.Width + column];
                                        var found = tokens[access.Find(module.Name,
                                                                       module.Owner,
                                                                       module.Revision) - 1];
                                        var total = tokens[module.Count - 1]
                                                    + tokens[module.Owner.Count - 1]
                                                    + column;
                                        var width = access.GetWidthOfTheLongestLineOf(module.Name, module.Owner)
                                                    - 1;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: every kind of operator stays in an index, and those in a call's argument or a lambda's block inside an index break
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-101")]
    public void SpecExampleOperatorsInAnArgumentOrABlockInsideAnIndexBreak()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Collections.Generic;

                             class C
                             {
                                 void N(int[] values, List<int> names, int first, int second, object item)
                                 {
                                     var chosen = values[first > 0 ? names.Count - first : names.Count - second] + second;
                                     var kind = values?[(item is int or long or short or byte or uint or ulong) ? first : 1];
                                     var part = values[(names.Count - first - second)..^(names.Capacity - first - second)];
                                     var sizes = new Dictionary<int, string>
                                                 {
                                                     [names.Count + names.Capacity + first + second + values.Length] = "all"
                                                 };
                                     var largest = values[Math.Abs(names.Count + names.Capacity + values.Length + first)];
                                     var counted = values[Count(() => { return names.Count + names.Capacity + first + second; })];
                                 }

                                 int Count(Func<int> count)
                                 {
                                     return count();
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    void N(int[] values, List<int> names, int first, int second, object item)
                                    {
                                        var chosen = values[first > 0 ? names.Count - first : names.Count - second]
                                                     + second;
                                        var kind = values?[(item is int or long or short or byte or uint or ulong) ? first : 1];
                                        var part = values[(names.Count - first - second)..^(names.Capacity - first - second)];
                                        var sizes = new Dictionary<int, string>
                                                    {
                                                        [names.Count + names.Capacity + first + second + values.Length] = "all"
                                                    };
                                        var largest = values[Math.Abs(names.Count
                                                                      + names.Capacity
                                                                      + values.Length
                                                                      + first)];
                                        var counted = values[Count(() =>
                                                                   {
                                                                       return names.Count
                                                                              + names.Capacity
                                                                              + first
                                                                              + second;
                                                                   })];
                                    }

                                    int Count(Func<int> count)
                                    {
                                        return count();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies that an operator of every kind directly in an index stays, whatever the number of elements
    /// </summary>
    /// <param name="statement">The statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-101")]
    [DataRow("var x = y[aaaaaaaaaaa + bbbbbbbbbbbb];", DisplayName = "One element")]
    [DataRow("var x = y[aaaaaaa + bbbbbbb, ccccccc];", DisplayName = "Two elements")]
    [DataRow("aaaaaaaaaa[aaaaaaaaaa.Count - 1] = bbb;", DisplayName = "Number on the right")]
    [DataRow("var x = y[aaaaa * bb + ccc << dd + ee];", DisplayName = "Operators of three ranks")]
    [DataRow("var x = y[aaaaaa && bbbbbb || cccccc];", DisplayName = "Logical operators")]
    [DataRow("var x = y[aaaaaaaaaaa == bbbbbbbbbbb];", DisplayName = "Comparison")]
    [DataRow("var x = y[aaaaaaaaaaa ?? bbbbbbbbbbb];", DisplayName = "Null-coalescing operator")]
    [DataRow("var x = y?[aaaaaaaaaaa + bbbbbbbbbbb];", DisplayName = "Conditional element access")]
    [DataRow("var x = y[aaaaaa ? bbbbbbb : ccccccc];", DisplayName = "Conditional expression")]
    [DataRow("var x = y[aaaaa is bbbbbb or ccccccc];", DisplayName = "Pattern chain")]
    public void OperatorOfEveryKindDirectlyInAnIndexStays(string statement)
    {
        AssertRuleResult(InMethod(statement), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that an operator in an index stays, whatever stands around it without delimiters of its own
    /// </summary>
    /// <param name="statement">The statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-101")]
    [DataRow("var x = y[aaaa is (bbbbb or cccccc)];", DisplayName = "Pattern chain in parentheses")]
    [DataRow("var x = y[(aaaaaa + bbbbbb) * cccccc];", DisplayName = "In parentheses")]
    [DataRow("var x = y[-(aaaaaaaaaa + bbbbbbbbbb)];", DisplayName = "Behind a unary operator")]
    [DataRow("var x = y[^(aaaaaaaaaa + bbbbbbbbbb)];", DisplayName = "Behind an index from the end")]
    [DataRow("var x = y[(int)(aaaaaaaa + bbbbbbbb)];", DisplayName = "Behind a cast")]
    [DataRow("var x = y[aaaaa + bbbbb..ccccc + ddd];", DisplayName = "Next to a range")]
    [DataRow("var x = y[checked(aaaaaaa + bbbbbbb)];", DisplayName = "In a checked expression")]
    [DataRow("var x = y[aaa => bbbbbbbbb + ccccccc];", DisplayName = "Body of a lambda without braces")]
    public void OperatorInAnIndexWithoutDelimitersOfItsOwnStays(string statement)
    {
        AssertRuleResult(InMethod(statement), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that an operator directly in an index stays when that index stands in another one
    /// </summary>
    /// <param name="statement">The statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-101")]
    [DataRow("var x = y[z[aaaaaaaaaa + bbbbb] + cc];", DisplayName = "Index in an index")]
    [DataRow("var x = y[Get(z[aaaaaaaa + bbbbbbb])];", DisplayName = "Index in the argument of a call in an index")]
    public void OperatorDirectlyInANestedIndexStays(string statement)
    {
        AssertRuleResult(InMethod(statement), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that an operator directly in an index stays behind a comment and in front of a directive
    /// </summary>
    /// <param name="statement">The statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-101")]
    [DataRow("var x = y[aaaaaaaaa /* c */ + bbbbbb];", DisplayName = "Behind a comment")]
    [DataRow("var x = y[aaaaa + bbbbbbbbbb + cccccccccc\n#if X\n                  + dddd\n#endif\n                  + eeee];", DisplayName = "In front of a directive")]
    public void OperatorDirectlyInAnIndexNextToACommentOrADirectiveStays(string statement)
    {
        AssertRuleResult(InMethod(statement), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that an operator breaks between the parentheses, braces, or brackets of a construct inside an index
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-101")]
    [DataRow("var x = y[Get(aaaaaaaaaaa + bbbbbbbb)];", "var x = y[Get(aaaaaaaaaaa\n                      + bbbbbbbb)];", DisplayName = "Operator in an argument")]
    [DataRow("var x = y[new P(aaaaaaaaaa + bbbbbbb)];", "var x = y[new P(aaaaaaaaaa\n                        + bbbbbbb)];", DisplayName = "Operator in an argument of an object creation")]
    [DataRow("var x = y[Get(aaaaa ? bbbbbb : ccccc)];", "var x = y[Get(aaaaa\n                          ? bbbbbb\n                          : ccccc)];", DisplayName = "Conditional expression in an argument")]
    [DataRow("var x = y[Get(aaaaa is bbbbb or cccc)];", "var x = y[Get(aaaaa is bbbbb\n                            or cccc)];", DisplayName = "Pattern chain in an argument")]
    [DataRow("var x = y[Get([aaaaaaaaa + bbbbbbbb])];", "var x = y[Get([\n                          aaaaaaaaa\n                          + bbbbbbbb\n                      ])];", DisplayName = "Operator in a collection expression")]
    [DataRow("var x = y[new P { A = bbbbbbbb + cccccccc }];", "var x = y[new P\n                  {\n                      A = bbbbbbbb\n                          + cccccccc\n                  }];", DisplayName = "Operator in an object initializer")]
    [DataRow("var x = y[k switch { 1 => aaaaaaaa + bbbbbbb, _ => c }];", "var x = y[k switch\n                  {\n                      1 => aaaaaaaa\n                           + bbbbbbb,\n                      _ => c\n                  }];", DisplayName = "Operator in an arm of a switch expression")]
    public void OperatorBetweenDelimitersInsideAnIndexBreaks(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a break point that is no operator breaks in an index, and that the operator next to it stays
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-101")]
    [DataRow("var x = y[Get(aaaaaaa, bbbbbbb) + cc];", "var x = y[Get(aaaaaaa,\n                      bbbbbbb) + cc];", DisplayName = "Argument list next to an operator")]
    [DataRow("var x = y[aaaaaa.Bbb().Ccc().Ddd() - 1];", "var x = y[aaaaaa.Bbb()\n                        .Ccc()\n                        .Ddd() - 1];", DisplayName = "Method chain next to an operator")]
    public void AnotherBreakPointInAnIndexBreaks(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a construct outside the brackets breaks, and that the operator in the index stays
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-101")]
    [DataRow("var x = y[aaa + bbb] + z[ccc - 1] + dd;", "var x = y[aaa + bbb]\n                + z[ccc - 1]\n                + dd;", DisplayName = "Element accesses as operands")]
    [DataRow("var x = aaaa + y[bbbbbbbbbbb + ccccccccccc];", "var x = aaaa\n                + y[bbbbbbbbbbb + ccccccccccc];", DisplayName = "Index that is still too long")]
    [DataRow("var x = y[aaaaa - 1] ? bbbbbb : cccccc;", "var x = y[aaaaa - 1]\n                    ? bbbbbb\n                    : cccccc;", DisplayName = "Conditional expression")]
    [DataRow("var x = y[aa - 1] is bbbbbb or ccccccc;", "var x = y[aa - 1] is bbbbbb\n                          or ccccccc;", DisplayName = "Pattern chain")]
    [DataRow("var x = Get(y[aaaaaaaaaaaa + bbbbbbbbbb], cc);", "var x = Get(y[aaaaaaaaaaaa + bbbbbbbbbb],\n                    cc);", DisplayName = "Argument list around an index that is still too long")]
    public void ConstructAroundAnIndexBreaks(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that an operator chain in an index keeps the author's line break and gets no further one, also on a line that is too long
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-101")]
    [Requirement("FMT-BREAK-017")]
    [DataRow("var x = y[aaaa\n                  + bbbbbbbbb + ccccccccccc];", "var x = y[aaaa\n                  + bbbbbbbbb + ccccccccccc];", DisplayName = "Operator chain, the long line holds an operator")]
    [DataRow("var x = y[aaaa + bbbb\n                  + cccccccccccccccccccccc];", "var x = y[aaaa + bbbb\n                  + cccccccccccccccccccccc];", DisplayName = "Operator chain, the long line holds no operator in it")]
    [DataRow("var x = y[aaaa +\n                  bbbbbbbbbbb + ccccccccccc];", "var x = y[aaaa\n                  + bbbbbbbbbbb + ccccccccccc];", DisplayName = "Operator at the end of a line")]
    public void OperatorChainTheAuthorBrokeInAnIndexIsNotCompleted(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a conditional expression the author broke in an index has one branch per line
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-101")]
    [Requirement("FMT-BREAK-018")]
    [DataRow("var x = y[aaaa\n                      ? bbbbbbbbb : ccccccccc];", "var x = y[aaaa\n                      ? bbbbbbbbb\n                      : ccccccccc];", DisplayName = "Line break in front of the question mark")]
    public void ConditionalExpressionTheAuthorBrokeInAnIndexHasOneBranchPerLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a pattern chain the author broke in an index has every combinator at the start of a line
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-101")]
    [Requirement("FMT-BREAK-017")]
    [DataRow("var x = y[aaaa is bbbb\n                       or cccccc or ddddddd];", "var x = y[aaaa is bbbb\n                       or cccccc\n                       or ddddddd];", DisplayName = "Line break in front of one combinator")]
    public void PatternChainTheAuthorBrokeInAnIndexBreaksAtEveryCombinator(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a call in a conditional expression in an index breaks, that the branches then stand on lines of their own, and that the conditional expression stays when the call has nothing to break
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-101")]
    [Requirement("FMT-BREAK-018")]
    [DataRow("var x = y[aaa ? Get(bbbb, cccc) : dddd];", "var x = y[aaa\n                      ? Get(bbbb,\n                            cccc)\n                      : dddd];", DisplayName = "First branch")]
    [DataRow("var x = y[aaa ? bbbb : Get(cccc, dddd)];", "var x = y[aaa\n                      ? bbbb\n                      : Get(cccc,\n                            dddd)];", DisplayName = "Second branch")]
    [DataRow("var x = y[Get(aaaa, bbbb) ? cccc : ddd];", "var x = y[Get(aaaa,\n                      bbbb)\n                      ? cccc\n                      : ddd];", DisplayName = "Condition")]
    [DataRow("var x = y[(aaa ? Get(bbbb, ccc) : ddd)];", "var x = y[(aaa\n                       ? Get(bbbb,\n                             ccc)\n                       : ddd)];", DisplayName = "Conditional expression in parentheses")]
    [DataRow("var x = y[aaa ? Get(bbb, ccc) - 1 : dd];", "var x = y[aaa\n                      ? Get(bbb,\n                            ccc) - 1\n                      : dd];", DisplayName = "Operator behind the call")]
    [DataRow("var x = y[aaaaaa ? Get(bbbbbb) : ccccc];", "var x = y[aaaaaa ? Get(bbbbbb) : ccccc];", DisplayName = "Call with one argument")]
    public void CallInAConditionalExpressionInAnIndexBreaks(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that the sizes of an array with one dimension and of one with two stay on their line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-101")]
    public void OperatorsInTheSizesOfAnArrayStay()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(dynamic module, int column)
                                 {
                                     var sizes = new int[module.FirstPosition + module.Owner.Offset + module.Width + column];
                                     var table = new int[module.Count + 1, module.Owner.CountOfAllEntriesOfTheModule + 1];
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies that an addition, a subtraction, a conditional expression, and a pattern chain directly in the size of an array stay, in arrays
    /// of one, two, or three dimensions, in an array of arrays, in a <c>stackalloc</c>, and behind a comment
    /// </summary>
    /// <param name="statement">The statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-101")]
    [DataRow("var x = new int[aaaaaaaa + bbbbbbbbb];", DisplayName = "One dimension")]
    [DataRow("var x = new int[aaaaa + bbb, cccc + dd];", DisplayName = "Two dimensions")]
    [DataRow("var x = new int[aaaaa, bbbbbb, cccc + d];", DisplayName = "Three dimensions, the operator in the last one")]
    [DataRow("var x = new int[aaaaaaa + bbbbbbbb][];", DisplayName = "Array of arrays")]
    [DataRow("var x = stackalloc int[aaaaaa + bbbbbbb];", DisplayName = "stackalloc")]
    [DataRow("var x = new int[aaaaaaaaaaaa.Count - 1];", DisplayName = "Number on the right")]
    [DataRow("var x = new int[aaaaa ? bbbbbb : ccccc];", DisplayName = "Conditional expression")]
    [DataRow("var x = new int[a is (bb or cc) ? dd : e];", DisplayName = "Pattern chain")]
    [DataRow("var x = new int[aaaaaaa /* c */ + bbbb];", DisplayName = "Behind a comment")]
    public void OperatorDirectlyInAnArraySizeStays(string statement)
    {
        AssertRuleResult(InMethod(statement), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that an operator in the size of an array stays in parentheses, and where the size and an index stand in each other
    /// </summary>
    /// <param name="statement">The statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-101")]
    [DataRow("var x = new int[(aaaaa + bbbbb) * ccccc];", DisplayName = "In parentheses")]
    [DataRow("var x = y[new int[aaaaa + bbbbb].Length];", DisplayName = "Size in an index")]
    [DataRow("var x = new int[y[aaaaaa + bbbbbb] + cc];", DisplayName = "Index in a size")]
    public void OperatorDeeperInAnArraySizeOrInANestedIndexStays(string statement)
    {
        AssertRuleResult(InMethod(statement), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that an argument list in the size of an array and an operator between its parentheses break, and that the operator next to it stays
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-101")]
    [DataRow("var x = new int[Get(aaaaaaa + bbbbbbb)];", "var x = new int[Get(aaaaaaa\n                            + bbbbbbb)];", DisplayName = "Operator in an argument")]
    [DataRow("var x = new int[Get(aaaaaa, bbbbb) + cc];", "var x = new int[Get(aaaaaa,\n                            bbbbb) + cc];", DisplayName = "Argument list")]
    [DataRow("var x = new int[Get(aaa, bbb), cc + dd, e];", "var x = new int[Get(aaa,\n                            bbb), cc + dd, e];", DisplayName = "Argument list in the first of three dimensions")]
    [DataRow("var x = new int[a + b, cc, Get(ddd, eee)];", "var x = new int[a + b, cc, Get(ddd,\n                                       eee)];", DisplayName = "Argument list in the last of three dimensions")]
    [DataRow("var x = stackalloc int[Get(aaaa, bbb) - 1];", "var x = stackalloc int[Get(aaaa,\n                                   bbb) - 1];", DisplayName = "Argument list in a stackalloc")]
    [DataRow("var x = new int[aa ? Get(bbbb, ccc) : d];", "var x = new int[aa\n                            ? Get(bbbb,\n                                  ccc)\n                            : d];", DisplayName = "Argument list in a conditional expression")]
    public void BreakPointInAnArraySizeBreaks(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a construct outside the brackets of a size breaks, and that the operator in the size stays
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-101")]
    [DataRow("var x = new int[aa + bb].Length + cccccc;", "var x = new int[aa + bb].Length\n                + cccccc;", DisplayName = "Operator behind a size")]
    [DataRow("var x = Get(new int[aaaaaaaaa + bbbbbbbb], cc);", "var x = Get(new int[aaaaaaaaa + bbbbbbbb],\n                    cc);", DisplayName = "Argument list around a size that is still too long")]
    [DataRow("var x = new int[1] { aaaaaaaa + bbbbbbbb };", "var x = new int[1]\n                {\n                    aaaaaaaa\n                    + bbbbbbbb\n                };", DisplayName = "Operator in an array initializer behind a size")]
    public void ConstructAroundAnArraySizeBreaks(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that an operator chain in the size of an array keeps the author's line break and gets no further one
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-101")]
    [DataRow("var x = new int[aaaa\n                        + bbbbbb + cccccccc];", "var x = new int[aaaa\n                        + bbbbbb + cccccccc];", DisplayName = "Operator chain")]
    public void OperatorChainTheAuthorBrokeInAnArraySizeIsNotCompleted(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that an operator directly in the size of a fixed buffer stays, and that an argument list and an operator in it break
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-101")]
    [DataRow("fixed int _x[Aaaaaaaaaaa + Bbbbbbbbbb];", "fixed int _x[Aaaaaaaaaaa + Bbbbbbbbbb];", DisplayName = "Operator")]
    [DataRow("fixed int _x[Aaaaaaa ? Bbbbbbb : Ccccccc];", "fixed int _x[Aaaaaaa ? Bbbbbbb : Ccccccc];", DisplayName = "Conditional expression")]
    [DataRow("fixed int _x[Get(Aaaaaaaaa + Bbbbbbbb)];", "fixed int _x[Get(Aaaaaaaaa\n                     + Bbbbbbbb)];", DisplayName = "Operator in an argument")]
    [DataRow("fixed int _x[Get(Aaaaaaaa, Bbbbbb) + C];", "fixed int _x[Get(Aaaaaaaa,\n                     Bbbbbb) + C];", DisplayName = "Argument list")]
    public void OperatorInTheSizeOfAFixedBufferStays(string input, string expected)
    {
        AssertRuleResult($"unsafe struct S\n{{\n    {input}\n}}",
                         $"unsafe struct S\n{{\n    {expected}\n}}",
                         maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Puts a statement into a method
    /// </summary>
    /// <param name="statement">The statement, its later lines indented as in the document</param>
    /// <returns>The document</returns>
    private static string InMethod(string statement)
    {
        return $"class C\n{{\n    void M()\n    {{\n        {statement}\n    }}\n}}";
    }

    #endregion // Methods
}