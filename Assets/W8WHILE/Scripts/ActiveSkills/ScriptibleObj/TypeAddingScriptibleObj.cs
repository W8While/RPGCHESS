using UnityEngine;

[CreateAssetMenu(fileName = "NewTypeAdding", menuName = "ActiveSkill/TypeAdding")]
public class TypeAddingScriptibleObj : ActiveSkillsScriptibleObj
{
    [SerializeField] private int _moveBeforRemoveType;
    public int MoveBeforRemoveType => _moveBeforRemoveType;
    [SerializeField] private bool _isSpriteVisibleEnemy;
    public bool IsSpriteVisibleEnemy => _isSpriteVisibleEnemy;

    public override string GetDescription()
    {
        return $"К фигуре, которая активировала поле добавляется случайный новый тип, который удаляется через {_moveBeforRemoveType} ходов. Виден ли этот тип врагу - {_isSpriteVisibleEnemy}";
    }
}
