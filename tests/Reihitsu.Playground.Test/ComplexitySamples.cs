namespace Reihitsu.Playground.Test;

/// <summary>
/// The examples of the Playground spec about the cognitive complexity, code and notes as the spec states them. A block of
/// notes shows each line that carries notes, the notes in front of the bar and the code behind it
/// </summary>
internal static class ComplexitySamples
{
    #region Constants

    /// <summary>
    /// The code of the PLAY-017 example
    /// </summary>
    internal const string Sum = """
                                using System.Collections.Generic;

                                class C
                                {
                                    private readonly int _step = 2;

                                    int Sum(List<int> values, bool strict)
                                    {
                                        var total = 0;

                                        foreach (var value in values)
                                        {
                                            if (value > 0 && strict)
                                            {
                                                total += value;
                                            }
                                            else
                                            {
                                                total += value > 9 ? 1 : _step;
                                            }
                                        }

                                        values.ForEach(value =>
                                                       {
                                                           if (value > 0)
                                                           {
                                                               total--;
                                                           }
                                                       });

                                        return total;
                                    }
                                }
                                """;

    /// <summary>
    /// The notes of <see cref="Sum"/>
    /// </summary>
    internal const string SumNotes = """
                                     _step: total 0           |     private readonly int _step = 2;
                                     Sum: total 10            |     int Sum(List<int> values, bool strict)
                                     +1 foreach               |         foreach (var value in values)
                                     +2 if (nesting 1), +1 && |             if (value > 0 && strict)
                                     +1 else                  |             else
                                     +3 ?: (nesting 2)        |                 total += value > 9 ? 1 : _step;
                                     +2 if (nesting 1)        |                            if (value > 0)
                                     """;

    /// <summary>
    /// The code of the first PLAY-018 example
    /// </summary>
    internal const string Structures = """
                                       class C
                                       {
                                           int M(int value, bool first, bool second, bool third)
                                           {
                                               while (value is 1 or 2)
                                               {
                                                   if (first)
                                                   {
                                                       if (second)
                                                       {
                                                           goto done;
                                                       }
                                                       else if (first && second || third)
                                                       {
                                                           value--;
                                                       }
                                                       else
                                                       {
                                                           value++;
                                                       }
                                                   }
                                               }

                                               done:
                                               return value == 1
                                                          ? 10
                                                          : value == 2
                                                              ? 20
                                                              : M(value - 1, first, second, third);
                                           }
                                       }
                                       """;

    /// <summary>
    /// The notes of <see cref="Structures"/>
    /// </summary>
    internal const string StructuresNotes = """
                                            M: total 15              |     int M(int value, bool first, bool second, bool third)
                                            +1 while, +1 or          |         while (value is 1 or 2)
                                            +2 if (nesting 1)        |             if (first)
                                            +3 if (nesting 2)        |                 if (second)
                                            +1 goto                  |                     goto done;
                                            +1 else if, +1 &&, +1 || |                 else if (first && second || third)
                                            +1 else                  |                 else
                                            +1 ?:                    |                    ? 10
                                            +1 ?:                    |                        ? 20
                                            +1 recursion             |                        : M(value - 1, first, second, third);
                                            """;

    /// <summary>
    /// The code of the second PLAY-018 example, whose structures start on another line than their token
    /// </summary>
    internal const string Wrapped = """
                                    using System;

                                    class Node
                                    {
                                        public Node Parent;

                                        public Node Next()
                                        {
                                            return this;
                                        }

                                        public int Depth(int start)
                                        {
                                            return Math.Max(start,
                                                            Depth(start + 1));
                                        }

                                        public int Kind(bool first, bool second, bool third)
                                        {
                                            return first
                                                   && second
                                                   || third
                                                       ? 1
                                                       : 0;
                                        }

                                        public Node Choose(Node first, Node second)
                                        {
                                            return first ?? second;
                                        }

                                        public int Pick(int value)
                                        {
                                            return Parent.Next()
                                                         .Next()
                                                         .Kind(true, false, true) switch
                                                   {
                                                       1 => value,
                                                       _ => 0
                                                   };
                                        }

                                        public int Fib(int n)
                                        {
                                            return Fib(n - 1) > 0 ? 1 : 0;
                                        }

                                        public bool Any(bool first, bool second, bool third)
                                        {
                                            return (first || second) && third;
                                        }

                                        public Node Walk(int steps)
                                        {
                                            return Choose(Walk(1),
                                                          Walk(steps));
                                        }
                                    }
                                    """;

    /// <summary>
    /// The notes of <see cref="Wrapped"/>
    /// </summary>
    internal const string WrappedNotes = """
                                         Next: total 0       |     public Node Next()
                                         Depth: total 1      |     public int Depth(int start)
                                         +1 recursion        |                         Depth(start + 1));
                                         Kind: total 3       |     public int Kind(bool first, bool second, bool third)
                                         +1 &&               |                && second
                                         +1 ||               |                || third
                                         +1 ?:               |                    ? 1
                                         Choose: total 0     |     public Node Choose(Node first, Node second)
                                         Pick: total 1       |     public int Pick(int value)
                                         +1 switch           |                      .Kind(true, false, true) switch
                                         Fib: total 2        |     public int Fib(int n)
                                         +1 recursion, +1 ?: |         return Fib(n - 1) > 0 ? 1 : 0;
                                         Any: total 2        |     public bool Any(bool first, bool second, bool third)
                                         +1 ||, +1 &&        |         return (first || second) && third;
                                         Walk: total 1       |     public Node Walk(int steps)
                                         +1 recursion        |         return Choose(Walk(1),
                                         """;

    /// <summary>
    /// The code of the first PLAY-019 example
    /// </summary>
    internal const string Members = """
                                    using System;

                                    abstract class C
                                    {
                                        private int _count;
                                        private int _step = 2;

                                        public Func<int, int> Next = value =>
                                                                     {
                                                                         if (value > 0)
                                                                         {
                                                                             return value;
                                                                         }

                                                                         return 0;
                                                                     };

                                        public int Total { get; set; }

                                        public int Value
                                        {
                                            get => _count > 0 ? _count : 0;
                                            set => _count = value;
                                        }

                                        public int this[int index] => index > 0 ? index : 0;

                                        public abstract void Run();

                                        public int Add(int left)
                                        {
                                            return Twice(left) + _step;

                                            int Twice(int value)
                                            {
                                                return value > 0 ? value * 2 : 0;
                                            }
                                        }

                                        public static bool operator !(C value)
                                        {
                                            return value == null || value._count == 0;
                                        }
                                    }
                                    """;

    /// <summary>
    /// The notes of <see cref="Members"/>
    /// </summary>
    internal const string MembersNotes = """
                                         _step: total 0       |     private int _step = 2;
                                         Next: total 2        |     public Func<int, int> Next = value =>
                                         +2 if (nesting 1)    |                                      if (value > 0)
                                         get: total 1, +1 ?:  |         get => _count > 0 ? _count : 0;
                                         set: total 0         |         set => _count = value;
                                         this: total 1, +1 ?: |     public int this[int index] => index > 0 ? index : 0;
                                         Add: total 0         |     public int Add(int left)
                                         Twice: total 1       |         int Twice(int value)
                                         +1 ?:                |             return value > 0 ? value * 2 : 0;
                                         !: total 1           |     public static bool operator !(C value)
                                         +1 ||                |         return value == null || value._count == 0;
                                         """;

    /// <summary>
    /// The code of the second PLAY-019 example, the names of more than one word
    /// </summary>
    internal const string Names = """
                                  interface I
                                  {
                                      int Get();
                                  }

                                  interface I<T>
                                  {
                                      int Count { get; }

                                      int this[int index] { get; }

                                      int Get();
                                  }

                                  class C : I, I<int>
                                  {
                                      ~C()
                                      {
                                      }

                                      public static implicit operator int(C value)
                                      {
                                          return 0;
                                      }

                                      public static explicit operator byte(C value)
                                      {
                                          return 0;
                                      }

                                      public static explicit operator checked byte(C value)
                                      {
                                          return 0;
                                      }

                                      public static C operator +(C left, C right)
                                      {
                                          return left;
                                      }

                                      public static C operator checked +(C left, C right)
                                      {
                                          return left;
                                      }

                                      int I.Get()
                                      {
                                          return 0;
                                      }

                                      int I<int>.Get()
                                      {
                                          return 0;
                                      }

                                      int I<int>.Count => 0;

                                      int I<int>.this[int index] => index;

                                      int @default()
                                      {
                                          return 0;
                                      }

                                      TItem Same<TItem>(TItem item)
                                      {
                                          return item;
                                      }
                                  }
                                  """;

    /// <summary>
    /// The totals of <see cref="Names"/>, in the order of the code
    /// </summary>
    internal const string NamesNotes = """
                                       ~C: total 0
                                       operator int: total 0
                                       operator byte: total 0
                                       operator checked byte: total 0
                                       +: total 0
                                       checked +: total 0
                                       I.Get: total 0
                                       I<int>.Get: total 0
                                       I<int>.Count: total 0
                                       I<int>.this: total 0
                                       @default: total 0
                                       Same: total 0
                                       """;

    /// <summary>
    /// The code of the third PLAY-019 example, an operator that implements an interface explicitly
    /// </summary>
    internal const string ExplicitOperator = """
                                             interface IAdd<TSelf>
                                                 where TSelf : IAdd<TSelf>
                                             {
                                                 static abstract TSelf operator +(TSelf left, TSelf right);
                                             }

                                             class C : IAdd<C>
                                             {
                                                 static C IAdd<C>.operator +(C left, C right)
                                                 {
                                                     return left;
                                                 }
                                             }
                                             """;

    /// <summary>
    /// The code of the first PLAY-020 example, a total above the limit and one at the limit
    /// </summary>
    internal const string Limit = """
                                  class C
                                  {
                                      int Score(int[] values)
                                      {
                                          int total = 0;

                                          foreach (var value in values)
                                          {
                                              if (value > 0)
                                              {
                                                  if (value % 2 == 0)
                                                  {
                                                      for (int i = 0; i < value; i++)
                                                      {
                                                          if (i % 3 == 0)
                                                          {
                                                              total += i;
                                                          }
                                                          else if (i % 5 == 0)
                                                          {
                                                              total -= i;
                                                          }
                                                      }
                                                  }
                                              }
                                          }

                                          return total;
                                      }

                                      int Limit(int[] values)
                                      {
                                          int total = 0;

                                          foreach (var value in values)
                                          {
                                              if (value > 0)
                                              {
                                                  if (value % 2 == 0)
                                                  {
                                                      for (int i = 0; i < value; i++)
                                                      {
                                                          if (i % 3 == 0)
                                                          {
                                                              total += i;
                                                          }
                                                      }
                                                  }
                                              }
                                          }

                                          return total;
                                      }
                                  }
                                  """;

    /// <summary>
    /// The totals of <see cref="Limit"/>
    /// </summary>
    internal const string LimitTotals = """
                                        Score: total 16, above the limit of 15 |     int Score(int[] values)
                                        Limit: total 15                        |     int Limit(int[] values)
                                        """;

    /// <summary>
    /// The code of the second PLAY-020 example, in which nothing is nested
    /// </summary>
    internal const string Flat = """
                                 class C
                                 {
                                     string Validate(string name, int age, string email, string country, string zip, string phone)
                                     {
                                         if (name == null || name.Length == 0)
                                         {
                                             return "name";
                                         }

                                         if (age < 0 || age > 150)
                                         {
                                             return "age";
                                         }

                                         if (age < 18 && country == "US")
                                         {
                                             return "minor";
                                         }

                                         if (email != null && !email.Contains('@'))
                                         {
                                             return "email";
                                         }

                                         if (country is not ("DE" or "AT" or "CH"))
                                         {
                                             return "country";
                                         }

                                         if (zip.Length != 5 && country == "DE")
                                         {
                                             return "zip";
                                         }

                                         if (phone != null && phone.Length < 6 || phone == "")
                                         {
                                             return "phone";
                                         }

                                         return email == null
                                                    ? "ok"
                                                    : email.EndsWith(".test")
                                                        ? "test"
                                                        : "ok";
                                     }
                                 }
                                 """;

    /// <summary>
    /// The code of the third PLAY-020 example, whose structures nest in a lambda alone or not at all
    /// </summary>
    internal const string Lambdas = """
                                    using System;
                                    using System.Collections.Generic;

                                    class C
                                    {
                                        void Load(List<int> values)
                                        {
                                            values.ForEach(value =>
                                                           {
                                                               if (value > 0 && value < 10)
                                                               {
                                                                   Console.WriteLine(1);
                                                               }

                                                               if (value > 10 && value < 20)
                                                               {
                                                                   Console.WriteLine(2);
                                                               }

                                                               if (value > 20 && value < 30)
                                                               {
                                                                   Console.WriteLine(3);
                                                               }

                                                               if (value > 30 && value < 40)
                                                               {
                                                                   Console.WriteLine(4);
                                                               }

                                                               if (value > 40 && value < 50)
                                                               {
                                                                   Console.WriteLine(5);
                                                               }

                                                               if (value > 50)
                                                               {
                                                                   Console.WriteLine(6);
                                                               }
                                                           });
                                        }

                                        bool Mark(bool active, bool a, bool b, bool c)
                                        {
                                            var last = false;

                                            if (active)
                                            {
                                                last = a && b || a && c || b && c;
                                                last = a && c || b && a || last && c;
                                                last = b && c || a && c || last && b;
                                                last = last && a;
                                            }

                                            return last;
                                        }
                                    }
                                    """;

    /// <summary>
    /// The totals of <see cref="Lambdas"/>
    /// </summary>
    internal const string LambdasTotals = """
                                          Load: total 17, not reported: only lambdas nest |     void Load(List<int> values)
                                          Mark: total 17, not reported: nothing is nested |     bool Mark(bool active, bool a, bool b, bool c)
                                          """;

    /// <summary>
    /// The code of the first PLAY-021 example, a method marked with <c>[GeneratedCode]</c>
    /// </summary>
    internal const string Marked = """
                                   using System.CodeDom.Compiler;

                                   class C
                                   {
                                       [GeneratedCode("tool", "1.0")]
                                       int First(int value)
                                       {
                                           return value > 0 ? 1 : 0;
                                       }

                                       int Second(int value)
                                       {
                                           return value > 0 ? 1 : 0;
                                       }
                                   }
                                   """;

    /// <summary>
    /// The notes of <see cref="Marked"/>
    /// </summary>
    internal const string MarkedNotes = """
                                        Second: total 1 |     int Second(int value)
                                        +1 ?:           |         return value > 0 ? 1 : 0;
                                        """;

    /// <summary>
    /// The code of the second PLAY-021 example, marked code that RH2009 judges
    /// </summary>
    internal const string MarkedButJudged = """
                                            using System.CodeDom.Compiler;

                                            [GeneratedCode("tool", "1.0")]
                                            partial class C
                                            {
                                                int A(int value)
                                                {
                                                    return value > 0 ? 1 : 0;
                                                }
                                            }

                                            partial class C
                                            {
                                                int M(int value)
                                                {
                                                    return L(value);

                                                    [GeneratedCode("tool", "1.0")]
                                                    int L(int other)
                                                    {
                                                        return other > 0 ? 1 : 0;
                                                    }
                                                }
                                            }

                                            [GeneratedCode("tool", "1.0")]
                                            class D
                                            {
                                                int B(int value)
                                                {
                                                    return value > 0 ? 1 : 0;
                                                }
                                            }
                                            """;

    /// <summary>
    /// The notes of <see cref="MarkedButJudged"/>
    /// </summary>
    internal const string MarkedButJudgedNotes = """
                                                 A: total 1 |     int A(int value)
                                                 +1 ?:      |         return value > 0 ? 1 : 0;
                                                 M: total 0 |     int M(int value)
                                                 L: total 1 |         int L(int other)
                                                 +1 ?:      |             return other > 0 ? 1 : 0;
                                                 """;

    /// <summary>
    /// The PLAY-021 example of input that the formatter leaves unchanged as unsupported
    /// </summary>
    internal const string Unsupported = """
                                        class C
                                        {
                                            int M(int value)
                                            {
                                                int /* c */ a = 1;

                                                return value > 0 ? a : 0;
                                            }
                                        }
                                        """;

    /// <summary>
    /// The PLAY-021 example without a member that RH2009 judges
    /// </summary>
    internal const string NoMember = """
                                     interface I
                                     {
                                         void M();
                                     }

                                     class C
                                     {
                                         public int Total { get; set; }
                                     }
                                     """;

    /// <summary>
    /// The PLAY-021 example of marked properties, indexers, and events, whose accessors have no notes
    /// </summary>
    internal const string MarkedAccessors = """
                                            using System;
                                            using System.CodeDom.Compiler;

                                            partial class C
                                            {
                                                private int _value;
                                                private Action _done;

                                                [GeneratedCode("tool", "1.0")]
                                                public int Block
                                                {
                                                    get
                                                    {
                                                        return Positive(_value);

                                                        int Positive(int value)
                                                        {
                                                            return value > 0 ? value : 0;
                                                        }
                                                    }
                                                    set => _value = value;
                                                }

                                                [GeneratedCode("tool", "1.0")]
                                                public int this[int index]
                                                {
                                                    get => index > 0 ? _value : 0;
                                                    set => _value = value;
                                                }

                                                [GeneratedCode("tool", "1.0")]
                                                public event Action Done
                                                {
                                                    add => _done += value;
                                                    remove => _done -= value;
                                                }

                                                [GeneratedCode("tool", "1.0")]
                                                public partial int Split { get; set; }

                                                public int Half
                                                {
                                                    [GeneratedCode("tool", "1.0")]
                                                    get => _value > 0 ? 1 : 0;
                                                    set => _value = value;
                                                }
                                            }

                                            partial class C
                                            {
                                                public partial int Split
                                                {
                                                    get => _value > 0 ? 1 : 0;
                                                    set => _value = value;
                                                }
                                            }
                                            """;

    /// <summary>
    /// The PLAY-021 example of the names of the attribute, whose last method lacks the <c>using</c> directive
    /// </summary>
    internal const string AttributeNames = """
                                           using Tool = System.CodeDom.Compiler.GeneratedCodeAttribute;

                                           class C
                                           {
                                               [Tool("tool", "1.0")]
                                               int Alias(int value)
                                               {
                                                   return value > 0 ? 1 : 0;
                                               }

                                               [System.CodeDom.Compiler.GeneratedCode("tool", "1.0")]
                                               int Full(int value)
                                               {
                                                   return value > 0 ? 1 : 0;
                                               }

                                               [GeneratedCode("tool", "1.0")]
                                               int Missing(int value)
                                               {
                                                   return value > 0 ? 1 : 0;
                                               }
                                           }
                                           """;

    /// <summary>
    /// The notes of <see cref="AttributeNames"/>
    /// </summary>
    internal const string AttributeNamesNotes = """
                                                Missing: total 1 |     int Missing(int value)
                                                +1 ?:            |         return value > 0 ? 1 : 0;
                                                """;

    /// <summary>
    /// The code of the first PLAY-022 example, in which <c>Order</c> is not declared and <c>using</c> directives are missing
    /// </summary>
    internal const string Unknown = """
                                    class C
                                    {
                                        private Order _order;

                                        bool Flags(Order order, bool strict)
                                        {
                                            return order.IsPaid & strict;
                                        }

                                        bool Both(Order order, bool strict)
                                        {
                                            return order.IsPaid && strict;
                                        }

                                        int Own(List<int> values)
                                        {
                                            return Own(values.Skip(1).ToList());
                                        }

                                        int Find(int id)
                                        {
                                            return _order.Find(id);
                                        }
                                    }
                                    """;

    /// <summary>
    /// The notes of <see cref="Unknown"/>
    /// </summary>
    internal const string UnknownNotes = """
                                         Flags: total 0 |     bool Flags(Order order, bool strict)
                                         Both: total 1  |     bool Both(Order order, bool strict)
                                         +1 &&          |         return order.IsPaid && strict;
                                         Own: total 1   |     int Own(List<int> values)
                                         +1 recursion   |         return Own(values.Skip(1).ToList());
                                         Find: total 0  |     int Find(int id)
                                         """;

    /// <summary>
    /// The code of the second PLAY-022 example, whose preprocessor symbols the code defines or does not define
    /// </summary>
    internal const string Symbols = """
                                    #define LOCAL

                                    class C
                                    {
                                        int M(int value)
                                        {
                                    #if NET
                                            if (value > 0)
                                            {
                                                return 1;
                                            }
                                    #else
                                            while (value > 0)
                                            {
                                                value--;
                                            }
                                    #endif

                                            return 0;
                                        }

                                        int N(int value)
                                        {
                                    #if LOCAL
                                            if (value > 0)
                                            {
                                                return 1;
                                            }
                                    #endif

                                            return 0;
                                        }
                                    }
                                    """;

    /// <summary>
    /// The code of the third PLAY-022 example, <c>partial</c> members whose part without a body alone is marked
    /// </summary>
    internal const string PartialMembers = """
                                           using System.CodeDom.Compiler;
                                           using System.Collections.Generic;

                                           partial class C
                                           {
                                               [GeneratedCode("tool", "1.0")]
                                               public partial C(System.Collections.Generic.List<int> values);

                                               [GeneratedCode("tool", "1.0")]
                                               public partial int this[System.Collections.Generic.List<int> values] { get; }

                                               [GeneratedCode("tool", "1.0")]
                                               public partial int Same(List<int> values);

                                               [GeneratedCode("tool", "1.0")]
                                               public partial int Other(System.Collections.Generic.List<int> values);

                                               [GeneratedCode("tool", "1.0")]
                                               public partial System.Collections.Generic.List<int> Result(int value);
                                           }

                                           partial class C
                                           {
                                               public partial C(List<int> values)
                                               {
                                               }

                                               public partial int this[List<int> values] => values == null ? 0 : 1;

                                               public partial int Same(List<int> values)
                                               {
                                                   return values == null ? 0 : 1;
                                               }

                                               public partial int Other(List<int> values)
                                               {
                                                   return values == null ? 0 : 1;
                                               }

                                               public partial List<int> Result(int value)
                                               {
                                                   return value > 0 ? new List<int>() : null;
                                               }
                                           }
                                           """;

    /// <summary>
    /// The notes of <see cref="PartialMembers"/>
    /// </summary>
    internal const string PartialMembersNotes = """
                                                C: total 0           |     public partial C(List<int> values)
                                                this: total 1, +1 ?: |     public partial int this[List<int> values] => values == null ? 0 : 1;
                                                Other: total 1       |     public partial int Other(List<int> values)
                                                +1 ?:                |         return values == null ? 0 : 1;
                                                """;

    /// <summary>
    /// The PLAY-025 example, input that the formatter leaves unchanged and that holds no member RH2009 judges
    /// </summary>
    internal const string UnsupportedWithoutMember = """
                                                     class C
                                                     {
                                                         private int /* c */ _value;
                                                     }
                                                     """;

    #endregion // Constants
}