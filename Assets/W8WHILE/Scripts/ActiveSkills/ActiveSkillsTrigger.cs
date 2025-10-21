using System;
using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class ActiveSkillsTrigger : NetworkBehaviour
{
    [SerializeField] protected NetWorkController workController;
    //[SerializeField] private SkillsType skillType;
    //public SkillsType SkillType => skillType;
    [SerializeField] private ActivePositionType positionType;
    public ActivePositionType PositionType => positionType;
    [SerializeField] protected ActiveSkillsManager _activeSkillsManager;
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        workController.NextMove += NextMove;
    }

    public virtual void Doing(PiecesTrigger piecesTrigger)
    {
    }

    public virtual void NextMove(PiecesColor colorMove)
    {
    }

    public virtual void SetScriptibleObj(ActiveSkillsScriptibleObj activeSkillsScriptibleObj)
    {
    }

    public virtual ActiveSkillsScriptibleObj GetScriptibleObj()
    {
        return null;
    }
}
