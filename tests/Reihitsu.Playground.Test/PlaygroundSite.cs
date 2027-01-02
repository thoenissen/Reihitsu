using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Reihitsu.Playground.Test;

/// <summary>
/// Records the requests of the page and answers each with "not found", so a page that has to load a file to show the notes
/// fails its tests
/// </summary>
internal sealed class PlaygroundSite : HttpMessageHandler
{
    #region Fields

    /// <summary>
    /// The address the page is served from; it has a path, as the published page has
    /// </summary>
    internal static readonly Uri Address = new("https://playground.test/Reihitsu/");

    /// <summary>
    /// Guards the recorded requests
    /// </summary>
    private readonly Lock _lock = new();

    /// <summary>
    /// The requested addresses, in the order the requests arrived
    /// </summary>
    private readonly List<Uri> _requests = [];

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

    #endregion // Properties

    #region HttpMessageHandler

    /// <inheritdoc/>
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            _requests.Add(request.RequestUri);
        }

        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound)
                               {
                                   RequestMessage = request
                               });
    }

    #endregion // HttpMessageHandler
}