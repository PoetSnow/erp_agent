using System.Collections.Concurrent;
using NXAI.Agent.Application.Abstractions;
using NXAI.Agent.Application.Models;

namespace NXAI.Agent.Application.Services;

/// <summary>MVP 内存会话；后续可换 EF/Redis。</summary>
public sealed class InMemoryAgentSessionStore : IAgentSessionStore
{
    private readonly ConcurrentDictionary<string, AgentSession> _sessions = new(StringComparer.Ordinal);

    /// <inheritdoc />
    public Task<AgentSession> GetOrCreateAsync(string? sessionId, string? userId, CancellationToken ct = default)
    {
        if (!string.IsNullOrWhiteSpace(sessionId) && _sessions.TryGetValue(sessionId, out var existing))
        {
            existing.UserId ??= userId;
            return Task.FromResult(existing);
        }

        var session = new AgentSession
        {
            Id = string.IsNullOrWhiteSpace(sessionId) ? Guid.NewGuid().ToString("N") : sessionId.Trim(),
            UserId = userId
        };
        _sessions[session.Id] = session;
        return Task.FromResult(session);
    }

    /// <inheritdoc />
    public Task SaveAsync(AgentSession session, CancellationToken ct = default)
    {
        session.UpdatedAt = DateTimeOffset.UtcNow;
        _sessions[session.Id] = session;
        return Task.CompletedTask;
    }
}

/// <summary>联调用内存审计；生产由 <see cref="PgAgentAuditStore"/> 落库。</summary>
public sealed class InMemoryAgentAuditStore : IAgentAuditStore
{
    private readonly ConcurrentDictionary<string, List<AgentAuditRecord>> _bySession = new(StringComparer.Ordinal);

    /// <inheritdoc />
    public Task AppendAsync(AgentAuditRecord record, CancellationToken ct = default)
    {
        var list = _bySession.GetOrAdd(record.SessionId, _ => []);
        lock (list)
        {
            list.Add(record);
        }
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<AgentAuditRecord>> ListBySessionAsync(string sessionId, CancellationToken ct = default)
    {
        if (!_bySession.TryGetValue(sessionId, out var list))
        {
            return Task.FromResult<IReadOnlyList<AgentAuditRecord>>([]);
        }

        lock (list)
        {
            return Task.FromResult<IReadOnlyList<AgentAuditRecord>>(list.ToList());
        }
    }
}
