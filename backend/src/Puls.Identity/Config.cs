using Duende.IdentityServer.Models;

namespace Puls.Identity;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new IdentityResource[]
        {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
        };

    public static IEnumerable<ApiScope> ApiScopes =>
        new ApiScope[]
        {
            new ApiScope("puls.api", "Puls API")
        };

    public static IEnumerable<Client> Clients =>
        new Client[]
        {
            // BFFen: innlogging med authorization code + PKCE
            new Client
            {
                ClientId = "puls.bff",
                ClientSecrets = { new Secret("puls-bff-secret".Sha256()) },

                AllowedGrantTypes = GrantTypes.Code,

                RedirectUris = { "https://localhost:5003/signin-oidc" },
                FrontChannelLogoutUri = "https://localhost:5003/signout-oidc",
                PostLogoutRedirectUris = { "https://localhost:5003/signout-callback-oidc" },

                AllowOfflineAccess = true,
                AllowedScopes = { "openid", "profile", "puls.api" }
            }
        };
}
