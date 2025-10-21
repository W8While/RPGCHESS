using UnityEngine;
using System.Collections.Generic;
using System;
using Unity.Netcode;

public class TypeAddingSkill : ActiveSkillsTrigger
{
    [SerializeField] private TypeAddingScriptibleObj _typeAddingScriptibleObj;
    private List<ActivePiecesAddTypes> piecesWithAddingTypes= new List<ActivePiecesAddTypes>();

    public override void Doing(PiecesTrigger piecesTrigger)
    {
        Array array = Enum.GetValues(typeof(PiecesType));
        foreach (ActivePiecesAddTypes pieces in piecesWithAddingTypes)
        {
            if (pieces.pieces == piecesTrigger)
                return;
        }
        PiecesType randomType;
        do
            randomType = (PiecesType)array.GetValue(UnityEngine.Random.Range(0, array.Length));
        while (randomType == piecesTrigger.Stats.Type.Value);
        piecesWithAddingTypes.Add(new ActivePiecesAddTypes(piecesTrigger, randomType, 0, _typeAddingScriptibleObj));
        AddAnotherTypeServerRpc(piecesTrigger.NetworkObjectId, randomType, _typeAddingScriptibleObj.IsSpriteVisibleEnemy);
        if (!_typeAddingScriptibleObj.IsSpriteVisibleEnemy)
            piecesTrigger.GetComponent<SpriteRenderer>().sprite = piecesTrigger.Stats.PiecesObj.GetSpriteTypeAdding(randomType);
    }

    public override void NextMove(PiecesColor colorMove)
    {
        List<ActivePiecesAddTypes> deletePieces = new List<ActivePiecesAddTypes>();
        for (int i = 0; i < piecesWithAddingTypes.Count; i++)
        {
            if (piecesWithAddingTypes[i].pieces == null)
            {
                deletePieces.Add(piecesWithAddingTypes[i]);
                continue;
            }
            piecesWithAddingTypes[i].countMove++;
            if (piecesWithAddingTypes[i].countMove == piecesWithAddingTypes[i].typeAddingScriptibleObj.MoveBeforRemoveType)
            {
                if (piecesWithAddingTypes[i].pieces != null)
                {
                    RemoveAnotherTypeServerRpc(piecesWithAddingTypes[i].pieces.NetworkObjectId, piecesWithAddingTypes[i].types, piecesWithAddingTypes[i].typeAddingScriptibleObj.IsSpriteVisibleEnemy);
                    if (piecesWithAddingTypes[i].typeAddingScriptibleObj.IsSpriteVisibleEnemy)
                        continue;
                    piecesWithAddingTypes[i].pieces.GetComponent<SpriteRenderer>().sprite = piecesWithAddingTypes[i].pieces.Stats.PiecesObj.Sprite;
                    piecesWithAddingTypes[i].pieces.GetComponent<SpriteRenderer>().size = Vector2.one;
                }
                deletePieces.Add(piecesWithAddingTypes[i]);
            }
        }
        foreach (ActivePiecesAddTypes activePiecesAddTypes in deletePieces)
            piecesWithAddingTypes.Remove(activePiecesAddTypes);
    }

    [Rpc(SendTo.Server)]
    private void AddAnotherTypeServerRpc(ulong PiecesId, PiecesType randomType, bool IsSpriteVisibleEnemy)
    {
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(PiecesId, out NetworkObject piecesObj))
        {
            PiecesTrigger pieces = piecesObj.GetComponent<PiecesTrigger>();
            pieces.Stats.AddAnotherTypeRpc(randomType);
            if (IsSpriteVisibleEnemy)
                ChangeSpriteClientRpc(PiecesId, randomType);
        }
    }

    [Rpc(SendTo.Everyone)]
    private void ChangeSpriteClientRpc(ulong PiecesId, PiecesType randomType)
    {
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(PiecesId, out NetworkObject piecesObj))
        {
            SpriteRenderer piecesSprite = piecesObj.GetComponent<SpriteRenderer>();
            piecesSprite.sprite = piecesSprite.GetComponent<PiecesTrigger>().Stats.PiecesObj.GetSpriteTypeAdding(randomType);
        }
    }

    [Rpc(SendTo.Server)]
    private void RemoveAnotherTypeServerRpc(ulong PiecesId, PiecesType type, bool IsSpriteVisibleEnemy)
    {
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(PiecesId, out NetworkObject piecesObj))
        {
            PiecesTrigger pieces = piecesObj.GetComponent<PiecesTrigger>();
            pieces.Stats.RemoveAnotherTypeRpc(type);
            if (IsSpriteVisibleEnemy)
                DeleteSpriteClientRpc(PiecesId, type);
        }
    }

    [Rpc(SendTo.Everyone)]
    private void DeleteSpriteClientRpc(ulong PiecesId, PiecesType type)
    {
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(PiecesId, out NetworkObject piecesObj))
        {
            SpriteRenderer piecesSprite= piecesObj.GetComponent<SpriteRenderer>();
            piecesSprite.sprite = piecesSprite.GetComponent<PiecesTrigger>().Stats.PiecesObj.Sprite;
            piecesSprite.size = Vector2.one;
        }
    }

    public override ActiveSkillsScriptibleObj GetScriptibleObj()
    {
        return _typeAddingScriptibleObj;
    }
    public override void SetScriptibleObj(ActiveSkillsScriptibleObj activeSkillsScriptibleObj)
    {
        _typeAddingScriptibleObj = (TypeAddingScriptibleObj)activeSkillsScriptibleObj;
    }
}

public class ActivePiecesAddTypes
{
    public ActivePiecesAddTypes(PiecesTrigger pieces, PiecesType types, int countMove, TypeAddingScriptibleObj typeAddingScriptibleObj)
    {
        this.pieces = pieces;
        this.types = types;
        this.countMove = countMove;
        this.typeAddingScriptibleObj = typeAddingScriptibleObj;
    }
    public PiecesTrigger pieces;
    public PiecesType types;
    public int countMove;
    public TypeAddingScriptibleObj typeAddingScriptibleObj;
}
