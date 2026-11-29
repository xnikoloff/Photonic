using Photonic.Services.DTOs.Articles;

namespace Photonic.Services.Facades.Interfaces
{
    public interface IBlogServiceFacade
    {
        Task<bool> Create(CreateArticleDTO dto);
    }
}
