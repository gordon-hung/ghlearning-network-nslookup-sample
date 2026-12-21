using System.Net;

using DnsClient;
using DnsClient.Protocol;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using NSubstitute;

using NsLookupSample.Controllers;

namespace NsLookupSample.UnitTest.Controllers;

public class NslookupControllerTests
{
	private static NslookupController CreateController() => new()
	{
		ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
	};

	private static ARecord CreateARecord(string domain, string ip)
		=> new(new ResourceRecordInfo(domain, ResourceRecordType.A, QueryClass.IN, 300, 4), IPAddress.Parse(ip));

	private static ILookupClient CreateLookupClient(params DnsResourceRecord[] answers)
	{
		var response = Substitute.For<IDnsQueryResponse>();
		response.Answers.Returns(answers);

		var lookupClient = Substitute.For<ILookupClient>();
		lookupClient
			.QueryAsync(Arg.Any<string>(), Arg.Any<QueryType>(), Arg.Any<QueryClass>(), Arg.Any<CancellationToken>())
			.Returns(response);
		return lookupClient;
	}

	private static async Task<List<string>> ToListAsync(IAsyncEnumerable<string> source)
	{
		var list = new List<string>();
		await foreach (var item in source)
		{
			list.Add(item);
		}
		return list;
	}

	[Fact]
	public async Task GetNslookupAsync_WithARecords_ReturnsEveryRecord()
	{
		var first = CreateARecord("example.com.", "93.184.216.34");
		var second = CreateARecord("example.com.", "93.184.216.35");
		var lookupClient = CreateLookupClient(first, second);

		var result = await ToListAsync(CreateController().GetNslookupAsync(lookupClient, "example.com", "A"));

		Assert.Equal([first.ToString(), second.ToString()], result);
	}

	[Fact]
	public async Task GetNslookupAsync_WithMxRecords_ReturnsEveryRecord()
	{
		var mx = new DnsClient.Protocol.MxRecord(
			new ResourceRecordInfo("example.com.", ResourceRecordType.MX, QueryClass.IN, 300, 20),
			10,
			DnsString.Parse("mail.example.com."));
		var lookupClient = CreateLookupClient(mx);

		var result = await ToListAsync(CreateController().GetNslookupAsync(lookupClient, "example.com", "MX"));

		Assert.Equal([mx.ToString()], result);
	}

	[Fact]
	public async Task GetNslookupAsync_WithoutARecords_ReturnsNotFoundMessage()
	{
		var lookupClient = CreateLookupClient();

		var result = await ToListAsync(CreateController().GetNslookupAsync(lookupClient, "missing.example", "A"));

		Assert.Equal(["UnKnown 找不到 missing.example: Non-existent domain"], result);
	}

	[Theory]
	[InlineData("A", QueryType.A)]
	[InlineData("AAAA", QueryType.AAAA)]
	[InlineData("MX", QueryType.MX)]
	public async Task GetNslookupAsync_ParsesQueryType(string queryType, QueryType expected)
	{
		var lookupClient = CreateLookupClient();

		await ToListAsync(CreateController().GetNslookupAsync(lookupClient, "example.com", queryType));

		await lookupClient.Received(1).QueryAsync("example.com", expected, Arg.Any<QueryClass>(), Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task GetNslookupAsync_WithUnknownQueryType_ThrowsArgumentException()
	{
		var lookupClient = CreateLookupClient();

		await Assert.ThrowsAsync<ArgumentException>(
			() => ToListAsync(CreateController().GetNslookupAsync(lookupClient, "example.com", "NOT-A-TYPE")));
	}
}
