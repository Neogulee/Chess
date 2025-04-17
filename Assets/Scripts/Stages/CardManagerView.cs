using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;


public class CardManagerView : MonoBehaviour
{
    [SerializeField]
    private BoardView board_view = null;
    private ICardManager card_manager = new CardManager();
    private List<GameObject> hand = new();
    private BoxCollider2D hand_bounds;
    private Card selected_card = null;
    void Awake()
    {
        hand_bounds = GetComponent<BoxCollider2D>();

        IEventManager event_manager = Locator.event_manager;
        event_manager.register<CardDrawEvent>(on_draw);
        event_manager.register<CardRemovedFromHandEvent>(on_card_removed_from_hand);
        event_manager.register<CardMouseEnterEvent>(on_card_mouse_enter);
        event_manager.register<CardMouseExitEvent>(on_card_mouse_exit);
        event_manager.register<CardClickEvent>(on_card_click);
        event_manager.register<SquareClickEvent>(on_square_click);
        event_manager.register<StartTurnEvent>(on_turn_started);
        event_manager.register<EndTurnEvent>(on_turn_ended);
    }

    public GameObject find_card_object(Card card)
    {
        foreach (GameObject card_object in hand)
            if (card_object.GetComponent<CardView>().card == card)
                return card_object;
        return null;
    }

    public void reposition_all()
    {
        for (int i = 0; i < hand.Count; i++)
            reposition_hand(hand[i], i);        
    }

    public void reposition_hand(GameObject card, int idx)
    {
        Bounds bounds = hand_bounds.bounds;
        float left = bounds.min.x;
        float right = bounds.max.x;
        float y_pos = (bounds.max.y + bounds.min.y) / 2.0f;
        
        SpriteRenderer card_renderer = card.GetComponent<SpriteRenderer>();
        float width = Mathf.Min(card_renderer.size.x * hand.Count, right - left);
        Vector3 target = new Vector3(
            width / hand.Count * (idx - (hand.Count - 1) / 2.0f) + (right + left) / 2.0f,
            y_pos,
            -idx
        );

        Vector3 new_pos = card.transform.localPosition;
        new_pos.z = -idx;
        card.transform.localPosition = new_pos;
        card.transform.DOMove(target, 0.3f).SetEase(Ease.OutCubic);
        card.GetComponent<SortingGroup>().sortingOrder = idx;
    }

    private void set_card_highlight(Card card, bool enabled)
    {
        GameObject card_object = find_card_object(card);
        if (enabled) {
            card_object.transform.localScale = new Vector3(1.25f, 1.25f, 1.0f);
            card_object.GetComponent<SortingGroup>().sortingOrder = hand.Count + 100;
        }
        else {
            card_object.transform.localScale = Vector3.one;
            reposition_all();
        }
    }

    private void on_draw(IEventParam param)
    {
        CardDrawEvent args = (CardDrawEvent)param;
        GameObject card_object = FactoryLocator.card_object_factory.create(args.card);
        card_object.transform.parent = transform;
        hand.Add(card_object);
        reposition_all();
    }

    public void on_card_removed_from_hand(IEventParam param)
    {
        CardRemovedFromHandEvent args = (CardRemovedFromHandEvent)param;
        GameObject target = find_card_object(args.card);
        if (target != null)
            hand.Remove(target);
            
        reposition_all();
    }

    private void on_card_mouse_enter(IEventParam param)
    {
        CardMouseEnterEvent args = (CardMouseEnterEvent)param;
        IStageManager stage_manager = Locator.stage_manager;

        if (selected_card is null) {
            set_card_highlight(args.card, true);
            if (stage_manager.turn_on_team == Team.WHITE && !stage_manager.is_running)
                board_view.set_highlight_placable_squares(true);
        }
    }
    
    private void on_card_mouse_exit(IEventParam param)
    {
        CardMouseExitEvent args = (CardMouseExitEvent)param;
        Card card = args.card;
        if (selected_card is null) {
            set_card_highlight(card, false);
            board_view.set_highlight_placable_squares(false);
        }
    }

    private void on_card_click(IEventParam param)
    {
        CardClickEvent args = (CardClickEvent)param;
        Card card = args.card;
        if (card == selected_card) {
            set_card_highlight(card, false);
            if (Locator.stage_manager.turn_on_team == Team.WHITE)
                board_view.set_highlight_placable_squares(true);
            selected_card = null;
        }
        else {
            if (selected_card is not null)
                set_card_highlight(selected_card, false);
            set_card_highlight(card, true);
            selected_card = card;
        }
    }

    private void on_square_click(IEventParam param)
    {
        SquareClickEvent args = (SquareClickEvent)param;
        IStageManager stage_manager = Locator.stage_manager;
        Vector2Int pos = args.pos;
        if (selected_card is null
                || board_view.board.get_transform(pos) is not null
                || !board_view.board.get_placable_pos(Team.WHITE).Contains(pos)
                || stage_manager.turn_on_team == Team.BLACK
                || stage_manager.is_running)
            return;

        Destroy(find_card_object(selected_card));
        card_manager.remove_from_hand(selected_card);
        board_view.set_highlight_placable_squares(false);
        PieceCard piece_card = (PieceCard)selected_card;
        FactoryLocator.piece_factory.create(piece_card.piece_info, pos, Team.WHITE, piece_card.piece_effects);
        selected_card = null;
    }

    private void on_turn_started(IEventParam param)
    {
        if (Locator.stage_manager.turn_on_team == Team.WHITE && selected_card is not null)
            board_view.set_highlight_placable_squares(true);
        else
            board_view.set_highlight_placable_squares(false);
    }

    private void on_turn_ended(IEventParam param)
    {
        board_view.set_highlight_placable_squares(false);
    }
}
