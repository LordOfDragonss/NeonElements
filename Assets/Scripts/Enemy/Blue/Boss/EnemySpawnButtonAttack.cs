using UnityEngine;

public class EnemySpawnButtonAttack : BlueBoss.AttackButton
{
    public int EnemySpawnMax;
    public override void Attack()
    {
        Debug.Log("Enemy Attack Go");
        Spawn();
    }

    public void SpawnEnemies(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            int l = Random.Range(0, spawnlocations.Length);
            if (spawnlocations[l] != null)
            {
                int s = Random.Range(0, Spawnables.Length);
                Instantiate(Spawnables[s], spawnlocations[l].position, Quaternion.identity, gameObject.transform);
            }
        }
    }

    public override void Spawn()
    {
        int e = Random.Range(1, EnemySpawnMax);
        SpawnEnemies(e);
    }
}
