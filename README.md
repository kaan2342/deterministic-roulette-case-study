# Deterministic Roulette Case Study

Unity 6000 roulette prototype focused on deterministic outcomes, clear game-flow states, maintainable domain logic, and review-ready project organization.

## Demo Video

- [Prototype Demo (MP4)](Recordings/Movie_001.mp4)

## Run Locally

1. Open the project in Unity 6000.
2. Open `Assets/Scenes/SampleScene.unity`.
3. Press Play.

## Controls And Gameplay Instructions

### Core HUD Flow

1. Select a chip denomination from the chip selector.
2. Click any betting area on the table to place that chip on the corresponding bet.
3. Use round bet actions as needed:
   - `Undo`: remove the last placed bet action.
   - `Double`: duplicate all currently active bets (if bankroll allows).
   - `Repeat`: replay last round's settlements as new bets (if bankroll allows).
   - `Clear`: refund and clear all active bets.
4. Press `Spin` to start the round:
   - Betting is locked.
   - Camera and spin presentation play.
   - Winning pocket is revealed.
   - Payouts are settled.
   - Next betting round opens.

### Deterministic Outcome Selection

1. Press `Esc` during play mode to open the operator panel.
2. In `Deterministic Next Outcome`, enter a valid pocket label (`0`, `17`, `36`, or `00` for American variant).
3. Click `Queue Next Pocket`.
4. Start a spin. The queued pocket is used for the next resolution only.
5. Click `Clear Queue` to return to random outcome selection.

Notes:
- `00` is valid only in American roulette.
- `GameConfig` also supports forced debug pocket and fixed seed options for repeatable test sessions.

## Configuration

`GameConfig` is resolved through `GameConfig.Instance` (Resources-backed singleton) and owns project-level setup:

- Flow timings and phase behavior (`RouletteFlowConfig`)
- HUD/result reveal visuals (`RouletteUIConfig`)
- Spin presentation and wheel/ball animation tuning (`RoulettePresentationConfig`)
- Operator panel controls and hotkey (`RouletteOperatorPanelConfig`)
- User-facing text/templates (`RouletteTextCatalog`)
- Starting bankroll, chip denominations, save options, and debug flags

## Design Patterns Used

- **Singleton**
  - `GameConfig.Instance` via `GenericConfig<T>` provides a single runtime config entrypoint.
- **Factory**
  - `RouletteRuleset.Create(variant)` builds variant-specific rules/wheel order.
  - `RouletteBetCatalogBuilder.Build(variant)` creates the full bet catalog per variant.
  - `RouletteNumber.Create(int)` centralizes pocket creation/validation.
- **Observer (Event-driven flow)**
  - UI and flow communicate through events such as `BetRequested`, `ChipSelected`, `SpinCompleted`, `RoundResolved`, and `BettingStateChanged`.
- **MVC-like separation**
  - Domain/Core model logic is isolated from presentation and HUD layers.
  - Controllers coordinate state transitions, views only render/forward input.
- **Command-style history**
  - `BetAction` records applied bet operations to support undo behavior deterministically.
- **Strategy-style rule selection**
  - `RouletteVariant` and ruleset selection route the game through European vs American behavior without changing controller flow.

## Statistics And Persistence

- Each resolved spin records pocket, color, forced/random source, stake, return, net, and balance transition.
- Session stats include completed rounds, profitable/losing counts, forced/random counts, total staked/returned, net profit, and max win/loss.
- Save/load is handled by `SaveLoadService` using JSON in `Application.persistentDataPath`, with auto-load/auto-save behavior controlled by `GameConfig`.

## Known Issues And Future Improvements

- The current wheel/table presentation is visually tuned for European layout; American `00` is fully supported in logic but needs dedicated visual treatment for final polish.
- Operator panel is intentionally debug/operator focused (IMGUI). A production-facing tooling pass could migrate this to a more polished runtime/editor workflow.
- Automated coverage is currently domain-heavy by design; adding expanded PlayMode/scene integration tests would further strengthen regression safety.
- Save data is stable for current scope; long-term versioned migration support would help future-proof persisted sessions.
