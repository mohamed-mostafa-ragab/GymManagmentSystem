using GymManagmentDAL.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagmentDAL.Data.Configurations
{
    internal class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(tb => tb.HasCheckConstraint("CheckEndTime", "EndDate > StartDate"));
            builder.ToTable(tb => tb.HasCheckConstraint("CheckCapcity", "Capacity Between 1 and 25"));
            builder.HasOne(x => x.Category)
                .WithMany(c => c.Sessions)
                .HasForeignKey(s => s.CategoryId);

            builder.HasOne(x => x.Trainer)
                .WithMany(t => t.Sessions)
                .HasForeignKey(s => s.TrainerId);
        }

    }
}
