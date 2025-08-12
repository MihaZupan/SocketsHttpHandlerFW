using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.AspNetCore.Server.Kestrel.Core.Features;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseKestrel(options =>
{
    options.ListenAnyIP(8080, options =>
    {
        options.Protocols = HttpProtocols.Http2;
    });

    options.ListenAnyIP(8081, options =>
    {
        options.Protocols = HttpProtocols.Http2;

        options.UseHttps();

        options.Use((ConnectionDelegate next) => (ConnectionContext context) =>
        {
            context.Features.Set<ITlsApplicationProtocolFeature>(new KnownHttp2TlsApplicationProtocolFeature());
            return next(context);
        });
    });
});

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();

sealed class KnownHttp2TlsApplicationProtocolFeature : ITlsApplicationProtocolFeature
{
    public ReadOnlyMemory<byte> ApplicationProtocol => "h2"u8.ToArray();
}