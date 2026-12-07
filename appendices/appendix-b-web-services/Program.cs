using System;
using System.Collections.Generic;
using AppendixBWebServices.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace AppendixBWebServices
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // [NET 10 NOTE]:
            // .asmx XML Web Services (System.Web.Services.WebService, [WebMethod], SOAP/WSDL)
            // were part of .NET Framework and are NOT supported in .NET 10.
            // ASP.NET Core (Microsoft.NET.Sdk.Web) replaces both .asmx and WCF HTTP services
            // with cross-platform Kestrel hosting, Controllers, and Minimal APIs returning JSON.
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            // Register MVC/API Controllers (CalculatorController mirrors the Student Guide's Calculator .asmx)
            builder.Services.AddControllers();

            WebApplication app = builder.Build();

            // Service discovery landing page (modern equivalent of browsing Service.asmx in a browser)
            app.MapGet("/", () => Results.Ok(new
            {
                service = "Appendix B — ASP.NET Core Web API (.NET 10 replacement for .asmx XML Web Services)",
                endpoints = new[]
                {
                    "GET  /api/hello",
                    "GET  /api/calculator/add?x=3.1&y=4.2",
                    "GET  /api/calculator/subtract?x=10&y=4",
                    "GET  /api/calculator/multiply?x=6&y=7",
                    "GET  /api/calculator/divide?x=20&y=4",
                    "POST /api/calculator/calculate  (JSON body: {\"operation\":\"add\",\"x\":3.1,\"y\":4.2})",
                    "GET  /api/teams",
                    "GET  /api/products",
                    "GET  /api/employees/1  (or /api/employees/2)",
                    "GET  /api/stores"
                }
            }));

            // Minimal API endpoints mirroring the remaining Student Guide Appendix B [WebMethod] examples:

            // Page B-12: HelloWorld()
            app.MapGet("/api/hello", () => Results.Ok(new { message = "Hello World" }));

            // Page B-22: GetTeams() -> string[]
            app.MapGet("/api/teams", () =>
            {
                string[] teams =
                {
                    "Dallas Cowboys",
                    "New England Patriots",
                    "Boston Celtics",
                    "Dallas Mavericks"
                };
                return Results.Ok(teams);
            });

            // Page B-22: GetProducts() -> List<string>
            app.MapGet("/api/products", () =>
            {
                List<string> products = new List<string>
                {
                    "DeskTop Computer",
                    "NoteBook Computer",
                    "PDA or Handheld",
                    "Cell Phone",
                    "GPS Navigator"
                };
                return Results.Ok(products);
            });

            // Page B-34: GetEmployee(int id) -> Employee user-defined type
            // [NET 10 NOTE]: Instead of throwing a raw Exception (SOAP Fault), REST APIs return 404 Not Found.
            app.MapGet("/api/employees/{id:int}", (int id) =>
            {
                return id switch
                {
                    1 => Results.Ok(new EmployeeDto(1, "Jennifer", 58000f)),
                    2 => Results.Ok(new EmployeeDto(2, "Jason", 51000f)),
                    _ => Results.NotFound(new { error = $"Employee with ID {id} was not found." })
                };
            });

            // Page B-22: GetStores() -> modern JSON DTO list replacing ADO.NET DataSet over SOAP
            app.MapGet("/api/stores", () =>
            {
                StoreDto[] stores =
                {
                    new StoreDto("6380", "Eric the Read Books", "Seattle", "WA"),
                    new StoreDto("7066", "Barnum's", "Tustin", "CA"),
                    new StoreDto("7067", "News & Brews", "Los Gatos", "CA"),
                    new StoreDto("7131", "Doc-U-Mat: Quality Laundry and Books", "Remulade", "WA")
                };
                return Results.Ok(stores);
            });

            // Map attribute-routed Controllers (CalculatorController)
            app.MapControllers();

            Console.WriteLine("Appendix B ASP.NET Core Web API starting...");
            Console.WriteLine("Browse to http://localhost:5090/ for the endpoint directory.");
            app.Run();
        }
    }
}
