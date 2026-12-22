# Canon brief for the Haunt writing team (input, written by the orchestrator)

Source: docs/superpowers/specs/2026-12-17-haunted-house-coop-design.md, 2026-12-22-dark-house-flashlight-design.md, and the code in Assets/Game/Scripts. Treat everything here as fixed canon.

## Game
- First-person real-time co-op horror for a group of friends, 3-5 players. Mechanics inspired by the board game "Betrayal at House on the Hill" (explore, dice on events, a Haunt where someone may turn traitor). **Never copy its content**: no names, characters, haunt plots, card text or room art from it. All content is our own.
- The house: an abandoned, very dark Victorian house (~1880-1900). 15 areas ("khu", 16 m cells) on 2 floors (ground + upper; a cellar level is allowed by the spec but not built). Each area is split into 3-7 small rooms. Rooms appear as players open doors (random layout per match). The center of each main area is kept empty for Haunt use.
- Area ids that exist (use these names in scenarios): entry, hall, stair_hall, parlor, sitting_room, smoking_room, music_room, dining_room, kitchen, scullery, pantry, larder, butlers_pantry, wine_store, cold_store, root_cellar, boiler_room, library, archive, records_room, manuscript_room, map_room, study, clerk_room, chapel, side_chapel, nave, vestry, reliquary, bell_room, candle_passage, gallery, long_gallery, portrait_room, sculpture_room, miniature_room, nursery, night_nursery, nanny_room, schoolroom, toy_store, bedroom, dressing_room, bathroom, sewing_room, fitting_room, cutting_room, fabric_store, linen_room, ironing_room, maids_room, servants_room, porter_room, lamp_room, safe_room, waiting_room, box_room, under_stair_store, east_porch, landings and passages.
- Darkness: nearly all lamps are dead (chandeliers stay as dark decoration). Each area has one small flickering light (oil lamp or candle) as a landmark. Everyone carries a flashlight with infinite battery, toggled with F; others see your beam. Dead players (ghosts) cannot use flashlights.
- The house is messy: dirt and sand piles, sacks, rubble, toppled furniture, fallen beams.

## Players and stats
- Four stats: Might (melee damage, toughness), Speed (run speed, stamina), Sanity (low = hallucinations, fake sounds), Knowledge (puzzles, rituals in Haunts).
- Before the Haunt nobody dies. After the Haunt starts, a stat at its minimum = death; the player becomes a ghost: moves freely, watches, hears the living (proximity), the living cannot hear ghosts, ghosts talk to each other on a shared channel.
- Dice are only rolled for exploration Events, never in combat. Combat is real-time first-person: run, dodge, hit, use items.
- Inventory: 3 slots, items only work while in the bag; the walkie has its own slot.

## Voice (a core mechanic)
- Proximity voice (distance only, ignores walls; next room audible, farther not).
- Everyone starts with a walkie: a separate radio channel with static, push-to-talk. Events can break or lose it; spare walkies exist in some rooms.
- The traitor keeps the walkie and can **eavesdrop** on the radio channel after being revealed.

## Cards that exist (ids)
- Events: static_burst (Knowledge roll, can kill your walkie), sagging_floor (Speed), whispering_walls (Sanity), jammed_cabinet (Might), faded_diary (Knowledge; "a few pages about the people who lived here"), still_air (no roll, calm).
- Items: spare_walkie, tonic (+Might), old_map (+Knowledge; a hand-drawn map of the house with rooms you have never seen), chamomile_tea (+Sanity; "still warm. Who made it?").
- Omens: cracked_doll (glass eyes follow you; -Sanity), black_candle (burns without smoke or heat; +Knowledge), rusted_key (heavier than it looks, what does it open?; +Might), bone_whistle (hums though nobody blew it; +Speed).
- Items/Omens are found inside drawers, cupboards, chests. Opening a container with an Omen gives it to the opener and rolls the haunt roll; the more Omens the group holds, the likelier the Haunt starts.
- New cards may be proposed by a scenario (mark them as NEW).

## Haunt rules (fixed)
- When the Haunt starts, the host picks a scenario at random (may later depend on the triggering Omen or room). Two kinds: with a traitor, or without (the whole group vs a boss).
- A traitor is **revealed to everyone immediately** (shown "in black"). The traitor stays a normal first-person player. Monsters are AI and always side with the traitor.
- Match length has no fixed clock; the match ends when one side reaches its goal. (A scenario may still use an in-fiction countdown, but flag it.)
- Host is authoritative (rolls, hits, picks). Network messages carry content ids, never translated text.

## Systems already built (reuse = cheap)
- Monsters: Shade (health 3, damage 1, speed 3.5, reach 1.8 m) and Boss (health 6 per hero, damage 2, speed 3). Both walk through props; their hitbox must fit through doorways.
- Haunt room picker: the room farthest from the heroes.
- Seals: 3 seals placed in random rooms away from the start; a hero breaks one by staying within 2 m; time = max(2 s, 8 s - 0.5 s x Knowledge) using the best Knowledge inside.
- Ghost system, death at minimum stat, end screen with winner.
- Existing scenarios (do not duplicate): walls_hunger "Hunger in the walls" (no traitor; find and kill the hungry boss before it eats everyone) and midnight_rite "Midnight rite" (traitor; heroes break 3 seals or kill the traitor; traitor guards the seals and kills everyone else; Shades help the traitor).

## Content constraints
- No gore (dread, not blood). No objects invented after ~1900 in the house (the flashlight and walkie are the players' own gear). Victorian setting, original lore.
- All player-facing text is bilingual Vietnamese + English, each line <= 120 characters, with string keys `haunt.<id>.<key>`. Placeholders are named, e.g. {player}, {count}.
- Docs are written in Vietnamese; ids, keys and code names stay in English.
