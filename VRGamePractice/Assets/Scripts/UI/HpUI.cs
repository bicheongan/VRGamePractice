using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HpUI : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private Image _hpImage;
    [SerializeField] private TMP_Text _hPText;

    private void Update()
    {
        HpCheck(_player.MaxHp, _player.HP);
    }

    private void HpCheck(float maxhp, float hp )
    {
        _hpImage.fillAmount = hp / maxhp;
        _hPText.text = $"{maxhp}/{hp}";
    }
}
