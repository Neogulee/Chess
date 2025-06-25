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
    private Card selected_card = null;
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

    private void update_text(SpellInfo spell_info)
    {
        if (text == null)
            return;

        string str = spell_info.name + "\n";
        str += spell_info.description;
        text.text = str;
    }

    private void update_description()
    {
        if (selected_card is PieceCard piece_card)
            update_text(piece_card.piece_info, piece_card.piece_effects);
        else if (selected_card is SpellCard spell_card)
            update_text(spell_card.spell_info);
        else if (selected_piece != null)
            update_text(selected_piece.info, selected_piece.effects.Select(x => x.info));
        else
            text.text = "";
    }

    private void on_card_selected(CardSelectedEvent param)
    {
        selected_card = param.card;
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
