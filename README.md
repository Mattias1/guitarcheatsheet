Guitar cheat sheet
===================
A cheat sheet for my guitar, because I have to learn it in some way.

Built using C# and [WASM](https://netwasm.com/).


Build & Run
------------
Prerequisites: Install the dotnet 10.0.303 SDK or newer.
- Build with `dotnet build`
- Run with `dotnet run --project guitarcheatsheet.frontend`, then open [http://localhost:5080/](http://localhost:5080/)
- Run unit tests: `dotnet test --project test.unit`
- Run end-to-end tests (needs Firefox): `dotnet test --project test.endtoend`


Build a release
----------------
WIP
- Build with `dotnet publish guitarcheatsheet.frontend -c Release`.
- Copy files from `guitarcheatsheet.frontend/bin/Release/net10.0-netwasm/publish` to a webserver.
- You may need to set the Content-Type of `.wasm` files to `application/wasm` and `.mjs` to `text/javascript`
  (unfortunately not all webservers do that correctly yet) or modify your Content-Security-Policy header.
