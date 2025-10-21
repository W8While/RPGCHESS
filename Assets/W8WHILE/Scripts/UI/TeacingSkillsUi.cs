using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Unity.Netcode;
using System;
using TMPro;

public class TeacingSkillsUi : NetworkBehaviour
{
    [SerializeField] private List<TeachingImageUi> _selfTeachingSkills = new List<TeachingImageUi>();
    [SerializeField] private List<TeachingImageUi> _enemyTeachingSkills = new List<TeachingImageUi> ();

    [SerializeField] private Image _currentSkill;
    [SerializeField] private ActiveSkillsManager _activeSkillsManager;
    private bool _isSelfChange = false;
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        foreach (TeachingImageUi _image in _selfTeachingSkills)
        {
            _image.image.color = new Color(1, 1, 1, 0);
            _image.isEmpty = true;
        }
        foreach (TeachingImageUi _image in _enemyTeachingSkills)
        {
            _image.image.color = new Color(1, 1, 1, 0);
            _image.isEmpty = true;
        }
    }

    public void CurrentSkill(ActiveSkillsScriptibleObj activeSkillsScriptibleObj)
    {
        _currentSkill.color = new Color(1, 1, 1, 1);
        _currentSkill.sprite = activeSkillsScriptibleObj.Sprite;
    }

    public void AddNewSkill(ActiveSkillsScriptibleObj activeSkillsScriptibleObj)
    {
        _isSelfChange = true;
        AddServerSkillUiRpc(activeSkillsScriptibleObj.Id, activeSkillsScriptibleObj.Level);
    }

    public void UpgradeSkill(ActiveSkillsScriptibleObj oldSkillObj, ActiveSkillsScriptibleObj newSkillObj)
    {
        _isSelfChange = true;
        UpgradeServerSkillUiRpc(oldSkillObj.Id, oldSkillObj.Level);
    }


    private void AddSkillUi(List<TeachingImageUi> skillList, ActiveSkillsScriptibleObj activeSkillsScriptibleObj)
    {
        for (int i = 0; i < skillList.Count; i++)
        {
            if (skillList[i].isEmpty)
            {
                skillList[i].isEmpty = false;
                skillList[i].image.sprite = activeSkillsScriptibleObj.Sprite;
                skillList[i].image.color = new Color(1, 1, 1, 1);
                skillList[i].skillObj = activeSkillsScriptibleObj;
                return;
            }
        }
    }

    private void UpgradeSkillUi(List<TeachingImageUi> skillList, ActiveSkillsScriptibleObj oldSkillObj)
    {
        for (int i = 0; i < skillList.Count; i++)
        {
            if (skillList[i].skillObj == oldSkillObj)
            {
                ActiveSkillsScriptibleObj newSkill = _activeSkillsManager.GetSkillById(oldSkillObj.Id, oldSkillObj.Level+1);
                skillList[i].image.sprite = newSkill.Sprite;
                skillList[i].skillObj = newSkill;
                return;
            }
        }
    }


    [Rpc(SendTo.Server)]
    private void AddServerSkillUiRpc(int id, int level)
    {
        AddClientSkillUiRpc(id, level);
    }

    [Rpc(SendTo.Everyone)]
    private void AddClientSkillUiRpc(int id, int level)
    {
        if (_isSelfChange)
        {
            AddSkillUi(_selfTeachingSkills, _activeSkillsManager.GetSkillById(id, level));
            _isSelfChange = false;
            return;
        }
        AddSkillUi(_enemyTeachingSkills, _activeSkillsManager.GetSkillById(id, level));
        _isSelfChange = false;
    }

    [Rpc(SendTo.Server)]
    private void UpgradeServerSkillUiRpc(int id, int level)
    {
        UpgradeClientSkillUiRpc(id, level);
    }

    [Rpc(SendTo.Everyone)]
    private void UpgradeClientSkillUiRpc(int id, int level)
    {
        if (_isSelfChange)
        {
            UpgradeSkillUi(_selfTeachingSkills, _activeSkillsManager.GetSkillById(id, level));
            _isSelfChange = false;
            return;
        }
        UpgradeSkillUi(_enemyTeachingSkills, _activeSkillsManager.GetSkillById(id, level));
        _isSelfChange = false;
    }
}





[Serializable]
public class TeachingImageUi
{
    TeachingImageUi()
    {

    }
    public Image image;
    public bool isEmpty = true;
    public ActiveSkillsScriptibleObj skillObj;
}
