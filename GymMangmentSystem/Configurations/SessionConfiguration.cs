using GymMangmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangmentSystem.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(S => S.GreatedAT).HasDefaultValueSql("GETDATE()");

            builder.ToTable(x =>

            {


                x.HasCheckConstraint("ck_CapacityConstraint", "Capacity BETWEEN 1 and 25 ");

                x.HasCheckConstraint("ck_startEndDateConstraint", " EndDate > StartDate ");


            });



           builder.HasOne (S => S.Trainer)
                .WithMany (T => T.Session)
                .HasForeignKey(S => S.TrainerId)
                .OnDelete (DeleteBehavior.Restrict);


        }
    }
}
