using System.Net.Http.Headers;

namespace Cart.Api.Clients
{
    public sealed class ForwardUserTokenHandler(IHttpContextAccessor httpContextAccessor) : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var authorization = httpContextAccessor.HttpContext?
                    .Request.Headers.Authorization.ToString();

            if (!string.IsNullOrWhiteSpace(authorization) &&
                AuthenticationHeaderValue.TryParse(authorization,out var token))
            {
                request.Headers.Authorization = token;
            }

            return base.SendAsync(request, cancellationToken);
        }
    }
}
