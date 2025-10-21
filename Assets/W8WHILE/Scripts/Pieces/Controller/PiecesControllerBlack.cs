using UnityEngine;

public class PiecesControllerBlack : PiecesController
{
    override protected bool PawnMove(Vector2 current, Vector2 next)
    {
        return (next - current == new Vector2(0, -1));
    }

    override protected bool PawnTake(Vector2 current, Vector2 next)
    {
        return (next - current == new Vector2(1, -1) || next - current == new Vector2(-1, -1));
    }

    override public bool TryMove(Vector2 next)
    {
        if (LastPosition == null)
            return false;
        if (networcController.CurrentMove.Value != PiecesColor.Black)
            return false;
        foreach (byte byteType in _piecesStats.AllTypes)
        {
            PiecesType type = (PiecesType)byteType;
            if (PiecesMover(type, LastPosition.IdPosition, next))
                return true;
        }
        return false;
    }

    override public void TryTakePieces(Vector2 next, PiecesTrigger pieces)
    {
        if (LastPosition == null)
            return;
        if (networcController.CurrentMove.Value != PiecesColor.Black)
            return;
        foreach (byte bytePieces in _piecesStats.AllTypes)
        {
            PiecesType type = (PiecesType)bytePieces;
            if (PiecesTake(type, LastPosition.IdPosition, next))
            {
                TakeEnemyPieces(Board.AllPositionFinder(next), pieces);
                break;
            }
        }
    }
}
