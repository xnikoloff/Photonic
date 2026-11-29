using Photonic.Domain.Entities;

namespace Photonic.Services.DTOs.HomePage
{
    public class HomePageDTO
    {
        public string? Photo { get; set; }
        public IEnumerable<Article>? Articles { get; set; }
        public IEnumerable<Testimony>? Testimonies { get; set; }
    }
}
