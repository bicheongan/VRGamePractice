using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Enemy")]
public class EnemyAsset : ScriptableObject
{
    [SerializeField]private GameObject _enemyPrefab;
    [SerializeField] private float _maxHp;

    [SerializeField]private float _attack;

    public float MaxHp => _maxHp;
    public float Attack => _attack;
}
