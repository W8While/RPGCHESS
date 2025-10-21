using Unity.Collections;
using Unity.Netcode;
using System;

public class BasePlayer: NetworkBehaviour
{
    public bool IsYou;
    public NetworkVariable<PiecesColor> Color = new NetworkVariable<PiecesColor>();
    public NetworkVariable<int> CurrentGold = new NetworkVariable<int>();
    public NetworkVariable<FixedString32Bytes> Name = new NetworkVariable<FixedString32Bytes>();

    public void CurrentGoldChange(int oldGold, int newGold)
    {
        GetComponent<PlayerController>().RefreshPlayersCanvasRpc();
    }

    public void NameChange(FixedString32Bytes oldName, FixedString32Bytes newName)
    {
        GetComponent<PlayerController>().RefreshPlayersCanvasRpc();
    }

    [Rpc(SendTo.Server)]
    public void GoldChangeRpc(int gold)
    {
        CurrentGold.Value += gold;
    }
}
