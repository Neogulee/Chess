using System.Linq;
using Board;
using NUnit.Framework;
using UnityEngine;


namespace ChessTests
{
    public class TurnPreviewTests
    {
        [Test]
        public void Forecast_IncludesTheMoveOrder()
        {
            var stage = new TestStage();
            IEntity back = stage.place("Pawn", 1, 0, Team.WHITE);
            stage.place("Pawn", 1, 1, Team.WHITE);

            // A single-piece prediction thinks the back pawn is blocked by the front one...
            Assert.AreEqual(new Vector2Int(1, 0), stage.piece_system.predict_destination(stage.board, back));

            // ...but the front pawn moves first, so the back one follows it.
            PieceForecast forecast = TurnPreview.forecast(stage.stage_state, stage.rules.get_rules(), Team.WHITE)
                    .Single(f => f.entity == back);
            Assert.AreEqual(new Vector2Int(1, 1), forecast.to);
            Assert.IsFalse(forecast.destroyed);
        }

        [Test]
        public void Forecast_ShowsTheOpponentsReplyAndDoesNotChangeTheStage()
        {
            var stage = new TestStage(rules: new BoardRules { collision = CollisionMode.TRADE });
            stage.place("Pawn", 2, 2, Team.WHITE);
            IEntity enemy = stage.place("Pawn", 2, 4, Team.BLACK);

            var forecasts = TurnPreview.forecast(stage.stage_state, stage.rules.get_rules(), Team.WHITE);

            PieceForecast reply = forecasts.Single(f => f.entity == enemy);
            Assert.IsTrue(reply.destroyed, "The enemy pawn runs into the white pawn and both fall.");
            Assert.AreEqual(new Vector2Int(2, 3), reply.to);
            Assert.AreEqual(new Vector2Int(2, 4), TestStage.pos(enemy), "The real stage is untouched.");
        }

        [Test]
        public void Forecast_WithACandidate_PreviewsThePlacement()
        {
            var stage = new TestStage(rules: new BoardRules { collision = CollisionMode.TRADE });
            stage.place("Pawn", 2, 1, Team.BLACK);
            PieceCard pawn = new(TestStage.piece_info("Pawn"), new System.Collections.Generic.List<Board.PieceEffect.PieceEffectInfo>());

            var forecasts = TurnPreview.forecast(stage.stage_state, stage.rules.get_rules(), Team.WHITE, pawn, new Vector2Int(2, 0));

            PieceForecast placed = forecasts.Single(f => f.entity == null);
            Assert.AreEqual(new Vector2Int(2, 0), placed.from);
            Assert.IsTrue(placed.destroyed, "The placed pawn trades with the enemy pawn in front of it.");
            Assert.IsNull(stage.piece_at(2, 0), "Nothing is placed on the real board.");
        }
    }
}
