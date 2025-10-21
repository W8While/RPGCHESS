using UnityEngine;

[CreateAssetMenu(fileName = "NewGoldMaster", menuName = "ActiveSkill/GoldMaster")]
public class GoldMasterScriptibleObj : ActiveSkillsScriptibleObj
{
    [SerializeField] private int _procentGoldForPieces;
    public int ProcentGoldForPieces => _procentGoldForPieces;
    [SerializeField] private int _minGoldAmount;
    public int MinGoldAmount => _minGoldAmount;
    [SerializeField] private int _maxGoldAmount;
    public int MaxGoldAmount => _maxGoldAmount;

    public override string GetDescription()
    {
        return $"Получаешь по {_procentGoldForPieces} процентов золота за каждую фигуру рандомного типа на доске , минимум - {_minGoldAmount}, максимум - {_maxGoldAmount}";
    }
}
