using UnityEngine;
using System.Collections.Generic;

public class PiecesManager : MonoBehaviour
{
    [SerializeField] private List<PiecesScriptibliObj> _allPieces = new List<PiecesScriptibliObj>();
    public List<PiecesScriptibliObj> AllPices => _allPieces;



    public PiecesScriptibliObj GetPiecesByType(PiecesType piecesType, PiecesColor piecesColor)
    {
        foreach (PiecesScriptibliObj pieces in _allPieces)
        {
            if (pieces.StartColor == piecesColor)
                if (pieces.StartType == piecesType)
                    return pieces;
        }
        return null;
    }
}
