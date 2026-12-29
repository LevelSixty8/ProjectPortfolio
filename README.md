# Project Portfolio

John Johnson | Computer Science, Arizona State University

Selected software engineering work in C#, JavaScript and C++. Explore project source, technical documentation and recorded validation by area of engineering.

- [Software engineering and full-stack](#software-engineering-and-full-stack)
- [Software testing and quality assurance](#software-testing-and-quality-assurance)
- [Gameplay programming](#gameplay-programming)
- [Academic service development](#academic-service-development)
- [C++ algorithms and language processing](#c-algorithms-and-language-processing)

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
- [C++ algorithms and language processing](#c-algorithms-and-language-processing) — parsing, program execution and graph algorithms.
- [Unity multiplayer reward state](projects/networked-rewards.md) — server-authoritative state, duplicate claim protection and rollback path.

## Software testing and quality assurance

The map generator includes automated acceptance checks for graph connectivity, traversal, progression, deterministic replay and fallback behavior.

- [Acceptance checks](https://github.com/LevelSixty8/procedural-level-map-generator/blob/c9e456b02ea94e00a30e521cdd2477480a819e93/ConsoleApp/Acceptance.cs) — 600 configurations across three map profiles, 50 seeds and four party sizes.
- [Successful GitHub Actions run](https://github.com/LevelSixty8/procedural-level-map-generator/actions/runs/50152141812) — recorded result for the acceptance matrix.
- The acceptance code also contains separate forced-fallback fixtures that verify rejection, ordered fallback selection and exhaustion.
- [Movement telemetry and reproducible diagnosis](projects/movement-telemetry.md) — C# diagnostic instrumentation and a historical comparison of configured versus observed simulated motion.

[C#/.NET client and service integration](projects/wcf-client-service.md) documents historical functional checks for SOAP, REST/MVC and message retrieval. [C++ algorithms and language processing](#c-algorithms-and-language-processing) provide additional examples of testing and validation.

## Gameplay programming

The Directive Zero prototype demonstrates C# gameplay systems for procedural level generation, branching routes, map progression and deterministic replays.

- [Project and setup instructions](https://github.com/LevelSixty8/procedural-level-map-generator)
- [Generation and replay implementation](https://github.com/LevelSixty8/procedural-level-map-generator/blob/c9e456b02ea94e00a30e521cdd2477480a819e93/ConsoleApp/Program.cs)
- [Map viewer](https://github.com/LevelSixty8/procedural-level-map-generator/blob/c9e456b02ea94e00a30e521cdd2477480a819e93/ConsoleApp/Viewer/map.js)
- [Movement telemetry source and technical documentation](projects/movement-telemetry.md) — event-based diagnostics of simulated movement.
- [Server-authoritative per-player rewards](projects/networked-rewards.md) — replicated state and historical two-player validation.
- [Selected Unity source](projects/directive-zero/) — movement and multiplayer reward components.

## Academic service development

### [C#/.NET client and service integration](projects/wcf-client-service.md)

**C# · .NET Framework 4.8 · WCF · SOAP/WSDL · REST · ASP.NET MVC · Windows Forms · XML**

ASU CSE 446 coursework demonstrating service contracts, desktop and console clients, REST and MVC web integration, and XML-backed message state. Original Windows testing reports show SOAP and REST round trips and message retrieval behavior. Eight project files were reviewed for source completeness; historical evidence and limitations are described in the case study. [Browse the original project code, Visual Studio solutions and build instructions](projects/wcf-client-service/source/).

<a id="academic-c-case-studies"></a>

## C++ algorithms and language processing

Selected implementation work completed at ASU, with implementation source, technical documentation and recorded validation.

| Project | Technical overview | Source / validation |
| --- | --- | --- |
| Graph Algorithms | [Adjacency matrices, degree analysis and shortest paths](https://github.com/LevelSixty8/procedural-level-map-generator/blob/main/projects/graph-algorithms.md) | [Original source, build instructions and example](projects/cpp/graph-algorithms/) — standalone C++11 build and fresh smoke test verified. |
| Intermediate Representation Generator | [Parsing, instruction generation and control flow](https://github.com/LevelSixty8/procedural-level-map-generator/blob/main/projects/intermediate-representation.md) | [Student-authored parser and build notes](projects/cpp/intermediate-representation/) — private build and fresh fixture subset verified; course framework is not distributed. |
| Polynomial Processor | [Expression parsing, semantic validation and evaluation](https://github.com/LevelSixty8/procedural-level-map-generator/blob/main/projects/polynomial-processor.md) | [Student-authored parser and validation notes](projects/cpp/polynomial-processor/) — private build and fresh fixture subset verified; course framework is not distributed. |

The original coursework results remain documented in the technical overviews. The Graph Algorithms project is independently runnable from the published source. The Intermediate Representation Generator and Polynomial Processor are reviewable source samples, not standalone public builds. Instructor-owned frameworks, tests and other restricted course materials are excluded.

[GitHub profile](https://github.com/LevelSixty8)
