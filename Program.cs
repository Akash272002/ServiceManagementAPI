using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ServiceManagementAPI.Data;
using ServiceManagementAPI.Helpers;
using ServiceManagementAPI.Interfaces;
using ServiceManagementAPI.Mapping;
using ServiceManagementAPI.Middleware;
using ServiceManagementAPI.Models;
using ServiceManagementAPI.Repositories;
using ServiceManagementAPI.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// register AppDbcontext 
builder.Services.AddDbContext<AppDbContext>(options =>  
options.UseSqlServer(
    builder.Configuration.GetConnectionString("defaultconnection")));
// AddScoped-One AuthRepository instance is created for one HTTP request.
builder.Services.AddScoped<IAuthRepository, AuthRepository>();//register authRepository 

builder.Services.AddScoped<PasswordHasher<User>>(); //register password hasher to know how to create it when need

builder.Services.AddScoped<JWTHelper>(); // register JWT Helper class

builder.Services.AddScoped<IAuthService,AuthService>();//register auth service
builder.Services.AddScoped<RefreshTokenHelper>(); //Register refresh tokene generator class
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IServiceRequestRepository, ServiceRequestRepository>();
builder.Services.AddScoped<IServiceRequestService, ServiceRequestService>();
builder.Services.AddScoped<ICustomerCommunicationRepository, CustomerCommunicationRepository>();
builder.Services.AddScoped<ICustomerCommunicationService, CustomerCommunicationService>();
builder.Services.AddScoped<IWorkOrderRepository, WorkOrderRepository>();
builder.Services.AddScoped<IWorkOrderService, WorkOrderService>();
builder.Services.AddScoped<IWorkOrderStatusHistoryRepository, WorkOrderStatusHistoryRepository>();
builder.Services.AddScoped<IWorkNoteRepository,WorkNoteRepository>();
builder.Services.AddScoped<IWorkNoteService,WorkNoteService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<OtpHelper>();
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<CustomerProfile>();
    cfg.AddProfile<ServiceRequestProfile>();
    cfg.AddProfile<CustomerCommunicationProfile>();
    cfg.AddProfile<WorkOrderprofile>();
    cfg.AddProfile<WorkNoteProfile>();
    cfg.AddProfile<UserProfile>();
});
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

// add swager service
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter: Bearer {your JWT token}"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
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
//Add service to validate token
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                builder.Configuration["Jwt:Key"]!))
        }; 
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

////Initialize DB service - like, create admin User when first initialze db
//using (var scope = app.Services.CreateScope())
//{
//    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
//    var passwordHasher = scope.ServiceProvider.GetRequiredService<PasswordHasher<User>>();

//    await DbIntializer.InitializeAsync(context, passwordHasher);
//}

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

app.UseHttpsRedirection();
app.UseStaticFiles(); // added for display image from frontend 
app.UseCors("AllowAngular");//add cors middleware
app.UseAuthentication(); //Middleware to validate token
app.UseAuthorization();

app.MapControllers();

app.Run();
