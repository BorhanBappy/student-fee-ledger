using FeeLedger.Api.Modules.Billing.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FeeLedger.Api.Modules.Billing.Persistence;

public sealed class ReversalConfiguration : IEntityTypeConfiguration<Reversal>
{
    public void Configure(EntityTypeBuilder<Reversal> builder)
    {
        builder.ToTable("reversals");
        builder.Property(r => r.Reason).HasMaxLength(Reversal.ReasonMaxLength);
        builder.HasOne<Payment>().WithMany().HasForeignKey(r => r.PaymentId).OnDelete(DeleteBehavior.Restrict);

        // A payment can be reversed only once, whatever the application does.
        builder.HasIndex(r => r.PaymentId).IsUnique();
        builder.HasIndex(r => r.ReversedAt);
    }
}
