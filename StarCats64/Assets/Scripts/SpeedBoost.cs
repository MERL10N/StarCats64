using UnityEngine;

public class SpeedBoost : Boost

{
    [SerializeField] ShipMovement ship;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Trigger()
    {
        if(ship != null) ship.ChangeSpeed(0.3f);
    }
}
