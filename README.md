# Sail Damage

**Sails that tear, flap, and need mending.** A [BepInEx](https://github.com/BepInEx/BepInEx) mod for **Sailwind**.

In vanilla Sailwind you can carry every stitch of canvas through any storm. With Sail Damage, too much sail in too much wind will cost you: the cloth rips, the holes grow, the boat slows down, and in the end the sail tears away and flaps from its yard like a flag. Reef in time, or bring sailcloth and a needle.

<img width="1567" height="1397" alt="image" src="https://github.com/user-attachments/assets/585a5445-8710-4c99-a2f6-f5ac87b34b32" />

---

## Contents

- [Features at a glance](#features-at-a-glance)
- [How sails get damaged](#how-sails-get-damaged)
- [What damage does](#what-damage-does)
- [What it looks like](#what-it-looks-like)
- [The storm bell](#the-storm-bell)
- [Repairs](#repairs)
- [With Virtual Crew](#with-virtual-crew)
- [Studding Sails compatibility](#studding-sails-compatibility)
- [Installation](#installation)
- [Configuration](#configuration)
- [Compatibility and saves](#compatibility-and-saves)

---

## Features at a glance

| | |
|---|---|
| 🌬️ **Overload** | A set sail in storm-force wind slowly tears. |
| 💥 **Swing hits** | A boom slamming into its sheet limit (an uncontrolled gybe, a slack sheet) rips the cloth in one blow. |
| 📉 **Lost thrust** | A torn sail pushes less, in proportion to its damage. |
| 🕳️ **Real holes** | Tears and ragged notches are cut into the canvas itself, and they grow with the damage. |
| 🏳️ **Tear-off** | At 100% the lower part of the sail is gone and the rag flaps loose from the yard. |
| 🔔 **Storm bell** | A ship's bell warns you while the wind is strong enough to tear your sails. |
| 🧵 **Mending at sea** | Buy a bolt of sailcloth and sew patches over the holes yourself. |
| ⚓ **Shipyard repair** | Pay the shipyard to make your sails as good as new. |
| 🪢 **Studding Sails** | Full support: studding sails tear, lose thrust and get mended on their own, side by side. |

---

## How sails get damaged

Every sail has its own damage, from **0%** (whole) to **100%** (torn away). Furled sails never take damage.

### 🌬️ Overload

The mod reads the actual wind pressure on each sail, the same number the game uses to push your boat. It already includes wind speed, the angle of the sail to the wind, the sail's height above the water (upper sails catch more wind), and the shadow of other sails.

- In normal sailing weather the pressure stays below the limit and nothing happens.
- In a storm a fully set sail goes over the limit and starts tearing, slowly at first and faster the harder it blows.
- Reefing a sail lowers its pressure. Taking in canvas in time is the whole point.

### 💥 Swing hits

Fore-and-aft sails (gaff, lateen, jibs and the like) swing on their hinge. When a sail flies across and stops dead at the end of its sheet, the cloth takes a blow:

- a hauled sheet and a controlled tack are safe;
- an uncontrolled gybe or a fully slack sheet in fresh wind can rip a big piece out of the sail at once;
- the harder the slam, the worse the damage (it grows with the square of the swing speed).

Every hit shows a short message on screen with the damage it did.

### 🧱 Battened sails

Junk and fin sails are stiffened with battens. They still wear and lose thrust, but they never drop below **25% health** and never tear away.

---

## What damage does

- **Thrust** drops with damage: a sail at 40% damage gives 60% of its force. A sail torn away gives nothing.
- **Holes** show in the canvas (see below).
- At **100%** the sail tears away.

---

## What it looks like


Holes are cut into the sail's own canvas, not painted on top, so you can see through them:

- **Tears** run along the seams of the cloth, wander a little, sometimes fork, and widen into gaps as the damage grows.
- **Notches** are bitten out of the edges, where a real sail gives way first.
- The pattern belongs to that sail. It is the same after loading a save, and it grows from the holes you already have instead of jumping around.
- The sail's colour is kept, so painted sails tear just as nicely.

### 🏳️ Torn away

<img width="1514" height="1181" alt="image" src="https://github.com/user-attachments/assets/bbe4200a-5a3c-4ed2-939f-6e9ebfffb0c8" />


At 100% the lower half of the sail is gone. What is left hangs from the yard with a ragged edge and flaps in the wind. Sheets and lines that were tied to the lost corners disappear with it. A lateen sail tears loose at its tack instead and hangs whole from its yard.

### 🩹 Patches

<img width="1143" height="1064" alt="image" src="https://github.com/user-attachments/assets/291c16aa-6930-4da6-a68c-692f522c3504" />


Mended holes are covered with patches of plain, undyed grey sailcloth: octagons with a dark hem and a line of stitches. Holes are closed **one by one, each with its own patch**, smallest first, so you can watch your work. Patches stay on the sail as its history until a shipyard replaces the cloth.

If the sail tears again, the newest patches give way first and their holes open up again.

---

## The storm bell

Instead of text on the screen, a **ship's bell** rings every 30 to 60 seconds while the wind is strong enough to tear a fully set sail of the boat you are on. It rings at once when the storm starts and falls silent when it is over.

The bell warns about *any* sail that would be overloaded if it were fully set, furled ones included. If you hear it, check your canvas.

---

## Repairs

### ⚓ At the shipyard


A **Patch Sails** button appears under *Repair Ship*. It shows the average damage of your sails and adds a line to the order. Each sail costs up to **70% of a new sail** of its kind, in proportion to its damage. Paid sails come back as new: no holes and no patches.

### 🧵 At sea: sailcloth

<img width="1750" height="1203" alt="image" src="https://github.com/user-attachments/assets/b391bfb5-f9bf-4a45-9319-15e27e63eea9" />

A new item, **sailcloth**: a bundle of folded grey canvas tied with rope.

- **Where:** at shops that sell oakum, across all three regions. Each keeps two bolts on display.
- **How to use:** put the bolt down on deck, look at it and **hold the right mouse button**. A needle starts sewing and a progress bar fills. The most damaged sail of your boat is mended first.
- **How much:** one bolt mends **100 m²** of holes (sail area × damage), at **2 m² per second**. The bolt shows how much cloth is left, and it is used up in the end.

### With Virtual Crew
With the Virtual Crew mod, your crew can mend sails for you. Its Maintenance window gets a Sails section: the area of holes on your boat, the sailcloth you carry, and a Mend Sails button.

The free deckhand with the best dexterity takes a bolt of sailcloth from the boat and walks about the deck sewing, worst sail first.
His speed follows his dexterity: 3 sews as fast as you, 1 three times slower, 5 almost twice as fast.
He stops when the sails are mended, the sailcloth runs out, he is too tired, or you press Stop Mending.

---

## Studding Sails compatibility


Sail Damage fully supports the **Studding Sails** mod. Studding sails are treated as sails of their own, and **each side (port and starboard) is separate**:

- they tear from overload **only while they are set**, faster the more they are set; a side that is taken in never tears;
- they work on their own: studding sails set from their winch tear even when their parent sail is furled;
- their thrust drops with their own damage;
- they show **their own holes and patches**, not the parent sail's;
- sailcloth mends the parent sail first, then its studding sails;
- the shipyard repair includes them in the price and mends them together with their sail;
- their damage is saved with the game.

No settings needed. If Studding Sails is not installed, the mod simply works without it.

---

## Installation

1. Install **BepInEx 5** for Sailwind.
2. Download the release archive and unpack it into the Sailwind folder, so that you get:
   ```
   Sailwind/BepInEx/plugins/SailDamage/SailDamage.dll
   Sailwind/BepInEx/plugins/SailDamage/ship-bell.wav
   ```
3. Start the game. The settings file appears at `BepInEx/config/kap.saildamage.cfg` after the first launch.

Keep `ship-bell.wav` next to the DLL: without it the storm bell is silent.
---

## Configuration

All settings are in `BepInEx/config/kap.saildamage.cfg`.

| Section | Setting | Default | What it does |
|---|---|---|---|
| Damage | `OverloadStart` | 25 | Sail pressure above which overload damage starts. Normal wind gives about 14-22, a storm 25-53. |
| Damage | `OverloadSmoothing` | 15 | Seconds over which pressure is averaged for damage and the bell, so gusts pass (0 = raw pressure). |
| Damage | `OverloadInstant` | 1.4 | Multiple of `OverloadStart` (1.4 × 25 = 35) above which full-sail pressure counts at once, without averaging. Gusts reach at most 1.33× the wind, so keep it above that (0 = always averaged). |
| Damage | `OverloadFull` | 45 | Pressure at which overload damage reaches `OverloadRate`. |
| Damage | `OverloadRate` | 0.01 | Damage per second at `OverloadFull` (0.01 = 1% per second). |
| Damage | `OverloadRateCap` | 0.03 | The fastest overload can tear, however strong the wind (0 = no limit). Vanilla storms stay below it; with storm mods such as Realistic Storms lower it, or raise `OverloadStart`. |
| Damage | `SleepDamage` | false | Let overload tear set sails while you sleep on board. |
| Damage | `SwingSafe` | 120 | Swing speed (degrees per second) below which a sail stopping at its sheet takes no damage. |
| Damage | `SwingFull` | 400 | Swing speed at which one hit does `SwingMaxDamage`. |
| Damage | `SwingMaxDamage` | 0.25 | Damage of one hit at `SwingFull`. |
| Damage | `StaysailSwingDamage` | 1 | Swing hit damage multiplier for staysails and jibs only, 0–3 (0 = no swing hits for them). |
| Damage | `ForeAftSwingDamage` | 1 | The same multiplier for the other fore-and-aft sails (gaff, lateen, junk…), 0–3. |
| Damage | `JunkMinHealth` | 0.25 | Junk and fin sails never drop below this health. |
| Damage | `ThrustLoss` | 1 | How much thrust is lost per unit of damage (1 = a torn sail gives nothing). |
| Visual | `ShowHoles` | true | Draw holes in damaged sails. |
| Visual | `TearOff` | true | At 100% the lower part of the sail tears away. |
| Repair | `ShipyardRepairShare` | 0.7 | Shipyard price of mending a fully torn sail, as a share of a new one. |
| Repair | `SailclothPrice` | 300 | Price of a bolt of sailcloth. |
| Repair | `SailclothArea` | 100 | Square metres of holes one bolt mends. |
| Repair | `MendRate` | 2 | Square metres mended per second of sewing. |
| Repair | `SailclothPrefabIndex` | 20531 | Item slot of the sailcloth. Change only if another mod uses it, and never once you have sailcloth in a save. |
| Warning | `StormBell` | true | Ring the storm bell. |
| Warning | `BellVolume` | 0.8 | Bell volume, 0 to 1. |
| Warning | `BellMinInterval` / `BellMaxInterval` | 30 / 60 | Pause between rings, in seconds. |
| Warning | `BellHysteresis` | 3 | The bell stops only when the averaged pressure falls this far below `OverloadStart`. |
| Warning | `OverloadMessages` | false | Also show a text line for every percent of overload damage. |
| Debug | `TestKeys` | false | Test keys: **F9** +10% damage to every set sail, **Shift+F9** mend all sails, **F6** a bolt of sailcloth into your hands, **F8** log sail pressure, **F10** log how sails are drawn, **F2** / **F3** test wind for 5 minutes, borderline / storm, with a pressure readout on screen (**Shift** ends it). |
| Debug | `VerboseLog` | false | Write details of damage, holes, mending, the shipyard and saving to `BepInEx/LogOutput.log`, for bug reports. Warnings and errors are always written. |

### What the numbers mean

**Pressure** (`OverloadStart`, `OverloadFull`, `OverloadInstant`) is the game's own wind force on a sail, the number it uses to push your boat. It is not knots or any real unit. It grows in a straight line with the wind the sail feels (true wind minus your boat's speed), and it is higher for:

- sails set high: the game gives a sail 0.8× the wind at the waterline and up to 1.4× at 22 m, so topsails take the most;
- sails across the wind; close-hauled, and in the shadow of other sails, they take less;
- sails set full: a sail reefed to half takes half the pressure.

Rough guide from test sails, every sail set full: the game's wind 19-24 gives pressure 14-22, a storm (wind 33-47) gives 27-53. The mod compares the limit with the pressure averaged over `OverloadSmoothing` seconds, so a gust alone does not tear sails.

**Damage** is 0 for a whole sail and 1 for a torn one (0.25 = 25%). With the defaults overload tears at:

| Averaged pressure | Damage per second | A full sail torn in |
|---|---|---|
| 25 or less | none | never |
| 30 | 0.0025 (0.25%/s) | about 7 minutes |
| 35 | 0.005 | about 3.5 minutes |
| 45 | 0.01 | under 2 minutes |
| 85 and more | 0.03 (`OverloadRateCap`) | about 30 seconds |

In between it is a straight line: `OverloadRate × (pressure − OverloadStart) / (OverloadFull − OverloadStart)`.

**Swing speed** (`SwingSafe`, `SwingFull`) is how fast the sail turns on its hinge, in degrees per second, just before it stops at the end of its sheet. A hauled sheet gives about 66, a fully eased gaff or jib about 250 in a fresh wind, an uncontrolled gybe in strong wind about 320. A hit does `SwingMaxDamage × t²`, where t goes from 0 at `SwingSafe` to 1 at `SwingFull`, times how far the sail is set and the sail type's multiplier. With the defaults a 250°/s slam does about 5%, a 320°/s gybe about 13%.

**Multipliers** (`StaysailSwingDamage`, `ForeAftSwingDamage`, `OverloadInstant`): 1 = as is, 2 = double, 0 = off.

---

## Compatibility and saves

- **Saves:** damage, patches and studding sail damage are stored in the save's own mod data, matched to each sail by its place on the mast.
- **Sailcloth** is a new item; bolts lying on your boat need the mod to load.
- **Studding Sails:** full support, see above.
- **Sail Customization:** full support since version 1.0.2.
- **Virtual Crew:** deckhands can mend sails from the Maintenance window, see above.
- **Fisherman's staysails:** Fisherman's staysails tear, show holes and get mended like any other sail. Not required: Sail Damage works without it.
- Works with modded boats and sails that use the game's own sail system.

---

<p align="center"><i>Fair winds, and watch your canvas.</i></p>
