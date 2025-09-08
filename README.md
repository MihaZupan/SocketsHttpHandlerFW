# SocketsHttpHandlerFW [![NuGet](https://img.shields.io/nuget/v/SocketsHttpHandlerFW.svg)](https://www.nuget.org/packages/SocketsHttpHandlerFW/)

A partial port of `SocketsHttpHandler` to .NET Framework for HTTP/2 testing.

Does **NOT** support:
- HTTP/1 and HTTP/3
- Proxies
- Request & connection auth
- SslOptions (besides remote cert validation and local cert selection)
- Auto decompression
- Metrics, distributed tracing
- Probably something else :shrug:

Only supports HTTP/2:
- H2C (HTTP/2 over cleartext) works fine.
- ALPN is not supported. For HTTP/2 over TLS, the server may need tweaks to accept HTTP/2 without negotiation. See the TestServer project in this repo.