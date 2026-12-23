using MachinesManagementSystem.Core.Hubs;
using Serilog;

namespace MachinesManagementSystem.WebAPI.Extensions;

public static class AppExtenstions
{
    public static void MapApplicationEndpoints(this WebApplication app)
    {
        app.MapControllers();
        app.MapHub<LatestAggregatedMachineDatasHub>("/hubs/latestAggregatedMachineDatas");
        app.MapHub<MachinesManagementHub>("/hubs/machinesManagement");
    }

    public static void UseApplicationCoreMiddlewares(this WebApplication app)
    {
        app.UseSerilogRequestLogging();
        if(!app.Environment.IsDevelopment())
        {
            app.UseHsts();
            app.UseHttpsRedirection();
        }
        app.UseCors("WebApp");
        app.UseAuthentication();
        app.UseAuthorization();
        if(app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            app.ApplyMigrations();
        }
    }
}