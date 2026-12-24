using System;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Playground.Test;

/// <summary>
/// Contains tests for the totals of the members: which members have one, how it names them, and what it says above the limit
/// </summary>
[TestClass]
public class ComplexityTotalTests
{
    #region Constants

    /// <summary>
    /// Members without a name of their own, or with a name the code next to it completes, that the specification example does
    /// not show
    /// </summary>
    private const string FurtherNamesSource = """
                                              using System;
                                              using System.Collections.Generic;

                                              namespace N
                                              {
                                                  interface I
                                                  {
                                                      event Action Done;

                                                      int Get();
                                                  }

                                                  interface IConvert<TSelf>
                                                      where TSelf : IConvert<TSelf>
                                                  {
                                                      static abstract explicit operator checked int(TSelf value);

                                                      static abstract explicit operator int(TSelf value);
                                                  }
                                              }

                                              class C : N.I, N.IConvert<C>
                                              {
                                                  private const int Max = 1;

                                                  static C()
                                                  {
                                                  }

                                                  public event Action Changed = delegate
                                                                                {
                                                                                };

                                                  event Action N.I.Done
                                                  {
                                                      add
                                                      {
                                                      }
                                                      remove
                                                      {
                                                      }
                                                  }

                                                  public int Level { get; set; } = 1;

                                                  public int Start
                                                  {
                                                      init
                                                      {
                                                      }
                                                  }

                                                  int N.I.Get()
                                                  {
                                                      return Max;
                                                  }

                                                  static explicit N.IConvert<C>.operator checked int(C value)
                                                  {
                                                      return 0;
                                                  }

                                                  static explicit N.IConvert<C>.operator int(C value)
                                                  {
                                                      return 0;
                                                  }

                                                  public static implicit operator List<int>(C value)
                                                  {
                                                      return null;
                                                  }

                                                  public static bool operator true(C value)
                                                  {
                                                      return true;
                                                  }

                                                  public static bool operator false(C value)
                                                  {
                                                      return false;
                                                  }

                                                  public void operator +=(int value)
                                                  {
                                                  }
                                              }
                                              """;

    /// <summary>
    /// A lambda that holds points, but no structure that nesting makes more expensive
    /// </summary>
    private const string LambdaWithoutStructureSource = """
                                                        using System;

                                                        class C
                                                        {
                                                            Func<bool, bool, bool, bool> Combine()
                                                            {
                                                                return (a, b, c) =>
                                                                       {
                                                                           a = a && b || a && c || b && c;
                                                                           b = a && c || b && a || a && c;
                                                                           c = b && c || a && c || a && b;
                                                                           a = a && c;

                                                                           return a;
                                                                       };
                                                            }
                                                        }
                                                        """;

    /// <summary>
    /// A member with every structure on one line, left unchanged by the formatter
    /// </summary>
    private const string OneLineSource = """
                                         class C
                                         {
                                             int /* c */ field;
                                             int Big(bool a) => a ? a ? a ? a ? a ? a ? 1 : 2 : 3 : 4 : 5 : 6 : 7;
                                             void A() { } void B() { }
                                         }
                                         """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification examples: every judged member has a total at its naming token, also a total of 0, and a
    /// member without a body or an initializer has none
    /// </summary>
    /// <param name="source">The code</param>
    /// <param name="expected">The lines that carry notes</param>
    [TestMethod]
    [Requirement("PLAY-019")]
    [DataRow(ComplexitySamples.Members, ComplexitySamples.MembersNotes, DisplayName = "members")]
    [DataRow(ComplexitySamples.ExplicitOperator, "IAdd<C>.+: total 0 |     static C IAdd<C>.operator +(C left, C right)", DisplayName = "explicit operator")]
    public void SpecExampleMembersShowTheirTotal(string source, string expected)
    {
        Assert.AreEqual(expected, ComplexityPage.ShowNotes(source));
    }

    /// <summary>
    /// Verifies the specification example: a total names its member as the code next to it does
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-019")]
    public void SpecExampleTotalsNameTheirMembers()
    {
        Assert.AreEqual(ComplexitySamples.NamesNotes, string.Join("\n", ComplexityPage.ShowNoteTexts(ComplexitySamples.Names)));
    }

    /// <summary>
    /// Verifies the names of the members the specification example does not show: a constant, a static constructor, an event,
    /// accessors, a property with an initializer, a qualified interface, a conversion that implements an interface, and the
    /// remaining operators
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-019")]
    public void FurtherMembersAreNamedByTheirToken()
    {
        var expected = new[]
                       {
                           "Max: total 0",
                           "C: total 0",
                           "Changed: total 0",
                           "add: total 0",
                           "remove: total 0",
                           "Level: total 0",
                           "init: total 0",
                           "N.I.Get: total 0",
                           "N.IConvert<C>.operator checked int: total 0",
                           "N.IConvert<C>.operator int: total 0",
                           "operator List<int>: total 0",
                           "true: total 0",
                           "false: total 0",
                           "+=: total 0"
                       };
        var actual = ComplexityPage.ShowNoteTexts(FurtherNamesSource);

        Assert.AreSequenceEqual(expected, actual, string.Join("\n", actual));
    }

    /// <summary>
    /// Verifies that several members on one line each have their total, in the order of the code
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-017")]
    [Requirement("PLAY-019")]
    public void MembersOnOneLineEachHaveATotal()
    {
        Assert.AreEqual("A: total 0, B: total 0", ComplexityPage.ShowNoteTexts(OneLineSource)[1]);
    }

    /// <summary>
    /// Verifies the specification examples: a total above the limit says whether RH2009 reports the member, and one at the limit
    /// reads like any other
    /// </summary>
    /// <param name="source">The code</param>
    /// <param name="expected">The lines that carry totals</param>
    [TestMethod]
    [Requirement("PLAY-020")]
    [DataRow(ComplexitySamples.Limit, ComplexitySamples.LimitTotals, DisplayName = "above and at the limit")]
    [DataRow(ComplexitySamples.Flat, "Validate: total 17, not reported: nothing is nested |     string Validate(string name, int age, string email, string country, string zip, string phone)", DisplayName = "nothing nested")]
    [DataRow(ComplexitySamples.Lambdas, ComplexitySamples.LambdasTotals, DisplayName = "only lambdas nest")]
    public void SpecExampleTotalsAboveTheLimit(string source, string expected)
    {
        using (var page = ComplexityPage.Show(source))
        {
            Assert.AreEqual(expected, page.GetNotes(notes => notes.Contains(": total ", StringComparison.Ordinal)));
        }
    }

    /// <summary>
    /// Verifies the specification example's comparison: an anonymous method shows the notes of the lambda expression in its place,
    /// the nesting level of the structures in it included
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-018")]
    [Requirement("PLAY-020")]
    public void SpecExampleAnonymousMethodShowsTheNotesOfALambda()
    {
        var lambda = ComplexityPage.ShowNoteTexts(ComplexitySamples.Lambdas);
        var method = ComplexityPage.ShowNoteTexts(ComplexitySamples.Lambdas.Replace("ForEach(value =>",
                                                                                    "ForEach(delegate (int value)",
                                                                                    StringComparison.Ordinal));

        Assert.AreEqual("Load: total 17, not reported: only lambdas nest", lambda[0]);
        Assert.AreEqual("+2 if (nesting 1), +1 &&", lambda[1]);
        Assert.AreEqual("+2 if (nesting 1)", lambda[6]);
        Assert.AreSequenceEqual(lambda, method);
    }

    /// <summary>
    /// Verifies that nothing is called nested when a lambda holds points, but none that nesting makes higher
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-020")]
    public void PointsWithoutNestingInALambdaAreNotCalledNested()
    {
        Assert.AreEqual("Combine: total 16, not reported: nothing is nested", ComplexityPage.ShowNoteTexts(LambdaWithoutStructureSource)[0]);
    }

    /// <summary>
    /// Verifies that the note of a total RH2009 reports is red in both colour schemes, and that no other note is: not one of the
    /// same line, nor a total at the limit, nor one above it that RH2009 does not report
    /// </summary>
    /// <param name="source">The code</param>
    [TestMethod]
    [Requirement("PLAY-020")]
    [DataRow(ComplexitySamples.Limit, DisplayName = "above and at the limit")]
    [DataRow(ComplexitySamples.Flat, DisplayName = "nothing nested")]
    [DataRow(ComplexitySamples.Lambdas, DisplayName = "only lambdas nest")]
    [DataRow(OneLineSource, DisplayName = "one line")]
    public void OnlyTheTotalOfAReportedMemberIsRed(string source)
    {
        using (var page = ComplexityPage.Show(source))
        {
            Assert.IsNotEmpty(page.GetRows());

            foreach (var dark in new[] { false, true })
            {
                var document = PlaygroundStyles.CreateDocument(page.Page.Markup, dark);

                foreach (var note in document.QuerySelectorAll(".playground-note"))
                {
                    var colour = PlaygroundStyles.GetComputed(document, note, "color");

                    Assert.AreEqual(note.TextContent.Contains("above the limit of 15", StringComparison.Ordinal),
                                    PlaygroundStyles.IsRed(colour),
                                    $"{note.TextContent} is shown in {colour} (dark: {dark}).");
                }
            }
        }
    }

    /// <summary>
    /// Verifies that a total above the limit and the increments of its line are separate notes
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-018")]
    [Requirement("PLAY-020")]
    public void TotalAboveTheLimitStandsInFrontOfTheIncrementsOfItsLine()
    {
        Assert.AreEqual("Big: total 21, above the limit of 15, +1 ?:, +2 ?: (nesting 1), +3 ?: (nesting 2), +4 ?: (nesting 3), +5 ?: (nesting 4), +6 ?: (nesting 5)",
                        ComplexityPage.ShowNoteTexts(OneLineSource)[0]);
    }

    #endregion // Methods
}