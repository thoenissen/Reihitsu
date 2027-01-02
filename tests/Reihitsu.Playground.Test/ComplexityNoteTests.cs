using System;
using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Playground.Test;

/// <summary>
/// Contains tests for the notes of the counted structures: their text, and the line and the order they stand in. An input
/// that holds <c>int /* c */ a = 1;</c> is left unchanged by the formatter, so its lines are the test's own
/// </summary>
[TestClass]
public class ComplexityNoteTests
{
    #region Constants

    /// <summary>
    /// One structure of each kind the other examples do not show, in the order of the expected notes
    /// </summary>
    private const string KindsSource = """
                                       using System;
                                       using System.Collections.Generic;

                                       class C
                                       {
                                           void M(Dictionary<int, string> pairs, int value, bool a, bool b, bool c)
                                           {
                                               for (int i = 0; i < value; i++)
                                               {
                                                   value--;
                                               }

                                               foreach (var (key, item) in pairs)
                                               {
                                                   value--;
                                               }

                                               do
                                               {
                                                   value--;
                                               }
                                               while (a);

                                               switch (value)
                                               {
                                                   case 1:
                                                       goto case 2;

                                                   case 2:
                                                       goto default;

                                                   default:
                                                       break;
                                               }

                                               try
                                               {
                                                   value--;
                                               }
                                               catch (Exception)
                                               {
                                                   value++;
                                               }

                                               c = a ^ b;
                                               c = a | b;
                                               c = a & b;
                                               c = value is > 1 and < 5;
                                               c = value is 1 or > 5 and < 9;
                                               c = a && b && c;
                                               c = a && b || b && c;
                                               c = !(a && b) || c;
                                               c &= a;
                                               value = value & 4;

                                               Action first = () =>
                                                              {
                                                                  value--;
                                                              };
                                               Action second = delegate
                                                               {
                                                                   value--;
                                                               };
                                           }
                                       }
                                       """;

    /// <summary>
    /// Self-calls whose name stands on another line than the call begins or the member name before it
    /// </summary>
    private const string RecursionSource = """
                                           class Node
                                           {
                                               public Node Parent;

                                               public Node Same<T>(T value)
                                               {
                                                   int /* c */ a = 1;

                                                   return this
                                                       ?.Same<int>
                                                       (a);
                                               }

                                               public Node Walk(object value)
                                               {
                                                   return Parent.Walk(
                                                       Walk(1))
                                                       .Walk(
                                                       this.Walk(2)).Other(
                                                       Walk(3));
                                               }

                                               public Node Other(Node node)
                                               {
                                                   System.Func<Node> next = () =>
                                                       Other(node);

                                                   return next();
                                               }
                                           }
                                           """;

    /// <summary>
    /// The notes of <see cref="RecursionSource"/>
    /// </summary>
    private const string RecursionNotes = """
                                          Same: total 1  |     public Node Same<T>(T value)
                                          +1 recursion   |             ?.Same<int>
                                          Walk: total 1  |     public Node Walk(object value)
                                          +1 recursion   |             Walk(1))
                                          Other: total 1 |     public Node Other(Node node)
                                          +1 recursion   |             Other(node);
                                          """;

    /// <summary>
    /// An <c>else</c> with its <c>if</c> on the next line, and sequences whose first operator is not on the first line
    /// </summary>
    private const string TokenSource = """
                                       class C
                                       {
                                           int M(int value, bool a, bool b)
                                           {
                                               int /* c */ x = 1;

                                               if (a)
                                               {
                                                   return 1;
                                               }
                                               else
                                                   if (b
                                                       && a
                                                       && value is 1
                                                           or 2
                                                           or 3)
                                               {
                                                   return 2;
                                               }

                                               return x;
                                           }
                                       }
                                       """;

    /// <summary>
    /// The notes of <see cref="TokenSource"/>
    /// </summary>
    private const string TokenNotes = """
                                      M: total 4 |     int M(int value, bool a, bool b)
                                      +1 if      |         if (a)
                                      +1 else if |         else
                                      +1 &&      |                 && a
                                      +1 or      |                     or 2
                                      """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification examples: each counted structure has one note at its token, and the notes of one line stand in
    /// the order of their tokens
    /// </summary>
    /// <param name="source">The code</param>
    /// <param name="expected">The lines that carry notes</param>
    [TestMethod]
    [Requirement("PLAY-017")]
    [Requirement("PLAY-018")]
    [DataRow(ComplexitySamples.Structures, ComplexitySamples.StructuresNotes, DisplayName = "structures")]
    [DataRow(ComplexitySamples.Wrapped, ComplexitySamples.WrappedNotes, DisplayName = "wrapped")]
    public void SpecExampleStructuresShowTheirIncrements(string source, string expected)
    {
        Assert.AreEqual(expected, ComplexityPage.ShowNotes(source));
    }

    /// <summary>
    /// Verifies that the note of a structure of each remaining kind names its keyword or operator, that each sequence of
    /// operators has one note, and that a lambda expression, an anonymous method, a compound assignment, and the operators
    /// <c>&amp;</c>, <c>|</c>, and <c>^</c> have none
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-018")]
    public void EveryKindOfStructureNamesItsToken()
    {
        var expected = new[]
                       {
                           "M: total 16, not reported: nothing is nested",
                           "+1 for",
                           "+1 foreach",
                           "+1 do",
                           "+1 switch",
                           "+1 goto",
                           "+1 goto",
                           "+1 catch",
                           "+1 and",
                           "+1 or, +1 and",
                           "+1 &&",
                           "+1 &&, +1 ||, +1 &&",
                           "+1 &&, +1 ||"
                       };
        var actual = ComplexityPage.ShowNoteTexts(KindsSource);

        Assert.AreSequenceEqual(expected, actual, string.Join("\n", actual));
    }

    /// <summary>
    /// Verifies that the note for recursion stands at the name of the called method, of the counted call whose name comes first,
    /// also for a conditional access on <c>this</c>, a type argument list, a call inside the arguments of one on another
    /// receiver, and a call in a lambda
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-018")]
    public void RecursionStandsAtTheNameOfTheFirstCall()
    {
        Assert.AreEqual(RecursionNotes, ComplexityPage.ShowNotes(RecursionSource));
    }

    /// <summary>
    /// Verifies that <c>else if</c> stands at the <c>else</c>, and a sequence of operators at the operator that starts it
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-018")]
    public void NotesStandAtTheTokenAndNotAtTheStartOfTheStructure()
    {
        Assert.AreEqual(TokenNotes, ComplexityPage.ShowNotes(TokenSource));
    }

    /// <summary>
    /// Verifies that a long sequence of operators and deep parentheses are counted as one sequence each, and that operators that never count have no note in them
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-018")]
    public void LongAndDeepSequencesHaveOneNote()
    {
        var chain = string.Join(" && ", Enumerable.Repeat("a", 400));
        var deep = $"{string.Concat(Enumerable.Repeat("(a || ", 100))}a{new string(')', 100)}";
        var source = $"class C{{bool M(bool a){{int /* c */ x = 1;\nreturn {chain};}}\nbool N(bool a){{return {deep};}}\nbool O(bool a){{return {deep.Replace("||", "|", StringComparison.Ordinal)};}}}}";

        Assert.AreSequenceEqual(new[] { "M: total 1", "+1 &&", "N: total 1, +1 ||", "O: total 0" }, ComplexityPage.ShowNoteTexts(source));
    }

    #endregion // Methods
}