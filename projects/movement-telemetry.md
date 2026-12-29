# Directive Zero — Movement Telemetry and Reproducible Diagnosis

**C# · Unity · Event-driven instrumentation · Simulation validation**

## Engineering objective

Directive Zero is an independent Unity multiplayer game prototype. Its movement controller needed a way to compare configured behavior with observed simulation output, without treating expected movement as proof of actual movement.

I implemented development-only observational telemetry, separate from the controller's movement and authority decisions. The objective was to make movement discrepancies easier to reproduce, diagnose and validate from recorded observations.

## Implementation source

- [PlayerMovementTelemetry.cs](directive-zero/source/movement/PlayerMovementTelemetry.cs) — full original diagnostic observer.
- [FirstPersonMotor.cs](directive-zero/source/movement/FirstPersonMotor.cs) — original locomotion controller; the `UpdateDash` method emits actual and requested displacement, elapsed simulation time, and collision flags around `CharacterController.Move`.

Both are unchanged files from the December 1 gameplay checkpoint. [Browse the source bundle and provenance](directive-zero/).

## Implementation

- Sample position and elapsed frame time to derive actual displacement and velocity; record acceleration, stopping, reversal and jump measurements.
- Observe movement lifecycle events at controller boundaries. Collect event duration, requested versus observed displacement, path length and collision outcomes.
- Distinguish a level-ground landing from an elevated landing, and separate movement trials affected by other movement states. This helps avoid comparing unlike observations.
- Keep instrumentation observational and scoped to the locally controlled player; emit completed trial summaries for debugging without changing the gameplay controller.

The event-based telemetry implementation is published above as selected source from the private Unity development project. The excerpt below is a **historical runtime observation from an earlier movement checkpoint**, not a run of that final source revision.

## Recorded diagnostic example

One representative level landing trial, from a November 30, 2026 Unity host console log:

| Measurement | Configured / target | Observed |
| --- | --- | --- |
| Jump height | 1.500 m | 1.485 m |
| Airborne acceleration | −19.000 m/s² gravity | −19.000 m/s² |
| Time to apex | — | 0.397 s |
| Total airtime | — | 0.795 s |
| Landing height delta | — | 0.000 m |

Sanitized excerpt from the original log (selected fields; values unchanged):

```text
ConfiguredJumpHeight=1.500 m, ConfiguredGravity=-19.000 m/s²,
MeasuredHeight=1.485 m, HeightError=-0.015 m,
TimeToApex=0.397 s, TotalAirtime=0.795 s,
LandingHeightDelta=0.000 m, LevelLanding=True,
MeasuredAirborneAcceleration=-19.000 m/s².
```

This trial measured 0.015 m below the configured target, a 1% absolute height deviation **for this individual sample**. The zero landing height delta identifies a comparable flat-ground trial. Other observed jumps had different landing elevations or timing effects and should not be pooled indiscriminately.

A separate ground acceleration log recorded a configured maximum of 7.000 m/s, a 95% target of 6.650 m/s, and 0.137 seconds to reach that threshold.

## What this demonstrates

- C# instrumentation and event-driven observation.
- Measurement of actual versus configured motion in a simulation.
- Diagnosis using logged evidence and like-for-like test conditions.
- Separation of observational diagnostics from application behavior.

The complete Unity project and full logs are retained separately. The historical runtime observation is not a fresh build, an exhaustive test suite, physical equipment integration, or proof of universal accuracy.

For a related reproducible testing example, see the public [procedural map generator](https://github.com/LevelSixty8/procedural-level-map-generator) and its [automated validation run](https://github.com/LevelSixty8/procedural-level-map-generator/actions/runs/50152141812), covering 600 seed/profile/party configurations plus separate fallback fixtures.

## Related Unity system

[Server-authoritative per-player rewards](networked-rewards.md) — original networking components, virtual reward transaction and historical host/client validation.

[Return to Project Portfolio](../README.md)
