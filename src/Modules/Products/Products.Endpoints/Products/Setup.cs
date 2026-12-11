using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Endpoint = Products.Endpoints.Products.v1.Get.Endpoint;

namespace Products.Endpoints.Products;

public static class Setup
{
    public static void MapProductsEndpoints(this RouteGroupBuilder versionedApiGroup)
    {
        var v1ProductsApiGroup = versionedApiGroup
            .MapGroup("/products")
            .WithTags("Products")
            .MapToApiVersion(1);

        Endpoint.MapEndpoint(v1ProductsApiGroup);
        v1.Update.Endpoint.MapEndpoint(v1ProductsApiGroup);
        v1.Search.Endpoint.MapEndpoint(v1ProductsApiGroup);
        v1.AuditLog.Endpoint.MapEndpoint(v1ProductsApiGroup);
        v1.My.Update.Endpoint.MapEndpoint(v1ProductsApiGroup);
        v1.My.SetAttributes.Endpoint.MapEndpoint(v1ProductsApiGroup);
        v1.My.SetPackageDimensions.Endpoint.MapEndpoint(v1ProductsApiGroup);
        v1.My.Search.Endpoint.MapEndpoint(v1ProductsApiGroup);
        v1.My.Get.Endpoint.MapEndpoint(v1ProductsApiGroup);
        v1.My.AuditLog.Endpoint.MapEndpoint(v1ProductsApiGroup);
        v1.Import.Endpoint.MapEndpoint(v1ProductsApiGroup);
        v1.GetImport.Endpoint.MapEndpoint(v1ProductsApiGroup);
        v1.ListImports.Endpoint.MapEndpoint(v1ProductsApiGroup);
        v1.Export.Endpoint.MapEndpoint(v1ProductsApiGroup);
        v1.GetExport.Endpoint.MapEndpoint(v1ProductsApiGroup);
        v1.DownloadExport.Endpoint.MapEndpoint(v1ProductsApiGroup);
        v1.AddImage.Endpoint.MapEndpoint(v1ProductsApiGroup);
        v1.RemoveImage.Endpoint.MapEndpoint(v1ProductsApiGroup);

        // v2StoresApiGroup = versionedApiGroup
        //     .MapGroup("/stores")
        //     .WithTags("Stores")
        //     .MapToApiVersion(2)

        // v2.xxx.Endpoint.MapEndpoint(v2StoresApiGroup)
    }
}
