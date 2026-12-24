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

## Verification and scope

The original Windows submission packages contain eight .NET Framework 4.8 projects. During portfolio review, all 34 declared C# compile-file references were found in the corresponding archives. The three original testing reports contain 15 screenshots in total; original reports and screenshots were reviewed for the behaviors described above.

These are historical local Windows functional checks, not a fresh build or automated integration run. The applications are educational prototypes, not deployed or production-secure services. No production encryption, messaging security or performance guarantees are claimed.

Course submissions, instructor materials and unredacted evidence are retained privately. This public case study describes the implemented work without providing assignment solutions.

[Return to Project Portfolio](../README.md)
