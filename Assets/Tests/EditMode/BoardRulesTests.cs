using Board;
using NUnit.Framework;
using UnityEngine;


namespace ChessTests
{
    // Rule variants used by the design simulations (docs/design).
    public class BoardRulesTests
    {
        [Test]
        public void StraightWalls_SidewaysMoveIntoTheWall_GoesStraightWithoutFlipping()
        {
            var stage = new TestStage(rules: new BoardRules { wall = WallMode.STRAIGHT });
            IEntity bishop = stage.place("Bishop", 3, 0, Team.WHITE);

            stage.end_turn(Team.WHITE);

            Assert.AreEqual(new Vector2Int(3, 1), TestStage.pos(bishop));
            Assert.IsFalse(bishop.get_component<Piece>().is_flipped);
        }

        [Test]
        public void LaneMode_PiecesAdvanceStraight()
        {
            var stage = new TestStage(rules: new BoardRules { movement = MovementMode.LANE });
            IEntity bishop = stage.place("Bishop", 1, 0, Team.WHITE);
            IEntity knight = stage.place("Knight", 2, 0, Team.WHITE);
            IEntity rook = stage.place("Rook", 3, 0, Team.WHITE);

            stage.end_turn(Team.WHITE);

            Assert.AreEqual(new Vector2Int(1, 1), TestStage.pos(bishop));
            Assert.AreEqual(new Vector2Int(2, 1), TestStage.pos(knight));
            Assert.AreEqual(new Vector2Int(3, 2), TestStage.pos(rook));
        }

        [Test]
        public void LaneMode_BishopCapturesDiagonally()
        {
            var stage = new TestStage(rules: new BoardRules { movement = MovementMode.LANE });
            IEntity bishop = stage.place("Bishop", 1, 2, Team.WHITE);
            stage.place("Pawn", 0, 3, Team.BLACK);

            stage.end_turn(Team.WHITE);

            Assert.AreEqual(new Vector2Int(0, 3), TestStage.pos(bishop));
            Assert.AreEqual(Team.WHITE, stage.piece_at(0, 3).team);
        }

        [Test]
        public void LaneMode_PawnCapturesDiagonallyLikeChess()
        {
            var stage = new TestStage(rules: new BoardRules { movement = MovementMode.LANE });
            IEntity pawn = stage.place("Pawn", 1, 2, Team.WHITE);
            stage.place("Pawn", 2, 3, Team.BLACK);

            stage.end_turn(Team.WHITE);

            Assert.AreEqual(new Vector2Int(2, 3), TestStage.pos(pawn));
        }

        [Test]
        public void LaneMode_PredictionMatchesTheMove()
        {
            var stage = new TestStage(rules: new BoardRules { movement = MovementMode.LANE });
            IEntity knight = stage.place("Knight", 1, 1, Team.WHITE);
            stage.place("Pawn", 2, 3, Team.BLACK);

            Vector2Int predicted = stage.piece_system.predict_destination(stage.board, knight);
            stage.end_turn(Team.WHITE);

            Assert.AreEqual(new Vector2Int(2, 3), predicted);
            Assert.AreEqual(predicted, TestStage.pos(knight));
        }
    

        [Test]
        public void TradeCollisions_BothPiecesFall()
        {
            var stage = new TestStage(rules: new BoardRules { collision = CollisionMode.TRADE });
            stage.place("Pawn", 1, 2, Team.WHITE);
            stage.place("Pawn", 1, 3, Team.BLACK);

            stage.end_turn(Team.WHITE);

            Assert.IsNull(stage.piece_at(1, 2));
            Assert.IsNull(stage.piece_at(1, 3));
        }

        [Test]
        public void TradeCollisions_ABlockerStopsAPieceFromReachingTheBackRank()
        {
            var stage = new TestStage(rules: new BoardRules { collision = CollisionMode.TRADE });
            stage.place("Pawn", 2, 1, Team.BLACK);
            stage.place("Pawn", 2, 0, Team.WHITE);

            stage.end_turn(Team.BLACK);

            Assert.AreEqual(5, stage.white.hp);
            Assert.IsNull(stage.piece_at(2, 0));
        }

        [Test]
        public void FreshPiecesWait_APlacedPieceHoldsItsSquareUntilItsNextTurn()
        {
            var stage = new TestStage(rules: new BoardRules { fresh_pieces_wait = true });
            IEntity pawn = stage.place("Pawn", 1, 0, Team.WHITE);

            stage.end_turn(Team.WHITE);
            Assert.AreEqual(new Vector2Int(1, 0), TestStage.pos(pawn));

            stage.end_turn(Team.BLACK);
            stage.end_turn(Team.WHITE);
            Assert.AreEqual(new Vector2Int(1, 1), TestStage.pos(pawn));
        }
    }
}
