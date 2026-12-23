using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Soenneker.Darvas.OpenApiClient.Tests;

public sealed class DarvasOpenApiClientTests
{
    [Test]
    public async Task BuildsDocumentedRequest()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
        var client = new DarvasOpenApiClient(adapter);
        var request = client.Filings.ToGetRequestInformation(config => config.QueryParameters.Limit = 10);
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://api.darvas.app/v1/filings?limit=10");
    }
}
