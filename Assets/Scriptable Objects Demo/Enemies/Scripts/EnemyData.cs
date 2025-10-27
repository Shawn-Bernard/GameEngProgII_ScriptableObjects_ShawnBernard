using UnityEngine;


[CreateAssetMenu(fileName = "Enemy Data", menuName = "Scriptable Objects/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string enemyName;

    public int health;

    public GameObject enemyPrefab;
}
