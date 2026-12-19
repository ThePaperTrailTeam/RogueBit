# Character perks: design

Status: built.

## Intent

The roadmap for v0.3 says that every run plays the same, because the only
choice is which weapon to carry. This is the last open item before v1.0.

The goal is replay value. A seed replays the same dungeon. Perks make the same
seed worth a second run with a different plan.

## What the player sees

1. The player reaches a floor for the first time. Floor one does not count.
2. Before the first turn on that floor, a panel opens. It shows three perks,
   each with a letter and one line that tells what the perk does.
3. The player presses a letter. The panel closes. The log records the perk.
4. The perk stays until the run ends.

A full run gives nine picks, on floors two to ten.

A floor that the player already saw gives no pick. Going up and down again
does not give more perks.

The status panel shows the perks that the player holds.

## Goals

- Two runs on one seed can play differently because of the choices of the
  player.
- Some perks change a rule, not only a number.
- The same seed always makes the same dungeon, with or without perks.
- The same seed and the same picks always give the same offers.

## Non-goals

- Levels or experience points.
- Classes, or a choice before the first turn.
- A perk that the player can remove or exchange.

## Anti-goals

- A perk choice that changes the dungeon. If a pick uses the dice of the run,
  every floor after it changes. This breaks the main promise of the game.
- A pick that the player can skip with no cost, or take again by reload.

## Constraints

- `RogueBit.Core` keeps all the rules. The console only draws the panel and
  sends the key.
- The offers do not use `Run.Random`. They use a separate stream (see below).
- A save made while the panel is open must open the same panel on
  `--continue`.
- All text follows ASD-STE100, as `AGENTS.md` says.

## Approaches

**A. A `Perk` enum, checked where each rule lives.** Chosen.
The player holds a set of perks. Each rule perk is one check at its place in
`Run.cs`. Number perks use `BasePower`, `BaseDefence` and
`Actor.RaiseMaxHealth`, which exist but which nothing calls today. The save
stores perk names as strings. This agrees with how the code works now: rules
are in `Run`, and kinds are enums, as `ItemKind` is.

**B. Perk objects with hooks.** Not chosen.
Each perk is a class with methods such as "on attack" and "on trap". It is
easier to add a perk later. But it adds a layer that the code does not have,
and objects with behaviour are harder to save. Ten perks do not need it.

## The perks

The player can take a number perk more than one time. The player can take a
rule perk one time only. After that, the offer does not show it again.

| Perk | Kind | Effect |
| --- | --- | --- |
| Tough | number | Max health increases by 5, and health by 5. |
| Strong | number | Base power increases by 1. |
| Guarded | number | Base defence increases by 1. |
| Medic | number | Each potion heals 4 more. |
| Trapwise | rule | The player sees armed traps in view. |
| Light step | rule | An armed trap does not go off under the player. Under a monster it does. |
| Muffled | rule | The call of a howler reaches 6 cells, not 12. |
| Lunge | rule | A diagonal attack by the player does 2 more damage. |
| Scrounger | rule | Each coin is worth double. |
| Bloodlust | rule | A kill by the player heals 2. A trap kill does not. |

The names and the numbers are the calls of the designer. Balance them in play.

## How the game chooses the offers

- The offer stream is a new `SeededRandom` on the seed of the run, with a
  stream number made from the depth. `SeededRandom` already has a private
  constructor that takes a stream. Add an internal factory for it.
- Draw three different perks from the perks that the player can still take.
- The draw does not touch `Run.Random`. Thus the dungeon does not change.
- The offer depends on the seed, the depth, and the rule perks already taken.
  This is deterministic for the same picks.

## Where the work goes

- `RogueBit.Core/Entities/Perk.cs`: the enum, the line of text for each perk,
  and whether a perk can repeat.
- `Player`: the list of perks taken, in order.
- `Run`:
  - `EnterFloor` sets a pending offer when the depth is a new deepest depth
    and is not one.
  - A new `ChoosePerk(Perk)` action applies the perk and clears the offer.
  - `Run` refuses every other action while an offer is pending.
  - Rule checks in `SpringTrapUnder`, `Call`, `AttackMonster`, `MonsterDies`,
    `TakeCoinsUnderfoot`, `Use` and the vision code.
- `Saves/SaveData.cs`: `SavedPlayer` gets the perks. The save gets the pending
  offer. `CurrentVersion` goes to 3. The game refuses a version 2 save, as it
  refuses version 1 now.
- `Saves/RunHistory.cs`: `FinishedRun` gets the perks taken. `RunRecord` stays
  at version 1. A higher version makes the game refuse the older file, and the
  next finished run then writes over the record of the player.
- `RogueBit.Console`: a perk panel. Use the pack screen in `GameScreen` as the
  model. `EndOfRun` lists the perks.
- `FloorPrinter`: it answers each offer on the way down, with any perk.

## Tests

- The same seed with and without picks makes the same floors.
- The same seed and the same picks give the same offers.
- A floor seen before gives no offer.
- The offer does not show a rule perk that the player holds.
- One test for each perk, with the state built inside the test.
- A save with a pending offer restores the same offer.

## The calls of the designer

The human gave the direction and left these to the designer:

- A pick on each new floor, from floor two.
- Three perks for each offer.
- No skip.
- The list of perks and their numbers.
- The offer stream on the seed and the depth.
- The save goes up one version and refuses the old version.

## Left to the builder

- The look of the perk panel and the glyph for a seen trap.
- The order of the commits, inside the rules of `AGENTS.md`.
