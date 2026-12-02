using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace Board
{
    [Flags]
    public enum Axis
    {
        X = 1,
        Y = 2,
        XY = X | Y
    }


    public interface IBoard
    {
        public int width { get; }
        public int height { get; }
        public BoardRules rules { get; }
        public void add(IEntity target);
        public void remove(IEntity target);
        public IEntity get_entity(Vector2Int pos);
        public IEnumerable<IEntity> get_entities();
        public IEnumerable<IEntity> get_entities<T>() where T : IComponent;
        public int get_back_rank(Team team);
        public int get_dir(Team team);
        public bool is_back_rank(Team team, int y);
        public bool is_out_of_range(Vector2Int pos, Axis axis=Axis.XY);
        public bool is_available_pos(Vector2Int pos);
    }


    public class Board : IBoard
    {
        public const int DEFAULT_WIDTH = 4, DEFAULT_HEIGHT = 7;

        public int width { get; }
        public int height { get; }
        public BoardRules rules { get; }
        private readonly List<IEntity> entities = new();

        public Board(int width = DEFAULT_WIDTH, int height = DEFAULT_HEIGHT, BoardRules rules = null)
        {
            if (width <= 0 || height <= 1)
                throw new ArgumentOutOfRangeException(nameof(width), "The board is too small.");

            this.width = width;
            this.height = height;
            this.rules = rules ?? BoardRules.standard;
        }

        public void add(IEntity target)
        {
            if (!entities.Contains(target))
                entities.Add(target);
        }

        public void remove(IEntity target)
        {
            entities.Remove(target);
        }

        public IEntity get_entity(Vector2Int pos)
        {
            foreach (IEntity t in entities)
                if (t.transform.pos == pos)
                    return t;
            return null;
        }

        public IEnumerable<IEntity> get_entities()
        {
            return entities;
        }

        public IEnumerable<IEntity> get_entities<T>() where T : IComponent
        {
            return entities.Where(x => x.get_component<T>() is not null);
        }
    
        public int get_back_rank(Team team)
        {
            return team == Team.WHITE ? 0 : height - 1;
        }

        public int get_dir(Team team)
        {
            return team == Team.WHITE ? 1 : -1;
        }

        public bool is_back_rank(Team team, int y)
        {
            return y == get_back_rank(team);
        }

        public bool is_out_of_range(Vector2Int pos, Axis axis=Axis.XY)
        {
            bool ret = false;
            if (axis.HasFlag(Axis.X))
                ret |= pos.x < 0 || pos.x >= width;
            if (axis.HasFlag(Axis.Y))
                ret |= pos.y < 0 || pos.y >= height;
            return ret;
        }
    
        public bool is_available_pos(Vector2Int pos)
        {
            return !is_out_of_range(pos) && get_entity(pos) == null;
        }
    }
}
