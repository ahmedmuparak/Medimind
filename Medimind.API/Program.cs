
using Medimind.API.Middleware;
using Medimind.Infrastructure.Identity;
using Medimind.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System;

namespace Medimind.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Email Settings



            // Database

            builder.Services.AddDbContext<MedimindDbContext>(options =>
                options.UseSqlServer(
                builder.Configuration.GetConnectionString("DefaultConnection")));

            // Identity

            builder.Services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<MedimindDbContext>()
            .AddDefaultTokenProviders();


            // Authentication - JWT


            // SignalR


            // Global Exception Handler

            builder.Services.AddExceptionHandler<GlobalExceptionMiddleware>();

            builder.Services.AddProblemDetails();


            // Dependency Injection



            // Controllers

            builder.Services.AddControllers();
            builder.Services.AddHttpContextAccessor();


            // Swagger

            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc(
                    "v1",
                    new OpenApiInfo
                    {
                        Title = "Medimind API",
                        Version = "v1",
                        Description =
                            "Medimind RESTful API"
                    });


                // JWT Authentication
                options.AddSecurityDefinition(
                    "Bearer",
                    new OpenApiSecurityScheme
                    {
                        Name = "Authorization",

                        Type = SecuritySchemeType.Http,

                        Scheme = "Bearer",

                        BearerFormat = "JWT",

                        In = ParameterLocation.Header,

                        Description =
                            "Enter JWT token like: Bearer {your token}"
                    });


                options.AddSecurityRequirement(
                    new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference =
                                    new OpenApiReference
                                    {
                                        Type =
                                            ReferenceType.SecurityScheme,

                                        Id = "Bearer"
                                    }
                            },
                            Array.Empty<string>()
                        }
                    });
            });




            // Build


            var app = builder.Build();

            // HTTP Pipeline

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();

                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint(
                        "/swagger/v1/swagger.json",
                        "Medimind API V1");

                    options.RoutePrefix = "swagger";
                });
            }


            app.UseHttpsRedirection();


            app.UseExceptionHandler();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
