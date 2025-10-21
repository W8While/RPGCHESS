using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;


public class BuffRoll : RollButtons
{
    private ActiveSkillsScriptibleObj skill;

    protected override void RefreshSkill()
    {
        if (activeSkillsManager.NoTeahcingBuffs.Count == 0)
        {
            skill = null;
            return;
        }
        //List<ActiveSkillsScriptibleObj> alredyUse = new List<ActiveSkillsScriptibleObj>();
        skill = activeSkillsManager.GetNextSkillBuffsRandomSkillAtNotTeaching();
        //do
        //{
        //    //if (alredyUse.Count == activeSkillsManager.)
        //    skill = activeSkillsManager.GetNextSkillBuffsRandomSkillAtNotTeaching();
        //    //for (int i = 0; i < alredyUse.Count; i++)
        //    //    if (alredyUse[i] == skill)
        //    //        continue;
        //    //alredyUse.Add(skill);
        //}
        //while (skill != null);
    }

    protected override void RefreshUi()
    {
        if (skill == null)
        {
            gameObject.SetActive(false);
            _image.sprite = null;
            _descriptionText.text = string.Empty;
            return;
        }
        gameObject.SetActive(true);
        _cost.text = skill.SkillName + " - " + skill.Level + " - " + skill.Cost.ToString();
        _image.sprite = skill.Sprite;
        _descriptionText.text = skill.GetDescription();
    }
    public override void OnPointerClick(PointerEventData eventData)
    {
        if (skill == null)
            return;
        if (_playerController.GetYourPlayer().CurrentGold.Value >= skill.Cost)
        {
            _playerController.GetYourPlayer().GoldChangeRpc(-skill.Cost);
            activeSkillsManager.AddPlayerActiveBuffs(skill);
            gameObject.SetActive(false);
        }
    }


}
