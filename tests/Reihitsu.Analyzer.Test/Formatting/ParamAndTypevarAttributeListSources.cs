using System.Text.RegularExpressions;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Sources shared by the attribute rules' tests of SHARED-ATTR-028: <c>param:</c> and <c>typevar:</c> lists on every node that
/// is neither a parameter, a type parameter, nor a lambda, each marked with the rule that checks it
/// </summary>
internal static class ParamAndTypevarAttributeListSources
{
    #region Constants

    /// <summary>
    /// The placement example of SHARED-ATTR-028, extended to every kind of declaration and accessor: each marked list shares its
    /// line with its declaration, and the lists without a mark stand on lines of their own or on an auto-property on one line
    /// </summary>
    internal const string Placement = """
                                      using System;

                                      {|RH5505:[typevar: A]|} class C1<T>
                                      {
                                      }

                                      {|RH5505:[param: A]|} record R1;

                                      {|RH5505:[param: A]|} record class R2;

                                      {|RH5507:[param: A]|} struct S1
                                      {
                                      }

                                      {|RH5507:[param: A]|} record struct S2;

                                      {|RH5507:[param: A]|} union U1(int, string);

                                      {|RH5509:[param: A]|} enum E1
                                      {
                                          {|RH5517:[param: A]|} X,
                                          [param: A]
                                          Y
                                      }

                                      {|RH5521:[param: A]|} interface I1
                                      {
                                      }

                                      {|RH5525:[typevar: A]|} delegate void D1<T>();

                                      [typevar: A, B]
                                      class O1<T>
                                      {
                                      }

                                      class C
                                      {
                                          {|RH5517:[param: A]|} int _f;

                                          {|RH5517:[param: A]|} const int K = 1;

                                          {|RH5511:[param: A]|} C()
                                          {
                                          }

                                          {|RH5511:[param: A]|} static C()
                                          {
                                          }

                                          {|RH5513:[param: A]|} ~C()
                                          {
                                          }

                                          {|RH5513:[typevar: A]|} void N<T>()
                                          {
                                              {|RH5513:[param: A]|} void L()
                                              {
                                              }
                                          }

                                          {|RH5513:[param: A]|} {|RH5513:[B]|} void M()
                                          {
                                          }

                                          {|RH5513:[param: A]|} public static C operator +(C a, C b) => a;

                                          {|RH5513:[param: A]|} public static implicit operator int(C c) => 0;

                                          [param: A]
                                          [param: B]
                                          void O()
                                          {
                                          }

                                          {|RH5515:[param: A]|} int P { get; set; }

                                          {|RH5515:[param: A]|} int this[int i] => i;

                                          {|RH5519:[param: A]|} event Action E;

                                          {|RH5519:[param: A]|} event Action F
                                          {
                                              {|RH5530:[param: A]|} add
                                              {
                                              }
                                              {|RH5530:[typevar: A]|} remove
                                              {
                                              }
                                          }

                                          int Q
                                          {
                                              {|RH5530:[typevar: A]|} get => _f;
                                              {|RH5530:[param: A]|} set => _f = value;
                                          }

                                          int S
                                          {
                                              [param: A]
                                              get;
                                              {|RH5530:[param: A]|} init;
                                          }

                                          int R { get; [param: A] set; }
                                      }

                                      sealed class A : Attribute
                                      {
                                      }

                                      sealed class B : Attribute
                                      {
                                      }
                                      """;

    /// <summary>
    /// The list-shape example of SHARED-ATTR-028, extended to every kind of declaration and accessor: each marked list holds two
    /// attributes, and the lists without a mark hold one or stand on an auto-property on one line
    /// </summary>
    internal const string Shape = """
                                  using System;

                                  {|RH5506:[typevar: A, B]|}
                                  class C1<T>
                                  {
                                  }

                                  {|RH5506:[param: A, B]|}
                                  record R1;

                                  {|RH5506:[param: A, B]|}
                                  record class R2;

                                  {|RH5508:[param: A, B]|}
                                  struct S1
                                  {
                                  }

                                  {|RH5508:[param: A, B]|}
                                  record struct S2;

                                  {|RH5508:[param: A, B]|}
                                  union U1(int, string);

                                  {|RH5510:[param: A, B]|}
                                  enum E1
                                  {
                                      {|RH5518:[param: A, B]|}
                                      X,
                                      [param: A]
                                      [param: B]
                                      Y
                                  }

                                  {|RH5522:[param: A, B]|}
                                  interface I1
                                  {
                                  }

                                  {|RH5526:[typevar: A, B]|}
                                  delegate void D1<T>();

                                  [typevar: A] [typevar: B] class O1<T>
                                  {
                                  }

                                  class C
                                  {
                                      {|RH5518:[param: A, B]|}
                                      int _f;

                                      {|RH5518:[param: A, B]|}
                                      const int K = 1;

                                      {|RH5512:[param: A, B]|}
                                      C()
                                      {
                                      }

                                      {|RH5512:[param: A, B]|}
                                      static C()
                                      {
                                      }

                                      {|RH5514:[param: A, B]|}
                                      ~C()
                                      {
                                      }

                                      {|RH5514:[param: A, B]|}
                                      void M()
                                      {
                                          {|RH5514:[param: A, B]|}
                                          void L()
                                          {
                                          }
                                      }

                                      {|RH5514:[param: A, B]|}
                                      public static C operator +(C a, C b) => a;

                                      {|RH5514:[param: A, B]|}
                                      public static implicit operator int(C c) => 0;

                                      [param: A] [param: B] void O()
                                      {
                                      }

                                      {|RH5516:[param: A, B]|}
                                      int P { get; set; }

                                      {|RH5516:[param: A, B]|}
                                      int this[int i] => i;

                                      {|RH5520:[param: A, B]|}
                                      event Action E;

                                      {|RH5520:[param: A, B]|}
                                      event Action F
                                      {
                                          {|RH5531:[param: A, B]|}
                                          add
                                          {
                                          }
                                          {|RH5531:[typevar: A, B]|}
                                          remove
                                          {
                                          }
                                      }

                                      int Q
                                      {
                                          {|RH5531:[typevar: A, B]|}
                                          get => _f;
                                          {|RH5531:[param: A, B]|}
                                          set => _f = value;
                                      }

                                      int S
                                      {
                                          [param: A]
                                          [param: B]
                                          get;
                                          {|RH5531:[param: A, B]|}
                                          init;
                                      }

                                      int R { get; [param: A, B] set; }
                                  }

                                  sealed class A : Attribute
                                  {
                                  }

                                  sealed class B : Attribute
                                  {
                                  }
                                  """;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// Matches a marked attribute list
    /// </summary>
    private static readonly Regex _markRegex = new(@"\{\|(?<id>RH\d{4}):(?<list>\[[^\]]*\])\|\}",
                                                   RegexOptions.ExplicitCapture,
                                                   Regex.InfiniteMatchTimeout);

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Keeps the marks of one rule in a source and removes those of every other rule
    /// </summary>
    /// <param name="source">Source with the marks of every rule</param>
    /// <param name="diagnosticId">Diagnostic ID of the rule whose marks stay</param>
    /// <returns>The source as the test of the rule expects it</returns>
    internal static string MarkedFor(string source, string diagnosticId)
    {
        Assert.Contains($"{{|{diagnosticId}:", source, "The source must mark a list for the rule.");

        return _markRegex.Replace(source,
                                  match => match.Groups["id"].Value == diagnosticId
                                               ? match.Value
                                               : match.Groups["list"].Value);
    }

    #endregion // Methods
}