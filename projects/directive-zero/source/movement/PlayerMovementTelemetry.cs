using System;
using UnityEngine;
using DashEndReason = DirectiveZero.Gameplay.Player.FirstPersonMotor.DashEndReason;

namespace DirectiveZero.Gameplay.Player
{
    /// <summary>
    /// Development-only movement measurement companion.
    ///
    /// This component observes the real PlayerRoot displacement and input
    /// but never modifies movement, input, collision, or network authority.
    ///
    /// Ground telemetry measures:
    /// - actual horizontal speed;
    /// - maximum observed horizontal speed;
    /// - acceleration from rest;
    /// - stopping time and stopping distance;
    /// - strong direction reversals;
    /// - one-second travel distance;
    /// - diagonal top speed.
    ///
    /// Jump / gravity telemetry measures:
    /// - launch-frame motor velocity;
    /// - launch-frame observed vertical speed;
    /// - measured jump height;
    /// - time to apex;
    /// - total airtime;
    /// - landing vertical velocity;
    /// - landing height delta;
    /// - approximate observed airborne acceleration;
    /// - repeatability across clean level-ground jump samples.
    ///
    /// Dash measurements are sampled at the motor's movement boundaries.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInputReader))]
    [RequireComponent(typeof(FirstPersonMotor))]
    public sealed class PlayerMovementTelemetry : MonoBehaviour
    {
        private const float InputThreshold = 0.01f;
        private const float DirectionRetentionDot = 0.95f;

        [Header("Telemetry")]
        [SerializeField]
        private bool telemetryEnabled = false;

        [SerializeField]
        private bool logCompletedTrials = true;

        [Header("Ground Measurement Thresholds")]
        [SerializeField, Range(0.5f, 1f)]
        private float targetSpeedFraction = 0.95f;

        [SerializeField, Min(0f)]
        private float stoppedSpeedThreshold = 0.1f;

        [SerializeField, Range(-1f, 0f)]
        private float reversalInputDotThreshold = -0.75f;

        [SerializeField, Range(0f, 1f)]
        private float minimumReversalStartSpeedFraction = 0.8f;

        [SerializeField, Min(0f)]
        private float minimumDiagonalSampleDuration = 0.5f;

        [Header("Jump Measurement Thresholds")]
        [Tooltip(
            "Maximum absolute height difference between jump start and " +
            "landing for the trial to count as a clean level-ground sample.")]
        [SerializeField, Min(0f)]
        private float levelLandingHeightTolerance = 0.10f;

        [Header("Live Readout")]
        [SerializeField]
        private float currentHorizontalSpeed;

        [SerializeField]
        private float maximumObservedHorizontalSpeed;

        [SerializeField]
        private float currentVerticalSpeed;

        [SerializeField]
        private float currentMotorVerticalVelocity;

        [SerializeField]
        private float currentJumpHeightAboveStart;

        [Header("Latest Ground Measurements")]
        [SerializeField]
        private float lastAccelerationTimeToTarget = -1f;

        [SerializeField]
        private float lastAccelerationDistance = -1f;

        [SerializeField]
        private float lastStoppingTime = -1f;

        [SerializeField]
        private float lastStoppingDistance = -1f;

        [SerializeField]
        private float lastReversalZeroCrossingTime = -1f;

        [SerializeField]
        private float lastReversalTimeToTarget = -1f;

        [SerializeField]
        private float lastOneSecondDistance = -1f;

        [SerializeField]
        private float lastDiagonalTopSpeed = -1f;

        [Header("Latest Jump Measurements")]
        [SerializeField]
        private float lastConfiguredLaunchVelocity = -1f;

        [SerializeField]
        private float lastLaunchFrameMotorVelocity = -1f;

        [SerializeField]
        private float lastLaunchFrameObservedVerticalSpeed = -1f;

        [SerializeField]
        private float lastMeasuredJumpHeight = -1f;

        [SerializeField]
        private float lastJumpHeightError = -1f;

        [SerializeField]
        private float lastJumpTimeToApex = -1f;

        [SerializeField]
        private float lastJumpApexTimeError = -1f;

        [SerializeField]
        private float lastJumpTotalAirtime = -1f;

        [SerializeField]
        private float lastJumpAirtimeError = -1f;

        [SerializeField]
        private float lastJumpLandingVerticalVelocity = -1f;

        [SerializeField]
        private float lastJumpLandingHeightDelta = -1f;

        [SerializeField]
        private bool lastJumpWasLevelLanding;

        [SerializeField]
        private bool lastJumpPreviousFrameWasGrounded;

        [SerializeField]
        private float lastMeasuredAirborneAcceleration = -1f;

        [Header("Jump Repeatability")]
        [SerializeField]
        private int completedJumpTrials;

        [SerializeField]
        private int validLevelJumpSamples;

        [SerializeField]
        private float averageMeasuredJumpHeight = -1f;

        [SerializeField]
        private float minimumMeasuredJumpHeight = -1f;

        [SerializeField]
        private float maximumMeasuredJumpHeight = -1f;

        [SerializeField]
        private float averageJumpTimeToApex = -1f;

        [SerializeField]
        private float minimumJumpTimeToApex = -1f;

        [SerializeField]
        private float maximumJumpTimeToApex = -1f;

        [SerializeField]
        private float averageJumpTotalAirtime = -1f;

        [SerializeField]
        private float minimumJumpTotalAirtime = -1f;

        [SerializeField]
        private float maximumJumpTotalAirtime = -1f;

        [Header("Dash-Affected Jump Trials")]
        [SerializeField] private int completedDashAffectedJumpTrials;
        [SerializeField] private float lastDashAffectedJumpHeight = -1f;
        [SerializeField] private float lastDashAffectedJumpAirtime = -1f;
        [SerializeField] private float lastDashAffectedJumpLandingHeightDelta = -1f;

        [Header("Dash Measurements")]
        [SerializeField] private int dashActivations;
        [SerializeField] private int groundedDashActivations;
        [SerializeField] private int airborneDashActivations;
        [SerializeField] private int completedDashes;
        [SerializeField] private int interruptedDashes;
        [SerializeField] private int collisionAffectedDashes;
        [SerializeField] private DashTrial lastDash;

        [Serializable]
        private struct DashTrial
        {
            public DashEndReason outcome;
            public bool startedGrounded;
            public float configuredDistance;
            public float configuredDuration;
            public float configuredSpeed;
            public float configuredCooldown;
            public double secondsSincePreviousActivation;
            public float elapsedSimulationTime;
            public Vector3 committedDirection;
            public Vector3 horizontalDisplacement;
            public float horizontalPathLength;
            public float observedAverageSpeed;
            public Vector3 actualDisplacementDirection;
            public float maximumAbsoluteElevationDeviation;
            public CollisionFlags collisionFlags;
            public bool collisionAffected;
            public Vector3 completionHorizontalVelocity;
            public float completionVerticalVelocity;
        }

        private DashTrial activeDash;
        private bool dashTrialActive;
        private float dashStartY;
        private double? previousDashActivationTime;
        private int lastDashMotionFrame = -1;
        private int dashHandoffJumpFrame = -1;
        private bool jumpAffectedByDash;
        private bool previousGroundSampleValid;

        private CharacterController characterController;
        private PlayerInputReader inputReader;
        private FirstPersonMotor motor;

        private Vector3 previousPosition;
        private Vector2 previousMoveInput;
        private Vector3 previousWorldInputDirection;

        private float previousHorizontalSpeed;
        private float previousMotorVerticalVelocity;
        private float previousObservedVerticalSpeed;

        private bool previousGrounded;
        private bool hasPreviousPosition;

        private bool accelerationTrialActive;
        private float accelerationElapsed;
        private float accelerationDistance;
        private Vector3 accelerationDirection;

        private bool stoppingTrialActive;
        private float stoppingElapsed;
        private float stoppingDistance;

        private bool reversalTrialActive;
        private float reversalElapsed;
        private float reversalZeroCrossingTime;
        private Vector3 reversalStartDirection;

        private bool oneSecondTrialActive;
        private float oneSecondElapsed;
        private float oneSecondDistance;
        private Vector3 oneSecondDirection;

        private bool diagonalTrialActive;
        private float diagonalElapsed;
        private float diagonalMaximumSpeed;

        private bool jumpTrialActive;
        private bool jumpHasLeftGround;
        private bool jumpApexRecorded;
        private bool jumpGravitySamplingReady;

        private bool jumpPreviousFrameWasGrounded;

        private float jumpStartY;
        private float jumpMaximumY;
        private float jumpElapsed;
        private float jumpApexTime;

        private float jumpLaunchMotorVelocity;
        private float jumpLaunchObservedVerticalSpeed;

        private float jumpObservedAccelerationSum;
        private int jumpObservedAccelerationSampleCount;

        private void Awake()
        {
            characterController =
                GetComponent<CharacterController>();

            inputReader =
                GetComponent<PlayerInputReader>();

            motor =
                GetComponent<FirstPersonMotor>();
        }

        private void OnEnable()
        {
            SynchronizeFrameBaseline();
            ResetActiveTrials();
            previousGroundSampleValid = !motor.IsDashing;
            motor.DashStarted += HandleDashStarted;
            motor.DashMoved += HandleDashMoved;
            motor.DashEnded += HandleDashEnded;
            motor.DashHandoffJumpLaunched += HandleDashHandoffJump;
        }

        private void OnDisable()
        {
            motor.DashStarted -= HandleDashStarted;
            motor.DashMoved -= HandleDashMoved;
            motor.DashEnded -= HandleDashEnded;
            motor.DashHandoffJumpLaunched -= HandleDashHandoffJump;

            HandleDashEnded(gameObject.activeInHierarchy
                ? DashEndReason.ObservationStopped
                : DashEndReason.Disabled);
            previousDashActivationTime = null;
        }

        private bool CanObserveMovement =>
            telemetryEnabled && isActiveAndEnabled &&
            inputReader.isActiveAndEnabled && motor.isActiveAndEnabled;

        private void HandleDashStarted(bool grounded, Vector3 direction)
        {
            if (!CanObserveMovement)
            {
                return;
            }

            lastDashMotionFrame = Time.frameCount;
            jumpAffectedByDash |= jumpTrialActive;

            double activationTime = Time.timeAsDouble - Time.deltaTime;
            activeDash = new DashTrial
            {
                startedGrounded = grounded,
                configuredDistance = motor.DashDistance,
                configuredDuration = motor.DashDuration,
                configuredSpeed = motor.DashDistance / motor.DashDuration,
                configuredCooldown = motor.DashCooldown,
                committedDirection = direction,
                secondsSincePreviousActivation = previousDashActivationTime.HasValue
                    ? activationTime - previousDashActivationTime.Value
                    : -1d
            };
            dashStartY = transform.position.y;
            previousDashActivationTime = activationTime;
            dashTrialActive = true;

            dashActivations++;
            if (grounded)
            {
                groundedDashActivations++;
            }
            else
            {
                airborneDashActivations++;
            }
        }

        private void HandleDashMoved(
            Vector3 displacement,
            Vector3 requestedDisplacement,
            float deltaTime,
            CollisionFlags collisions)
        {
            lastDashMotionFrame = Time.frameCount;
            if (!dashTrialActive)
            {
                return;
            }

            activeDash.elapsedSimulationTime += deltaTime;
            activeDash.collisionFlags |= collisions;
            // Below can report normal support. Measure changes to the requested
            // motion and record lateral/ceiling contacts independently of it.
            const float motionTolerance = 0.001f;
            activeDash.collisionAffected |=
                (collisions & (CollisionFlags.Sides | CollisionFlags.Above)) != 0 ||
                (displacement - requestedDisplacement).sqrMagnitude >
                    motionTolerance * motionTolerance;

            activeDash.maximumAbsoluteElevationDeviation = Mathf.Max(
                activeDash.maximumAbsoluteElevationDeviation,
                Mathf.Abs(transform.position.y - dashStartY));

            displacement.y = 0f;
            activeDash.horizontalDisplacement += displacement;
            activeDash.horizontalPathLength += displacement.magnitude;
        }

        private void HandleDashEnded(DashEndReason reason)
        {
            if (!dashTrialActive)
            {
                return;
            }

            dashTrialActive = false;
            activeDash.outcome = reason;
            activeDash.actualDisplacementDirection = activeDash.horizontalDisplacement.normalized;
            activeDash.observedAverageSpeed = activeDash.elapsedSimulationTime > 0f
                ? activeDash.horizontalPathLength / activeDash.elapsedSimulationTime
                : 0f;

            if (reason == DashEndReason.Completed)
            {
                completedDashes++;
                activeDash.completionHorizontalVelocity = motor.HorizontalVelocity;
                activeDash.completionVerticalVelocity = motor.VerticalVelocity;
            }
            else
            {
                interruptedDashes++;
                ResetActiveTrials();
            }

            if (activeDash.collisionAffected)
            {
                collisionAffectedDashes++;
            }

            lastDash = activeDash;
            if (logCompletedTrials)
            {
                Debug.Log(
                    $"[{nameof(PlayerMovementTelemetry)}] Dash on '{name}'. {FormatLastDash()}",
                    this);
            }
        }

        private void HandleDashHandoffJump()
        {
            if (CanObserveMovement)
            {
                dashHandoffJumpFrame = Time.frameCount;
            }
        }

        private void StopDashObservation()
        {
            HandleDashEnded(DashEndReason.ObservationStopped);
            previousDashActivationTime = null;
        }

        private string FormatLastDash()
        {
            if (completedDashes + interruptedDashes == 0)
            {
                return "No dash outcomes recorded.";
            }

            string interval = lastDash.secondsSincePreviousActivation >= 0d
                ? $"{lastDash.secondsSincePreviousActivation:F3} s"
                : "unavailable";
            string completionVelocity = lastDash.outcome == DashEndReason.Completed
                ? $"{lastDash.completionHorizontalVelocity.ToString("F3")} m/s horizontal, " +
                  $"{lastDash.completionVerticalVelocity:F3} m/s vertical"
                : "unavailable";

            return
                $"Outcome={lastDash.outcome}, StartedGrounded={lastDash.startedGrounded}, " +
                $"Configured={lastDash.configuredDistance:F3} m / " +
                $"{lastDash.configuredDuration:F3} s / {lastDash.configuredSpeed:F3} m/s, " +
                $"Cooldown={lastDash.configuredCooldown:F3} s, ActivationInterval={interval}, " +
                $"ElapsedSimulationTime={lastDash.elapsedSimulationTime:F3} s, " +
                $"NetDisplacement={lastDash.horizontalDisplacement.ToString("F3")} m " +
                $"({lastDash.horizontalDisplacement.magnitude:F3} m), " +
                $"PathLength={lastDash.horizontalPathLength:F3} m, " +
                $"AverageSpeed={lastDash.observedAverageSpeed:F3} m/s, " +
                $"MaxElevationDeviation={lastDash.maximumAbsoluteElevationDeviation:F3} m, " +
                $"CommittedDirection={lastDash.committedDirection.ToString("F3")}, " +
                $"ActualDirection={lastDash.actualDisplacementDirection.ToString("F3")}, " +
                $"CollisionAffected={lastDash.collisionAffected}, " +
                $"CollisionFlags={lastDash.collisionFlags}, CompletionVelocity={completionVelocity}.";
        }

        private void LateUpdate()
        {
            float deltaTime =
                Time.deltaTime;

            if (deltaTime <= 0f)
            {
                return;
            }

            Vector3 currentPosition =
                transform.position;

            if (!hasPreviousPosition)
            {
                previousPosition =
                    currentPosition;

                previousMotorVerticalVelocity =
                    motor.VerticalVelocity;

                previousObservedVerticalSpeed =
                    0f;

                previousGrounded =
                    characterController.isGrounded;

                hasPreviousPosition =
                    true;

                return;
            }

            Vector3 frameStartPosition =
                previousPosition;

            Vector3 fullDisplacement =
                currentPosition -
                frameStartPosition;

            previousPosition =
                currentPosition;

            Vector3 horizontalDisplacement =
                fullDisplacement;

            horizontalDisplacement.y =
                0f;

            Vector3 actualHorizontalVelocity =
                horizontalDisplacement /
                deltaTime;

            currentHorizontalSpeed =
                actualHorizontalVelocity.magnitude;

            currentVerticalSpeed =
                fullDisplacement.y /
                deltaTime;

            currentMotorVerticalVelocity =
                motor.VerticalVelocity;

            /*
             * NetworkPlayerOwnership enables PlayerInputReader only for
             * the locally controlled PlayerRoot. This prevents a peer from
             * producing telemetry for replicated remote players.
             */
            if (!CanObserveMovement)
            {
                if (!telemetryEnabled || !inputReader.isActiveAndEnabled)
                {
                    StopDashObservation();
                }
                ResetActiveTrials();

                previousMoveInput =
                    Vector2.zero;

                previousWorldInputDirection =
                    Vector3.zero;

                previousHorizontalSpeed =
                    currentHorizontalSpeed;

                previousMotorVerticalVelocity =
                    currentMotorVerticalVelocity;

                previousObservedVerticalSpeed =
                    currentVerticalSpeed;

                previousGrounded =
                    characterController.isGrounded;

                return;
            }

            // Dash and ordinary movement can share a frame. Drop the whole
            // mixed frame from ground trials and from their transition baseline.
            bool dashFrame = lastDashMotionFrame == Time.frameCount || motor.IsDashing;
            if (!dashFrame)
            {
                maximumObservedHorizontalSpeed =
                    Mathf.Max(maximumObservedHorizontalSpeed, currentHorizontalSpeed);
            }

            Vector2 moveInput =
                inputReader.Move;

            if (moveInput.sqrMagnitude > 1f)
            {
                moveInput.Normalize();
            }

            bool hasInput =
                moveInput.sqrMagnitude >
                InputThreshold;

            bool hadInput =
                previousMoveInput.sqrMagnitude >
                InputThreshold;

            Vector3 worldInputDirection =
                GetWorldInputDirection(
                    moveInput);

            bool grounded = dashFrame ? motor.IsGrounded : characterController.isGrounded;

            DetectJumpStart(
                frameStartPosition.y,
                currentMotorVerticalVelocity,
                currentVerticalSpeed);

            if (jumpTrialActive && (dashFrame || dashHandoffJumpFrame == Time.frameCount))
            {
                jumpAffectedByDash = true;
            }

            UpdateJumpTrial(
                currentPosition.y,
                grounded,
                currentMotorVerticalVelocity,
                currentVerticalSpeed,
                deltaTime);

            if (dashFrame)
            {
                ResetGroundTrials();
            }
            else
            {
                if (previousGroundSampleValid)
                {
                    DetectTrialStarts(
                        moveInput,
                        worldInputDirection,
                        hasInput,
                        hadInput,
                        grounded);
                }

                UpdateAccelerationTrial(
                    horizontalDisplacement,
                    worldInputDirection,
                    hasInput,
                    grounded,
                    deltaTime);

                UpdateStoppingTrial(
                    horizontalDisplacement,
                    hasInput,
                    grounded,
                    deltaTime);

                UpdateReversalTrial(
                    actualHorizontalVelocity,
                    worldInputDirection,
                    hasInput,
                    grounded,
                    deltaTime);

                UpdateOneSecondTrial(
                    horizontalDisplacement,
                    worldInputDirection,
                    hasInput,
                    grounded,
                    deltaTime);

                UpdateDiagonalTrial(
                    moveInput,
                    grounded,
                    deltaTime);
            }

            previousGroundSampleValid = !dashFrame;
            previousMoveInput =
                moveInput;

            previousWorldInputDirection =
                worldInputDirection;

            previousHorizontalSpeed =
                currentHorizontalSpeed;

            previousMotorVerticalVelocity =
                currentMotorVerticalVelocity;

            previousObservedVerticalSpeed =
                currentVerticalSpeed;

            previousGrounded =
                grounded;
        }

        private void DetectTrialStarts(
            Vector2 moveInput,
            Vector3 worldInputDirection,
            bool hasInput,
            bool hadInput,
            bool grounded)
        {
            if (!grounded)
            {
                return;
            }

            float targetSpeed =
                motor.MoveSpeed *
                targetSpeedFraction;

            if (!hadInput &&
                hasInput &&
                previousHorizontalSpeed <=
                stoppedSpeedThreshold)
            {
                StartAccelerationTrial(
                    worldInputDirection);

                StartOneSecondTrial(
                    worldInputDirection);
            }

            if (hadInput &&
                !hasInput &&
                previousHorizontalSpeed >
                stoppedSpeedThreshold)
            {
                StartStoppingTrial();
            }

            if (hadInput &&
                hasInput)
            {
                Vector2 previousDirection =
                    previousMoveInput.normalized;

                Vector2 currentDirection =
                    moveInput.normalized;

                float inputDirectionDot =
                    Vector2.Dot(
                        previousDirection,
                        currentDirection);

                if (inputDirectionDot <=
                        reversalInputDotThreshold &&
                    previousHorizontalSpeed >=
                        targetSpeed *
                        minimumReversalStartSpeedFraction &&
                    previousWorldInputDirection.sqrMagnitude >
                        0f)
                {
                    StartReversalTrial(
                        previousWorldInputDirection);
                }
            }
        }

        private void StartAccelerationTrial(
            Vector3 direction)
        {
            accelerationTrialActive =
                true;

            accelerationElapsed =
                0f;

            accelerationDistance =
                0f;

            accelerationDirection =
                direction;
        }

        private void UpdateAccelerationTrial(
            Vector3 displacement,
            Vector3 worldInputDirection,
            bool hasInput,
            bool grounded,
            float deltaTime)
        {
            if (!accelerationTrialActive)
            {
                return;
            }

            if (!grounded ||
                !hasInput ||
                Vector3.Dot(
                    accelerationDirection,
                    worldInputDirection) <
                DirectionRetentionDot)
            {
                accelerationTrialActive =
                    false;

                return;
            }

            accelerationElapsed +=
                deltaTime;

            accelerationDistance +=
                displacement.magnitude;

            float targetSpeed =
                motor.MoveSpeed *
                targetSpeedFraction;

            if (currentHorizontalSpeed <
                targetSpeed)
            {
                return;
            }

            lastAccelerationTimeToTarget =
                accelerationElapsed;

            lastAccelerationDistance =
                accelerationDistance;

            accelerationTrialActive =
                false;

            if (logCompletedTrials)
            {
                Debug.Log(
                    $"[{nameof(PlayerMovementTelemetry)}] " +
                    $"Ground acceleration on '{name}'. " +
                    $"ConfiguredTopSpeed={motor.MoveSpeed:F3} m/s, " +
                    $"Target={targetSpeed:F3} m/s " +
                    $"({targetSpeedFraction:P0}), " +
                    $"TimeToTarget=" +
                    $"{lastAccelerationTimeToTarget:F3} s, " +
                    $"Distance=" +
                    $"{lastAccelerationDistance:F3} m, " +
                    $"ConfiguredAcceleration=" +
                    $"{motor.GroundAcceleration:F3} m/s².",
                    this);
            }
        }

        private void StartStoppingTrial()
        {
            stoppingTrialActive =
                true;

            stoppingElapsed =
                0f;

            stoppingDistance =
                0f;
        }

        private void UpdateStoppingTrial(
            Vector3 displacement,
            bool hasInput,
            bool grounded,
            float deltaTime)
        {
            if (!stoppingTrialActive)
            {
                return;
            }

            if (!grounded ||
                hasInput)
            {
                stoppingTrialActive =
                    false;

                return;
            }

            stoppingElapsed +=
                deltaTime;

            stoppingDistance +=
                displacement.magnitude;

            if (currentHorizontalSpeed >
                stoppedSpeedThreshold)
            {
                return;
            }

            lastStoppingTime =
                stoppingElapsed;

            lastStoppingDistance =
                stoppingDistance;

            stoppingTrialActive =
                false;

            if (logCompletedTrials)
            {
                Debug.Log(
                    $"[{nameof(PlayerMovementTelemetry)}] " +
                    $"Ground stop on '{name}'. " +
                    $"StopThreshold=" +
                    $"{stoppedSpeedThreshold:F3} m/s, " +
                    $"TimeToStop=" +
                    $"{lastStoppingTime:F3} s, " +
                    $"StoppingDistance=" +
                    $"{lastStoppingDistance:F3} m, " +
                    $"ConfiguredDeceleration=" +
                    $"{motor.GroundDeceleration:F3} m/s².",
                    this);
            }
        }

        private void StartReversalTrial(
            Vector3 startingDirection)
        {
            reversalTrialActive =
                true;

            reversalElapsed =
                0f;

            reversalZeroCrossingTime =
                -1f;

            reversalStartDirection =
                startingDirection.normalized;
        }

        private void UpdateReversalTrial(
            Vector3 actualHorizontalVelocity,
            Vector3 worldInputDirection,
            bool hasInput,
            bool grounded,
            float deltaTime)
        {
            if (!reversalTrialActive)
            {
                return;
            }

            if (!grounded ||
                !hasInput)
            {
                reversalTrialActive =
                    false;

                return;
            }

            float oppositeDirectionDot =
                Vector3.Dot(
                    worldInputDirection,
                    -reversalStartDirection);

            if (oppositeDirectionDot <
                -reversalInputDotThreshold)
            {
                reversalTrialActive =
                    false;

                return;
            }

            reversalElapsed +=
                deltaTime;

            float signedSpeed =
                Vector3.Dot(
                    actualHorizontalVelocity,
                    reversalStartDirection);

            if (reversalZeroCrossingTime < 0f &&
                signedSpeed <= 0f)
            {
                reversalZeroCrossingTime =
                    reversalElapsed;
            }

            float targetOppositeSpeed =
                motor.MoveSpeed *
                targetSpeedFraction;

            if (signedSpeed >
                -targetOppositeSpeed)
            {
                return;
            }

            lastReversalZeroCrossingTime =
                reversalZeroCrossingTime;

            lastReversalTimeToTarget =
                reversalElapsed;

            reversalTrialActive =
                false;

            if (logCompletedTrials)
            {
                Debug.Log(
                    $"[{nameof(PlayerMovementTelemetry)}] " +
                    $"Ground reversal on '{name}'. " +
                    $"ConfiguredTopSpeed=" +
                    $"{motor.MoveSpeed:F3} m/s, " +
                    $"ZeroCrossing=" +
                    $"{lastReversalZeroCrossingTime:F3} s, " +
                    $"TimeToOppositeTarget=" +
                    $"{lastReversalTimeToTarget:F3} s, " +
                    $"GroundAcceleration=" +
                    $"{motor.GroundAcceleration:F3} m/s², " +
                    $"GroundDeceleration=" +
                    $"{motor.GroundDeceleration:F3} m/s², " +
                    $"GroundReversalResponse=" +
                    $"{motor.GroundReversalResponse:F3} m/s².",
                    this);
            }
        }

        private void StartOneSecondTrial(
            Vector3 direction)
        {
            oneSecondTrialActive =
                true;

            oneSecondElapsed =
                0f;

            oneSecondDistance =
                0f;

            oneSecondDirection =
                direction;
        }

        private void UpdateOneSecondTrial(
            Vector3 displacement,
            Vector3 worldInputDirection,
            bool hasInput,
            bool grounded,
            float deltaTime)
        {
            if (!oneSecondTrialActive)
            {
                return;
            }

            if (!grounded ||
                !hasInput ||
                Vector3.Dot(
                    oneSecondDirection,
                    worldInputDirection) <
                DirectionRetentionDot)
            {
                oneSecondTrialActive =
                    false;

                return;
            }

            oneSecondElapsed +=
                deltaTime;

            oneSecondDistance +=
                displacement.magnitude;

            if (oneSecondElapsed < 1f)
            {
                return;
            }

            lastOneSecondDistance =
                oneSecondDistance;

            oneSecondTrialActive =
                false;

            if (logCompletedTrials)
            {
                Debug.Log(
                    $"[{nameof(PlayerMovementTelemetry)}] " +
                    $"One-second ground run on '{name}'. " +
                    $"Distance=" +
                    $"{lastOneSecondDistance:F3} m, " +
                    $"ConfiguredTopSpeed=" +
                    $"{motor.MoveSpeed:F3} m/s.",
                    this);
            }
        }

        private void UpdateDiagonalTrial(
            Vector2 moveInput,
            bool grounded,
            float deltaTime)
        {
            bool diagonalInput =
                grounded &&
                Mathf.Abs(moveInput.x) >
                    InputThreshold &&
                Mathf.Abs(moveInput.y) >
                    InputThreshold;

            if (diagonalInput)
            {
                if (!diagonalTrialActive)
                {
                    diagonalTrialActive =
                        true;

                    diagonalElapsed =
                        0f;

                    diagonalMaximumSpeed =
                        0f;
                }

                diagonalElapsed +=
                    deltaTime;

                diagonalMaximumSpeed =
                    Mathf.Max(
                        diagonalMaximumSpeed,
                        currentHorizontalSpeed);

                return;
            }

            if (!diagonalTrialActive)
            {
                return;
            }

            if (diagonalElapsed >=
                minimumDiagonalSampleDuration)
            {
                lastDiagonalTopSpeed =
                    diagonalMaximumSpeed;

                if (logCompletedTrials)
                {
                    Debug.Log(
                        $"[{nameof(PlayerMovementTelemetry)}] " +
                        $"Diagonal ground run on '{name}'. " +
                        $"Duration=" +
                        $"{diagonalElapsed:F3} s, " +
                        $"MaximumSpeed=" +
                        $"{lastDiagonalTopSpeed:F3} m/s, " +
                        $"ConfiguredTopSpeed=" +
                        $"{motor.MoveSpeed:F3} m/s.",
                        this);
                }
            }

            diagonalTrialActive =
                false;
        }

        private void DetectJumpStart(
            float frameStartY,
            float motorVerticalVelocity,
            float observedVerticalSpeed)
        {
            if (jumpTrialActive)
            {
                return;
            }

            /*
             * A jump creates a negative/zero -> positive motor-velocity
             * transition. This continues to work for ordinary jumps,
             * coyote-time jumps, and buffered jumps without requiring the
             * telemetry component to participate in jump execution.
             */
            bool launchedThisFrame =
                motorVerticalVelocity > 0f &&
                previousMotorVerticalVelocity <= 0f;

            if (!launchedThisFrame)
            {
                return;
            }

            jumpTrialActive =
                true;

            jumpAffectedByDash = false;

            jumpHasLeftGround =
                false;

            jumpApexRecorded =
                false;

            jumpGravitySamplingReady =
                false;

            jumpPreviousFrameWasGrounded =
                previousGrounded;

            jumpStartY =
                frameStartY;

            jumpMaximumY =
                frameStartY;

            jumpElapsed =
                0f;

            jumpApexTime =
                -1f;

            jumpLaunchMotorVelocity =
                motorVerticalVelocity;

            jumpLaunchObservedVerticalSpeed =
                observedVerticalSpeed;

            jumpObservedAccelerationSum =
                0f;

            jumpObservedAccelerationSampleCount =
                0;

            currentJumpHeightAboveStart =
                0f;
        }

        private void UpdateJumpTrial(
            float currentY,
            bool grounded,
            float motorVerticalVelocity,
            float observedVerticalSpeed,
            float deltaTime)
        {
            if (!jumpTrialActive)
            {
                currentJumpHeightAboveStart =
                    0f;

                return;
            }

            jumpElapsed +=
                deltaTime;

            jumpMaximumY =
                Mathf.Max(
                    jumpMaximumY,
                    currentY);

            currentJumpHeightAboveStart =
                Mathf.Max(
                    0f,
                    currentY -
                    jumpStartY);

            if (!grounded)
            {
                jumpHasLeftGround =
                    true;

                /*
                 * Skip the launch frame itself. From the next clean
                 * airborne frame onward, displacement-derived vertical
                 * speed can estimate the actual acceleration experienced
                 * by the PlayerRoot.
                 */
                if (jumpGravitySamplingReady && !jumpAffectedByDash)
                {
                    float observedAcceleration =
                        (observedVerticalSpeed -
                         previousObservedVerticalSpeed) /
                        deltaTime;

                    jumpObservedAccelerationSum +=
                        observedAcceleration;

                    jumpObservedAccelerationSampleCount++;
                }
                else
                {
                    jumpGravitySamplingReady =
                        true;
                }
            }

            /*
             * Interpolate the vertical-velocity zero crossing instead of
             * simply assigning the whole current frame to the ascent.
             * This gives a more stable apex-time measurement across
             * slightly different frame rates.
             */
            if (!jumpAffectedByDash &&
                !jumpApexRecorded &&
                previousMotorVerticalVelocity > 0f &&
                motorVerticalVelocity <= 0f)
            {
                float denominator =
                    previousMotorVerticalVelocity -
                    motorVerticalVelocity;

                float crossingFraction =
                    denominator > 0f
                        ? previousMotorVerticalVelocity /
                          denominator
                        : 1f;

                crossingFraction =
                    Mathf.Clamp01(
                        crossingFraction);

                jumpApexTime =
                    (jumpElapsed -
                     deltaTime) +
                    deltaTime *
                    crossingFraction;

                jumpApexRecorded =
                    true;
            }

            if (!jumpHasLeftGround ||
                !grounded)
            {
                return;
            }

            CompleteJumpTrial(
                currentY,
                motorVerticalVelocity);

            jumpTrialActive =
                false;

            currentJumpHeightAboveStart =
                0f;
        }

        private void CompleteJumpTrial(
            float landingY,
            float landingVerticalVelocity)
        {
            completedJumpTrials++;
            if (jumpAffectedByDash)
            {
                completedDashAffectedJumpTrials++;
                lastDashAffectedJumpHeight = Mathf.Max(0f, jumpMaximumY - jumpStartY);
                lastDashAffectedJumpAirtime = jumpElapsed;
                lastDashAffectedJumpLandingHeightDelta = landingY - jumpStartY;
                if (logCompletedTrials)
                {
                    Debug.Log(
                        $"[{nameof(PlayerMovementTelemetry)}] Dash-affected jump on '{name}'. " +
                        $"MeasuredHeight={lastDashAffectedJumpHeight:F3} m, " +
                        $"TotalAirtime={lastDashAffectedJumpAirtime:F3} s, " +
                        $"LandingHeightDelta={lastDashAffectedJumpLandingHeightDelta:F3} m.",
                        this);
                }

                return;
            }

            float configuredLaunchVelocity =
                CalculateConfiguredLaunchVelocity();

            float theoreticalApexTime =
                CalculateTheoreticalApexTime(
                    configuredLaunchVelocity);

            float theoreticalLevelAirtime =
                theoreticalApexTime >= 0f
                    ? theoreticalApexTime * 2f
                    : -1f;

            lastConfiguredLaunchVelocity =
                configuredLaunchVelocity;

            lastLaunchFrameMotorVelocity =
                jumpLaunchMotorVelocity;

            lastLaunchFrameObservedVerticalSpeed =
                jumpLaunchObservedVerticalSpeed;

            lastMeasuredJumpHeight =
                Mathf.Max(
                    0f,
                    jumpMaximumY -
                    jumpStartY);

            lastJumpHeightError =
                lastMeasuredJumpHeight -
                motor.JumpHeight;

            lastJumpTimeToApex =
                jumpApexRecorded
                    ? jumpApexTime
                    : -1f;

            lastJumpApexTimeError =
                jumpApexRecorded &&
                theoreticalApexTime >= 0f
                    ? lastJumpTimeToApex -
                      theoreticalApexTime
                    : -1f;

            lastJumpTotalAirtime =
                jumpElapsed;

            lastJumpLandingVerticalVelocity =
                landingVerticalVelocity;

            lastJumpLandingHeightDelta =
                landingY -
                jumpStartY;

            lastJumpWasLevelLanding =
                Mathf.Abs(
                    lastJumpLandingHeightDelta) <=
                levelLandingHeightTolerance;

            lastJumpPreviousFrameWasGrounded =
                jumpPreviousFrameWasGrounded;

            lastJumpAirtimeError =
                lastJumpWasLevelLanding &&
                theoreticalLevelAirtime >= 0f
                    ? lastJumpTotalAirtime -
                      theoreticalLevelAirtime
                    : -1f;

            lastMeasuredAirborneAcceleration =
                jumpObservedAccelerationSampleCount > 0
                    ? jumpObservedAccelerationSum /
                      jumpObservedAccelerationSampleCount
                    : -1f;

            if (lastJumpWasLevelLanding)
            {
                AddLevelJumpRepeatabilitySample(
                    lastMeasuredJumpHeight,
                    lastJumpTimeToApex,
                    lastJumpTotalAirtime);
            }

            if (logCompletedTrials)
            {
                Debug.Log(
                    $"[{nameof(PlayerMovementTelemetry)}] " +
                    $"Jump on '{name}'. " +
                    $"ConfiguredJumpHeight=" +
                    $"{motor.JumpHeight:F3} m, " +
                    $"ConfiguredGravity=" +
                    $"{motor.Gravity:F3} m/s², " +
                    $"ConfiguredLaunchVelocity=" +
                    $"{lastConfiguredLaunchVelocity:F3} m/s, " +
                    $"LaunchFrameMotorVelocity=" +
                    $"{lastLaunchFrameMotorVelocity:F3} m/s, " +
                    $"LaunchFrameObservedVerticalSpeed=" +
                    $"{lastLaunchFrameObservedVerticalSpeed:F3} m/s, " +
                    $"MeasuredHeight=" +
                    $"{lastMeasuredJumpHeight:F3} m, " +
                    $"HeightError=" +
                    $"{lastJumpHeightError:F3} m, " +
                    $"TimeToApex=" +
                    $"{lastJumpTimeToApex:F3} s, " +
                    $"ApexTimeError=" +
                    $"{lastJumpApexTimeError:F3} s, " +
                    $"TotalAirtime=" +
                    $"{lastJumpTotalAirtime:F3} s, " +
                    $"AirtimeError=" +
                    $"{lastJumpAirtimeError:F3} s, " +
                    $"LandingVelocity=" +
                    $"{lastJumpLandingVerticalVelocity:F3} m/s, " +
                    $"LandingHeightDelta=" +
                    $"{lastJumpLandingHeightDelta:F3} m, " +
                    $"LevelLanding=" +
                    $"{lastJumpWasLevelLanding}, " +
                    $"PreviousFrameGrounded=" +
                    $"{lastJumpPreviousFrameWasGrounded}, " +
                    $"MeasuredAirborneAcceleration=" +
                    $"{lastMeasuredAirborneAcceleration:F3} m/s².",
                    this);
            }
        }

        private void AddLevelJumpRepeatabilitySample(
            float measuredHeight,
            float apexTime,
            float airtime)
        {
            validLevelJumpSamples++;

            if (validLevelJumpSamples == 1)
            {
                averageMeasuredJumpHeight =
                    measuredHeight;

                minimumMeasuredJumpHeight =
                    measuredHeight;

                maximumMeasuredJumpHeight =
                    measuredHeight;

                averageJumpTimeToApex =
                    apexTime;

                minimumJumpTimeToApex =
                    apexTime;

                maximumJumpTimeToApex =
                    apexTime;

                averageJumpTotalAirtime =
                    airtime;

                minimumJumpTotalAirtime =
                    airtime;

                maximumJumpTotalAirtime =
                    airtime;

                return;
            }

            float sampleCount =
                validLevelJumpSamples;

            averageMeasuredJumpHeight +=
                (measuredHeight -
                 averageMeasuredJumpHeight) /
                sampleCount;

            minimumMeasuredJumpHeight =
                Mathf.Min(
                    minimumMeasuredJumpHeight,
                    measuredHeight);

            maximumMeasuredJumpHeight =
                Mathf.Max(
                    maximumMeasuredJumpHeight,
                    measuredHeight);

            if (apexTime >= 0f)
            {
                averageJumpTimeToApex +=
                    (apexTime -
                     averageJumpTimeToApex) /
                    sampleCount;

                minimumJumpTimeToApex =
                    Mathf.Min(
                        minimumJumpTimeToApex,
                        apexTime);

                maximumJumpTimeToApex =
                    Mathf.Max(
                        maximumJumpTimeToApex,
                        apexTime);
            }

            averageJumpTotalAirtime +=
                (airtime -
                 averageJumpTotalAirtime) /
                sampleCount;

            minimumJumpTotalAirtime =
                Mathf.Min(
                    minimumJumpTotalAirtime,
                    airtime);

            maximumJumpTotalAirtime =
                Mathf.Max(
                    maximumJumpTotalAirtime,
                    airtime);
        }

        private float CalculateConfiguredLaunchVelocity()
        {
            if (motor.Gravity >= 0f ||
                motor.JumpHeight <= 0f)
            {
                return -1f;
            }

            return Mathf.Sqrt(
                motor.JumpHeight *
                -2f *
                motor.Gravity);
        }

        private float CalculateTheoreticalApexTime(
            float configuredLaunchVelocity)
        {
            if (configuredLaunchVelocity < 0f ||
                motor.Gravity >= 0f)
            {
                return -1f;
            }

            return configuredLaunchVelocity /
                -motor.Gravity;
        }

        private Vector3 GetWorldInputDirection(
            Vector2 input)
        {
            if (input.sqrMagnitude <=
                InputThreshold)
            {
                return Vector3.zero;
            }

            Vector3 localDirection =
                new Vector3(
                    input.x,
                    0f,
                    input.y);

            if (localDirection.sqrMagnitude >
                1f)
            {
                localDirection.Normalize();
            }

            Vector3 worldDirection =
                transform.TransformDirection(
                    localDirection);

            worldDirection.y =
                0f;

            return worldDirection.sqrMagnitude >
                    0f
                ? worldDirection.normalized
                : Vector3.zero;
        }

        [ContextMenu("Reset Movement Telemetry")]
        private void ResetTelemetry()
        {
            currentHorizontalSpeed =
                0f;

            maximumObservedHorizontalSpeed =
                0f;

            currentVerticalSpeed =
                0f;

            currentMotorVerticalVelocity =
                0f;

            currentJumpHeightAboveStart =
                0f;

            lastAccelerationTimeToTarget =
                -1f;

            lastAccelerationDistance =
                -1f;

            lastStoppingTime =
                -1f;

            lastStoppingDistance =
                -1f;

            lastReversalZeroCrossingTime =
                -1f;

            lastReversalTimeToTarget =
                -1f;

            lastOneSecondDistance =
                -1f;

            lastDiagonalTopSpeed =
                -1f;

            lastConfiguredLaunchVelocity =
                -1f;

            lastLaunchFrameMotorVelocity =
                -1f;

            lastLaunchFrameObservedVerticalSpeed =
                -1f;

            lastMeasuredJumpHeight =
                -1f;

            lastJumpHeightError =
                -1f;

            lastJumpTimeToApex =
                -1f;

            lastJumpApexTimeError =
                -1f;

            lastJumpTotalAirtime =
                -1f;

            lastJumpAirtimeError =
                -1f;

            lastJumpLandingVerticalVelocity =
                -1f;

            lastJumpLandingHeightDelta =
                -1f;

            lastJumpWasLevelLanding =
                false;

            lastJumpPreviousFrameWasGrounded =
                false;

            lastMeasuredAirborneAcceleration =
                -1f;

            completedJumpTrials =
                0;

            validLevelJumpSamples =
                0;

            completedDashAffectedJumpTrials = 0;
            lastDashAffectedJumpHeight = -1f;
            lastDashAffectedJumpAirtime = -1f;
            lastDashAffectedJumpLandingHeightDelta = -1f;
            dashActivations = 0;
            groundedDashActivations = 0;
            airborneDashActivations = 0;
            completedDashes = 0;
            interruptedDashes = 0;
            collisionAffectedDashes = 0;
            dashTrialActive = false;
            previousDashActivationTime = null;
            lastDash = default;

            averageMeasuredJumpHeight =
                -1f;

            minimumMeasuredJumpHeight =
                -1f;

            maximumMeasuredJumpHeight =
                -1f;

            averageJumpTimeToApex =
                -1f;

            minimumJumpTimeToApex =
                -1f;

            maximumJumpTimeToApex =
                -1f;

            averageJumpTotalAirtime =
                -1f;

            minimumJumpTotalAirtime =
                -1f;

            maximumJumpTotalAirtime =
                -1f;

            SynchronizeFrameBaseline();
            ResetActiveTrials();
            previousGroundSampleValid = motor != null && !motor.IsDashing;

            if (logCompletedTrials)
            {
                Debug.Log(
                    $"[{nameof(PlayerMovementTelemetry)}] " +
                    $"Telemetry reset on '{name}'.",
                    this);
            }
        }

        [ContextMenu("Print Movement Telemetry Summary")]
        private void PrintTelemetrySummary()
        {
            float configuredLaunchVelocity =
                CalculateConfiguredLaunchVelocity();

            float theoreticalApexTime =
                CalculateTheoreticalApexTime(
                    configuredLaunchVelocity);

            float theoreticalLevelAirtime =
                theoreticalApexTime >= 0f
                    ? theoreticalApexTime * 2f
                    : -1f;

            Debug.Log(
                $"[{nameof(PlayerMovementTelemetry)}] " +
                $"Summary for '{name}'.\n" +

                $"--- Ground ---\n" +

                $"Configured Top Speed: " +
                $"{motor.MoveSpeed:F3} m/s\n" +

                $"Configured Ground Acceleration: " +
                $"{motor.GroundAcceleration:F3} m/s²\n" +

                $"Configured Ground Deceleration: " +
                $"{motor.GroundDeceleration:F3} m/s²\n" +

                $"Configured Ground Reversal Response: " +
                $"{motor.GroundReversalResponse:F3} m/s²\n" +

                $"Maximum Observed Horizontal Speed: " +
                $"{maximumObservedHorizontalSpeed:F3} m/s\n" +

                $"Acceleration To Target: " +
                $"{lastAccelerationTimeToTarget:F3} s\n" +

                $"Acceleration Distance: " +
                $"{lastAccelerationDistance:F3} m\n" +

                $"Stopping Time: " +
                $"{lastStoppingTime:F3} s\n" +

                $"Stopping Distance: " +
                $"{lastStoppingDistance:F3} m\n" +

                $"Reversal Zero Crossing: " +
                $"{lastReversalZeroCrossingTime:F3} s\n" +

                $"Reversal To Opposite Target: " +
                $"{lastReversalTimeToTarget:F3} s\n" +

                $"One-Second Distance: " +
                $"{lastOneSecondDistance:F3} m\n" +

                $"Diagonal Maximum Speed: " +
                $"{lastDiagonalTopSpeed:F3} m/s\n" +

                $"\n--- Jump / Gravity ---\n" +

                $"Configured Jump Height: " +
                $"{motor.JumpHeight:F3} m\n" +

                $"Configured Gravity: " +
                $"{motor.Gravity:F3} m/s²\n" +

                $"Theoretical Launch Velocity: " +
                $"{configuredLaunchVelocity:F3} m/s\n" +

                $"Theoretical Apex Time: " +
                $"{theoreticalApexTime:F3} s\n" +

                $"Theoretical Level Airtime: " +
                $"{theoreticalLevelAirtime:F3} s\n" +

                $"Last Launch-Frame Motor Velocity: " +
                $"{lastLaunchFrameMotorVelocity:F3} m/s\n" +

                $"Last Launch-Frame Observed Vertical Speed: " +
                $"{lastLaunchFrameObservedVerticalSpeed:F3} m/s\n" +

                $"Last Measured Jump Height: " +
                $"{lastMeasuredJumpHeight:F3} m\n" +

                $"Last Jump Height Error: " +
                $"{lastJumpHeightError:F3} m\n" +

                $"Last Jump Time To Apex: " +
                $"{lastJumpTimeToApex:F3} s\n" +

                $"Last Apex-Time Error: " +
                $"{lastJumpApexTimeError:F3} s\n" +

                $"Last Jump Total Airtime: " +
                $"{lastJumpTotalAirtime:F3} s\n" +

                $"Last Airtime Error: " +
                $"{lastJumpAirtimeError:F3} s\n" +

                $"Last Landing Velocity: " +
                $"{lastJumpLandingVerticalVelocity:F3} m/s\n" +

                $"Last Landing Height Delta: " +
                $"{lastJumpLandingHeightDelta:F3} m\n" +

                $"Last Level Landing: " +
                $"{lastJumpWasLevelLanding}\n" +

                $"Last Previous-Frame Grounded: " +
                $"{lastJumpPreviousFrameWasGrounded}\n" +

                $"Last Measured Airborne Acceleration: " +
                $"{lastMeasuredAirborneAcceleration:F3} m/s²\n" +

                $"\n--- Jump Repeatability ---\n" +

                $"Completed Jump Trials: " +
                $"{completedJumpTrials}\n" +

                $"Valid Level Jump Samples: " +
                $"{validLevelJumpSamples}\n" +

                $"Height Avg / Min / Max: " +
                $"{averageMeasuredJumpHeight:F3} / " +
                $"{minimumMeasuredJumpHeight:F3} / " +
                $"{maximumMeasuredJumpHeight:F3} m\n" +

                $"Apex Time Avg / Min / Max: " +
                $"{averageJumpTimeToApex:F3} / " +
                $"{minimumJumpTimeToApex:F3} / " +
                $"{maximumJumpTimeToApex:F3} s\n" +

                $"Airtime Avg / Min / Max: " +
                $"{averageJumpTotalAirtime:F3} / " +
                $"{minimumJumpTotalAirtime:F3} / " +
                $"{maximumJumpTotalAirtime:F3} s.\n" +

                $"Dash-Affected Completed Jumps: {completedDashAffectedJumpTrials}\n" +
                $"Last Dash-Affected Jump Height / Airtime / Landing Delta: " +
                $"{lastDashAffectedJumpHeight:F3} m / {lastDashAffectedJumpAirtime:F3} s / " +
                $"{lastDashAffectedJumpLandingHeightDelta:F3} m\n" +

                $"\n--- Dash ---\n" +
                $"Activations: {dashActivations} ({groundedDashActivations} grounded, " +
                $"{airborneDashActivations} airborne)\n" +
                $"Completed: {completedDashes}, Interrupted: {interruptedDashes}, " +
                $"Collision-Affected: {collisionAffectedDashes}\n" +
                FormatLastDash(),
                this);
        }

        private void SynchronizeFrameBaseline()
        {
            previousPosition =
                transform.position;

            previousMoveInput =
                Vector2.zero;

            previousWorldInputDirection =
                Vector3.zero;

            previousHorizontalSpeed =
                0f;

            previousMotorVerticalVelocity =
                motor != null
                    ? motor.VerticalVelocity
                    : 0f;

            previousObservedVerticalSpeed =
                0f;

            previousGrounded =
                characterController != null &&
                characterController.isGrounded;

            hasPreviousPosition =
                true;
        }

        private void ResetGroundTrials()
        {
            accelerationTrialActive =
                false;

            stoppingTrialActive =
                false;

            reversalTrialActive =
                false;

            oneSecondTrialActive =
                false;

            diagonalTrialActive =
                false;

            previousGroundSampleValid = false;
        }

        private void ResetActiveTrials()
        {
            ResetGroundTrials();

            jumpTrialActive =
                false;

            jumpAffectedByDash = false;

            jumpHasLeftGround =
                false;

            jumpApexRecorded =
                false;

            jumpGravitySamplingReady =
                false;

            currentJumpHeightAboveStart =
                0f;
        }
    }
}