using UnityEngine;

[CreateAssetMenu(fileName ="NewStarFall", menuName = "ActiveSkill/StarFall")]
public class StarFallScriptibleObj : ActiveSkillsScriptibleObj
{
    [SerializeField] private int _starCount;
    public int StarCount => _starCount;
    [SerializeField] private int _moveBeforSpawn;
    public int MoveBeforSpawn => _moveBeforSpawn;

    public override string GetDescription()
    {
        return $"На поле выбирается {_starCount} клеток, фигуры на которых уничтожатся через {_moveBeforSpawn} ходов (враг не видит эти поля)" ;
    }
}
