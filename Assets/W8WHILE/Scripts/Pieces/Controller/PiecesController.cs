using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Video;

public class PiecesController: MonoBehaviour
{
    protected PiecesStats _piecesStats;
    private PiecesTrigger _selectPiecesTrigger;
    public PiecesTrigger SelectPiecesTrigger => _selectPiecesTrigger;
    protected PositionTrigger LastPosition;

    public NetWorkController networcController;
    public PiecesColor OwnerColor;

    [SerializeField] private PlayerController playerController;
    private void Start()
    {
        networcController = GetComponent<NetWorkController>();
    }

    public void ChangeSelectedPieces(PiecesTrigger pieces, PositionTrigger position)
    {
        _selectPiecesTrigger = pieces;
        _piecesStats = pieces.GetComponent<PiecesStats>();
        if (networcController.CurrentMove.Value != _piecesStats.Color.Value)
            return;
        LastPosition = position;
    }


    virtual public bool TryMove(Vector2 next)
    {
        if (LastPosition == null)
            return false;
        foreach (byte byteType in _piecesStats.AllTypes)
        {
            PiecesType type = (PiecesType)byteType;
            if (PiecesMover(type, LastPosition.IdPosition, next))
                return true;
        }
        return false;

    }

    public void AfterMove(PositionTrigger trigger)
    {
        LastPosition.MovePieces();
        _selectPiecesTrigger.MoveRpc(trigger.IdPosition);
        EndMove();
    }

    public void EndMove()
    {
        _selectPiecesTrigger = null;
        LastPosition = null;
        networcController.PieceMoveRpc();
    }

    virtual public void TryTakePieces(Vector2 next, PiecesTrigger pieces)
    {
        if (LastPosition == null)
            return;
        foreach (byte bytePieces in _piecesStats.AllTypes)
        {
            PiecesType type = (PiecesType)bytePieces;
            if (PiecesTake(type, LastPosition.IdPosition, next))
                TakeEnemyPieces(Board.AllPositionFinder(next), pieces);
        }
    }

    virtual public void TakeEnemyPieces(PositionTrigger pos, PiecesTrigger pieces)
    {
        playerController.GetYourPlayer().GoldChangeRpc(pieces.GetComponent<PiecesStats>().RewardGold.Value);
        pieces.DestroyObjectRpc();
        pos.SetPieces(_selectPiecesTrigger, true, true);
        AfterMove(pos);
    }



    //------------------------------------------------------------------------------------ PIECES MOVE ------------------------------------------------------------------
    protected bool PiecesMover(PiecesType type, Vector2 current, Vector2 next)
    {
        switch (type)
        {
            case PiecesType.King:
                return KingMove(current, next);
            case PiecesType.Queen:
                return QueenMove(current, next);
            case PiecesType.Bishop:
                return BishopMove(current, next);
            case PiecesType.Knihgt:
                return KnightMove(current, next);
            case PiecesType.Rook:
                return RookMove(current, next);
            case PiecesType.Pawn:
                return PawnMove(current, next);
            default: return false;
        }
    }


    virtual protected bool KingMove(Vector2 current, Vector2 next)
    {
        Vector2 dist = next - current;
        return (Mathf.Abs(dist.x) <= 1 && Mathf.Abs(dist.y) <= 1);
    }
    virtual protected bool QueenMove(Vector2 current, Vector2 next)
    {
        Vector2 dist = next - current;
        if (!(Mathf.Abs(dist.x) == Mathf.Abs(dist.y) || (current.x == next.x || current.y == next.y)))
            return false;
        List<Vector2> road = new List<Vector2>();
        if ((Mathf.Abs(dist.x) == Mathf.Abs(dist.y))){
            for (int i = 1; i <= Mathf.Abs(next.x - current.x); i++)
            {
                Vector2 lerp = Vector2.Lerp(current, next, i / Mathf.Abs(next.x - current.x));
                road.Add(lerp);
            }
            return CheckPiecesOnRoad(road);
        }
        if ((current.x == next.x || current.y == next.y))
        {
            for (int i = 1; i <= (next - current).magnitude; i++)
            {
                Vector2 lerp = Vector2.Lerp(current, next, i / ((next - current).magnitude));
                road.Add(lerp);
            }
            return CheckPiecesOnRoad(road);
        }
        return false;
    }
    virtual protected bool BishopMove(Vector2 current, Vector2 next)
    {
        Vector2 dist = next - current;
        if (!(Mathf.Abs(dist.x) == Mathf.Abs(dist.y)))
            return false;
        List<Vector2> road = new List<Vector2>();
        for (int i = 1; i <= Mathf.Abs(next.x - current.x); i++)
        {
            Vector2 lerp = Vector2.Lerp(current, next, i / Mathf.Abs(next.x - current.x));
            road.Add(lerp);
        }
        return CheckPiecesOnRoad(road);
    }
    virtual protected bool KnightMove(Vector2 current, Vector2 next)
    {
        Vector2 dist = next - current;
        return (Mathf.Abs(dist.x) == 1 && Mathf.Abs(dist.y) == 2 || (Mathf.Abs(dist.x) == 2 && Mathf.Abs(dist.y) == 1));
    }
    virtual protected bool RookMove(Vector2 current, Vector2 next)
    {
        if (!(current.x == next.x || current.y == next.y))
            return false;
        List<Vector2> road = new List<Vector2>();
        for (int i = 1; i <= (next - current).magnitude; i++)
        {
            Vector2 lerp = Vector2.Lerp(current, next, i / ((next - current).magnitude));
            road.Add(lerp);
        }
        return CheckPiecesOnRoad(road);
    }

    virtual protected bool PawnMove(Vector2 current, Vector2 next)
    {
        return false;
    }


    virtual protected bool CheckPiecesOnRoad(List<Vector2> road)
    {
        foreach (Vector2 position in road)
        {
            if (!Board.AllPositionFinder(position).IsEmpty.Value)
                return false;
        }
        return true;
    }


    //------------------------------------------------------------------------------------ PIECES TAKE ------------------------------------------------------------------
    protected bool PiecesTake(PiecesType type, Vector2 current, Vector2 next)
    {
        switch (type)
        {
            case PiecesType.King:
                return KingTake(current, next);
            case PiecesType.Queen:
                return QueenTake(current, next);
            case PiecesType.Bishop:
                return BishopTake(current, next);
            case PiecesType.Knihgt:
                return KnightTake(current, next);
            case PiecesType.Rook:
                return RookTake(current, next);
            case PiecesType.Pawn:
                return PawnTake(current, next);
            default: return false;
        }
    }


    virtual protected bool KingTake(Vector2 current, Vector2 next)
    {
        return KingMove(current, next);
    }

    virtual protected bool QueenTake(Vector2 current, Vector2 next)
    {
        Vector2 dist = next - current;
        if (!(Mathf.Abs(dist.x) == Mathf.Abs(dist.y) || (current.x == next.x || current.y == next.y)))
            return false;
        List<Vector2> road = new List<Vector2>();
        if ((Mathf.Abs(dist.x) == Mathf.Abs(dist.y)))
        {
            for (int i = 1; i <= Mathf.Abs(next.x - current.x); i++)
            {
                Vector2 lerp = Vector2.Lerp(current, next, i / Mathf.Abs(next.x - current.x));
                road.Add(lerp);
            }
            if (FirstPiecesOnRoad(road) == Board.AllPositionFinder(next))
                return true;
            return false;
        }
        if ((current.x == next.x || current.y == next.y))
        {
            for (int i = 1; i <= (next - current).magnitude; i++)
            {
                Vector2 lerp = Vector2.Lerp(current, next, i / ((next - current).magnitude));
                road.Add(lerp);
            }
            if (FirstPiecesOnRoad(road) == Board.AllPositionFinder(next))
                return true;
            return false;
        }
        return false;
    }

    virtual protected bool BishopTake(Vector2 current, Vector2 next)
    {
        Vector2 dist = next - current;
        if (!(Mathf.Abs(dist.x) == Mathf.Abs(dist.y)))
            return false;
        List<Vector2> road = new List<Vector2>();
        for (int i = 1; i <= Mathf.Abs(next.x - current.x); i++)
        {
            Vector2 lerp = Vector2.Lerp(current, next, i / Mathf.Abs(next.x - current.x));
            road.Add(lerp);
        }
        if (FirstPiecesOnRoad(road) == Board.AllPositionFinder(next))
            return true;
        return false;
    }

    virtual protected bool KnightTake(Vector2 current, Vector2 next)
    {
        return KnightMove(current, next);
    }

    virtual protected bool RookTake(Vector2 current, Vector2 next)
    {
        if (!(current.x == next.x || current.y == next.y))
            return false;
        List<Vector2> road = new List<Vector2>();
        for (int i = 1; i <= (next - current).magnitude; i++)
        {
            Vector2 lerp = Vector2.Lerp(current, next, i / ((next - current).magnitude));
            road.Add(lerp);
        }
        if (FirstPiecesOnRoad(road) == Board.AllPositionFinder(next))
            return true;
        return false;
    }

    virtual protected bool PawnTake(Vector2 current, Vector2 next)
    {
        return (next - current == new Vector2(1, 1) || next - current == new Vector2(-1, 1));
    }


    private PositionTrigger FirstPiecesOnRoad(List<Vector2> road)
    {
        foreach (Vector2 position in road)
        {
            if (!Board.AllPositionFinder(position).IsEmpty.Value)
                return Board.AllPositionFinder(position);
        }
        return null;
    }
}
