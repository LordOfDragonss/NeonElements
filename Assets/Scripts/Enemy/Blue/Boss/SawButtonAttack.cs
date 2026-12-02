using UnityEngine;

public class SawButtonAttack : BlueBoss.AttackButton
{
    public override void Attack()
    {
        Debug.Log("Saw Attack Go");
        Spawn();
    }

    public override void Spawn()
    {
        foreach(Transform l in spawnlocations)
        {
            Saw saw = Spawnables[0].GetComponent<Saw>();
            saw.SpawnSaw(l.position);
        }

    }
}
