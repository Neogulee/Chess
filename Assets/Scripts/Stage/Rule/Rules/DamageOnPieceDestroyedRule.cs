using Board;


// The owner of a destroyed piece takes damage. Not part of the random rule pool.
public class DamageOnPieceDestroyedRule : StageRule
{
    public override void init(IStageState stage_state, Team target_team)
    {
        base.init(stage_state, target_team);
        stage_state.events.register<PieceDestroyedEvent>(on_piece_destroyed);
    }

    private void on_piece_destroyed(PieceDestroyedEvent param)
    {
        Team team = param.piece.team;
        if (target_team.HasFlag(team) && param.destruction_type == PieceDestructionType.DEFAULT)
            stage_state.get_player(team)?.take_damage(1);
    }
}
