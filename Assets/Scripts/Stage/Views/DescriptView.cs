using System.Collections.Generic;
using System.Linq;
using Board;
using Board.PieceEffect;
using TMPro;
using UnityEngine;


public class DescriptView : MonoBehaviour
{
    private TextMeshProUGUI text;
    private IBoard board = null;
    private PieceCard selected_card = null;
    private Piece selected_piece = null;

    void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();

        IEventManager event_manager = StageLocator.event_manager;
        event_manager.register<CardSelectedEvent>(on_card_selected);
        event_manager.register<SquareMouseEnteredEvent>(on_square_entered);
        event_manager.register<SquareMouseExitedEvent>(on_square_exited);
    }

    public void init(IBoard board)
    {
        this.board = board;
    }

    private void update_text(PieceInfo piece_info, IEnumerable<PieceEffectInfo> effects)
    {
        if (text == null)
            return;

        string str = piece_info.name;
        foreach (var effect in effects)
        {
            str += "\n";
            str += PieceEffectIconManager.get_icon_string(effect);
            str += effect.effect_name + ": ";
            str += effect.description;
        }
        text.text = str;
    }

    private void update_description()
    {
        if (selected_card != null)
            update_text(selected_card.piece_info, selected_card.piece_effects);
        else if (selected_piece != null)
            update_text(selected_piece.info, selected_piece.effects.Select(x => x.info));
        else
            text.text = "";
    }

    private void on_card_selected(CardSelectedEvent param)
    {
        if (param.card is PieceCard piece_card)
            selected_card = piece_card;
        else
            selected_card = null;
        update_description();
    }

    private void on_square_entered(SquareMouseEnteredEvent param)
    {
        IEntity entity = board.get_entity(param.pos);
        if (entity?.get_component<Piece>() is Piece piece) {
            selected_piece = piece;
            update_description();
        }
    }

    private void on_square_exited(SquareMouseExitedEvent param)
    {
        selected_piece = null;
        update_description();
    }
}
