using System;
using System.Collections.Generic;
using Board.PieceEffect;
using UnityEngine;


namespace Board
{
    [Flags]
    public enum Team
    {
        NONE = 0,
        WHITE = 1,
        BLACK = 2,
        ALL = 3,
    }


    public static class TeamExtensions
    {
        public static Team get_opponent(this Team team)
        {
            return (Team.WHITE | Team.BLACK) ^ team;
        }

        public static bool is_single(this Team team)
        {
            return team != Team.NONE && (team & (team - 1)) == 0;
        }

        public static IEnumerable<Team> split_flags(this Team team)
        {
            for (int val = (int)team; val != 0; val &= val - 1)
                yield return (Team)(val & -val);
        }
    }


    public class Piece : IComponent
    {
        public PieceInfo info;
        public Team team;
        public Team target_team;
        public List<IPieceEffect> effects = new();

        public bool is_destroyed = false;
        public bool is_flipped = false;
        // True until the end of its owner's first turn on the board (see BoardRules.fresh_pieces_wait).
        public bool is_fresh = true;

        // Deep copy whose effects are bound to another system manager (used for simulations).
        public Piece clone(ISystemManager system_manager)
        {
            Piece piece = new() {
                info = info,
                team = team,
                target_team = target_team,
                is_destroyed = is_destroyed,
                is_flipped = is_flipped,
                is_fresh = is_fresh,
            };
            foreach (IPieceEffect effect in effects)
                piece.effects.Add(effect.clone(system_manager));
            return piece;
        }
    }
}
