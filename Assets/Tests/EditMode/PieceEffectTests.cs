using System.Linq;
using Board;
using Board.PieceEffect;
using NUnit.Framework;
using UnityEngine;


namespace ChessTests
{
    public class PieceEffectTests
    {
        [Test]
        public void Shield_BlocksTheFirstHitAndDisappears()
        {
            var stage = new TestStage();
            IEntity white = stage.place("Pawn", 0, 2, Team.WHITE);
            IEntity black = stage.place("Pawn", 0, 3, Team.BLACK, TestStage.effect<ShieldEffect>());

            stage.end_turn(Team.WHITE);

            Assert.AreEqual(new Vector2Int(0, 2), TestStage.pos(white));
            Assert.IsFalse(black.get_component<Piece>().is_destroyed);
            Assert.IsEmpty(black.get_component<Piece>().effects);
        }

        [Test]
        public void Bomb_DestroysItsAttacker()
        {
            var stage = new TestStage();
            stage.place("Pawn", 0, 2, Team.WHITE);
            stage.place("Pawn", 0, 3, Team.BLACK, TestStage.effect<BombEffect>());

            stage.end_turn(Team.WHITE);

            Assert.IsEmpty(stage.board.get_entities());
        }

        [Test]
        public void TwoBombs_DestroyEachOtherOnce()
        {
            // Used to recurse forever (stack overflow).
            var stage = new TestStage().with_piece_loss_rule();
            stage.place("Pawn", 0, 2, Team.WHITE, TestStage.effect<BombEffect>());
            stage.place("Pawn", 0, 3, Team.BLACK, TestStage.effect<BombEffect>());

            stage.end_turn(Team.WHITE);

            Assert.IsEmpty(stage.board.get_entities());
            Assert.AreEqual(9, stage.black.hp);
        }

        [Test]
        public void Sleep_SkipsTheFirstMoveOnly()
        {
            var stage = new TestStage();
            IEntity pawn = stage.place("Pawn", 0, 0, Team.WHITE, TestStage.effect<SleepEffect>());

            stage.end_turn(Team.WHITE);
            Assert.AreEqual(new Vector2Int(0, 0), TestStage.pos(pawn));

            stage.end_turn(Team.WHITE);
            Assert.AreEqual(new Vector2Int(0, 1), TestStage.pos(pawn));
        }

        [Test]
        public void Charge_MovesTwiceOnTheFirstMove()
        {
            var stage = new TestStage();
            IEntity pawn = stage.place("Pawn", 0, 0, Team.WHITE, TestStage.effect<ChargeEffect>());

            stage.end_turn(Team.WHITE);
            Assert.AreEqual(new Vector2Int(0, 2), TestStage.pos(pawn));

            stage.end_turn(Team.WHITE);
            Assert.AreEqual(new Vector2Int(0, 3), TestStage.pos(pawn));
        }

        [Test]
        public void SleepAndCharge_ResolveTheSameWayInAnyOrder()
        {
            var stage = new TestStage();
            var sleep = TestStage.effect<SleepEffect>();
            var charge = TestStage.effect<ChargeEffect>();
            IEntity a = stage.place("Pawn", 0, 0, Team.WHITE, sleep, charge);
            IEntity b = stage.place("Pawn", 2, 0, Team.WHITE, charge, sleep);

            stage.end_turn(Team.WHITE);
            Assert.AreEqual(new Vector2Int(0, 0), TestStage.pos(a));
            Assert.AreEqual(new Vector2Int(2, 0), TestStage.pos(b));

            stage.end_turn(Team.WHITE);
            Assert.AreEqual(new Vector2Int(0, 2), TestStage.pos(a));
            Assert.AreEqual(new Vector2Int(2, 2), TestStage.pos(b));
        }

        [Test]
        public void Slow_SkipsEveryOtherMove()
        {
            var stage = new TestStage();
            IEntity pawn = stage.place("Pawn", 0, 0, Team.WHITE, TestStage.effect<SlowEffect>());

            stage.end_turn(Team.WHITE);
            Assert.AreEqual(new Vector2Int(0, 1), TestStage.pos(pawn));
            stage.end_turn(Team.WHITE);
            Assert.AreEqual(new Vector2Int(0, 1), TestStage.pos(pawn));
            stage.end_turn(Team.WHITE);
            Assert.AreEqual(new Vector2Int(0, 2), TestStage.pos(pawn));
        }

        [Test]
        public void Lance_MovesAgainAfterAKill()
        {
            var stage = new TestStage();
            IEntity lance = stage.place("Pawn", 0, 2, Team.WHITE, TestStage.effect<LanceEffect>());
            stage.place("Pawn", 0, 3, Team.BLACK);

            stage.end_turn(Team.WHITE);

            Assert.AreEqual(new Vector2Int(0, 4), TestStage.pos(lance));
        }

        [Test]
        public void Broadsword_AlsoHitsBothSidesOfTheTarget()
        {
            var stage = new TestStage();
            IEntity sword = stage.place("Pawn", 1, 2, Team.WHITE, TestStage.effect<BroadswordEffect>());
            stage.place("Pawn", 0, 3, Team.BLACK);
            stage.place("Pawn", 1, 3, Team.BLACK);
            stage.place("Pawn", 2, 3, Team.BLACK);

            stage.end_turn(Team.WHITE);

            Assert.AreEqual(new Vector2Int(1, 3), TestStage.pos(sword));
            Assert.AreEqual(1, stage.board.get_entities().Count());
        }

        [Test]
        public void Broadsword_DoesNotTriggerWhenBumpingIntoAnAlly()
        {
            var stage = new TestStage();
            stage.place("Pawn", 1, 2, Team.WHITE, TestStage.effect<BroadswordEffect>());
            stage.place("Pawn", 1, 3, Team.WHITE, TestStage.effect<SleepEffect>());
            IEntity enemy = stage.place("Pawn", 0, 3, Team.BLACK);

            stage.end_turn(Team.WHITE);

            Assert.IsFalse(enemy.get_component<Piece>().is_destroyed);
        }

        [Test]
        public void Berserk_RemovalRestoresTheOriginalTargets()
        {
            var stage = new TestStage();
            IEntity entity = stage.place("Pawn", 0, 0, Team.WHITE, TestStage.effect<BerserkEffect>());
            Piece piece = entity.get_component<Piece>();
            Assert.AreEqual(Team.ALL, piece.target_team);

            var effect_system = stage.system_manager.get_system<PieceEffectSystem>();
            effect_system.remove_effect(new PieceContext(entity, stage.stage_state, null), piece.effects.Single());

            Assert.AreEqual(Team.BLACK, piece.target_team);
        }

        [Test]
        public void Teleport_WrapsAroundAndThePredictionStaysOnTheBoard()
        {
            var stage = new TestStage();
            IEntity bishop = stage.place("Bishop", 3, 0, Team.WHITE, TestStage.effect<TeleportEffect>());

            Vector2Int predicted = stage.piece_system.predict_destination(stage.board, bishop);
            stage.end_turn(Team.WHITE);

            Assert.AreEqual(new Vector2Int(0, 1), predicted);
            Assert.AreEqual(predicted, TestStage.pos(bishop));
        }

        [Test]
        public void Prediction_FollowsMoveEffectsWithoutConsumingThem()
        {
            var stage = new TestStage();
            IEntity sleeper = stage.place("Pawn", 0, 0, Team.WHITE, TestStage.effect<SleepEffect>());
            IEntity charger = stage.place("Pawn", 2, 0, Team.WHITE, TestStage.effect<ChargeEffect>());

            Assert.AreEqual(new Vector2Int(0, 0), stage.piece_system.predict_destination(stage.board, sleeper));
            Assert.AreEqual(new Vector2Int(0, 0), stage.piece_system.predict_destination(stage.board, sleeper));
            Assert.AreEqual(new Vector2Int(2, 2), stage.piece_system.predict_destination(stage.board, charger));

            stage.end_turn(Team.WHITE);

            Assert.AreEqual(new Vector2Int(0, 0), TestStage.pos(sleeper));
            Assert.AreEqual(new Vector2Int(2, 2), TestStage.pos(charger));
            Assert.AreEqual(new Vector2Int(0, 1), stage.piece_system.predict_destination(stage.board, sleeper));
        }
    }
}
