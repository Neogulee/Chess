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
    public const int CARD_COUNT =  4, SPELL_COUNT = 2;
    public const int BASE_PRICE = 50, PRICE_PER_VALUE = 20, MIN_PRICE = 10;
    
    public event Action<Card> on_card_added, on_card_removed;

    public List<Card> cards { get; private set; } = new();

    private Dictionary<Card, int> prices = new();
    private List<PieceInfo> piece_infos;
    private List<PieceEffectInfo> effect_infos;
    private CardSelectionManager card_selection_manager = new();

    public CardShop(List<PieceInfo> piece_infos)
    {
        this.piece_infos = piece_infos;
        effect_infos = PieceEffectPool.get_infos().OrderBy(x => x.value).ToList();
    }

    public void init_products()
    {
        for (int i = 0; i < CARD_COUNT; i++)
        {
            Card card = create_random_card(0, i);
            int value = 0;
            foreach (PieceEffectInfo info in ((PieceCard)card).piece_effects)
                value += info.value;
            add_card(card, calculate_price(value));
        }

        for (int i = 0; i < SPELL_COUNT; i++)
        {
            SpellInfo info = SpellPool.get_info(Locator.random.Next(SpellPool.count));
            Card card = FactoryLocator.card_factory.create(new SpellCardData(info));
            add_card(card, 80);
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
        return has_card(card) && get_price(card) <= Locator.inventory.balance;
    }

    public void buy(Card card)
    {
        if (!has_card(card) || !can_buy(card))
            throw new InvalidOperationException($"Cannot purchase {card}.");

        Locator.deck.add_card(card);
        Locator.inventory.balance -= get_price(card);
        remove_card(card);
    }

    private Card create_random_card(int value, int effects_cnt)
    {
        System.Random random = Locator.random;
        PieceInfo info = piece_infos[random.Next(piece_infos.Count - 1)];
        var piece_effects = effect_infos
                .Where(x => !x.excluded_pieces.Contains(info))
                .OrderBy(x => random.Next())
                .Take(effects_cnt)
                .ToList();
        
        Card card = FactoryLocator.card_factory.create(new PieceCardData(info, piece_effects));
        return card;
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
