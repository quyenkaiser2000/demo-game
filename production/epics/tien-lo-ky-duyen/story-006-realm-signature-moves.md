# Story 006: 3 chiêu đặc trưng của cảnh giới

> **Epic**: Tiên Lộ Kỳ Duyên (Unity)
> **Status**: Ready
> **Layer**: Feature
> **Type**: Visual/Feel
> **Estimate**: L
> **Build step**: core
> **Manifest Version**: N/A (minimal — no control manifest)
> **Last Updated**: —

## Context

**GDD**: `design/game-brief.md`
**Requirement**: `Brief MVP feature 5`

**ADR Governing Implementation**: N/A (minimal — no ADRs)
**ADR Decision Summary**: N/A (minimal — no ADRs)
**ADR Version**: N/A (minimal — no ADRs)

**Engine**: Unity 6000.6.10f1 | **Risk**: NOT ASSESSED (no VERSION.md risk rating)
**Engine Notes**: none (no ADR engine-compatibility analysis at minimal)

**Control Manifest Rules (this layer)**: N/A (minimal — no control manifest)

---

## Acceptance Criteria

*From `design/game-brief.md` (Features 5, Hooks, Controls):*

- [ ] Ngự kiếm phi hành (Trúc Cơ, key F): the hero stands on a flying sword and flies over the continent at speed with a ribbon trail; F again lands; no attacks while flying
- [ ] Kim Đan bộc phát (Kim Đan, key R): a timed burst state — golden core aura, faster combo and stronger skills — with a cooldown
- [ ] Pháp Tướng Thiên Địa (Nguyên Anh, key R): a giant spectral golden avatar rises behind the hero and strikes an area, the most spectacular move in the game
- [ ] Each move is locked until its realm, shown locked on the HUD
- [ ] Each has the gather / release / dissipate beats (§9) and follows the bloom rules (§4)
- [ ] All values (speeds, durations, cooldowns, damage) in configs

---

## Implementation Notes

- Flight needs a camera mode with a wider follow distance.

---

## Out of Scope

- Story 005: unlocking the realms themselves

---

## Files

- Assets/Scripts/Skills/Signature/SwordFlight.cs
- Assets/Scripts/Skills/Signature/GoldenCoreBurst.cs
- Assets/Scripts/Skills/Signature/HeavenEarthAvatar.cs
- Assets/VFX/Signature/

---

## QA Test Cases

*N/A — no qa-lead specs at this tier; implement against the Acceptance Criteria above*

## Test Evidence

Visual/Feel: retained screenshots of each move in `production/qa/evidence/story-006-evidence.md`.

## Dependencies

- production/epics/tien-lo-ky-duyen/story-005-realms-tribulation.md
