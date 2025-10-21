using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class Board : NetworkBehaviour
{
    [SerializeField] private GameObject _camera;
    public PiecesController Controller;
    public PiecesController EnemyController;
    [SerializeField] private PiecesController blackController;
    [SerializeField] private PiecesController whiteController;
    [SerializeField] private GameObject _tirgerPosition;
    [SerializeField] public PlayerController _PlayerController;
    static private List<PositionTrigger> _allPosiiton = new List<PositionTrigger>();
    static public List<PositionTrigger> AllPosition => _allPosiiton;
    static public PositionTrigger AllPositionFinder(Vector2 id)
    {
        foreach (PositionTrigger positionTrigger in _allPosiiton)
        {
            if (positionTrigger.IdPosition == id)
            {
                return positionTrigger;
            }
        }
        return null; 
    }

    [SerializeField] private List<PiecesBoardStartPos> _piecesBoardStartPos = new List<PiecesBoardStartPos>();


    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        //SpawnIdPositionTrigger();
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).GetComponent<PositionTrigger>())
            {
                _allPosiiton.Add(transform.GetChild(i).GetComponent<PositionTrigger>());
            }
        }
        if (IsHost)
        {
            Controller = whiteController;
            EnemyController = blackController;
            return;
        }
        Controller = blackController;
        EnemyController = whiteController;
        SpawnPiecesRpc();
        Invoke(nameof(RotationClient), 2f);
    }

    [Rpc(SendTo.Server)]
    private void SpawnPiecesRpc()
    {
        foreach (PiecesBoardStartPos piecesBoardStartPos in _piecesBoardStartPos)
        {
            GameObject pieves = Instantiate(piecesBoardStartPos.Pieces, Vector3.one, Quaternion.identity);
            NetworkObject piecesNetwork = pieves.GetComponent<NetworkObject>();
            piecesNetwork.Spawn();
            pieves.transform.SetParent(transform.parent.transform);
            AllPositionFinder(piecesBoardStartPos.IdPosition).SetPieces(pieves.GetComponent<PiecesTrigger>(), false, false);
            pieves.GetComponent<PiecesTrigger>().MoveRpc(piecesBoardStartPos.IdPosition);
        }
    }

    private void RotationClient() 
    {
        _camera.transform.rotation = Quaternion.Euler(0, 0, 180);
        for (int i = 0; i < transform.parent.childCount; i++)
        {
            if (transform.parent.GetChild(i).GetComponent<PiecesTrigger>())
                transform.parent.GetChild(i).transform.rotation = Quaternion.Euler(0, 0, 180);
        }
    }

    private void SpawnIdPositionTrigger()
    {
        Vector2 startPos = new Vector2(-3.756f, -3.69f);
        for (int i = 0; i < 8; i++)
        {
            for (int k = 0; k < 8; k++)
            {
                Vector2 pos = new Vector2(1.064f * i, 1.07f * k);
                GameObject trigger = Instantiate(_tirgerPosition, pos + startPos, Quaternion.identity);
                trigger.GetComponent<PositionTrigger>().SetIdPosition(i, k);
                trigger.transform.SetParent(transform);
                trigger.name = "triggerPos" + i.ToString() + " " + k.ToString();
            }
        }
    }

    static public List<PiecesTrigger> GetAllPieces()
    {
        List<PiecesTrigger> allPieces = new List<PiecesTrigger> ();
        foreach (PositionTrigger position in AllPosition)
        {
            if (position.IsEmpty.Value)
                continue;
            allPieces.Add(position.GetPiecesTrigger());
        }
        return allPieces;
    }
}


[Serializable]
public class PiecesBoardStartPos
{
    [SerializeField] private GameObject _pieces;
    public GameObject Pieces => _pieces;
    [SerializeField] private Vector2 _idPosition;
    public Vector2 IdPosition => _idPosition;
}
