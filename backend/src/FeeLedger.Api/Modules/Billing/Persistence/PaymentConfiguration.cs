using FeeLedger.Api.Modules.Billing.Domain;
using FeeLedger.Api.Modules.Enrollment.Domain;
using FeeLedger.Api.Modules.Organization.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FeeLedger.Api.Modules.Billing.Persistence;

public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("payments", table => table.HasCheckConstraint("ck_payments_amount", "amount > 0"));
        builder.Property(p => p.ReceiptNo).HasMaxLength(10).IsFixedLength();
        builder.Property(p => p.IdempotencyKey).HasMaxLength(Payment.IdempotencyKeyMaxLength);

        builder.HasOne<Student>().WithMany().HasForeignKey(p => p.StudentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(p => p.BranchId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => p.ReceiptNo).IsUnique();
        builder.HasIndex(p => p.IdempotencyKey).IsUnique();
        builder.HasIndex(p => p.StudentId);
        builder.HasIndex(p => new { p.BranchId, p.ReceivedAt });
    }
}
