using System;
using System.Collections.Generic;
using Board.PieceEffect;
using UnityEngine;
using Utils;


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
    }
}
