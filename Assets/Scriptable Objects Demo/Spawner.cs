using UnityEngine;

public class Spawner : MonoBehaviour
{
    public EnemyDataBase enemyDataBase;

    private EnemyData enemyData;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Spawn();
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void Spawn()
    {
        for (int i = 0; i < enemyDataBase.enemies.Length; i++)
        {
            EnemyData actor = enemyDataBase.enemies[i];
            Vector3 vector3 = enemyDataBase.positions[i];

            ApplyData(actor);

            GameObject actorObject = Instantiate(actor.enemyPrefab, vector3, Quaternion.identity);

            actorObject.name = actor.enemyName;
        }
    }

    public void ApplyData(EnemyData enemy)
    {
        EnemyStats stats = enemy.enemyPrefab.GetComponent<EnemyStats>();

        stats.enemyName = enemy.enemyName;
        stats.health = enemy.health;

    }



}
