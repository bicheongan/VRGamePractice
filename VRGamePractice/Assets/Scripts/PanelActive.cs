using UnityEngine;

public class PanelActive : MonoBehaviour
{
    [SerializeField] private GameObject _panel;

    public void GameStart()
    {
        GameManager.Instance.GameStart();
    }

    public void OpenPanel()
    {
        _panel.SetActive(true);
    }
    public void ColsePanel()
    {
        _panel.SetActive(false);
    }
}
