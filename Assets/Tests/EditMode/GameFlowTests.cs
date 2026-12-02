using System.Collections.Generic;
using System.Linq;
using Board;
using Board.PieceEffect;
using NUnit.Framework;
using UnityEngine;


namespace ChessTests
{
    public class GameFlowTests
    {
        private class StubController : IPlayerController
        {
            public IPlayer player { get; }
            public ICardManager card_manager => NullCardManager.instance;
            public int turns = 0;
            public ITurnState last_turn = null;

            public StubController(IPlayer player)
            {
                this.player = player;
            }

            public void update(IStageState stage_state, ITurnState turn_state)
            {
                turns++;
                last_turn = turn_state;
            }

            public void place_piece(IBoard board, Vector2Int pos, PieceCard piece_card) { }
            public bool use_spell(IBoard board, Vector2Int pos, SpellCard spell_card) => false;
            public IReadOnlyList<Vector2Int> get_placable_pos(IBoard board, PieceCard card) => new List<Vector2Int>();
        }

        private static SpellCard spell_card(string name)
        {
            SpellInfo info = Resources.Load<SpellInfo>("Infos/Spells/" + name);
            Assert.IsNotNull(info, $"Missing spell info '{name}'.");
            return new SpellCard(info);
        }

        private static (TestStage stage, StubController white, StubController black, StageManager manager) create_stage(int black_hp = 10)
        {
            var stage = new TestStage(black_hp: black_hp);
            var white = new StubController(stage.white);
            var black = new StubController(stage.black);
            var manager = new StageManager(
                stage.system_manager,
                stage.stage_state,
                new Dictionary<Team, IPlayerController> { { Team.WHITE, white }, { Team.BLACK, black } },
                stage.events,
                new ActionManager()
            );
            return (stage, white, black, manager);
        }

        [Test]
        public void StageManager_OnlyTheActivePlayerCanEndTheTurn()
        {
            var (stage, white, black, manager) = create_stage();
            manager.start_stage();
            Assert.AreEqual(1, white.turns);

            stage.events.notify(new EndTurnRequestedEvent(Team.BLACK));
            Assert.AreEqual(0, black.turns);

            stage.events.notify(new EndTurnRequestedEvent(Team.WHITE));
            Assert.AreEqual(1, black.turns);
            Assert.AreEqual(TurnPhase.RESOLVING, white.last_turn.phase);
            Assert.IsFalse(white.last_turn.can_act(Team.WHITE));

            stage.events.notify(new EndTurnRequestedEvent(Team.WHITE));
            Assert.AreEqual(1, white.turns);
        }

        [Test]
        public void StageManager_EndsTheStageWhenAPlayerRunsOutOfHP()
        {
            var (stage, white, black, manager) = create_stage(black_hp: 1);
            Team? loser = null;
            manager.on_stage_ended += team => loser = team;
            stage.place("Pawn", 0, 5, Team.WHITE);

            manager.start_stage();
            stage.events.notify(new EndTurnRequestedEvent(Team.WHITE));

            Assert.AreEqual(Team.BLACK, loser);
            Assert.AreEqual(0, black.turns);
        }

        [Test]
        public void Spell_OnAnInvalidTargetIsNotConsumed()
        {
            var cards = new CardManager(new List<Card>());
            var stage = new TestStage(white_cards: cards);
            var human = new HumanPlayer(stage.white, cards, stage.system_manager, new SpellFactory(), stage.events);
            human.update(stage.stage_state, new TurnState(Team.WHITE, 1));
            SpellCard whirlwind = spell_card("WhirlwindSpell");
            cards.add_to_hand(whirlwind);

            Assert.IsFalse(human.use_spell(stage.board, new Vector2Int(1, 3), whirlwind));
            CollectionAssert.Contains(cards.hand, whirlwind);

            IEntity enemy = stage.place("Pawn", 1, 3, Team.BLACK);
            Assert.IsTrue(human.use_spell(stage.board, new Vector2Int(1, 3), whirlwind));
            CollectionAssert.DoesNotContain(cards.hand, whirlwind);
            Assert.AreEqual(new Vector2Int(1, 6), TestStage.pos(enemy));
        }

        [Test]
        public void Whirlwind_IsAForcedMoveThatIgnoresTheTargetsMoveEffects()
        {
            var cards = new CardManager(new List<Card>());
            var stage = new TestStage(white_cards: cards);
            var human = new HumanPlayer(stage.white, cards, stage.system_manager, new SpellFactory(), stage.events);
            human.update(stage.stage_state, new TurnState(Team.WHITE, 1));
            SpellCard whirlwind = spell_card("WhirlwindSpell");
            cards.add_to_hand(whirlwind);
            IEntity enemy = stage.place("Pawn", 1, 3, Team.BLACK, TestStage.effect<SleepEffect>());

            Assert.IsTrue(human.use_spell(stage.board, new Vector2Int(1, 3), whirlwind));
            stage.end_turn(Team.BLACK);

            // Still asleep: the knock-back did not consume the skipped move.
            Assert.AreEqual(new Vector2Int(1, 6), TestStage.pos(enemy));
        }

        [Test]
        public void ItemShop_RefusesPurchasesThePlayerCannotAfford()
        {
            var player = new Player(Team.WHITE, 5, 3);
            var inventory = new Inventory { balance = 10 };
            var shop = new ItemShop(player, inventory);
            IProduct heart = shop.get_products()[0];

            Assert.IsFalse(shop.buy(heart));
            Assert.AreEqual(10, inventory.balance);
            Assert.AreEqual(3, player.hp);

            inventory.balance = 100;
            Assert.IsTrue(shop.buy(heart));
            Assert.AreEqual(100 - heart.price, inventory.balance);
            Assert.AreEqual(4, player.hp);
        }

        [Test]
        public void CardShop_OffersEveryPieceAndOnlyPlayableCards()
        {
            PieceInfo pawn = TestStage.piece_info("Pawn");
            PieceInfo rook = TestStage.piece_info("Rook");
            PieceEffectInfo event_sleep = TestStage.effect<EventSleepEffect>();
            var placement = new PlacementSystem(new PieceEffectFactory(null));
            IBoard empty_board = new global::Board.Board();
            bool rook_offered = false;

            for (int i = 0; i < 20; i++)
            {
                var shop = new CardShop(new List<PieceInfo> { pawn, rook }, new Inventory(), new Deck());
                shop.init_products();
                foreach (PieceCard card in shop.cards.OfType<PieceCard>())
                {
                    rook_offered |= card.piece_info == rook;
                    CollectionAssert.DoesNotContain(card.piece_effects, event_sleep);
                    Assert.IsNotEmpty(placement.get_placable_pos(empty_board, Team.WHITE, card.piece_effects));
                }
            }

            // The last piece of the list used to be never offered.
            Assert.IsTrue(rook_offered);
        }

        [Test]
        public void Simulation_DoesNotChangeTheRealStage()
        {
            var stage = new TestStage().with_piece_loss_rule();
            IEntity attacker = stage.place("Pawn", 0, 2, Team.WHITE);
            IEntity shielded = stage.place("Pawn", 0, 3, Team.BLACK, TestStage.effect<ShieldEffect>());
            IEntity runner = stage.place("Pawn", 3, 5, Team.WHITE);

            var simulation = new StageSimulation(stage.stage_state, stage.rules.get_rules());
            simulation.resolve_turn(Team.WHITE);

            Assert.AreEqual(9, simulation.stage_state.get_player(Team.BLACK).hp);
            Assert.AreEqual(10, stage.black.hp);
            Assert.AreEqual(new Vector2Int(0, 2), TestStage.pos(attacker));
            Assert.AreEqual(new Vector2Int(3, 5), TestStage.pos(runner));
            Assert.AreEqual(1, shielded.get_component<Piece>().effects.Count);
        }

        [Test]
        public void AI_BlocksAPieceAboutToScore()
        {
            var pawn_card = new PieceCard(TestStage.piece_info("Pawn"), new List<PieceEffectInfo>());
            var ai_cards = new CardManager(new List<Card> { pawn_card });
            var stage = new TestStage(black_cards: ai_cards).with_piece_loss_rule();
            stage.place("Pawn", 1, 5, Team.WHITE);
            var ai = new AIPlayer(stage.black, ai_cards, stage.system_manager, new SpellFactory(), stage.events, stage.rules);

            ai.update(stage.stage_state, new TurnState(Team.BLACK, 1));

            // Any other square lets the white pawn reach the last rank next turn.
            Piece placed = stage.piece_at(1, 6);
            Assert.IsNotNull(placed);
            Assert.AreEqual(Team.BLACK, placed.team);
        }
    }
}
