using System;
using System.IO;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.SelfHosting.Test.Utilities;

/// <summary>
/// Tests for the decision of <see cref="RepositoryRoot"/> which files lie in build output below the repository root
/// </summary>
[TestClass]
public sealed class RepositoryRootTests
{
    #region Fields

    /// <summary>
    /// Directory the checked roots lie in; only its path is used, nothing is read or written
    /// </summary>
    private static readonly string _parentDirectory = Path.Combine(Path.GetPathRoot(AppContext.BaseDirectory), "ReihitsuRepositoryRootTest");

    #endregion // Fields

    #region Tests

    /// <summary>
    /// Verifies that a build output directory name above the repository root excludes no file below the root
    /// </summary>
    /// <param name="directoryName">Name of the directory above the root</param>
    [TestMethod]
    [DataRow("bin")]
    [DataRow("obj")]
    [DataRow("Bin")]
    [DataRow("OBJ")]
    public void BuildOutputNameAboveTheRootExcludesNothing(string directoryName)
    {
        // Arrange
        var root = Path.Combine(_parentDirectory, directoryName, "Checkout");

        // Act
        var isBuildOutput = RepositoryRoot.IsInBuildOutputPath(root, Path.Combine(root, "src", "Project", "Sample.cs"));

        // Assert
        Assert.IsFalse(isBuildOutput);
    }

    /// <summary>
    /// Verifies that a build output directory below the repository root is excluded, directly below the root and below
    /// a project, also when the root itself lies below a directory of such a name
    /// </summary>
    /// <param name="parentDirectoryName">Name of the directory above the root</param>
    /// <param name="relativePath">Path of the file, relative to the root, with forward slashes</param>
    [TestMethod]
    [DataRow("plain", "bin/Sample.cs")]
    [DataRow("plain", "obj/Sample.cs")]
    [DataRow("plain", "Bin/Sample.cs")]
    [DataRow("plain", "src/Project/bin/Release/Sample.cs")]
    [DataRow("plain", "src/Project/obj/Sample.cs")]
    [DataRow("plain", "src/Project/OBJ/Sample.cs")]
    [DataRow("bin", "bin/Sample.cs")]
    [DataRow("bin", "src/Project/obj/Sample.cs")]
    [DataRow("obj", "src/Project/bin/Sample.cs")]
    public void BuildOutputBelowTheRootIsExcluded(string parentDirectoryName, string relativePath)
    {
        // Arrange
        var root = Path.Combine(_parentDirectory, parentDirectoryName, "Checkout");

        // Act
        var isBuildOutput = RepositoryRoot.IsInBuildOutputPath(root, Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar)));

        // Assert
        Assert.IsTrue(isBuildOutput);
    }

    /// <summary>
    /// Verifies that a path without a directory named exactly <c>bin</c> or <c>obj</c> is not build output: only whole
    /// directory names count, and a file name does not
    /// </summary>
    /// <param name="relativePath">Path of the file, relative to the root, with forward slashes</param>
    [TestMethod]
    [DataRow("src/Project/Sample.cs")]
    [DataRow("cabin/Sample.cs")]
    [DataRow("binaries/Sample.cs")]
    [DataRow("src/_obj/Sample.cs")]
    [DataRow("src/Project/bin")]
    public void PathWithoutBuildOutputDirectoryIsNotExcluded(string relativePath)
    {
        // Arrange
        var root = Path.Combine(_parentDirectory, "plain", "Checkout");

        // Act
        var isBuildOutput = RepositoryRoot.IsInBuildOutputPath(root, Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar)));

        // Assert
        Assert.IsFalse(isBuildOutput);
    }

    #endregion // Tests
}