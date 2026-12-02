using System;
using System.Collections.Generic;
using System.Linq;
using Board;
using UnityEngine;


public enum GameResult
{
    WON,
    LOST,
}


public interface ILevelManager
{
    // Raised when the run is over. The game over / victory presentation is not designed yet.
    public event Action<GameResult> on_game_ended;
    public List<EnemyInfo> enemies { get; }
    public int current_stage { get; }
    public void start_stage();
}


// Composition root of the game: builds each stage and moves between stages and the shop.
public class LevelManager : MonoBehaviour, ILevelManager
{
    private const int STAGE_REWARD = 70, INITIAL_HAND = 3;

    public event Action<GameResult> on_game_ended;
    [field: SerializeField]
    public List<EnemyInfo> enemies { get; private set; } = new();
    public int current_stage { get; private set; } = 0;
    public IPlayer human_player { get; private set; }

    private readonly SpellFactory spell_factory = new();
    private IStageManager stage_manager;
    private bool is_starting_stage = false;

    void Awake()
    {
        Locator.level_manager = this;
        human_player = new Player(Team.WHITE, GameRules.PLAYER_HP);
        human_player.on_hp_depleted += lose_game;
        Locator.player = human_player;
    }

    public async void start_stage()
    {
        if (is_starting_stage)
            return;

        if (current_stage >= enemies.Count) {
            Debug.LogError($"There is no enemy for stage {current_stage}.");
            return;
        }

        is_starting_stage = true;
        try
        {
            await Locator.fade_manager.load_scene_async(SceneName.BATTLE);
            build_stage();
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
        finally
        {
            is_starting_stage = false;
        }
    }

    private void build_stage()
    {
        // The battle HUD of the mockup; also sizes the board, so it must come before the views are set up.
        BattleHud.build();

        IEventManager events = StageLocator.event_manager;
        IActionManager action_manager = StageLocator.action_manager;

        IBoard board = GameRules.create_board();
        ISystemManager system_manager = new SystemManager(board);

        IPlayer ai_player = new Player(Team.BLACK, enemies[current_stage].hp);
        ICardManager human_card_manager = new CardManager(Locator.deck.get_cards());
        ICardManager ai_card_manager = new CardManager(
            enemies[current_stage].deck.Select(data => FactoryLocator.card_factory.create(data)).ToList()
        );

        IStageState stage_state = new StageState(
            board,
            new() { { Team.WHITE, human_player }, { Team.BLACK, ai_player } },
            new() { { Team.WHITE, human_card_manager }, { Team.BLACK, ai_card_manager } },
            events
        );
        StageEventBridge.connect(system_manager, stage_state);

        IStageRuleManager stage_rule_manager = new StageRuleManager();
        if (GameRules.PIECE_LOSS_COSTS_HP)
            stage_rule_manager.add(new DamageOnPieceDestroyedRule(), stage_state, Team.BLACK);
        stage_rule_manager.create_random_rule(stage_state);

        Dictionary<Team, IPlayerController> controllers = new() {
            { Team.WHITE, new HumanPlayer(human_player, human_card_manager, system_manager, spell_factory, events) },
            { Team.BLACK, new AIPlayer(ai_player, ai_card_manager, system_manager, spell_factory, events, stage_rule_manager) },
        };

        stage_manager = new StageManager(system_manager, stage_state, controllers, events, action_manager);

        ViewLocator.view_manager.init(system_manager, board);
        ViewLocator.view_manager.set_forecast_source(stage_state, stage_rule_manager);
        StageLocator.stage_ui_manager.init(stage_state, controllers, stage_rule_manager);
        events.register<UseCardEvent>(on_card_used);
        stage_manager.on_stage_ended += on_stage_ended;
        system_manager.late_init();

        stage_manager.start_stage();
        human_card_manager.draw(INITIAL_HAND);
    }

    private void lose_game()
    {
        Debug.Log("Game over.");
        on_game_ended?.Invoke(GameResult.LOST);
    }

    private void win_game()
    {
        Debug.Log("All stages cleared.");
        on_game_ended?.Invoke(GameResult.WON);
    }

    private void on_stage_ended(Team loser)
    {
        stage_manager = null;

        // A human defeat is reported through human_player.on_hp_depleted (lose_game).
        if (loser == Team.WHITE)
            return;

        current_stage++;
        if (current_stage >= enemies.Count) {
            win_game();
            return;
        }

        Locator.inventory.balance += STAGE_REWARD;
        Locator.fade_manager.load_scene(SceneName.SHOP);
    }

    private void on_card_used(UseCardEvent param)
    {
        ViewLocator.view_manager.update_view();
        _ = StageLocator.action_manager.run();
    }
}
