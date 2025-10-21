using UnityEngine;
using System.Collections.Generic;
[CreateAssetMenu(fileName = "newPieces", menuName = "Pieces/StartStats")]
public class PiecesScriptibliObj : ScriptableObject
{
    public Sprite Sprite;
    public GameObject PiecesObject;
    public PiecesColor StartColor;
    public PiecesType StartType;
    public int StartRewardGold;
    public int StartCost;
    public List<Sprite> bombSprite;
    public List<Sprite> bloodSprites;
    [SerializeField] private List<PiecesType> TypeAddingType;
    [SerializeField] private List<Sprite> TypeAddingSprites;
    public string Description;


    public Sprite GetSpriteTypeAdding(PiecesType type)
    {
        for (int i = 0; i < TypeAddingSprites.Count; i++)
            if (TypeAddingType[i] == type)
                return TypeAddingSprites[i];
        return null;
    }
}
