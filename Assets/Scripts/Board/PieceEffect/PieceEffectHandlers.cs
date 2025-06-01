using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace Board.PieceEffect
{
    public interface IPieceEffectHandler : IHandler{ }

    public interface IAppliedHandler : IPieceEffectHandler
    { 
        public void on_applied(PieceContext context);
    }

    public interface IRemovedHandler : IPieceEffectHandler
    { 
        public void on_removed(PieceContext context);
    }
}