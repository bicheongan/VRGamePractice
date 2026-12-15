using UnityEngine;

public class GrabUI : MonoBehaviour
{
    [SerializeField] private GameObject _GetUI;
    [SerializeField]private Transform _player;

    private void Update()
    {
        Look();
    }
    public void OnGet()
    {
        _GetUI.SetActive(false);
    }
    public void Onlost()
    {
        _GetUI.SetActive(true);
    }
    private void Look()
    {
        transform.LookAt(_player);
    }
}
