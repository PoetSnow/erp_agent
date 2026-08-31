using NXAI.Devices.Domain.Aggregates;
using NXAI.Infra.Repository.EfCore;
using Microsoft.EntityFrameworkCore;

namespace NXAI.Devices.Infrastructure.Persistence;

public class EntityInfo : AbstractEntityInfo
{
    protected override List<Assembly> GetEntityAssemblies() =>
        [typeof(Device).Assembly, GetType().Assembly];

    protected override void SetTableName(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Device>().ToTable("dev_device");
        modelBuilder.Entity<TongueDiagnosis>().ToTable("dx_tongue_diagnosis");
        modelBuilder.Entity<FaceDiagnosis>().ToTable("dx_face_diagnosis");
        modelBuilder.Entity<FaceDiagnosisSubject>().ToTable("dx_face_diagnosis_subject");
        modelBuilder.Entity<PulseDiagnosis>().ToTable("dx_pulse_diagnosis");
        modelBuilder.Entity<DiagnosisRoute>(entity =>
        {
            entity.ToTable("dx_diagnosis_route");
            entity.Property(x => x.Id).HasColumnName("routeid");
        });
        modelBuilder.Entity<Patient>().ToTable("dev_patient");
    }
}
