using Duende.Bff;
using Duende.Bff.Yarp;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services
    .AddBff()
    .ConfigureOpenIdConnect(options =>
    {
        // Adressen til Identity kommer fra Aspire (WithReference(identity))
        options.Authority = builder.Configuration["services:identity:https:0"];

        // Klient-id og hemmelighet samsvarer med det satt i Puls.Identity/Config.cs
        options.ClientId = "puls.bff";
        options.ClientSecret = "puls-bff-secret";

        // Authorization code-flyten (GrantTypes.Code i Config.cs)
        options.ResponseType = "code";
        options.ResponseMode = "query";

        // Hent navn o.l. fra Identity, og ta vare på tokenene så de kan sendes videre til Api-et
        options.GetClaimsFromUserInfoEndpoint = true;
        options.SaveTokens = true;

        // Behold claim-navnene fra Identity as-is ("name", "sub"..)
        options.MapInboundClaims = false;

        // Scopene må være med i AllowedScopes for "puls.bff" i Puls.Identity/Config.cs
        options.Scope.Clear();
        options.Scope.Add("openid");
        options.Scope.Add("profile");
        options.Scope.Add("puls.api");
        options.Scope.Add("offline_access"); // Gir refresh token (AllowOfflineAccess i Config.cs)
    })
    .ConfigureCookies(options =>
    {
        // __Host- krever https og at cookien bare gjelder dette domenet
        options.Cookie.Name = "__Host-puls";
        options.Cookie.SameSite = SameSiteMode.Strict;
    });

builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddServiceDiscoveryDestinationResolver()
    .AddBffExtensions();

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseBff();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapReverseProxy(proxyApp =>
{
    // Avvis kall uten X-CSRF-headeren på ruter som krever det
    proxyApp.UseAntiforgeryCheck();
});
app.MapFallbackToFile("index.html");

app.Run();
