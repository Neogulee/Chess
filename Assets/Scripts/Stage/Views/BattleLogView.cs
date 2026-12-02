using System.Collections.Generic;
using Board;
using TMPro;
using UnityEngine;


// A short log of what happened recently: cards played, pieces destroyed and pieces that broke through.
public class BattleLogView : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI text = null;
    [SerializeField]
    private int max_lines = 6;

    private readonly Queue<string> lines = new();
    private Team turn_on_team = Team.WHITE;
    private int round = 0;

    void Awake()
    {
        if (text == null)
            text = GetComponent<TextMeshProUGUI>();

        IEventManager events = StageLocator.event_manager;
        events.register<StartTurnEvent>(on_turn_started);
        events.register<UseCardEvent>(on_card_used);
        events.register<PieceDestroyedEvent>(on_piece_destroyed);
        redraw();
    }

    private void on_turn_started(StartTurnEvent param)
    {
        turn_on_team = param.turn_state.turn_on_team;
        if (turn_on_team == Team.WHITE)
            round++;
    }

    private void on_card_used(UseCardEvent param)
    {
        // Only the team on turn can play cards.
        if (param.card is PieceCard piece_card)
            add(turn_on_team, $"{PieceNames.of(piece_card.piece_info)} 배치");
        else if (param.card is SpellCard spell_card)
            add(turn_on_team, $"{spell_card.spell_info.spell_name} 사용");
    }

    private void on_piece_destroyed(PieceDestroyedEvent param)
    {
        Piece piece = param.piece;
        string name = PieceNames.of(piece.info);
        if (param.destruction_type == PieceDestructionType.REACHED)
            add(piece.team, $"{name} {(piece.team == Team.WHITE ? "적" : "아군")} 진영 도달");
        else
            add(piece.team, $"{name} 파괴");
    }

    private void add(Team team, string message)
    {
        string hex = ColorUtility.ToHtmlStringRGB(TeamPalette.of(team));
        string side = team == Team.WHITE ? "아군" : "적";
        lines.Enqueue($"<color=#7F8B93>턴 {Mathf.Max(round, 1)}</color>  <color=#{hex}>{side}</color> {message}");
        while (lines.Count > max_lines)
            lines.Dequeue();
        redraw();
    }

    private void redraw()
    {
        if (text == null)
            return;
        text.text = lines.Count == 0 ? "<color=#7F8B93>아직 기록이 없습니다</color>" : string.Join("\n", lines);
    }
}
