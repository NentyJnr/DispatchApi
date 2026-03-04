using DispatchApi.Models;
using DispatchApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace DispatchApi.Endpoints
{
    public static class CallEndpoints
    {
        public static void MapCallEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/calls").WithTags("Emergency Calls");

            group.MapPost("/caller", async ([FromBody] CreateCallerRequest request, CallService callService) =>
            {
                try
                {
                    var callerId = await callService.RecordCallerAsync(request);
                    return Results.Created($"/api/calls/caller/{callerId}", new { Id = callerId, Message = "Caller recorded successfully." });
                }
                catch (System.Exception ex)
                {
                    return Results.BadRequest(new { Error = ex.Message });
                }
            })
            .RequireAuthorization();

            group.MapPost("/phone", async ([FromBody] CreatePhoneRequest request, CallService callService) =>
            {
                try
                {
                    var phoneId = await callService.RecordPhoneDetailsAsync(request);
                    return Results.Created($"/api/calls/phone/{phoneId}", new { Id = phoneId, Message = "Phone details recorded successfully." });
                }
                catch (System.Exception ex)
                {
                    return Results.BadRequest(new { Error = ex.Message });
                }
            })
            .RequireAuthorization();
        }
    }
}
