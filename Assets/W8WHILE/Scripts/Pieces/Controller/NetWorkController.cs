using System;
using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class NetWorkController : NetworkBehaviour
{

    public NetworkVariable<PiecesColor> CurrentMove = new NetworkVariable<PiecesColor>(PiecesColor.White);
    private Board board;
    [SerializeField] private GameObject _camera;

    public Action<PiecesColor> NextMove;
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        board = FindAnyObjectByType<Board>();
        while (board.Controller == null)
            continue;
        if (IsHost)
        {
            board.Controller.OwnerColor = PiecesColor.White;
            return;
        }
        board.Controller.OwnerColor = PiecesColor.Black;
    }

    [Rpc(SendTo.Server)]
    public void PieceMoveRpc()
    {
        CurrentMove.Value = CurrentMove.Value == PiecesColor.White ? PiecesColor.Black : PiecesColor.White;
        ChangeMoveRpc(CurrentMove.Value);
    }

    [Rpc(SendTo.Everyone)]
    private void ChangeMoveRpc(PiecesColor color)
    {
        StartCoroutine(NextMoveAfterDelay(color));
    }

    private IEnumerator NextMoveAfterDelay(PiecesColor color)
    {
        yield return null;
        NextMove?.Invoke(color);
    }

}
