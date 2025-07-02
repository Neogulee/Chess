using Board;


public class DamageOnPieceDestroyedRule : StageRule
{
    public override void init(IStageState stage_state, Team target_team)
    {
        base.init(stage_state, target_team);
        
        StageLocator.event_manager.register<PieceDestroyedEvent>(on_piece_destroyed);
    }

    private void on_piece_destroyed(PieceDestroyedEvent param)
    {
        Team team = param.piece.team;
        IPlayer player = stage_state.get_player(team);
        if (target_team.HasFlag(team) && param.destruction_type == PieceDestructionType.DEFAULT)
            player?.take_damage(1);
    }
}