using System.Collections.Generic;
using System.Threading.Tasks;
using Board;
using TMPro;
using UnityEngine;
using UnityEngine.VFX;


public class PieceEffectViewManager : ComponentViewManager<PieceEffectSystem, Piece, PieceView>
{
    public override void bind(PieceEffectSystem system)
    {
        system.on_effect_updated += on_effect_updated;
    }

    public override void unbind(PieceEffectSystem system)
    {
        system.on_effect_updated -= on_effect_updated;
    }

    public override void on_view_found(Piece component, PieceView view)
    {
        view.init(component);
    }

    private void on_effect_updated(Piece piece)
    {
        PieceView view = find_view(piece);
        if (view != null)
            view.on_effect_updated();
    }
}
