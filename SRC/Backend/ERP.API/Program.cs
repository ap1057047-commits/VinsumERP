using ERP.Application.Handlers;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Oracle.EntityFrameworkCore;
using Serilog;
using System.Text;
using Microsoft.Extensions.FileProviders; // Added for PhysicalFileProvider

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddControllers();


// Register HttpContextAccessor
builder.Services.AddHttpContextAccessor();

// Configure Entity Framework
//builder.Services.AddDbContext<ERPContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("ERPConnection"),
//    b => b.MigrationsAssembly(typeof(ERPContext).Assembly.FullName)));

builder.Services.AddDbContext<ERPContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<OracleDbContext>(options =>
    options.UseOracle(builder.Configuration.GetConnectionString("OracleConnection")));


// Register IERPContext
//builder.Services.AddScoped<ERP.Application.Interfaces.IERPContext, ERP.API.Services.ERPContextAdapter>();

// Register ILegacyContext
//builder.Services.AddScoped<ERP.Application.Interfaces.ILegacyDbContext, ERP.API.Services.LegacyContextAdapter>();

builder.Services.AddScoped<GetEInvoiceRegisterQueryHandler>();
builder.Services.AddScoped<GetEInvoiceRegisterForExportQueryHandler>();

// Register Docket Handlers
builder.Services.AddScoped<GetPendingDocketsQueryHandler>();
builder.Services.AddScoped<GetDocketDetailsQueryHandler>();
builder.Services.AddScoped<GetServiceModesQueryHandler>();
builder.Services.AddScoped<GetServiceTypesByModeQueryHandler>();
builder.Services.AddScoped<GetTaxDetailsQueryHandler>();
builder.Services.AddScoped<UpdateFreightCommandHandler>();

// Register Branch Requirement Handlers
builder.Services.AddScoped<GetBranchInfoQueryHandler>();
builder.Services.AddScoped<GetZoneInfoQueryHandler>();
builder.Services.AddScoped<GetRequirementMasterQueryHandler>();
builder.Services.AddScoped<GetBranchRequirementsQueryHandler>();
builder.Services.AddScoped<GetZonalHeadEmailQueryHandler>();
builder.Services.AddScoped<CheckUserLevelQueryHandler>();
builder.Services.AddScoped<SaveBranchRequirementCommandHandler>();
builder.Services.AddScoped<SendRequirementEmailCommandHandler>();

// Register Fleet Report Handlers
builder.Services.AddScoped<GetActiveBranchesQueryHandler>();
builder.Services.AddScoped<GetFleetReportQueryHandler>();
builder.Services.AddScoped<GetFleetReportForExportQueryHandler>();
builder.Services.AddScoped<UpdateFleetReceivedStatusCommandHandler>();

// ERP.API/Program.cs - Add these handler registrations

// Register Supplier Management Handlers
builder.Services.AddScoped<GetAllServiceMastersQueryHandler>();
builder.Services.AddScoped<GetSupplierByIdQueryHandler>();
builder.Services.AddScoped<GetSupplierListQueryHandler>();
builder.Services.AddScoped<GetSupplierServicesQueryHandler>();
builder.Services.AddScoped<CreateSupplierCommandHandler>();
builder.Services.AddScoped<UpdateSupplierCommandHandler>();
builder.Services.AddScoped<ApproveSupplierCommandHandler>();
builder.Services.AddScoped<BlacklistSupplierCommandHandler>();

builder.Services.AddScoped<GetCustomerAdviseAndRemarksQueryHandler>();
builder.Services.AddScoped<GetCustomersByBranchQueryHandler>();
builder.Services.AddScoped<GetCustomerAdviseAndRemarksReportQueryHandler>();
builder.Services.AddScoped<CustomerAdviseAndRemarksCommandHandler>();

builder.Services.AddScoped<GetWaterBillExpenseDataQuery>();
builder.Services.AddScoped<GetZoneQuery>();
builder.Services.AddScoped<GetEmployeeCountQuery>();
builder.Services.AddScoped<GetLastMonthAmountQuery>();
builder.Services.AddScoped<GetWaterBillReportQuery>();


builder.Services.AddScoped<HRMSQueryHandler>();

// Register Labour Handler (Oracle)
builder.Services.AddScoped<CreateLabourCommandHandler>();
builder.Services.AddScoped<UpdateLabourCommandHandler>();
builder.Services.AddScoped<GetLabourListQueryHandler>();
builder.Services.AddScoped<GetLabourTypesQueryHandler>();





// Register QueryExecutor
builder.Services.AddScoped<QueryExecutor>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("DefaultConnection");
    return new QueryExecutor(connectionString);
});

// Register CommandExecutor
builder.Services.AddScoped<CommandExecutor>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("DefaultConnection");
    return new CommandExecutor(connectionString);
});

// Configure JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "ERPApp",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "ERPApp",
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? "YourSuperSecretKeyHere123456789012345678901234567890"))
        };
    });

builder.Services.AddAuthorization();

// Add Session Services
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60); // Extended timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax; // Better for localhost
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // ✅ Allow HTTP for localhost
});


// Configure MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(LoginCommandHandler).Assembly));

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CustomerAdviseAndRemarksCommandHandler).Assembly));
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(HRMSQueryHandler).Assembly));
// Configure FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(LoginCommandHandler).Assembly);

// Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ERP API", Version = "v1" });

    // ✅ Resolve conflicts for duplicate routes and schema names
    c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
    c.CustomSchemaIds(type => type.FullName);


    // Configure JWT authentication in Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin() // Relaxed for development
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddHttpClient();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

    // app.UseHttpsRedirection();


    app.UseStaticFiles(); 

    // ✅ Order: StaticFiles -> Routing -> CORS -> Auth
    app.UseRouting();

    app.UseCors("AllowAll"); 

// Optional: Enable serving from specific directory if needed (Commented out for now until path is known)
// Enable serving from specific directory
// Enable serving from specific directory
var docPath = Path.Combine(builder.Environment.ContentRootPath, "Employee_Doc");
if (!Directory.Exists(docPath))
{
    Directory.CreateDirectory(docPath);
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(docPath),
    RequestPath = "/Employee_Doc"
});

app.UseAuthentication();
app.UseAuthorization();

app.UseSession(); // Enable Session Middleware
 
app.MapControllers();
app.Run();
