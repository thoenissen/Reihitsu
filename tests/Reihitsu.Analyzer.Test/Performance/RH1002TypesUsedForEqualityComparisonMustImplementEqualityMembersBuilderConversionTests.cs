using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Performance;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Performance;

/// <summary>
/// Test methods for the conversions of an immutable builder in <see cref="RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersAnalyzer"/>:
/// the builder overloads of <c>ToImmutableHashSet</c> and <c>ToImmutableDictionary</c> are not reported, while every other
/// overload and conversion called on a builder still is
/// </summary>
[TestClass]
public class RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersBuilderConversionTests : AnalyzerTestsBase<RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersAnalyzer>
{
    #region Methods

    /// <summary>
    /// Verifying the example of the requirement on builder conversions: the builder overloads of <c>ToImmutableHashSet</c>
    /// and <c>ToImmutableDictionary</c> are not reported, while the creation of a builder without a custom comparer and the
    /// other overloads and conversions called on a builder still are
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1002-007")]
    public async Task VerifyBuilderConversionRequirementExample()
    {
        const string source = """
                              using System.Collections.Frozen;
                              using System.Collections.Generic;
                              using System.Collections.Immutable;

                              struct S
                              {
                              }

                              class C
                              {
                                  void M(IEqualityComparer<S> comparer, ImmutableHashSet<S>.Builder setBuilder, ImmutableDictionary<S, int>.Builder mapBuilder)
                                  {
                                      var builder = ImmutableHashSet.CreateBuilder(comparer);
                                      var set = builder.ToImmutableHashSet();
                                      var map = ImmutableDictionary.CreateBuilder<S, int>(comparer).ToImmutableDictionary();
                                      var defaultSet = ImmutableHashSet.{|#0:CreateBuilder<S>|}().ToImmutableHashSet();
                                      var fromParameter = setBuilder.ToImmutableHashSet();
                                      var fromStaticCall = ImmutableDictionary.ToImmutableDictionary(mapBuilder);
                                      var rehashedSet = setBuilder.{|#1:ToImmutableHashSet|}(EqualityComparer<S>.Default);
                                      var rehashedMap = mapBuilder.{|#2:ToImmutableDictionary|}(EqualityComparer<S>.Default);
                                      var frozen = setBuilder.{|#3:ToFrozenSet|}();
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifying that converting a builder created with a custom comparer is not reported, through a local and through a
    /// chain on one line and spanning two lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1002-007")]
    public async Task VerifyConversionOfBuilderCreatedWithCustomComparerIsNotReported()
    {
        const string source = """
                              using System.Collections.Generic;
                              using System.Collections.Immutable;

                              struct S
                              {
                              }

                              class C
                              {
                                  void M(IEqualityComparer<S> comparer)
                                  {
                                      var setBuilder = ImmutableHashSet.CreateBuilder(comparer);
                                      var set = setBuilder.ToImmutableHashSet();
                                      var mapBuilder = ImmutableDictionary.CreateBuilder<S, int>(comparer);
                                      var map = mapBuilder.ToImmutableDictionary();
                                      var chainedSet = ImmutableHashSet.CreateBuilder(comparer).ToImmutableHashSet();
                                      var chainedMap = ImmutableDictionary.CreateBuilder<S, int>(comparer).ToImmutableDictionary();
                                      var splitSet = ImmutableHashSet.CreateBuilder(comparer)
                                                                     .ToImmutableHashSet();
                                      var splitMap = ImmutableDictionary.CreateBuilder<S, int>(comparer)
                                                                        .ToImmutableDictionary();
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying that a builder created without a custom comparer is reported once, at its creation, and not again at its
    /// conversion, for the set and the dictionary
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1002-007")]
    public async Task VerifyBuilderCreatedWithoutComparerIsReportedOnlyAtItsCreation()
    {
        const string source = """
                              using System.Collections.Generic;
                              using System.Collections.Immutable;

                              struct S
                              {
                              }

                              class C
                              {
                                  void M()
                                  {
                                      var defaultSet = ImmutableHashSet.{|#0:CreateBuilder<S>|}().ToImmutableHashSet();
                                      var defaultMap = ImmutableDictionary.{|#1:CreateBuilder<S, int>|}().ToImmutableDictionary();
                                      var setBuilder = ImmutableHashSet.{|#2:CreateBuilder|}(EqualityComparer<S>.Default);
                                      var set = setBuilder.ToImmutableHashSet();
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifying that converting a builder received as a parameter, read from a field, or returned by <c>ToBuilder()</c>
    /// is not reported, for the set and the dictionary
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1002-007")]
    public async Task VerifyConversionOfBuilderFromParameterFieldOrToBuilderIsNotReported()
    {
        const string source = """
                              using System.Collections.Generic;
                              using System.Collections.Immutable;

                              struct S
                              {
                              }

                              class C
                              {
                                  private ImmutableHashSet<S>.Builder _setBuilder;
                                  private ImmutableDictionary<S, int>.Builder _mapBuilder;

                                  void M(ImmutableHashSet<S>.Builder setBuilder, ImmutableDictionary<S, int>.Builder mapBuilder, ImmutableHashSet<S> set, ImmutableDictionary<S, int> map)
                                  {
                                      var fromSetParameter = setBuilder.ToImmutableHashSet();
                                      var fromMapParameter = mapBuilder.ToImmutableDictionary();
                                      var fromSetField = _setBuilder.ToImmutableHashSet();
                                      var fromMapField = this._mapBuilder.ToImmutableDictionary();
                                      var fromSet = set.ToBuilder().ToImmutableHashSet();
                                      var fromMap = map.ToBuilder().ToImmutableDictionary();
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying that the static form of the builder overloads is not reported, with a positional and with a named argument
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1002-007")]
    public async Task VerifyStaticCallOfBuilderOverloadIsNotReported()
    {
        const string source = """
                              using System.Collections.Generic;
                              using System.Collections.Immutable;

                              struct S
                              {
                              }

                              class C
                              {
                                  void M(ImmutableHashSet<S>.Builder setBuilder, ImmutableDictionary<S, int>.Builder mapBuilder)
                                  {
                                      var set = ImmutableHashSet.ToImmutableHashSet(setBuilder);
                                      var map = ImmutableDictionary.ToImmutableDictionary(mapBuilder);
                                      var namedSet = ImmutableHashSet.ToImmutableHashSet(builder: setBuilder);
                                      var namedMap = ImmutableDictionary.ToImmutableDictionary(builder: mapBuilder);
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying that a null-conditional call of the builder overloads is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1002-007")]
    public async Task VerifyNullConditionalCallOfBuilderOverloadIsNotReported()
    {
        const string source = """
                              using System.Collections.Immutable;

                              struct S
                              {
                              }

                              class C
                              {
                                  void M(ImmutableHashSet<S>.Builder setBuilder, ImmutableDictionary<S, int>.Builder mapBuilder)
                                  {
                                      var set = setBuilder?.ToImmutableHashSet();
                                      var map = mapBuilder?.ToImmutableDictionary();
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying that a call of the builder overloads with explicit type arguments is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1002-007")]
    public async Task VerifyBuilderOverloadWithExplicitTypeArgumentsIsNotReported()
    {
        const string source = """
                              using System.Collections.Immutable;

                              struct S
                              {
                              }

                              class C
                              {
                                  void M(ImmutableHashSet<S>.Builder setBuilder, ImmutableDictionary<S, int>.Builder mapBuilder)
                                  {
                                      var set = setBuilder.ToImmutableHashSet<S>();
                                      var map = mapBuilder.ToImmutableDictionary<S, int>();
                                      var staticSet = ImmutableHashSet.ToImmutableHashSet<S>(setBuilder);
                                      var staticMap = ImmutableDictionary.ToImmutableDictionary<S, int>(mapBuilder);
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying that a call of the builder overloads is not reported in any enclosing expression: an argument, a return,
    /// a yield return, an expression body, a lambda body, an interpolation, a field initializer, and nested inside another
    /// conversion of a builder
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1002-007")]
    public async Task VerifyBuilderOverloadIsNotReportedInAnyEnclosingExpression()
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;
                              using System.Collections.Immutable;

                              struct S
                              {
                              }

                              class C
                              {
                                  private static readonly ImmutableHashSet<S> Empty = ImmutableHashSet.CreateBuilder<S>(new Comparer()).ToImmutableHashSet();

                                  ImmutableHashSet<S> Arrow(ImmutableHashSet<S>.Builder builder) => builder.ToImmutableHashSet();

                                  ImmutableDictionary<S, int> Return(ImmutableDictionary<S, int>.Builder builder)
                                  {
                                      return builder.ToImmutableDictionary();
                                  }

                                  IEnumerable<ImmutableHashSet<S>> Yield(ImmutableHashSet<S>.Builder builder)
                                  {
                                      yield return builder.ToImmutableHashSet();
                                  }

                                  void M(ImmutableHashSet<S>.Builder setBuilder, ImmutableDictionary<S, int>.Builder mapBuilder)
                                  {
                                      Consume(setBuilder.ToImmutableHashSet());
                                      Func<ImmutableDictionary<S, int>> factory = () => mapBuilder.ToImmutableDictionary();
                                      var text = $"{setBuilder.ToImmutableHashSet()}";
                                      var nested = ImmutableDictionary.ToImmutableDictionary(ImmutableDictionary.CreateBuilder<S, int>(new Comparer()).ToImmutableDictionary().ToBuilder());
                                  }

                                  void Consume(ImmutableHashSet<S> set)
                                  {
                                  }

                                  private sealed class Comparer : IEqualityComparer<S>
                                  {
                                      public bool Equals(S x, S y) => true;

                                      public int GetHashCode(S obj) => 0;
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying that a call on a builder that binds to the sequence overload of <c>ToImmutableHashSet</c> or
    /// <c>ToImmutableDictionary</c> with a comparer that is not custom is still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1002-007")]
    public async Task VerifySequenceOverloadOnBuilderWithNonCustomComparerIsReported()
    {
        const string source = """
                              using System.Collections.Generic;
                              using System.Collections.Immutable;

                              struct S
                              {
                              }

                              class C
                              {
                                  void M(ImmutableHashSet<S>.Builder setBuilder, ImmutableDictionary<S, int>.Builder mapBuilder)
                                  {
                                      var defaultSet = setBuilder.{|#0:ToImmutableHashSet|}(EqualityComparer<S>.Default);
                                      var defaultMap = mapBuilder.{|#1:ToImmutableDictionary|}(EqualityComparer<S>.Default);
                                      var nullSet = setBuilder.{|#2:ToImmutableHashSet|}(null);
                                      var nullMap = mapBuilder.{|#3:ToImmutableDictionary|}((IEqualityComparer<S>)null);
                                      var staticSet = ImmutableHashSet.{|#4:ToImmutableHashSet|}(setBuilder, EqualityComparer<S>.Default);
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    /// <summary>
    /// Verifying that a call on a dictionary builder that binds to a selector overload of <c>ToImmutableDictionary</c> is
    /// still reported, without a comparer and with a key comparer that is not custom
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1002-007")]
    public async Task VerifySelectorOverloadOnDictionaryBuilderIsReported()
    {
        const string source = """
                              using System.Collections.Generic;
                              using System.Collections.Immutable;

                              struct S
                              {
                              }

                              class C
                              {
                                  void M(ImmutableDictionary<S, int>.Builder mapBuilder)
                                  {
                                      var selected = mapBuilder.{|#0:ToImmutableDictionary|}(pair => pair.Key, pair => pair.Value);
                                      var compared = mapBuilder.{|#1:ToImmutableDictionary|}(pair => pair.Key, pair => pair.Value, EqualityComparer<S>.Default);
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying that converting a builder seen as a sequence, through a local of a sequence type or a cast, is still
    /// reported, because the call binds to the sequence overload
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1002-007")]
    public async Task VerifyBuilderSeenAsSequenceIsReported()
    {
        const string source = """
                              using System.Collections.Generic;
                              using System.Collections.Immutable;

                              struct S
                              {
                              }

                              class C
                              {
                                  void M(ImmutableHashSet<S>.Builder setBuilder, ImmutableDictionary<S, int>.Builder mapBuilder)
                                  {
                                      IEnumerable<S> sequence = setBuilder;
                                      var fromLocal = sequence.{|#0:ToImmutableHashSet|}();
                                      var fromCast = ((IEnumerable<S>)setBuilder).{|#1:ToImmutableHashSet|}();
                                      var fromPairs = ((IEnumerable<KeyValuePair<S, int>>)mapBuilder).{|#2:ToImmutableDictionary|}();
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifying that the other conversions of a builder, such as <c>ToFrozenSet</c>, <c>ToHashSet</c>,
    /// <c>ToFrozenDictionary</c>, and <c>ToDictionary</c>, are still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1002-007")]
    public async Task VerifyOtherConversionsOfBuilderAreReported()
    {
        const string source = """
                              using System.Collections.Frozen;
                              using System.Collections.Generic;
                              using System.Collections.Immutable;
                              using System.Linq;

                              struct S
                              {
                              }

                              class C
                              {
                                  void M(ImmutableHashSet<S>.Builder setBuilder, ImmutableDictionary<S, int>.Builder mapBuilder)
                                  {
                                      var frozenSet = setBuilder.{|#0:ToFrozenSet|}();
                                      var hashSet = setBuilder.{|#1:ToHashSet|}();
                                      var frozenMap = mapBuilder.{|#2:ToFrozenDictionary|}();
                                      var dictionary = mapBuilder.{|#3:ToDictionary|}();
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifying that converting an immutable collection rather than a builder is still reported, also when the collection
    /// is the result of a builder conversion
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1002-007")]
    public async Task VerifyConversionOfImmutableCollectionIsReported()
    {
        const string source = """
                              using System.Collections.Immutable;

                              struct S
                              {
                              }

                              class C
                              {
                                  void M(ImmutableHashSet<S> set, ImmutableDictionary<S, int> map, ImmutableHashSet<S>.Builder setBuilder)
                                  {
                                      var fromSet = set.{|#0:ToImmutableHashSet|}();
                                      var fromMap = map.{|#1:ToImmutableDictionary|}();
                                      var twice = setBuilder.ToImmutableHashSet().{|#2:ToImmutableHashSet|}();
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifying that a call on a builder that binds to the sequence overload of <c>ToImmutableHashSet</c> or
    /// <c>ToImmutableDictionary</c> with a custom comparer is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EQUAL-002")]
    public async Task VerifySequenceOverloadOnBuilderWithCustomComparerIsNotReported()
    {
        const string source = """
                              using System.Collections.Generic;
                              using System.Collections.Immutable;

                              struct S
                              {
                              }

                              class C
                              {
                                  void M(IEqualityComparer<S> comparer, ImmutableHashSet<S>.Builder setBuilder, ImmutableDictionary<S, int>.Builder mapBuilder)
                                  {
                                      var set = setBuilder.ToImmutableHashSet(comparer);
                                      var map = mapBuilder.ToImmutableDictionary(comparer);
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying that converting a builder of a struct with equality members is not reported, with the builder overload and
    /// with the sequence overload
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EQUAL-001")]
    public async Task VerifyConversionOfBuilderOfEquatableStructIsNotReported()
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;
                              using System.Collections.Immutable;

                              struct E : IEquatable<E>
                              {
                                  public bool Equals(E other) => true;

                                  public override bool Equals(object obj) => obj is E;

                                  public override int GetHashCode() => 0;
                              }

                              class C
                              {
                                  void M(ImmutableHashSet<E>.Builder setBuilder)
                                  {
                                      var set = setBuilder.ToImmutableHashSet();
                                      var rehashed = setBuilder.ToImmutableHashSet(EqualityComparer<E>.Default);
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying that converting a dictionary builder whose struct is only the value is not reported, with the builder
    /// overload and with the sequence overload
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1002-002")]
    public async Task VerifyConversionOfDictionaryBuilderWithStructValueIsNotReported()
    {
        const string source = """
                              using System.Collections.Generic;
                              using System.Collections.Immutable;

                              struct S
                              {
                              }

                              class C
                              {
                                  void M(ImmutableDictionary<int, S>.Builder mapBuilder)
                                  {
                                      var map = mapBuilder.ToImmutableDictionary();
                                      var rehashed = mapBuilder.ToImmutableDictionary(EqualityComparer<int>.Default);
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying that <c>ToImmutable()</c> on a builder is not reported, because it is not one of the listed methods
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH1002-001")]
    public async Task VerifyToImmutableOnBuilderIsNotReported()
    {
        const string source = """
                              using System.Collections.Immutable;

                              struct S
                              {
                              }

                              class C
                              {
                                  void M(ImmutableHashSet<S>.Builder setBuilder, ImmutableDictionary<S, int>.Builder mapBuilder)
                                  {
                                      var set = setBuilder.ToImmutable();
                                      var map = mapBuilder.ToImmutable();
                                  }
                              }
                              """;

        await Verify(source);
    }

    #endregion // Methods
}