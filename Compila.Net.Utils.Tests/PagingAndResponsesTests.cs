using Compila.Net.Utils.Http.RequestsParameters;
using Compila.Net.Utils.OperationResponses;

namespace Compila.Net.Utils.Tests;

public class PagingAndResponsesTests
{
	private sealed class Parameters : RequestParametersBase
	{
		public static List<string> Split(string query) => LoadMultiparamsInQuery(query);
	}

	[Theory]
	[InlineData(50, 50)]
	[InlineData(5000, 1000)]
	[InlineData(0, 1)]
	[InlineData(-3, 1)]
	public void PageSize_IsClampedToValidRange(int value, int expected)
	{
		Assert.Equal(expected, new Parameters { PageSize = value }.PageSize);
	}

	[Theory]
	[InlineData(3, 3)]
	[InlineData(0, 1)]
	[InlineData(-1, 1)]
	public void PageNumber_IsAtLeastOne(int value, int expected)
	{
		Assert.Equal(expected, new Parameters { PageNumber = value }.PageNumber);
	}

	[Fact]
	public void LoadMultiparamsInQuery_SplitsByComma()
	{
		Assert.Equal(["a", "b", "c"], Parameters.Split("a,b,c"));
	}

	[Fact]
	public async Task ToPagedListAsync_ComputesMetadata()
	{
		var source = Enumerable.Range(1, 25).AsQueryable();

		var page = await PagedList<int>.ToPagedListAsync(source, 2, 10,
			q => Task.FromResult(q.Count()), q => Task.FromResult(q.ToList()));

		Assert.Equal(Enumerable.Range(11, 10), page);
		Assert.Equal(3, page.Metadata.TotalPages);
		Assert.Equal(25, page.Metadata.TotalCount);
		Assert.True(page.Metadata.HasPrevious);
		Assert.True(page.Metadata.HasNext);
	}

	[Fact]
	public void PagedList_ZeroPageSize_HasNoPages()
	{
		var page = new PagedList<int>([], 10, 0, 1);

		Assert.Equal(0, page.Metadata.TotalPages);
		Assert.False(page.Metadata.HasNext);
	}

	[Fact]
	public void GetResult_ReturnsResultOfSuccessfulResponse()
	{
		OperationBaseResponse response = new SuccessfulOperationResponse<int>(42);

		Assert.Equal(42, response.GetResult<int>());
	}

	[Fact]
	public void GetResult_OnError_ThrowsWithRealTypeName()
	{
		OperationBaseResponse response = new ErrorOperationResponse("boom");

		var ex = Assert.Throws<InvalidOperationException>(() => response.GetResult<string>());
		Assert.Contains("SuccessfulOperationResponse<String>", ex.Message);
	}
}
