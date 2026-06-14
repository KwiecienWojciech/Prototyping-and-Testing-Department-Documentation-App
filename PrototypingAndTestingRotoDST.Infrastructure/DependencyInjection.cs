using Microsoft.Extensions.DependencyInjection;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Pdf;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Services;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Infrastructure.Services;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Infrastructure.Services.Prototypes;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Logs;
using PrototypingAndTestingRotoDST.Infrastructure.Services.Logs;


namespace YourProject.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddProjectServices(this IServiceCollection services)
        {
            // --- Custom Services ---
            services.AddScoped<ITestOrderService, TestOrderService>();
            services.AddScoped<IObservationService, ObservationService>();
            services.AddScoped<IAttachmentService, AttachmentService>();
            services.AddScoped<IObservationAttachmentService, PrototypingAndTestingRotoDST.Infrastructure.Services.ObservationAttachmentService>();
            services.AddScoped<ITestOrderPdfGenerator, TestOrderPdfGeneratorService>();
            services.AddScoped<ITestOrderReportService, TestOrderReportService>();
            services.AddScoped<IResponsiblePeopleService, ResponsiblePeopleService>();
            services.AddScoped<IRiskService, RiskService>();
            services.AddScoped<IOwnerService, OwnerService>();
            services.AddScoped<IUserAccountService, UserAccountService>();
            services.AddScoped<IQrCodeService, QrCodeService>();
            services.AddScoped<IFmeaService, FmeaService>();
            services.AddScoped<IFmeaAttachmentService, FmeaAttachmentService>();
            services.AddScoped<IFmeaLinkService, FmeaLinkService>();
            services.AddScoped<IPrototypeOrdersService, PrototypeOrdersService>();
            services.AddScoped<ITestingLearningCardService, TestingLearningCardService>();
            services.AddScoped<IPrototypeRevisionService, PrototypeRevisionService>();
            services.AddScoped<IPrototypeGeneralObservationService, PrototypeGeneralObservationService>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<IPrototypeGeneralObservationAttachmentService, PrototypeGeneralObservationAttachmentService>();
            services.AddScoped<IPrototypeManufacturingAttachmentsService, PrototypeManufacturingAttachmentsService>();
            services.AddScoped<IPrototypeProcessQualityAttachmentsService, PrototypeProcessQualityAttachmentsService>();
            services.AddScoped<IPrototypeProductQualityAttachmentsService, PrototypeProductQualityAttachmentsService>();
            services.AddScoped<IPrototypeTestingCenterAttachmentsService, PrototypeTestingCenterAttachmentsService>();
            services.AddScoped<IAttachmentDeletionLogger, AttachmentDeletionLogger>();
            services.AddScoped<IPrototypeBomService, PrototypeBomService>();
            services.AddScoped<IPrototypePhotoService, PrototypePhotoService>();
            services.AddScoped<IComponentQualityLinkService, ComponentQualityLinkService>();
            services.AddScoped<IUserSynchronizationService, UserSynchronizationService>();

            return services;
        }
    }
}
