# Story 001: Nhân vật, camera, di chuyển, lướt né, combo kiếm

> **Epic**: Tiên Lộ Kỳ Duyên (Unity)
> **Status**: In Progress
> **Layer**: Foundation
> **Type**: Visual/Feel
> **Estimate**: L
> **Build step**: core
> **Manifest Version**: N/A (minimal — no control manifest)
> **Last Updated**: 2026-11-27

## Context

**GDD**: `design/game-brief.md`
**Requirement**: `Brief MVP feature 1`

**ADR Governing Implementation**: N/A (minimal — no ADRs)
**ADR Decision Summary**: N/A (minimal — no ADRs)
**ADR Version**: N/A (minimal — no ADRs)

**Engine**: Unity 6000.6.10f1 | **Risk**: NOT ASSESSED (no VERSION.md risk rating)
**Engine Notes**: none (no ADR engine-compatibility analysis at minimal)

**Control Manifest Rules (this layer)**: N/A (minimal — no control manifest)

---

## Acceptance Criteria

*From `design/game-brief.md` (Features 1, Controls, First minute, Build order step 1):*

- [ ] A Mixamo humanoid hero (from `Assets/Art/Placeholder/Mixamo/`) stands in a test scene on the URP PC renderer; if the Mixamo files are not there yet, a capsule-and-box placeholder stands in and the controller works unchanged when the model is swapped
- [ ] WASD moves the hero relative to the camera with idle / run blending; Space jumps
- [ ] Camera tilts ~40° behind and above the hero, follows smoothly, mouse wheel zooms between a near and far limit
- [ ] Shift dodges a short distance in the move direction with a brief invulnerability window and an afterimage trail (fading ghost copies of the hero)
- [ ] Left mouse chains a 3-hit sword combo; each hit plays its own animation, turns to the nearest enemy within reach, and draws a crescent slash VFX bright on its outer edge (art bible §4 Thanh Linh, §9 three beats)
- [ ] One training enemy (Yêu Hồ placeholder) takes damage, flashes, shows floating numbers and dies into a linh khí burst
- [ ] Hit-stop of a few frames and a light camera shake on each connecting hit
- [ ] Every tuning value (move speed, dodge distance and time, combo timing windows, damage, camera angle and zoom) lives in a ScriptableObject config, never hard-coded

---

## Implementation Notes

- Unity Input System (installed, `Assets/InputSystem_Actions.inputactions`), CharacterController or Rigidbody movement, Animator with a Humanoid avatar.
- New projects in 6.6 enter Play Mode without a domain reload: reset static state explicitly (`docs/engine-reference/unity/current-best-practices.md`, "6.3 → 6.6").
- Combo and damage rules mirror the browser prototype's `castBasic` and `hurtEnemy` (`prototypes/tien-lo-ky-duyen/index.html`).
- Mixamo export: FBX for Unity, character With Skin, animations Without Skin, locomotion In Place.

---

## Out of Scope

- Story 002: the four spells and their VFX
- Story 004: real enemy AI and the other enemy kinds

---

## Files

- Assets/Scripts/Player/HeroController.cs
- Assets/Scripts/Player/HeroCombat.cs
- Assets/Scripts/Player/DodgeAfterimage.cs
- Assets/Scripts/Camera/FollowCamera.cs
- Assets/Scripts/Combat/Damageable.cs
- Assets/Scripts/Config/HeroConfig.cs
- Assets/Scenes/Sandbox.unity

---

## QA Test Cases

*N/A — no qa-lead specs at this tier; implement against the Acceptance Criteria above*

## Test Evidence

Visual/Feel: retained screenshot of the combo and the dodge afterimage in `production/qa/evidence/story-001-evidence.md` (not waived at `qa.level: minimal`).

## Dependencies

- None. The Mixamo files from the person improve it but do not block it.
