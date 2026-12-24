# Project Portfolio

John Johnson | Computer Science, Arizona State University

Selected work in C#, JavaScript and C++. Explore the projects by area of engineering.

- [Software engineering and full-stack](#software-engineering-and-full-stack)
- [Software testing and quality assurance](#software-testing-and-quality-assurance)
- [Gameplay programming](#gameplay-programming)
- [Academic service development](#academic-service-development)
- [Academic C++ case studies](#academic-c-case-studies)

## Featured project

### [Directive Zero — Procedural Level Map Generator](https://github.com/LevelSixty8/procedural-level-map-generator)

**C# · .NET 8 · JavaScript · HTML/CSS**

An interactive, standalone prototype for Directive Zero, an independent game in development. I built seeded procedural generation, a browser-based map viewer, graph validation, route progression and deterministic replay.

[Run the prototype](https://github.com/LevelSixty8/procedural-level-map-generator#getting-started) · [View source](https://github.com/LevelSixty8/procedural-level-map-generator) · [Automated validation run](https://github.com/LevelSixty8/procedural-level-map-generator/actions/runs/50152141812)

## Software engineering and full-stack

The browser interface communicates with the C# backend through HTTP and JSON endpoints to generate maps, navigate branching routes and export reproducible replays.

- [JavaScript viewer](https://github.com/LevelSixty8/procedural-level-map-generator/blob/c9e456b02ea94e00a30e521cdd2477480a819e93/ConsoleApp/Viewer/map.js) — interactive map rendering and user actions.
- [C# backend](https://github.com/LevelSixty8/procedural-level-map-generator/blob/c9e456b02ea94e00a30e521cdd2477480a819e93/ConsoleApp/Program.cs) — generation, request handling and JSON responses.
- [C#/.NET client and service integration](projects/wcf-client-service.md) — C#, WCF SOAP and REST, ASP.NET MVC, Windows Forms and a console client.
- [Academic C++ case studies](#academic-c-case-studies) — parsing, program execution and graph algorithms.

## Software testing and quality assurance

The map generator includes automated acceptance checks for graph connectivity, traversal, progression, deterministic replay and fallback behavior.

- [Acceptance checks](https://github.com/LevelSixty8/procedural-level-map-generator/blob/c9e456b02ea94e00a30e521cdd2477480a819e93/ConsoleApp/Acceptance.cs) — 600 configurations across three map profiles, 50 seeds and four party sizes.
- [Successful GitHub Actions run](https://github.com/LevelSixty8/procedural-level-map-generator/actions/runs/50152141812) — recorded result for the acceptance matrix.
- The acceptance code also contains separate forced-fallback fixtures that verify rejection, ordered fallback selection and exhaustion.
- [Movement telemetry and reproducible diagnosis](projects/movement-telemetry.md) — C# diagnostic instrumentation and a historical comparison of configured versus observed simulated motion.

[C#/.NET client and service integration](projects/wcf-client-service.md) documents historical functional checks for SOAP, REST/MVC and message retrieval. [Academic C++ case studies](#academic-c-case-studies) provide additional examples of testing and validation.

## Gameplay programming

The Directive Zero prototype demonstrates C# gameplay systems for procedural level generation, branching routes, map progression and deterministic replays.

- [Project and setup instructions](https://github.com/LevelSixty8/procedural-level-map-generator)
- [Generation and replay implementation](https://github.com/LevelSixty8/procedural-level-map-generator/blob/c9e456b02ea94e00a30e521cdd2477480a819e93/ConsoleApp/Program.cs)
- [Map viewer](https://github.com/LevelSixty8/procedural-level-map-generator/blob/c9e456b02ea94e00a30e521cdd2477480a819e93/ConsoleApp/Viewer/map.js)
- [Movement telemetry case study](projects/movement-telemetry.md) — event-based diagnostics of simulated movement.

## Academic service development

### [C#/.NET client and service integration](projects/wcf-client-service.md)

**C# · .NET Framework 4.8 · WCF · SOAP/WSDL · REST · ASP.NET MVC · Windows Forms · XML**

ASU CSE 446 coursework demonstrating service contracts, desktop and console clients, REST and MVC web integration, and XML-backed message state. Original Windows testing reports show SOAP and REST round trips and message retrieval behavior. Eight project files were reviewed for source completeness; historical evidence and limitations are described in the case study. [Browse the original project code, Visual Studio solutions and build instructions](projects/wcf-client-service/source/).

## Academic C++ case studies

Selected implementation work completed at ASU, presented as concise technical case studies.

| Project | Focus | Earlier recorded test results |
| --- | --- | --- |
| [Intermediate Representation Generator](https://github.com/LevelSixty8/procedural-level-map-generator/blob/main/projects/intermediate-representation.md) | Parsing, intermediate representation and control-flow execution | 201/201 |
| [Polynomial Processor](https://github.com/LevelSixty8/procedural-level-map-generator/blob/main/projects/polynomial-processor.md) | Expression parsing, semantic validation and evaluation | 154/154 |
| [Graph Algorithms](https://github.com/LevelSixty8/procedural-level-map-generator/blob/main/projects/graph-algorithms.md) | Graph traversal and shortest-path computation | 221/221 valid-graph cases |

All three projects compiled again during the portfolio review. Graph Algorithms also passed a shortest-path smoke test. The original full test suites have historical results listed above. Course source and supplied frameworks are retained separately.

[GitHub profile](https://github.com/LevelSixty8)
