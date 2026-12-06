<<<<<<< HEAD
﻿// Import custom middleware for centralized error handling
using ONE_Classics_Nexus.API.Middleware.GlobalExceptionHandling;
using ONE_Classics_Nexus.API.ApplicationPorts;
using ONE_Classics_Nexus.API.AppraisalRequests;
using ONE_Classics_Nexus.API.DependencyInjection;
using ONE_Classics_Nexus.API.Services;
using ONE_Classics_Nexus.API.Validation.Vehicles;
=======
// Import custom middleware for centralized error handling
using ONE_Classics_Nexus.API.Middleware;
>>>>>>> upgrade-to-NET8-1

// Import Infrastructure DI extension (registers DB, repositories, handlers)
using ONE_Classics_Nexus.Infrastructure.DependencyInjection;

// Create the WebApplication builder (bootstraps configuration, DI container, logging)
var builder = WebApplication.CreateBuilder(args);


// ---------------------------------------------------------
// SERVICE REGISTRATION (Dependency Injection Container)
// ---------------------------------------------------------

// Adds MVC controller support (enables [ApiController], routing, model binding)
builder.Services.AddControllers();

// Enables endpoint discovery for Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();

// Registers Swagger generator (creates OpenAPI spec + UI)
builder.Services.AddSwaggerGen();

// Registers ALL Infrastructure dependencies:
// - MariaDbConnectionFactory
// - Repositories (Vehicle, Appraisal, Inspection)
// - Application Handlers (CreateVehicle, etc.)
builder.Services.AddNexusInfrastructure();
builder.Services.AddAppraisalRequestsApi();
builder.Services.AddInspectionApiServices();
builder.Services.AddScoped<IClientApiService, ClientApiService>();
builder.Services.AddScoped<CreateVehicleRequestValidator>();
builder.Services.AddScoped<UpdateVehicleRequestValidator>();


// ---------------------------------------------------------
// BUILD APPLICATION PIPELINE
// ---------------------------------------------------------

// Build the application (finalizes DI container + middleware pipeline)
var app = builder.Build();


// ---------------------------------------------------------
// MIDDLEWARE PIPELINE (Request Processing Order Matters)
// ---------------------------------------------------------

// Enable Swagger JSON endpoint
app.UseSwagger();

// Enable Swagger UI (interactive testing interface at /swagger)
app.UseSwaggerUI();

// Custom middleware returns ProblemDetails and includes exception details in Development.
app.UseGlobalExceptionHandling();


// ---------------------------------------------------------
// ENDPOINT MAPPING
// ---------------------------------------------------------

// Maps controller routes (e.g., /api/vehicles, /api/appraisals, /api/inspections)
app.MapControllers();


// ---------------------------------------------------------
// APPLICATION START
// ---------------------------------------------------------

// Starts the web server (Kestrel) and begins listening for HTTP requests
app.Run();

public partial class Program { }
