using UnityEngine;
using System.Collections.Generic;
using System;
using Unity.Netcode;
public class ActivePositionTrigger : MonoBehaviour
{
    [SerializeField] private ActiveSkillsManager activeSkillsManager;
    //[SerializeField] private ActivePositionType _type;
    //public ActivePositionType Type => _type;
    [SerializeField] private GameObject _activePositionFx;
    private void Start()
    {
        //SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        //spriteRenderer.color = new Color(0.5f, 0.5f, 0.5f, 1);
        //while (ActiveSkillsManager.ColorOfActivePositionType == null)
        //    continue;
        //switch (_type)
        //{
        //    case ActivePositionType.Common:
        //        spriteRenderer.color = new Color((float)ActiveSkillsManager.ColorOfActivePositionType[0].r / 255, (float)ActiveSkillsManager.ColorOfActivePositionType[0].g / 255, (float)ActiveSkillsManager.ColorOfActivePositionType[0].b / 255, 1);
        //        break;
        //    case ActivePositionType.Rare:
        //        spriteRenderer.color = new Color((float)ActiveSkillsManager.ColorOfActivePositionType[1].r / 255, (float)ActiveSkillsManager.ColorOfActivePositionType[1].g / 255, (float)ActiveSkillsManager.ColorOfActivePositionType[1].b / 255, 1);
        //        break;
        //    case ActivePositionType.Epic:
        //        spriteRenderer.color = new Color((float)ActiveSkillsManager.ColorOfActivePositionType[2].r / 255, (float)ActiveSkillsManager.ColorOfActivePositionType[2].g / 255, (float)ActiveSkillsManager.ColorOfActivePositionType[2].b / 255, 1);
        //        break;
        //    case ActivePositionType.Legendary:
        //        spriteRenderer.color = new Color((float)ActiveSkillsManager.ColorOfActivePositionType[3].r / 255, (float)ActiveSkillsManager.ColorOfActivePositionType[3].g / 255, (float)ActiveSkillsManager.ColorOfActivePositionType[3].b / 255, 1);
        //        break;
        //    default:
        //        break;
        //}
        GameObject fx = Instantiate(_activePositionFx, transform.position, Quaternion.identity);
        fx.transform.SetParent(transform);
    }

    public void Doing(ulong piecesId)
    {
        PiecesTrigger pieces = new PiecesTrigger();
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(piecesId, out NetworkObject piecesObject))
            pieces = piecesObject.GetComponent<PiecesTrigger>();
        ActiveSkillsTrigger skill = activeSkillsManager.GetRandomSkillComponentAtTeaching();
        if (skill != null)
            skill.Doing(pieces);
    }
}
