using NXAI.Shared.WebApi.Middleware;
using NXAI.Shared.WebApi.Registrar;

namespace NXAI.Host.API;

public sealed class MiddlewareRegistrar(WebApplication app) : AbstractWebApiMiddlewareRegistrar(app)
{
    public override void UseNXAI() => UseWebApiDefault(beforeAuthentication: builder => builder.UseInternalApiKeyAuth());
}
