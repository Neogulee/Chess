using Board;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


// The turn panel: whose turn it is, the round number and what the player can still do.
public class TurnView : MonoBehaviour
{
    [SerializeField]
    private Team team = Team.WHITE;
    [SerializeField]
    private TextMeshProUGUI title = null, turn_label = null, status = null, stage_label = null, enemy_hand = null;
    [SerializeField]
    private Image accent = null;

    private ICardManager card_manager = null, enemy_card_manager = null;
    private ITurnState turn_state = null;
    private int round = 0;

    public void configure(TextMeshProUGUI title, TextMeshProUGUI turn_label, TextMeshProUGUI status,
            TextMeshProUGUI stage_label, TextMeshProUGUI enemy_hand, Image accent)
    {
        this.title = title;
        this.turn_label = turn_label;
        this.status = status;
        this.stage_label = stage_label;
        this.enemy_hand = enemy_hand;
        this.accent = accent;
        refresh();
    }

    void Awake()
    {
        StageLocator.event_manager.register<StartTurnEvent>(on_turn_started);
        StageLocator.event_manager.register<EndTurnEvent>(on_turn_ended);
    }

    public void init(IStageState stage_state, int stage_number)
    {
        card_manager = stage_state.get_card_manager(team);
        enemy_card_manager = stage_state.get_card_manager(team == Team.WHITE ? Team.BLACK : Team.WHITE);
        if (stage_label != null)
            stage_label.text = $"적 지휘관  |  스테이지 {stage_number}";
        refresh();
    }

    // Placements and hand size change from several places, so the panel is refreshed every frame.
    void LateUpdate()
    {
        refresh_status();
    }

    private void on_turn_started(StartTurnEvent param)
    {
        turn_state = param.turn_state;
        if (turn_state.turn_on_team == team)
            round++;
        refresh();
    }

    private void on_turn_ended(EndTurnEvent param)
    {
        refresh();
    }

    private void refresh()
    {
        bool is_mine = turn_state != null && turn_state.turn_on_team == team;
        bool resolving = turn_state != null && turn_state.phase == TurnPhase.RESOLVING;

        if (title != null)
            title.text = turn_state == null ? "준비 중" : resolving ? "이동 중" : is_mine ? "내 차례" : "상대 차례";
        if (turn_label != null)
            turn_label.text = $"턴 {Mathf.Max(round, 1)}";
        if (accent != null)
            accent.color = is_mine ? TeamPalette.player : TeamPalette.enemy;
        refresh_status();
    }

    private void refresh_status()
    {
        if (enemy_hand != null && enemy_card_manager != null)
        {
            string enemy_text = $"적 손패 {enemy_card_manager.count}장";
            if (enemy_hand.text != enemy_text)
                enemy_hand.text = enemy_text;
        }
        if (status == null)
            return;

        bool is_mine = turn_state != null && turn_state.turn_on_team == team
            && turn_state.phase == TurnPhase.ACTION;
        int placements = is_mine ? turn_state.remain_placements : 0;
        string hand = card_manager == null ? "-" : $"{card_manager.count} / {card_manager.max_count}";
        string text = $"배치 {placements}회 남음  |  손패 {hand}";
        if (status.text != text)
            status.text = text;
    }
}
