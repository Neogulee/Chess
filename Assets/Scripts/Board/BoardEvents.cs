using UnityEngine;


namespace Board
{
    public abstract class SquareEvent : IEventParam
    {
        public Vector2Int pos;
        public SquareEvent(Vector2Int pos) { this.pos = pos; }
    }

    public class SquareClickedEvent : SquareEvent
    {
        public SquareClickedEvent(Vector2Int pos) : base(pos) { }
    }

    public class SquareMouseEnteredEvent : SquareEvent
    {
        public SquareMouseEnteredEvent(Vector2Int pos) : base(pos) { }
    }

    public class SquareMouseExitedEvent : SquareEvent
    {
        public SquareMouseExitedEvent(Vector2Int pos) : base(pos) { }
    }

    public class PieceDestroyedEvent : IEventParam
    {
        public Piece piece;
        public PieceDestructionType destruction_type;
        public PieceDestroyedEvent(Piece piece, PieceDestructionType destruction_type)
        {
            this.piece = piece;
            this.destruction_type = destruction_type;
        }
    }
}