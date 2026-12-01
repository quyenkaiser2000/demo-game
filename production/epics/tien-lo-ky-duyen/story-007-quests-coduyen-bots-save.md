# Story 007: Nhiệm vụ, cơ duyên, tu sĩ bot (mỏng), lưu game

> **Epic**: Tiên Lộ Kỳ Duyên (Unity)
> **Status**: Ready
> **Layer**: Feature
> **Type**: Integration
> **Estimate**: L
> **Build step**: core
> **Manifest Version**: N/A (minimal — no control manifest)
> **Last Updated**: —

## Context

**GDD**: `design/game-brief.md`
**Requirement**: `Brief MVP feature 7`

**ADR Governing Implementation**: N/A (minimal — no ADRs)
**ADR Decision Summary**: N/A (minimal — no ADRs)
**ADR Version**: N/A (minimal — no ADRs)

**Engine**: Unity 6000.6.10f1 | **Risk**: NOT ASSESSED (no VERSION.md risk rating)
**Engine Notes**: none (no ADR engine-compatibility analysis at minimal)

**Control Manifest Rules (this layer)**: N/A (minimal — no control manifest)

---

## Acceptance Criteria

*From `design/game-brief.md` (Features 7, Your systems, Goal & fail state, Keep) and the browser prototype's rules:*

- [ ] Three NPCs (Trần chưởng quỹ, Liễu dược sư, Mạc thủ sơn) with `!` / `?` markers and a dialog box; the five-quest chain of the prototype (slay foxes, gather Linh Đào Hoa, deliver the letter, slay golems, slay the boss), with a tracker and an objective arrow
- [ ] The seal on the way to Vân Phong Đỉnh breaks when the last quest is accepted
- [ ] Cơ duyên: each new character gets a fate seed that places 3 of the 6 cơ duyên at 3 of 6 spots; each grants its unique effect (as in the prototype); a light beam marks unfound ones
- [ ] Tu sĩ bot (thin stand-in): a handful of labelled `[bot]` cultivators walk the town and a forest edge, and post in a chat box
- [ ] Save on each quest, cơ duyên and breakthrough; the title screen continues the save or starts a new character with a new fate seed
- [ ] Win: slaying the boss shows a results screen (realm, fate seed, cơ duyên found, time, kills, deaths)

---

## Implementation Notes

- Quest text, cơ duyên definitions and chat lines come from `prototypes/tien-lo-ky-duyen/index.html` (`QUESTS`, `CODUYEN`, `CHAT_POOL`).
- Save with `JsonUtility` to `Application.persistentDataPath`.

---

## Out of Scope

- Story 008: the full crowded-world system beyond the thin bots

---

## Files

- Assets/Scripts/Quests/QuestLog.cs, QuestGiver.cs
- Assets/Scripts/Fate/FateSeed.cs, CoDuyen.cs
- Assets/Scripts/World/BotCultivator.cs
- Assets/Scripts/Save/SaveSystem.cs
- Assets/Scripts/UI/DialogBox.cs, QuestTracker.cs, ChatBox.cs, TitleScreen.cs, ResultsScreen.cs

---

## QA Test Cases

*N/A — no qa-lead specs at this tier; implement against the Acceptance Criteria above*

## Test Evidence

Integration: Test: waived at qa.level minimal.

## Dependencies

- production/epics/tien-lo-ky-duyen/story-003-continent-four-zones.md
- production/epics/tien-lo-ky-duyen/story-005-realms-tribulation.md
