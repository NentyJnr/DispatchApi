using DispatchApi.Endpoints;
using DispatchApi.ServiceExtensions;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

//Services
builder.Services.RegisterServices(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("DispatchApi v1")
         .WithTheme(ScalarTheme.Mars)
         .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseCors("DispatchApiCorsPolicy");
app.UseAuthentication();
app.UseAuthorization();

app.MapRoutingEndpoints();
app.MapAuthEndpoints();
app.MapCallEndpoints();
app.MapNetworkEndpoints();

app.Run();