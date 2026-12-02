using UnityEngine;

public class AmmoUI : MonoBehaviour

{
    [SerializeField] GameObject Ammo;
    [SerializeField] GameObject b1;
    [SerializeField] GameObject b2;
    [SerializeField] GameObject b3;
    [SerializeField] GameObject b4;
    [SerializeField] GameObject b5;
    [SerializeField] RocketLauncher rocketLauncher;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        b1.SetActive(false); b2.SetActive(false); b3.SetActive(false); b4.SetActive(false); b5.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (rocketLauncher.currentAmmo >=1) b1.SetActive(true); else b1.SetActive(false);
        if (rocketLauncher.currentAmmo >=2) b2.SetActive(true); else b2.SetActive(false);
        if (rocketLauncher.currentAmmo >=3) b3.SetActive(true); else b3.SetActive(false);
        if (rocketLauncher.currentAmmo >=4) b4.SetActive(true); else b4.SetActive(false);
        if (rocketLauncher.currentAmmo >=5) b5.SetActive(true); else b5.SetActive(false);
    }
}
