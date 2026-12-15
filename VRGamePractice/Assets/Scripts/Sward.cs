using UnityEngine;
using static UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics.HapticsUtility;
using UnityEngine.XR.Interaction.Toolkit;

public class Sward : MonoBehaviour
{
    [SerializeField] private float _damage;
    [SerializeField] private LayerMask _enemy;
    [SerializeField] private GameObject _effectpos;
    [SerializeField] private GameObject _effect;
    private GameObject eff;

    private bool _damagehit;

    private void OnTriggerEnter(Collider other)
    {
        if ((_enemy.value & (1 << other.gameObject.layer)) != 0)
        {
            bool takedamage = other.TryGetComponent<IDamageable>(out IDamageable target);
            if (takedamage == true && _damagehit == false)
            {
                target.TakeDamage(_damage);
                _damagehit = true;
                eff = Instantiate(_effect, _effectpos.transform.position, Quaternion.identity);
            }
        }
    }
    private void OnTriggerExit(Collider other) 
    {
        if ((_enemy.value & (1 << other.gameObject.layer)) != 0)
        {
            _damagehit = false;
            Destroy(eff);
        }
    }
}
