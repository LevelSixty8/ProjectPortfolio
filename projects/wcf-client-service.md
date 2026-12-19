# WCF client–service application

**C# · .NET Framework 4.8 · Windows Communication Foundation (WCF) · SOAP / WSDL · Windows Forms**

An Arizona State University advanced services coursework project demonstrating communication between independently hosted services and desktop clients.

## Implementation

- Implemented a SOAP web service exposing two reversible character-transformation operations through a WCF service contract.
- Built a Windows Forms client with a sender/receiver interface and a generated service reference for invoking those operations.
- Implemented a separate self-hosted WCF service and a console client using a WCF channel.
- Used input normalization and explicit service endpoints to exercise the same transformation from both clients.

The character-shift transformation is an educational example used to demonstrate service communication.

## Verification

The original Windows testing report and runtime screenshots record the following outcomes.

| Component | Recorded outcome |
| --- | --- |
| SOAP service | WSDL displayed both operations and SOAP binding. |
| Windows Forms client | Completed an encrypt, send and decrypt sequence with the expected result. |
| Self-hosted WCF service | Service started and displayed its endpoint and WSDL address. |
| Console client | Invoked the self-hosted service and reproduced the original message. |

Example recorded in both client runs:

```text
Input:       Contrast5
Seed:        2
Transformed: Gtryvfwy9
Recovered:   Contrast5
```

The final submission archive contains all four .NET Framework 4.8 projects. A later review confirmed that each project's declared C# source files are present and inspected the original runtime screenshots. The Windows service and desktop clients have historical execution evidence; a fresh Windows build and integration run have yet to be performed in the portfolio review.

## Engineering focus

Service contracts, SOAP integration, client/server communication, desktop GUI event handling, self-hosted services and functional verification.

[Return to Project Portfolio](../README.md)
