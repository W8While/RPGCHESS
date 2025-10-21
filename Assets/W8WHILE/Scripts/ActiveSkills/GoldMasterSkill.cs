using System;
using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;

public class GoldMasterSkill : ActiveSkillsTrigger
{
    [SerializeField] private GoldMasterScriptibleObj _goldMasterScriptibleObj;
    [SerializeField] private PlayerController controller;
    [SerializeField] private PiecesManager piecesManager;
    private float allGetGold = 0;
    public override void Doing(PiecesTrigger piecesTrigger)
    {
        Array array = Enum.GetValues(typeof(PiecesType));
        PiecesType selectedType = (PiecesType)array.GetValue(UnityEngine.Random.Range(0, array.Length));
        foreach (PiecesTrigger pieces in Board.GetAllPieces())
        {
            foreach (byte type in pieces.Stats.AllTypes)
                if ((PiecesType)type == selectedType)
                {
                    allGetGold += _goldMasterScriptibleObj.ProcentGoldForPieces / 100 * piecesManager.GetPiecesByType(selectedType, PiecesColor.White).StartCost;
                    GameObject effect = Instantiate(_goldMasterScriptibleObj.FxEffect, new Vector3(pieces.PositionTrigger.transform.position.x, pieces.PositionTrigger.transform.position.y, -9), Quaternion.identity);
                    GameObject audio = Instantiate(_activeSkillsManager.GetSkillById(_goldMasterScriptibleObj.Id, _goldMasterScriptibleObj.Level).AudioClip, transform.position, Quaternion.identity);
                    StartCoroutine(SoundFx.StopSoundAfterEnd(audio));
                    GoldMasterFX goldMasterFX = effect.GetComponent<GoldMasterFX>();
                    goldMasterFX.PiecesType = selectedType;
                    goldMasterFX.isEnd += IsEndGoldMaster;
                }
        }
        if (allGetGold == 0)
            controller.GetYourPlayer().GoldChangeRpc((int)(MathF.Round(_goldMasterScriptibleObj.MinGoldAmount)));
        allGetGold = 0;
    }
    private void IsEndGoldMaster(GoldMasterFX goldMasterFX, PiecesType piecesType)
    {
        float gold = _goldMasterScriptibleObj.ProcentGoldForPieces / 100 * piecesManager.GetPiecesByType(piecesType, PiecesColor.White).StartCost;
        controller.GetYourPlayer().GoldChangeRpc((int)(MathF.Round(gold)));
        goldMasterFX.isEnd -= IsEndGoldMaster;
    }


    public override ActiveSkillsScriptibleObj GetScriptibleObj()
    {
        return _goldMasterScriptibleObj;
    }
    public override void SetScriptibleObj(ActiveSkillsScriptibleObj activeSkillsScriptibleObj)
    {
        _goldMasterScriptibleObj = (GoldMasterScriptibleObj)activeSkillsScriptibleObj;
    }

}
