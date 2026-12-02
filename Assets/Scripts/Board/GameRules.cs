namespace Board
{
    // The rules the game is played with. Chosen from simulated rule variants: see docs/design/cycles.md.
    // Board/BoardRules defaults keep the original rules, which the older tests are written against.
    public static class GameRules
    {
        public const int BOARD_WIDTH = 5, BOARD_HEIGHT = 5;

        // Destroying a piece does not cost its owner HP: only pieces reaching the back rank do.
        public static readonly bool PIECE_LOSS_COSTS_HP = false;

        public static BoardRules board_rules => new() {
            collision = CollisionMode.TRADE,
        };

        public static IBoard create_board()
        {
            return new Board(BOARD_WIDTH, BOARD_HEIGHT, board_rules);
        }
    }
}
