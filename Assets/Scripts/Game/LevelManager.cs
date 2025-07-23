using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Board;
using UnityEngine;
using UnityEngine.SceneManagement;


public interface ILevelManager
{
    public List<EnemyInfo> enemies { get; }
    public int current_stage { get; }
    public void start_stage();
}


public class LevelManager : MonoBehaviour, ILevelManager
{
    [field: SerializeField]
    public List<EnemyInfo> enemies { get; private set; } = new();
    public int current_stage { get; private set; } = 0;
    public IPlayer human_player;
    private SpellFactory spell_factory = new();
    private IStageManager stage_manager;

    void Awake()
    {
        Locator.level_manager = this;
        Invoke("init", 0.02f);
    }

    private void init()
    {
        human_player = new Player(Team.WHITE, 5);
        human_player.on_hp_depleted += lose_game;
        Locator.player = human_player;
    }

    public async void start_stage()
    {
        await Locator.fade_manager.load_scene_async(SceneName.BATTLE);

        IBoard board = new Board.Board();
        ISystemManager system_manager = new SystemManager(board);
        PlacementSystem placement_system = system_manager.get_system<PlacementSystem>();

        IPlayer ai_player = new Player(Team.BLACK, 10);
        ICardManager human_card_manager = new CardManager(Locator.deck.get_cards());
        ICardManager ai_card_manager = new CardManager(
            enemies[current_stage].deck
                    .Select(card => FactoryLocator.card_factory.create(card) as Card).ToList()
        );

        IStageState stage_state = new StageState(
            board,
            new() { { Team.WHITE, human_player }, { Team.BLACK, ai_player } },
            new() { { Team.WHITE, human_card_manager }, { Team.BLACK, ai_card_manager } }
        );

        new DamageOnPieceDestroyedRule().init(stage_state, Team.BLACK);
        IStageRuleManager stage_rule_manager = new StageRuleManager();
        stage_rule_manager.create_random_rule(stage_state);

        IPlayerController human_controller = new HumanPlayer(
            human_player,
            human_card_manager,
            system_manager,
            system_manager.piece_factory,
            spell_factory
        );
        IPlayerController ai_controller = new AIPlayer(
            ai_player,
            ai_card_manager,
            system_manager,
            system_manager.piece_factory,
            spell_factory
        );

        Dictionary<Team, IPlayerController> controllers = new() {
            { Team.WHITE, human_controller }, { Team.BLACK, ai_controller }
        };

        stage_manager = new StageManager(
            system_manager,
            stage_state,
            controllers
        );

        ViewLocator.view_manager.init(system_manager, board);
        StageLocator.stage_ui_manager.init(stage_state, controllers, stage_rule_manager);
        StageLocator.event_manager.register<UseCardEvent>(on_card_used);
        stage_manager.on_stage_ended += on_stage_ended;
        system_manager.late_init();

        stage_manager.start_stage();
        human_card_manager.draw(3);
    }

    public void lose_game()
    {

    }

    public void win_game()
    {

    }

    private void on_stage_ended(Team team)
    {
        stage_manager = null;

        if (team == Team.WHITE)
            return;

        current_stage++;
        if (current_stage >= enemies.Count)
            win_game();
        else {
            Locator.inventory.balance += 70;
            Locator.fade_manager.load_scene(SceneName.SHOP);
        }
    }

    private void on_card_used(UseCardEvent param)
    {
        ViewLocator.view_manager.update_view();
        StageLocator.action_manager.run();
    }
}
