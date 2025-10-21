using UnityEngine;

public class SkipMoveButton : MonoBehaviour
{
    [SerializeField] private Board _board;
    [SerializeField] private NetWorkController _controller;
    [SerializeField] private PlayerController _playerController;
    private void Start()
    {
        _controller.NextMove += NextMove;
    }

    private void NextMove(PiecesColor color)
    {
        if (color == _playerController.GetYourPlayer().Color.Value)
            gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }

    public void OnCLick()
    {
        _board.Controller.EndMove();
    }
}
