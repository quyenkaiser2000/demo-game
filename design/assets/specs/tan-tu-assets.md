# Asset Specs — Character: Tán tu (hero)

> **Source**: design/assets/entity-inventory.md (#1); design/game-brief.md
> **Art Bible**: design/art/art-bible.md
> **Generated**: 2026-11-27
> **Status**: 9 assets specced / 9 approved / 0 in production / 0 done
> **Review**: art-director and technical-artist skipped — Solo mode: specs derived in-session from the art bible; technical constraints not validated. Poly and texture-memory budgets are not set (art bible §8).

Prompts are in English (image and 3D generators read English best). Workflow: make a concept turnaround with an image tool, then feed it to an image-to-3D tool or a 3D artist.

---

## ASSET-001 — Mô hình Tán tu

| Field | Value |
|-------|-------|
| Category | 3D (rigged humanoid) |
| Dimensions | ~1.75 m tall, head = 1/7 of height |
| Format | FBX, 1 unit = 1 m, pivot at feet |
| Naming | `char_hero_tantu_lod0.fbx`, `_lod1`, `_lod2` |
| Polycount | Not set (art bible §8). 3 LOD levels (§5) |
| Texture Res | see ASSET-004 |

**Visual Description:**
Slender young cultivator in two-layer crossed-collar hanfu: ivory inner robe, thinner outer robe with jade-green trim at collar, cuffs and hem; wide sleeves hanging past the wrists; jade sash with two short tails at the front. Long black hair half tied up, small top knot with a jade crown and hairpin. Upright stance, open shoulders, low centre of gravity.

**Art Bible Anchors:**
- §1: near-realistic proportions, no chibi; power shown through linh khí, not size.
- §3: read by the S-curve ribbon and diagonal sword; soft curved shapes.
- §4: white robe V ≤ 95%, teal trim S ≤ 60%, no emissive.
- §5: brightest of the human group; identified by silhouette, not face, at the 40° camera.

**Generation Prompt:**
```
character turnaround sheet, front / side / back / 3/4 view, full body, young xianxia cultivator man, slender realistic proportions (7 heads tall), layered Chinese hanfu with crossed collar, inner robe ivory white, thin outer robe with muted jade-green (#6E9F8E) trim at collar, cuffs and hem, wide sleeves hanging past the wrists, jade sash at the waist with two short sash tails, long black hair half tied up, small jade crown and hairpin on the top knot, straight jian sword worn diagonally across the back, calm focused expression, hand-painted stylized texture, soft directional warm sunlight from upper left, cool violet shadows, plain light lavender-grey background, clean silhouette, game concept art
negative: chibi, big head, anime cel outline, black outlines, glossy plastic, photorealistic skin, armor, red clothing, glowing robe, busy background, extra limbs, text, watermark
```

**Status:** Needed

---

## ASSET-002 — Dải lụa (pi bo)

| Field | Value |
|-------|-------|
| Category | 3D (cloth) |
| Dimensions | ~2.5× arm span |
| Format | FBX ribbon strip (bones or Unity cloth) |
| Naming | `char_hero_ribbon.fbx`, `char_hero_ribbon_albedo_1k.png` |
| Polycount | Not set (art bible §8) |
| Texture Res | 1K |

**Visual Description:**
One thin teal silk ribbon draped over both elbows and looping behind the back in a single dominant S-curve. Both ends fade to translucent ivory. Always drifting lightly with motion.

**Art Bible Anchors:**
- §3, §5: the hero's only continuously trailing element; no NPC or bot may have one.
- §9 (Dunhuang): one main curve only.
- §4: faint glow below bloom threshold, except while casting.

**Generation Prompt:**
```
concept sketch of a single long flowing silk ribbon (pibo) draped over both elbows and looping behind the back of a xianxia cultivator, one dominant S-curve, teal silk fading to ivory translucent ends, soft wind motion, hand-painted stylized, light lavender background
negative: multiple ribbons, tangled, stiff, neon glow, black outline, text
```

**Status:** Needed

---

## ASSET-003 — Kiếm của Tán tu

| Field | Value |
|-------|-------|
| Category | 3D (prop) |
| Dimensions | ~1 m |
| Format | FBX, pivot at the grip (attaches to hand or back) |
| Naming | `prop_hero_jian.fbx` |
| Polycount | Not set (art bible §8) |
| Texture Res | shares ASSET-004 accessories sheet (2K) |

**Visual Description:**
Straight double-edged jian: silver blade with a faint cool blue sheen, gold cloud-scroll crossguard, plum silk-wrapped grip, jade pommel. Sheathed diagonally across the back, grip over the right shoulder.

**Art Bible Anchors:**
- §3: the diagonal grip is one of the two identifiers.
- §4: metallic UI-type gold, not reward gold; blade glows only while casting (ASSET-005).

**Generation Prompt:**
```
game prop design sheet, straight double-edged Chinese jian sword, silver blade with a faint cool blue sheen, gold cloud-scroll crossguard, plum-purple silk-wrapped grip, jade pommel stone, front and side view, hand-painted stylized texture, soft warm light, plain light grey background
negative: curved blade, katana, ornate fantasy spikes, glowing runes, red, black outline, photorealistic, text
```

**Status:** Needed

---

## ASSET-004 — Bộ texture Tán tu

| Field | Value |
|-------|-------|
| Category | Texture / material |
| Dimensions | robe 4K (desired, no budget set — §8); skin/hair 2K; accessories 2K |
| Format | PNG working files, Unity compresses on import; URP Lit material |
| Naming | `char_hero_robe_albedo_4k.png`, `char_hero_skinhair_albedo_2k.png`, `char_hero_acc_albedo_2k.png` (+ matching normals) |
| Polycount | — |
| Texture Res | per Dimensions |

**Visual Description:**
Hand-painted in §6's three layers: base colour, pattern (silk fibre, tonal cloud embroidery on trims), light noise. Cool violet shadows painted into folds, warm light on top planes. No black.

**Art Bible Anchors:**
- §6: hand-painted stylized, not realistic PBR; metal and jade only as small accents.
- §4: saturation/brightness ceilings; shadows use Tử Ảnh `#5A4A7A`.
- §8: URP shaders only, no Built-In shaders.

**Generation Prompt:**
```
hand-painted stylized fabric material swatches for a game character: ivory silk with subtle woven fiber texture, jade-green silk trim with faint tonal cloud embroidery, plum silk wrap, painted cool violet shadows in the folds and warm light on top planes, no black, flat even lighting for texture reference, square tiles
negative: photo scan, PBR metal, glossy, high contrast, black shadows, text
```

**Status:** Needed

---

## ASSET-005 — Vật liệu lưỡi kiếm phát sáng

| Field | Value |
|-------|-------|
| Category | VFX / material |
| Dimensions | glow mask 512 |
| Format | Shader Graph (URP), PNG mask |
| Naming | `mat_hero_jian_glow`, `vfx_hero_jian_edge_mask_512.png` |
| Polycount | — |
| Texture Res | 512 |

**Visual Description:**
No glow at rest. On casting Thanh Phong Kiếm the blade core goes white `#F2FFFF`, edges Thanh Linh `#8FF0FF`, bloom on for ~0.5 s, then fades from grip to tip.

**Art Bible Anchors:**
- §1, §4: linh khí glows from the core; HDR and bloom allowed.
- §9: gather, release, dissipate.

**Generation Prompt:** none (shader material).

**Status:** Needed

---

## ASSET-006 — Bộ animation Tán tu

| Field | Value |
|-------|-------|
| Category | 3D animation |
| Dimensions | — |
| Format | FBX animation on Unity Humanoid rig |
| Naming | `anim_hero_[action]_[nn].fbx`, e.g. `anim_hero_slash_01.fbx` |
| Polycount | — |
| Texture Res | — |

Clips: idle, run, slash_01–03, cast_sword, cast_thunder, cast_lotus, cast_ward, drink, hit, death, respawn, meditate (tribulation), talk, pickup.

**Visual Description:**
Crisp but soft motion with follow-through on sleeves and ribbon. Every skill in three beats: gather (weight back, ribbon draws in), release (very fast strike, hold 2–3 frames), dissipate (relax). Death: kneel, then dissolve to mist, matching VFX #49. Tribulation: seated lotus pose, floating ~0.5 m.

**Art Bible Anchors:**
- §5: restrained poses, no showboating.
- §9: three beats, hold frames on impact.
- §2: death fades to white, not a tragic collapse.

**Generation Prompt:** none (mocap or hand-keyed; reference Chinese sword-form footage).

**Status:** Needed

---

## ASSET-007 — Chân dung Tán tu

| Field | Value |
|-------|-------|
| Category | 2D / UI |
| Dimensions | 512×512 |
| Format | PNG, transparent background |
| Naming | `ui_portrait_hero_512.png` |
| Polycount | — |
| Texture Res | 512 |

**Visual Description:**
Bust portrait, 3/4 view, warm key from the left, warm rim on the right. Hand-painted like the 3D textures, empty background to sit on the plum silk dialog panel.

**Art Bible Anchors:**
- §7: used in the dialog box.
- §4: dark UI ground, bright character.

**Generation Prompt:**
```
bust portrait, 3/4 view, young xianxia cultivator man, long black hair half tied with small jade crown, ivory hanfu with jade-green trim, calm focused gaze, hand-painted stylized digital painting, warm key light from left, soft warm rim light on right, cool violet shadows, transparent / plain background, game dialogue portrait
negative: chibi, anime cel outline, black outline, photorealistic, armor, red, busy background, text, watermark
```

**Status:** Needed

---

## ASSET-008 — Hào quang linh khí của Tán tu

| Field | Value |
|-------|-------|
| Category | VFX |
| Dimensions | particle sprite 256, shared linh khí atlas with inventory #40 |
| Format | VFX Graph (URP) |
| Naming | `vfx_hero_aura`, `vfx_lingqi_mote_256.png` |
| Polycount | — |
| Texture Res | 256 |

**Visual Description:**
On cast: a ring of cyan-gold motes swirls around the body for ~0.3 s. At full cultivation: motes rise slowly around the feet. Few, large, white-cored particles, never dense.

**Art Bible Anchors:**
- §1: power shown as qi around the body.
- §4: Thanh Linh `#8FF0FF` and Kim Dương `#E8B85A`.
- §9: large cored shapes, no confetti.

**Generation Prompt:**
```
single soft glowing spirit-energy particle sprite, white core fading to pale cyan edge, subtle wispy tail, centered, pure black background for additive blending, 256x256
negative: hard edge, star shape, text
```

**Status:** Needed

---

## ASSET-009 — Âm thanh Tán tu

| Field | Value |
|-------|-------|
| Category | Audio (description only) |
| Dimensions | — |
| Format | WAV 48 kHz |
| Naming | `sfx_hero_[name]_[nn].wav` |
| Polycount | — |
| Texture Res | — |

**Description:**
Footsteps light on grass, stone, bridge wood (3 sets). Short soft cloth and silk swishes on run and cast. Short restrained voice exertions, at most 3 variants, no shouting.

**Art Bible Anchors:** §4 and §7 name sound as a backup cue; audio-director owns the details.

**Status:** Needed
