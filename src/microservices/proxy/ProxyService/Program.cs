using System.Security.Cryptography;
using System.Text;
using Yarp.ReverseProxy;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables();

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));


builder.Services.AddHealthChecks();

var app = builder.Build();
app.UseRouting();

app.UseHealthChecks("/health");

app.MapReverseProxy(proxyPipeline =>
{
    proxyPipeline.Use(async (context, next) =>
    {
        var proxyFeature = context.GetReverseProxyFeature();

        if (proxyFeature is not null)
        {
            var routeId = proxyFeature.Route.Config.RouteId;

            var config = context.RequestServices.GetRequiredService<IConfiguration>();

            var targetClusterId = config[$"ReverseProxy:Routes:{routeId}:Metadata:TargetClusterId"];
            var trafficPercentageStr = config[$"ReverseProxy:Routes:{routeId}:Metadata:TrafficPercentage"];

            var gradualMigrationEnabled = (Environment.GetEnvironmentVariable("GRADUAL_MIGRATION") ?? "false") == "true";

            if (gradualMigrationEnabled && !string.IsNullOrEmpty(targetClusterId) && int.TryParse(trafficPercentageStr, out var trafficPercentage))
            {
                string stickyId = context.Connection.RemoteIpAddress?.ToString()
                                  ?? Guid.NewGuid().ToString();

                int userHashBucket = GetDeterministicBucket(stickyId);

                if (userHashBucket < trafficPercentage)
                {
                    var proxyLookup = context.RequestServices.GetRequiredService<IProxyStateLookup>();
                    if (proxyLookup.TryGetCluster(targetClusterId, out var newCluster))
                    {
                        context.ReassignProxyRequest(newCluster);
                    }
                }
            }
        }

        await next();
    }); 

    proxyPipeline.UseSessionAffinity();
    proxyPipeline.UseLoadBalancing();
    proxyPipeline.UsePassiveHealthChecks();
});
app.Run();

static int GetDeterministicBucket(string input)
{
    var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
    uint value = BitConverter.ToUInt32(hashBytes, 0);
    return (int)(value % 100);
}