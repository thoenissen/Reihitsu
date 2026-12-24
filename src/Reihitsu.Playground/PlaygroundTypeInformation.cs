using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;

namespace Reihitsu.Playground;

/// <summary>
/// Downloads the .NET type information the cognitive complexity is counted with (PLAY-022, PLAY-023): the reference
/// assemblies of the .NET base class library, which the build of this project packs into one file of the page's own site
/// </summary>
internal static class PlaygroundTypeInformation
{
    #region Constants

    /// <summary>
    /// Address of the packed reference assemblies, relative to the page
    /// </summary>
    private const string Address = "dotnet-types.zip";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Downloads and unpacks the reference assemblies
    /// </summary>
    /// <param name="client">Client whose base address is that of the page</param>
    /// <returns>The reference assemblies</returns>
    internal static async Task<IReadOnlyList<MetadataReference>> DownloadAsync(HttpClient client)
    {
        var references = new List<MetadataReference>();

        using (var stream = new MemoryStream(await client.GetByteArrayAsync(Address)))
        {
            using (var archive = new ZipArchive(stream, ZipArchiveMode.Read))
            {
                foreach (var entry in archive.Entries)
                {
                    var image = new byte[entry.Length];

                    using (var content = await entry.OpenAsync())
                    {
                        await content.ReadExactlyAsync(image);
                    }

                    references.Add(MetadataReference.CreateFromImage(ImmutableArray.Create(image)));
                }
            }
        }

        return references;
    }

    #endregion // Methods
}