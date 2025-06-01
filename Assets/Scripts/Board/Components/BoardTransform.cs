using System;
using System.Collections.Generic;
using UnityEngine;


namespace Board
{
    public class BoardTransform : IComponent
    {
        public Vector2Int pos;
        public IMoveStrategy move_strategy = new DefaultMoveStrategy();
    }
}
