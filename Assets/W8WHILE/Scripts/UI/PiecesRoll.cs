using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class PiecesRoll : RollButtons
{
    private PiecesScriptibliObj pieces;
    private BuyPieces buyPieces;

    private void Awake()
    {
        buyPieces = GetComponent<BuyPieces>();
    }
    protected override void RefreshSkill()
    {
        gameObject.SetActive(true);
        Array array = Enum.GetValues(typeof(PiecesType));
        int rand = UnityEngine.Random.Range(0, array.Length);
        PiecesType randPieces = (PiecesType)array.GetValue(rand);
        pieces = _piecesManager.GetPiecesByType(randPieces, _playerController.GetYourPlayer().Color.Value);
    }

    protected override void RefreshUi()
    {
        if (pieces == null)
        {
            _image.sprite = null;
            _descriptionText.text = string.Empty;
            return;
        }
        _cost.text = pieces.StartType.ToString() + " " + pieces.StartCost.ToString();
        _image.sprite = pieces.Sprite;
        _descriptionText.text = pieces.Description;
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        if (BuyPieces.IsWaitingToSpawnBuyPieces)
            return;
        if (_playerController.GetYourPlayer().CurrentGold.Value >= pieces.StartCost)
        {
            buyPieces.BuyPiecesButton(pieces.StartType, pieces.StartColor);
        }
    }

    public void AfterSpawn()
    {
        _playerController.GetYourPlayer().GoldChangeRpc(-pieces.StartCost);
        gameObject.SetActive(false);
        _board.Controller.EndMove();
    }
}
