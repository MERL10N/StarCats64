
using UnityEngine;

public class HealthBoost : Boost
{
    [SerializeField] HealthManager ship;

    public override void Trigger()
    {
        if (ship != null)
        {
            ship.RestoreHealth(10);
        }
    }
}
