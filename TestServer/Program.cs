using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseKestrel(options =>
{
    options.ListenAnyIP(8080, options =>
    {
        options.Protocols = HttpProtocols.Http2;
    });

    options.ListenAnyIP(8081, options =>
    {
        options.UseHttps();
    });
});

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();