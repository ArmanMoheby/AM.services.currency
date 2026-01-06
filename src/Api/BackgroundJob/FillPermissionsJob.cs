using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Psm.Core.Metadata;
using Psm.Packages.KafkaMessages.Authorization;
using Psm.Packages.KafkaProducer;
using PSM.Services.Currency.Application.Dtos.Configs;
namespace PSM.Services.Currency.Api.BackgroundJob;
public sealed class FillPermissionsJob(
    EndpointDataSource endpointDataSource,
    IKafkaProducerHandler kafkaProducerService,
    IOptions<AppSettingsDto> appSettingsOptions)
{
    public async Task RunAsync()
    {
        var tasks = new List<Task>();
        foreach (var endpoint in endpointDataSource.Endpoints.OfType<RouteEndpoint>())
        {
            // check if action have authorize attribute with DynamicPermission policy name.
            var metadata = endpoint.Metadata;

            var authorizeAttr = metadata.GetMetadata<AuthorizeAttribute>();
            var httpMethodAttr = metadata.GetMetadata<HttpMethodMetadata>();
            if (authorizeAttr == null || httpMethodAttr == null ||
                authorizeAttr.Policy != PermissionConstants.DynamicPermission)
                continue;

            var routePattern = endpoint.RoutePattern.RawText?
                .Replace("api/v{apiVersion:apiVersion}/", "");

            if (routePattern is null) continue;
            var groupMetadata = metadata.GetRequiredMetadata<GroupDisplayNameMetadata>();
            var routeNameMetadata = metadata.GetRequiredMetadata<RouteNameMetadata>();


            var resource = new DynamicAuthorizationResourceKafkaDto
            {
                Uri = routePattern,
                HttpMethod = httpMethodAttr.HttpMethods[0].ToUpperInvariant(),
                DisplayName = endpoint.DisplayName!,
                Name = routeNameMetadata.RouteName!,
                GroupName = groupMetadata.GroupName,
                GroupDisplayName = groupMetadata.GroupDisplayName,
                ModuleName = "Currency Service",
                ModuleDisplayName = "سرویس مدیریت ارز"
            };
            tasks.Add(kafkaProducerService.ProduceAsyncMessagePack(
                appSettingsOptions.Value.KafkaTopics.AuthorizationResourcesTopic, "Currency Service", resource));
        }

        await Task.WhenAll(tasks);
    }

}
