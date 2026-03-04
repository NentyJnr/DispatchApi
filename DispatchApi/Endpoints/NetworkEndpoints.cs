using DispatchApi.Services;

namespace DispatchApi.Endpoints
{
    public static class NetworkEndpoints
    {
        public static void MapNetworkEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/map").WithTags("Network Map");

            group.MapPost("/upload", async (IFormFile file, MapService mapService) =>
            {
                if (file == null || file.Length == 0)
                    return Results.BadRequest("No file was uploaded.");

                if (!file.FileName.EndsWith(".csv"))
                    return Results.BadRequest("Only CSV files are allowed.");

                try
                {
                    int recordsAdded = await mapService.UploadNetworkCsvAsync(file);
                    return Results.Ok(new { Message = $"Successfully uploaded {recordsAdded} road edges to the database." });
                }
                catch (Exception ex)
                {
                    return Results.BadRequest($"Failed to process file: {ex.Message}");
                }
            })
            .DisableAntiforgery()
            .RequireAuthorization(); 
        }
    }
}