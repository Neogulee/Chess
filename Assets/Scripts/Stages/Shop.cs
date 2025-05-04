using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public interface IShop
{
    public event Action<Card> on_card_added, on_card_removed;
    public List<Card> cards { get; }
    public void init_products();
    public bool has_card(Card card);
    public int get_price(Card card);
    public bool can_buy(Card card);
    public void buy(Card card);
}


public class Shop : IShop
{
    public event Action<Card> on_card_added, on_card_removed;
    public int CARD_COUNT =  4;
    public int BASE_PRICE = 50, PRICE_PER_VALUE = 20, MIN_PRICE = 10;

    public List<Card> cards { get; private set; } = new();

    private Dictionary<Card, int> prices = new();
    private List<PieceInfo> piece_infos;
    private List<PieceEffectInfo> effect_infos;

    public Shop(List<PieceInfo> piece_infos)
    {
        this.piece_infos = piece_infos;
        var infos = Locator.piece_effect_pool.piece_effect_infos;
        effect_infos = infos.OrderBy(x => x.value).ToList();
    }

    public void init_products()
    {
        for (int i = 0; i < CARD_COUNT; i++)
        {
            Card card = create_random_card(0, i);
            int value = 0;
            foreach (IPieceEffect effect in ((PieceCard)card).piece_effects)
                value += Locator.piece_effect_pool.get_info(effect.GetType()).value;
            add_card(card, calculate_price(value));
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
        System.Random random = new();
        PieceInfo info = piece_infos[random.Next(piece_infos.Count - 1)];
        var piece_effects = effect_infos
                .Where(x => !x.excluded_pieces.Contains(info))
                .Select(x => FactoryLocator.piece_effect_factory.create(Locator.piece_effect_pool.get_type(x)))
                .OrderBy(x => random.Next())
                .Take(effects_cnt)
                .ToList();
        
        Card card = FactoryLocator.card_factory.create(new CardData(info, piece_effects));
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
