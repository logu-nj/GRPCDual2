using Microsoft.AspNetCore.Server.Kestrel.Core;
using Student.GRPCService;

var builder = WebApplication.CreateBuilder(args);

// Configure Kestrel
builder.WebHost.ConfigureKestrel(options =>
{
    // gRPC (plaintext, HTTP/2 only)
    options.ListenLocalhost(5000, o => o.Protocols = HttpProtocols.Http2);

    // REST API + Swagger (HTTPS, supports HTTP/1.1 & HTTP/2)
    options.ListenLocalhost(5001, o =>
    {
        o.Protocols = HttpProtocols.Http1AndHttp2;
        o.UseHttps();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddGrpc();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

// REST controllers
app.MapControllers();

// gRPC services
app.MapGrpcService<StduentGRPCServer>();

app.Run();
