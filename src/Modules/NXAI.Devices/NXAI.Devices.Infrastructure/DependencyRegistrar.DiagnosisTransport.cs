using Microsoft.Extensions.DependencyInjection.Extensions;
using NXAI.Customer.Application.Contracts.Interfaces;
using NXAI.Devices.Application.Contracts.Options;
using NXAI.Devices.Domain.Ports;
using NXAI.Devices.Infrastructure.Gateways;
using NXAI.Devices.Infrastructure.Readers;

namespace NXAI.Devices.Infrastructure;

public sealed partial class DependencyRegistrar
{
    partial void RegisterDiagnosisTransport()
    {
        services.Configure<DiagnosisTransportOptions>(configuration.GetSection(DiagnosisTransportOptions.SectionName));
        var transport = configuration.GetSection(DiagnosisTransportOptions.SectionName).Get<DiagnosisTransportOptions>()
                        ?? new DiagnosisTransportOptions();

        if (transport.UseHttp)
        {
            services.AddHttpClient(nameof(DiagnosisAnalyzeHttpGateway));
            services.TryAddScoped<IDiagnosisAnalyzeGateway, DiagnosisAnalyzeHttpGateway>();
            services.TryAddScoped<ITongueDiagnosisAlgorithmReader, TenantTongueDiagnosisAlgorithmReader>();
            services.TryAddScoped<IFaceDiagnosisAlgorithmReader, TenantFaceDiagnosisAlgorithmReader>();
            services.TryAddScoped<IPulseDiagnosisAlgorithmReader, TenantPulseDiagnosisAlgorithmReader>();
        }
        else
        {
            services.TryAddScoped<IDiagnosisAnalyzeGateway, DiagnosisAnalyzeCapGateway>();
            services.TryAddScoped<ITongueDiagnosisAlgorithmReader, TongueDiagnosisAlgorithmReader>();
            services.TryAddScoped<IFaceDiagnosisAlgorithmReader, FaceDiagnosisAlgorithmReader>();
            services.TryAddScoped<IPulseDiagnosisAlgorithmReader, PulseDiagnosisAlgorithmReader>();
        }
    }
}
