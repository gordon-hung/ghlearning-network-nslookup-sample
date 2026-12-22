using System.Net;
using System.Net.Http.Json;
using DnsClient;
using DnsClient.Protocol;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace NsLookupSample.UnitTest;

public class StartupTests
{
	[Fact]
	public async Task Healthz_ReturnsHealthy()
	{
		await using var factory = new IsolatedAppFactory();
		using var client = factory.CreateClient();

		Assert.Equal("Healthy", await client.GetStringAsync("/healthz"));
	}

	[Fact]
	public async Task Swagger_DescribesTheEndpoint()
	{
		await using var factory = new IsolatedAppFactory();
		using var client = factory.CreateClient();

		var document = await client.GetStringAsync("/swagger/v1/swagger.json");

		Assert.Contains("/api/Nslookup/{domain}", document, StringComparison.OrdinalIgnoreCase);
	}

	[Fact]
	public async Task Nslookup_UsesTheRegisteredLookupClient()
	{
		var record = new ARecord(
			new ResourceRecordInfo("example.test.", ResourceRecordType.A, QueryClass.IN, 300, 4),
			IPAddress.Parse("192.0.2.1"));
		var response = Substitute.For<IDnsQueryResponse>();
		response.Answers.Returns([record]);
		var lookupClient = Substitute.For<ILookupClient>();
		lookupClient.QueryAsync("example.test", QueryType.A, Arg.Any<QueryClass>(), Arg.Any<CancellationToken>()).Returns(response);
		await using var factory = new IsolatedAppFactory(services => services.AddSingleton(lookupClient));
		using var client = factory.CreateClient();

		var lines = await client.GetFromJsonAsync<string[]>("/api/nslookup/example.test");

		Assert.Equal([record.ToString()], lines!);
	}
}
