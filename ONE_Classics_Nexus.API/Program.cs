using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ONE_Classics_Nexus.API;
using ONE_Classics_Nexus.API.Contracts.Common;
using ONE_Classics_Nexus.API.Middleware;
using ONE_Classics_Nexus.API.ApplicationPorts;
using ONE_Classics_Nexus.API.Controllers;
using ONE_Classics_Nexus.API.Services;
using ONE_Classics_Nexus.Application.Abstractions.Repositories;
using ONE_Classics_Nexus.Application.Abstractions.Services;
using ONE_Classics_Nexus.Application.Services;
using ONE_Classics_Nexus.Infrastructure;
using ONE_Classics_Nexus.Infrastructure.Database;
using ONE_Classics_Nexus.Infrastructure.DependencyInjection;
using ONE_Classics_Nexus.Infrastructure.Repositories;
using ONE_Classics_Nexus.Infrastructure.Repositories.Appraisal;

var builder = WebApplication.CreateBuilder(args);

// Core framework services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();

// Nexus registrations
builder.Services.AddNexusInfrastructure();
builder.Services.AddValuationServices();

// Repository / service registrations
builder.Services.AddScoped<IDbConnectionFactory, MariaDbConnectionFactory>();
builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
builder.Services.AddScoped<IAppraisalRepository, AppraisalRepository>(); 
builder.Services.AddScoped<IInspectionRepository, InspectionRepository>();
// builder.Services.AddScoped<IComparableRepository, ComparableRepository>();

// API adapter services
builder.Services.AddScoped<IVehicleApiService, VehicleApiService>();
builder.Services.AddScoped<IAppraisalApiService, AppraisalApiService>();
// builder.Services.AddScoped<IInspectionApiService, InspectionApiService>();
// builder.Services.AddScoped<IComparableApiService, ComparableApiService>();
// builder.Services.AddScoped<IValuationApiService, ValuationApiService>();
// builder.Services.AddScoped<IReportApiService, ReportApiService>();

var app = builder.Build();

// Use global exception handling middleware (centralized, returns ProblemDetails)
app.UseGlobalExceptionHandling();

// HTTP pipeline
if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Testing"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
public partial class Program { }

