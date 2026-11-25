using UnityEngine;

public class DamageBoost : Boost
{
    [SerializeField] PlayerProjectile bullet;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Trigger()
    {
        if (bullet != null)
        {
            bullet.IncreaseDamage(2);
        }
    }
}
