# Haunted House Co-op — Game Design

Working title: `indie-game` (folder name; real title TBD).
Status: draft for approval. Date: 2026-12-17.

Legend: **[decided]** = the owner chose it. **[proposal]** = Claude's call, stated in the discussion, not objected to. **[builder]** = left to the builder.

## 1. Intent

A first-person multiplayer horror game for a **group of friends who already know each other**, inspired by the *mechanics* of the board game *Betrayal at House on the Hill*: explore a haunted house that is revealed room by room, roll dice when events happen, and at some point a "haunt" starts and one player turns traitor.

Why: the owner loves the board game's dice-driven exploration and the betrayal twist, but a faithful turn-based port would leave players idle while others take their turn. This game keeps the dice and the betrayal, removes the waiting, and uses first-person view plus in-game proximity voice to make it scary.

## 2. Goals / non-goals / anti-goals

**Goals**
- Every match feels different (random house, random haunt, random traitor).
- No waiting: everyone moves freely and in real time at all times.
- Talking is part of the game: proximity voice plus a walkie-talkie that can be lost.
- Friends can play without anyone running or paying for a dedicated server.
- Long-term pull through unlocks between matches.

**Non-goals (for now)**
- Matchmaking with strangers, public lobbies, anti-cheat.
- Host migration (the match ends if the host leaves).
- Level-based campaign with hand-designed levels.
- Console / mobile.

**Anti-goals (would be a failure even if it works)**
- Players standing still waiting on someone else's dice roll.
- Copying Betrayal's IP: names, character names/art, haunt scenario texts, card texts, room art. Mechanics only; all content is original.
- Voice that lags or breaks so badly the walkie mechanic is pointless.

## 3. Constraints [decided]

| Area | Choice |
|---|---|
| Engine | Unity, Netcode for GameObjects |
| Topology | Host mode: one player is host (server + client) |
| Connection | Unity Relay + Lobby: host creates a lobby, friends join with a code |
| Voice | Unity Vivox: positional (3D) channel for proximity + a separate walkie channel |
| 3D models | Blender |
| Players | 3–5 per match **[proposal]** |
| Platform | PC (Windows first) **[proposal]** |

## 4. Core loop

1. **Lobby** — host creates a room, friends join by code, each picks a character.
2. **Exploration** — first-person, free movement. Opening a door with nothing behind it places a new random room. Rooms may hold an Event, Item or Omen.
3. **Events** — some events require a dice roll based on a trait; only that player rolls, others keep playing.
4. **Haunt trigger** — whenever anyone picks up an Omen, the game makes a haunt roll; the more Omens the group holds, the likelier the haunt starts **[proposal]**. Exact formula **[builder]**, tuned by playtest.
5. **Haunt** — a random scenario is chosen. The traitor (if the scenario has one) is **revealed openly to everyone** **[decided]**. Each side gets its own goal.
6. **End** — win or lose, everyone earns points to unlock content.

## 5. Systems

### 5.1 House
- Rooms are **modular prefabs on a shared grid with doors at fixed positions** **[decided]**. One modelled room in Blender = one prefab.
- When a player opens an unconnected door, the **host** picks a random valid room (fits the grid, matching doors, right floor) and spawns it for everyone.
- Floors: ground / upper / basement as in the board game is fine; exact connection rules **[builder]**.
- Room pool size for the first demo: see §8.

### 5.2 Characters and traits
Four traits, each also driving real-time stats **[decided]**:

| Trait | Effect |
|---|---|
| Might | Melee damage, damage taken |
| Speed | Move speed, stamina |
| Sanity | Low sanity → hallucinations, fake sounds |
| Knowledge | Puzzles, rituals in haunt scenarios |

**Before the haunt nobody dies** **[decided]**. A trait stops at its minimum; further losses are tracked as a negative debt. Gains first pay off the debt, and only then raise the trait above its minimum.

**After the haunt starts**, a trait reaching its minimum kills the character, who becomes a **ghost** **[decided]**:
- can move freely and watch;
- hears living players (proximity rules apply to what the ghost hears **[proposal]**);
- living players cannot hear ghosts;
- ghosts talk to each other on a shared ghost channel, regardless of distance or walkie.

Value ranges, starting values per character **[builder]**.

### 5.3 Dice
- Dice are rolled **for exploration events only**, not for combat **[decided]**.
- A roll is shown as physical dice (in-hand or on-screen); the roller is not frozen but should not be in danger during exploration.
- Number of dice = the relevant trait value vs a target number. Dice faces and probabilities **[builder]** (original design, tuned).

### 5.4 Events, Items, Omens
- Event: something happens; may require a trait roll; outcome raises/lowers traits, gives/takes items, may break or lose the walkie-talkie.
- Item: usable object (weapon, light, healing, **walkie-talkie**).
- Omen: special item; picking it up triggers the haunt roll.
- Content (how many, which) **[builder]**, original texts only.

### 5.5 Combat [decided]
Real-time first-person: run, dodge, hit, use items. Traits modify the numbers (see 5.2). No dice in combat.

### 5.6 Haunt scenarios
- Two kinds **[decided]**: scenarios with a traitor (revealed to all) and scenarios with no traitor where everyone faces a boss together.
- In traitor scenarios the traitor **stays a first-person character**; monsters act on their own AI and are on the traitor's side **[decided]**. Monster/boss AI is therefore built once and reused by co-op boss scenarios.
- Which scenario runs: chosen randomly, may depend on the Omen/room that triggered it **[builder]**.

### 5.7 Voice and walkie-talkie [decided]
- In-game voice only; the group agrees not to run Discord/Zalo during play (house rule, not enforced).
- **Proximity**: Vivox positional channel, distance only, no wall occlusion **[decided]**. Audible range ≈ the next room over; farther than that is silent **[decided]**. Exact distance tuned to the room grid **[builder]**.
- **Walkie-talkie**: **every player starts with one** **[decided]**. Holders are in a separate non-positional "radio" channel with a radio-crackle filter. Talking on the radio uses its own push-to-talk key; normal speech goes to proximity only **[proposal]**.
- Losing/breaking it (via an event) leaves the radio channel; you can only talk by getting close to friends. A spare walkie can be found in some rooms **[proposal]**.
- The traitor keeps their walkie and can **listen in** on the radio after the reveal **[proposal]**.
- **Ghost channel**: see 5.2.

### 5.8 Match structure and progression [decided]
- Each match is independent and random (house, omens, haunt, traitor).
- Between matches, players earn points to unlock characters, haunt scenarios, items, and later new house themes.
- Progress is saved locally per player **[proposal]** (no server of our own).
- In a match, haunt scenarios and items come from the **host's** unlocks; each player picks from **their own** unlocked characters **[proposal]**.

### 5.10 Match length [decided]
No fixed timer. Pacing follows the board game's rules (haunt triggered by the haunt roll, scenario goals end the match). Free movement should make both exploration and haunt shorter than the board game; tune by playtest rather than to a target minute count.

### 5.9 Networking rules
- Host is authoritative for: room placement, dice results, haunt roll and scenario/traitor choice, combat hits.
- Host knows all secrets; acceptable among friends.
- Host leaves → match ends. A client disconnect: what happens to their character **[builder]**.

## 6. Approaches considered

| Decision | Options | Chosen | Why |
|---|---|---|---|
| Turn system | Turn-based vs free movement + dice on events | Free movement | No waiting in multiplayer |
| Camera | Isometric / third-person / first-person | **First-person** | Horror, chaotic fun with voice; more modelling work accepted |
| Traitor | Keep traitor vs co-op boss only | Both kinds of scenario | Traitor is the signature; boss scenarios add variety and need the same AI |
| Traitor reveal | Revealed at haunt vs hidden until exposed | **Revealed** | Owner's choice; clearer rules, easier balance |
| Match structure | Independent random matches vs levels | **Random matches + unlocks** | Replayable, fits friend nights, less content than hand-made levels |
| Combat | Dice / real-time / hybrid | **Hybrid**: dice for events, real-time combat | Dice where nobody is chasing you; control when being chased |
| Connection | Unity Relay+Lobby vs Steam networking | **Relay + Lobby** | Works during development without a Steam app; swap later if publishing on Steam |
| Voice | Vivox vs custom voice over Netcode | **Vivox** | Built-in 3D positional channels; free tier (5000 PCU/month per Unity support, to re-check) |
| House | Modular room prefabs vs procedural geometry | **Modular rooms** | Matches the board game's tiles; rooms can be art-directed and tied to events |

## 7. Left to the builder
Trait numbers, dice design and probabilities, haunt-roll formula, room/door grid size, Unity version and render pipeline, input scheme, UI layout, monster AI approach, save format, art style details within "haunted house".

## 8. First playable demo [proposal]
- 3–5 players via Relay + Lobby join code; Vivox proximity + walkie.
- ~10–15 rooms across 2 floors.
- A handful of events (some with dice), items including the walkie, 3–4 omens.
- 2 haunt scenarios: one with a revealed traitor, one co-op boss.
- Unlocks: not in the first demo.
- Build order: networking + voice first on greybox rooms (Relay/Lobby, Vivox proximity, walkie), then rooms/events/dice, then haunts. Blender models replace greybox as they are ready, in parallel. Team: the owner plus Claude (AI) **[decided]**; Claude writes code and Blender scripts, the owner runs Unity/Blender, playtests and decides.
