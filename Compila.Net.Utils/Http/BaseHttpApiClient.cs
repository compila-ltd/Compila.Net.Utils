using RestSharp;

namespace Compila.Net.Utils.Http
{
	public abstract class BaseHttpApiClient
    {
        private readonly RestClient restClient;

        public BaseHttpApiClient(IEndpointData endpointData, bool ignoreSsl = false)
        {
            var options = new RestClientOptions
            {
                RemoteCertificateValidationCallback = default,
                BaseUrl = new Uri(endpointData.BaseUrl)
            };

            if (ignoreSsl)
                options.RemoteCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;

            restClient = new RestClient(options);
        }

        protected Task<RestResponse<T>> ExecuteAsync<T>(BaseRequest request) where T : new()
            => ExecuteAsync<T>(request, CancellationToken.None);

        protected async Task<RestResponse<T>> ExecuteAsync<T>(BaseRequest request, CancellationToken cancellationToken) where T : new()
        {
            request = TransformHeaders(request);
            var response = await restClient.ExecuteAsync<T>(request.RestRequest, cancellationToken);

            return response;
        }

        protected Task<RestResponse> ExecuteAsync(BaseRequest request)
            => ExecuteAsync(request, CancellationToken.None);

        protected async Task<RestResponse> ExecuteAsync(BaseRequest request, CancellationToken cancellationToken)
        {
            request = TransformHeaders(request);
            var response = await restClient.ExecuteAsync(request.RestRequest, cancellationToken);

            return response;
        }

        protected virtual BaseRequest TransformHeaders(BaseRequest request)
        {
            return request;
        }
    }
}
