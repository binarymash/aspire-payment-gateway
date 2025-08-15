#if AWS
using AspirePaymentGateway.AppHost.Aws;
#endif

#if AZURE
using AspirePaymentGateway.AppHost.Azure;
#endif

var builder = DistributedApplication.CreateBuilder(args);

#if AWS
(var awsConfig, var dynamoDb) = builder.AddAwsResources();
#endif

#if AZURE
var paymentsCosmosContainer = builder.AddAzureResources();
#endif

#if KEYCLOAK
var keycloakUser = builder.AddParameter("keycloak-admin-username");
var keycloakPassword = builder.AddParameter("keycloak-admin-password", secret: true);
var keycloak = builder.AddKeycloak("keycloak", port: 8080, adminUsername: keycloakUser, adminPassword: keycloakPassword)
    .WithDataVolume()
    .WithRealmImport("./keycloak/realms")
    .WithExternalHttpEndpoints();

keycloakUser.WithParentRelationship(keycloak);
keycloakPassword.WithParentRelationship(keycloak);
#endif

var fraudApi = builder.AddProject<Projects.AspirePaymentGateway_FraudApi>("fraud-api")
#if KEYCLOAK
    .WithReference(keycloak)
    .WaitFor(keycloak)
#endif
    ;

var mockBank = builder.AddProject<Projects.AspirePaymentGateway_MockBankApi>("mock-bank-api")
#if KEYCLOAK
    .WithReference(keycloak)
    .WaitFor(keycloak)
#endif
    .WithReplicas(3)
    ;

builder.AddProject<Projects.AspirePaymentGateway_Api>("payment-gateway")
#if AWS
    .WithAwsDependencies(awsConfig, dynamoDb)
#endif
#if AZURE
    .WithAzureDependencies(paymentsCosmosContainer)
#endif
    .WithReference(mockBank)
    .WithReference(fraudApi)
#if KEYCLOAK
    .WithReference(keycloak)
    .WaitFor(keycloak)
#endif
    ;

await builder.Build().RunAsync();