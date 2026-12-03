using Microsoft.Extensions.DependencyInjection;
using Photonic.Services.Common;
using Photonic.Services.Facades.Common.Implementations;
using Photonic.Services.Facades.Common.Interfaces;
using Photonic.Services.Facades.Implementations;
using Photonic.Services.Facades.Interfaces;
using Photonic.Services.Implementations;
using Photonic.Services.Interfaces;

namespace Photonic.Services
{
    public static class DependancyInjection
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddTransient<IPhotoService, PhotoService>();
            services.AddTransient<IGalleryService, GalleryService>();
            services.AddTransient<IPhotoResizer, PhotoResizer>();
            services.AddTransient<IOrderService, OrderService>();
            services.AddTransient<ICategoryService, CategoryService>();
            services.AddTransient<IHomeService, HomeService>();
            services.AddTransient<IPhotoTagService, PhotoTagService>();
            services.AddTransient<IPhotoShootService, PhotoShootService>();
            services.AddTransient<IFileService, FileService>();
            services.AddTransient<IEmailService, EmailService>();
            services.AddTransient<ICalendarService, CalendarService>();
            services.AddTransient<ISettlementService, SettlementService>();
            services.AddTransient<IWeatherService, WeatherService>();
            services.AddTransient<ICalculationsService, CalculationsService>();
            services.AddTransient<IBlogService, BlogService>();
            services.AddTransient<ICommonServices, CommonServices>();
            services.AddTransient<IPlaceService, PlaceService>();
            services.AddTransient<IAdministrationService, AdministrationService>();
            services.AddTransient<ITestimonyService, TestimonyService>();
            services.AddTransient<IAnnouncementService, AnnouncementService>();
            services.AddTransient<IGiftCardService, GiftCardService>();
            services.AddTransient<IPhotoshootFacade, PhotoshootFacade>();
            services.AddTransient<IPhotoFacade, PhotoFacade>();
            services.AddTransient<IGiftCardFacade, GiftCardFacade>();
            services.AddTransient<IBlogServiceFacade, BlogServiceFacade>();
            services.AddTransient<IHomeFacade, HomeFacade>();
            services.AddTransient<IPdfService, PdfService>();
            services.AddTransient<IUserHandler, UserHandler>();
            services.AddTransient<IEmailHandler, EmailHandler>();

            return services;
        }
    }
}
