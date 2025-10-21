using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class StartFallSkill : ActiveSkillsTrigger
{
    [SerializeField] private StarFallScriptibleObj _starFallScriptibleObj;
    private List<PositionWithStarFall> positionWithStarFall = new List<PositionWithStarFall>();

    public override void Doing(PiecesTrigger piecesTrigger)
    {
        List<Vector2> positionTriggers = new List<Vector2>();
        Vector2 pos = new Vector2(UnityEngine.Random.Range(0, 7), UnityEngine.Random.Range(0, 7));
        while (!Board.AllPositionFinder(pos).IsEmpty.Value)
            pos = new Vector2(UnityEngine.Random.Range(0, 7), UnityEngine.Random.Range(0, 7));
        ChangeSpriteFirsrPositionRpc(pos);
        positionTriggers.Add(pos);
        int directional = UnityEngine.Random.Range(1, 5);
        switch (directional)
        {
            case 1:
                {
                    for (int k = 1; k < _starFallScriptibleObj.StarCount; k++)
                    {
                        if (pos.x + k > 7)
                            break;
                        positionTriggers.Add(new Vector2(pos.x + k, pos.y));
                        Board.AllPositionFinder(new Vector2(pos.x + k, pos.y)).GetComponent<SpriteRenderer>().color = new Color(0.25f, 0.45f, 0.9f, 1);
                    }
                    break;
                }
            case 2:
                {
                    for (int k = -1; k < _starFallScriptibleObj.StarCount; k--)
                    {
                        if (pos.x + k < 0)
                            break;
                        positionTriggers.Add(new Vector2(pos.x + k, pos.y));
                        Board.AllPositionFinder(new Vector2(pos.x + k, pos.y)).GetComponent<SpriteRenderer>().color = new Color(0.25f, 0.45f, 0.9f, 1);
                    }
                    break;
                }
            case 3:
                {
                    for (int k = 1; k < _starFallScriptibleObj.StarCount; k++)
                    {
                        if (pos.y + k > 7)
                            break;
                        positionTriggers.Add(new Vector2(pos.x, pos.y + k));
                        Board.AllPositionFinder(new Vector2(pos.x + k, pos.y)).GetComponent<SpriteRenderer>().color = new Color(0.25f, 0.45f, 0.9f, 1);
                    }
                    break;
                }
            case 4:
                {
                    for (int k = -1; k < _starFallScriptibleObj.StarCount; k--)
                    {
                        if (pos.y + k < 0)
                            break;
                        positionTriggers.Add(new Vector2(pos.x, pos.y + k));
                        Board.AllPositionFinder(new Vector2(pos.x + k, pos.y)).GetComponent<SpriteRenderer>().color = new Color(0.25f, 0.45f, 0.9f, 1);
                    }
                    break;
                }
            default:
                {
                    break;
                }
        }
        positionWithStarFall.Add(new PositionWithStarFall(positionTriggers, -1, _starFallScriptibleObj));
    }
    [Rpc(SendTo.Server)]
    private void ChangeSpriteFirsrPositionRpc(Vector2 pos)
    {
        ChangeSpriteFirsrPositionClientRpc(pos);
    }

    [Rpc(SendTo.Everyone)]
    private void ChangeSpriteFirsrPositionClientRpc(Vector2 pos)
    {
        Board.AllPositionFinder(pos).GetComponent<SpriteRenderer>().color = new Color(0.25f, 0.45f, 0.9f, 1);
    }

    public override void NextMove(PiecesColor colorMove)
    {
        List<PositionWithStarFall> toDestroy = new List<PositionWithStarFall> ();
        for (int i = 0; i < positionWithStarFall.Count; i++)
        {
            positionWithStarFall[i].countMove++;
            if (positionWithStarFall[i].countMove == positionWithStarFall[i].starFallScriptibleObj.MoveBeforSpawn)
            {
                StarFall(positionWithStarFall[i].position, positionWithStarFall[i].starFallScriptibleObj);
                toDestroy.Add(positionWithStarFall[i]);
            }
        }
        foreach (PositionWithStarFall withStarFall in toDestroy)
            positionWithStarFall.Remove(withStarFall);
    }


    private void StarFall(List<Vector2> positionToDestroy, StarFallScriptibleObj starFallScriptibleObj)
    {
        if (positionToDestroy.Count == 0)
            return;
        ChangeFirstSpriteRpc(positionToDestroy[0]);
        foreach (Vector2 pos in positionToDestroy)
        {
            Board.AllPositionFinder(pos).GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0);
            DestroyPiecesRpc(pos, starFallScriptibleObj.Id, starFallScriptibleObj.Level);
        }
    }

    [Rpc(SendTo.Server)]
    private void DestroyPiecesRpc(Vector2 positionToDestroy, int ObjId, int level)
    {
        if (!Board.AllPositionFinder(positionToDestroy).IsEmpty.Value)
        Board.AllPositionFinder(positionToDestroy).GetPiecesTrigger().DestroyObjectAndCleatPosition();
        SpawnEffectRpc(ObjId, level, positionToDestroy);
    }

    [Rpc(SendTo.Everyone)]
    private void SpawnEffectRpc(int ObjId, int level, Vector2 pos)
    {
        Instantiate(_activeSkillsManager.GetSkillById(ObjId, level).FxEffect, Board.AllPositionFinder(pos).transform.position, Quaternion.identity);
    }

    [Rpc(SendTo.Server)]
    private void ChangeFirstSpriteRpc(Vector2 positionToDestroy)
    {
        ChangeFirstSpriteClientRpc(positionToDestroy);
    }

    [Rpc(SendTo.Everyone)]
    private void ChangeFirstSpriteClientRpc(Vector2 positionToDestroy)
    {
        Board.AllPositionFinder(positionToDestroy).GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0);
    }

    public override ActiveSkillsScriptibleObj GetScriptibleObj()
    {
        return _starFallScriptibleObj;
    }
    public override void SetScriptibleObj(ActiveSkillsScriptibleObj activeSkillsScriptibleObj)
    {
        _starFallScriptibleObj = (StarFallScriptibleObj)activeSkillsScriptibleObj;
    }
}

public class PositionWithStarFall
{
    public PositionWithStarFall(List<Vector2> position, int countMove, StarFallScriptibleObj starFallScriptibleObj)
    {
        this.position = position;
        this.countMove = countMove;
        this.starFallScriptibleObj = starFallScriptibleObj;
    }
    public List<Vector2> position;
    public int countMove;
    public StarFallScriptibleObj starFallScriptibleObj;
}