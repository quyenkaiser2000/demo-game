// PROTOTYPE - NOT FOR PRODUCTION
// Question: Thế giới tu tiên 2.5D với VFX huyền ảo có khiến bạn muốn tiếp tục tu luyện không, và cơ duyên ngẫu nhiên có khiến hành trình của mỗi người khác nhau không?
// Date: 2026-11-26
// Every tuning value lives here, each with value, min, max and step. The game reads them live
// through tune.<name> (index.html); the tweak panel, an add-on, writes them back here.
window.CONFIG = {
  seed: 1, // the fate seed a check uses (?seed= overrides; a player gets a fresh one per character)
  volume: { value: 0.5, min: 0, max: 1, step: 0.05 },

  // ---- Camera ----
  cam_pitch: { value: 40, min: 30, max: 75, step: 1 },     // degrees above the horizon
  cam_dist: { value: 15, min: 10, max: 40, step: 1 },      // units from the hero (wheel zooms)
  cam_dist_min: { value: 11, min: 8, max: 30, step: 1 },
  cam_dist_max: { value: 36, min: 20, max: 60, step: 1 },

  // ---- Hero ----
  move_speed: { value: 7.5, min: 3, max: 15, step: 0.5 },      // units / s
  hp_base: { value: 100, min: 40, max: 300, step: 5 },          // max HP at Luyện Khí 1
  hp_per_layer: { value: 12, min: 0, max: 40, step: 1 },        // + max HP per tầng
  atk_base: { value: 10, min: 2, max: 40, step: 1 },            // attack at Luyện Khí 1
  atk_per_layer: { value: 3, min: 0, max: 10, step: 0.5 },      // + attack per tầng
  tc_atk_mult: { value: 1.5, min: 1, max: 3, step: 0.05 },      // Trúc Cơ attack multiplier
  tc_hp_mult: { value: 1.6, min: 1, max: 3, step: 0.05 },       // Trúc Cơ HP multiplier
  regen_rate: { value: 0.02, min: 0, max: 0.1, step: 0.005 },   // share of max HP / s out of combat
  regen_delay: { value: 4, min: 1, max: 10, step: 0.5 },        // s without combat before regen
  shrine_heal: { value: 0.15, min: 0, max: 1, step: 0.05 },     // share of max HP / s on a trận nhãn
  potion_heal: { value: 0.45, min: 0.1, max: 1, step: 0.05 },   // share of max HP per đan dược
  potion_start: { value: 3, min: 0, max: 10, step: 1 },
  potion_drop: { value: 0.1, min: 0, max: 1, step: 0.01 },      // chance a kill drops one
  potion_cd: { value: 1.0, min: 0, max: 5, step: 0.1 },         // s

  // ---- Cultivation (tu vi) ----
  req_base: { value: 18, min: 5, max: 100, step: 1 },           // tu vi for Luyện Khí 1 -> 2
  req_growth: { value: 1.33, min: 1, max: 2, step: 0.01 },      // each next tầng costs this much more
  tc_req: { value: 260, min: 50, max: 1000, step: 10 },         // tu vi at tầng 9 to break through
  tc_stage_req: { value: 450, min: 100, max: 2000, step: 10 },  // tu vi per Trúc Cơ stage after
  unlock_thunder: { value: 3, min: 1, max: 9, step: 1 },        // tầng that opens Chưởng Tâm Lôi
  unlock_lotus: { value: 6, min: 1, max: 9, step: 1 },          // tầng that opens Hỏa Liên
  trib_hit: { value: 0.08, min: 0, max: 0.3, step: 0.01 },      // share of max HP per lôi kiếp bolt

  // ---- Skills ----
  basic_cd: { value: 0.38, min: 0.1, max: 1.5, step: 0.02 },    // s between sword slashes
  basic_range: { value: 3.2, min: 1.5, max: 6, step: 0.1 },
  basic_arc: { value: 140, min: 40, max: 360, step: 5 },        // degrees
  basic_mult: { value: 1.0, min: 0.2, max: 3, step: 0.05 },
  autoface_range: { value: 7, min: 0, max: 15, step: 0.5 },     // attacks turn to the nearest enemy inside this
  sword_cd: { value: 3, min: 0.5, max: 10, step: 0.1 },         // Thanh Phong Kiếm
  sword_mult: { value: 2.2, min: 0.5, max: 6, step: 0.1 },
  sword_speed: { value: 26, min: 8, max: 60, step: 1 },
  sword_range: { value: 18, min: 6, max: 40, step: 1 },
  thunder_cd: { value: 6, min: 1, max: 20, step: 0.5 },         // Chưởng Tâm Lôi
  thunder_mult: { value: 1.7, min: 0.5, max: 6, step: 0.1 },
  thunder_chain: { value: 3, min: 0, max: 10, step: 1 },        // extra targets
  thunder_range: { value: 11, min: 4, max: 20, step: 0.5 },
  thunder_stun: { value: 0.6, min: 0, max: 3, step: 0.1 },      // s
  lotus_cd: { value: 9, min: 2, max: 30, step: 0.5 },           // Hỏa Liên
  lotus_mult: { value: 3, min: 0.5, max: 8, step: 0.1 },
  lotus_radius: { value: 4.2, min: 1.5, max: 8, step: 0.1 },
  lotus_burn: { value: 0.4, min: 0, max: 2, step: 0.05 },       // attack share / s for 3 s
  lotus_delay: { value: 0.55, min: 0, max: 2, step: 0.05 },     // s from cast to bloom
  ward_cd: { value: 18, min: 4, max: 60, step: 1 },             // Kim Quang Hộ Thể Trận
  ward_time: { value: 5, min: 1, max: 15, step: 0.5 },
  ward_shield: { value: 0.4, min: 0, max: 1, step: 0.05 },      // share of max HP absorbed
  ward_radius: { value: 5, min: 2, max: 10, step: 0.5 },
  ward_mult: { value: 0.8, min: 0, max: 4, step: 0.1 },         // attack share per pulse (1 / s)

  // ---- Yêu thú ----
  aggro_range: { value: 9, min: 3, max: 20, step: 0.5 },
  leash: { value: 26, min: 10, max: 60, step: 1 },
  camp_respawn: { value: 30, min: 5, max: 120, step: 5 },       // s after a camp is cleared
  fox_hp: { value: 30, min: 5, max: 200, step: 1 },
  fox_dmg: { value: 6, min: 1, max: 50, step: 1 },
  fox_speed: { value: 5.2, min: 1, max: 12, step: 0.1 },
  fox_xp: { value: 8, min: 0, max: 100, step: 1 },
  fox_windup: { value: 0.38, min: 0.1, max: 1.5, step: 0.02 },
  fox_cd: { value: 1.4, min: 0.3, max: 5, step: 0.1 },
  golem_hp: { value: 140, min: 20, max: 800, step: 5 },
  golem_dmg: { value: 16, min: 1, max: 80, step: 1 },
  golem_speed: { value: 2.4, min: 0.5, max: 8, step: 0.1 },
  golem_xp: { value: 32, min: 0, max: 200, step: 1 },
  golem_windup: { value: 1.0, min: 0.3, max: 3, step: 0.05 },
  golem_radius: { value: 3.2, min: 1, max: 7, step: 0.1 },
  golem_cd: { value: 2.6, min: 0.5, max: 8, step: 0.1 },
  wasp_hp: { value: 22, min: 5, max: 200, step: 1 },
  wasp_dmg: { value: 5, min: 1, max: 50, step: 1 },
  wasp_speed: { value: 4, min: 1, max: 10, step: 0.1 },
  wasp_xp: { value: 11, min: 0, max: 100, step: 1 },
  wasp_range: { value: 7, min: 3, max: 14, step: 0.5 },
  wasp_cd: { value: 2.0, min: 0.5, max: 6, step: 0.1 },
  wasp_shot_speed: { value: 9, min: 3, max: 25, step: 0.5 },
  zone2_hp: { value: 2.2, min: 1, max: 5, step: 0.1 },          // Phù Thạch Sơn multipliers
  zone2_dmg: { value: 1.7, min: 1, max: 5, step: 0.1 },
  zone2_xp: { value: 1.8, min: 1, max: 5, step: 0.1 },
  boss_hp: { value: 3200, min: 300, max: 15000, step: 100 },    // Huyết Lang Yêu Vương
  boss_dmg: { value: 24, min: 5, max: 100, step: 1 },
  boss_speed: { value: 4.2, min: 1, max: 10, step: 0.1 },
  boss_xp: { value: 400, min: 0, max: 2000, step: 10 },

  // ---- Quests ----
  q1_count: { value: 6, min: 1, max: 20, step: 1 },             // yêu hồ to slay
  q2_count: { value: 5, min: 1, max: 7, step: 1 },              // Linh Đào Hoa to pick
  q4_count: { value: 4, min: 1, max: 10, step: 1 },             // thạch quái to slay
  q1_xp: { value: 50, min: 0, max: 500, step: 5 },
  q2_xp: { value: 70, min: 0, max: 500, step: 5 },
  q3_xp: { value: 40, min: 0, max: 500, step: 5 },
  q4_xp: { value: 150, min: 0, max: 800, step: 5 },

  // ---- Cơ duyên ----
  coduyen_count: { value: 3, min: 1, max: 6, step: 1 },         // hidden per character
  coduyen_xp: { value: 40, min: 0, max: 300, step: 5 },
  cd_elder_swords: { value: 3, min: 1, max: 7, step: 1 },       // Vạn Kiếm: swords per Thanh Phong
  cd_herb_hp: { value: 0.35, min: 0, max: 1, step: 0.05 },      // Linh Chi: + max HP share
  cd_sword_mult: { value: 1.6, min: 1, max: 3, step: 0.05 },    // Cổ Kiếm: slash damage multiplier
  cd_thunder_chain: { value: 3, min: 0, max: 8, step: 1 },      // Lôi Tôn: extra chain targets
  cd_fox_mult: { value: 0.7, min: 0, max: 3, step: 0.05 },      // Hồ Tiên: fox-fire attack share
  cd_fox_rate: { value: 1.2, min: 0.3, max: 5, step: 0.1 },     // s between fox-fires
  cd_star_xp: { value: 1.3, min: 1, max: 3, step: 0.05 },       // Lưu Tinh: tu vi multiplier
  cd_star_cdr: { value: 0.8, min: 0.3, max: 1, step: 0.05 },    // Lưu Tinh: cooldown multiplier
};
