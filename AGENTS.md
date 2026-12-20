# Parcel Rush working rules

Read `README.md`, `Docs/VISION.md`, and `Docs/DECISIONS.md` before changing the game. Keep decisions in `Docs/DECISIONS.md` so Claude and Codex share the same context.

## Project structure

- Keep game-owned assets under `Assets/ParcelRush/` and third-party packages outside it.
- Add folders when content needs them. Use `Runtime/<Feature>` for gameplay code, `Editor` for editor-only tools, and clear homes for scenes, art, audio, and UI assets.
- Give each behavior one owner. Search the project before adding a new class or method, and reuse or extend the existing implementation when it serves the same purpose.
- Keep dependencies between features explicit. Avoid broad manager classes, parallel implementations of the same rule, and unused abstractions.

## Code

- Write clean, production-quality C# with focused classes, clear names, and small methods.
- Do not add code comments or documentation comments. Make intent clear through names and structure.
- Use the `ParcelRush` namespace and feature namespaces where useful. Keep fields private unless a wider API is needed; use serialized fields for Inspector tuning.
- Remove unused code and avoid duplicate state or logic. Keep tuning values in one clear place.
- Add tests for meaningful behavior and risks, not tests that only repeat implementation details.

## Unity workflow

- Use the Unity MCP bridge to inspect and change Unity scenes, assets, prefabs, and project settings directly.
- After source edits, refresh and validate in Unity through MCP. Check compilation and console errors before declaring a change complete.
- A Unity domain reload can disconnect an MCP call after a change was applied. Inspect the actual Unity state before retrying a mutation.
- Parcel Rush targets Android only in portrait orientation. Windows is the development host, not the release target.
