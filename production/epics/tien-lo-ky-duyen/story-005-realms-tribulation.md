# Story 005: 4 cảnh giới, tu vi và độ kiếp

> **Epic**: Tiên Lộ Kỳ Duyên (Unity)
> **Status**: Ready
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: M
> **Build step**: core
> **Manifest Version**: N/A (minimal — no control manifest)
> **Last Updated**: —

## Context

**GDD**: `design/game-brief.md`
**Requirement**: `Brief MVP feature 3`

**ADR Governing Implementation**: N/A (minimal — no ADRs)
**ADR Decision Summary**: N/A (minimal — no ADRs)
**ADR Version**: N/A (minimal — no ADRs)

**Engine**: Unity 6000.6.10f1 | **Risk**: NOT ASSESSED (no VERSION.md risk rating)
**Engine Notes**: none (no ADR engine-compatibility analysis at minimal)

**Control Manifest Rules (this layer)**: N/A (minimal — no control manifest)

---

## Acceptance Criteria

*From `design/game-brief.md` (Features 3, Core loop, Challenge, skill table) and `design/art/art-bible.md` §2:*

- [ ] Killing enemies and finishing quests grants tu vi; Luyện Khí climbs tầng 1–9 with a growing requirement per tầng
- [ ] At full tu vi, B starts a tribulation only when no enemy is near; it is refused otherwise with a message
- [ ] Tribulation: world desaturates to storm grey, three lightning strikes hit the hero (non-lethal), a qi vortex gathers, then a golden pillar (§2)
- [ ] Each breakthrough moves to the next realm — Trúc Cơ, Kim Đan, Nguyên Anh — raising HP and attack, and switching every skill to that realm's form (story 002 definitions)
- [ ] Kim Quang Trận unlocks at Trúc Cơ; the combo becomes 5 hits at Kim Đan
- [ ] HUD shows realm name, tu vi bar and the B prompt when full
- [ ] Vân Phong Đỉnh is meant for Kim Đan or higher: entering it below Kim Đan shows a warning (it does not block — the brief allows "cơ duyên tốt cộng kỹ năng")
- [ ] Realm requirements and stat multipliers live in a config

---

## Implementation Notes

- Tu vi curve starts from the prototype's `req_base`, `req_growth`, `tc_req`; extend with two more realm thresholds.

---

## Out of Scope

- Story 006: the signature moves each realm unlocks

---

## Files

- Assets/Scripts/Progression/Cultivation.cs
- Assets/Scripts/Progression/Tribulation.cs
- Assets/Scripts/Config/RealmConfig.cs
- Assets/Scripts/UI/RealmHud.cs

---

## QA Test Cases

*N/A — no qa-lead specs at this tier; implement against the Acceptance Criteria above*

## Test Evidence

Logic: Test: waived at qa.level minimal.

## Dependencies

- production/epics/tien-lo-ky-duyen/story-002-evolving-skills-vfx.md
- production/epics/tien-lo-ky-duyen/story-004-enemies-boss-telegraphs.md
