using UnityEngine;

public class ActiveSkillsScriptibleObj : ScriptableObject
{
    [SerializeField] private string _name;
    public string SkillName => _name;
    [SerializeField] private Sprite _sprite;
    public Sprite Sprite => _sprite;
    [SerializeField] private string _description;
    public string Description => _description;
    [SerializeField] private int _level;
    public int Level => _level;
    [SerializeField] private int _cost;
    public int Cost => _cost;
    [SerializeField] private int _id;
    public int Id => _id;
    [SerializeField] private GameObject _fxEffect;
    public GameObject FxEffect => _fxEffect;
    [SerializeField] private GameObject _audioClip;
    public GameObject AudioClip => _audioClip;

    public virtual string GetDescription()
    {
        return _description;
    }
}
