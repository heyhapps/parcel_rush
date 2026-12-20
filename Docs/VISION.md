# Parcel Rush: first playable design

Release platform: Android only, in portrait orientation, with Google Play as the intended store.

## Promise

Make every delivery feel like a playful little success. The player controls a small pickup, while loose parcels respond to its motion. A well-timed steer sends cargo onto a platform beside the road. The result should be understandable at a glance, satisfying on success, and pleasant to retry.

## Pillars

1. **Physical cause and effect.** Steering moves parcels through contact, gravity, and inertia. No hidden launch force or scripted parcel flight.
2. **Kind challenge.** Early targets are wide and clearly marked. Misses lead quickly to another attempt. Feedback teaches timing without scolding the player.
3. **Tactile delight.** The pickup has responsive movement, the box visibly slides and tumbles, and successful drops get a crisp sound, colorful burst, and readable score.
4. **Mobile clarity.** A portrait chase camera keeps the bed, road, and next roadside target visible. Horizontal drag controls steering.

## First playable slice

- A small pickup automatically drives along a straight, stylized road with a chase camera.
- One cardboard box is loaded as a free Rigidbody near the left edge of an open cargo bed.
- A green delivery platform sits beside a shop on the left sidewalk. The player steers right as the truck passes so the parcel slides left relative to the bed and lands on the platform.
- A delivery counts only after the box settles on the platform. The platform changes color as the first success cue.
- Mobile drag steers; braking is available for later timing experiments.
- Use simple colored geometry until the central action feels good.

## Acceptance test

In the Unity Editor, a right steer beside the left shop drops the parcel onto the platform through physics. The box stays on the platform, and the receiver reports success only after it settles. The chase camera shows the cargo and roadside target at the decision moment. A later pass will add a visible cue, celebration, and quick retry for hands-on play testing.

## After the first slice

1. Play-test steering response, bed friction, and target distance on an Android device.
2. Add a right-side delivery and quick retry loop.
3. Add a cylinder and a soft package only after the box feels reliable.
4. Build a short, repeatable delivery route, then expand toward endless play.
5. Add scenery, vehicle skins, checkpoints, and progression after the core loop is fun.

## Open questions for play testing

- Does horizontal drag make the steering cue clear on a phone?
- Can the player read the roadside platform early enough in the portrait chase view?
- How forgiving should the receiving zone be for children and casual players?
- How wide should the receiving platform be after the first hands-on play test?
