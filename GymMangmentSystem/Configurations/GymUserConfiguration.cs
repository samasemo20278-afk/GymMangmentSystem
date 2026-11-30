using GymMangmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangmentSystem.Configurations
{
    public class GymUserConfiguration<TUser> : IEntityTypeConfiguration<TUser> where TUser : GymUser
    {
        public void Configure(EntityTypeBuilder<TUser> builder)
        {
            builder.Property(U => U.Name)
                .HasColumnType("varchar(50)");



            builder.Property(U => U.Email)
                .HasColumnType("varchar(100)");


            builder.Property(U => U.Phone)
                .HasColumnType("varchar(11)");

            builder.ComplexProperty(U => U.Address);

            builder.HasIndex(U => U.Email).IsUnique();

            builder.HasIndex(U => U.Phone).IsUnique();


            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_EmailConstraint", "[Email] LIKE '_%@_%._%'");
                t.HasCheckConstraint("CK_PhoneConstraint", "LEN([Phone]) = 11 AND " + "([Phone] LIKE '010%' OR " + "[Phone] LIKE '011%' OR " + "[Phone] LIKE '012%' OR " + "[Phone] LIKE '015%')");
            });
        }
    }
}


