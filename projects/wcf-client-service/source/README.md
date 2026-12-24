# C#/.NET service integration projects

Three related coursework samples from Arizona State University CSE 446. See the [case study](../../wcf-client-service.md) for technical focus and original functional evidence.

## Build on Windows

Prerequisites: Windows, Visual Studio 2022 with **ASP.NET and web development** and **.NET desktop development**, .NET Framework 4.8 targeting pack, and the NuGet CLI on PATH. Make MSBuild available using the Visual Studio Developer PowerShell. From this directory:

```powershell
.\restore-and-build.ps1
```

The script restores the original pinned NuGet dependencies, reconstructs the original MVC frontend assets from the packages, and builds all four solutions in Release. Packages, generated binaries, user-specific IDE settings and vendor script/style copies are not checked in. The source retains the original service and client logic; generated Visual Studio scaffold/proxy code is included for compilation. Nonessential comments and two editor-only IntelliSense file references were removed. The original submission reports and instructor materials are not included.

## Run locally (after build)

Open the appropriate solution in Visual Studio. Start the service before its client; use IIS Express for the web projects. The clients expect the original localhost addresses below; if Visual Studio changes a port, update the corresponding client endpoint to match.

| Solution | Start order and local check |
| --- | --- |
| [SOAP and Windows Forms](soap/Q1_Q2_SOAP_WinForms.sln) | Start `CypherSoapServiceApp` on HTTP port 57580, then `CypherWinFormsClient`. Enter a short string and a seed from 2 to 5; verify encrypt/decrypt round trip. |
| [Self-hosted SOAP and console](soap/Q3_Q4_SelfHost_Console.sln) | Start `CypherSelfHostServiceProper` first (HTTP port 8001), then `CypherConsoleClient`. Run the service from an elevated local terminal if Windows HTTP URL reservation requires it. Enter a string and seed 2 to 5; compare original and decrypted output. |
| [REST and MVC](rest-mvc/CypherRestService.sln) | Start `CypherRestService` on HTTP port 58572; run `CypherMvcClient` using IIS Express (original HTTPS port 44341). Open `/Cypher/Sender` and `/Cypher/Receiver` and check both operations. |
| [XML messaging](xml-messaging/CSE446Assignment3_Q5.sln) | Start `MessagingRestService` on HTTP port 11400; run `MsgApp` on IIS Express (original HTTPS port 44381). Open `/Message/Sender` and send a fictional message; open `/Message/Receiver` for the matching receiver. Verify one new message appears, then no new messages on repeat. The empty `App_Data/Messages.xml` store is part of the source. |

These are historical .NET Framework 4.8 coursework prototypes. They use local development endpoints, legacy pinned dependencies, and educational messaging/cipher logic. Do not deploy them publicly or use them for real secrets or personal messages. Build verification is separate from service runtime verification; historic functional runs are described in the case study.

[Back to the portfolio](../../../README.md)
