namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Sources shared by the attribute rules' tests of SHARED-ATTR-027: the own attribute lists of a lambda, of every target, which
/// no rule that uses <c>shared/attribute-targets.md</c> reports, and the lists of a local function and of a lambda's parameter,
/// which stay reported
/// </summary>
internal static class LambdaOwnAttributeListSources
{
    #region Constants

    /// <summary>
    /// The example of SHARED-ATTR-027, extended by a list of several attributes for every target a list-shape rule checks: a
    /// lambda's own lists of every specifier, sharing their line with the lambda or starting a line of their own, holding one or
    /// several attributes, and repeating a target. No rule that uses <c>shared/attribute-targets.md</c> reports any of them
    /// </summary>
    internal const string EveryTarget = """
                                        using System;

                                        class C
                                        {
                                            void M()
                                            {
                                                Func<int, int> a = [A] (int x) => x;
                                                Func<int, int> b = [A, B] (int x) => x;
                                                Func<int, int> m = [method: A] static (int x) => x;
                                                Func<int, int> r = [return: A] (int x) => x;
                                                Func<int, int> u = [return: A, B] (int x) => x;
                                                Func<int, int> w = [A]
                                                    (int x) => x;
                                                Func<int, int> f = [field: A, B] (int x) => x;
                                                Func<int, int> p = [property: A] (int x) => x;
                                                Func<int, int> e = [event: A] (int x) => x;
                                                Func<int, int> s = [assembly: A] (int x) => x;
                                                Func<int, int> o = [module: A] (int x) => x;
                                                Func<int, int> q = [param: A] [param: B] (int x) => x;
                                                Func<int, int> t = [typevar: A] [typevar: B] (int x) => x;
                                                Func<int, int> v = [param: A]
                                                    (int x) => x;
                                                Func<int, int> sa = [assembly: A, B] (int x) => x;
                                                Func<int, int> mo = [module: A, B] (int x) => x;
                                                Func<int, int> pr = [property: A, B] (int x) => x;
                                                Func<int, int> ev = [event: A, B] (int x) => x;
                                                Func<int, int> fi = [field: A]
                                                    (int x) => x;
                                                Func<int, int> ty = [type: A] [method: B] (int x) => x;
                                            }
                                        }

                                        sealed class A : Attribute
                                        {
                                        }

                                        sealed class B : Attribute
                                        {
                                        }
                                        """;

    #endregion // Constants
}