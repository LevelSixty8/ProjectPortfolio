# C#/.NET client and service integration

**C# · .NET Framework 4.8 · WCF · SOAP/WSDL · REST · ASP.NET MVC · Windows Forms · XML**

Selected independent coursework from Arizona State University's CSE 446 (Software Integration and Engineering). Three related implementations demonstrate service contracts, client/server communication, web integration and functional testing.

## Projects

| Project | Engineering focus | Historical functional evidence |
| --- | --- | --- |
| WCF SOAP client and service | Hosted service, Windows Forms client, self-hosted WCF service and console client. | WSDL inspection, service availability and round-trip behavior in both clients. |
| REST service and MVC client | WCF REST endpoints, asynchronous HTTP calls from an ASP.NET MVC controller, and separate sender/receiver pages. | Original Windows screenshots show successful direct endpoint requests and corresponding MVC page results. |
| Messaging service and MVC client | REST client/server communication, persistent XML-backed message state and receiver-specific filtering. | Original screenshots show a successful submission, receipt of a new message and no new messages on a repeated receive. A purge workflow was exercised; the screenshots alone do not establish persistent deletion. |

## What I implemented

- .NET service contracts and client integrations using both SOAP and REST.
- Desktop and browser-based interfaces, including input handling, asynchronous HTTP requests and service response handling.
- A messaging application with separate service and presentation layers, persisted message state and read/receive behavior.

## Source code

These source files are from my original CSE 446 submissions. Nonessential comments were removed for portfolio presentation; original service and client implementation logic is unchanged.

- **SOAP and desktop clients:** [Service contract](wcf-client-service/source/soap/CypherSoapServiceApp/IService1.cs), [hosted service](wcf-client-service/source/soap/CypherSoapServiceApp/Service1.svc.cs), [Windows Forms client](wcf-client-service/source/soap/CypherWinFormsClient/Form1.cs), [self-hosted service](wcf-client-service/source/soap/CypherSelfHostServiceProper/Program.cs), and [console client](wcf-client-service/source/soap/CypherConsoleClient/Program.cs).
- **REST and MVC:** [REST service contract](wcf-client-service/source/rest-mvc/CypherRestService/IService1.cs), [service implementation](wcf-client-service/source/rest-mvc/CypherRestService/Service1.svc.cs), and [asynchronous MVC controller](wcf-client-service/source/rest-mvc/CypherMvcClient/Controllers/CypherController.cs). The corresponding model and Razor views are included.
- **XML messaging:** [Messaging service contract](wcf-client-service/source/xml-messaging/MessagingRestService/IService1.cs), [XML persistence and retrieval implementation](wcf-client-service/source/xml-messaging/MessagingRestService/Service1.svc.cs), and [MVC message controller](wcf-client-service/source/xml-messaging/MsgApp/Controllers/MessageController.cs). The corresponding view models and Razor views are included.

[Browse the four Visual Studio solutions and Windows build instructions](wcf-client-service/source/)

The project structure, required generated proxy/designer files and pinned dependency manifests are included. A restore/build script reconstructs the original NuGet frontend assets and builds all eight projects. The original projects used Windows, Visual Studio and .NET Framework 4.8. **Fresh build:** [Windows GitHub Actions run](https://github.com/LevelSixty8/ProjectPortfolio/actions/runs/51495486691) passed for all four solutions and eight projects, after restoring the pinned packages. This confirms compilation, not fresh service/client runtime checks.

## Verification and scope

The original Windows submission packages contain eight .NET Framework 4.8 projects. During portfolio review, all 34 declared C# compile-file references were found in the corresponding archives. The three original testing reports contain 15 screenshots in total; original reports and screenshots were reviewed for the behaviors described above.

These historical local Windows functional checks are distinct from the portfolio's automated build-only check. The applications are educational prototypes, not deployed or production-secure services. No production encryption, messaging security or performance guarantees are claimed.

Original full submission archives, instructor materials and unredacted evidence are retained privately. The published repository includes the projects and required scaffold, not submission documents or instructor materials.

[Return to Project Portfolio](../README.md)
