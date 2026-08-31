using NXAI.Shared.WebApi.Registrar;

namespace NXAI.AI.Integration.Host;

public sealed class MiddlewareRegistrar(WebApplication app) : AbstractWebApiMiddlewareRegistrar(app)
{
    public override void UseNXAI() => UseWebApiDefault();
}
