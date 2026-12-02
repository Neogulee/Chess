using System.Collections.Generic;
using System.Linq;
using Board;
using Board.PieceEffect;
using NUnit.Framework;
using UnityEngine;


namespace ChessTests
{
    public class PieceRulesTests
    {
        [Test]
        public void Pawns_MoveOneRankTowardsTheOpponent()
        {
            var stage = new TestStage();
            IEntity white = stage.place("Pawn", 1, 0, Team.WHITE);
            IEntity black = stage.place("Pawn", 2, 6, Team.BLACK);

            stage.end_turn(Team.WHITE);
            stage.end_turn(Team.BLACK);

            Assert.AreEqual(new Vector2Int(1, 1), TestStage.pos(white));
            Assert.AreEqual(new Vector2Int(2, 5), TestStage.pos(black));
        }

        [Test]
        public void Rook_MovesTwoRanks()
        {
            var stage = new TestStage();
            IEntity rook = stage.place("Rook", 0, 0, Team.WHITE);

            stage.end_turn(Team.WHITE);

            Assert.AreEqual(new Vector2Int(0, 2), TestStage.pos(rook));
        }

        [Test]
        public void Bishop_BouncesOffTheEdgesAndKeepsItsNewDirection()
        {
            var stage = new TestStage();
            IEntity bishop = stage.place("Bishop", 3, 0, Team.WHITE);
            Piece piece = bishop.get_component<Piece>();

            stage.end_turn(Team.WHITE);
            Assert.AreEqual(new Vector2Int(2, 1), TestStage.pos(bishop));
            Assert.IsTrue(piece.is_flipped);

            stage.end_turn(Team.WHITE);
            stage.end_turn(Team.WHITE);
            Assert.AreEqual(new Vector2Int(0, 3), TestStage.pos(bishop));

            stage.end_turn(Team.WHITE);
            Assert.AreEqual(new Vector2Int(1, 4), TestStage.pos(bishop));
            Assert.IsFalse(piece.is_flipped);
        }

        [Test]
        public void ReachingTheLastRank_DamagesTheOpponentAndRemovesThePiece()
        {
            var stage = new TestStage();
            IEntity pawn = stage.place("Pawn", 0, 5, Team.WHITE);

            stage.end_turn(Team.WHITE);

            Assert.AreEqual(9, stage.black.hp);
            Assert.IsTrue(pawn.get_component<Piece>().is_destroyed);
            Assert.IsEmpty(stage.board.get_entities());
        }

        [Test]
        public void Knight_NextToTheLastRank_StillReachesIt()
        {
            var stage = new TestStage();
            stage.place("Knight", 0, 5, Team.WHITE);

            stage.end_turn(Team.WHITE);

            Assert.AreEqual(9, stage.black.hp);
        }

        [Test]
        public void DoubleDamage_DealsOneMoreDamageOnReaching()
        {
            var stage = new TestStage();
            stage.place("Pawn", 0, 5, Team.WHITE, TestStage.effect<DoubleDamageEffect>());

            stage.end_turn(Team.WHITE);

            Assert.AreEqual(8, stage.black.hp);
        }

        [Test]
        public void Attack_DestroysTheEnemyAndTakesItsSquare()
        {
            var stage = new TestStage().with_piece_loss_rule();
            IEntity white = stage.place("Pawn", 0, 2, Team.WHITE);
            stage.place("Pawn", 0, 3, Team.BLACK);

            stage.end_turn(Team.WHITE);

            Assert.AreEqual(new Vector2Int(0, 3), TestStage.pos(white));
            Assert.AreEqual(1, stage.board.get_entities().Count());
            // DamageOnPieceDestroyedRule, through the stage events.
            Assert.AreEqual(9, stage.black.hp);
        }

        [Test]
        public void BlockedByAnAlly_ThePieceStays()
        {
            var stage = new TestStage();
            IEntity back = stage.place("Pawn", 0, 2, Team.WHITE);
            IEntity front = stage.place("Pawn", 0, 3, Team.WHITE, TestStage.effect<SleepEffect>());

            stage.end_turn(Team.WHITE);

            Assert.AreEqual(new Vector2Int(0, 2), TestStage.pos(back));
            Assert.AreEqual(new Vector2Int(0, 3), TestStage.pos(front));
        }

        [Test]
        public void Placement_HandlerOrderDoesNotMatter()
        {
            var stage = new TestStage();
            var placement = stage.system_manager.get_system<PlacementSystem>();
            var light = TestStage.effect<LightSquaredEffect>();
            var advanced = TestStage.effect<AdvancedDevelopmentEffect>();
            var expected = new[] { new Vector2Int(1, 0), new Vector2Int(3, 0), new Vector2Int(0, 1), new Vector2Int(2, 1) };

            var a = placement.get_placable_pos(stage.board, Team.WHITE, new List<PieceEffectInfo> { light, advanced });
            var b = placement.get_placable_pos(stage.board, Team.WHITE, new List<PieceEffectInfo> { advanced, light });

            CollectionAssert.AreEquivalent(expected, a);
            CollectionAssert.AreEquivalent(expected, b);
        }
    }
}
