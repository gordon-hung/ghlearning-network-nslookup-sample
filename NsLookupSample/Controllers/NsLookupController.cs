using DnsClient;

using Microsoft.AspNetCore.Mvc;

namespace NsLookupSample.Controllers;

[Route("api/[controller]")]
[ApiController]
public class NslookupController : ControllerBase
{
	/// <summary>
	/// Gets the nslookup asynchronous.
	/// </summary>
	/// <param name="lookupClient">The lookup client.</param>
	/// <param name="domain">The domain.</param>
	/// <param name="queryType">Type of the query.</param>
	/// <returns></returns>
	[HttpGet("{domain}")]
	public async IAsyncEnumerable<string> GetNslookupAsync(
		[FromServices] ILookupClient lookupClient,
		string domain = "google.com",
		[FromQuery] string queryType = "A")
	{
		var result = await lookupClient.QueryAsync(
			query: domain,
			queryType: (QueryType)Enum.Parse(typeof(QueryType), queryType),
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);
		// Return every answer record (A, AAAA, MX, CNAME, TXT, ...), not just A records, so non-A queries work.
		if (result.Answers.Count > 0)
		{
			foreach (var record in result.Answers)
			{
				yield return record.ToString();
			}
		}
		else
		{
			yield return $"UnKnown 找不到 {domain}: Non-existent domain";
		}
	}
}
