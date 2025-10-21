using System.Collections;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class BuyPieces : NetworkBehaviour
{
    [SerializeField] private PiecesManager _piecesManager;
    [SerializeField] private PlayerController _playerController;
    [SerializeField] private Board _board;
    static public bool IsWaitingToSpawnBuyPieces = false;
    static public Vector2 SpawnPositionId;


    //public override void OnNetworkSpawn()
    //{
    //    base.OnNetworkSpawn();
    //    Invoke(nameof(SetSprites), 1f);
    //}

    //private void SetSprites()
    //{
    //    _pieces = _playerController.GetYourPlayer().Color.Value == PiecesColor.White ? _whitePieces : _blackPieces;
    //    colorSpawningPieces = _pieces.StartColor;
    //    GetComponentInChildren<TMP_Text>().text = _pieces.StartCost.ToString();
    //    GetComponent<Image>().sprite = _pieces.Sprite;
    //}
    public void BuyPiecesButton(PiecesType type, PiecesColor color)
    {
        //if (_playerController.GetYourPlayer().CurrentGold.Value >= _pieces.StartCost)
        //{
        //    _playerController.GetYourPlayer().GoldChangeRpc(-_pieces.StartCost);
            IsWaitingToSpawnBuyPieces = true;
            StartCoroutine(WaitingPositionToSpawn(type, color));
        //}
    }

    private IEnumerator WaitingPositionToSpawn(PiecesType type, PiecesColor color)
    {
        while (IsWaitingToSpawnBuyPieces || SpawnPositionId == null)
            yield return null;
        if ((color == PiecesColor.White && SpawnPositionId.y >= 3) || (color == PiecesColor.Black && SpawnPositionId.y <= 4))
        {
            IsWaitingToSpawnBuyPieces = true;
            StartCoroutine(WaitingPositionToSpawn(type, color));
            yield break;
        }
        BuyPiecesServerRpc(SpawnPositionId, type, color);
        yield break;
    }

    [Rpc(SendTo.Server)]
    public void BuyPiecesServerRpc(Vector2 positionId, PiecesType type, PiecesColor color)
    {
        PiecesScriptibliObj _pieces = _piecesManager.GetPiecesByType(type, color);
        GameObject pieces = Instantiate(_pieces.PiecesObject, Vector3.one, Quaternion.identity);
        NetworkObject piecesNetwork = pieces.GetComponent<NetworkObject>();
        piecesNetwork.Spawn();
        pieces.transform.SetParent(_board.transform.parent.transform);
        Board.AllPositionFinder(positionId).SetPieces(pieces.GetComponent<PiecesTrigger>(), true, true);
        pieces.GetComponent<PiecesTrigger>().MoveRpc(positionId);
        AfterSpawnRpc(color);
    }
    [Rpc(SendTo.Everyone)]
    private void AfterSpawnRpc(PiecesColor color)
    {
        if (_playerController.GetYourPlayer().Color.Value != color)
            return;
        GetComponent<PiecesRoll>().AfterSpawn();
    }
}
