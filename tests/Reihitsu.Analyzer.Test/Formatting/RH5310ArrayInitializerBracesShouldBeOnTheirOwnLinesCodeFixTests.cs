using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for the layout <see cref="RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesCodeFixProvider"/> writes
/// </summary>
[TestClass]
public class RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesCodeFixTests : BatchCodeFixTestsBase<RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer, RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesCodeFixProvider>
{
    #region Properties

    /// <summary>
    /// The places an array creation can stand at as an expression: the code in front of the creation and the code behind it
    /// </summary>
    public static IEnumerable<object[]> ExpressionPositions
    {
        get
        {
            yield return ["N(y, ", ");"];
            yield return ["N(y, ", ", 3);"];
            yield return ["System.Func<int[]> f = () => ", ";"];
            yield return ["var c = (object)", ".Length;"];
            yield return ["var t = $\"{", "}\";"];
            yield return ["foreach (var i in ", ")\n        {\n        }"];
            yield return ["var c = s == null ? null : ", ";"];
            yield return ["object[] c = [", ", 3];"];
            yield return ["var c = new System.Collections.Generic.List<int[]> { ", " };"];
            yield return ["y = y switch { 1 => 2, _ => N(", ") };"];
            yield return ["int[] L() => ", ";"];
        }
    }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that exactly the marked braces are reported, and that the given number of single fixes and one Fix All application
    /// each give the expected code, which is no longer reported, under LF and CRLF
    /// </summary>
    /// <param name="source">The source with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected code</param>
    /// <param name="applications">The number of single fixes, one for each array whose braces are reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFix(string source, string fixedSource, int applications)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine, applications);
        }
    }

    /// <summary>
    /// Creates the source of a class whose method holds the given statement
    /// </summary>
    /// <param name="statement">The statement, in which <c>«</c> and <c>»</c> stand for a reported opening and closing brace and whose lines behind the first one carry their own indentation</param>
    /// <returns>The source</returns>
    private static string CreateSource(string statement)
    {
        const string source = """
                              class C
                              {
                                  void M(int y, string s)
                                  {
                                      §
                                  }

                                  static int N(params object[] values)
                                  {
                                      return 0;
                                  }
                              }
                              """;

        return source.Replace("§", statement)
                     .Replace("«", "{|RH5310:{|}")
                     .Replace("»", "{|RH5310:}|}");
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the fix of an array creation and of the rows of a declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    public async Task ArrayCreationAndRowsAreLaidOut()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      int[,] b = {|RH5310:{|} {|RH5310:{|}
                                          1, 2
                                      {|RH5310:}|}, { 3, 4 } {|RH5310:}|};
                                      var e = new[] {|RH5310:{|}
                                          1, 2
                                      };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           int[,] b = {
                                                          {
                                                              1, 2
                                                          },
                                                          { 3, 4 }
                                                      };
                                           var e = new[]
                                                   {
                                                       1, 2
                                                   };
                                       }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 2);
    }

    /// <summary>
    /// Verifies that the head of a creation, its elements, and a row on one line keep their code, that a comma that starts a line moves behind the element in front of it, and that a line break the formatter removes from an element is removed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    public async Task HeadElementsAndOneLineRowsKeepTheirCode()
    {
        const string source = """
                              class C
                              {
                                  void M(string s)
                                  {
                                      var  a=new  int[ 3 ] {|RH5310:{|} s
                                          .Length, 1+2
                                          , 3 {|RH5310:}|};
                                      var b = new int[,] {|RH5310:{|} {1,2}, {|RH5310:{|}
                                          3, 4
                                      } {|RH5310:}|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(string s)
                                       {
                                           var  a=new  int[ 3 ]
                                                  {
                                                      s.Length, 1+2,
                                                      3
                                                  };
                                           var b = new int[,]
                                                   {
                                                       {1,2},
                                                       {
                                                           3, 4
                                                       }
                                                   };
                                       }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 2);
    }

    /// <summary>
    /// Verifies that the fix of a jagged array keeps the code of its array creations, whose own fix lays them out, and that the line break in front of a creation stays the author's
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    public async Task ArrayCreationsOfAJaggedArrayAreFixedEachByItsOwnFix()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      int[][] a = {|RH5310:{|} new[] {|RH5310:{|}
                                          1
                                      }, new[] { 2 } {|RH5310:}|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           int[][] a = {
                                                           new[]
                                                           {
                                                               1
                                                           }, new[] { 2 }
                                                       };
                                       }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 2);
    }

    /// <summary>
    /// Verifies that the fix joins a reported opening brace below the <c>=</c> of a declaration to the <c>=</c>, and that one that ends its line there is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    public async Task BraceOfADeclarationBelowTheEqualsSignJoinsIt()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      int[] a =
                                      {|RH5310:{|} 1,
                                        2
                                      };
                                      int[] b =
                                      {
                                          1,
                                          2
                                      };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           int[] a = {
                                                         1,
                                                         2
                                                     };
                                           int[] b =
                                           {
                                               1,
                                               2
                                           };
                                       }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 1);
    }

    /// <summary>
    /// Verifies that the comma behind the last element of an array and of a multi-line row is removed and that one inside a row on one line stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    public async Task CommaBehindTheLastElementIsRemovedOutsideARowOnOneLine()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      var a = new[] {|RH5310:{|} 1,
                                                      2, {|RH5310:}|};
                                      int[,] b = {|RH5310:{|} { 1, 2, }, {|RH5310:{|} 3,
                                                                4, {|RH5310:}|}, {|RH5310:}|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           var a = new[]
                                                   {
                                                       1,
                                                       2
                                                   };
                                           int[,] b = {
                                                          { 1, 2, },
                                                          {
                                                              3,
                                                              4
                                                          }
                                                      };
                                       }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 2);
    }

    /// <summary>
    /// Verifies the fix of multi-line initializers without elements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    public async Task InitializersWithoutElementsAreLaidOut()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      var a = new int[] {|RH5310:{|}
                                      };
                                      int[,] b = {|RH5310:{|} {|RH5310:{|}
                                      {|RH5310:}|}, { } {|RH5310:}|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           var a = new int[]
                                                   {
                                                   };
                                           int[,] b = {
                                                          {
                                                          },
                                                          { }
                                                      };
                                       }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 2);
    }

    /// <summary>
    /// Verifies that the fix writes an array on one line where the joins leave no line break in it: one wrapped only inside a cast, one in a tuple, and one in a <c>for</c> header
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    public async Task ArrayWithoutARemainingLineBreakIsWrittenOnOneLine()
    {
        const string source = """
                              class C
                              {
                                  void M(int y)
                                  {
                                      var a = new[] {|RH5310:{|} (int)
                                                        y {|RH5310:}|};
                                      (int, int[]) b = (1, new[] {|RH5310:{|} 1,
                                                                   2 {|RH5310:}|});

                                      for (int[] c = {|RH5310:{|} 1,
                                                       2 {|RH5310:}|}; c.Length > 0; c = new int[0])
                                      {
                                      }
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int y)
                                       {
                                           var a = new[] { (int)y };
                                           (int, int[]) b = (1, new[] { 1, 2 });

                                           for (int[] c = { 1, 2 }; c.Length > 0; c = new int[0])
                                           {
                                           }
                                       }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 3);
    }

    /// <summary>
    /// Verifies that the opening brace of an array that the fix writes on one line joins the creation inside an argument and stays below it elsewhere
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    public async Task OpeningBraceBelowTheCreationJoinsItOnlyInsideAnArgument()
    {
        const string source = """
                              class C
                              {
                                  void M(int y)
                                  {
                                      Use(1, new[]
                                             {|RH5310:{|} (int)
                                               y {|RH5310:}|}, 3);

                                      var a = new[]
                                              {|RH5310:{|} (int)
                                                y {|RH5310:}|};
                                  }

                                  void Use(params object[] values)
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int y)
                                       {
                                           Use(1, new[] { (int)y }, 3);

                                           var a = new[]
                                                   { (int)y };
                                       }

                                       void Use(params object[] values)
                                       {
                                       }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 2);
    }

    /// <summary>
    /// Verifies the fix for the initializer of a field, a property, and two declarators of one statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    public async Task DeclarationsOfEveryKindAreLaidOut()
    {
        const string source = """
                              class C
                              {
                                  int[] F = {|RH5310:{|} 1,
                                              2 {|RH5310:}|};

                                  int[] P { get; } = {|RH5310:{|} 1,
                                                       2 {|RH5310:}|};

                                  void M()
                                  {
                                      int[] u = {|RH5310:{|} 1,
                                                  2 {|RH5310:}|}, v = {|RH5310:{|} 3,
                                                             4 {|RH5310:}|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int[] F = {
                                                     1,
                                                     2
                                                 };

                                       int[] P { get; } = {
                                                              1,
                                                              2
                                                          };

                                       void M()
                                       {
                                           int[] u = {
                                                         1,
                                                         2
                                                     }, v = {
                                                                3,
                                                                4
                                                            };
                                       }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 4);
    }

    /// <summary>
    /// Verifies that one fix lays out three levels of rows
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    public async Task RowsOfAThreeDimensionalArrayAreLaidOutByOneFix()
    {
        const string source = """
                              class C
                              {
                                  void M(int y, string s)
                                  {
                                      int[,,] a = {|RH5310:{|} {|RH5310:{|} {|RH5310:{|} 1,
                                                        2 {|RH5310:}|}, { 3, 4 } {|RH5310:}|}, { { 5, 6 }, { 7, 8 } } {|RH5310:}|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int y, string s)
                                       {
                                           int[,,] a = {
                                                           {
                                                               {
                                                                   1,
                                                                   2
                                                               },
                                                               { 3, 4 }
                                                           },
                                                           { { 5, 6 }, { 7, 8 } }
                                                       };
                                       }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 1);
    }

    /// <summary>
    /// Verifies that the rows of a multi-dimensional array inside a jagged array belong to the fix of the inner creation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    public async Task RowsInsideACreationOfAJaggedArrayAreLaidOut()
    {
        const string source = """
                              class C
                              {
                                  void M(int y, string s)
                                  {
                                      int[][,] a = {|RH5310:{|} new[,] {|RH5310:{|} {|RH5310:{|} 1,
                                                                2 {|RH5310:}|} {|RH5310:}|} {|RH5310:}|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int y, string s)
                                       {
                                           int[][,] a = {
                                                            new[,]
                                                            {
                                                                {
                                                                    1,
                                                                    2
                                                                }
                                                            }
                                                        };
                                       }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 2);
    }

    /// <summary>
    /// Verifies that the fix changes nothing outside the array, in front of it and behind it on its lines as on other lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    public async Task TheCodeAroundTheArrayStaysAsWritten()
    {
        const string source = """
                              class C
                              {
                                  void M( int y )
                                  {
                                      y=N( y ,new[] {|RH5310:{|} 1+2,
                                              3 {|RH5310:}|}  .Length+1 ) ;
                                        y  =  2;
                                  }

                                  static int N(params object[] values) { return 0; }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M( int y )
                                       {
                                           y=N( y ,new[]
                                                   {
                                                       1+2,
                                                       3
                                                   }  .Length+1 ) ;
                                             y  =  2;
                                       }

                                       static int N(params object[] values) { return 0; }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 1);
    }

    /// <summary>
    /// Verifies that elements that span several lines keep their code and move with their first token, and that the text of a verbatim string does not move
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    public async Task ElementsOnSeveralLinesMoveAsAWhole()
    {
        const string source = """"
                              class X
                              {
                                  public int A { get; set; }
                              }

                              class C
                              {
                                  void M(int y)
                                  {
                                      var a = new[] {|RH5310:{|} new X
                                                      {
                                                          A = 1
                                                      } {|RH5310:}|};
                                      var b = new object[] {|RH5310:{|} N(y,
                                                               2), @"a
                                b", """
                                    raw
                                      text
                                    """ {|RH5310:}|};
                                  }

                                  static int N(params object[] values)
                                  {
                                      return 0;
                                  }
                              }
                              """";
        const string fixedSource = """"
                                   class X
                                   {
                                       public int A { get; set; }
                                   }

                                   class C
                                   {
                                       void M(int y)
                                       {
                                           var a = new[]
                                                   {
                                                       new X
                                                       {
                                                           A = 1
                                                       }
                                                   };
                                           var b = new object[]
                                                   {
                                                       N(y,
                                                         2), @"a
                                     b", """
                                         raw
                                           text
                                         """
                                                   };
                                       }

                                       static int N(params object[] values)
                                       {
                                           return 0;
                                       }
                                   }
                                   """";

        await VerifyFix(source, fixedSource, 2);
    }

    /// <summary>
    /// Verifies that an array in a tuple keeps several lines when a string holds a line break, a comment ends a line, or a directive stands in it, or when it stands in the block of a lambda, and that one in a <c>for</c> header then gets one element per line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    public async Task ArrayInATupleOrAForHeaderWithALineBreakThatStaysIsLaidOut()
    {
        const string source = """
                              class C
                              {
                                  void M(int y, string s)
                                  {
                                      (int, string[]) a = (1, new[] {|RH5310:{|} @"a
                              b" {|RH5310:}|});
                                      (int, int[]) c = (1, new[] {|RH5310:{|}
                                                               1, // c
                                                               2 {|RH5310:}|});
                                      (int, int[]) d = (1, new[] {|RH5310:{|}
                              #pragma warning disable CS0618
                                                               1,
                                                               2 {|RH5310:}|});
                                      (int, System.Func<int[]>) e = (1, () =>
                                                                        {
                                                                            return new[] {|RH5310:{|} 1,
                                                                                           2 {|RH5310:}|};
                                                                        });

                                      for (string[] b = {|RH5310:{|} @"a
                              b", "c" {|RH5310:}|}; b.Length > 0; b = new string[0])
                                      {
                                      }
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int y, string s)
                                       {
                                           (int, string[]) a = (1, new[]
                                                                   {
                                                                       @"a
                                   b"
                                                                   });
                                           (int, int[]) c = (1, new[]
                                                                {
                                                                    1, // c
                                                                    2
                                                                });
                                           (int, int[]) d = (1, new[]
                                                                {
                                   #pragma warning disable CS0618
                                                                    1, 2
                                                                });
                                           (int, System.Func<int[]>) e = (1, () =>
                                                                             {
                                                                                 return new[]
                                                                                        {
                                                                                            1,
                                                                                            2
                                                                                        };
                                                                             });

                                           for (string[] b = {
                                                                 @"a
                                   b",
                                                                 "c"
                                                             }; b.Length > 0; b = new string[0])
                                           {
                                           }
                                       }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 5);
    }

    /// <summary>
    /// Verifies the fix for an array creation in the places an expression can stand: the braces take the column of <c>new</c>
    /// </summary>
    /// <param name="prefix">The code in front of the array creation</param>
    /// <param name="suffix">The code behind it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    [DynamicData(nameof(ExpressionPositions))]
    public async Task ArrayIsLaidOutFromItsOwnColumnInEveryStatement(string prefix, string suffix)
    {
        var alignment = new string(' ', 8 + prefix.Length);

        await VerifyFix(CreateSource($"{prefix}new[] « 1,\n  2 »{suffix}"),
                        CreateSource($"{prefix}new[]\n{alignment}{{\n{alignment}    1,\n{alignment}    2\n{alignment}}}{suffix}"),
                        1);
    }

    /// <summary>
    /// Verifies the fix for an array creation in an attribute argument, an arrow body, and a constructor initializer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    public async Task ArrayInAMemberIsLaidOut()
    {
        const string source = """
                              class A : System.Attribute
                              {
                                  public A(int[] values)
                                  {
                                  }
                              }

                              [A(new[] {|RH5310:{|} 1,
                                         2 {|RH5310:}|})]
                              class C : A
                              {
                                  C()
                                      : base(new[] {|RH5310:{|} 1,
                                                     2 {|RH5310:}|})
                                  {
                                  }

                                  int[] P => new[] {|RH5310:{|} 1,
                                                     2 {|RH5310:}|};
                              }
                              """;
        const string fixedSource = """
                                   class A : System.Attribute
                                   {
                                       public A(int[] values)
                                       {
                                       }
                                   }

                                   [A(new[]
                                      {
                                          1,
                                          2
                                      })]
                                   class C : A
                                   {
                                       C()
                                           : base(new[]
                                                  {
                                                      1,
                                                      2
                                                  })
                                       {
                                       }

                                       int[] P => new[]
                                                  {
                                                      1,
                                                      2
                                                  };
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 3);
    }

    /// <summary>
    /// Verifies the fixes of two arrays of which the second starts on the line of the first one's closing brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    public async Task TwoArraysOnOneLineAreFixedFromTheirFinalColumns()
    {
        const string source = """
                              class C
                              {
                                  void M(int y, string s)
                                  {
                                      var a = (object)new[] {|RH5310:{|} 1,
                                                              2 {|RH5310:}|} ?? new[] {|RH5310:{|} 3,
                                                                             4 {|RH5310:}|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int y, string s)
                                       {
                                           var a = (object)new[]
                                                           {
                                                               1,
                                                               2
                                                           } ?? new[]
                                                                {
                                                                    3,
                                                                    4
                                                                };
                                       }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 2);
    }

    /// <summary>
    /// Verifies every element whose only line break the formatter removes: the array is reported and written on one line
    /// </summary>
    /// <param name="element">The element on two lines</param>
    /// <param name="joinedElement">The element on one line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    [DataRow("s\n            .Length", "s.Length")]
    [DataRow("new\n            int[2]", "new int[2]")]
    [DataRow("-\n            1", "-1")]
    [DataRow("y\n            ++", "y++")]
    [DataRow("N(\n            1, 2)", "N(1, 2)")]
    [DataRow("(1,\n            2)", "(1, 2)")]
    public async Task ArrayWrappedOnlyWhereTheFormatterJoinsIsWrittenOnOneLine(string element, string joinedElement)
    {
        await VerifyFix(CreateSource($"var a = new[] « {element} »;"),
                        CreateSource($"var a = new[] {{ {joinedElement} }};"),
                        1);
    }

    /// <summary>
    /// Verifies an array whose only line break stands behind the arrow of a lambda
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    public async Task ArrayWrappedOnlyBehindALambdaArrowIsWrittenOnOneLine()
    {
        const string source = """
                              class C
                              {
                                  void M(int y, string s)
                                  {
                                      var a = new System.Func<int, int>[] {|RH5310:{|} x =>
                                                                                x {|RH5310:}|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int y, string s)
                                       {
                                           var a = new System.Func<int, int>[] { x => x };
                                       }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 1);
    }

    /// <summary>
    /// Verifies every element whose line break the formatter keeps: the element moves as a whole and the braces get lines of their own
    /// </summary>
    /// <param name="element">The element on two lines, the second of which is two columns right of the first</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    [DataRow("y +§2")]
    [DataRow("y > 1§? 1 : 2")]
    [DataRow("N(1,§2)")]
    [DataRow("default§(int)")]
    [DataRow("typeof(§int)")]
    [DataRow("(§y)")]
    public async Task ArrayWrappedWhereTheFormatterKeepsTheLineBreakIsLaidOut(string element)
    {
        await VerifyFix(CreateSource($"var a = new[] « {element.Replace("§", $"\n{new string(' ', 26)}")} »;"),
                        CreateSource($"var a = new[]\n                {{\n                    {element.Replace("§", $"\n{new string(' ', 22)}")}\n                }};"),
                        1);
    }

    /// <summary>
    /// Verifies an array in the condition and in the incrementor of a <c>for</c> statement
    /// </summary>
    /// <param name="header">The header, with the array on two lines</param>
    /// <param name="joinedHeader">The header on one line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-005")]
    [DataRow("; new[] « 1,\n            2 ».Length > y; y++", "; new[] { 1, 2 }.Length > y; y++")]
    [DataRow("; y > 1; y = new[] « 1,\n            2 ».Length", "; y > 1; y = new[] { 1, 2 }.Length")]
    public async Task ArrayInEveryPartOfAForHeaderIsWrittenOnOneLine(string header, string joinedHeader)
    {
        await VerifyFix(CreateSource($"for ({header})\n        {{\n        }}"),
                        CreateSource($"for ({joinedHeader})\n        {{\n        }}"),
                        1);
    }

    /// <summary>
    /// Verifies that the fix lays out an array that spans several lines only through a line terminator other than a line feed inside
    /// a string, and keeps that line terminator
    /// </summary>
    /// <param name="lineTerminator">The line terminator</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-003")]
    [Requirement("RH5310-005")]
    [DataRow("\u0085", DisplayName = "U+0085")]
    [DataRow("\u2028", DisplayName = "U+2028")]
    [DataRow("\u2029", DisplayName = "U+2029")]
    public async Task ArrayWithALineTerminatorInsideAStringIsLaidOut(string lineTerminator)
    {
        await VerifyFix(CreateSource($"var a = new[] « @\"a{lineTerminator}b\" »;"),
                        CreateSource($"var a = new[]\n                {{\n                    @\"a{lineTerminator}b\"\n                }};"),
                        1);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      int[][] a = {|#0:{|} new[] {|#1:{|} 1,
                                                          2 {|#2:}|} {|#3:}|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           int[][] a = {
                                                           new[]
                                                           {
                                                               1,
                                                               2
                                                           }
                                                       };
                                       }
                                   }
                                   """;

        return new FixAllScenario(source,
                                  fixedSource,
                                  Diagnostics(RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    #endregion // BatchCodeFixTestsBase
}