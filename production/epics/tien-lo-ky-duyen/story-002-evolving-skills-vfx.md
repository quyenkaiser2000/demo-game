# Story 002: Hệ thống skill tiến hóa và VFX Luyện Khí

> **Epic**: Tiên Lộ Kỳ Duyên (Unity)
> **Status**: Ready
> **Layer**: Core
> **Type**: Visual/Feel
> **Estimate**: L
> **Build step**: core
> **Manifest Version**: N/A (minimal — no control manifest)
> **Last Updated**: —

## Context

**GDD**: `design/game-brief.md`
**Requirement**: `Brief MVP feature 4`

**ADR Governing Implementation**: N/A (minimal — no ADRs)
**ADR Decision Summary**: N/A (minimal — no ADRs)
**ADR Version**: N/A (minimal — no ADRs)

**Engine**: Unity 6000.6.10f1 | **Risk**: NOT ASSESSED (no VERSION.md risk rating)
**Engine Notes**: none (no ADR engine-compatibility analysis at minimal)

**Control Manifest Rules (this layer)**: N/A (minimal — no control manifest)

---

## Acceptance Criteria

*From `design/game-brief.md` (Features 4, Your systems skill table) and `design/art/art-bible.md` §4, §9:*

- [ ] A skill definition holds one entry per realm (Luyện Khí, Trúc Cơ, Kim Đan, Nguyên Anh) — damage, cooldown, shape and VFX prefab — so a later realm swaps the form without new code
- [ ] Keys 1–4 cast Thanh Phong Kiếm, Chưởng Tâm Lôi, Hỏa Liên, Kim Quang Trận; a hotbar shows each icon and a clockwise cooldown sweep
- [ ] Luyện Khí forms play: one flying sword with a ribbon trail; chain lightning jumping between nearby enemies; a fire lotus that blooms then bursts in an area; Kim Quang Trận locked until Trúc Cơ (shown locked)
- [ ] Each VFX has the three beats gather, release, dissipate (§9) and glows from a white core outward (§4); only linh khí and yêu khí exceed the bloom threshold
- [ ] Every cast plays a Mixamo casting animation on the hero
- [ ] Damage from an area skill adds into one rising number per cast
- [ ] A debug key cycles the hero's realm so every realm's form can be seen (the forms beyond Luyện Khí may be stand-ins until story 005 fills them)
- [ ] All skill values live in the skill definitions, never hard-coded

---

## Implementation Notes

- VFX Graph on URP for the effects; bloom via the URP Volume (`Assets/Settings/DefaultVolumeProfile.asset`).
- Damage, ranges and cooldowns start from the browser prototype's `config.js` values.

---

## Out of Scope

- Story 005: the realm progression that unlocks the later forms
- Story 006: the three realm signature moves

---

## Files

- Assets/Scripts/Skills/SkillDefinition.cs
- Assets/Scripts/Skills/SkillCaster.cs
- Assets/Scripts/Skills/Effects/ (one script per skill)
- Assets/VFX/ (VFX Graph assets)
- Assets/Scripts/UI/Hotbar.cs

---

## QA Test Cases

*N/A — no qa-lead specs at this tier; implement against the Acceptance Criteria above*

## Test Evidence

Visual/Feel: retained screenshots of each Luyện Khí skill in `production/qa/evidence/story-002-evidence.md`.

## Dependencies

- production/epics/tien-lo-ky-duyen/story-001-hero-movement-combo.md
