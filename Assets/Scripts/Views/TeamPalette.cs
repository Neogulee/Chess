using Board;
using UnityEngine;


// Team colors shared by every view: pieces, arrows, HP and turn indicators.
public static class TeamPalette
{
    public static readonly Color player = new Color32(0x3D, 0x7B, 0xEA, 0xFF);
    public static readonly Color enemy = new Color32(0xE3, 0x6B, 0x3D, 0xFF);
    public static readonly Color player_token = new Color32(0xE4, 0xEC, 0xF7, 0xFF);
    public static readonly Color enemy_token = new Color32(0xF4, 0xE4, 0xDC, 0xFF);

    public static Color of(Team team)
    {
        return team == Team.BLACK ? enemy : player;
    }

    public static Color token_of(Team team)
    {
        return team == Team.BLACK ? enemy_token : player_token;
    }

    public static Color with_alpha(Color color, float alpha)
    {
        color.a = alpha;
        return color;
    }
}
