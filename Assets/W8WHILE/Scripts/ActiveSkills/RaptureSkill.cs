using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class RaptureSkill : ActiveSkillsTrigger
{
    [SerializeField] private RaptureScriptibleObj _raptureScriptibleObj;
    [SerializeField] private PlayerController playerController;
    private List<ActivePiecesWithRapture> piecesWithRapture = new List<ActivePiecesWithRapture>();

    public override void Doing(PiecesTrigger piecesTrigger)
    {

        List<PiecesTrigger> allPieces = Board.GetAllPieces();
        List<PiecesTrigger> enemyPieces = new List<PiecesTrigger>();

        foreach (PiecesTrigger piece in allPieces)
        {
            if (playerController.GetYourPlayer().Color.Value == piece.Stats.Color.Value)
                continue;
            bool haveKing = false;
            foreach (byte bytePieces in piece.Stats.AllTypes)
            {
                PiecesType types = (PiecesType)bytePieces;
                if (types == PiecesType.King)
                    haveKing = true;
            }
            if (!haveKing)
                enemyPieces.Add(piece);
        }

        while (enemyPieces.Count > 0)
        {
            PiecesTrigger pieces = enemyPieces[UnityEngine.Random.Range(0, enemyPieces.Count)];
            bool isRightEnd = false;
            foreach (ActivePiecesWithRapture activePiecesWithSkill in piecesWithRapture)
            {
                if (pieces == activePiecesWithSkill.pieces)
                {
                    enemyPieces.Remove(pieces);
                    isRightEnd = true;
                    break;
                }
            }
            if (isRightEnd)
                continue;
            RaptureDoing(pieces);
            break;
        }
    }


    public override void NextMove(PiecesColor colorMove)
    {
        List<ActivePiecesWithRapture> piecesToRemove = new List<ActivePiecesWithRapture>();
        for (int i = 0; i < piecesWithRapture.Count; i++)
        {
            if (piecesWithRapture[i].pieces == null)
            {
                piecesToRemove.Add(piecesWithRapture[i]);
                continue;
            }
            piecesWithRapture[i].countMove++;
            if (piecesWithRapture[i].countMove == _raptureScriptibleObj.MoveBeforDies)
            {
                DestroyObjectAndCleatPositionRpc(piecesWithRapture[i].pieces.NetworkObjectId);
                piecesToRemove.Add(piecesWithRapture[i]);
            }
            else
            {
                ChangeSpriteEnemyServerRpc(piecesWithRapture[i].pieces.NetworkObjectId, piecesWithRapture[i].pieces.Stats.PiecesObj.bloodSprites.Count - piecesWithRapture[i].currentRaptureObj.MoveBeforDies +  piecesWithRapture[i].countMove, NetworkManager.Singleton.LocalClientId);
            }
        }
        foreach (ActivePiecesWithRapture activePiecesWithRapture in piecesToRemove)
            piecesWithRapture.Remove(activePiecesWithRapture);
    }

    [Rpc(SendTo.Server)]
    private void DestroyObjectAndCleatPositionRpc(ulong piecesId)
    {
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(piecesId, out NetworkObject networkObject))
            networkObject.GetComponent<PiecesTrigger>().DestroyObjectAndCleatPosition();
    }

    [ServerRpc(RequireOwnership = false)]
    public void ChangeSpriteEnemyServerRpc(ulong piecesWithBloodId, int spriteCount, ulong sendlerId)
    {
        if (!NetworkManager.Singleton.IsServer)
            return;
        foreach (ulong id in NetworkManager.Singleton.ConnectedClientsIds)
        {
            if (id == sendlerId)
                continue;
            ClientRpcParams rpcParams = new ClientRpcParams { Send = new ClientRpcSendParams { TargetClientIds = new[] { id } } };
            ChangeSpriteEnemyClientRpc(piecesWithBloodId, spriteCount, rpcParams);
        }
    }

    [ClientRpc]
    private void ChangeSpriteEnemyClientRpc(ulong piecesWithBloodId, int spriteCount, ClientRpcParams rpcParams)
    {
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(piecesWithBloodId, out NetworkObject networkObject))
            networkObject.GetComponent<SpriteRenderer>().sprite = networkObject.GetComponent<PiecesTrigger>().Stats.PiecesObj.bloodSprites[spriteCount];
    }



    private void RaptureDoing(PiecesTrigger pieces)
    {
        piecesWithRapture.Add(new ActivePiecesWithRapture(pieces, -1, _raptureScriptibleObj));
    }



    public override ActiveSkillsScriptibleObj GetScriptibleObj()
    {
        return _raptureScriptibleObj;
    }
    public override void SetScriptibleObj(ActiveSkillsScriptibleObj activeSkillsScriptibleObj)
    {
        _raptureScriptibleObj = (RaptureScriptibleObj)activeSkillsScriptibleObj;
    }
}

public class ActivePiecesWithRapture
{
    public ActivePiecesWithRapture(PiecesTrigger pieces, int countMove, RaptureScriptibleObj currentRaptureObj)
    {
        this.pieces = pieces;
        this.countMove = countMove;
        this.currentRaptureObj = currentRaptureObj;
    }
    public PiecesTrigger pieces;
    public int countMove;
    public RaptureScriptibleObj currentRaptureObj;
}
