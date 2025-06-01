using System;
using System.Collections.Generic;
using Board;
using UnityEngine;


public interface IStageState
{
    public IBoard board { get; }
    public IPlayer get_player(Team team);
    public ICardManager get_card_manager(Team team);
}


public class StageState : IStageState
{
    Dictionary<Team, IPlayer> players;
    Dictionary<Team, ICardManager> card_managers;
    public IBoard board { get; }
    public static ICardManager card_manager;

    public StageState(IBoard board, Dictionary<Team, IPlayer> players, Dictionary<Team, ICardManager> card_managers)
    {
        this.board = board;
        this.players = players;
        this.card_managers = card_managers;
    }

    public IPlayer get_player(Team team)
    {
        return players[team];
    }
    
    public ICardManager get_card_manager(Team team)
    {
        return card_managers[team];
    }
}
