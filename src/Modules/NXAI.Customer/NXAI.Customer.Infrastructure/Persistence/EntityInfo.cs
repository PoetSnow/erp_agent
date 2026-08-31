using Microsoft.EntityFrameworkCore;
using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Aggregates.Tenant;
using NXAI.Infra.Repository.EfCore;
using System.Reflection;

namespace NXAI.Customer.Infrastructure.Persistence;

public class EntityInfo : AbstractEntityInfo
{
    protected override List<Assembly> GetEntityAssemblies() =>
        [typeof(RegulationStrategy).Assembly, GetType().Assembly];

    protected override void SetTableName(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CustomerProfile>().ToTable("md_customer");
        modelBuilder.Entity<MedicalDict>().ToTable("reg_medical_dict");
        modelBuilder.Entity<MedicalDictItem>().ToTable("reg_medical_dict_item");
        modelBuilder.Entity<RegulationOutputChannel>().ToTable("reg_output_channel");
        modelBuilder.Entity<DiagnosisMatchDimension>().ToTable("reg_diagnosis_match_dimension");
        modelBuilder.Entity<DiagnosisMatchDimensionItem>().ToTable("reg_diagnosis_match_dimension_item");
        modelBuilder.Entity<RegulationStrategy>().ToTable("reg_strategy");
        modelBuilder.Entity<RegulationMatchRule>().ToTable("reg_match_rule");
        modelBuilder.Entity<RegulationRuleOutput>().ToTable("reg_rule_output");

        modelBuilder.Entity<RegulationEntitlementSku>().ToTable("reg_entitlement_sku");
        modelBuilder.Entity<RegulationEntitlementOrder>().ToTable("reg_entitlement_order");
        modelBuilder.Entity<RegulationEntitlementOrderLine>().ToTable("reg_entitlement_order_line");
        modelBuilder.Entity<RegulationEntitlementGrant>().ToTable("reg_entitlement_grant");
        modelBuilder.Entity<RegulationEntitlementPlatformConfig>().ToTable("reg_entitlement_platform_config");

        modelBuilder.Entity<LlmProfile>().ToTable("reg_llm_profile");
        modelBuilder.Entity<LlmPlatformConfig>().ToTable("reg_llm_platform_config");
        modelBuilder.Entity<LlmCustomerBinding>().ToTable("reg_llm_customer_binding");
        modelBuilder.Entity<LlmPrompt>().ToTable("reg_llm_prompt");
        modelBuilder.Entity<LlmPromptCustomerBinding>().ToTable("reg_llm_prompt_customer_binding");

        modelBuilder.Entity<CustomerPrivateDeploy>(entity =>
        {
            entity.ToTable("md_customer_private_deploy");
            entity.Property(x => x.Id).HasColumnName("customerid");
        });

        modelBuilder.Entity<CustomerApiKey>().ToTable("md_customer_api_key");
        modelBuilder.Entity<CustomerApiCallLog>().ToTable("md_customer_api_call_log");
        modelBuilder.Entity<CustomerBillingMode>().ToTable("md_customer_billing_mode");
        modelBuilder.Entity<CustomerBillingAccount>(entity =>
        {
            entity.ToTable("md_customer_billing_account");
            entity.Property(x => x.Id).HasColumnName("customerid");
        });
        modelBuilder.Entity<CustomerBalanceTransaction>().ToTable("md_customer_balance_transaction");
        modelBuilder.Entity<CustomerAccount>().ToTable("md_customer_account");

        modelBuilder.Entity<TenantRuntimeConfig>().ToTable("tn_runtime_config");
        modelBuilder.Entity<TenantAlgorithmSnapshot>().ToTable("tn_algorithm_snapshot");
        modelBuilder.Entity<TenantRegulationPublishOutbox>().ToTable("tn_regulation_publish_outbox");
    }
}
