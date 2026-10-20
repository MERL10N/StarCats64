using UnityEngine;

public class SpeedBoost : Boost

{
    [SerializeField] ShipMovement ship;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    override public void Trigger()
    {
        ship.ChangeSpeed(0.3f);
    }
}
