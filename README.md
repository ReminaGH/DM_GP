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
| `Character/CharacterMotor` | The movement physics. Takes requests (`SetMoveDirection`, `SetSprinting`, `SetCrouching`, `RequestJump`, `AddVelocity`), runs ground detection, slopes, momentum, gravity, jumping and crouching, and moves the `CharacterController`. Reports `Jumped`, `Landed`, `SprintChanged` and `CrouchChanged` events. Runs in `LateUpdate`. |
| `Character/CharacterMotorSettings` | ScriptableObject with all movement tuning (speeds, acceleration, jump, crouch height, slope limit, snapping, ground layers). |
| `Player/PlayerInteractor` | Raycasts from the camera root to find what the player is looking at, checks its conditions and runs its interactions. See [Interaction](#interaction). |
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
- **Crouching shrinks the capsule from the top.** The controller's height eases towards `CrouchHeight` and its
  center moves down with it, so the feet stay on the ground. Before standing back up, a sphere cast checks the
  space above the head; if something is in the way, the player stays crouched even after releasing the button.
  Crouching uses its own speed and cancels sprinting.
- **ScriptableObject for motor settings.** `CharacterMotorSettings` holds all of the motor's settings, kept
  separate from the player's own preferences (such as sensitivity). It's a ScriptableObject with private fields
  and public getters.

## Interaction

The player interacts with whatever they're looking at. What an object does when interacted with is built from
small components on that object, so behaviours can be mixed without writing a new script for every object.

### Core Philosophy

The player interactor sends out a single raycast to check what it's looking at, but it has no idea what that
object contains or what it does. All of that is handled by components on the objects themselves, which implement
the interaction interfaces and can be mixed and matched by simply adding more of them. I hadn't used interfaces
much before, so reading up on them and putting them into practice has been a good exercise in improving my own code.

| Script | Responsibility |
|---|---|
| `Interactables/Interfaces/IInteractable` | The core interface. It marks an object as interactable and defines the `Interact` function that runs when the player interacts. An object can have several, and they all run. |
| `Interactables/Interfaces/IInteractionCondition` | Adds a condition to an interactable object. Every condition on the object has to pass before any of its interactions run. An object can have several. |
| `Player/PlayerInteractor` | `TryGetTarget` raycasts from the camera root and returns the object holding an `IInteractable`. `CanInteractWith` checks its conditions. `TryInteract` does both and runs every interaction on it. |
| `Interactables/InteractLog` | Logs the interaction to the console. Useful for testing. |
| `Interactables/InteractSound` | Plays an FMOD event on interact. |
| `Interactables/InteractLabel` | Gives an interactable object an on-screen prompt; objects without one show no prompt. The prompt sits at the `anchor`, or at the object's position if no anchor is set. By default it combines a verb with the bound input key, or it can be replaced with fully custom text. |
| `UI/InteractPrompt` | The on-screen prompt UI. Shows "Press [key] to [verb]" by default, or the custom text set on the label. |
| `Editor/InteractLabelEditor` | A small custom inspector for `InteractLabel`. |

### Specific interaction choices

- **Components instead of one big script.** Interactions and conditions are separate components on the object.
  For example, a locked door that creaks would be a lock condition plus a door and a sound interaction, each
  reusable elsewhere.
- **The interactor is the single source of truth for "what am I looking at".** Range, layers and the eye (camera)
  position live on the interactor only. Every frame, the prompt asks the interactor what the player is looking at,
  and it only shows itself when the target is eligible and has an `InteractLabel`. Pressing interact uses the same
  check, so the prompt and the interaction always agree on the target.

## Audio

Sounds use FMOD (FMOD for Unity 2.04). The FMOD Studio project is in `GM_PM/Fmod/GM_FmodProj`.

I use FMOD for audio because of how convenient it makes setting up sound. It has a lot of tools for modulating and
changing how sounds behave, live and in real time. Effects such as occlusion are easy to drive through FMOD
parameters, and it's what I have experience working with. It's also free for small indie projects!

| Script | Responsibility |
|---|---|
| `Audio/FmodSound` | A serializable FMOD event that any script can hold as a field (`[SerializeField] private FmodSound sound;`). |

`FmodSound` covers the two ways a sound is used:

- **One-shots** (`PlayOneShot(position)` or `PlayOneShot(gameObject)` to follow a moving object) for short sounds
  like interactions and triggers. They clean up after themselves.
- **Instances** (`Play`, `Stop`, `SetParameter`) for sounds that keep going, such as ambience and loops. The owner
  calls `Release()` in `OnDestroy`. Calling `Play` while the sound is already playing does nothing.

An empty event field does nothing instead of throwing an error, so a sound can be left unassigned while prototyping.
