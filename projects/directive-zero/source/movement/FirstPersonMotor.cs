using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DirectiveZero.Gameplay.Player
{
    /// <summary>
    /// Universal first-person locomotion motor.
    ///
    /// CharacterController handles collision while this motor supplies:
    /// - responsive horizontal ground movement;
    /// - responsive ground direction reversal;
    /// - precise ground stopping;
    /// - momentum-retaining airborne movement;
    /// - controlled airborne directional steering;
    /// - airborne braking and reversal;
    /// - gravity;
    /// - jumping;
    /// - coyote-time jump forgiveness;
    /// - buffered jump input;
    /// - directional dash;
    /// - first-person body yaw;
    /// - camera pitch.
    ///
    /// Ordinary movement remains capped by the universal movement-speed
    /// baseline. Momentum-gaining systems such as slidehopping are
    /// intentionally outside this implementation.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInputReader))]
    public sealed class FirstPersonMotor : MonoBehaviour
    {
        private const float VelocityDirectionThreshold = 0.001f;
        private const float DirectOppositionThreshold = -0.95f;

        [Header("References")]
        [SerializeField]
        private Transform cameraPivot;

        [Header("Movement")]
        [SerializeField, Min(0f)]
        private float moveSpeed = 7f;

        [SerializeField, Min(0f)]
        private float groundAcceleration = 50f;

        [SerializeField, Min(0f)]
        private float groundDeceleration = 60f;

        [SerializeField, Min(0f)]
        private float groundReversalResponse = 110f;

        [SerializeField, Min(0f)]
        private float airAcceleration = 14f;

        [SerializeField, Min(0f)]
        private float airTurnRate = 150f;

        [SerializeField, Min(0f)]
        private float airBraking = 12f;

        [SerializeField, Min(0f)]
        private float airDrag = 0f;

        [SerializeField, Min(0f)]
        private float jumpHeight = 1.50f;

        [SerializeField]
        private float gravity = -19f;

        [SerializeField]
        private float groundedVerticalSpeed = -2f;

        [SerializeField, Min(0f)]
        private float coyoteTime = 0.10f;

        [SerializeField, Min(0f)]
        private float jumpBufferTime = 0.12f;

        [Header("Dash")]
        [SerializeField, Min(0f)]
        private float dashDistance = 5f;

        [SerializeField, Min(0.001f)]
        private float dashDuration = 0.18f;

        [SerializeField, Min(0f)]
        private float dashCooldown = 2f;

        [Header("Look")]
        [SerializeField, Min(0f)]
        private float mouseSensitivity = 0.4f;

        [SerializeField, Min(0f)]
        private float gamepadLookSpeed = 180f;

        [SerializeField]
        private float minimumPitch = -85f;

        [SerializeField]
        private float maximumPitch = 85f;

        private CharacterController characterController;
        private PlayerInputReader inputReader;
        private PlayerLifeState lifeState;

        private Vector3 horizontalVelocity;

        private float verticalVelocity;
        private float coyoteTimer;
        private float jumpBufferTimer;
        private float pitch;

        private Vector3 dashDirection;
        private float dashTimeRemaining;
        private float dashCooldownRemaining;
        private int dashGroundMask;
        private bool? dashGrounded;

        public float MoveSpeed =>
            moveSpeed;

        public float GroundAcceleration =>
            groundAcceleration;

        public float GroundDeceleration =>
            groundDeceleration;

        public float GroundReversalResponse =>
            groundReversalResponse;

        public float AirAcceleration =>
            airAcceleration;

        public float AirTurnRate =>
            airTurnRate;

        public float AirBraking =>
            airBraking;

        public float AirDrag =>
            airDrag;

        public float JumpHeight =>
            jumpHeight;

        public float Gravity =>
            gravity;

        public float GroundedVerticalSpeed =>
            groundedVerticalSpeed;

        public float CoyoteTime =>
            coyoteTime;

        public float JumpBufferTime =>
            jumpBufferTime;

        public Vector3 HorizontalVelocity =>
            horizontalVelocity;

        public float HorizontalSpeed =>
            horizontalVelocity.magnitude;

        public float VerticalVelocity =>
            verticalVelocity;

        public bool IsGrounded =>
            dashGrounded ?? (characterController != null &&
                             characterController.isGrounded);

        public bool IsDashing =>
            dashTimeRemaining > 0f;

        public float DashCooldownRemaining =>
            dashCooldownRemaining;

        internal enum DashEndReason
        {
            None,
            Completed,
            Defeated,
            Disabled,
            Reset,
            LocalControlLost,
            ObservationStopped
        }

        internal float DashDistance => dashDistance;
        internal float DashDuration => dashDuration;
        internal float DashCooldown => dashCooldown;

        internal event Action<bool, Vector3> DashStarted;
        internal event Action<Vector3, Vector3, float, CollisionFlags> DashMoved;
        internal event Action<DashEndReason> DashEnded;
        internal event Action DashHandoffJumpLaunched;

        // Cancellation inside CharacterController.Move is reported after the
        // final observable slice, using the reason captured at cancellation.
        private bool observingDashMove;
        private DashEndReason? pendingDashEnd;

        private void Awake()
        {
            characterController =
                GetComponent<CharacterController>();

            inputReader =
                GetComponent<PlayerInputReader>();

            lifeState = GetComponent<PlayerLifeState>();

            if (cameraPivot == null)
            {
                Debug.LogError(
                    $"{nameof(FirstPersonMotor)} on {name} needs a Camera Pivot.",
                    this);

                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (lifeState != null)
            {
                lifeState.ResetCompleted += HandleLifeReset;
            }

            LockCursor();
        }

        private void OnDisable()
        {
            if (lifeState != null)
            {
                lifeState.ResetCompleted -= HandleLifeReset;
            }

            bool wasDashing = IsDashing;
            horizontalVelocity = Vector3.zero;
            coyoteTimer = 0f;
            jumpBufferTimer = 0f;
            ClearDashState();

            if (wasDashing && DashEnded != null)
            {
                DashEndReason reason = DashEndReason.Disabled;
                if (lifeState != null && lifeState.IsDefeated)
                {
                    reason = DashEndReason.Defeated;
                }
                else if (lifeState != null && !lifeState.IsLocalControlAllowed)
                {
                    reason = DashEndReason.LocalControlLost;
                }

                ReportDashEnd(reason);
            }
        }

        private void HandleLifeReset(PlayerLifeState player)
        {
            bool wasDashing = IsDashing;
            if (dashGrounded.HasValue)
            {
                horizontalVelocity = Vector3.zero;
                coyoteTimer = 0f;
                jumpBufferTimer = 0f;
            }

            ClearDashState();

            if (wasDashing)
            {
                ReportDashEnd(DashEndReason.Reset);
            }
        }

        private void ReportDashEnd(DashEndReason reason)
        {
            if (observingDashMove)
            {
                pendingDashEnd = reason;
                return;
            }

            DashEnded?.Invoke(reason);
        }

        private void ClearDashState()
        {
            dashDirection = Vector3.zero;
            dashTimeRemaining = 0f;
            dashCooldownRemaining = 0f;
            dashGroundMask = 0;
            dashGrounded = null;
        }

        private void Update()
        {
            HandleCursorState();

            if (Cursor.lockState ==
                CursorLockMode.Locked)
            {
                HandleLook();
            }

            HandleMovement();
        }

        private void HandleMovement()
        {
            Vector2 input =
                inputReader.Move;

            Vector3 localMove =
                new Vector3(
                    input.x,
                    0f,
                    input.y);

            if (localMove.sqrMagnitude > 1f)
            {
                localMove.Normalize();
            }

            Vector3 worldMove =
                transform.TransformDirection(
                    localMove);

            float deltaTime = Time.deltaTime;
            bool grounded = IsGrounded;
            bool jumpPressed = inputReader.JumpPressedThisFrame;

            if (!IsDashing && dashCooldownRemaining <= 0f &&
                dashDistance > 0f && dashDuration > 0f &&
                inputReader.DashPressedThisFrame)
            {
                StartDash(worldMove, grounded);
            }

            dashCooldownRemaining = Mathf.Max(0f, dashCooldownRemaining - deltaTime);

            if (IsDashing)
            {
                float dashDeltaTime = Mathf.Min(deltaTime, dashTimeRemaining);
                UpdateDash(dashDeltaTime, jumpPressed);
                if (IsDashing || !isActiveAndEnabled || dashGrounded == null)
                {
                    return;
                }

                deltaTime -= dashDeltaTime;
                if (deltaTime <= 0f)
                {
                    return;
                }

                grounded = IsGrounded;
                jumpPressed = false;
            }

            bool resumingFromDash = dashGrounded.HasValue;
            dashGrounded = null;
            Vector3 desiredHorizontalVelocity = worldMove * moveSpeed;

            if (grounded)
            {
                UpdateGroundHorizontalVelocity(
                    localMove,
                    desiredHorizontalVelocity,
                    deltaTime);
            }
            else
            {
                UpdateAirHorizontalVelocity(
                    localMove,
                    worldMove,
                    deltaTime);
            }

            UpdateVerticalVelocity(grounded, jumpPressed, deltaTime, resumingFromDash);

            Vector3 velocity =
                horizontalVelocity +
                Vector3.up *
                verticalVelocity;

            characterController.Move(
                velocity * deltaTime);
        }

        private void StartDash(Vector3 worldMove, bool grounded)
        {
            Vector3 direction = worldMove.sqrMagnitude > 0f
                ? worldMove
                : cameraPivot.forward;

            dashDirection = Vector3.ProjectOnPlane(direction, Vector3.up).normalized;
            float dashSpeed = dashDistance / dashDuration;
            dashTimeRemaining = dashDuration;
            dashCooldownRemaining = dashCooldown;
            dashGrounded = grounded;
            horizontalVelocity = dashDirection * dashSpeed;
            verticalVelocity = 0f;

            if (grounded)
            {
                coyoteTimer = coyoteTime;
            }

            dashGroundMask = 0;
            for (int layer = 0; layer < 32; layer++)
            {
                if (!Physics.GetIgnoreLayerCollision(gameObject.layer, layer))
                {
                    dashGroundMask |= 1 << layer;
                }
            }

            dashGroundMask |= characterController.includeLayers.value;
            dashGroundMask &= ~characterController.excludeLayers.value;
            DashStarted?.Invoke(grounded, dashDirection);
        }

        private void UpdateDash(float deltaTime, bool jumpPressed)
        {
            if (jumpPressed)
            {
                jumpBufferTimer = jumpBufferTime;
            }

            jumpBufferTimer = Mathf.Max(0f, jumpBufferTimer - deltaTime);
            if (deltaTime <= 0f)
            {
                return;
            }

            Vector3 requestedDisplacement = horizontalVelocity * deltaTime;
            observingDashMove = DashMoved != null;
            Vector3 startPosition = observingDashMove ? transform.position : default;
            CollisionFlags collisions = characterController.Move(requestedDisplacement);
            observingDashMove = false;

            DashMoved?.Invoke(
                transform.position - startPosition, requestedDisplacement, deltaTime, collisions);

            if (pendingDashEnd.HasValue)
            {
                DashEndReason reason = pendingDashEnd.Value;
                pendingDashEnd = null;
                ReportDashEnd(reason);
            }

            // Collision callbacks can synchronously defeat or reset the player.
            if (!IsDashing)
            {
                return;
            }

            dashGrounded = (collisions & CollisionFlags.Below) != 0 ||
                           (dashGrounded == true && HasDashGroundSupport());
            coyoteTimer = dashGrounded == true
                ? coyoteTime
                : Mathf.Max(0f, coyoteTimer - deltaTime);

            dashTimeRemaining -= deltaTime;
            if (!IsDashing)
            {
                horizontalVelocity = dashDirection * moveSpeed;
                dashDirection = Vector3.zero;
                ReportDashEnd(DashEndReason.Completed);
            }
        }

        private bool HasDashGroundSupport()
        {
            // A horizontal Move can clear isGrounded on level terrain.
            // Probe for continuing support without moving the capsule down.
            // This fallback is only used when the previous slice had support.
            Bounds bounds = characterController.bounds;
            float radius = Mathf.Min(bounds.extents.x, bounds.extents.z);
            float inset = Mathf.Min(characterController.skinWidth, radius * 0.5f);
            Vector3 origin = bounds.center;
            origin.y = bounds.min.y + radius + inset;

            return Physics.SphereCast(
                       origin, radius - inset, Vector3.down, out RaycastHit hit,
                       2f * inset + 0.001f, dashGroundMask, QueryTriggerInteraction.Ignore) &&
                   Vector3.Angle(hit.normal, Vector3.up) <= characterController.slopeLimit;
        }

        private void UpdateGroundHorizontalVelocity(
            Vector3 localMove,
            Vector3 desiredHorizontalVelocity,
            float deltaTime)
        {
            bool hasMovementInput =
                localMove.sqrMagnitude > 0f;

            float responseRate =
                hasMovementInput
                    ? groundAcceleration
                    : groundDeceleration;

            bool reversingDirection =
                hasMovementInput &&
                horizontalVelocity.sqrMagnitude >
                    VelocityDirectionThreshold &&
                Vector3.Dot(
                    horizontalVelocity,
                    desiredHorizontalVelocity) < 0f;

            if (reversingDirection)
            {
                responseRate =
                    groundReversalResponse;
            }

            horizontalVelocity =
                Vector3.MoveTowards(
                    horizontalVelocity,
                    desiredHorizontalVelocity,
                    responseRate *
                    deltaTime);
        }

        private void UpdateAirHorizontalVelocity(
            Vector3 localMove,
            Vector3 worldMove,
            float deltaTime)
        {
            float inputMagnitude =
                Mathf.Clamp01(
                    localMove.magnitude);

            bool hasMovementInput =
                inputMagnitude > 0f;

            /*
             * No movement input preserves the player's current airborne
             * velocity. The universal baseline has no passive air drag.
             *
             * The airDrag field remains available for later tuning, but
             * its baseline value is zero.
             */
            if (!hasMovementInput)
            {
                if (airDrag > 0f)
                {
                    horizontalVelocity =
                        Vector3.MoveTowards(
                            horizontalVelocity,
                            Vector3.zero,
                            airDrag *
                            deltaTime);
                }

                return;
            }

            Vector3 inputDirection =
                worldMove.sqrMagnitude >
                    VelocityDirectionThreshold
                    ? worldMove.normalized
                    : Vector3.zero;

            float currentSpeed =
                horizontalVelocity.magnitude;

            /*
             * With little or no existing horizontal momentum, airborne
             * input builds movement in the requested direction.
             *
             * This gives a standing jump useful horizontal mobility
             * without equaling a full-speed running takeoff immediately.
             */
            if (currentSpeed <=
                VelocityDirectionThreshold)
            {
                float newSpeed =
                    Mathf.MoveTowards(
                        0f,
                        moveSpeed,
                        airAcceleration *
                        inputMagnitude *
                        deltaTime);

                horizontalVelocity =
                    inputDirection *
                    newSpeed;

                return;
            }

            Vector3 currentDirection =
                horizontalVelocity /
                currentSpeed;

            float alignment =
                Mathf.Clamp(
                    Vector3.Dot(
                        currentDirection,
                        inputDirection),
                    -1f,
                    1f);

            /*
             * Exact or near-exact opposing input primarily brakes first.
             *
             * Once horizontal speed reaches zero, continued input begins
             * building speed in the opposite direction on following
             * frames.
             *
             * This prevents an instantaneous 180-degree velocity swap
             * while still allowing deliberate airborne reversal.
             */
            if (alignment <=
                DirectOppositionThreshold)
            {
                currentSpeed =
                    Mathf.MoveTowards(
                        currentSpeed,
                        0f,
                        airBraking *
                        inputMagnitude *
                        deltaTime);

                horizontalVelocity =
                    currentDirection *
                    currentSpeed;

                return;
            }

            /*
             * Air steering rotates the existing trajectory toward the
             * camera-relative movement direction.
             *
             * Speed and direction are treated separately:
             * - turning does not automatically destroy momentum;
             * - input does not instantly replace the velocity vector;
             * - sufficiently committed input can produce substantial
             *   airborne turns during one ordinary jump.
             */
            float maximumTurnRadians =
                airTurnRate *
                Mathf.Deg2Rad *
                inputMagnitude *
                deltaTime;

            Vector3 steeredDirection =
                Vector3.RotateTowards(
                    currentDirection,
                    inputDirection,
                    maximumTurnRadians,
                    0f);

            if (steeredDirection.sqrMagnitude >
                VelocityDirectionThreshold)
            {
                steeredDirection.Normalize();
            }
            else
            {
                steeredDirection =
                    currentDirection;
            }

            /*
             * Input with a forward component can build speed toward the
             * normal movement cap.
             *
             * Input with an opposing component brakes proportionally.
             * Lateral input primarily redirects the trajectory while
             * preserving speed.
             */
            if (alignment > 0f)
            {
                currentSpeed =
                    Mathf.MoveTowards(
                        currentSpeed,
                        moveSpeed,
                        airAcceleration *
                        alignment *
                        inputMagnitude *
                        deltaTime);
            }
            else if (alignment < 0f)
            {
                currentSpeed =
                    Mathf.MoveTowards(
                        currentSpeed,
                        0f,
                        airBraking *
                        -alignment *
                        inputMagnitude *
                        deltaTime);
            }

            currentSpeed =
                Mathf.Min(
                    currentSpeed,
                    moveSpeed);

            horizontalVelocity =
                steeredDirection *
                currentSpeed;
        }

        private void UpdateVerticalVelocity(
            bool grounded,
            bool jumpPressed,
            float deltaTime,
            bool resumingFromDash)
        {
            // The dash slice already aged both timers to the handoff point.
            float eligibilityDeltaTime = resumingFromDash ? 0f : deltaTime;
            if (grounded)
            {
                coyoteTimer =
                    coyoteTime;

                if (verticalVelocity < 0f)
                {
                    verticalVelocity =
                        groundedVerticalSpeed;
                }
            }
            else
            {
                coyoteTimer =
                    Mathf.Max(
                        0f,
                        coyoteTimer -
                        eligibilityDeltaTime);
            }

            if (jumpPressed)
            {
                jumpBufferTimer =
                    jumpBufferTime;
            }
            else
            {
                jumpBufferTimer =
                    Mathf.Max(
                        0f,
                        jumpBufferTimer -
                        eligibilityDeltaTime);
            }

            bool canJump =
                coyoteTimer > 0f &&
                jumpBufferTimer > 0f;

            if (canJump)
            {
                verticalVelocity =
                    Mathf.Sqrt(
                        jumpHeight *
                        -2f *
                        gravity);

                coyoteTimer =
                    0f;

                jumpBufferTimer =
                    0f;

                if (resumingFromDash)
                {
                    DashHandoffJumpLaunched?.Invoke();
                }
            }

            if (resumingFromDash)
            {
                if (!grounded)
                {
                    coyoteTimer = Mathf.Max(0f, coyoteTimer - deltaTime);
                }

                if (!jumpPressed)
                {
                    jumpBufferTimer = Mathf.Max(0f, jumpBufferTimer - deltaTime);
                }
            }

            verticalVelocity +=
                gravity *
                deltaTime;
        }

        private void HandleLook()
        {
            Vector2 look =
                inputReader.Look;

            float multiplier =
                inputReader.LookUsesMouse
                    ? mouseSensitivity
                    : gamepadLookSpeed *
                      Time.deltaTime;

            float yawDelta =
                look.x *
                multiplier;

            float pitchDelta =
                look.y *
                multiplier;

            transform.Rotate(
                Vector3.up,
                yawDelta,
                Space.World);

            pitch =
                Mathf.Clamp(
                    pitch -
                    pitchDelta,
                    minimumPitch,
                    maximumPitch);

            cameraPivot.localRotation =
                Quaternion.Euler(
                    pitch,
                    0f,
                    0f);
        }

        private static void HandleCursorState()
        {
            if (Keyboard.current?
                    .escapeKey
                    .wasPressedThisFrame == true)
            {
                UnlockCursor();
            }

            if (Cursor.lockState !=
                    CursorLockMode.Locked &&
                Mouse.current?
                    .leftButton
                    .wasPressedThisFrame == true)
            {
                LockCursor();
            }
        }

        private static void LockCursor()
        {
            Cursor.lockState =
                CursorLockMode.Locked;

            Cursor.visible =
                false;
        }

        private static void UnlockCursor()
        {
            Cursor.lockState =
                CursorLockMode.None;

            Cursor.visible =
                true;
        }
    }
}