using System.Collections;
using TMPro;
using Unity.Collections;
using UnityEngine;

public class GameCanvas : MonoBehaviour
{
    [SerializeField] private TMP_Text _ownerName;
    [SerializeField] private TMP_Text _enemyName;
    [SerializeField] private TMP_Text _ownerGold;
    //[SerializeField] private TMP_Text _enemyGold;



    public void RefreshPlayersCanvas(BasePlayer ownerPlayer, BasePlayer enemyPlayer)
    {
        StartCoroutine(RefreshPlayersCanvasAfterTime(ownerPlayer, enemyPlayer));
    }

    private IEnumerator RefreshPlayersCanvasAfterTime(BasePlayer ownerPlayer, BasePlayer enemyPlayer)
    {
        yield return new WaitForSeconds(0.3f);
        _ownerName.text = ownerPlayer.Name.Value.ToString();
        _enemyName.text = enemyPlayer.Name.Value.ToString();
        _ownerGold.text = ownerPlayer.CurrentGold.Value.ToString();
        //_enemyGold.text = enemyPlayer.CurrentGold.Value.ToString();
    }
}
