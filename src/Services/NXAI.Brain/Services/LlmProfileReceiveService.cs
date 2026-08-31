using Microsoft.Extensions.Logging;
using NXAI.Brain.Application.Contracts;
using NXAI.Brain.Application.Repositories;

namespace NXAI.Brain.Application.Services;

/// <summary>接收 Console 推送的 LLM 模型目录。</summary>
public sealed class LlmProfileReceiveService(
    IConfigStoreRepository repository,
    ILogger<LlmProfileReceiveService> logger)
{
    public async Task<(ConfigReceiveResponseDto Response, int HttpStatus)> UpsertAsync(
        LlmProfileUpsertDto input,
        string sourceHost,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(input.Code))
        {
            return (new ConfigReceiveResponseDto
            {
                Status = "rejected",
                Message = "code 不能为空",
            }, 400);
        }

        if (string.IsNullOrWhiteSpace(input.Name))
        {
            return (new ConfigReceiveResponseDto
            {
                Status = "rejected",
                Message = "name 不能为空",
            }, 400);
        }

        await repository.UpsertLlmProfileAsync(input, sourceHost, cancellationToken);

        logger.LogInformation(
            "Upserted llm profile Code={Code} Enabled={Enabled} IsDefault={IsDefault}",
            input.Code,
            input.Enabled,
            input.IsDefault);

        return (new ConfigReceiveResponseDto
        {
            Status = "accepted",
            SnapshotId = input.Code,
            Message = "LLM Profile 已同步",
        }, 200);
    }
}
