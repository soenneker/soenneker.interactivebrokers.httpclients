using System.Linq;
using System.Threading.Tasks;
using Soenneker.InteractiveBrokers.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.InteractiveBrokers.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class InteractiveBrokersOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IInteractiveBrokersOpenApiHttpClient _httpclient;

    public InteractiveBrokersOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IInteractiveBrokersOpenApiHttpClient>(true);
    }

    [Test]
    public async Task ConfiguresAndCachesClient()
    {
        var client = await _httpclient.Get();
        await Assert.That(client.BaseAddress?.AbsoluteUri).IsEqualTo("https://api.ibkr.com/");
        await Assert.That(client.DefaultRequestHeaders.GetValues("Authorization").Single()).IsEqualTo("Bearer unit-test-key");
        await Assert.That(ReferenceEquals(client, await _httpclient.Get())).IsTrue();
    }
}
