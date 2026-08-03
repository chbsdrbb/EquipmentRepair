using Microsoft.EntityFrameworkCore;
using EquipmentRepairApi.Data;
using EquipmentRepairApi.Models;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<EquipmentRepairDBContext>(options =>
    options.UseNpgsql(configuration.GetConnectionString("EquipmentRepairDBContext")));

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});

var app = builder.Build();

app.UseCors();

app.MapPost("/api/requests", async (CreateRequestDto dto, EquipmentRepairDBContext db) =>
{
    var equipmentExists = await db.Equipments.AnyAsync(e => e.Id == dto.EquipmentId);
    if (!equipmentExists)
    {
        return Results.BadRequest("Ошибка: указанное оборудование не найдено");
    }

    if (dto.EmployeeId.HasValue)
    {
        var employeeExists = await db.Employees.AnyAsync(e => e.Id == dto.EmployeeId.Value);
        if (!employeeExists)
        {
            return Results.BadRequest("Ошибка: указанный сотрудник не найден");
        }
    }

    var newRequest = new RequestEntity
    {
        Id = Guid.NewGuid(),
        Description = dto.Description,
        EquipmentId = dto.EquipmentId,
        EmployeeId = dto.EmployeeId
    }; 
        
    db.Requests.Add(newRequest);
    await db.SaveChangesAsync();

    
    return Results.Created($"/api/requests/{newRequest.Id}", newRequest);
});

app.MapGet("/api/requests", async (EquipmentRepairDBContext db) =>
{
    var requests = await db.Requests
        .Include(r => r.Equipment)
        .Include(r => r.Employee)
        .ToListAsync();

    return Results.Ok(requests);
});

app.MapGet("/api/equipments", async (EquipmentRepairDBContext db) =>
{
    var equipments = await db.Equipments.ToListAsync();

    return Results.Ok(equipments);
});

app.MapGet("/api/employees", async (EquipmentRepairDBContext db) =>
{
    var employees = await db.Employees.ToListAsync();

    return Results.Ok(employees);
});


app.UseSwagger();
app.UseSwaggerUI();

app.Run();

public record CreateRequestDto(string Description, Guid EquipmentId, Guid? EmployeeId);
