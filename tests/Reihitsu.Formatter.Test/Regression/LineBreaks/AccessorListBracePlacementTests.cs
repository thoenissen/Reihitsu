using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests that the braces of an accessor list the line-break phase lays out over several lines start their own lines, for
/// properties, indexers, and events, whether or not an accessor body changes in the same pass (FMT-BREAK-025)
/// </summary>
[TestClass]
public class AccessorListBracePlacementTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies that the closing brace of an event's accessor list, written behind the last accessor, starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-025")]
    public void EventClosingBraceBehindTheLastAccessorStartsItsOwnLine()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 private EventHandler _e;

                                 public event EventHandler Changed
                                 {
                                     add => _e += value;
                                     remove => _e -= value; }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    private EventHandler _e;

                                    public event EventHandler Changed
                                    {
                                        add => _e += value;
                                        remove => _e -= value;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an event's accessor list whose opening brace and first accessor stand on the signature line gets the
    /// brace and the accessor on lines of their own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-025")]
    public void EventOpeningBraceAndFirstAccessorOnTheSignatureLineStartTheirOwnLines()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 private EventHandler _e;

                                 public event EventHandler Changed { add => _e += value;
                                     remove => _e -= value;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    private EventHandler _e;

                                    public event EventHandler Changed
                                    {
                                        add => _e += value;
                                        remove => _e -= value;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an event's first accessor written behind the opening brace, which already stands on its own line, starts
    /// its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-025")]
    public void EventFirstAccessorBehindTheOpeningBraceStartsItsOwnLine()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 private EventHandler _e;

                                 public event EventHandler Changed
                                 { add => _e += value;
                                     remove => _e -= value;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    private EventHandler _e;

                                    public event EventHandler Changed
                                    {
                                        add => _e += value;
                                        remove => _e -= value;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an indexer whose block accessors are reflowed in the same pass gets the closing brace of its accessor
    /// list, written behind the last accessor, on a line of its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-025")]
    public void IndexerClosingBraceBehindAReflowedAccessorStartsItsOwnLine()
    {
        const string input = """
                             class C
                             {
                                 private int[] _a = new int[1];

                                 public int this[int i]
                                 {
                                     get { var x = _a[i]; return x; }
                                     set { _a[i] = value; Changed(); } }

                                 void Changed()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    private int[] _a = new int[1];

                                    public int this[int i]
                                    {
                                        get
                                        {
                                            var x = _a[i];

                                            return x;
                                        }
                                        set
                                        {
                                            _a[i] = value;
                                            Changed();
                                        }
                                    }

                                    void Changed()
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a property of a nested type, whose accessor list stands on one line with block accessors reflowed in the
    /// same pass, gets its braces and accessors on lines of their own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-025")]
    public void NestedTypePropertyWithReflowedAccessorsGetsItsBracesOnOwnLines()
    {
        const string input = """
                             class C
                             {
                                 class Inner
                                 {
                                     private int _x;

                                     public int X { get { var a = _x; return a; } set { _x = value; } }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    class Inner
                                    {
                                        private int _x;

                                        public int X
                                        {
                                            get
                                            {
                                                var a = _x;

                                                return a;
                                            }
                                            set => _x = value;
                                        }
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}