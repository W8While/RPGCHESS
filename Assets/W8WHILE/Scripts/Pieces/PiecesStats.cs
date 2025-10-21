using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;

public class PiecesStats : NetworkBehaviour
{
    [SerializeField] private PiecesScriptibliObj StartStats;
    public PiecesScriptibliObj PiecesObj => StartStats;
    public NetworkVariable<PiecesColor> Color = new NetworkVariable<PiecesColor>();
    public NetworkVariable<PiecesType> Type = new NetworkVariable<PiecesType>();
    public NetworkList<byte> AllTypes = new NetworkList<byte>();
    public NetworkVariable<int> RewardGold = new NetworkVariable<int>();

    public override void OnNetworkSpawn()
    {
        if (!IsHost)
            return;
        Color.Value = StartStats.StartColor;
        Type.Value = StartStats.StartType;
        RewardGold.Value = StartStats.StartRewardGold;
        AddAnotherTypeRpc(Type.Value);
    }



    public List<PiecesType> GetAnotherType()
    {
        List<PiecesType> piecesTypes = new List<PiecesType>();
        foreach (var pieces in AllTypes)
            piecesTypes.Add((PiecesType)pieces);
        return piecesTypes;
    }

    [Rpc(SendTo.Server)]
    public void AddAnotherTypeRpc(PiecesType type)
    {
        AllTypes.Add((byte)type);
    }

    [Rpc(SendTo.Server)]
    public void RemoveAnotherTypeRpc(PiecesType type)
    {
        AllTypes.Remove((byte)type);
    }
}
