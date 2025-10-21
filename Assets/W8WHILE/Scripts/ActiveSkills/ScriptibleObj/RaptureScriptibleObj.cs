using UnityEngine;

[CreateAssetMenu(fileName = "NewRapture", menuName = "ActiveSkill/Rapture")]
public class RaptureScriptibleObj : ActiveSkillsScriptibleObj
{
    [SerializeField] private int _moveBeforDies;
    public int MoveBeforDies => _moveBeforDies;

    public override string GetDescription()
    {
        return $"—луча€на€ фигура врага получает раптуру, эта фигура уничтожитс€ через {_moveBeforDies} ходов, ты не видишь че за фигура";
    }
}
