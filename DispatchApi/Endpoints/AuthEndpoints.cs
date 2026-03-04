using DispatchApi.Models;
using DispatchApi.Services;

namespace DispatchApi.Endpoints
{
    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/auth").WithTags("Auth");

            group.MapPost("/login", async (LoginRequest request, AuthService authService) =>
            {
                try
                {
                    var token = await authService.LoginAsync(request);
                    return Results.Ok(new { token });
                }
                catch (Exception)
                {
                    return Results.Unauthorized();
                }
            });

            group.MapPut("/update-credentials", async (UpdateAdminRequest request, AuthService authService) =>
            {
                try
                {
                    await authService.UpdateAdminAsync(request);
                    return Results.NoContent();
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(ex.Message);
                }
            }).RequireAuthorization();
        }
    }
}