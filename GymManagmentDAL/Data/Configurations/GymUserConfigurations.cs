using GymManagmentDAL.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagmentDAL.Data.Configurations
{
    internal class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(x => x.Email)
                .HasColumnType("varchar")
                .HasMaxLength(100);

            builder.Property(x => x.Phone)
                .HasColumnType("varchar")
                .HasMaxLength(11);

            builder.ToTable(tb =>
            tb.HasCheckConstraint("CheckEmail", "Email Like '_%@_%._%'")
            );
            builder.ToTable(tb =>
            tb.HasCheckConstraint("CheckPhone", "Phone Like '01_________' and Phone Not Like'%[^0-9]%' ")
            );

            builder.HasIndex(x => x.Phone).IsUnique();
            builder.HasIndex(x => x.Email).IsUnique();

            //Address
            builder.OwnsOne(x => x.Address, AddBuilder =>
            {
                AddBuilder.Property(x => x.Street).HasColumnType("varchar")
                .HasColumnName("Street")
                .HasMaxLength(30);
                AddBuilder.Property(x => x.City).HasColumnType("varchar")
                .HasColumnName("City")
                .HasMaxLength(30);

                AddBuilder.Property(x => x.BuildingNumber)
                .HasColumnName("BuildingNumber");

            });

        }
    }
}
