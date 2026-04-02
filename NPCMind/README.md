# GameDev.NpcMind

A C# project for psychologically deep NPC simulation in a mystery game. The library is built around five interacting layers:

1. **Jungian profiling**
   - attitude index
   - dominant / auxiliary / tertiary / inferior cognitive stack
   - persona / wound / crisis archetypes
   - persona strength, shadow pressure, projection tendency, self-integration, compensation drive, enantiodromia risk

2. **Behavioral state**
   - stress, shame, guilt, fear, anger, obsession, impulse control, evidence pressure, mask integrity, shadow leakage, group pressure, crowd contagion, public exposure, cornered state

3. **Socioeconomics and class response**
   - class, wealth, education, occupation, social capital, cultural capital, authority deference, scarcity mindset, class solidarity, out-group suspicion, elitism, reputation dependence

4. **Group mentality and social context**
   - memberships, dependency, identity fusion, loyalty, secrecy, norm rigidity, groupthink, crowd fear, crowd anger, status competition, moral judgment climate, symbolic intensity

5. **Mystery-specific cognition**
   - fact / meaning / narrative memory split
   - witness reliability
   - confession pressure
   - harm and sabotage risk
   - evidence concealment, misdirection, narrative control, scapegoating, alliance-seeking, and group appeals

## Included deliverables

- `GameDev.NpcMind.Core`
  - reusable library for NPC evaluation, intentions, reactions, self-correction, extreme states, socioeconomic pressure, and group dynamics
- `GameDev.NpcMind.Demo`
  - console sample that loads a curated 12-NPC closed-circle estate cast and simulates a high-pressure accusation dinner
- `MysteryCastFactory`
  - the suspect ensemble from the prior design work in this chat, translated into structured code

## High-level flow

Every simulation step does this:

1. Apply group pressure from memberships and crowd state
2. Apply socioeconomic and class-response modifiers based on the interacting actor
3. Blend scene stressors into the NPC's current state
4. Evaluate derived metrics:
   - instability
   - self-correction potential
   - witness reliability
   - confession pressure
   - harm risk
   - projection risk
   - narrative distortion
5. Attempt dominant-function self-correction
6. Check for crisis-archetype takeover
7. Score intentions
8. Resolve a reaction and mutate the NPC state

## Curated cast included

The project includes these twelve named NPCs:

- Elspeth Vane - housekeeper
- Rourke Devlin - security chief
- Helena Vale - widow
- Dr. Adrian Quill - family physician
- Julian Vale - heir
- Tomas Reed - groundskeeper
- Simon Crest - butler-archivist
- Lena Moreau - investigative journalist
- Father Rowan Ash - chaplain and counselor
- Iris Vale - painter
- Marcus Flint - estate attorney
- Celeste Morren - occult scholar

Each is wired with:

- function stack
- archetypal triad
- socioeconomic profile
- motives
- trait vectors
- life history
- secrets
- self-correction patterns
- extreme behavior modes
- relationship edges
- mystery memories with fact / meaning / narrative separation

## Important extension points

### Generate additional populations
Use `PopulationPriorPresets` plus `PopulationFactory` to create statistically weighted NPC populations for other regions, classes, factions, or professions.

### Integrate with your ECS or simulation loop
Call `NpcSimulationEngine.Step(npc, scene, actorSignal)` whenever:

- the player enters a scene
- an accusation is made
- evidence is revealed
- an NPC is pressured privately
- a crowd becomes angry or fearful

### Attach dialogue and animation systems
The engine returns:

- `SelectedIntention`
- `Reaction`
- `Evaluation`
- `ExtremeState`
- `SelfCorrectionMode`

Those outputs can drive:

- dialogue tree branching
- animation states
- barks
- suspicion systems
- alliance logic
- evidence tampering
- stealth / patrol behavior
- reputation and class-response modifiers

## Suggested next expansions

- faction doctrine and ideology layer
- prejudice vectors and culture-specific etiquette rules
- child-parent imprinting and attachment transfer
- misinformation propagation network
- long-horizon trauma healing and relationship repair
- procedural clue salience scoring by personality and memory distortion
- planner for multi-step criminal or cover-up intentions
- utility-based scheduling system for daily routines and alibis
- speech style generator keyed to function stack and class position

## Expected local usage

```bash
# Requires .NET 8 SDK installed locally
# From the repository root:
dotnet run --project src/GameDev.NpcMind.Demo
```

The demo writes JSON files under the demo output folder:

- `closed-circle-cast.json`
- `grand-dinner-accusation.json`

## Container note

The environment used to produce this artifact did not include the .NET SDK, so the project was authored carefully but not compiled in-container.
