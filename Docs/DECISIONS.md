# Parcel Rush decisions

This file is the shared development memory for Claude and Codex. Record decisions and their reasons here; keep the original draft in `ORIGINAL_GDD.txt`.

## 2026-12-20: Android is the release platform

The user clarified that Parcel Rush is intended only for Android and publication on Google Play. Android is now the active Unity build target. The Unity Editor still runs on Windows for development and play testing. Update later release and testing plans for Android only.

## 2026-12-20: Begin with a feel good physics slice

The original draft has an exciting core mechanic and a large list of later systems. The first playable tests one box and one roadside delivery before adding endless generation, many parcel types, changing roads, or business systems. This keeps early work focused on whether steering the pickup actually makes delivery fun.

## 2026-12-20: Roadside platform is the first delivery

The user chose a chase camera inspired by Subway Surfers and a city on both sides of the road. Deliveries belong beside shops, never in the driving lane. In the first proof, the pickup approaches a green platform on the left and steers right. The loose parcel slides left relative to the bed and lands on the platform. The shop, pickup, and platform use placeholder geometry. Obstacles, fuel, punctures, and other route systems come later.

The first Unity physics test confirmed the parcel settles on the platform without an artificial launch force. The receiving trigger checks that the parcel is on the platform and moving slowly before declaring delivery. The temporary platform is generous so the core action can be judged before difficulty is tuned.

## 2026-12-20: Early misses are gentle

The first playable will allow quick retries and generous receiving zones. The draft's three-chance run limit and minimum parcel quotas are balance ideas for later, after play testing. They may make a relaxing game feel punishing if introduced before the core action is tuned.

## 2026-12-20: Real physics for cargo

Cargo uses Rigidbody motion, collisions, and material friction. Presentation and target size can be tuned for readability and satisfaction, but a normal delivery will not use an artificial parcel-launching force or a canned flight animation.

## 2026-12-20: Separate project, shared files

Parcel Rush lives beside Cricket Rivals, in its own Unity project. Claude and Codex should use this repository's documents and source files to share context; they do not automatically share chat memory.
