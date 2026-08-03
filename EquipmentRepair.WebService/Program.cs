using System.Net.Http.Json;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

builder.Services.AddHttpClient();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors();

var apiUrl = configuration["ApiSettings:BaseUrl"];

app.MapGet("/equipments", async (IHttpClientFactory factory) =>
{
    var client = factory.CreateClient();

    var response = await client.GetFromJsonAsync<object>(
        $"{apiUrl}/api/equipments");

    return Results.Ok(response);
});
app.MapGet("/employees", async (IHttpClientFactory factory) =>
{
    var client = factory.CreateClient();

    var employees = await client.GetFromJsonAsync<object>(
        $"{apiUrl}/api/employees");

    return Results.Ok(employees);
});

app.MapGet("/requests", async (IHttpClientFactory factory) =>
{
    var client = factory.CreateClient();

    var requests = await client.GetFromJsonAsync<object>(
        $"{apiUrl}/api/requests");

    return Results.Ok(requests);
});

app.MapPost("/requests", async (
    CreateRequestDto dto,
    IHttpClientFactory factory) =>
{
    var client = factory.CreateClient();

    var response = await client.PostAsJsonAsync(
        $"{apiUrl}/api/requests",
        dto);

    if (!response.IsSuccessStatusCode)
    {
        return Results.BadRequest(await response.Content.ReadAsStringAsync());
    }

    var result = await response.Content.ReadAsStringAsync();

    return Results.Content(result, "application/json");
});

app.Run();
public record CreateRequestDto(
    string Description,
    Guid EquipmentId,
    Guid? EmployeeId);