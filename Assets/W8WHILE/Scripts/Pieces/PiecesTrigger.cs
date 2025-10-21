using Newtonsoft.Json.Bson;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;

public class PiecesTrigger : NetworkBehaviour, IPointerClickHandler
{
    private PiecesStats _stats;
    public PiecesStats Stats => _stats;
    private PositionTrigger positionTrigger;
    public PositionTrigger PositionTrigger => positionTrigger;
    public Board board;
    private NetWorkController netWorkController;
    private NetworkVariable<Vector2> positionId = new NetworkVariable<Vector2>();
    public Vector2 PositionId => positionId.Value;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        Invoke(nameof(GetAllComponentAfterLoading), 1f);
        positionId.OnValueChanged += SetPosition;
    }
    private void GetAllComponentAfterLoading()
    {
        board = FindAnyObjectByType<Board>();
        netWorkController = FindAnyObjectByType<NetWorkController>();
        _stats = GetComponent<PiecesStats>();
    }

    public void SetPosition(Vector2 oldPosition, Vector2 newPosition)
    {
        positionTrigger = Board.AllPositionFinder(newPosition); 
        transform.position = positionTrigger.transform.position + new Vector3(0, 0, -2f);
    }

    public void OnPointerClick(PointerEventData eventData)
    {

        if (netWorkController.CurrentMove.Value != board.Controller.OwnerColor)
        {
            return;
        }
        if (netWorkController.CurrentMove.Value == board.Controller.OwnerColor && _stats.Color.Value == board.Controller.OwnerColor)
        {
            board.Controller.ChangeSelectedPieces(this, positionTrigger);
            return;
        }
        if (netWorkController.CurrentMove.Value == board.Controller.OwnerColor && _stats.Color.Value != board.Controller.OwnerColor)
        {
            board.Controller.TryTakePieces(positionId.Value, this);
            return;
        }
    }

    [Rpc(SendTo.Server)]
    public void MoveRpc(Vector2 posId)
    {
        positionId.Value = posId;
        if (posId == Vector2.zero)
            SetPosition(Vector2.zero, positionId.Value);
    }

    [Rpc(SendTo.Server)]
    public void DestroyObjectRpc()
    {
        NetworkObject.Despawn();
    }


    public void DestroyObjectAndCleatPosition()
    {
        positionTrigger.MovePieces();
        DestroyObjectRpc();
    }
}
