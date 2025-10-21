using UnityEngine;
using UnityEngine.UI;

public class RollPanel : MonoBehaviour
{
    [SerializeField] private RollButtons _skill1;
    [SerializeField] private RollButtons _skill2;
    [SerializeField] private RollButtons _skill3;
    public NetWorkController networkController;
    public PlayerController playerController;
    public Board board;
    public PiecesManager piecesManager;
    public ActiveSkillsManager activeSkillsManager;

    private bool _isFirsMove = true;
    private void Start()
    {
        networkController.NextMove += NextMove;
        //gameObject.SetActive(false);
    }

    private void NextMove(PiecesColor piecesColor)
    {
        if (_isFirsMove)
        {
            _isFirsMove = false;
            Image image = GetComponent<Image>();
            image.color = new Color(1, 1, 1, 0.5f);
            SetImageSettings(_skill1);
            SetImageSettings(_skill2);
            SetImageSettings(_skill3);
        }
        if (playerController.GetYourPlayer().Color.Value != piecesColor)
        {
            gameObject.SetActive(false);
            return;
        }
        gameObject.SetActive(true);
    }

    private void SetImageSettings(RollButtons roll)
    {
        Image image = roll.GetComponent<Image>();
        image.color = Color.white;
        image.raycastTarget = true;
    }
}
