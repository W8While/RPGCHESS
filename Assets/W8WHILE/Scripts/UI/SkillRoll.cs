using UnityEngine;
using UnityEngine.EventSystems;

public class SkillRoll : RollButtons
{
    private ActiveSkillsTrigger skill;

    protected override void RefreshSkill()
    {
        if (activeSkillsManager.NoTeahcingSkills.Count == 0)
        {
            skill = null;
            return;
        }
        skill = activeSkillsManager.GetRandomSkillComponentAtNotTeaching();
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
        _cost.text = skill.GetScriptibleObj().SkillName + " - " + skill.GetScriptibleObj().Level + " - " + skill.GetScriptibleObj().Cost.ToString();
        _image.sprite = skill.GetScriptibleObj().Sprite;
        _descriptionText.text = skill.GetScriptibleObj().GetDescription();
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        if (skill == null)
            return;
        if (_playerController.GetYourPlayer().CurrentGold.Value >= skill.GetScriptibleObj().Cost)
        {
            _playerController.GetYourPlayer().GoldChangeRpc(-skill.GetScriptibleObj().Cost);
            activeSkillsManager.AddPlayerActiveSkill(skill);
            gameObject.SetActive(false);
        }
    }

}
