using Microsoft.AspNetCore.Server.Kestrel.Core;
using SimGateway;
using SimGateway.Services;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    // gRPC 전용 포트
    options.ListenLocalhost(5055, o =>
    {
        o.Protocols = HttpProtocols.Http2;
    });

    // 브라우저 / Unity JSON 조회용 포트
    options.ListenLocalhost(5056, o =>
    {
        o.Protocols = HttpProtocols.Http1;
    });
});

builder.Services.AddGrpc();
builder.Services.AddSingleton<SimulationState>();

var app = builder.Build();

app.MapGrpcService<SimulatorControlService>();

app.MapGet("/state", (SimulationState state) =>
{
    var s = state.GetSnapshot();
    return Results.Json(new
    {
        x = s.X,
        y = s.Y,
        z = s.Z,
        t = s.T,
        targetX = s.TargetX,
        targetY = s.TargetY,
        targetZ = s.TargetZ,
        targetT = s.TargetT,
        speedX = s.SpeedX,
        speedY = s.SpeedY,
        speedZ = s.SpeedZ,
        speedT = s.SpeedT
    });
});

app.MapPost("/state/current/{axis}/{value:double}", (string axis, double value, SimulationState state) =>
{
    state.UpdateCurrentPosition(axis, value);
    return Results.Ok();
});

app.Run();