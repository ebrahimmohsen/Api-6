
using Azure;
using DomainLayer.Contracts;
using DomainLayer.Models.IdentityModule;
using E_Commerce.CustomMiddleWares;
using E_Commerce.Extentions;
using E_Commerce.Factories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens.Experimental;
using Persistence;
using Persistence.Data.Contexts;
using Persistence.Identity;
using Persistence.Repositories;
using Service;
using Service.MappingProfiles;
using ServiceAbstraction;
using Shared.ErrorModels;
using System.Threading.Tasks;

namespace E_Commerce
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Add services to the container
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddSwaggerServices();
            builder.Services.AddInfrastructureServices(builder.Configuration);
            builder.Services.AddApplicationServices();
            builder.Services.AddWebApplicationServices();
            builder.Services.AddJWTServices(builder.Configuration);


            #endregion

            var app = builder.Build();
            await app.SeedDataAsync();



            #region Configure the HTTP request pipeline
            /// Configure the HTTP request pipeline.
            ///app.Use(async (RequestContext, NextMiddleWare) =>
            ///{
            ///    Console.WriteLine("Request Under Processing");
            ///   await NextMiddleWare();
            ///    Console.WriteLine("Waiting Processing");
            ///    Console.WriteLine(RequestContext.Request.Body);
            ///   

            //});
            app.UseCustomExceptionMiddleWare();
            if (app.Environment.IsDevelopment())
            {
               app.UseSwaggerMiddleWares(); 
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseAuthorization();

            app.UseAuthentication();
            app.MapControllers(); 
            #endregion
            app.Run();
        }
    }
}
