# Story 003: Đại lục 4 vùng và trận nhãn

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
**Requirement**: `Brief MVP feature 2`

**ADR Governing Implementation**: N/A (minimal — no ADRs)
**ADR Decision Summary**: N/A (minimal — no ADRs)
**ADR Version**: N/A (minimal — no ADRs)

**Engine**: Unity 6000.6.10f1 | **Risk**: NOT ASSESSED (no VERSION.md risk rating)
**Engine Notes**: none (no ADR engine-compatibility analysis at minimal)

**Control Manifest Rules (this layer)**: N/A (minimal — no control manifest)

---

## Acceptance Criteria

*From `design/game-brief.md` (Features 2, Look and references) and `design/art/art-bible.md` §2, §4, §6:*

- [ ] One seamless walkable continent with four zones: Thanh Vân Trấn (hub), Đào Hoa Lâm, Phù Thạch Sơn (highland with floating rocks), Vân Phong Đỉnh (peak), reachable on foot without loading screens
- [ ] Each zone reads as itself at a glance: town pagodas and plaza; peach forest; angular stone and pines with cyan crystals; dark peak with dead trees and red crystals (§6 density table)
- [ ] A trận nhãn in each zone heals while standing on it and activates on first touch (a respawn point for story 004's deaths)
- [ ] Lighting, fog and colour follow §2 and §4 per zone: warm afternoon town, high-key pink forest, cool clear highland, dusky peak; atmospheric fog by distance
- [ ] A zone name banner appears when the hero enters a zone
- [ ] Placeholder low-poly models (built from primitives or free assets) for buildings, trees and rocks; nothing blocks the hero's path between zones
- [ ] The hero is never hidden: occluders between camera and hero fade (§6)
- [ ] Holds 60 fps at 1080p on the development Mac with the full continent loaded (technical-preferences budget: 16.6 ms, < 2,000 draw calls)

---

## Implementation Notes

- Unity Terrain or modular meshes; URP Volume per zone for grading.
- Zone layout follows the browser prototype's progression (town → forest → highland → peak).

---

## Out of Scope

- Story 004: enemies and their camps in each zone
- Story 007: NPCs and quests in the town

---

## Files

- Assets/Scenes/Continent.unity
- Assets/Scripts/World/Shrine.cs
- Assets/Scripts/World/ZoneVolume.cs
- Assets/Scripts/Camera/OccluderFade.cs
- Assets/Art/Placeholder/Environment/

---

## QA Test Cases

*N/A — no qa-lead specs at this tier; implement against the Acceptance Criteria above*

## Test Evidence

Visual/Feel: retained screenshot of each zone in `production/qa/evidence/story-003-evidence.md`.

## Dependencies

- production/epics/tien-lo-ky-duyen/story-001-hero-movement-combo.md
