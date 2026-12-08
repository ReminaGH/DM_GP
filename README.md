# DM_GP
Dread Manor Gameplay Prototype

## Player Controller

A first-person character controller built on Unity's `CharacterController`, the new Input System and a
ScriptableObject called `CharacterMotorSettings` for tuning.

### Core Philosophy

The player is split into smaller components, each with its own dedicated job. The motor and the look component
work regardless of what drives them, whether that's player input, AI or a cutscene. I split the character up this
way so its behaviour is easy to update and tweak later, and so the parts can be reused.


| Script | Responsibility |
|---|---|
| `Player/PlayerInputReader` | Wraps the generated `Player_Actions`. Exposes `Move`/`Look` as values and button presses as C# events (`JumpPressed`, `SprintChanged`, `CrouchChanged`, …). |
| `Player/PlayerController` | Passes input on to the `CharacterMotor` and `FirstPersonLook`. Applies the player's look preferences (sensitivity, invert-Y) and turns move input into a direction relative to where the player is facing. Runs in `Update`. |
| `Character/CharacterMotor` | The movement physics. Takes requests (`SetMoveDirection`, `SetSprinting`, `RequestJump`, `AddVelocity`), runs ground detection, slopes, momentum, gravity and jumping, and moves the `CharacterController`. Reports `Jumped`, `Landed` and `SprintChanged` events. Runs in `LateUpdate`. |
| `Character/CharacterMotorSettings` | ScriptableObject with all movement tuning (speeds, acceleration, jump, slope limit, snapping, ground layers). |
| `Character/FirstPersonLook` | Applies look rotation: yaw turns the player's body, pitch tilts the camera root (clamped). |
| `Misc/CursorLock` | A small utility script that locks and hides the cursor. |

### Specific character controller choices

- **`CharacterController` for collision, our own code for grounding.** The built-in controller handles
  collide-and-slide and steps well. Its `isGrounded` and slope handling are too limited, so the motor does its own
  ground detection and keeps a single 3D `velocity`.
  - **Ground probe: one sphere cast plus one short ray.** Instead of relying solely on a single line trace for
    ground detection, we use a sphere cast, followed by a short ray just inside the contact point to read the
    surface's real normal. A single line trace misses ground when the player stands on an edge, and a sphere cast
    alone gives a tilted normal there. The surface is walkable if its angle is within `maxSlopeAngle`.
- **Velocity follows the surface.** If the player simply moves horizontally in the desired direction, they skip
  and bounce when going down slopes. Instead, we project the player's velocity along the surface. Since we know
  the slope angle, we can later add speed increases and decreases for going up and down if we'd like.
- **Ground snapping instead of a constant downward push.** A constant downward force is prone to issues,
  especially going down slopes and stairs or over crests, where the player briefly leaves the ground. Instead, we
  keep the player snapped to the surface while grounded. Snapping is briefly turned off when we jump or when
  `AddVelocity` pushes the player upwards.
- **Momentum.** Separate acceleration and deceleration for both air and ground to add some weight to the character.
  When pushing against a wall or a slope too steep to walk on, the speed going into it is removed instead of building up.
- **ScriptableObject for motor settings.** `CharacterMotorSettings` holds all of the motor's settings, kept
  separate from the player's own preferences (such as sensitivity). It's a ScriptableObject with private fields
  and public getters.
