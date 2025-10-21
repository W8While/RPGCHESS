using UnityEngine;

[CreateAssetMenu(fileName = "NewEpicentre", menuName = "ActiveSkill/Epicentre")]
public class EpicentreScriptibleObj : ActiveSkillsScriptibleObj
{
    [SerializeField] private int _explosionRadius;
    public int ExplosionRadius => _explosionRadius;
    [SerializeField] private int _moveBeforSpawn;
    public int MoveBeforSpawn => _moveBeforSpawn;

    public override string GetDescription()
    {
        return $"На фигуру ставится бомба, которая взарвется через {_moveBeforSpawn} ходов и уничтожит АБСОЛЮТНО все фигуры в радиусе {_explosionRadius}(, враг не видит бомбу)";
    }
}
