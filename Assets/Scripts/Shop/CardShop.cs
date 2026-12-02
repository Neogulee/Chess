using System;
using System.Collections.Generic;
using System.Linq;
using Board;
using Board.PieceEffect;
using UnityEngine;


public interface ICardShop
{
    public event Action<Card> on_card_added, on_card_removed;
    public List<Card> cards { get; }
    public void init_products();
    public bool has_card(Card card);
    public int get_price(Card card);
    public bool can_buy(Card card);
    public void buy(Card card);
}


public class CardShop : ICardShop
{
    public const int CARD_COUNT = 4, SPELL_COUNT = 2;
    public const int BASE_PRICE = 50, PRICE_PER_VALUE = 20, MIN_PRICE = 10, SPELL_PRICE = 80;

    public event Action<Card> on_card_added, on_card_removed;

    public List<Card> cards { get; private set; } = new();

    private readonly Dictionary<Card, int> prices = new();
    private readonly List<PieceInfo> piece_infos;
    private readonly List<PieceEffectInfo> effect_infos;
    private readonly IInventory inventory;
    private readonly IDeck deck;
    // Used to reject effect combinations that leave no square to place the piece on.
    private readonly PlacementSystem placement_checker = new(new PieceEffectFactory(null));
    private readonly IBoard empty_board = GameRules.create_board();

    public CardShop(List<PieceInfo> piece_infos, IInventory inventory, IDeck deck)
    {
        this.piece_infos = piece_infos;
        this.inventory = inventory;
        this.deck = deck;
        effect_infos = PieceEffectPool.get_infos()
                .Where(info => info.purchasable && PieceEffectPool.get_type(info) is not null)
                .ToList();
    }

    public void init_products()
    {
        for (int i = 0; i < CARD_COUNT && piece_infos.Count > 0; i++)
        {
            PieceCard card = create_random_card(i);
            int value = card.piece_effects.Sum(info => info.value);
            add_card(card, calculate_price(value));
        }

        for (int i = 0; i < SPELL_COUNT && SpellPool.count > 0; i++)
        {
            SpellInfo info = SpellPool.get_info(Locator.random.Next(SpellPool.count));
            Card card = FactoryLocator.card_factory.create(new SpellCardData(info));
            add_card(card, SPELL_PRICE);
        }
    }

    public bool has_card(Card card)
    {
        return cards.Contains(card);
    }

    public int get_price(Card card)
    {
        return prices[card];
    }

    public bool can_buy(Card card)
    {
        return has_card(card) && get_price(card) <= inventory.balance;
    }

    public void buy(Card card)
    {
        if (!can_buy(card))
            throw new InvalidOperationException($"Cannot purchase {card}.");

        int price = get_price(card);
        remove_card(card);
        inventory.balance -= price;
        deck.add_card(card);
    }

    private PieceCard create_random_card(int effects_cnt)
    {
        System.Random random = Locator.random;
        PieceInfo info = piece_infos[random.Next(piece_infos.Count)];

        List<PieceEffectInfo> piece_effects = new();
        var candidates = effect_infos
                .Where(x => x.excluded_pieces is null || !x.excluded_pieces.Contains(info))
                .OrderBy(x => random.Next());
        foreach (PieceEffectInfo candidate in candidates)
        {
            if (piece_effects.Count >= effects_cnt)
                break;

            piece_effects.Add(candidate);
            if (!can_be_placed(piece_effects))
                piece_effects.Remove(candidate);
        }

        return new PieceCard(info, piece_effects);
    }

    private bool can_be_placed(List<PieceEffectInfo> effects)
    {
        return placement_checker.get_placable_pos(empty_board, Team.WHITE, effects).Count > 0;
    }

    private int calculate_price(int value)
    {
        return Mathf.Max(MIN_PRICE, BASE_PRICE + value * PRICE_PER_VALUE);
    }

    private void add_card(Card card, int price)
    {
        cards.Add(card);
        prices[card] = price;
        on_card_added?.Invoke(card);
    }

    private void remove_card(Card card)
    {
        cards.Remove(card);
        prices.Remove(card);
        on_card_removed?.Invoke(card);
    }
}
