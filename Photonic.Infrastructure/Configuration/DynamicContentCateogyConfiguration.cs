using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Photonic.Domain.Entities;

namespace Photonic.Infrastructure.Configuration
{
    public class ArticleCateogyConfiguration : ConfigurationBase<ArticleCategory>
    {
        public override void Configure(EntityTypeBuilder<ArticleCategory> builder)
        {
            builder.HasData(
                new ArticleCategory
                {
                    Id = Guid.NewGuid(),
                    Name = "Технологии",
                    CreatedOn = DateTime.UtcNow,
                },

                new ArticleCategory
                {
                    Id = Guid.NewGuid(),
                    Name = "Фототехника",
                    CreatedOn = DateTime.UtcNow,
                },

                new ArticleCategory
                {
                    Id = Guid.NewGuid(),
                    Name = "Образователни",
                    CreatedOn = DateTime.UtcNow,
                }
            );
        }
    }
}
