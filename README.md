# Project Portfolio

Selected projects by John Johnson, focused on software engineering, automated testing and gameplay programming.

## Featured project

### [Directive Zero — Procedural Level Map Generator](https://github.com/LevelSixty8/procedural-level-map-generator)

**C# · .NET 8 · JavaScript · HTML/CSS**

An interactive, standalone prototype developed for Directive Zero, an independent game currently in development. The browser-based viewer communicates with a C# backend through HTTP and JSON to generate maps, navigate branching routes and export reproducible replays.

- Built seeded procedural generation and an interactive map viewer.
- Implemented graph validation, progression rules and deterministic replay.
- Developed automated acceptance checks for route connectivity, traversal, checkpoints and fallback behavior.

The [GitHub Actions validation run](https://github.com/LevelSixty8/procedural-level-map-generator/actions/runs/50152141812) completed successfully. Its acceptance matrix covered 600 configurations across three map profiles, 50 seeds and four party sizes. Separate forced-fallback checks verified rejection, fallback selection and exhaustion behavior.

| Explore | Link |
| --- | --- |
| Run the prototype | [Setup and usage instructions](https://github.com/LevelSixty8/procedural-level-map-generator#getting-started) |
| Browser interface | [JavaScript viewer](https://github.com/LevelSixty8/procedural-level-map-generator/blob/c9e456b02ea94e00a30e521cdd2477480a819e93/ConsoleApp/Viewer/map.js) |
| C# backend | [HTTP and JSON handling](https://github.com/LevelSixty8/procedural-level-map-generator/blob/c9e456b02ea94e00a30e521cdd2477480a819e93/ConsoleApp/Program.cs) |
| Validation and replay | [Acceptance checks](https://github.com/LevelSixty8/procedural-level-map-generator/blob/c9e456b02ea94e00a30e521cdd2477480a819e93/ConsoleApp/Acceptance.cs) |

## Selected academic projects

These C++ case studies document implementation work completed at Arizona State University.

| Project | Focus | Earlier recorded test results |
| --- | --- | --- |
| [Intermediate Representation Generator](https://github.com/LevelSixty8/procedural-level-map-generator/blob/main/projects/intermediate-representation.md) | Parsing, intermediate representation and control-flow execution | 201/201 |
| [Polynomial Processor](https://github.com/LevelSixty8/procedural-level-map-generator/blob/main/projects/polynomial-processor.md) | Expression parsing, semantic validation and evaluation | 154/154 |
| [Graph Algorithms](https://github.com/LevelSixty8/procedural-level-map-generator/blob/main/projects/graph-algorithms.md) | Graph traversal and shortest-path computation | 221/221 valid-graph cases |

The academic projects compiled again during the portfolio review. The graph project also passed a shortest-path smoke test. The original complete test suites were not rerun in that review. The coursework is presented as case studies, with source and course-supplied frameworks retained separately.

## Areas of interest

- Full-stack and general software engineering
- Software testing, validation and reproducibility
- Gameplay programming and C# systems development

[GitHub profile](https://github.com/LevelSixty8)
