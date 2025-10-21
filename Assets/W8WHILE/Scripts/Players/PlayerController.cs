using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private CanvasManager canvasManager;
    [SerializeField] private GameCanvas gameCanvas;
    [SerializeField] private BasePlayer _firstPlayer;
    public BasePlayer FirstPlayer => _firstPlayer;
    [SerializeField] private BasePlayer _secondPlayer;
    public BasePlayer SecondPlayer => _secondPlayer;


    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        if (IsHost)
        {
            _firstPlayer.IsYou = true;
            _firstPlayer.Color.Value = PiecesColor.White;
            _firstPlayer.CurrentGold.OnValueChanged += _firstPlayer.CurrentGoldChange;
            _firstPlayer.Name.OnValueChanged += _firstPlayer.NameChange;
            SetPlayerStatsRpc(Gold.StartGold, canvasManager._inputFieldName.text, true);
            return;
        }
        _secondPlayer.IsYou = true;
        _secondPlayer.CurrentGold.OnValueChanged += _secondPlayer.CurrentGoldChange;
        _secondPlayer.Name.OnValueChanged += _secondPlayer.NameChange;
        SetPlayerStatsRpc(Gold.StartGold, canvasManager._inputFieldName.text, false);
    }

    [Rpc(SendTo.Server)]
    private void SetPlayerStatsRpc(int gold = 0, FixedString32Bytes newName = new FixedString32Bytes(), bool ishost = false)
    {
        if (ishost)
        {
            _firstPlayer.CurrentGold.Value = gold;
            _firstPlayer.Name.Value = newName;
            return;
        }
        _secondPlayer.Color.Value = PiecesColor.Black;
        _secondPlayer.CurrentGold.Value = gold;
        _secondPlayer.Name.Value = newName;
    }

    [Rpc(SendTo.Everyone)]
    public void RefreshPlayersCanvasRpc()
    {
        if (_firstPlayer.IsYou)
        {
            gameCanvas.RefreshPlayersCanvas(_firstPlayer, _secondPlayer);
            return;
        }
        gameCanvas.RefreshPlayersCanvas(_secondPlayer, _firstPlayer);
    }

    public BasePlayer GetYourPlayer()
    { 
        return _firstPlayer.IsYou ? _firstPlayer : _secondPlayer;
    }
}
