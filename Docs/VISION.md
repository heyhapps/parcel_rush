# Parcel Rush: first playable design

Release platform: Android only, in portrait orientation, with Google Play as the intended store.

## Promise

Make every delivery feel like a playful little success. The player controls a small van, while loose parcels respond to its motion. A good brake or turn sends cargo into a receiving zone. The result should be understandable at a glance, satisfying on success, and pleasant to retry.

## Pillars

1. **Physical cause and effect.** Braking and steering move parcels through contact, gravity, and inertia. No hidden launch force or scripted parcel flight.
2. **Kind challenge.** Early targets are wide and clearly marked. Misses lead quickly to another attempt. Feedback teaches timing without scolding the player.
3. **Tactile delight.** The van has soft movement, the box visibly slides and tumbles, and successful drops get a crisp sound, colorful burst, and readable score.
4. **Mobile clarity.** Portrait camera keeps the bed, road, and next target visible. A large brake control and horizontal drag are enough to play.

## First playable slice

- A small van automatically drives along a straight, stylized road.
- The player drags horizontally to steer and holds a large brake button to slow or stop.
- One cardboard box is loaded as a free Rigidbody on an open cargo bed.
- A broad front receiving zone is visible before the delivery window. The player brakes to slide the box into it.
- A successful drop grants a little celebration and the next box. A miss gives an immediate, friendly retry.
- Use simple colored geometry and temporary sound if needed. The feel of the action comes first.

## Acceptance test

In the Unity Editor, a new player can understand what to do without reading a paragraph. The brake produces a visible, consistent forward slide. Several consecutive attempts feel controllable. The camera shows both cargo and target at the decision moment. Success and miss are clear, and restarting takes only a moment.

## After the first slice

1. Tune van speed, braking, bed friction, and target distance using play tests.
2. Add left and right receiving zones with steering-driven cargo movement.
3. Add a cylinder and a soft package only after the box feels reliable.
4. Build a short, repeatable delivery route, then expand toward endless play.
5. Add scenery, vehicle skins, checkpoints, and progression after the core loop is fun.

## Open questions for play testing

- Does braking create enough movement without making the cargo fall out during normal travel?
- Does a front target remain readable and reachable in a portrait camera view?
- How forgiving should the receiving zone be for children and casual players?
- Do side deliveries need a different bed shape or target placement to remain physically achievable?
