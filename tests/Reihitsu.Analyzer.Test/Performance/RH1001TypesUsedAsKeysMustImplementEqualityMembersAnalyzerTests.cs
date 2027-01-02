using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Performance;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Performance;

/// <summary>
/// Test methods for <see cref="RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzerTests"/>
/// </summary>
[TestClass]
public class RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzerTests : AnalyzerTestsBase<RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer>
{
    #region Constants

    /// <summary>
    /// Test data for verifying that struct types used as dictionary/set keys must implement equality members
    /// </summary>
    private const string TestData = """
                                    using System;
                                    using System.Collections.Concurrent;
                                    using System.Collections.Frozen;
                                    using System.Collections.Generic;
                                    using System.Collections.Immutable;
                                    using System.Diagnostics.CodeAnalysis;

                                    namespace Reihitsu.Analyzer.Test.Performance.Resources;

                                    internal class Class;
                                    internal struct NotImplementedStruct;
                                    internal struct OverrideStruct
                                    {
                                        public override bool Equals([NotNullWhen(true)] object obj) => true;
                                        public override int GetHashCode() => 0;
                                    }
                                    internal struct EquatableStruct : IEquatable<EquatableStruct>
                                    {
                                        public bool Equals(EquatableStruct other) => true;
                                    }

                                    internal class RH1001
                                    {
                                        internal class ClassTest
                                        {
                                            private Dictionary<Class, string> _dictionary = new Dictionary<Class, string>();
                                            private HashSet<Class> _hashSet = new HashSet<Class>();
                                            private ConcurrentDictionary<Class, string> _concurrentDictionary = new ConcurrentDictionary<Class, string>();
                                            private ImmutableDictionary<Class, string> _immutableDictionary;
                                            private ImmutableHashSet<Class> _immutableHashSet;
                                            private FrozenDictionary<Class, string> _frozenDictionary;
                                            private FrozenSet<Class> _frozenSet;
                                        }

                                        internal class NotImplementedStructTest
                                        {
                                            private Dictionary<{|#0:NotImplementedStruct|}, string> _dictionary = new Dictionary<{|#1:NotImplementedStruct|}, string>();
                                            private HashSet<{|#2:NotImplementedStruct|}> _hashSet = new HashSet<{|#3:NotImplementedStruct|}>();
                                            private ConcurrentDictionary<{|#4:NotImplementedStruct|}, string> _concurrentDictionary = new ConcurrentDictionary<{|#5:NotImplementedStruct|}, string>();
                                            private ImmutableDictionary<{|#6:NotImplementedStruct|}, string> _immutableDictionary;
                                            private ImmutableHashSet<{|#7:NotImplementedStruct|}> _immutableHashSet;
                                            private FrozenDictionary<{|#8:NotImplementedStruct|}, string> _frozenDictionary;
                                            private FrozenSet<{|#9:NotImplementedStruct|}> _frozenSet;
                                        }

                                        internal class OverrideStructTest
                                        {
                                            private Dictionary<OverrideStruct, string> _dictionary = new Dictionary<OverrideStruct, string>();
                                            private HashSet<OverrideStruct> _hashSet = new HashSet<OverrideStruct>();
                                            private ConcurrentDictionary<OverrideStruct, string> _concurrentDictionary = new ConcurrentDictionary<OverrideStruct, string>();
                                            private ImmutableDictionary<OverrideStruct, string> _immutableDictionary;
                                            private ImmutableHashSet<OverrideStruct> _immutableHashSet;
                                            private FrozenDictionary<OverrideStruct, string> _frozenDictionary;
                                            private FrozenSet<OverrideStruct> _frozenSet;
                                        }
                                        internal class EquatableStructTest
                                        {
                                            private Dictionary<EquatableStruct, string> _dictionary = new Dictionary<EquatableStruct, string>();
                                            private HashSet<EquatableStruct> _hashSet = new HashSet<EquatableStruct>();
                                            private ConcurrentDictionary<EquatableStruct, string> _concurrentDictionary = new ConcurrentDictionary<EquatableStruct, string>();
                                            private ImmutableDictionary<EquatableStruct, string> _immutableDictionary;
                                            private ImmutableHashSet<EquatableStruct> _immutableHashSet;
                                            private FrozenDictionary<EquatableStruct, string> _frozenDictionary;
                                            private FrozenSet<EquatableStruct> _frozenSet;
                                        }
                                    }
                                    """;

    /// <summary>
    /// Test data for verifying that a struct implementing <c>IEquatable&lt;T&gt;</c> transitively, through an
    /// intermediate interface, is not flagged
    /// </summary>
    private const string TransitiveEquatableTestData = """
                                                       using System;
                                                       using System.Collections.Generic;

                                                       namespace Reihitsu.Analyzer.Test.Performance.Resources;

                                                       internal interface IEquatableViaInterface : IEquatable<TransitiveEquatableStruct>;

                                                       internal struct TransitiveEquatableStruct : IEquatableViaInterface
                                                       {
                                                           public bool Equals(TransitiveEquatableStruct other) => true;
                                                           public override int GetHashCode() => 0;
                                                       }

                                                       internal class RH1001
                                                       {
                                                           internal class TransitiveEquatableStructTest
                                                           {
                                                               private Dictionary<TransitiveEquatableStruct, string> _dictionary = new Dictionary<TransitiveEquatableStruct, string>();
                                                           }
                                                       }
                                                       """;

    /// <summary>
    /// Test data for verifying that a struct without equality members used only as a dictionary <em>value</em>
    /// (with a <c>string</c> key) is not flagged, because only key positions are hashed
    /// </summary>
    private const string StructValueTestData = """
                                               using System.Collections.Concurrent;
                                               using System.Collections.Frozen;
                                               using System.Collections.Generic;
                                               using System.Collections.Immutable;

                                               namespace Reihitsu.Analyzer.Test.Performance.Resources;

                                               internal struct NotImplementedStruct;

                                               internal class RH1001
                                               {
                                                   internal class StructValueTest
                                                   {
                                                       private Dictionary<string, NotImplementedStruct> _dictionary = new Dictionary<string, NotImplementedStruct>();
                                                       private ConcurrentDictionary<string, NotImplementedStruct> _concurrentDictionary = new ConcurrentDictionary<string, NotImplementedStruct>();
                                                       private ImmutableDictionary<string, NotImplementedStruct> _immutableDictionary;
                                                       private FrozenDictionary<string, NotImplementedStruct> _frozenDictionary;
                                                   }
                                               }
                                               """;

    /// <summary>
    /// Test data for verifying that collection constructions receiving an explicit custom
    /// <c>IEqualityComparer&lt;T&gt;</c> are exempt, since the comparer bypasses the key type's own equality members
    /// </summary>
    private const string CustomComparerConstructionTestData = """
                                                              using System.Collections.Concurrent;
                                                              using System.Collections.Generic;

                                                              namespace Reihitsu.Analyzer.Test.Performance.Resources;

                                                              internal struct NotImplementedStruct;

                                                              internal class NotImplementedStructComparer : IEqualityComparer<NotImplementedStruct>
                                                              {
                                                                  public bool Equals(NotImplementedStruct x, NotImplementedStruct y) => true;
                                                                  public int GetHashCode(NotImplementedStruct obj) => 0;
                                                              }

                                                              internal class RH1001
                                                              {
                                                                  private static readonly IEqualityComparer<NotImplementedStruct> _comparer = new NotImplementedStructComparer();

                                                                  private object CreateDictionary() => new System.Collections.Generic.Dictionary<NotImplementedStruct, string>(_comparer);
                                                                  private object CreateHashSet() => new HashSet<NotImplementedStruct>(comparer: _comparer);
                                                                  private object CreateConcurrentDictionary() => new ConcurrentDictionary<NotImplementedStruct, string>(
                                                                      capacity: 1,
                                                                      concurrencyLevel: 1,
                                                                      comparer: _comparer);
                                                              }
                                                              """;

    /// <summary>
    /// Test data for verifying that a <see langword="null"/> or default comparer argument is treated like an
    /// omitted comparer and does not exempt the diagnostic
    /// </summary>
    private const string NullLikeComparerConstructionTestData = """
                                                                using System.Collections.Concurrent;
                                                                using System.Collections.Generic;

                                                                namespace Reihitsu.Analyzer.Test.Performance.Resources;

                                                                internal struct NotImplementedStruct;

                                                                internal class RH1001
                                                                {
                                                                    private object CreateDictionary() => new Dictionary<{|#0:NotImplementedStruct|}, string>(comparer: null);
                                                                    private object CreateHashSet() => new HashSet<{|#1:NotImplementedStruct|}>(comparer: default);
                                                                    private object CreateConcurrentDictionary() => new ConcurrentDictionary<{|#2:NotImplementedStruct|}, string>(
                                                                        default(IEqualityComparer<NotImplementedStruct>));
                                                                }
                                                                """;

    /// <summary>
    /// Test data for verifying that a collection used as a nested type argument is still flagged when the outer
    /// object creation happens to receive an equality comparer
    /// </summary>
    private const string NestedCollectionTypeArgumentTestData = """
                                                                using System.Collections.Generic;

                                                                namespace Reihitsu.Analyzer.Test.Performance.Resources;

                                                                internal struct NotImplementedStruct;

                                                                internal class Wrapper<T>
                                                                {
                                                                    internal Wrapper(IEqualityComparer<NotImplementedStruct> comparer)
                                                                    {
                                                                    }
                                                                }

                                                                internal class RH1001
                                                                {
                                                                    private static readonly IEqualityComparer<NotImplementedStruct> _comparer;

                                                                    private object CreateWrapper() => new Wrapper<Dictionary<{|#0:NotImplementedStruct|}, string>>(_comparer);
                                                                }
                                                                """;

    /// <summary>
    /// Test data for verifying that an identical collection type referenced inside a constructor argument is not
    /// mistaken for the collection type being constructed
    /// </summary>
    private const string RepeatedCollectionTypeArgumentTestData = """
                                                                  using System.Collections.Generic;

                                                                  namespace Reihitsu.Analyzer.Test.Performance.Resources;

                                                                  internal struct NotImplementedStruct;

                                                                  internal class NotImplementedStructComparer : IEqualityComparer<NotImplementedStruct>
                                                                  {
                                                                      public bool Equals(NotImplementedStruct x, NotImplementedStruct y) => true;
                                                                      public int GetHashCode(NotImplementedStruct obj) => 0;
                                                                  }

                                                                  internal class RH1001
                                                                  {
                                                                      private object CreateDictionary() => new Dictionary<NotImplementedStruct, int>(
                                                                          typeof(Dictionary<{|#0:NotImplementedStruct|}, int>).Name.Length,
                                                                          new NotImplementedStructComparer());
                                                                  }
                                                                  """;

    /// <summary>
    /// Test data for verifying that wrapped <see langword="null"/> comparer arguments do not exempt collection
    /// constructions
    /// </summary>
    private const string WrappedNullComparerConstructionTestData = """
                                                                   using System.Collections.Concurrent;
                                                                   using System.Collections.Generic;

                                                                   namespace Reihitsu.Analyzer.Test.Performance.Resources;

                                                                   internal struct NotImplementedStruct;

                                                                   internal class RH1001
                                                                   {
                                                                       private object CreateDictionaryWithCast() => new Dictionary<{|#0:NotImplementedStruct|}, int>(
                                                                           comparer: (IEqualityComparer<NotImplementedStruct>)null);

                                                                       private object CreateHashSetWithParentheses() => new HashSet<{|#1:NotImplementedStruct|}>(
                                                                           comparer: ((IEqualityComparer<NotImplementedStruct>)null));

                                                                       private object CreateConcurrentDictionaryWithNullForgiving() => new ConcurrentDictionary<{|#2:NotImplementedStruct|}, int>(
                                                                           comparer: ((IEqualityComparer<NotImplementedStruct>)null)!);

                                                                       private object CreateDictionaryWithConversions() => new Dictionary<{|#3:NotImplementedStruct|}, int>(
                                                                           comparer: (IEqualityComparer<NotImplementedStruct>)(object)null);
                                                                   }
                                                                   """;

    /// <summary>
    /// Test data for verifying that <c>default(T)</c> supplies a non-null comparer for a non-nullable value-type
    /// comparer, while a nullable value-type comparer still produces <see langword="null"/>
    /// </summary>
    private const string ValueTypeDefaultComparerConstructionTestData = """
                                                                        using System.Collections.Generic;

                                                                          namespace Reihitsu.Analyzer.Test.Performance.Resources;

                                                                          internal struct NotImplementedStruct;

                                                                          internal readonly struct NotImplementedStructComparer : IEqualityComparer<NotImplementedStruct>
                                                                          {
                                                                              public bool Equals(NotImplementedStruct x, NotImplementedStruct y) => true;
                                                                              public int GetHashCode(NotImplementedStruct obj) => 0;
                                                                          }

                                                                          internal class RH1001
                                                                          {
                                                                              private object CreateHashSet() => new HashSet<NotImplementedStruct>(
                                                                                  comparer: default(NotImplementedStructComparer));

                                                                             private object CreateDictionaryWithNullableComparer() => new Dictionary<{|#0:NotImplementedStruct|}, int>(
                                                                                 comparer: default(NotImplementedStructComparer?));

                                                                             private object CreateHashSetWithConvertedComparer() => new HashSet<NotImplementedStruct>(
                                                                                 comparer: (IEqualityComparer<NotImplementedStruct>)default(NotImplementedStructComparer));

                                                                             private object CreateDictionaryWithConvertedNullableComparer() => new Dictionary<{|#1:NotImplementedStruct|}, int>(
                                                                                 comparer: (IEqualityComparer<NotImplementedStruct>)default(NotImplementedStructComparer?));
                                                                        }
                                                                        """;

    /// <summary>
    /// Test data for verifying that target-typed collection constructions use their bound constructor's comparer
    /// semantics
    /// </summary>
    private const string TargetTypedComparerConstructionTestData = """
                                                                   using System.Collections.Generic;

                                                                   namespace Reihitsu.Analyzer.Test.Performance.Resources;

                                                                   internal struct NotImplementedStruct;

                                                                   internal class NotImplementedStructComparer : IEqualityComparer<NotImplementedStruct>
                                                                   {
                                                                       public bool Equals(NotImplementedStruct x, NotImplementedStruct y) => true;
                                                                       public int GetHashCode(NotImplementedStruct obj) => 0;
                                                                   }

                                                                   internal class RH1001
                                                                   {
                                                                       private bool _condition;
                                                                       private int _value;

                                                                       private object CreateWithCustomComparer()
                                                                       {
                                                                           Dictionary<NotImplementedStruct, int> values = new(new NotImplementedStructComparer());
                                                                           return values;
                                                                       }

                                                                       private object CreateExplicitWithCustomComparer()
                                                                       {
                                                                           Dictionary<NotImplementedStruct, int> values =
                                                                               new Dictionary<NotImplementedStruct, int>(new NotImplementedStructComparer());
                                                                           return values;
                                                                       }

                                                                       private object CreateWithDefaultComparer()
                                                                       {
                                                                           Dictionary<{|#0:NotImplementedStruct|}, int> values = new();
                                                                           return values;
                                                                       }

                                                                       private object CreateMultipleWithCustomComparers()
                                                                       {
                                                                           Dictionary<NotImplementedStruct, int> first = new(new NotImplementedStructComparer()),
                                                                                                                 second = new(new NotImplementedStructComparer());
                                                                           return first;
                                                                       }

                                                                       private object CreateMultipleWithMixedComparers()
                                                                       {
                                                                           Dictionary<{|#1:NotImplementedStruct|}, int> first = new(new NotImplementedStructComparer()),
                                                                                                                        second = new();
                                                                           return first;
                                                                       }

                                                                       private object CreateParenthesizedWithCustomComparer()
                                                                       {
                                                                           Dictionary<NotImplementedStruct, int> values = (new(new NotImplementedStructComparer()));
                                                                           return values;
                                                                       }

                                                                       private object CreateConditionalWithCustomComparers()
                                                                       {
                                                                           Dictionary<NotImplementedStruct, int> values = _condition
                                                                               ? new(new NotImplementedStructComparer())
                                                                               : new(new NotImplementedStructComparer());
                                                                           return values;
                                                                       }

                                                                       private object CreateSwitchWithCustomComparers()
                                                                       {
                                                                           Dictionary<NotImplementedStruct, int> values = _value switch
                                                                           {
                                                                               0 => new(new NotImplementedStructComparer()),
                                                                               _ => new(new NotImplementedStructComparer())
                                                                           };
                                                                           return values;
                                                                       }

                                                                       private object CreateConditionalWithMixedComparers()
                                                                       {
                                                                           Dictionary<{|#2:NotImplementedStruct|}, int> values = _condition
                                                                               ? new(new NotImplementedStructComparer())
                                                                               : new();
                                                                           return values;
                                                                       }
                                                                   }
                                                                   """;

    /// <summary>
    /// Test data for verifying that aliased collection constructions are analyzed at their construction sites
    /// </summary>
    private const string AliasedComparerConstructionTestData = """
                                                               using System.Collections.Generic;
                                                               using NotImplementedStructDictionary = System.Collections.Generic.Dictionary<Reihitsu.Analyzer.Test.Performance.Resources.NotImplementedStruct, int>;
                                                               using NestedNotImplementedStructDictionaries = System.Collections.Generic.List<System.Collections.Generic.Dictionary<Reihitsu.Analyzer.Test.Performance.Resources.NotImplementedStruct, int>>;

                                                               namespace Reihitsu.Analyzer.Test.Performance.Resources;

                                                               internal struct NotImplementedStruct;

                                                               internal class NotImplementedStructComparer : IEqualityComparer<NotImplementedStruct>
                                                               {
                                                                   public bool Equals(NotImplementedStruct x, NotImplementedStruct y) => true;
                                                                   public int GetHashCode(NotImplementedStruct obj) => 0;
                                                               }

                                                               internal class RH1001
                                                               {
                                                                   private {|#2:NotImplementedStructDictionary|} _field;

                                                                   private object CreateExplicitWithCustomComparer() => new NotImplementedStructDictionary(new NotImplementedStructComparer());
                                                                   private object CreateExplicitWithDefaultComparer() => new {|#0:NotImplementedStructDictionary|}();

                                                                   private object CreateTargetTypedWithCustomComparer()
                                                                   {
                                                                       NotImplementedStructDictionary values = new(new NotImplementedStructComparer());
                                                                       return values;
                                                                   }

                                                                   private object CreateTargetTypedWithDefaultComparer()
                                                                   {
                                                                       {|#1:NotImplementedStructDictionary|} values = new();
                                                                       return values;
                                                                   }

                                                                   private {|#3:NotImplementedStructDictionary|} ReturnWithCustomComparer() =>
                                                                       new NotImplementedStructDictionary(new NotImplementedStructComparer());

                                                                   private void Accept({|#4:NotImplementedStructDictionary|} values)
                                                                   {
                                                                   }

                                                                   private List<{|#5:NotImplementedStructDictionary|}> GetNestedAliases() => [];
                                                                   private {|#6:NestedNotImplementedStructDictionaries|} GetAliasWithNestedCollection() => [];
                                                               }
                                                               """;

    /// <summary>
    /// Test data for verifying that <c>EqualityComparer&lt;T&gt;.Default</c> is not treated as a custom comparer
    /// </summary>
    private const string FrameworkDefaultComparerConstructionTestData = """
                                                                        using System.Collections.Generic;

                                                                        namespace Reihitsu.Analyzer.Test.Performance.Resources;

                                                                        internal struct NotImplementedStruct;

                                                                        internal class RH1001
                                                                        {
                                                                            private object CreateDictionary() => new Dictionary<{|#0:NotImplementedStruct|}, int>(
                                                                                comparer: EqualityComparer<NotImplementedStruct>.Default);

                                                                            private object CreateHashSet() => new HashSet<{|#1:NotImplementedStruct|}>(
                                                                                comparer: ((IEqualityComparer<NotImplementedStruct>)EqualityComparer<NotImplementedStruct>.Default)!);
                                                                        }
                                                                        """;

    /// <summary>
    /// Test data for verifying that composite comparer expressions which necessarily produce
    /// <see langword="null"/> do not exempt collection constructions
    /// </summary>
    private const string CompositeNullComparerConstructionTestData = """
                                                                     using System.Collections.Concurrent;
                                                                     using System.Collections.Generic;

                                                                     namespace Reihitsu.Analyzer.Test.Performance.Resources;

                                                                     internal struct NotImplementedStruct;

                                                                     internal class RH1001
                                                                     {
                                                                         private bool _condition;
                                                                         private int _value;

                                                                         private sealed class ComparerHolder
                                                                         {
                                                                             internal IEqualityComparer<NotImplementedStruct> Comparer { get; set; }
                                                                         }

                                                                         private object CreateWithCoalescingComparer() => new Dictionary<{|#0:NotImplementedStruct|}, int>(
                                                                             comparer: (IEqualityComparer<NotImplementedStruct>)null
                                                                                       ?? default(IEqualityComparer<NotImplementedStruct>));

                                                                         private object CreateWithConditionalComparer() => new HashSet<{|#1:NotImplementedStruct|}>(
                                                                             comparer: _condition
                                                                                           ? null
                                                                                           : default(IEqualityComparer<NotImplementedStruct>));

                                                                         private object CreateWithSwitchComparer() => new ConcurrentDictionary<{|#2:NotImplementedStruct|}, int>(
                                                                             comparer: _value switch
                                                                                       {
                                                                                           _ => default(IEqualityComparer<NotImplementedStruct>)
                                                                                       });

                                                                         private object CreateWithMixedConditionalComparer() => new Dictionary<{|#3:NotImplementedStruct|}, int>(
                                                                             comparer: _condition
                                                                                           ? null
                                                                                           : EqualityComparer<NotImplementedStruct>.Default);

                                                                         private object CreateWithMixedSwitchComparer() => new HashSet<{|#4:NotImplementedStruct|}>(
                                                                             comparer: _value switch
                                                                                       {
                                                                                           0 => null,
                                                                                           _ => EqualityComparer<NotImplementedStruct>.Default
                                                                                       });

                                                                         private object CreateWithNullConditionalAccessComparer() => new ConcurrentDictionary<{|#5:NotImplementedStruct|}, int>(
                                                                             comparer: ((ComparerHolder)null)?.Comparer);
                                                                     }
                                                                     """;

    /// <summary>
    /// Test data for verifying that explicit object creations without parentheses are still analyzed
    /// </summary>
    private const string ObjectInitializerConstructionTestData = """
                                                                 using System.Collections.Generic;

                                                                 namespace Reihitsu.Analyzer.Test.Performance.Resources;

                                                                 internal struct NotImplementedStruct;

                                                                 internal class RH1001
                                                                 {
                                                                     private object CreateDictionary() => new Dictionary<{|#0:NotImplementedStruct|}, int>
                                                                     {
                                                                     };
                                                                 }
                                                                 """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifying that struct types used as keys in dictionaries and sets must implement equality members
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyStructTypesUsedAsKeysMustImplementEqualityMembers()
    {
        await Verify(TestData, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 10));
    }

    /// <summary>
    /// Verifying that a struct implementing <c>IEquatable&lt;T&gt;</c> transitively, through an intermediate
    /// interface, is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EQUAL-001")]
    public async Task VerifyStructImplementingIEquatableTransitivelyIsNotFlagged()
    {
        await Verify(TransitiveEquatableTestData);
    }

    /// <summary>
    /// Verifying that a struct without equality members used only as a dictionary <em>value</em> is not flagged,
    /// because only key positions are hashed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-001")]
    public async Task VerifyStructTypesUsedAsDictionaryValuesAreNotFlagged()
    {
        await Verify(StructValueTestData);
    }

    /// <summary>
    /// Verifying that collection constructions receiving an explicit custom <c>IEqualityComparer&lt;T&gt;</c>
    /// are exempt
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-003")]
    [Requirement("SHARED-EQUAL-002")]
    public async Task VerifyCollectionConstructionsWithExplicitCustomComparerAreNotFlagged()
    {
        await Verify(CustomComparerConstructionTestData);
    }

    /// <summary>
    /// Verifying that a <see langword="null"/> or default comparer argument does not exempt the diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-003")]
    [Requirement("SHARED-EQUAL-002")]
    public async Task VerifyCollectionConstructionsWithNullLikeComparerAreFlagged()
    {
        await Verify(NullLikeComparerConstructionTestData,
                     Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifying that an equality comparer on an outer object creation does not exempt a nested collection type
    /// argument
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-002")]
    public async Task VerifyNestedCollectionTypeArgumentIsStillFlagged()
    {
        await Verify(NestedCollectionTypeArgumentTestData,
                     Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 1));
    }

    /// <summary>
    /// Verifying that an identical collection type referenced inside a constructor argument is not exempt
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-002")]
    [Requirement("RH1001-003")]
    public async Task VerifyRepeatedCollectionTypeInsideConstructorArgumentIsStillFlagged()
    {
        await Verify(RepeatedCollectionTypeArgumentTestData,
                     Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 1));
    }

    /// <summary>
    /// Verifying that wrapped <see langword="null"/> comparer arguments do not exempt collection constructions
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EQUAL-002")]
    public async Task VerifyCollectionConstructionsWithWrappedNullComparerAreFlagged()
    {
        await Verify(WrappedNullComparerConstructionTestData,
                     Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifying that only a nullable value-type default comparer is null-like
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EQUAL-002")]
    public async Task VerifyValueTypeDefaultComparerNullabilityIsRespected()
    {
        await Verify(ValueTypeDefaultComparerConstructionTestData,
                     Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying that target-typed collection constructions use their bound constructor's comparer semantics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-003")]
    public async Task VerifyTargetTypedCollectionConstructionsUseBoundComparer()
    {
        await Verify(TargetTypedComparerConstructionTestData,
                     Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifying that aliased collection constructions are analyzed at their construction sites
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-003")]
    [Requirement("RH1001-004")]
    [Requirement("RH1001-005")]
    public async Task VerifyAliasedCollectionConstructionsUseBoundComparer()
    {
        await Verify(AliasedComparerConstructionTestData,
                     Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 7));
    }

    /// <summary>
    /// Verifying that <c>EqualityComparer&lt;T&gt;.Default</c> does not exempt collection constructions
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EQUAL-002")]
    public async Task VerifyFrameworkDefaultComparerDoesNotExemptCollectionConstructions()
    {
        await Verify(FrameworkDefaultComparerConstructionTestData,
                     Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying that composite comparer expressions which necessarily produce <see langword="null"/> do not
    /// exempt collection constructions
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EQUAL-002")]
    public async Task VerifyCompositeNullComparerDoesNotExemptCollectionConstructions()
    {
        await Verify(CompositeNullComparerConstructionTestData,
                     Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    /// <summary>
    /// Verifying that explicit object creations without parentheses are still analyzed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-002")]
    public async Task VerifyObjectInitializerConstructionWithoutParenthesesIsFlagged()
    {
        await Verify(ObjectInitializerConstructionTestData,
                     Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 1));
    }

    /// <summary>
    /// Verifying which types lack equality members: a struct without equality members, a struct overriding only
    /// <see cref="object.Equals(object)"/>, and a constructed generic struct without them are reported, while structs
    /// with both overrides or with <see cref="System.IEquatable{T}"/> and <see cref="object.GetHashCode"/>, record
    /// structs, enums, type parameters, primitives, and classes are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EQUAL-001")]
    [Requirement("RH1001-001")]
    [Requirement("RH1001-005")]
    public async Task VerifyOnlyStructsWithoutTheirOwnEqualityMembersAreReported()
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;

                              struct Plain
                              {
                              }

                              struct EqualsAndHash
                              {
                                  public override bool Equals(object obj) => true;

                                  public override int GetHashCode() => 0;
                              }

                              struct EqualsOnly
                              {
                                  public override bool Equals(object obj) => true;
                              }

                              interface IEquatableThroughInterface : IEquatable<Equatable>
                              {
                              }

                              struct Equatable : IEquatableThroughInterface
                              {
                                  public bool Equals(Equatable other) => true;

                                  public override int GetHashCode() => 0;
                              }

                              struct DirectlyEquatable : IEquatable<DirectlyEquatable>
                              {
                                  public bool Equals(DirectlyEquatable other) => true;

                                  public override int GetHashCode() => 0;
                              }

                              record struct Point(int X);

                              enum Color
                              {
                              }

                              class C<T>
                                  where T : struct
                              {
                                  HashSet<{|#0:Plain|}> a;
                                  HashSet<EqualsAndHash> b;
                                  HashSet<{|#1:EqualsOnly|}> c;
                                  HashSet<Equatable> d;
                                  HashSet<Point> e;
                                  HashSet<Color> f;
                                  HashSet<T> g;
                                  HashSet<int> h;
                                  HashSet<string> i;
                                  HashSet<{|#2:KeyValuePair<int, int>|}> j;
                                  HashSet<DirectlyEquatable> k;
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifying that every listed hash-based collection type is reported on its key or element type argument, and
    /// that the value type of a dictionary and collections that do not hash are not checked
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-001")]
    [Requirement("RH1001-005")]
    public async Task VerifyEveryHashBasedCollectionTypeIsReportedOnItsKey()
    {
        const string source = """
                              using System.Collections.Concurrent;
                              using System.Collections.Frozen;
                              using System.Collections.Generic;
                              using System.Collections.Immutable;

                              struct S
                              {
                              }

                              class C
                              {
                                  Dictionary<{|#0:S|}, int> a;
                                  HashSet<{|#1:S|}> b;
                                  ConcurrentDictionary<{|#2:S|}, int> c;
                                  ImmutableDictionary<{|#3:S|}, int> d;
                                  ImmutableHashSet<{|#4:S|}> e;
                                  FrozenDictionary<{|#5:S|}, int> f;
                                  FrozenSet<{|#6:S|}> g;
                                  Dictionary<int, S> h;
                                  SortedDictionary<S, int> i;
                                  List<S> j;
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 7));
    }

    /// <summary>
    /// Verifying that every place naming the collection type is reported, together with explicit creations, and a
    /// target-typed creation or a collection expression passed as an argument, assigned, or returned from an expression
    /// body, on its <see langword="new"/> keyword or its opening bracket, while one that initializes a declaration or is
    /// the operand of a cast is covered by the named type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-002")]
    [Requirement("RH1001-005")]
    public async Task VerifyEveryUseOfTheCollectionTypeIsReported()
    {
        const string source = """
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class C
                              {
                                  Dictionary<{|#0:S|}, int> _field;

                                  Dictionary<{|#1:S|}, int> M(Dictionary<{|#2:S|}, int> values, List<HashSet<{|#3:S|}>> sets, S item)
                                  {
                                      var created = new Dictionary<{|#4:S|}, int>();
                                      Dictionary<{|#5:S|}, int> declared = new();
                                      Dictionary<{|#6:S|}, int> both = new Dictionary<{|#7:S|}, int>();
                                      object cast = (Dictionary<{|#8:S|}, int>)(values == null ? new() : new());
                                      declared = {|#9:new|}();
                                      var type = typeof(HashSet<{|#10:S|}>);
                                      Take({|#11:new|}());
                                      HashSet<{|#12:S|}> set = [item];
                                      object castSet = (HashSet<{|#13:S|}>)[item];
                                      set = {|#14:[|}item];
                                      Take({|#15:[|}item]);

                                      return created;
                                  }

                                  void Take(HashSet<{|#16:S|}> set)
                                  {
                                  }

                                  HashSet<{|#17:S|}> Create() => {|#18:new|}();

                                  HashSet<{|#19:S|}> CreateFrom(S item) => {|#20:[|}item];
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 21));
    }

    /// <summary>
    /// Verifying that a target-typed creation initializing a field or a property, or wrapped as the operand of a cast in
    /// parentheses, behind <c>!</c>, or in a <see langword="switch"/> arm, is covered by the declared or cast type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-002")]
    [Requirement("RH1001-005")]
    public async Task VerifyTargetTypedCreationInFieldPropertyAndWrappedCastIsCoveredByNamedType()
    {
        const string source = """
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class C
                              {
                                  Dictionary<{|#0:S|}, int> _field = new();

                                  HashSet<{|#1:S|}> Property { get; } = new();

                                  object M(int mode)
                                  {
                                      object a = (HashSet<{|#2:S|}>)(new())!;
                                      object b = (HashSet<{|#3:S|}>)(mode switch { 0 => new(), _ => new() });

                                      return a ?? b;
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifying that creations with a custom comparer are not reported, nor declarations and casts every creation of
    /// whose initial value passes one, through conditional branches, <see langword="switch"/> arms, parentheses,
    /// <c>!</c>, and casts, and that a declaration with one creation lacking a custom comparer is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-003")]
    [Requirement("SHARED-EQUAL-002")]
    public async Task VerifyCreationsAndDeclarationsWithCustomComparerAreNotReported()
    {
        const string source = """
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class C
                              {
                                  IEqualityComparer<S> _comparer;
                                  bool _flag;
                                  int _mode;

                                  void M()
                                  {
                                      var a = new Dictionary<S, int>(_comparer);
                                      Dictionary<S, int> b = new(_comparer);
                                      Dictionary<S, int> c = _flag ? new(_comparer) : new Dictionary<S, int>(_comparer);
                                      Dictionary<S, int> d = _mode switch
                                      {
                                          0 => new(_comparer),
                                          _ => new(_comparer),
                                      };
                                      Dictionary<{|#0:S|}, int> e = _flag ? new(_comparer) : new();
                                      Dictionary<S, int> f = true ? new(_comparer) : new();
                                      Dictionary<S, int> l = new(_comparer), m = new(_comparer);
                                      Dictionary<{|#1:S|}, int> n = new(_comparer), o = new();
                                      Dictionary<S, int> h = (new(_comparer))!;
                                      object i = (Dictionary<S, int>)new Dictionary<S, int>(_comparer);
                                      object j = (Dictionary<{|#2:S|}, int>)new Dictionary<{|#3:S|}, int>();
                                      var k = new Dictionary<{|#4:S|}, int>(EqualityComparer<S>.Default);
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    /// <summary>
    /// Verifying that a property initialized with a creation that passes a custom comparer is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-003")]
    public async Task VerifyPropertyInitializedWithCustomComparerIsNotReported()
    {
        const string source = """
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class C
                              {
                                  static IEqualityComparer<S> Comparer;

                                  HashSet<S> First { get; } = new(Comparer);

                                  HashSet<S> Second { get; } = new HashSet<S>(Comparer);

                                  HashSet<{|#0:S|}> Third { get; } = new();
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that alias directives are not reported and each use of an alias whose target is, contains as a type
    /// argument, or has as array element such a collection type is reported on the alias name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-004")]
    [Requirement("RH1001-005")]
    public async Task VerifyUsesOfAliasesAreReportedOnTheAliasName()
    {
        const string source = """
                              using Map = System.Collections.Generic.Dictionary<S, int>;
                              using Maps = System.Collections.Generic.List<System.Collections.Generic.Dictionary<S, int>>;
                              using Table = System.Collections.Generic.Dictionary<S, int>[];
                              using Names = System.Collections.Generic.Dictionary<string, S>;

                              struct S
                              {
                              }

                              class C
                              {
                                  {|#0:Map|} _map;

                                  {|#1:Maps|} _maps;

                                  {|#2:Table|} _table;

                                  Names _names;

                                  object Create() => new {|#3:Map|}();
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Characterizes a struct that implements <see cref="System.IEquatable{T}"/> of itself without overriding <see
    /// cref="object.GetHashCode"/>: it counts as having equality members and is not reported. This test pins today's
    /// behavior without stating it as intended
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyStructImplementingIEquatableWithoutGetHashCodeIsNotReported()
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;

                              struct S : IEquatable<S>
                              {
                                  public int Value;

                                  public bool Equals(S other) => Value == other.Value;
                              }

                              class C
                              {
                                  HashSet<S> _set = new HashSet<S>();
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying that a nullable value type or a tuple key that holds a struct without equality members is reported, at
    /// every level of nesting and also in the eighth element of a tuple, while the same shapes over types with equality
    /// members and a tuple used only as the value of a dictionary are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EQUAL-003")]
    [Requirement("RH1001-001")]
    public async Task VerifyNullableAndTupleKeysAreJudgedByTheTypesInside()
    {
        const string source = """
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              struct EqualsAndHash
                              {
                                  public override bool Equals(object obj) => true;

                                  public override int GetHashCode() => 0;
                              }

                              class C
                              {
                                  HashSet<{|#0:S?|}> a;
                                  HashSet<{|#1:(int, S)|}> b;
                                  HashSet<{|#2:(int, S)?|}> c;
                                  HashSet<{|#3:(int, (string, S))|}> d;
                                  HashSet<{|#4:(S?, int)|}> e;
                                  Dictionary<{|#5:(int, S)|}, int> f;
                                  HashSet<int?> g;
                                  HashSet<(int, string)> h;
                                  HashSet<EqualsAndHash?> i;
                                  HashSet<(int, EqualsAndHash)> j;
                                  Dictionary<int, (int, S)> k;
                                  HashSet<{|#6:(int, int, int, int, int, int, int, S)|}> l;
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 7));
    }

    /// <summary>
    /// Verifying that the spelled-out forms <c>System.Nullable&lt;S&gt;</c> and <c>System.ValueTuple&lt;S&gt;</c>, a named
    /// tuple, and a nullable tuple inside a tuple are reported, while a tuple of a record struct, an enum, and a type
    /// parameter is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EQUAL-003")]
    [Requirement("RH1001-001")]
    public async Task VerifySpelledOutNullableAndTupleKeysAreJudgedByTheTypesInside()
    {
        const string source = """
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              record struct Point(int X);

                              enum Color
                              {
                              }

                              class C<T>
                                  where T : struct
                              {
                                  HashSet<{|#0:System.Nullable<S>|}> a;
                                  HashSet<{|#1:System.ValueTuple<S>|}> b;
                                  Dictionary<{|#2:(int Id, S Item)|}, int> c;
                                  HashSet<{|#3:((S, int)?, int)|}> d;
                                  HashSet<(Point, Color, T)> e;
                                  HashSet<(Point, int)?> f;
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifying which initial values exempt the declared or cast type, as the specification example states: creations and
    /// collection expressions that pass a custom comparer, inside parentheses, behind <c>!</c>, converted by a cast that is
    /// not user-defined, in both conditional branches, in every <see langword="switch"/> arm, or next to a
    /// <see langword="throw"/> branch or arm, while a creation without a custom comparer, a cast with a user-defined
    /// conversion, a <c>??</c> expression, a variable, <see langword="default"/>, and a collection expression without a
    /// custom comparer leave the type reported, and a collection expression argument without one is reported on its
    /// opening bracket
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-003")]
    public async Task VerifyOnlyInitialValuesOfRecognizedCreationFormsExemptTheDeclaredType()
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class Wrapper
                              {
                                  public static implicit operator Wrapper(Dictionary<{|#0:S|}, int> map) => new Wrapper();

                                  public static explicit operator Dictionary<{|#1:S|}, int>(Wrapper wrapper) => null;
                              }

                              class C
                              {
                                  IEqualityComparer<S> _comparer;
                                  bool _flag;
                                  int _mode;
                                  Dictionary<{|#2:S|}, int> _other;
                                  S _item;

                                  void M()
                                  {
                                      var a = new Dictionary<S, int>(_comparer);
                                      Dictionary<S, int> b = new(_comparer);
                                      Dictionary<S, int> c = _flag ? new(_comparer) : new Dictionary<S, int>(_comparer);
                                      Dictionary<S, int> d = _mode switch
                                      {
                                          0 => new(_comparer),
                                          _ => new(_comparer),
                                      };
                                      Dictionary<{|#3:S|}, int> e = _flag ? new(_comparer) : new();
                                      Dictionary<S, int> f = true ? new(_comparer) : new();
                                      Dictionary<S, int> l = new(_comparer), m = new(_comparer);
                                      Dictionary<{|#4:S|}, int> n = new(_comparer), o = new();
                                      Dictionary<S, int> h = (new(_comparer))!;
                                      object i = (Dictionary<S, int>)new Dictionary<S, int>(_comparer);
                                      object j = (Dictionary<{|#5:S|}, int>)new Dictionary<{|#6:S|}, int>();
                                      var k = new Dictionary<{|#7:S|}, int>(EqualityComparer<S>.Default);
                                      Dictionary<S, int> p = (Dictionary<S, int>)new(_comparer);
                                      Dictionary<{|#8:S|}, int> q = (Dictionary<{|#9:S|}, int>)(Wrapper)new Dictionary<S, int>(_comparer);
                                      Dictionary<{|#10:S|}, int> r = _other ?? new(_comparer);
                                      Dictionary<{|#11:S|}, int> t = _other;
                                      Dictionary<{|#12:S|}, int> u = _flag ? new() : throw new InvalidOperationException();
                                      Dictionary<{|#13:S|}, int> w = default;
                                      HashSet<{|#14:S|}> v = [];
                                      Dictionary<S, int> x = _flag ? new(_comparer) : throw new InvalidOperationException();
                                      Dictionary<S, int> y = _mode switch
                                      {
                                          0 => new(_comparer),
                                          _ => throw new InvalidOperationException(),
                                      };
                                      Dictionary<{|#15:S|}, int> z = new(comparer: _flag ? null : throw new InvalidOperationException());
                                      HashSet<S> g = [with(_comparer), _item];
                                      HashSet<{|#16:S|}> s = [with(EqualityComparer<S>.Default), _item];
                                      Take([with(_comparer), _item]);
                                      Take({|#17:[|}with(capacity: 1), _item]);
                                  }

                                  void Take(HashSet<{|#18:S|}> set)
                                  {
                                  }
                              }
                              """;

        await Verify(source,
                     test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.Preview)),
                     Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 19));
    }

    /// <summary>
    /// Verifying that a creation whose comparer argument can only produce <see langword="null"/> or throw does not pass a
    /// custom comparer, target-typed or explicit, while one whose other branch is a comparer variable does
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-003")]
    [Requirement("SHARED-EQUAL-002")]
    [Requirement("SHARED-DIAG-005")]
    public async Task VerifyCreationWithComparerArgumentThatCanOnlyProduceNullOrThrowIsReported()
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class C
                              {
                                  void M(bool flag, IEqualityComparer<S> comparer)
                                  {
                                      Dictionary<{|#0:S|}, int> map = new(comparer: flag ? null : throw new InvalidOperationException());
                                      Dictionary<{|#1:S|}, int> other = new(comparer: flag ? null : EqualityComparer<S>.Default);
                                      var created = new Dictionary<{|#2:S|}, int>(comparer: flag ? null : throw new InvalidOperationException());
                                      Dictionary<S, int> custom = new(comparer: flag ? comparer : throw new InvalidOperationException());
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifying that a <see langword="throw"/> branch or arm of an initial value produces no collection: declarations
    /// whose other branches or arms all create with a custom comparer are not reported, while one whose other branch
    /// creates without one is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-003")]
    [Requirement("SHARED-DIAG-005")]
    public async Task VerifyDeclarationPickingBetweenCustomComparerCreationAndThrowIsNotReported()
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class C
                              {
                                  IEqualityComparer<S> _comparer;
                                  bool _flag;
                                  int _mode;

                                  void M()
                                  {
                                      Dictionary<S, int> a = _mode switch { 0 => new(_comparer), _ => throw new InvalidOperationException() };
                                      Dictionary<S, int> b = _flag ? new(_comparer) : throw new InvalidOperationException();
                                      Dictionary<S, int> c = _flag ? new(_comparer) : new(_comparer);
                                      Dictionary<{|#0:S|}, int> u = _flag ? new() : throw new InvalidOperationException();
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a <see langword="throw"/> branch or arm is looked past at every level of the initial value and in
    /// every place it is judged: inside parentheses, in a nested conditional, in the middle arm of three, next to a
    /// parenthesized creation or one behind <c>!</c>, as the operand of a cast, and as a property initializer; the same
    /// shapes with a creation without a custom comparer stay reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-003")]
    [Requirement("SHARED-DIAG-005")]
    public async Task VerifyThrowBranchOrArmAtEveryLevelOfTheInitialValueLeavesTheOtherBranchesToDecide()
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class C
                              {
                                  static IEqualityComparer<S> Comparer;
                                  static bool Flag;

                                  IEqualityComparer<S> _comparer;
                                  bool _flag;
                                  bool _other;
                                  int _mode;

                                  Dictionary<S, int> First { get; } = Flag ? new(Comparer) : throw new InvalidOperationException();

                                  Dictionary<{|#0:S|}, int> Second { get; } = Flag ? new() : throw new InvalidOperationException();

                                  void M()
                                  {
                                      Dictionary<S, int> a = (_flag ? new(_comparer) : throw new InvalidOperationException());
                                      Dictionary<S, int> b = _flag ? (new(_comparer)) : throw new InvalidOperationException();
                                      Dictionary<S, int> c = _mode switch { 0 => new(_comparer), 1 => (new(_comparer))!, _ => throw new InvalidOperationException() };
                                      Dictionary<S, int> d = _flag ? (_other ? new(_comparer) : throw new InvalidOperationException()) : new(_comparer);
                                      Dictionary<S, int> e = _mode switch { 0 => new(_comparer), 1 => throw new InvalidOperationException(), _ => new(_comparer) };
                                      object f = (Dictionary<S, int>)(_flag ? new(_comparer) : throw new InvalidOperationException());
                                      Dictionary<{|#1:S|}, int> g = _flag ? (_other ? new() : throw new InvalidOperationException()) : new(_comparer);
                                      Dictionary<{|#2:S|}, int> h = _mode switch { 0 => new(_comparer), 1 => throw new InvalidOperationException(), _ => new() };
                                      object i = (Dictionary<{|#3:S|}, int>)(_flag ? new() : throw new InvalidOperationException());
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifying that a collection expression whose <c>with(…)</c> element passes a custom comparer is exempt like a
    /// creation that passes one, also as the initial value of a declaration, while one that passes
    /// <c>EqualityComparer&lt;T&gt;.Default</c> leaves the declared type reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-003")]
    public async Task VerifyCollectionExpressionPassingCustomComparerThroughWithIsNotReported()
    {
        const string source = """
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class C
                              {
                                  IEqualityComparer<S> _comparer;
                                  S _item;

                                  void Take(HashSet<{|#0:S|}> set)
                                  {
                                  }

                                  void M()
                                  {
                                      HashSet<S> set = [with(_comparer), _item];
                                      HashSet<{|#1:S|}> other = [with(EqualityComparer<S>.Default), _item];
                                      Take([with(_comparer), _item]);
                                      HashSet<S> created = new(_comparer) { _item };
                                  }
                              }
                              """;

        await Verify(source,
                     test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.Preview)),
                     Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying that the arguments of a <c>with(…)</c> element are judged as the arguments of a creation: a named custom
    /// comparer, a capacity with a custom comparer, and a conditional with a custom branch are exempt, while a cast of
    /// <see langword="null"/>, a capacity only, a
    /// conditional that can only produce <see langword="null"/> or throw, and a parenthesized <see langword="as"/>
    /// conversion of <see langword="null"/> are reported on the opening bracket
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-003")]
    [Requirement("RH1001-005")]
    [Requirement("SHARED-EQUAL-002")]
    public async Task VerifyWithElementArgumentsAreJudgedAsCreationArguments()
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class C
                              {
                                  IEqualityComparer<S> _comparer;
                                  bool _flag;
                                  S _item;

                                  void Take(HashSet<{|#0:S|}> set)
                                  {
                                  }

                                  void M()
                                  {
                                      Take([with(comparer: _comparer), _item]);
                                      Take([with(_flag ? _comparer : null), _item]);
                                      Take([with(0, _comparer), _item]);
                                      Take({|#1:[|}with((IEqualityComparer<S>)null), _item]);
                                      Take({|#2:[|}with(capacity: 1), _item]);
                                      Take({|#3:[|}with(comparer: _flag ? null : throw new InvalidOperationException()), _item]);
                                      Take({|#4:[|}with((null as IEqualityComparer<S>)), _item]);
                                  }
                              }
                              """;

        await Verify(source,
                     test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.Preview)),
                     Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    /// <summary>
    /// Verifying that a declaration initialized with collection expressions is exempt only when every collection
    /// expression it can hold passes a custom comparer: both branches of a conditional, every arm of a
    /// <see langword="switch"/>, and a cast operand with one are not reported, while a branch, an arm, or a cast operand
    /// without one leaves the declared or cast type reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-003")]
    public async Task VerifyInitialValueOfCollectionExpressionsIsExemptOnlyWhenEveryOnePassesCustomComparer()
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class C
                              {
                                  IEqualityComparer<S> _comparer;
                                  bool _flag;
                                  int _mode;
                                  S _item;

                                  void M()
                                  {
                                      HashSet<S> a = _flag ? [with(_comparer)] : [with(_comparer), _item];
                                      HashSet<S> b = _mode switch { 0 => [with(_comparer)], _ => new(_comparer) };
                                      HashSet<S> c = _flag ? [with(_comparer)] : throw new InvalidOperationException();
                                      object d = (HashSet<S>)[with(_comparer), _item];
                                      HashSet<S> e = ([with(_comparer), _item])!;
                                      HashSet<{|#0:S|}> f = _flag ? [with(_comparer)] : [];
                                      HashSet<{|#1:S|}> g = _mode switch { 0 => [with(_comparer)], _ => [_item] };
                                      object h = (HashSet<{|#2:S|}>)[_item];
                                  }
                              }
                              """;

        await Verify(source,
                     test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.Preview)),
                     Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifying that a collection expression that creates the collection as an argument is reported on its opening
    /// bracket, like the target-typed <c>new()</c> next to it, also when it holds a spread or no element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-002")]
    [Requirement("RH1001-005")]
    public async Task VerifyCollectionExpressionArgumentIsReportedWhereTargetTypedCreationIs()
    {
        const string source = """
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class C
                              {
                                  S _item;

                                  void Take(HashSet<{|#0:S|}> set)
                                  {
                                  }

                                  void M(IEnumerable<S> items)
                                  {
                                      Take({|#1:[|}_item]);
                                      Take({|#2:new|}());
                                      Take({|#3:[|}.. items]);
                                      Take({|#4:[|}]);
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    /// <summary>
    /// Verifying that a collection expression is reported on its opening bracket in every place that is not the initial
    /// value of a declaration of the collection type or the operand of a cast to it — a <see langword="return"/>, a
    /// <see langword="yield return"/>, a lambda body, an element of another collection expression, a tuple element, an
    /// object-initializer member, the right operand of <c>??</c>, and each branch of a conditional argument — while a
    /// field, a property, and a conditional initial value are covered by the declared type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-002")]
    [Requirement("RH1001-005")]
    public async Task VerifyCollectionExpressionIsReportedInEveryParentThatDoesNotNameTheType()
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class Holder
                              {
                                  public HashSet<{|#0:S|}> Set { get; set; }
                              }

                              class C
                              {
                                  static S Item;

                                  HashSet<{|#1:S|}> _field = [Item];

                                  HashSet<{|#2:S|}> Property { get; } = [Item];

                                  HashSet<{|#3:S|}> _other;

                                  void Take(HashSet<{|#4:S|}> set)
                                  {
                                  }

                                  HashSet<{|#5:S|}> Return()
                                  {
                                      return {|#6:[|}Item];
                                  }

                                  IEnumerable<HashSet<{|#7:S|}>> Yield()
                                  {
                                      yield return {|#8:[|}Item];
                                  }

                                  void M(bool flag)
                                  {
                                      Func<HashSet<{|#9:S|}>> lambda = () => {|#10:[|}Item];
                                      List<HashSet<{|#11:S|}>> nested = [{|#12:[|}Item]];
                                      (HashSet<{|#13:S|}>, int) tuple = ({|#14:[|}Item], 1);
                                      var holder = new Holder { Set = {|#15:[|}Item] };
                                      HashSet<{|#16:S|}> coalesced = _other ?? {|#17:[|}Item];
                                      HashSet<{|#18:S|}> conditional = flag ? [Item] : [];
                                      Take(flag ? {|#19:[|}Item] : {|#20:[|}]);
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 21));
    }

    /// <summary>
    /// Verifying that a collection expression that spans several lines is reported on its opening bracket only
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-005")]
    public async Task VerifyMultiLineCollectionExpressionIsReportedOnTheOpeningBracketOnly()
    {
        const string source = """
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class C
                              {
                                  void Take(HashSet<{|#0:S|}> set)
                                  {
                                  }

                                  void M(S first, S second)
                                  {
                                      Take(
                                          {|#1:[|}
                                              first,
                                              second,
                                          ]);
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying that a collection expression of each checked collection type, created through a constructor or through a
    /// collection builder, is reported on its opening bracket without a custom comparer and is not reported with one
    /// passed through <c>with(…)</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-002")]
    [Requirement("RH1001-003")]
    [Requirement("RH1001-005")]
    public async Task VerifyCollectionExpressionOfEveryCollectionTypeIsJudgedByItsWithElement()
    {
        const string source = """
                              using System.Collections.Concurrent;
                              using System.Collections.Frozen;
                              using System.Collections.Generic;
                              using System.Collections.Immutable;

                              struct S
                              {
                              }

                              class C
                              {
                                  IEqualityComparer<S> _comparer;
                                  S _item;

                                  void TakeHashSet(HashSet<{|#0:S|}> value)
                                  {
                                  }

                                  void TakeDictionary(Dictionary<{|#1:S|}, int> value)
                                  {
                                  }

                                  void TakeConcurrentDictionary(ConcurrentDictionary<{|#2:S|}, int> value)
                                  {
                                  }

                                  void TakeImmutableHashSet(ImmutableHashSet<{|#3:S|}> value)
                                  {
                                  }

                                  void TakeImmutableDictionary(ImmutableDictionary<{|#4:S|}, int> value)
                                  {
                                  }

                                  void TakeFrozenSet(FrozenSet<{|#5:S|}> value)
                                  {
                                  }

                                  void TakeFrozenDictionary(FrozenDictionary<{|#6:S|}, int> value)
                                  {
                                  }

                                  void M()
                                  {
                                      TakeHashSet({|#7:[|}_item]);
                                      TakeDictionary({|#8:[|}]);
                                      TakeConcurrentDictionary({|#9:[|}]);
                                      TakeImmutableHashSet({|#10:[|}_item]);
                                      TakeImmutableDictionary({|#11:[|}]);
                                      TakeFrozenSet({|#12:[|}_item]);
                                      TakeFrozenDictionary({|#13:[|}]);
                                      TakeHashSet([with(_comparer), _item]);
                                      TakeDictionary([with(_comparer)]);
                                      TakeConcurrentDictionary([with(_comparer)]);
                                      TakeImmutableHashSet([with(_comparer), _item]);
                                      TakeImmutableDictionary([with(_comparer)]);
                                      TakeFrozenSet([with(_comparer), _item]);
                                      TakeFrozenDictionary([with(_comparer)]);
                                      TakeImmutableHashSet({|#14:[|}with(EqualityComparer<S>.Default), _item]);
                                      TakeFrozenSet({|#15:[|}with(null), _item]);
                                      ImmutableHashSet<S> declared = [with(_comparer), _item];
                                  }
                              }
                              """;

        await Verify(source,
                     test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.Preview)),
                     Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 16));
    }

    /// <summary>
    /// Verifying that a collection expression is judged through an alias: an alias-typed declaration initialized with a
    /// collection expression that passes a custom comparer is not reported, one without it is reported on the alias name,
    /// a collection expression passed to an alias-typed parameter is reported on its opening bracket, and an alias of a
    /// dictionary with a tuple key that holds such a struct is reported on the alias name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-004")]
    [Requirement("RH1001-003")]
    [Requirement("SHARED-EQUAL-003")]
    public async Task VerifyCollectionExpressionsAndTupleKeysAreJudgedThroughAliases()
    {
        const string source = """
                              using Set = System.Collections.Generic.HashSet<S>;
                              using Map = System.Collections.Generic.Dictionary<(int, S), int>;

                              struct S
                              {
                              }

                              class C
                              {
                                  System.Collections.Generic.IEqualityComparer<S> _comparer;
                                  S _item;

                                  {|#0:Map|} _map;

                                  void Take({|#1:Set|} set)
                                  {
                                  }

                                  void M()
                                  {
                                      Set exempt = [with(_comparer), _item];
                                      {|#2:Set|} reported = [_item];
                                      Take({|#3:[|}_item]);
                                      Take([with(_comparer), _item]);
                                  }
                              }
                              """;

        await Verify(source,
                     test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.Preview)),
                     Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifying that a creation whose comparer argument can only produce <see langword="null"/> and is wrapped as a whole
    /// in parentheses, or behind <c>!</c> around parentheses, does not pass a custom comparer: the declared type, the
    /// explicit creation, and the target-typed creation passed as an argument are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-003")]
    [Requirement("SHARED-EQUAL-002")]
    [Requirement("SHARED-DIAG-005")]
    public async Task VerifyCreationWithWrappedNonCustomComparerArgumentIsReported()
    {
        const string source = """
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class C
                              {
                                  void Take(Dictionary<{|#0:S|}, int> map)
                                  {
                                  }

                                  void M(bool flag, int mode)
                                  {
                                      Dictionary<{|#1:S|}, int> a = new(null as IEqualityComparer<S>);
                                      Dictionary<{|#2:S|}, int> b = new((null as IEqualityComparer<S>));
                                      Dictionary<{|#3:S|}, int> c = new((flag ? null : EqualityComparer<S>.Default)!);
                                      var d = new Dictionary<{|#4:S|}, int>((mode switch { 0 => null, _ => EqualityComparer<S>.Default }));
                                      Take({|#5:new|}((null as IEqualityComparer<S>)!));
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    /// <summary>
    /// Verifying that a creation passing a constant with the value <see langword="null"/> as comparer, through a
    /// <see langword="const"/> field or a <see langword="const"/> local, is not exempt, while a creation passing a local
    /// that is not a <see langword="const"/> and is initialized with <see langword="null"/> is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-003")]
    [Requirement("SHARED-EQUAL-002")]
    public async Task VerifyCreationWithConstantNullComparerIsNotExempt()
    {
        const string source = """
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class C
                              {
                                  const IEqualityComparer<S> NoComparer = null;

                                  void M()
                                  {
                                      const IEqualityComparer<S> none = null;
                                      IEqualityComparer<S> notConst = null;

                                      var a = new Dictionary<{|#0:S|}, int>(NoComparer);
                                      Dictionary<{|#1:S|}, int> b = new(none);
                                      Dictionary<S, int> c = new(notConst);
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying that a creation whose comparer argument is <see langword="default"/> of a type parameter passes a custom
    /// comparer unless the compiler knows the type parameter to be a reference type: <c>default(TC)</c>,
    /// <c>default(TN)</c>, <c>default(TV)</c>, and <c>default(TU)</c> of a type parameter constrained only with a
    /// <see langword="class"/>-constrained type parameter are not reported, while <c>default(TR)</c>,
    /// <c>default(TK)</c>, and <c>default(TW)</c> of a type parameter constrained with a class-type-constrained one are
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-003")]
    [Requirement("SHARED-EQUAL-005")]
    public async Task VerifyCreationWithDefaultOfTypeParameterIsReportedOnlyWhenKnownToBeReferenceType()
    {
        const string source = """
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class SComparer : IEqualityComparer<S>
                              {
                                  public bool Equals(S x, S y) => true;

                                  public int GetHashCode(S obj) => 0;
                              }

                              class C
                              {
                                  void N<TC, TN, TV, TR, TK, TU, TW>()
                                      where TC : IEqualityComparer<S>
                                      where TN : notnull, IEqualityComparer<S>
                                      where TV : struct, IEqualityComparer<S>
                                      where TR : class, IEqualityComparer<S>
                                      where TK : SComparer
                                      where TU : TR
                                      where TW : TK
                                  {
                                      Dictionary<S, int> map = new(default(TC));
                                      Dictionary<S, int> notNull = new(default(TN));
                                      Dictionary<S, int> other = new(default(TV));
                                      Dictionary<{|#0:S|}, int> reference = new(default(TR));
                                      var classType = new Dictionary<{|#1:S|}, int>(default(TK));
                                      Dictionary<S, int> chain = new(default(TU));
                                      var classChain = new Dictionary<{|#2:S|}, int>(default(TW));
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifying that a variable as initial value inside parentheses or behind the null-forgiving operator <c>!</c>
    /// leaves the declared type reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-003")]
    public async Task VerifyWrappedVariableInitialValueLeavesDeclaredTypeReported()
    {
        const string source = """
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class C
                              {
                                  Dictionary<{|#0:S|}, int> _other;

                                  void M()
                                  {
                                      Dictionary<{|#1:S|}, int> a = (_other);
                                      Dictionary<{|#2:S|}, int> b = _other!;
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifying that a conditional expression with a constant condition leaves the declared type reported when its
    /// chosen branch passes no comparer, whichever branch that is, and exempts it when its chosen branch passes a custom
    /// comparer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-003")]
    public async Task VerifyConstantConditionChoosingCreationWithoutComparerLeavesDeclaredTypeReported()
    {
        const string source = """
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class C
                              {
                                  IEqualityComparer<S> _comparer;

                                  void M()
                                  {
                                      Dictionary<{|#0:S|}, int> a = true ? new() : new(_comparer);
                                      Dictionary<{|#1:S|}, int> b = false ? new(_comparer) : new();
                                      Dictionary<S, int> c = false ? new() : new(_comparer);
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying that a <see langword="switch"/> expression leaves the declared type reported when one of its arms
    /// passes no comparer or is a variable while another arm passes a custom comparer, and exempts it when every arm
    /// passes a custom comparer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-003")]
    public async Task VerifySwitchWithArmWithoutCustomComparerLeavesDeclaredTypeReported()
    {
        const string source = """
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class C
                              {
                                  IEqualityComparer<S> _comparer;
                                  int _mode;
                                  Dictionary<{|#0:S|}, int> _other;

                                  void M()
                                  {
                                      Dictionary<{|#1:S|}, int> a = _mode switch { 0 => new(_comparer), _ => new() };
                                      Dictionary<{|#2:S|}, int> b = _mode switch { 0 => _other, _ => new(_comparer) };
                                      Dictionary<S, int> c = _mode switch { 0 => new(_comparer), _ => new(_comparer) };
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifying that a collection expression that creates a collection the rule does not check, or a checked collection
    /// whose key has equality members, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1001-001")]
    [Requirement("RH1001-002")]
    public async Task VerifyCollectionExpressionOfUncheckedCollectionOrKeyIsNotReported()
    {
        const string source = """
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              struct EqualsAndHash
                              {
                                  public override bool Equals(object obj) => true;

                                  public override int GetHashCode() => 0;
                              }

                              class C
                              {
                                  void TakeList(List<S> list)
                                  {
                                  }

                                  void TakeNumbers(HashSet<int> set)
                                  {
                                  }

                                  void TakeOthers(HashSet<EqualsAndHash> set)
                                  {
                                  }

                                  void TakeValues(Dictionary<int, S> map)
                                  {
                                  }

                                  void M(S item, EqualsAndHash other)
                                  {
                                      TakeList([item]);
                                      TakeNumbers([1, 2]);
                                      TakeOthers([other]);
                                      TakeValues([]);
                                      S[] array = [item];
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying that a declaration whose initial value has a branch or arm that is a conditional or
    /// <see langword="switch"/> expression none of whose paths produces a value stays reported, also behind the
    /// null-forgiving operator and two levels deep
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyDeclarationWithBranchThatNeverProducesAValueIsReported()
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class SComparer : IEqualityComparer<S>
                              {
                                  public bool Equals(S x, S y) => true;

                                  public int GetHashCode(S obj) => 0;
                              }

                              class C
                              {
                                  void M(bool flag, bool other, int value)
                                  {
                                      HashSet<{|#0:S|}> a = flag ? (value switch { _ => throw new InvalidOperationException() }) : new HashSet<S>(new SComparer());
                                      HashSet<{|#1:S|}> b = value switch { 1 => new HashSet<S>(new SComparer()), _ => flag ? throw new InvalidOperationException() : throw new ArgumentException() };
                                      HashSet<{|#2:S|}> c = flag ? (value switch { _ => throw new InvalidOperationException() })! : new HashSet<S>(new SComparer());
                                      HashSet<{|#3:S|}> d = flag ? (other ? (value switch { _ => throw new InvalidOperationException() }) : new HashSet<S>(new SComparer())) : new HashSet<S>(new SComparer());
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifying that a declaration whose initial value never produces a value stays reported, as a whole initial value
    /// and as the branch a constant condition chooses
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyDeclarationWhoseInitialValueNeverProducesAValueIsReported()
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class SComparer : IEqualityComparer<S>
                              {
                                  public bool Equals(S x, S y) => true;

                                  public int GetHashCode(S obj) => 0;
                              }

                              class C
                              {
                                  void M(int value)
                                  {
                                      HashSet<{|#0:S|}> a = value switch { _ => throw new InvalidOperationException() };
                                      HashSet<{|#1:S|}> b = true ? (value switch { _ => throw new InvalidOperationException() }) : new HashSet<S>(new SComparer());
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying that a creation whose comparer argument has a branch that never produces a value is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyCreationWithComparerBranchThatNeverProducesAValueIsNotReported()
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class C
                              {
                                  void M(bool flag, int value)
                                  {
                                      var set = new HashSet<S>(flag ? (value switch { _ => throw new InvalidOperationException() }) : EqualityComparer<S>.Default);
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying that a record struct key that holds a struct without equality members is not reported, as a set element,
    /// as a dictionary key, as a <see langword="readonly"/> record struct, and with its own <c>Equals</c> and
    /// <c>GetHashCode</c>, while the struct itself is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EQUAL-006")]
    public async Task VerifyRecordStructKeysHoldingSuchStructAreNotReported()
    {
        const string source = """
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              record struct KeyStruct(int Id, S Inner);

                              readonly record struct ReadonlyKey(int Id, S Inner);

                              record struct OwnEquals(int Id, S Inner)
                              {
                                  public bool Equals(OwnEquals other) => Id == other.Id;

                                  public override int GetHashCode() => Id;
                              }

                              class C
                              {
                                  HashSet<KeyStruct> a;
                                  Dictionary<KeyStruct, int> b;
                                  HashSet<ReadonlyKey> c;
                                  HashSet<OwnEquals> d;
                                  HashSet<{|#0:S|}> e;
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 1));
    }

    /// <summary>
    /// Verifying that a record class key that holds a struct without equality members is not reported, also when it is a
    /// generic record class constructed with that struct
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EQUAL-006")]
    public async Task VerifyRecordClassKeysHoldingSuchStructAreNotReported()
    {
        const string source = """
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              record class KeyClass(int Id, S Inner);

                              record GenericClassKey<T>(T Inner);

                              class C
                              {
                                  HashSet<KeyClass> a;
                                  Dictionary<KeyClass, int> b;
                                  HashSet<GenericClassKey<S>> c;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying that a generic record struct constructed with a struct without equality members is not reported, while a
    /// value tuple constructed with the same struct is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EQUAL-006")]
    public async Task VerifyGenericRecordStructConstructedWithSuchStructIsNotReported()
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              record struct GenericKey<T>(T Inner);

                              class C
                              {
                                  HashSet<GenericKey<S>> a;
                                  Dictionary<GenericKey<(int, S)>, int> b;
                                  HashSet<{|#0:ValueTuple<S>|}> c;
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 1));
    }

    /// <summary>
    /// Verifying that a record inside a nullable value type or a value tuple is not looked through, while a value tuple that
    /// holds the struct next to the record is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EQUAL-006")]
    public async Task VerifyRecordsInsideNullableAndTupleKeysAreNotLookedThrough()
    {
        const string source = """
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              record struct KeyStruct(int Id, S Inner);

                              record class KeyClass(int Id, S Inner);

                              record struct GenericKey<T>(T Inner);

                              class C
                              {
                                  HashSet<KeyStruct?> a;
                                  HashSet<(int, KeyClass)> b;
                                  HashSet<(int, KeyStruct)> c;
                                  HashSet<GenericKey<S>?> d;
                                  HashSet<(int, (string, GenericKey<S>))> e;
                                  HashSet<{|#0:(KeyStruct, S)|}> f;
                                  HashSet<{|#1:(int, S)|}> g;
                              }
                              """;

        await Verify(source, Diagnostics(RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying that <c>System.Tuple</c>, a class, is not looked through like a value tuple when it holds a struct without
    /// equality members
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EQUAL-006")]
    public async Task VerifySystemTupleKeyHoldingSuchStructIsNotReported()
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;

                              struct S
                              {
                              }

                              class C
                              {
                                  HashSet<Tuple<int, S>> a;
                                  Dictionary<Tuple<S>, int> b;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying that a record key that holds a struct without equality members is not reported when the collection is
    /// created explicitly, through an alias, or by a collection expression
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EQUAL-006")]
    public async Task VerifyRecordKeysHoldingSuchStructAreNotReportedOnCreationsAliasesAndCollectionExpressions()
    {
        const string source = """
                              using System.Collections.Generic;

                              using KeySet = System.Collections.Generic.HashSet<KeyStruct>;

                              struct S
                              {
                              }

                              record struct KeyStruct(int Id, S Inner);

                              record class KeyClass(int Id, S Inner);

                              class C
                              {
                                  void M()
                                  {
                                      var a = new HashSet<KeyStruct>();
                                      var b = new Dictionary<KeyClass, int>();
                                      KeySet c = new();
                                      HashSet<KeyStruct> d = [];
                                  }
                              }
                              """;

        await Verify(source);
    }

    #endregion // Methods
}