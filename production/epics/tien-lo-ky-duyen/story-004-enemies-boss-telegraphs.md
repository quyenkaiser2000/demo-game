# Story 004: Yêu thú, boss và vùng cảnh báo

> **Epic**: Tiên Lộ Kỳ Duyên (Unity)
> **Status**: Ready
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: L
> **Build step**: core
> **Manifest Version**: N/A (minimal — no control manifest)
> **Last Updated**: —

## Context

**GDD**: `design/game-brief.md`
**Requirement**: `Brief MVP feature 6`

**ADR Governing Implementation**: N/A (minimal — no ADRs)
**ADR Decision Summary**: N/A (minimal — no ADRs)
**ADR Version**: N/A (minimal — no ADRs)

**Engine**: Unity 6000.6.10f1 | **Risk**: NOT ASSESSED (no VERSION.md risk rating)
**Engine Notes**: none (no ADR engine-compatibility analysis at minimal)

**Control Manifest Rules (this layer)**: N/A (minimal — no control manifest)

---

## Acceptance Criteria

*From `design/game-brief.md` (Features 6, Challenge, Goal & fail state) and the browser prototype's enemy rules:*

- [ ] Yêu Hồ: aggro, chase, 0.38 s windup with a line telegraph, lunge bite
- [ ] Thạch Quái: slow approach, 1.0 s windup with a 3.2 m circle telegraph, ground slam
- [ ] Độc Phong: hovers ~1.6 m up, keeps range, fires poison orbs after a windup
- [ ] Huyết Lang Yêu Vương on Vân Phong Đỉnh: claw sector, charge line, three expanding blood rings with a safe gap, howl that summons foxes at 66% and 33% HP, enrage below 33%
- [ ] Telegraphs use art bible §4: rim `#FF3355`, dark border band, sweeping fill; never bloom
- [ ] Camps per zone; strength scales by zone (town edge weakest, peak strongest); a cleared camp respawns after a delay when the hero is far
- [ ] Enemies leash back home when dragged too far; the hero's death respawns them at full health
- [ ] Hero death: fade to white mist (§2), respawn at the nearest activated trận nhãn keeping tu vi
- [ ] Placeholder low-poly enemies keep the silhouettes of art bible §3 (three fanned tails, top-heavy golem, diamond wasp, wedge wolf with radiating mane)
- [ ] All enemy values in ScriptableObject configs

---

## Implementation Notes

- AI states and numbers mirror `enemyUpdate`, `foxAI`, `golemAI`, `waspAI`, `bossAI` in `prototypes/tien-lo-ky-duyen/index.html` and `config.js`.

---

## Out of Scope

- Story 005: tu vi rewards and realm gating of the peak

---

## Files

- Assets/Scripts/Enemies/EnemyBrain.cs
- Assets/Scripts/Enemies/FoxDemon.cs, RockGolem.cs, PoisonWasp.cs, BloodWolfKing.cs
- Assets/Scripts/Enemies/EnemyCamp.cs
- Assets/Scripts/Combat/Telegraph.cs
- Assets/Scripts/Config/EnemyConfig.cs

---

## QA Test Cases

*N/A — no qa-lead specs at this tier; implement against the Acceptance Criteria above*

## Test Evidence

Logic: Test: waived at qa.level minimal.

## Dependencies

- production/epics/tien-lo-ky-duyen/story-001-hero-movement-combo.md
- production/epics/tien-lo-ky-duyen/story-003-continent-four-zones.md
