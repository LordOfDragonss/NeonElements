using UnityEngine;

public class HammerButtonAttack : BlueBoss.AttackButton
{
    public float HammerSizeReduction = 1.5f;
    public override void Attack()
    {
        Debug.Log("Hammer Attack Go");
        Spawn();
    }

    public override void Spawn()
    {
        HammerController hammerR = Instantiate(Spawnables[0], spawnlocations[0].position, Quaternion.identity, transform).GetComponent<HammerController>();
        hammerR.transform.localScale = new Vector3(HammerSizeReduction, HammerSizeReduction, HammerSizeReduction);
        hammerR.hitboxSwingingSide = HammerController.HitboxSwingingSides.Right;
        HammerController hammerL = Instantiate(Spawnables[0], spawnlocations[1].position, Quaternion.identity, transform).GetComponent<HammerController>();
        hammerL.transform.localScale = new Vector3(HammerSizeReduction, HammerSizeReduction, HammerSizeReduction);
        hammerL.hitboxSwingingSide = HammerController.HitboxSwingingSides.Left;
    }
}
