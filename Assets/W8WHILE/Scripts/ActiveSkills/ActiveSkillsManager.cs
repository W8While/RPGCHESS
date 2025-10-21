using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class ActiveSkillsManager : MonoBehaviour
{
    [SerializeField] private List<ActiveSkillsTrigger> _allActiveSkillsComponent = new List<ActiveSkillsTrigger>();
    public List<ActiveSkillsTrigger> AllActiveSkillsComponent => _allActiveSkillsComponent;

    [SerializeField] private List<ActiveSkillsBuffsAllLevel> _allActiveSkillsScriptibleObj = new List<ActiveSkillsBuffsAllLevel>();
    public List<ActiveSkillsBuffsAllLevel> AllActiveSkillsScriptibleObj => _allActiveSkillsScriptibleObj;

    private List<ActiveSkillsTrigger> _playersActiveSkill = new List<ActiveSkillsTrigger>();
    public List<ActiveSkillsTrigger> PlayersActiveSkill => _playersActiveSkill;

    private List<ActiveSkillsScriptibleObj> _playersActiveBuff = new List<ActiveSkillsScriptibleObj>();
    public List<ActiveSkillsScriptibleObj> PlayersActiveBuff => _playersActiveBuff;

    private List<ActiveSkillsTrigger> _noTeahcingSkills = new List<ActiveSkillsTrigger>();
    public List<ActiveSkillsTrigger> NoTeahcingSkills => _noTeahcingSkills;

    private List<ActiveSkillsBuffsAllLevel> _noTeahcingBuffs = new List<ActiveSkillsBuffsAllLevel>();
    public List<ActiveSkillsBuffsAllLevel> NoTeahcingBuffs => _noTeahcingBuffs;

    [SerializeField] private List<ColorOfActivePositionType> _colorOfActivePositionType = new List<ColorOfActivePositionType>();
    public List<ColorOfActivePositionType> ColorOfActivePositionType => _colorOfActivePositionType;

    [SerializeField] private TeacingSkillsUi _teacingSkillsUi;

    private void Awake()
    {
        foreach (ActiveSkillsTrigger active in _allActiveSkillsComponent)
            _noTeahcingSkills.Add(active);
    }

    //static public ActiveSkillsTrigger GetYourSkills(SkillsType skillsType)
    //{
    //    foreach (ActiveSkillsTrigger activeSkillsTrigger in AllActiveSkills)
    //        if (activeSkillsTrigger.SkillType == skillsType)
    //            return activeSkillsTrigger;
    //    return null;
    //}

    //public ActiveSkillsTrigger GetRandom1LevelSkills()
    //{
    //    List<ActiveSkillsTrigger> skillThisPositionType = new List<ActiveSkillsTrigger>();
    //    foreach (ActiveSkillsTrigger activeSkillsTrigger in AllActiveSkills)
    //        if (activeSkillsTrigger.PositionType == positionType)
    //            skillThisPositionType.Add(activeSkillsTrigger);
    //    int a = UnityEngine.Random.Range(0, skillThisPositionType.Count);
    //    return skillThisPositionType[a];
    //}

    public ActiveSkillsTrigger GetRandomSkillComponent()
    {
        int rand = UnityEngine.Random.Range(0, _allActiveSkillsComponent.Count);
        return _allActiveSkillsComponent[rand];
    }


    public ActiveSkillsTrigger GetRandomSkillComponentAtTeaching()
    {
        if (_playersActiveSkill.Count == 0)
            return null;
        int rand = UnityEngine.Random.Range(0, _playersActiveSkill.Count);
        _teacingSkillsUi.CurrentSkill(_playersActiveSkill[rand].GetScriptibleObj());
        return _playersActiveSkill[rand];
    }

    public ActiveSkillsTrigger GetRandomSkillComponentAtNotTeaching()
    {
        int rand = UnityEngine.Random.Range(0, _noTeahcingSkills.Count);
        return _noTeahcingSkills[rand];
    }

    public ActiveSkillsScriptibleObj GetNextSkillBuffsRandomSkillAtNotTeaching()
    {
        if (_noTeahcingBuffs.Count == 0)
            return null;
        int rand = UnityEngine.Random.Range(0, _noTeahcingBuffs.Count);
        return _noTeahcingBuffs[rand].SkillBuffs[0];
    }

    //public ActiveSkillsScriptibleObj GetNextLevelSkillBuffs(ActiveSkillsScriptibleObj skill)
    //{
    //    foreach (ActiveSkillsBuffsAllLevel active in _allActiveSkillsScriptibleObj)
    //        for (int i = 0; i < active.SkillBuffs.Count; i++)
    //        {
    //            if (active.SkillBuffs[i] == skill)
    //                if (i == active.SkillBuffs.Count - 1)
    //                    return null;
    //                else
    //                    return active.SkillBuffs[i+1];
    //        }
    //    return null;
    //} 

    //public ActiveSkillsScriptibleObj GetRandomSkillBuffsAtNotTeaching()
    //{
    //    int rand = UnityEngine.Random.Range(0, _noTeahcingBuffs.Count);
    //    return _noTeahcingBuffs[rand];
    //}

    public void AddPlayerActiveSkill(ActiveSkillsTrigger activeSkillsTrigger)
    {
        _teacingSkillsUi.AddNewSkill(activeSkillsTrigger.GetScriptibleObj());
        _playersActiveSkill.Add(activeSkillsTrigger);
        _noTeahcingSkills.Remove(activeSkillsTrigger);
        foreach (ActiveSkillsBuffsAllLevel buffsLevel in _allActiveSkillsScriptibleObj)
        {
            List<ActiveSkillsScriptibleObj> newList = new List<ActiveSkillsScriptibleObj>();
            if (buffsLevel.SkillBuffs[0] == activeSkillsTrigger.GetScriptibleObj())
                for (int i = 1; i < buffsLevel.SkillBuffs.Count; i++)
                    newList.Add(buffsLevel.SkillBuffs[i]);
            if (newList.Count > 0)
                _noTeahcingBuffs.Add(new ActiveSkillsBuffsAllLevel(newList));
        }
    }

    public void AddPlayerActiveBuffs(ActiveSkillsScriptibleObj activeSkillsScriptibleObj)
    {
        _playersActiveBuff.Add(activeSkillsScriptibleObj);
        SetNewSkillActiveBuff(activeSkillsScriptibleObj);
        for (int i = 0; i < _noTeahcingBuffs.Count; i++)
            for (int k = 0; k < _noTeahcingBuffs[i].SkillBuffs.Count; k++)
                if (_noTeahcingBuffs[i].SkillBuffs[k] == activeSkillsScriptibleObj)
                {
                    _noTeahcingBuffs[i].SkillBuffs.RemoveAt(k);
                    if (_noTeahcingBuffs[i].SkillBuffs.Count == 0)
                        _noTeahcingBuffs.RemoveAt(i);
                    return;
                }
    }

    private void SetNewSkillActiveBuff(ActiveSkillsScriptibleObj skillScriptibliObj)
    {
        foreach (ActiveSkillsBuffsAllLevel alctiveSkill in _allActiveSkillsScriptibleObj)
        {
            for (int i = 1; i < alctiveSkill.SkillBuffs.Count; i++)
            {
                if (alctiveSkill.SkillBuffs[i] == skillScriptibliObj)
                {
                    ActiveSkillsScriptibleObj oldSkill = alctiveSkill.SkillBuffs[i - 1];
                    _teacingSkillsUi.UpgradeSkill(oldSkill, skillScriptibliObj);
                    foreach (ActiveSkillsTrigger activeSkillsTrigger in _allActiveSkillsComponent)
                    {
                        if (activeSkillsTrigger.GetScriptibleObj() == oldSkill)
                        {
                            activeSkillsTrigger.SetScriptibleObj(skillScriptibliObj);
                            return;
                        }
                    }
                }
            }
        }
    }


    //public ActiveSkillsScriptibleObj GetRandomSkills()
    //{
    //    //List<ActiveSkillsTrigger> skillThisPositionType = new List<ActiveSkillsTrigger>();
    //    //foreach (ActiveSkillsTrigger activeSkillsTrigger in AllActiveSkillsScriptibleObj)
    //    //    if (activeSkillsTrigger.PositionType == positionType)
    //    //        skillThisPositionType.Add(activeSkillsTrigger);
    //    int a = UnityEngine.Random.Range(0, AllActiveSkillsScriptibleObj.Count);
    //    return AllActiveSkillsScriptibleObj[a];
    //}

    public ActiveSkillsScriptibleObj GetSkillById(int id, int level)
    {
        foreach (ActiveSkillsBuffsAllLevel activeSkillsScriptibleObj in _allActiveSkillsScriptibleObj)
            if (activeSkillsScriptibleObj.SkillBuffs[0].Id == id)
                foreach (ActiveSkillsScriptibleObj activeSkillsScriptibleObj1 in activeSkillsScriptibleObj.SkillBuffs)
                    if (activeSkillsScriptibleObj1.Level == level)
                        return activeSkillsScriptibleObj1;
        return null;
    }
}


public enum ActivePositionType { Common, Rare, Epic, Legendary}

[Serializable]
public class ColorOfActivePositionType
{
    public int r;
    public int g;
    public int b;
}

[Serializable]
public class ActiveSkillsBuffsAllLevel
{
    public ActiveSkillsBuffsAllLevel(List<ActiveSkillsScriptibleObj> skillBuffs)
    {
        SkillBuffs = skillBuffs;
    }
    public List<ActiveSkillsScriptibleObj> SkillBuffs;
}