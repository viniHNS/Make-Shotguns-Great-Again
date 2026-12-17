<div align="center">

# Make Shotguns Great Again!

Shotguns done right for SPT 4.1.6: better vanilla shotguns, new guns, attachments and ammo, Dragon's Breath sparks, and a malfunction overhaul.

![Version](https://img.shields.io/badge/version-1.23.0-orange?style=flat)
![SPT](https://img.shields.io/badge/SPT-4.1.6-blue?style=flat)
![WTT-CommonLib](https://img.shields.io/badge/WTT--CommonLib-3.0.6-purple?style=flat)
![Lots of Ammo](https://img.shields.io/badge/Lots%20of%20Ammo-2.0.1-yellow?style=flat)
![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat&logo=dotnet)
![License](https://img.shields.io/badge/license-MIT-green?style=flat)

[Features](#features) · [Install](#install) · [New Guns](#new-guns) · [New Ammo](#new-ammo) · [Configuration](#configuration) · [Build](#build-from-source)


![fire](https://media1.giphy.com/media/v1.Y2lkPTc5MGI3NjExcTZiZzdxeXJ0eTBxNWNtbHVxdzBweWkxbjhiNnJoc2ZiOTh4a3VzZyZlcD12MV9pbnRlcm5hbF9naWZfYnlfaWQmY3Q9Zw/u1aUNE2xRmk3xUaSAJ/giphy.gif)

</div>

---

## Features

**Vanilla guns**

- **Benelli M3**: semi-auto mode tuned to match the other semi-auto shotguns (MP-153, MP-155).
- **Saiga-12K**: takes most AK handguards.
- **KS-23M**: takes the Kiba Arms SPRM rail mount and the AK GP-25 recoil pad, plus the new KS-23 [barrels, 8-shell magazine, LEO stock adapter and Sprut mount](#new-attachments).
- **Kiba Arms SPRM and KOMZ Rusak**: can't be mounted together, since both sit on the same spot of the KS-23 receiver.
- **MTs-255**: takes the ETMI-019 and Kiba Arms SPRM rail mounts.
- **Mossberg 590A1**: takes the Kiba Arms SPRM rail mount and a new [threaded barrel](#new-attachments) for chokes and suppressors.
- **MP-18 (7.62x54R)**: takes a new [threaded barrel](#new-attachments) for muzzle brakes and suppressors.
- **ETMI-019 and Kiba Arms SPRM**: fit more optics and mounts.
- **AA-12**: higher rate of fire, with the shot sound matched to it; the threaded barrels take more 12ga muzzle adapters, and a suppressed AA-12 now sounds like a suppressed 12 gauge.
- **Barrikada slug**: accuracy raised to match the other 12ga slugs.

**Client**

- **Skip inspection before clearing**: clear a malfunction right away with the clear key, without inspecting the weapon first.
- **No forced boss malfunctions**: Kollontay's melee hits, the Halloween event Zryachiy and scripted map triggers can't force a misfire on your weapon. Normal malfunctions from weapon condition, ammo and overheating still happen.
- **Dragon's Breath effect**: firing 12/70 'Hellfire' spawns incendiary sparks at the muzzle.
- **KS-23 optics fix**: optics on the KS-23 rail now hit where the reticle points.
- **MP-18 suppressed sound**: a suppressed MP-18 now sounds suppressed. The game had the sound in the wrong slot of the weapon.
- **AA-12 sound**: the AA-12 fires with its own shot sound, matched to its higher rate of fire, and a suppressed AA-12 uses a suppressed 12 gauge sound instead of the SMG sound the game gave it. The sound banks load from `BepInEx/plugins/makeshotgunsgreatagain/`.
- **Buckshot from any gun**: buckshot fired from non-shotguns (like the 5.45x39 Svalka from an AK) spreads its pellets instead of hitting a single point.
- **Forced malfunction keys (debug)**: enable the option in the F12 menu and press Numpad 1–5 to force a misfire, jam, hard slide, soft slide or feed failure on your next shot. Off by default; press the same key again to cancel. Bots are never affected.
- **Three-barrel support**: guns with three barrels fire each chamber in turn, with the shot and the muzzle flash coming out of the barrel that fired (used by the Chiappa Triple Crown).

**New content**

- 24 [guns](#new-guns), 104 [attachments](#new-attachments) and 20 [ammo items](#new-ammo), available through traders and Workbench crafts where applicable.
- Names and descriptions in English, Portuguese and Russian.
- Six quests: three Skier jobs unlock the VR80 builds, and Jaeger's Hunter's Dream unlocks the new .700 Nitro loads.
- Scavs can spawn with the MP-12 and MP-700 and load FRAG-12, Hellfire and .700 Nitro rounds. Tagilla can load Hellfire.

---

## Install

Install [WTT-CommonLib](https://github.com/GrooveypenguinX/WTT-CommonLib) **3.0.6** or newer (3.0.x) and [Lots of Ammo](https://github.com/viniHNS/Lots-of-Ammo) **2.0.1** or newer (2.0.x) first. Then extract `makeshotgunsgreatagain.zip` into your SPT game folder:

```
<game folder>/
├── BepInEx/plugins/makeshotgunsgreatagain.dll
├── BepInEx/plugins/makeshotgunsgreatagain/   sound banks used by the client
└── SPT_Runtime/user/mods/makeshotgunsgreatagain/
    ├── makeshotgunsgreatagain.dll
    ├── bundles.json
    ├── bundles/            models of the new items
    ├── config/config.json
    └── db/                 items, presets, trader offers, crafts and locales
```

Both parts are required: the server adds the items and the client handles the effects and fixes.

> The new items stay in your profile. Removing the mod after buying or looting them breaks the profile.

---

## New Guns

| Gun | Caliber | Sold by |
|---|---|---|
| MP-12 12g single-shot rifle | 12/70 | Jaeger LL1 sells the **wood** (6,875 ₽) and **polymer** (7,103 ₽) builds |
| MP-700 .700 Nitro Express Double Rifle | .700 Nitro Express | Jaeger LL3 (129,564 ₽). Full build at Jaeger LL2 (195,632 ₽) |
| MP-700 Shorty .700 Nitro Express Double Rifle | .700 Nitro Express | Jaeger LL3 (145,000 ₽). Full build at Jaeger LL3 (215,746 ₽) |
| ZiD SP-81 23x75 pistol | 23x75 | Mechanic LL2 (65,321 ₽). A signal pistol rebuilt for 23x75 rounds; it can't fire flares |
| Rock Island Armory VR80 12ga semi-automatic shotgun | 12/70 | Skier LL1 barter after Foreign Stock; LL2 purchase (110,000 ₽) after Repeat Business. Factory build with a 5-round magazine |
| Taurus Raging Judge .410 revolver | .410/76, .410/65 | Jaeger LL2 (65,000 ₽) |
| Bailiff 410 revolver | .410/76, .410/65 | Jaeger LL2 (48,000 ₽) |
| Remington Model 7188 12ga select-fire shotgun | 12/70 | Peacekeeper LL3 ($785), or barter for an MP-153, 2 Gunpowder "Hawk" and 1 Weapon parts |
| TTI JW4 Dracarys GEN-12 12ga semi-automatic shotgun | 12/70 | Peacekeeper LL3 ($1,100), in JW4 Grey, Black or FDE. The **Shorty** build (4.5" barrel, 4" M-LOK handguard, JW4 Grey) is sold at Peacekeeper LL3 too ($1,050) |
| Mossberg 590M 12ga pump-action shotgun | 12/70 | Peacekeeper LL2 ($550) |
| Saiga-12 "Spike" 12ga bullpup shotgun | 12/70 | Mechanic LL2 (80,000 ₽) |
| KS-23K 23x75 bullpup shotgun | 23x75 | Prapor LL3 (78,000 ₽) |
| Panzer Arms SCR-XII 12ga shotgun | 12/70 | Peacekeeper LL3 ($1,150) |
| Monolith Arms P-12 12ga pump-action bullpup shotgun | 12/70 | Peacekeeper LL3 ($1,100) |
| MTs 20-01 20ga bolt-action shotgun | 20/70 | Jaeger LL1 (12,000 ₽; limit 5); Flea Market (21,000 ₽) |
| Chiappa Triple Crown 12ga triple-barrel shotgun | 12/70 | Jaeger LL2 (42,000 ₽; limit 2). 
| TOZ KS-23S 23x75 semi-automatic shotgun | 23x75 | Prapor LL4 (88,000 ₽; limit 2). 
| Iver Johnson Champion 12ga single-barrel shotgun | 12/70 | Jaeger LL1 (14,000 ₽; limit 2).
| ATI Omni Hybrid Maxx .410 semi-automatic shotgun | .410/65 | Jaeger LL2 (52,000 ₽; limit 2). 
| Remington Model 870 20ga pump-action shotgun | 20/70 | Skier LL1 (25,442 ₽; limit 5) |
| Mossberg 590 20ga pump-action shotgun | 20/70 | Peacekeeper LL1 ($202; limit 10) |
| MTs-255-20 20ga shotgun | 20/70 | Jaeger LL1 (15,987 ₽; limit 5) |
| Saiga-20K 20ga semi-automatic shotgun | 20/70 | Jaeger LL1 (19,179 ₽; limit 5) |
| MP-155 20ga semi-automatic shotgun | 20/70 | Jaeger LL1 (26,209 ₽; limit 5) |

The 20ga guns fire the game's own 20/70 rounds.


## Quests

| Skier quest | Requirements and objectives | Unlock |
| --- | --- | --- |
| Foreign Stock | LL1; eliminate 5 Scavs on Customs with any 12ga shotgun and hand over 2 Wilston cigarettes found in raid | Factory VR80 barter at LL1 |
| Repeat Business | LL2 and Foreign Stock completed; eliminate 10 Scavs on Customs with the VR80 | Factory VR80 cash purchase at LL2 |
| Quiet Arrangement | LL2, independent of the other two; eliminate 8 Scavs on Customs and 3 PMCs anywhere with any suppressed 12ga shotgun | VR80 Silent barter at LL2 |

---

Jaeger's three-part questline starts at level 30 after **Acquaintance**. Each part requires completion of the previous one. Use either the **MP-700** or **MP-700 Shorty**, with any compatible ammunition; progress carries over between raids.

| Quest | Objective | Purchase unlock |
|---|---|---|
| Hunter's Dream - Part 1 | Eliminate 15 Scavs on Woods from at least 40 meters away | Mammoth SP, Jaeger LL3 |
| Hunter's Dream - Part 2 | Eliminate 8 PMCs from no more than 30 meters away, on any map | Cerberus, Jaeger LL3 |
| Hunter's Dream - Part 3 | Eliminate Tagilla on Factory, day or night | Goliath AP, Jaeger LL4 |

Completing a quest unlocks its purchase offer; the trader loyalty requirement still applies. Goliath purchases require LL4 (minimum player level 33), even if Part 3 is completed earlier. Each quest also awards experience, roubles, Jaeger reputation and a small supply of the unlocked ammunition. The published FMJ purchase and craft remain available as before.

### New Attachments

| Attachment | Sold by |
|---|---|
| Mossberg 590A1 12ga 508mm threaded barrel | Mechanic LL2 (15,500 ₽) |
| KS-23M 23x75 6-shell magazine (fits the KS-23M and the KS-23S) | Mechanic LL2 (4,600 ₽) |
| KS-23M 23x75 8-shell extended magazine (fits the KS-23M and the KS-23S; 880mm barrel only) | Mechanic LL3 (6,500 ₽; limit 20) |
| KS-23 23x75 480mm barrel (KS-23M and KS-23S; not with the 6-shell or 8-shell magazine) | Mechanic LL2 (7,000 ₽; limit 5) |
| KS-23 23x75 880mm barrel (KS-23M and KS-23S) | Mechanic LL3 (12,000 ₽; limit 5) |
| KS-23 Mesa Tactical LEO stock adapter (KS-23M and KS-23S; takes AR stocks and pistol grips) | Mechanic LL1 (2,600 ₽; limit 3) |
| Delta-Tek Sprut mount for KS-23 (KS-23M and KS-23S, with the 6-shell or 8-shell magazine) | Jaeger LL2 (2,800 ₽; limit 4) |
| Benelli M3 Keymod Handguard | Mechanic LL2 (8,013 ₽) |
| MP-153 12ga competition 13-shell magazine | Mechanic LL3 (6,003 ₽) |
| SOK-12 12/76 Alliance Armament 30-round magazine | Mechanic LL3 (27,996 ₽) |
| MP-12 12ga 600mm barrel | Jaeger LL1 (2,134 ₽) |
| MP-18 7.62x54R 600mm threaded barrel | Mechanic LL2 (12,500 ₽) |
| MP-700 .700 Nitro Express Double Rifle 725mm Barrel | Jaeger LL3 (29,568 ₽) |
| MP-700 Shorty .700 Nitro Express 310mm Barrel | Jaeger LL3 (31,000 ₽) |
| VR80 12ga 5-round magazine | Skier LL2 (6,000 ₽) |
| VR80 12ga 10-round magazine | Skier LL2 (9,000 ₽) |
| VR80 stock with pistol grip | Skier LL2 (8,000 ₽) |
| VR80 12ga 508mm barrel | Skier LL2 (14,000 ₽) |
| VR80 12ga 508mm threaded barrel | Mechanic LL2 (15,500 ₽) |
| VR80 M-LOK handguard | Skier LL2 (11,000 ₽) |
| TTI Dracarys GEN-12 12ga receiver (JW4 Grey, Black, FDE) | Peacekeeper LL3 ($180 each) |
| TTI Dracarys GEN-12 handguard (JW4 Grey, Black, FDE) | Peacekeeper LL3 ($110 each) |
| Dracarys GEN-12 12ga 267mm barrel | Peacekeeper LL3 ($190) |
| Dracarys GEN-12 12ga 457mm barrel | Peacekeeper LL3 ($260) |
| Dracarys GEN-12 12ga 178mm (7") barrel | Peacekeeper LL3 ($165) |
| Dracarys GEN-12 12ga 114mm (4.5") barrel | Peacekeeper LL3 ($150) |
| TTI Dracarys GEN-12 6" M-LOK handguard (JW4 Grey, Black, FDE) | Peacekeeper LL3 ($90 each) |
| TTI Dracarys GEN-12 4" M-LOK handguard (JW4 Grey, Black, FDE) | Peacekeeper LL3 ($75 each) |
| TTI Dracarys 12ga compensator | Peacekeeper LL3 ($95) |
| AR-15 BCM GUNFIGHTER Mod 0 stock | Peacekeeper LL3 ($85) |
| AR-15 BCM GUNFIGHTER Mod 3 pistol grip | Peacekeeper LL3 ($50) |
| Dracarys GEN-12 12ga 10-round magazine | Peacekeeper LL3 ($75) |
| Dracarys GEN-12 12ga 15-round magazine | Peacekeeper LL3 ($130) |
| Mossberg 590M 12ga 10-round magazine | Peacekeeper LL2 ($60) |
| KS-23K 23x75 7-round magazine | Prapor LL3 (12,000 ₽) |
| Panzer Arms SCR-XII 12ga upper receiver (FDE) | Peacekeeper LL3 ($65) |
| SCR-XII 12ga 406mm barrel | Peacekeeper LL3 ($210) |
| SCR-XII 12ga Mk12 5-round magazine | Peacekeeper LL3 ($40) |
| SCR-XII 12ga Mk12 10-round magazine | Peacekeeper LL3 ($70) |
| Monolith Arms P-12 12ga 20-round magazine | Peacekeeper LL3 ($85; limit 10) |
| Chiappa Triple Crown 12ga 711mm triple barrel | Jaeger LL2 (18,000 ₽; limit 2) |
| Iver Johnson Champion 12ga 706mm barrel | Jaeger LL1 (6,000 ₽; limit 5) |
| Iver Johnson Champion 12ga 316mm barrel | Jaeger LL1 (4,500 ₽; limit 5) |
| Iver Johnson Champion wooden stock | Jaeger LL1 (4,000 ₽; limit 5) |
| Iver Johnson Champion cut-down grip | Jaeger LL1 (3,000 ₽; limit 5) |
| ATI Omni Hybrid .410 upper receiver | Jaeger LL2 (9,000 ₽; limit 5) |
| ATI Omni Hybrid .410 470mm barrel | Jaeger LL2 (12,000 ₽; limit 5) |
| ATI Omni Hybrid .410 birdcage muzzle device | Jaeger LL2 (2,500 ₽; limit 5) |
| ATI Omni Hybrid 13-inch KeyMod handguard (one rail section per side, no foregrip) | Jaeger LL2 (9,000 ₽; limit 5) |
| ATI Omni Hybrid .410 5-round magazine | Jaeger LL2 (4,000 ₽; limit 10) |
| ATI Omni Hybrid .410 15-round magazine | Jaeger LL2 (9,000 ₽; limit 10) |
| M870 20ga 508mm barrel with a fixed sight | Skier LL1 (6,386 ₽; limit 3) |
| M870 20ga 355mm barrel | Skier LL1 (2,757 ₽) |
| M870 20ga 508mm barrel | Skier LL1 (7,784 ₽) |
| M870 20ga 660mm vent rib barrel | Mechanic LL1 (10,661 ₽; limit 3) |
| M870 20ga sawed-off 325mm barrel | Mechanic LL1 (4,195 ₽; limit 3) |
| M870 20ga SPS polymer stock | Skier LL1 (1,114 ₽) |
| M870 20ga SpeedFeed Short handguard | Mechanic LL2 (1,052 ₽; limit 3) |
| M870 20ga 4-shell magazine cap | Skier LL1 (772 ₽) |
| M870 20ga 7-shell magazine | Mechanic LL1 (1,259 ₽; limit 10) |
| M870 20ga 10-shell magazine | Mechanic LL2 (1,833 ₽; limit 10) |
| Mossberg 590 20ga 20 inch barrel | Peacekeeper LL1 ($61) |
| Mossberg 590 20ga polymer stock | Peacekeeper LL1 ($9) |
| Mossberg 590 20ga SpeedFeed short handguard | Peacekeeper LL1 ($9) |
| Mossberg 590 20ga 8-shell magazine cap | Peacekeeper LL1 ($9) |
| MTs-255-20 20ga 755mm barrel with rib | Jaeger LL1 (4,710 ₽) |
| MTs-255-20 20ga choke | Jaeger LL1 (1,350 ₽) |
| MTs-255-20 wooden stock | Jaeger LL1 (1,385 ₽) |
| MTs-255-20 beechwood forestock | Jaeger LL1 (1,147 ₽) |
| MTs-255-20 20ga cylinder | Jaeger LL1 (1,125 ₽) |
| Saiga-20 thread protector | Jaeger LL1 (553 ₽; limit 5) |
| SilencerCo Salvo 12 Saiga-20 thread adapter | Mechanic LL3 (600 ₽; limit 3) |
| Saiga-20 dust cover | Jaeger LL1 (941 ₽; limit 3) |
| Saiga-20 polymer handguard | Jaeger LL1 (1,100 ₽; limit 3) |
| Saiga-20 rear sight | Jaeger LL1 (315 ₽; limit 3) |
| Saiga-20 20ga 5-round magazine | Jaeger LL1 (1,334 ₽; limit 10) |
| Saiga-20 20ga 8-round magazine | Jaeger LL1 (2,914 ₽; limit 10) |
| MP-155 20ga 510mm barrel | Jaeger LL1 (5,518 ₽; limit 5) |
| MP-155 20ga walnut stock | Jaeger LL1 (1,023 ₽; limit 5) |
| MP-155 20ga walnut forestock | Jaeger LL1 (1,441 ₽; limit 5) |
| MP-155 20ga 6-shell magazine | Jaeger LL1 (962 ₽; limit 5) |
| Remington Tactical Choke 20ga | Skier LL1 (2,401 ₽; limit 5) |
| SilencerCo Salvo 12 20ga choke adapter | Mechanic LL1 (900 ₽; limit 4) |
| ME Cylinder 20ga muzzle adapter | Jaeger LL1 (1,694 ₽; limit 3) |
| GK-02 20ga muzzle brake | Jaeger LL1 (3,187 ₽; limit 3) |
| Tromix Monster Claw 20ga muzzle brake | Mechanic LL2 (6,598 ₽; limit 3) |


---

## New Ammo

| Ammo | Sold by | Workbench |
|---|---|---|
| 12/70 Magnum Express Kinghunter | Peacekeeper LL2 ($2) | Level 2 |
| 12/70 Flechette Kinghunter | Peacekeeper LL3 ($3). Pack of 25 at LL2 for a Portable Powerbank | Level 2 |
| 12/70 armor-piercing Slug "SVAROG" | Peacekeeper LL3 ($5). Pack of 5 at LL2 for a Diary | Level 3 |
| 12/70 'FRAG-12' | Peacekeeper LL4 ($106) | Level 3 |
| 12/70 'Hellfire' hybrid buckshot | Jaeger LL2 (1,236 ₽) | Level 3 |
| 12/70 Winchester Super-X 00 buckshot | Jaeger LL2 (76 ₽) | Level 2 |
| 12/70 7mm Buckshot Brass Case | Jaeger LL2 (44 ₽) | Level 1 |
| .700 Nitro Express FMJ | Jaeger LL3 (1,930 ₽) | Level 3 |
| .700 Nitro Express SP "Mammoth" | Jaeger LL3 (2,800 ₽), after Hunter's Dream - Part 1 | — |
| .700 Nitro Express AP "Goliath" | Jaeger LL4 (8,000 ₽), after Hunter's Dream - Part 3 | — |
| .700 Nitro Express buckshot "Cerberus" | Jaeger LL3 (3,600 ₽), after Hunter's Dream - Part 2 | — |
| 5.45x39mm 'Svalka' Anti-Drone Buckshot | — | Level 1 |
| .410/76 lead birdshot | Jaeger LL1 (85 ₽) | — |
| .410/76 000 buckshot | Jaeger LL2 (155 ₽) | — |
| .410/76 lead slug | Jaeger LL2 (190 ₽) | — |
| .410/65 lead birdshot | Jaeger LL1 (70 ₽) | — |
| .410/65 000 buckshot | Jaeger LL2 (125 ₽) | — |
| .410/65 lead slug | Jaeger LL2 (155 ₽) | — |
| .410/65 000 Magnum buckshot (Lots of Ammo) | Jaeger LL3 (165 ₽) | — |
| .410/76 flechette (Lots of Ammo) | Jaeger LL3 (210 ₽) | — |
| .410/76 AP-410 armor-piercing slug (Lots of Ammo) | Jaeger LL4 (310 ₽) | — |
| .410/76 FRAG-410 (Lots of Ammo) | Jaeger LL4 (960 ₽) | — |

The .410/65 shells fit the ATI Omni, the Raging Judge and the Bailiff. The longer .410/76 shells fit only the two revolvers.

The four .410 rounds from Lots of Ammo fit by the same rule: the Magnum 000 buckshot (.410/65) fits all three guns; the AP-410 slug, the flechette and the FRAG-410 (.410/76) fit only the two revolvers. Jaeger sells them at LL3 and LL4.


### Workbench Crafts

| Product | Qty | Level | Time | Ingredients | Tools |
|---|---|---|---|---|---|
| 5.45x39mm 'Svalka' | 30 | 1 | 1 h | 30x 5.45x39mm SP, 5x 12/70 8.5mm Magnum buckshot, 1x Disposable syringe | Leatherman Multitool |
| 12/70 7mm Buckshot Brass Case | 60 | 1 | 2 h | 1x Horse figurine, 1x Gunpowder "Kite" | Pliers Elite |
| 12/70 Magnum Express Kinghunter | 50 | 2 | 2 h 20 min | 2x Geiger-Muller counter, 1x Gunpowder "Hawk" | Pliers |
| 12/70 Flechette Kinghunter | 40 | 2 | 3 h | 4x Pack of nails, 1x Gunpowder "Eagle", 1x Gunpowder "Kite", 40x 12/70 7mm buckshot | Round pliers, Flat screwdriver |
| 12/70 Winchester Super-X 00 buckshot | 40 | 2 | 1 h | 1x Gunpowder "Eagle", 2x D Size battery | Pliers |
| 12/70 armor-piercing Slug "SVAROG" | 35 | 3 | 3 h | 1x Gunpowder "Eagle", 3x Spark plug | Screwdriver |
| 12/70 'Hellfire' hybrid buckshot | 40 | 3 | 4 h | 1x Gunpowder "Hawk", 1x Can of thermite, 1x Classic matches, 1x Hunting matches | Leatherman Multitool |
| 12/70 'FRAG-12' | 15 | 3 | 5 h 30 min | 1x Gunpowder "Eagle", 2x 40mm VOG-25 grenade, 1x Metal spare parts | Pliers, Screwdriver |
| .700 Nitro Express FMJ | 20 | 3 | 5 h | 3x Gunpowder "Eagle", 1x Weapon parts, 1x Military cable | Pliers |

---

## Configuration

### Client (`F12` menu)

| Section | Setting | Default | Description |
|---|---|---|---|
| Malfunctions | Skip Inspection Before Clearing | `true` | Clear malfunctions without inspecting the weapon first |
| Malfunctions | Remove Boss Forced Malfunctions | `true` | Stop Kollontay, the Halloween event Zryachiy and map triggers from forcing a malfunction on your weapon |
| Dragon Breath | Trails Enabled | `true` | Burning streaks behind the sparks |
| Dragon Breath | Collision Enabled | `true` | Sparks bounce off walls |
| Dragon Breath | Lights Enabled | `true` | Sparks light up their surroundings |
| Dragon Breath | Max Particles | `400` | Sparks alive at the same time (50–800) |
| Dragon Breath | Particles Per Shot | `100` | Sparks per shot (20–300) |
| Dragon Breath | Effect Duration | `4` | Seconds before the effect is removed (1–8) |
| Dragon Breath | Spread Angle | `4` | Width of the spark cone, in degrees (1–45) |
| Dragon Breath | Noise Strength | `6` | How much the sparks swirl (0–10) |
| Dragon Breath | Noise Frequency | `5` | How fast the swirl changes (0–10) |
| Dragon Breath | Air Resistance | `0.3` | How fast the sparks slow down (0–1) |
| Dragon Breath | Start Offset | `0.2` | Distance from the muzzle where the effect starts, in meters (0–1) |
| KS-23 Mount Calibration | Enable Mount Alignment Fix | `true` | Correct shots from optics on the KS-23 rail |
| KS-23 Mount Calibration | Shot Pitch Correction | `0.311` | Vertical correction, in degrees |
| KS-23 Mount Calibration | Shot Yaw Correction | `0.31` | Horizontal correction, in degrees |
| KS-23 Mount Calibration | Debug Logging | `false` | Log each correction to the BepInEx console |
| Debug | Enable Forced Malfunction Keys | `false` | Turn on the hotkeys below |
| Debug | Force Misfire | `Keypad1` | Your next shot misfires |
| Debug | Force Jam | `Keypad2` | Your next shot jams |
| Debug | Force Hard Slide | `Keypad3` | Your next shot gets a hard slide |
| Debug | Force Soft Slide | `Keypad4` | Your next shot gets a soft slide |
| Debug | Force Feed Failure | `Keypad5` | Your next shot fails to feed |

Turning off trails, collision or lights, or lowering the particle counts, makes the Dragon's Breath effect lighter on performance.

A forced malfunction follows the game's rules: feed and slide malfunctions need a round in the magazine, and the key does nothing on guns without malfunctions. Bots are never affected.

### Server (`config/config.json`)

The file is in `SPT_Runtime/user/mods/makeshotgunsgreatagain/config/`. Restart the server after editing it.

| Field | Default | Description |
|---|---|---|
| `enableBotsUseFrag12` | `true` | Bots can load FRAG-12 rounds |
| `enableBotsUseDragonBreath` | `true` | Bots can load Hellfire (Dragon's Breath) rounds |
| `enableDebugLogs` | `false` | Log the mod's changes to the server console. Off, the mod writes nothing to the server log except errors |
| `aa12MuzzleDevices` | `true` | AA-12 342mm and 417mm threaded barrels also take the ME Cylinder muzzle adapter, the Remington Tactical Choke and the SilencerCo Salvo 12 choke adapter |
| `ammoStackSizes` → `12ga` | `20` | Stack size of the mod's 12/70 rounds |
| `ammoStackSizes` → `.410` | `20` | Stack size of the mod's .410/76 and .410/65 rounds |
| `ammoStackSizes` → `.700 Nitro` | `10` | Stack size of the .700 Nitro Express rounds |
| `ammoStackSizes` → `5.45x39` | `60` | Stack size of the 5.45x39mm "Svalka" buckshot |

SVM (Server Value Modifier) and other mods that change ammo stacks find each round by its internal name, which never matches the rounds added by this mod or by any other WTT-based mod. Set the mod's rounds here; SVM keeps handling the game's own ammo.

---

## Build from Source

**Requirements:** .NET 10 SDK and an SPT 4.1.6 install (the client project references the game's DLLs).

```sh
dotnet build makeshotgunsgreatagain.sln -c Release
```

The server project builds the client first and, in Release, creates `makeshotgunsgreatagain.zip` in the solution folder with both DLLs, `config/`, `db/`, `bundles/` and `bundles.json`.

> The client `.csproj` points at `D:\Jogos\SPT4.1` for its references (override with `-p:SptGameDir=...`), and both projects copy their build output into that install for testing. Change `SptModsDir` to your own SPT folder too. Close the SPT server before building, or the copy fails because the server DLL is in use.

### Project Structure

```
Make-Shotguns-Great-Again/
├── makeshotgunsgreatagain.sln
├── Server/                             .NET 10 server mod
│   ├── makeshotgunsgreatagain.cs       metadata, WTT loading and changes to vanilla items
│   ├── HuntersDreamQuestLoader.cs      Hunter's Dream quests
│   ├── Vr80QuestLoader.cs              Skier VR80 quests
│   ├── ModConfig.cs                    config.json model
│   ├── config/config.json
│   ├── bundles.json                    bundle list for the new items
│   ├── bundles/                        models of the new items
│   └── db/
│       ├── CustomItems/                new guns, attachments and ammo
│       ├── CustomAssortSchemes/        Peacekeeper ammo pack barters
│       ├── CustomHideoutRecipes/       Workbench crafts
│       ├── CustomLocales/              names of the weapon builds and the .410 caliber (EN, PO, RU)
│       ├── Quests/                     Skier VR80 quests and Hunter's Dream
│       └── weaponPresets/
│           ├── Assorts/                full builds sold by Jaeger, Mechanic and Skier
│           ├── BotLoadouts/            new guns and ammo for bots
│           └── GlobalPresets/          default weapon builds
└── Client/                             BepInEx plugin (netstandard2.1)
    ├── makeshotgunsgreatagain.cs       F12 settings
    ├── Assets/                         sound banks, copied to BepInEx/plugins/makeshotgunsgreatagain/
    └── Patches/
        ├── AA12SoundPatch.cs                              AA-12 shot sounds
        ├── BuckshotDispersionPatch.cs                     pellet spread from non-shotguns
        ├── CanResolveMalfunctionsWithoutInspectionPatch.cs
        ├── DragonBreathMuzzlePatch.cs                     Dragon's Breath sparks
        ├── DragonBreathPatch.cs
        ├── ForceMalfunctionPatch.cs                       forced malfunction hotkeys
        ├── Gen12FaSoundPatch.cs                           600 rpm sound for full-auto weapons on the GEN-12 container
        ├── KS23MountAlignmentPatch.cs                     KS-23 optics fix
        ├── MP18SilencedSoundPatch.cs                      MP-18 suppressed sound
        ├── MultiBarrelFireportsPatch.cs                   three-barrel guns
        └── RemoveBossMalfunctionsPatch.cs                 forced boss and event malfunctions
```

---

## Credits

- Rock Island Armory VR80 shotgun and parts: adapted from [White-Horse's model](https://skfb.ly/6WP7G), licensed under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). The model was split into modular parts and adapted to the game's materials and weapon rig. These assets retain their CC BY 4.0 attribution; the mod's MIT license covers the code.
- 12/70 Winchester Super-X 00 buckshot model: [Guy in a Poncho](https://sketchfab.com/ponchoguy)
- 12/70 AP Slug SVAROG, Flechette Kinghunter and Magnum Express Kinghunter models: [Deadcomrade](https://sketchfab.com/deadcomrade)
- Dragon's Breath particle effect: based on **jankytheclown**'s work in [HollywoodFX](https://github.com/SleepingPills/HollywoodFX)
- Benelli M3 Keymod Handguard model: [zzzs570](https://sketchfab.com/zzzs570)
- SOK-12 Alliance Armament 30-round magazine model: [HyHylie](https://modworkshop.net/user/hyhylie)
- Remington 7188 model,  KS-23K, Monolith Arms P-12, Dracarys GEN-12 : Akinaro (CGTrader)
- Saiga Spike: Warface.
- Bailiff 410: Rainbow Six Siege.
- Taurus Raging Judge model: Hired Ops.
- Mossberg 590M model: thred (CGTrader).
- [Gcr357](https://sp-mod.com/user/105157/gcr357) for help with some models.

---

## Resources

| Resource | URL |
|---|---|
| WTT-CommonLib | https://github.com/GrooveypenguinX/WTT-CommonLib |
| Lots of Ammo | https://github.com/viniHNS/Lots-of-Ammo |
| SPT Server C# | https://github.com/SP-Tushonka/server-csharp |
| Server Mod Examples | https://github.com/SP-Tushonka/server-mod-examples |
| SPT Wiki — Modding Resources | https://wiki.sp-tushonka.com/en/modding/Modding_Resources |
| SPT Scaffold | https://github.com/viniHNS/spt-scaffold |
