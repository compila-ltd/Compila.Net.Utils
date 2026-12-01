namespace Compila.Net.Utils.Http.RequestsParameters
{
	public abstract class RequestParametersBase
    {
        const int maxPageSize = 1000;
        private int _pageNumber = 1;
        public int PageNumber { get => _pageNumber; set => _pageNumber = Math.Max(value, 1); }
        private int _pageSize = 100;
        public int PageSize { get => _pageSize; set => _pageSize = Math.Clamp(value, 1, maxPageSize); }

        protected static List<string> LoadMultiparamsInQuery(string queryParams)
        {
            return [.. queryParams.Split(',')];
        }
    }
}
