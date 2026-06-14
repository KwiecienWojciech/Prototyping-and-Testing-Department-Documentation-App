using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Infrastructure.Persistence.Configurations
{
    internal class TestingLearningCardConfiguration : IEntityTypeConfiguration<TestingLearningCard>
    {
        public void Configure(EntityTypeBuilder<TestingLearningCard> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Id)
                   .IsRequired();

            builder.Property(t => t.CardCreator)
                   .HasMaxLength(200);

            builder.Property(t => t.CardName)
                   .HasMaxLength(200);

            builder.Property(t => t.TestCardHypothesis)
                   .HasMaxLength(1000);

            builder.Property(t => t.TestCardTest)
                   .HasMaxLength(1000);

            builder.Property(t => t.TestCardMetric)
                   .HasMaxLength(1000);

            builder.Property(t => t.TestCardCriteria)
                   .HasMaxLength(1000);

            builder.Property(t => t.LearningCardHypothesis)
                   .HasMaxLength(1000);

            builder.Property(t => t.LearningCardObservation)
                   .HasMaxLength(1000);

            builder.Property(t => t.LearningCardLearning)
                   .HasMaxLength(1000);

            builder.Property(t => t.LearningCardDecision)
                   .HasMaxLength(1000);

        }
    }
}
