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

    void Awake()
    {
        StageLocator.stage_ui_manager = this;
    }

    public void init(
            IStageState stage_state,
            Dictionary<Team, IPlayerController> controllers,
            IStageRuleManager stage_rule_manager)
    {
        foreach (TeamView view in team_views)
        {
            view.card_manager_view?.init(stage_state.get_card_manager(view.team));
            view.board_highlighter?.init(controllers[view.board_highlighter.team], stage_state.board);
            view.hp_view?.init(stage_state.get_player(view.team));
            view.descript_view?.init(stage_state.board);
        }

        stage_rule_view?.init(stage_rule_manager);
    }
}