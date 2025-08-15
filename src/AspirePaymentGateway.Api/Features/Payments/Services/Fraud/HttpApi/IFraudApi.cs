using Refit;

namespace AspirePaymentGateway.Api.Features.Payments.Services.Fraud.HttpApi;

#if KEYCLOAK
[Headers("Authorization: Bearer")]
#endif 
public interface IFraudApi
{
    [Post("/screening")]
    Task<Contracts.ScreeningResponse> DoScreeningAsync(Contracts.ScreeningRequest request, CancellationToken cancellationToken);
}
