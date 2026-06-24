using Duende.IdentityServer;
using Duende.IdentityServer.Models;
using IdentityModel;

namespace IdentityServer
{
    public static class Config
    {
        public static IEnumerable<IdentityResource> IdentityResources =>
       new IdentityResource[]
       {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
                     new IdentityResources.Email()
       };

        public static IEnumerable<ApiScope> ApiScopes =>
            new ApiScope[]
            {
            new ApiScope("weatherapi.read"),
            new ApiScope("weatherapi.write"),
            new ApiScope("toplantimvc.read"),
            new ApiScope("toplantimvc.write"),
            new ApiScope("toplantimvc.delete"),
            new ApiScope("toplantimvc.update"),
            };

        public static IEnumerable<ApiResource> ApiResources => new[]
        {
        new ApiResource("toplantimvc")
        {
            Scopes = new List<string> { "toplantimvc.read", "toplantimvc.write", "toplantimvc.delete", "toplantimvc.update"},
            ApiSecrets = new List<Secret> {new Secret("ScopeSecret".Sha256())},
            UserClaims = new List<string> {"role", JwtClaimTypes.Email }
        }
    };

        public static IEnumerable<Client> Clients =>
            new Client[]
            {
            // m2m client credentials flow client
            new Client
            {
                ClientId = "m2m.client",
                ClientName = "Client Credentials Client",

                AllowedGrantTypes = GrantTypes.ClientCredentials,

                ClientSecrets = { new Secret("511536EF-F270-4058-80CA-1C89C192F69A".Sha256()) },
                AllowedScopes = {"weatherapi.read", "weatherapi.write"}
            },

            // interactive client using code flow + pkce
            new Client
            {
                ClientId = "toplantimvc.client",
                ClientSecrets = { new Secret("49C1A7E1-0C79-4A89-A3D6-A37998FB86B0".Sha256()) },

                AllowedGrantTypes = GrantTypes.Code,

                RedirectUris = { "http://localhost:5001/signin-oidc" },
                FrontChannelLogoutUri = "http://localhost:5001/signout-oidc",
                PostLogoutRedirectUris = { "http://localhost:5001/signout-callback-oidc" },

                AllowOfflineAccess = true,
                                  AllowedScopes = { "toplantimvc.update","toplantimvc.delete","toplantimvc.write","toplantimvc.read",
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        IdentityServerConstants.StandardScopes.Email,
                        JwtClaimTypes.Role
                    },
                //AllowedScopes = { "openid", "profile", "toplantimvc.update","toplantimvc.delete","toplantimvc.write","toplantimvc.read"},
                 //AlwaysIncludeUserClaimsInIdToken = false,
                //RequireConsent = true
            },
            };
    }
}
