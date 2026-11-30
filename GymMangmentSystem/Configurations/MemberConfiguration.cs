using GymMangmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangmentSystem.Configurations
{
    public class MemberConfiguration :GymUserConfiguration<Member> ,IEntityTypeConfiguration<Member>
    {
        public  new void  Configure(EntityTypeBuilder<Member> builder)
        {
            base.Configure(builder);
            builder.Property(m => m.GreatedAT).HasColumnName("JoinDate") .HasDefaultValueSql("GETDATE()");

        }
    }
}
