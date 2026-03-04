using DispatchApi.Models;
using DispatchApi.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace DispatchApi.Endpoints
{
    public static class RoutingEndpoint
    {
        public static void MapRoutingEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/routing").WithTags("Routings");

            group.MapPost("/calculate-dispatch", ([FromBody] GraphRequest request, RoutingService routingService) =>
            {
                var result = routingService.CalculateShortestPath(request);

                if (!result.IsSuccessful)
                {
                    return Results.BadRequest("Could not find a valid path between the specified nodes.");
                }

                var csvBuilder = new StringBuilder();
                csvBuilder.AppendLine("GARKI HOSPITAL ABUJA - AMBULANCE DISPATCH SHEET");
                csvBuilder.AppendLine($"Start Node:,{request.StartNode}");
                csvBuilder.AppendLine($"Destination Node:,{request.DestinationNode}");
                csvBuilder.AppendLine($"Total Cost (Distance/Time):,{result.TotalCost}");
                csvBuilder.AppendLine();
                csvBuilder.AppendLine("Optimal Route to Traverse:");

                // e.g., A -> B -> E -> H -> M -> N
                csvBuilder.AppendLine(string.Join(" -> ", result.Path));

                byte[] fileBytes = Encoding.UTF8.GetBytes(csvBuilder.ToString());

                return Results.File(fileBytes, "text/csv", "Ambulance_Dispatch_Sheet.csv");
            }).RequireAuthorization(); 
        }
    }
}