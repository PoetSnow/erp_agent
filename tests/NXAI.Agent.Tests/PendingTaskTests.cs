using NXAI.Agent.Application.Models;
using NXAI.Agent.Application.Options;
using NXAI.Agent.Application.Runtime.Pending;
using Xunit;

namespace NXAI.Agent.Tests;

public sealed class PendingTaskClassifierTests
{
    private static AgentSession NewSession() =>
        new() { Id = Guid.NewGuid().ToString("N") };

    [Fact]
    public void Classify_Affirm_OnAwaitConfirm()
    {
        var session = NewSession();
        PendingTaskSnapshot.ArmPurchaseAfterLowStock(session);
        var kind = PendingTaskClassifier.Classify(session, "确认");
        Assert.Equal(PendingTaskReplyKind.Affirm, kind);
    }

    [Fact]
    public void Classify_ShortGarbage_NotAffirm_OnAwaitConfirm()
    {
        var session = NewSession();
        PendingTaskSnapshot.ArmPurchaseAfterLowStock(session);
        // 任意短句不再默认 Affirm
        var kind = PendingTaskClassifier.Classify(session, "明天再说吧");
        Assert.Equal(PendingTaskReplyKind.Unrelated, kind);
    }

    [Fact]
    public void Classify_ProvideSlots_DoesNotNeedAffirmWords()
    {
        var session = NewSession();
        PendingTaskSnapshot.ArmAwaitSupplierPrice(session);
        var kind = PendingTaskClassifier.Classify(session, "供应商Id=123 单价=5.5");
        Assert.Equal(PendingTaskReplyKind.ProvideSlots, kind);
        Assert.Equal("123", session.Slots["supplierId"]);
        Assert.Equal("5.5", session.Slots["unitPrice"]);
    }

    [Fact]
    public void Classify_SelectOption_ByIndex()
    {
        var session = NewSession();
        PendingTaskSnapshot.ArmAwaitSupplierPrice(session);
        PendingTaskSnapshot.SaveSupplierCandidates(session,
        [
            new PendingTaskSnapshot.SupplierCandidate
            {
                SupplierId = "11",
                SupplierName = "甲",
                UnitPrice = "1"
            },
            new PendingTaskSnapshot.SupplierCandidate
            {
                SupplierId = "22",
                SupplierName = "乙",
                UnitPrice = "2"
            }
        ]);

        var kind = PendingTaskClassifier.Classify(session, "2");
        Assert.Equal(PendingTaskReplyKind.SelectOption, kind);
        Assert.Equal("22", session.Slots["supplierId"]);
        Assert.Equal("2", session.Slots["unitPrice"]);
    }

    [Fact]
    public void Cancel_ClearsPurchaseSlots_KeepsProductId()
    {
        var session = NewSession();
        session.Slots["productId"] = "999";
        session.Slots["supplierId"] = "1";
        PendingTaskSnapshot.ArmPurchaseAfterLowStock(session);
        PendingTaskSnapshot.ClearPurchase(session);
        Assert.False(PendingTaskSnapshot.HasPending(session));
        Assert.Equal("999", session.Slots["productId"]);
        Assert.False(session.Slots.ContainsKey("supplierId"));
    }
}

public sealed class PurchaseCreatePendingHandlerTests
{
    private static List<AgentCapabilityDefinition> Caps() =>
    [
        new() { Code = "purchase.price.compare", Enabled = true, Name = "比价" },
        new() { Code = "purchase.order.create.product", Enabled = true, Name = "建单" }
    ];

    private static AgentSession ReadySession()
    {
        var session = new AgentSession { Id = Guid.NewGuid().ToString("N") };
        session.Slots["productId"] = "812970658505989";
        session.Slots["uomId"] = "812966865941765";
        session.Slots["purchaseQuantity"] = "10";
        session.Slots["_resolved_product"] = "充电器";
        PendingTaskSnapshot.ArmPurchaseAfterLowStock(session);
        return session;
    }

    [Fact]
    public void Affirm_OnAwaitConfirm_CallsPriceCompare_NotCreate()
    {
        var handler = new PurchaseCreatePendingHandler();
        var session = ReadySession();
        Assert.True(handler.TryPlan(session, PendingTaskReplyKind.Affirm, Caps(), out var decision));
        Assert.Equal("call_tool", decision.Action);
        Assert.Equal("purchase.price.compare", decision.Tool);
    }

    [Fact]
    public void ProvideSlots_WhenReady_GoesToFinalConfirm_NotCreate()
    {
        var handler = new PurchaseCreatePendingHandler();
        var session = ReadySession();
        PendingTaskSnapshot.ArmAwaitSupplierPrice(session);
        session.Slots["supplierId"] = "1";
        session.Slots["unitPrice"] = "5";

        Assert.True(handler.TryPlan(session, PendingTaskReplyKind.ProvideSlots, Caps(), out var decision));
        Assert.Equal("clarify", decision.Action);
        Assert.Equal(PendingTaskKinds.StepAwaitFinalConfirm, PendingTaskSnapshot.GetStep(session));
        Assert.False(PendingTaskSnapshot.IsWriteConfirmed(session));
        Assert.DoesNotContain("purchase.order.create", decision.Tool ?? "");
    }

    [Fact]
    public void Affirm_OnFinalConfirm_CreatesOrder()
    {
        var handler = new PurchaseCreatePendingHandler();
        var session = ReadySession();
        session.Slots["supplierId"] = "1";
        session.Slots["unitPrice"] = "5";
        PendingTaskSnapshot.ArmAwaitFinalConfirm(session);

        Assert.True(handler.TryPlan(session, PendingTaskReplyKind.Affirm, Caps(), out var decision));
        Assert.Equal("call_tool", decision.Action);
        Assert.Equal("purchase.order.create.product", decision.Tool);
        Assert.True(PendingTaskSnapshot.IsWriteConfirmed(session));
        Assert.True(decision.Arguments.ContainsKey("idempotencyKey"));
    }

    [Fact]
    public void IdempotencyKeys_StableAcrossEnsure()
    {
        var session = ReadySession();
        PendingTaskSnapshot.EnsureIdempotencyKeys(session);
        var a = session.Slots[PendingTaskKinds.SlotIdempotencyKey];
        PendingTaskSnapshot.EnsureIdempotencyKeys(session);
        var b = session.Slots[PendingTaskKinds.SlotIdempotencyKey];
        Assert.Equal(a, b);
    }
}
