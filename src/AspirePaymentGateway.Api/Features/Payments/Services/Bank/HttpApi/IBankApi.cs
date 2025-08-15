using Refit;

namespace AspirePaymentGateway.Api.Features.Payments.Services.Bank.HttpApi;

#if KEYCLOAK
[Headers("Authorization: Bearer")]
#endif
public interface IBankApi
{
    [Post("/authorisation")]
    Task<Contracts.AuthorisationResponse> AuthoriseAsync(Contracts.AuthorisationRequest request, CancellationToken cancellationToken);
}
