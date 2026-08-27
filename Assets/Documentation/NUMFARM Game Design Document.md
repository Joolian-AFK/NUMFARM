# NUMFARM
## Game Design Document

---

# Overview

---

## Pitch

Farm the BIGGEST numbers to fulfill your quota, while an intelligent killer Calculator adapts to your strategy and pursues you.

---

## Target Audience

First-Person horror players who appreciate intelligent and unpredictable horror antagonists.

---

## Platforms

Windows, Mac, and Linux. <br>Gamepad support included (probably).

---

## Player Fantasy

You are a happy Number Farmer, whose job is to collect numbers!

But a strange creature is observing you from afar, getting closer and more aggressive each day.

Will you be able to fulfill the weekly quota, and buy your escape out of the Number Farm?

---

## Design Pillars

### Personalized Killer

The adversary of the game is the Calculator, an intelligent, adaptive, and unpredictable creature.<br>
The Calculator must learn the player's routine, adapt by changing its own behavior, and act in a variety of ways that catch the player off guard.<br>
The Calculator is therefore personalized, modeled after the player's own strategies and habits.

### Addicting Number Farming

Gathering numbers should feel fun, not tedious. <br>
There might be different ways to gather numbers, such as finding them around the map, upgrading Number Generators, trading numbers to solve math questions, etc.

### Numbers Are a Resource

Numbers vary based on their... Number. <br>
Greater numbers are heavier and slow the player down, but they are more valuable. High-risk, high-reward.<br>
Smaller numbers are lighter and easier to carry, but they are less valuable. Low-risk, low-reward.<br>
Numbers can also be exchanged for useful items and upgrades at the Number Farm.

### Surface-Level Joy

The game will aesthetically look extremely basic, overly saturated, and happy in every way it can.<br>
Farming numbers must be a carefree activity! Until an intelligent hunter is out to get you.

---

## Non-Goals

- NO Multiplayer.
- NO Third Person View.
- NO Multiple Weapons.
- NO player Abilities / Skills.
- NO Parkour.
- NO Jumping (maybe).
- NO Hiding Spots (only natural ones found in the map. This is another maybe).
- NO Multiple villain AIs, unless they obey the main villain AI.
- NO Multiple Endings.
- NO Focus on Narrative.
- NO External 3D models, only ProBuilder!

---

# Core gameplay

---

## Core loop

The player wakes up in the middle of the Number Farm and turns on a switch to power the world.<br>
The sunbulb turns on, the Number Farm gates open, and numbers begin generating.<br>
But the automatic generation is very slow, so the player must wander off into the map to gather numbers for themselves.<br>

The player gathers BIG numbers and brings them back to base, but the bigger the numbers are, the heavier they are.<br>
Numbers can be dropped if needed, doing so slightly reduces the number value.<br>

As time goes on, the player will encounter the Calculator.<br>
Encounters initially happen in a slow burn fashion, like eerie sightings of it moving in the distance, observing, and hiding when spotted.<br>
But the Calculator will become more aggressive and intelligent as the days pass, and by the end of the week, it will be a constant threat.

When the player returns back to the farm, they will either use numbers to buy useful items or upgrades, or drop them to fulfill the quota.

The player can then flip the switch to turn the day off, proceeding to the next day.

---

## Controls

- WASD to move.
- Mouse to turn.
- R / Shift to run.
- C / Control / Space to crouch.
- E to interact.
- F to use flashlight.
- Right Click to aim.
- Left Click to shoot.
- Scroll Wheel to select number in inventory.
- Q to drop number.

---

## Win/lose conditions

- Win by reaching the weekly number quota.
- Lose by not reaching the weekly number quota.

Note: getting killed by the Calculator will only make you skip the day and lose any number in your inventory.<br>
This may change if balancing issues arise during gameplay.

---

## Game modes

- Easy mode (will add if there is time).
- Normal mode.
- Nightmare mode (will add if the game is really good).

---

# Systems

---

## Movement

Standard First-Person WASD / mouse movement.

---

## Combat

Player can buy a gun to shoot the Calculator. Gun ammunition is bought with numbers that are also needed to reach quota.

Player may buy traps to stun the Calculator (maybe).

Player may lay cameras around the map to spot the Calculator in areas of interest (maybe).

---

## Progression

MAIN: Player can store numbers to reach quota.

SIDE: Player can spend numbers to gain items and upgrades.

---

## Economy

NUMBERS!

Numbers can be gathered around the map and carried back to the Farm.

Numbers can be exchanged to buy things or stored to reach the weekly quota.

The store system might NOT give change, so choosing which numbers to buy something with might come into play.

There are various things to be bought with numbers. Such as:
- Number Generator upgrades.
- Health.
- Ammunition.
- And likely others.

---

## AI

The Calculator is the main adversary AI that will stalk, study, and hunt down the player.

The Calculator is powered and begins roaming when the player flips the switch to turn on the world.

The Calculator will have a complex behavior system that slowly unlocks with time or when the player performs certain actions<br>
(this is very ambitious and likely to change mid-development):

- **Patrol**

  - Roaming when the player isn't seen.
  - Beginning: roaming locations selected randomly.
  - Middle: prediction-based roaming where the player is likely to be, based on what the AI has learnt during the game.
  - End: increased precision of prediction-based roaming to anticipate
    the player's position.

- **Traversal**
  - Traverse through map via electrical stations when the destination is too far away.
  - Beginning: map traversal is slow and rarely used.
  - Middle: map traversal is faster and used to stalk the player.
  - End: map traversal is fast and used to cut off the player during pursuit.

- **Stalk**
  - Stare when player is seen from afar.
  - Beginning: stalking occurs from far away.
  - Middle: stalking occurs closer.
  - End: stalking occurs even closer.

- **Flee**
  - Player causes the AI to flee.
  - Beginning: when player gets close or spots the AI.
  - Middle: when player shoots the AI some times.
  - End: when player shoots the AI multiple times.

- **Hide**
  - AI hides to ambush the player.
  - Beginning: do not hide.
  - Middle: when the AI detects that the player is approaching the area.
  - End: randomly hide near locations the player visits often.

- **Pursuit**
  - AI runs towards the nearby player.
  - Beginning: never happens.
  - Middle: happens sometimes when the AI determines that the player is vulnerable.
  - End: happens more frequently.

- **Advance**
  - AI slows down pursuit to assess the status of the player.
  - Beginning: always happens.
  - Middle: happens when the player points a weapon at the AI.
  - End: happens only when the player points a fully loaded weapon at the AI.

**Abilities**
- Trap: Calculator lays traps where it thinks the player goes often.
- Decoy: Calculator lays a fake number with a fake value and no weight.
- Spiders: Calculator lays down little calculator spiders that go
  distract and attack the player.
- Dodge: Calculator moves sporadically by predicting when the player is
  going to shoot.
- Shield: Calculator has a recharging shield that's used when the player
  points a gun at them (UNSURE ABOUT THIS ONE).
- Flash: Calculator can flash its screen at the player to blind them
  after a brief alert window.
- Pounce: Calculator can pounce at the player in a straight line. This
  attack can be dodged easily but covers a long distance.

Calculator abilities unlock based on the player's behavior. <br>
For example, if the player causes the Calculator to flee via gunshots, the Calculator may come back next time with a shield, or may try to dodge the gunshots.

---

## Difficulty and balancing notes

Calculator behaviors and abilities gradually unlock as the days pass.

---

# Content

---

## Map

The Number Fields, a somewhat empty square-shaped map populated with hills, plains, forests, plants, and empty buildings.

The map is enclosed in a box with walls depicting a fake sky and happy places.

At the center of the map lies the Number Farm.

---

## Characters

- Mute protagonist that is likely working at the Number Farm against their will.
- Snarky computer that gives you tips on how to farm numbers.
- The Calculator, a deformed humanoid android with a calculator head.<br>It protects the numbers of the map and likely was a farmer.

---

## Items

- Number Generators
- Numbers
- Gun
- Ammunition
- Power Switch

---

# UX and UI

---

## Ideal Player Journey (Flow)

- Day 1: player learns how the Number Farm works and gathers numbers around the map.<br>
  They may rarely see the Calculator but there won't be any interaction.

- Day 2: player upgrades and begins exploring a little bit further, maybe even at night time.<br>
  Calculator begins stalking the player from afar, which should feel unsettling.

- Day 3: player repeats their routine and gets somewhat attacked by the Calculator for the first time.<br>

- Day 4: player keeps going and the Calculator starts being relentless, appearing everywhere they go.<br>
  The real game begins.

- Day 5 / 6 / 7: Calculator becomes absolutely relentless.<br>
  Player may play it risky at night time to get more numbers and fulfill the quota.

- Note: this flow will NOT be hardcoded, but the Calculator will be nudged every day into becoming more aggressive.<br>
  Basically, there will be a lot of gameplay variety between different players.

---

## HUD requirements

- Player status (health, stamina, ammunition)
- Numbers being carried.
- Time of day.
- Map / Minimap.
- Quota.

---

## Menus

- Main menu.
- Settings menu.
- Pause menu.

---

## Accessibility

**CORE**
- Adjustable mouse sensitivity.
- Adjustable sound / music volume.
- Gamepad support.

**ADDITIONAL**
- Graphics settings.
- Resolution settings.
- Framerate settings.
- Editable control bindings.

---

# Production

---

## Milestones

**BASE**

1.  Basic player controls
2.  Number farm
3.  Number gathering system
4.  Daynight cycle
5.  Quota system
6.  Advanced player controls (running & stamina, crouching, weight slowdown, aiming, gun, etc.)
7.  Map props
8.  Full map (by far the most difficult and BORING part)
9.  Calculator model and animations
10. Calculator AI (the second most difficult but FUN part)
11. Sound effects

**ADDITIONS**

12. Music (farming, exploration, night time, chase, etc.)
13. Game save.
14. Player & Number Farm upgrades.
15. Additional Calculator abilities.
16. Narrative hits.
17. Main Menu.
18. Settings / Pause Menu.
19. Ending.

---

### Risks and unknowns

- Will I make it? No idea!!! But I will try my absolute hardest.
- I will absolutely despise making the map of this game and I already know it.
- Calculator AI seems VERY ambitious for an indie game, but I will try my best with it because I love horror AI.
- Fear of time constraints. Will I be able to make a good demo by November 2nd?
- Fear of script depending on other scripts to run. For the love of God make things independent from each other this time, no singletons!!!

---

## Game Comparisons

- **Alien Isolation**: Calculator AI works in similar ways to the Xenomorph, but will likely focus more on outplaying the player with constant new tactics instead of slow hide & seek gameplay.
- **Amnesia The Bunker**: Player has a single gun with scarce and expensive ammunition, very survival-horror like.
- **Minecraft Bedwars**: farming numbers will somewhat feel like farming ore in Bedwars. Number generators can be upgraded and will only yield very little numbers within the farm, so the player is heavily encouraged to venture outside the Number Farm to find better generators.
- **(Old) Roblox**: aesthetic will be very Roblox-ish, because that is simply how games entirely made out of ProBuilder look like!
- **It Steals**: No hiding to reinforce fast-paced gameplay at all times. Calculator AI will behave sporadically at times like It Steals monsters.
- **Berry Bury Berry**: Aesthetic and farming gameplay will be very similar, aiming for being fun and addicting.
- **Squirrel Stapler**: the map should feel exactly like Squirrel Stapler's map -- pretty big, lots of variety in terrain and assets, and secrets here and there.
- Lethal Company: weight system slowdown when carrying numbers.