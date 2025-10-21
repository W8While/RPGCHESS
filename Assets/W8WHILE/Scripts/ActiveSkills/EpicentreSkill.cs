using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class EpicentreSkill : ActiveSkillsTrigger
{

    [SerializeField] private EpicentreScriptibleObj _epicentreScriptibleObj;
    private List<ActivePiecesWithEpicentre> piecesWithExplosion = new List<ActivePiecesWithEpicentre>();

    public override void Doing(PiecesTrigger piecesTrigger)
    {
        foreach (ActivePiecesWithEpicentre pieces in piecesWithExplosion)
        {
            if (pieces.pieces == piecesTrigger)
                return;
        }
        piecesWithExplosion.Add(new ActivePiecesWithEpicentre(piecesTrigger, -1, _epicentreScriptibleObj));
    }

    public override void NextMove(PiecesColor colorMove)
    {
        List<ActivePiecesWithEpicentre> piecesToRemove = new List<ActivePiecesWithEpicentre> ();
        for(int i = 0; i < piecesWithExplosion.Count; i++)
        {
            if (piecesWithExplosion[i].pieces == null)
            {
                piecesToRemove.Add(piecesWithExplosion[i]);
                continue;
            }
            piecesWithExplosion[i].countMove++;
            if (piecesWithExplosion[i].countMove >= piecesWithExplosion[i].currentEpicentreObj.MoveBeforSpawn)
            {
                if (piecesWithExplosion[i].pieces != null)
                Explosion(piecesWithExplosion[i].pieces.PositionId, piecesWithExplosion[i].currentEpicentreObj);
                piecesToRemove.Add(piecesWithExplosion[i]);
                continue;
            }
            piecesWithExplosion[i].pieces.GetComponent<SpriteRenderer>().sprite = piecesWithExplosion[i].pieces.Stats.PiecesObj.bombSprite[piecesWithExplosion[i].currentEpicentreObj.MoveBeforSpawn - piecesWithExplosion[i].countMove-1];
        }
        foreach (ActivePiecesWithEpicentre activePiecesWithEpicentre in piecesToRemove)
            piecesWithExplosion.Remove(activePiecesWithEpicentre);
    }

    private void Explosion(Vector2 currentPos, EpicentreScriptibleObj epicentreScriptibleObj)
    {
        List<Vector2> positionInRadius = new List<Vector2>();
        for (int i = Convert.ToInt32(currentPos.x) - epicentreScriptibleObj.ExplosionRadius; i <= Convert.ToInt32(currentPos.x) + epicentreScriptibleObj.ExplosionRadius; i++)
        {
            for (int k = Convert.ToInt32(currentPos.y) - epicentreScriptibleObj.ExplosionRadius; k <= Convert.ToInt32(currentPos.y) + epicentreScriptibleObj.ExplosionRadius; k++)
            {
                if (i < 0 || i > 7 || k < 0 || k > 7)
                    continue;
                positionInRadius.Add(new Vector2(i, k));
            }
        }
        Vector2[] positionInRadiusArray = new Vector2[positionInRadius.Count];
        for (int i = 0; i < positionInRadius.Count; i++)
            positionInRadiusArray[i] = positionInRadius[i];
        SpawnEffectClientServerRpc(epicentreScriptibleObj.Id, epicentreScriptibleObj.Level, positionInRadiusArray);
    }

    [Rpc(SendTo.Server)]
    private void SpawnEffectClientServerRpc(int ObjId, int level, Vector2[] pos)
    {
        SpawnEffectClientRpc(ObjId, level, pos);
    }

    [Rpc(SendTo.Everyone)]
    private void SpawnEffectClientRpc(int ObjId, int level, Vector2[] pos)
    {
        StartCoroutine(SpawnEffectDelay(ObjId, level, pos));
    }

    private IEnumerator SpawnEffectDelay(int ObjId, int level, Vector2[] pos)
    {
        List<PiecesTrigger> piecesToDestroy = new List<PiecesTrigger>();
        foreach (Vector2 position in pos)
        {
            if (!Board.AllPositionFinder(position).IsEmpty.Value)
            {
                piecesToDestroy.Add(Board.AllPositionFinder(position).GetPiecesTrigger());
            }
        }
        WaitForSecondsRealtime delay = new WaitForSecondsRealtime(0.1f);
        for (int i = 0; i < pos.Length; i++)
        {
            Instantiate(_activeSkillsManager.GetSkillById(ObjId, level).FxEffect, Board.AllPositionFinder(pos[i]).transform.position + new Vector3(0, 0, -9), Quaternion.identity);
            GameObject audio = Instantiate(_activeSkillsManager.GetSkillById(ObjId, level).AudioClip, transform.position, Quaternion.identity);
            StartCoroutine(SoundFx.StopSoundAfterEnd(audio));
            if (!Board.AllPositionFinder(pos[i]).IsEmpty.Value)
            {
                if (Board.AllPositionFinder(pos[i]).GetPiecesTrigger().IsOwner)
                    Board.AllPositionFinder(pos[i]).GetPiecesTrigger().DestroyObjectAndCleatPosition();
            }
            yield return delay;
        }
        foreach (PiecesTrigger peices in piecesToDestroy)
        {
            if (peices != null)
            {
                peices.DestroyObjectAndCleatPosition();
            }
        }
    }

    public override ActiveSkillsScriptibleObj GetScriptibleObj()
    {
        return _epicentreScriptibleObj;
    }
    public override void SetScriptibleObj(ActiveSkillsScriptibleObj activeSkillsScriptibleObj)
    {
        _epicentreScriptibleObj = (EpicentreScriptibleObj)activeSkillsScriptibleObj;
    }

}



public class ActivePiecesWithEpicentre
{
    public ActivePiecesWithEpicentre(PiecesTrigger pieces, int countMove, EpicentreScriptibleObj currentEpicentreObj)
    {
        this.pieces = pieces;
        this.countMove = countMove;
        this.currentEpicentreObj = currentEpicentreObj;
    }
    public PiecesTrigger pieces;
    public int countMove;
    public EpicentreScriptibleObj currentEpicentreObj;
}