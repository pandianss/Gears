# GEAR WARS — KEY ART & MOOD BRIEF

*For external concept artists. Read alongside `gear_wars_style_board.svg` and `gear_wars_archetype_silhouettes.svg`.*

---

## 1. Tone Statement

Gear Wars is a **1v1 physics-combat game about heavy industrial machines.** The feeling is a **foundry floor, not a toy shelf**: white-hot metal, hydraulic weight, sparks off ground steel, the smell of a furnace. Every gear should look like it has real mass, real momentum, and real consequences when it hits.

The North Star is **readability on a phone.** On any paused frame, a player must read **archetype, damage, heat, and threat** from **silhouette, color, and shape** — before any surface detail registers. Detail serves the read; it never fights it. When in doubt, make the machine heavier, the silhouette cleaner, and the palette quieter.

Mood words: **heavy · credible · hot · deliberate · industrial.**
Anti-mood: cute, glossy, plasticky, spinning-top, festival-of-colors.

---

## 2. Palette (exact hex — do not invent new hues)

### Core
| Name | Hex | Role |
|---|---|---|
| Molten Orange | `#E56A2B` | Hero accent, emissive heat, brand |
| Steel Slate | `#34505F` | Primary machine body |
| Graphite | `#5E6870` | Secondary body, mechanism |
| Furnace Black | `#17191C` | Deepest shadow, void, outline |
| Surface base | `#1B1E21` | Backgrounds, environment ground |
| Panel Mist | `#EEF2F4` | Bright UI / label text, hottest highlight |
| Iron Line | `#CCD2D6` | Edge lines, secondary text |

### Signal — **state only, never decoration**
| Name | Hex | Means |
|---|---|---|
| Threat Red | `#D64541` | Danger / incoming |
| Exposure Amber | `#F2B134` | Warning / exposed core |
| Kinetic Blue | `#3B82C4` | Stored energy / speed |
| Stable Teal | `#2FBFA6` | Safe / stable |

> Signal colors are a **reserved language.** They appear only to communicate gameplay state, always paired with shape and motion. Do **not** use them to color panels, trim, or logos.

### Materials
| Name | Hex | Finish |
|---|---|---|
| Steel | `#828B93` | Brushed mid-gloss |
| Titanium | `#6E7A8C` | Cool low-grip sheen |
| Brass | `#B88A3E` | Warm high-specular |
| Carbon | `#26292E` | Matte weave |
| Tungsten | `#44484F` | Dense dark, near-matte |
| Ceramic | `#DDD8CC` | Bright, chip-prone |

### Thermal ramp (signature emissive)
Cold `#17191C` → stressed `#7A1E14` → red `#D64541` → orange `#E56A2B` → amber `#F2B134` → critical white `#FFF6E6`. This is the material that makes Gear Wars *Gear Wars*: heat glows **through** the metal at stress points, not painted on top of it.

---

## 3. Material Finish Notes

- **Steel** — the default body metal. Brushed, mid-gloss, visible grain direction. Reads reliable and mid-weight.
- **Titanium** — cooler and bluer than steel, low specular, low grip. Reads light and premium.
- **Brass** — warm, high-specular, catches the furnace light hard. Reads valuable, ornamental, heavier-looking than it is.
- **Carbon** — matte woven charcoal, almost no highlight. Reads light and modern; disappears into shadow, so use edge light to keep silhouette.
- **Tungsten** — dense, dark, near-matte. Reads *heavy* — the go-to for mass-forward gears.
- **Ceramic** — bright, near-white, chip-prone. Shows damage vividly (chips reveal dark substrate). Reads brittle-but-hard.

Rule: a player should be able to name the material from a thumbnail by **value and specular alone.** Heat always wins over material — a white-hot edge overrides whatever metal is underneath.

---

## 4. Cosmetic Themes

Five skins reskin the same machines. Each is a **palette + emissive + fracture** shift, never a silhouette change — the archetype must still read identically. Signal colors stay reserved in every theme.

| Theme | Palette shift | Sparks / fracture look | Mood |
|---|---|---|---|
| **Molten** *(default)* | Steel Slate body, Molten Orange emissive, Furnace Black shadow. The baseline foundry look. | Orange sparks, glowing orange cracks that pulse at stress points; white-hot at critical. | Working foundry — dangerous, hot, honest. |
| **Cryo** | Titanium/steel body pushed cooler; emissive swapped to a pale ice-white core (`#EEF2F4` hot point) with restrained Kinetic-adjacent cool glow. | Fine frost sparks, crazed pale-blue fracture lines like cracking ice; vapor instead of smoke. | Sub-zero precision, brittle menace. |
| **Neon** | Carbon/Tungsten dark body, high-contrast; emissive is a hot magenta-orange edge glow kept within the warm end of the ramp. | Tight electric sparks, bright hairline cracks, subtle bloom on edges only. | Underground night-arena, sharp and synthetic — but still metal, not plastic. |
| **Oxide** | Weathered steel + brass with heavy rust/patina overlays; emissive Molten Orange reads as heat *through* corroded plate. | Dirty orange sparks, flaking rust at fracture, cracks bleed dark oxide. | Salvaged, battle-worn, decades of use. |
| **Obsidian** *(premium)* | Near-black Tungsten/Carbon body with polished ceramic-black facets; thin Molten Orange rim-light only, tightly controlled. | Sparse, expensive-looking sparks; fractures glow a deep controlled orange-red, minimal and precise. | Elite, restrained, ominous — luxury weight. |

Cross-theme rule: **damage still reads.** Amber exposed-core and red threat cues must remain visible on top of every theme.

---

## 5. Composition & Lighting

- **Hero framing:** low 3/4 angle looking slightly up at the gear so it looms and mass reads. 2.5D-friendly — key art should hint at the game's readable, near-orthographic playfield without going flat.
- **Key light:** single warm furnace source, low and to one side, raking across brushed metal to reveal grain and dent. Strong falloff into Furnace Black.
- **Rim / edge light:** cool, dim, opposite the key — just enough to separate silhouette from the dark ground. Silhouette separation is non-negotiable.
- **Emissive:** the thermal glow is a *light source* — let it spill orange onto nearby metal and the ground, and cast the only saturated color in an otherwise low-chroma frame.
- **Environment:** sparse foundry — grating, scorched plate, hanging chains, ember haze. Keep it dark and out of focus; the machine owns the contrast.
- **Sparks:** motion-blurred streaks that arc *off contact points*, reinforcing where the hit happened. They support the read of impact — they are not confetti.
- **Value plan:** dark overall, one or two bright hot accents, everything else low-chroma steel and graphite. If the thumbnail at 5% size still reads as "hot heavy machine in the dark," it works.

---

## 6. Do / Don't

### DO
- Build **heavy, credible machines** with visible mass, bearings, welds, and load-bearing structure.
- Keep **silhouettes clean and archetype-true** — Flywheel round, Shredder spiky, Wobbler lopsided, Anchor wide-and-low, Skirmisher small-and-open.
- Let **heat glow through metal** using the thermal ramp at real stress points.
- Use **sparks and edge light to support the read** of impact, speed, and damage.
- Keep frames **dark and low-chroma** so the one hot accent carries.
- Show **material through value and specular**, and damage through chips and exposed substrate.

### DON'T
- **No toy spinners / beyblade look** — nothing glossy, plasticky, cute, or festival-colored.
- **No clutter that hides state** — decals, greebles, and effects must never obscure silhouette, heat, or exposed core.
- **Never use signal colors (Red / Amber / Blue / Teal) for decoration** — they are reserved for gameplay state only.
- **No rainbow or high-chroma backgrounds** — the environment stays dark and desaturated.
- **Don't paint heat on top** of the surface — it emits from within the metal.
- **Don't break the archetype silhouette** for the sake of a theme; skins reskin, they never re-shape.

---

*Deliver key art that could be paused mid-fight and still answer: which gear, how hurt, how hot, how dangerous — from silhouette, color, and shape alone.*
