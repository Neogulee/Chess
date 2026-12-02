using System;
using System.Collections.Generic;
using Board;
using UnityEngine;


[Serializable]
public struct TeamView
{
    public Team team;
    public CardManagerView card_manager_view;
    public BoardHighlighter board_highlighter;
    public HPView hp_view;
    public DescriptView descript_view;
}


public class StageUIManager : MonoBehaviour
{
    [SerializeField]
    private List<TeamView> team_views = new();
    [SerializeField]
    private StageRuleView stage_rule_view;
    [SerializeField]
    private TurnView turn_view;
    // Listens to events by itself; kept here so the HUD parts are visible in one place.
    [SerializeField]
    private BattleLogView log_view;

    void Awake()
    {
        StageLocator.stage_ui_manager = this;
    }

    // The HUD built at runtime (BattleHud) replaces the scene's HP views.
    public void attach_hud(HPView white_hp, HPView black_hp, TurnView turn_view, BattleLogView log_view)
    {
        for (int i = 0; i < team_views.Count; i++)
        {
            TeamView view = team_views[i];
            view.hp_view = view.team == Team.WHITE ? white_hp : black_hp;
            team_views[i] = view;
        }
        this.turn_view = turn_view;
        this.log_view = log_view;
    }

    public void init(
            IStageState stage_state,
            Dictionary<Team, IPlayerController> controllers,
            IStageRuleManager stage_rule_manager)
    {
        // Unity objects must be compared with == null: '?.' does not detect unassigned references.
        foreach (TeamView view in team_views)
        {
            if (view.card_manager_view != null)
                view.card_manager_view.init(stage_state.get_card_manager(view.team));
            if (view.board_highlighter != null
                    && controllers.TryGetValue(view.board_highlighter.team, out IPlayerController controller))
                view.board_highlighter.init(controller, stage_state.board);
            if (view.hp_view != null)
                view.hp_view.init(stage_state.get_player(view.team));
            if (view.descript_view != null)
                view.descript_view.init(stage_state.board);
        }

        if (stage_rule_view != null)
            stage_rule_view.init(stage_rule_manager);
        if (turn_view != null)
            turn_view.init(stage_state, Locator.level_manager != null ? Locator.level_manager.current_stage + 1 : 1);
    }
}