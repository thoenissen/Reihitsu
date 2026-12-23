using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// Tests for <see cref="HostMetadataReferences"/>: the host reference set is shared across tests, so no test reads the
/// trusted platform assemblies again, and no caller can change what the next caller receives
/// </summary>
[TestClass]
public class HostMetadataReferencesTests
{
    #region Methods

    /// <summary>
    /// Verifies that every call returns the same reference instances, in the same order, instead of creating them anew
    /// </summary>
    [TestMethod]
    public void CreateReturnsTheSameReferenceInstancesOnEveryCall()
    {
        // Act
        var first = HostMetadataReferences.Create().ToArray();
        var second = HostMetadataReferences.Create().ToArray();

        // Assert
        Assert.IsNotEmpty(first);
        Assert.HasCount(first.Length, second);

        for (var index = 0; index < first.Length; index++)
        {
            Assert.AreSame(first[index], second[index], $"Reference {index} ({first[index].Display}) was created anew.");
        }
    }

    /// <summary>
    /// Verifies that a caller who writes into the set it received leaves the set of the next call unchanged: either the set
    /// cannot be written, or every caller receives its own
    /// </summary>
    [TestMethod]
    public void WriteIntoTheReturnedSetLeavesTheNextCallUnchanged()
    {
        // Arrange
        object received = HostMetadataReferences.Create();
        var original = ((IEnumerable<MetadataReference>)received).ToArray();

        Assert.IsGreaterThan(1, original.Length);

        if (received is not IList<MetadataReference> list)
        {
            return;
        }

        var replacement = MetadataReference.CreateFromFile(original[^1].Display);

        // Act
        try
        {
            list[0] = replacement;
        }
        catch (NotSupportedException)
        {
            return;
        }

        MetadataReference[] next;

        try
        {
            next = HostMetadataReferences.Create().ToArray();
        }
        finally
        {
            list[0] = original[0];
        }

        // Assert
        Assert.HasCount(original.Length, next);
        Assert.AreEqual(original[0].Display, next[0].Display, "A write into one caller's set reached the next caller.");
    }

    /// <summary>
    /// Verifies that the set holds one file reference per trusted platform assembly of the host, in the order the host
    /// lists them
    /// </summary>
    [TestMethod]
    public void CreateReturnsOneFileReferencePerTrustedPlatformAssembly()
    {
        // Arrange
        var paths = HostMetadataReferences.GetPaths();

        // Act
        var references = HostMetadataReferences.Create().ToArray();

        // Assert
        Assert.IsNotEmpty(paths);
        Assert.AreSequenceEqual(paths, references.Select(reference => (reference as PortableExecutableReference)?.FilePath).ToArray());
    }

    #endregion // Methods
}