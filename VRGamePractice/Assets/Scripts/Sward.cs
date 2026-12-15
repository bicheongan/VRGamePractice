using UnityEngine;

public class Sward : MonoBehaviour
{
    [SerializeField] private float _damage;
    [SerializeField] private LayerMask _enemy;
    [SerializeField] private GameObject _effect;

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
                //_effect.SetActive(true);
            }
        }
    }
    private void OnTriggerExit(Collider other) 
    {
        if ((_enemy.value & (1 << other.gameObject.layer)) != 0)
        {
            _damagehit = false;
            // _effect.SetActive(false);
        }
    }
}
