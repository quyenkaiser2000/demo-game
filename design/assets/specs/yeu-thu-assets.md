# Asset Specs — Character: Yêu thú (enemy roster and boss)

> **Source**: design/assets/entity-inventory.md (#7–10); design/game-brief.md
> **Art Bible**: design/art/art-bible.md
> **Generated**: 2026-11-27
> **Status**: 13 assets specced / 13 approved / 0 in production / 0 done
> **Review**: art-director and technical-artist skipped — Solo mode: specs derived in-session from the art bible; technical constraints not validated. Poly and texture-memory budgets are not set (art bible §8).

**Rules for every enemy (art bible §3, §4):** spiky, angular silhouettes, never soft curves; yêu khí is dark at the core and bright at the rim, Huyết Yêu `#D62A5E` with core `#2A0A1A`, and blooms only within that hue band; shadows are coloured violet, never black. Textures 2K (desired, no budget set — §8); 2 LOD levels (§5). Telegraphs (#45), boss blood rings (#46), poison orbs (#47), death dissolve (#48) and boss aura (#50) are specced with the VFX set, not here.

---

## ASSET-010 — Yêu Hồ: mô hình

| Field | Value |
|-------|-------|
| Category | 3D (rigged quadruped) |
| Dimensions | ~1.4 m long, ~0.8 m tall |
| Format | FBX, 1 unit = 1 m |
| Naming | `enemy_yeuho_lod0.fbx`, `enemy_yeuho_lod1.fbx` |
| Polycount | Not set (art bible §8). 2 LODs |
| Texture Res | see ASSET-011 |

**Visual Description:**
Low demonic fox with a long horizontal body, deep violet fur and paler belly. Three tails fanned upward like a folding fan behind the back, tips glowing magenta-crimson (dark at the root, bright at the tip). Pointed ears, long muzzle, small amber eyes, fur spiking along the neck.

**Art Bible Anchors:**
- §3: low, horizontal, three fanned tails, pointed ears — reads as fast and lunging.
- §4: yêu khí rule on the tail tips.

**Generation Prompt:**
```
creature turnaround sheet, front / side / back view, demonic fox yaoguai, low long horizontal body, deep violet-purple fur with paler belly, three fox tails fanned upward like a folding fan, tail tips glowing magenta-crimson with dark roots (glow at the rim, dark at the core), sharp pointed ears, long narrow muzzle, small amber eyes, spiky raised fur along the neck and spine, angular aggressive silhouette, hand-painted stylized texture, soft warm key light from upper left, cool violet shadows, plain light grey background, game creature concept art
negative: cute, round, chibi, kitsune girl, humanoid, nine tails, white fox, soft curves, black outline, photorealistic fur, text, watermark
```

**Status:** Needed

## ASSET-011 — Yêu Hồ: texture

| Field | Value |
|-------|-------|
| Category | Texture / material |
| Dimensions | albedo 2K; tail-tip emissive mask 512 |
| Format | PNG working files; URP Lit with emissive |
| Naming | `enemy_yeuho_albedo_2k.png`, `enemy_yeuho_emissive_512.png` |

**Visual Description:** hand-painted fur in §6's three layers; emissive only on the tail tips, within the Huyết Yêu band.

**Status:** Needed

## ASSET-012 — Yêu Hồ: animation

| Field | Value |
|-------|-------|
| Category | 3D animation |
| Format | FBX animation |
| Naming | `anim_yeuho_[walk/run/windup/lunge/hit/stun/death].fbx` |

**Visual Description:** windup lowers the body and bares the teeth for 0.38 s (matches the line telegraph, `fox_windup` in the prototype config), then a fast lunge; stun wobbles; death collapses into the dissolve VFX.

**Status:** Needed

---

## ASSET-013 — Thạch Quái: mô hình

| Field | Value |
|-------|-------|
| Category | 3D (rigged heavy humanoid) |
| Dimensions | ~2.6 m tall, wider than tall |
| Format | FBX, 1 unit = 1 m |
| Naming | `enemy_thachquai_lod0.fbx`, `enemy_thachquai_lod1.fbx` |
| Polycount | Not set (art bible §8). 2 LODs |
| Texture Res | see ASSET-014 |

**Visual Description:**
Golem of angular stacked boulders, grey-violet stone with moss only on top faces. Top-heavy, long arms nearly reaching the ground, boulder fists. Yêu khí crystals jut from back and shoulders (dark core, crimson-magenta rim) and a glowing crack runs across the chest.

**Art Bible Anchors:**
- §3: wider than tall, top-heavy, crystal spikes — reads as slow and heavy-hitting.
- §4: crystals follow the yêu khí rule; background crystals in §4 stay dimmer than these.

**Generation Prompt:**
```
creature turnaround sheet, front / side / back view, rock golem yaoguai, body built from angular stacked boulders, grey-violet stone with moss only on top surfaces, top-heavy wide silhouette wider than tall, long arms with massive boulder fists nearly touching the ground, jagged crimson-magenta crystals jutting from back and shoulders, crystals dark at the core and glowing at the edges, glowing crack in the chest, small glowing eyes in a blocky head, hand-painted stylized texture, warm key light from upper left, cool violet shadows, plain light grey background, game creature concept art
negative: cute, round blobby, lava, orange fire, smooth rock, robot, black outline, photorealistic, text, watermark
```

**Status:** Needed

## ASSET-014 — Thạch Quái: texture

| Field | Value |
|-------|-------|
| Category | Texture / material |
| Dimensions | albedo 2K; crystal emissive mask 512 |
| Format | PNG working files; URP Lit with emissive |
| Naming | `enemy_thachquai_albedo_2k.png`, `enemy_thachquai_emissive_512.png` |

**Visual Description:** painted stone with chipped edges and top moss; emissive on crystals and the chest crack only.

**Status:** Needed

## ASSET-015 — Thạch Quái: animation

| Field | Value |
|-------|-------|
| Category | 3D animation |
| Format | FBX animation |
| Naming | `anim_thachquai_[walk/windup/slam/hit/death].fbx` |

**Visual Description:** windup raises both arms overhead for 1.0 s (matches the 3.2 m circle telegraph, `golem_windup` / `golem_radius` in the prototype config), then slams down; death breaks apart into boulders as the crystals dim.

**Status:** Needed

---

## ASSET-016 — Độc Phong: mô hình

| Field | Value |
|-------|-------|
| Category | 3D (rigged flyer) |
| Dimensions | ~1.2 m long; hovers ~1.6 m above ground |
| Format | FBX, 1 unit = 1 m |
| Naming | `enemy_docphong_lod0.fbx`, `enemy_docphong_lod1.fbx` |
| Polycount | Not set (art bible §8). 2 LODs |
| Texture Res | see ASSET-017 |

**Visual Description:**
Slender diamond-shaped wasp; abdomen striped sour yellow-green `#B5E33A` and deep violet-brown with a thin crimson rim line; sharp stinger, red compound eyes, four translucent whitish wings. Always hovering with a clear gap between body and ground shadow.

**Art Bible Anchors:**
- §3: slender diamond body hovering clear of its shadow — reads as ranged and airborne.
- §4: poison colour, no bloom; thin yêu khí rim marks it as "the monster's".

**Generation Prompt:**
```
creature turnaround sheet, front / side / top view, giant poison wasp yaoguai, slender diamond-shaped body, abdomen striped sour yellow-green (#B5E33A) and deep violet-brown with a thin crimson rim line, long sharp stinger, red compound eyes, four translucent whitish wings, thin angular legs, hovering pose with a clear gap above the ground, hand-painted stylized texture, warm key light from upper left, cool violet shadows, plain light grey background, game creature concept art
negative: cute bee, fuzzy round bumblebee, yellow-black hazard stripes, neon glow, butterfly wings, black outline, photorealistic, text, watermark
```

**Status:** Needed

## ASSET-017 — Độc Phong: texture

| Field | Value |
|-------|-------|
| Category | Texture / material |
| Dimensions | body albedo 2K; wings 1K with alpha |
| Format | PNG working files; URP Lit (body), URP transparent (wings) |
| Naming | `enemy_docphong_albedo_2k.png`, `enemy_docphong_wing_1k.png` |

**Visual Description:** painted chitin with soft sheen; wings translucent white with fine veins, no glow.

**Status:** Needed

## ASSET-018 — Độc Phong: animation

| Field | Value |
|-------|-------|
| Category | 3D animation |
| Format | FBX animation |
| Naming | `anim_docphong_[hover/windup/shoot/hit/death].fbx` |

**Visual Description:** constant wing beat; windup curls the abdomen forward for 0.45 s, then a stinger flick fires the orb; death spirals down.

**Status:** Needed

---

## ASSET-019 — Huyết Lang Yêu Vương: mô hình

| Field | Value |
|-------|-------|
| Category | 3D (rigged quadruped boss) |
| Dimensions | ~5 m long, ~2.5 m at the shoulder |
| Format | FBX, 1 unit = 1 m |
| Naming | `boss_huyetlang_lod0.fbx`, `boss_huyetlang_lod1.fbx` |
| Polycount | Not set (art bible §8). 2 LODs |
| Texture Res | see ASSET-020 |

**Visual Description:**
Colossal wolf in a forward-pointing wedge: massive shoulders and head, narrow hips. Black fur with a blood-red undertone; a mane of radiating crimson spikes along the neck and spine, bright at the tips and dark at the roots. Glowing red eyes, ivory claws and fangs, glowing demonic cracks on the body. Brighter mane and eyes when enraged (below 33% HP).

**Art Bible Anchors:**
- §3: wedge plus radiating spiked mane; the only size exception, still smaller than Vân Phong Đỉnh.
- §2: low-key boss lighting with crimson underglow.
- §4: yêu khí rule on mane, eyes, cracks.

**Generation Prompt:**
```
boss creature turnaround sheet, front / side / back view, colossal blood wolf demon king, wedge-shaped silhouette pointing forward with massive shoulders and head and narrow hips, black fur with deep blood-red undertone, mane of radiating crimson spikes along the neck and spine, spikes glowing at the tips and dark at the roots, glowing red eyes, ivory claws and fangs, glowing demonic cracks on the body, menacing low stance, hand-painted stylized texture, dramatic low-key lighting with crimson underglow, cool violet-grey ambient, plain dark grey background, game boss concept art
negative: cute, werewolf humanoid, armor, multiple heads, fire breath, purple, smooth round shapes, black outline, photorealistic fur, text, watermark
```

**Status:** Needed

## ASSET-020 — Huyết Lang Yêu Vương: texture

| Field | Value |
|-------|-------|
| Category | Texture / material |
| Dimensions | albedo 2K; emissive mask (mane, eyes, cracks) 1K |
| Format | PNG working files; URP Lit with emissive (enrage raises intensity) |
| Naming | `boss_huyetlang_albedo_2k.png`, `boss_huyetlang_emissive_1k.png` |

**Visual Description:** painted fur and scarred hide; emissive within the Huyết Yêu band, one step brighter on enrage.

**Status:** Needed

## ASSET-021 — Huyết Lang Yêu Vương: animation

| Field | Value |
|-------|-------|
| Category | 3D animation |
| Format | FBX animation |
| Naming | `anim_huyetlang_[walk/claw/charge_windup/charge/howl/enrage/hit/death].fbx` |

**Visual Description:** claw windup 0.55 s (140° sector telegraph); charge windup 0.95 s with lowered head (line telegraph), then a 26 m/s dash; howl raises the head and summons foxes at 66% and 33% HP; enrage shakes the mane; death collapses and the yêu khí drains away. Timings match the prototype's boss AI.

**Status:** Needed

---

## ASSET-022 — Âm thanh yêu thú

| Field | Value |
|-------|-------|
| Category | Audio (description only) |
| Format | WAV 48 kHz |
| Naming | `sfx_[enemy]_[name]_[nn].wav` |

**Description:**
- Yêu Hồ: short hoarse growl on windup, sharp bite.
- Thạch Quái: grinding stone footsteps, deep boom and rumble on the slam.
- Độc Phong: constant buzz (the colourblind backup for the poison colour, §4); a "pfft" on firing.
- Boss: long pack-calling howl, charge-up roar before the dash, claws scraping rock.
- Every enemy's windup sound is the backup cue for its telegraph (§4). audio-director owns the details.

**Status:** Needed
