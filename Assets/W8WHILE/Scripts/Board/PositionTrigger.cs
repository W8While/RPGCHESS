using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;


public class PositionTrigger : NetworkBehaviour, IPointerClickHandler
{
    [SerializeField] private Vector2 _idPosition;
    public Vector2 IdPosition => _idPosition;

    public NetworkVariable<bool> IsEmpty = new NetworkVariable<bool>(true);
    //private PiecesTrigger _piecesTrigger;
    //public PiecesTrigger PiecesTrigger => _piecesTrigger;
    private NetworkVariable<ulong> _piecesNetworkObjectId = new NetworkVariable<ulong>();
    public NetworkVariable<ulong> PiecesNetworkObjectId => _piecesNetworkObjectId;

    private Board _board;
    public NetWorkController networkController;
    private SpriteRenderer _sprite;

    private Color _lastMoveColor = new Color(1, 0.025f, 0.025f, 0.39f);
    private int _countOfMoveLastPositionColor = 0;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        _sprite = GetComponent<SpriteRenderer>();
        Invoke(nameof(GetAllComponentAfterLoading), 1f);
    }
    private void GetAllComponentAfterLoading()
    {
        _board = GetComponentInParent<Board>();
        networkController = GetComponentInParent<NetWorkController>();
        networkController.NextMove += NextMove;
    }

    private void NextMove(PiecesColor color)
    {
        if (_countOfMoveLastPositionColor == 0)
            return;
        if (_countOfMoveLastPositionColor == 2)
        {
            _countOfMoveLastPositionColor = 0;
            _sprite.color = new Color(1, 1, 1, 0);
            return;
        }
        _countOfMoveLastPositionColor++;
    }

    public void SetIdPosition(int x, int y)
    {
        _idPosition = new Vector2(x, y);
    }

    public void SetPieces(PiecesTrigger piecesTrigger, bool setNewColor, bool useSoundEffect)
    {
        //_piecesTrigger = piecesTrigger;
        SetPiecesRpc(piecesTrigger.GetComponent<NetworkObject>().NetworkObjectId, setNewColor, useSoundEffect);
        if (TryGetComponent<ActivePositionTrigger>(out ActivePositionTrigger activePositionTrigger))
        {
            activePositionTrigger.Doing(piecesTrigger.GetComponent<NetworkObject>().NetworkObjectId);
            _board._PlayerController.GetYourPlayer().GoldChangeRpc(10);
        }
    }

    public PiecesTrigger GetPiecesTrigger()
    {
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(_piecesNetworkObjectId.Value, out var obj))
            return obj.GetComponent<PiecesTrigger>();
        return null;
    }

    public void MovePieces()
    {
        //_piecesTrigger = null;
        MovePiecesRpc();
    }


    [Rpc(SendTo.Server)]
    public void SetPiecesRpc(ulong PiecesId, bool setNewColor, bool useSoundEffect)
    {
        if (setNewColor)
            PositionAfterMoveRpc(setNewColor, useSoundEffect);
        _piecesNetworkObjectId.Value = PiecesId;
        IsEmpty.Value = false;
    }

    [Rpc(SendTo.Everyone)]
    private void PositionAfterMoveRpc(bool lastMove, bool useSoundEffect)
    {
        if (useSoundEffect)
        {
            GameObject sound = Instantiate(SoundFx.GetSoundByType(AllSoundFxType.PiecesMove), transform.position, Quaternion.identity);
            StartCoroutine(SoundFx.StopSoundAfterEnd(sound));
        }
        if (lastMove)
        {
            if (_sprite == null)
                _sprite = GetComponent<SpriteRenderer>();
            _sprite.color = _lastMoveColor;
            _countOfMoveLastPositionColor = 1;
            return;
        }
        _sprite.color = new Color(1, 1, 1, 0);
    }


    [Rpc(SendTo.Server)]
    public void MovePiecesRpc()
    {
        IsEmpty.Value = true;
        PositionAfterMoveRpc(true, false);
        _piecesNetworkObjectId.Value = 0;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!IsEmpty.Value)
            return;
        if (networkController.CurrentMove.Value != _board.Controller.OwnerColor)
            return;
        if (BuyPieces.IsWaitingToSpawnBuyPieces)
        {
            BuyPieces.SpawnPositionId = _idPosition;
            BuyPieces.IsWaitingToSpawnBuyPieces = false;
            return;
        }
        if (_board.Controller.SelectPiecesTrigger != null)
        {
            if (_board.Controller.TryMove(_idPosition))
            {
                SetPieces(_board.Controller.SelectPiecesTrigger, true, true);
                _board.Controller.AfterMove(this);
            }
        }
    }
}
