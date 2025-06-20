public class Heart : Product
{
    public Heart() : base("체력", 50) { }

    public override bool check(IPlayer player)
    {
        return player.hp < player.max_hp;
    }

    public override bool use(IPlayer player)
    {
        if (!check(player))
            return false;

        player.heal(1);
        return true;
    }
}