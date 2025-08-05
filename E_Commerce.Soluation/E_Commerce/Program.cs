
using FluentValidation;
using Infrastrucure.Context;
using Infrastrucure.UnitOfWork;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace E_Commerce
{
    public class Program
    {
        public static async Task Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<DBContext>(option => option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            builder.Services.AddMediatR(typeof(Program).Assembly);
            builder.Services.AddMediatR(AppDomain.CurrentDomain.GetAssemblies());
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            using var Scope = app.Services.CreateScope();
            var Services = Scope.ServiceProvider;
            var Dbcontext = Services.GetRequiredService<DBContext>();

            var IloggerFactory = Services.GetRequiredService<ILoggerFactory>();
            try
            {
                await Dbcontext.Database.MigrateAsync();
                ContextDataSeed.Seed(Dbcontext);
            }
            catch (Exception ex)
            {

                var logger = IloggerFactory.CreateLogger<Program>();
                logger.LogError(ex, "an error has been occured during apply the migrations");
            }
            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
