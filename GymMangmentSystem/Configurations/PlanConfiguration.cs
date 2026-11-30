using GymMangmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangmentSystem.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(P => P.GreatedAT).HasDefaultValueSql("GETDATE()");

            builder.ToTable(X =>
            {
               X.HasCheckConstraint("CK_DurationConstraint", "[DurationDays] BETWEEN 1 AND 365");
             });

        }
    }
}
