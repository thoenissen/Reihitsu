using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Reihitsu.Playground.Test;

/// <summary>
/// Answers the page's requests as the static host does that serves the Playground: a request below <see cref="Address"/>
/// gets the static file the build of <c>Reihitsu.Playground</c> puts at that path, read from the build's own manifest of
/// static files, so the tests depend neither on the number nor on the names of the files that hold the .NET type information.
/// The answers can be held back, and requests can be made to fail
/// </summary>
internal sealed class PlaygroundSite : HttpMessageHandler
{
    #region Fields

    /// <summary>
    /// The address the page is served from; it has a path, as the published page has
    /// </summary>
    internal static readonly Uri Address = new("https://playground.test/Reihitsu/");

    /// <summary>
    /// The manifest of the static files the build of the Playground serves
    /// </summary>
    private static readonly Lazy<JsonDocument> _manifest = new(ReadManifest);

    /// <summary>
    /// Guards the recorded requests and the state of the answers
    /// </summary>
    private readonly Lock _lock = new();

    /// <summary>
    /// The requested addresses, in the order the requests arrived
    /// </summary>
    private readonly List<Uri> _requests = [];

    /// <summary>
    /// The number of requests that were answered or failed
    /// </summary>
    private int _answers;

    /// <summary>
    /// Completes when held answers may be sent
    /// </summary>
    private TaskCompletionSource _gate;

    /// <summary>
    /// Creates the answer to the next request instead of the static file; <see langword="null"/> when no request fails
    /// </summary>
    private Func<HttpResponseMessage> _failure;

    #endregion // Fields

    #region Properties

    /// <summary>
    /// The requested addresses, in the order the requests arrived
    /// </summary>
    internal IReadOnlyList<Uri> Requests
    {
        get
        {
            lock (_lock)
            {
                return [.. _requests];
            }
        }
    }

    /// <summary>
    /// Whether every request that arrived was answered or failed
    /// </summary>
    internal bool IsIdle
    {
        get
        {
            lock (_lock)
            {
                return _answers == _requests.Count;
            }
        }
    }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Holds back every answer until <see cref="Release"/>
    /// </summary>
    internal void Hold()
    {
        lock (_lock)
        {
            _gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        }
    }

    /// <summary>
    /// Sends the answers held back by <see cref="Hold"/>, and those to later requests at once
    /// </summary>
    internal void Release()
    {
        lock (_lock)
        {
            _gate?.SetResult();
            _gate = null;
        }
    }

    /// <summary>
    /// Makes the next request fail; every other request is answered
    /// </summary>
    /// <param name="failure">Creates the answer, or throws what a broken connection throws</param>
    internal void FailNextRequest(Func<HttpResponseMessage> failure)
    {
        lock (_lock)
        {
            _failure = failure;
        }
    }

    /// <summary>
    /// Reads the manifest of the static files of the Playground's build in the configuration of this test assembly
    /// </summary>
    /// <returns>The manifest</returns>
    private static JsonDocument ReadManifest()
    {
        // The test assembly lies in tests/<project>/bin/<configuration>/<framework>
        var framework = new DirectoryInfo(AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar));
        var path = Path.Combine(PlaygroundStyles.FindPlaygroundDirectory(),
                                "bin",
                                framework.Parent.Name,
                                framework.Name,
                                "Reihitsu.Playground.staticwebassets.runtime.json");

        return JsonDocument.Parse(File.ReadAllText(path));
    }

    /// <summary>
    /// Finds the static file at a path of the site: an entry of the manifest, or a file of <c>wwwroot</c>
    /// </summary>
    /// <param name="path">The path, relative to <see cref="Address"/></param>
    /// <returns>The file's full path; <see langword="null"/> when the site has no file there</returns>
    private static string FindFile(string path)
    {
        var node = _manifest.Value.RootElement.GetProperty("Root");

        foreach (var segment in path.Split('/'))
        {
            if (node.GetProperty("Children") is not { ValueKind: JsonValueKind.Object } children
                || children.TryGetProperty(segment, out node) == false)
            {
                var file = Path.Combine(PlaygroundStyles.FindPlaygroundDirectory(), "wwwroot", path);

                return File.Exists(file) ? file : null;
            }
        }

        if (node.GetProperty("Asset") is not { ValueKind: JsonValueKind.Object } asset)
        {
            return null;
        }

        var root = _manifest.Value.RootElement.GetProperty("ContentRoots")[asset.GetProperty("ContentRootIndex").GetInt32()].GetString();

        return Path.Combine(root, asset.GetProperty("SubPath").GetString());
    }

    #endregion // Methods

    #region HttpMessageHandler

    /// <inheritdoc/>
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Task gate;
        Func<HttpResponseMessage> failure;

        lock (_lock)
        {
            _requests.Add(request.RequestUri);

            gate = _gate?.Task ?? Task.CompletedTask;
            failure = _failure;
            _failure = null;
        }

        // The answer never arrives on the thread of the request, as in a browser
        await Task.Yield();
        await gate.WaitAsync(cancellationToken).ConfigureAwait(false);

        lock (_lock)
        {
            _answers++;
        }

        if (failure != null)
        {
            return failure();
        }

        var file = Address.IsBaseOf(request.RequestUri)
                       ? FindFile(Uri.UnescapeDataString(Address.MakeRelativeUri(new Uri(request.RequestUri.GetLeftPart(UriPartial.Path)))
                                                                .ToString()))
                       : null;

        var content = file == null
                          ? []
                          : await File.ReadAllBytesAsync(file, cancellationToken).ConfigureAwait(false);

        return new HttpResponseMessage(file == null ? HttpStatusCode.NotFound : HttpStatusCode.OK)
               {
                   RequestMessage = request,
                   Content = new ByteArrayContent(content)
               };
    }

    #endregion // HttpMessageHandler
}