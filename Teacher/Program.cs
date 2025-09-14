using Microsoft.AspNetCore.Server.Kestrel.Core;
using Teacher.GRPCService;
using Teacher.Protos;

var builder = WebApplication.CreateBuilder(args);

// REST
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// gRPC Server
builder.WebHost.ConfigureKestrel(options =>
{
    // gRPC server (HTTP/2 only)
    options.ListenLocalhost(6000, o => o.Protocols = HttpProtocols.Http2);

    // REST + Swagger (HTTPS, supports HTTP/1.1 & HTTP/2)
    options.ListenLocalhost(6001, o =>
    {
        o.Protocols = HttpProtocols.Http1AndHttp2;
        o.UseHttps();
    });
});
builder.Services.AddGrpc();

// gRPC Client (pointing to the same service here, but can be external)
builder.Services.AddGrpcClient<StudentGRPC.StudentGRPCClient>(o =>
{
    o.Address = new Uri("http://localhost:5000"); // must match server
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// gRPC server mapping
app.MapGrpcService<TeacherGRPCServer>();

// REST API
app.UseAuthorization();
app.MapControllers();

app.Run();
