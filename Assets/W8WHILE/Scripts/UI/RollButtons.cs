using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RollButtons : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] protected GameObject _description;
    protected TMP_Text _descriptionText;

    protected RollPanel _rollPanel;
    protected PlayerController _playerController;
    protected PiecesManager _piecesManager;
    protected Image _image;
    protected ActiveSkillsManager activeSkillsManager;
    protected Board _board;
    [SerializeField] protected TMP_Text _cost;
    private void Start()
    {
        _rollPanel = GetComponentInParent<RollPanel>();
        _image = GetComponent<Image>();
        _descriptionText = _description.GetComponentInChildren<TMP_Text>();
        _playerController = _rollPanel.playerController;
        _piecesManager = _rollPanel.piecesManager;
        activeSkillsManager = _rollPanel.activeSkillsManager;
        _board = _rollPanel.board;
        _rollPanel.networkController.NextMove += NextMove;
    }

    private void NextMove(PiecesColor piecesColor)
    {
        if (_playerController.GetYourPlayer().Color.Value != piecesColor)
            return;
        RefreshSkill();
        RefreshUi();
    }

    protected virtual void RefreshSkill()
    {}

    protected virtual void RefreshUi()
    {}

    public virtual void OnPointerClick(PointerEventData eventData)
    { }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _description.SetActive(true);
    }



    public void OnPointerExit(PointerEventData eventData)
    {
        if (_description.activeSelf)
            _description.SetActive(false);
    }
}
