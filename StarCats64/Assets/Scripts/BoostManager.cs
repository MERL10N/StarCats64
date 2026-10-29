using UnityEngine;

public class BoostManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject boost;
    public GameObject healthBoost;
    public GameObject speedBoost;
    public GameObject dmgBoost;

    private float timer;
    int type;
    private enum boost_type {HEALTH=0, SPEED, DAMAGE}


    void Start()
    {
        // Instantiate(boost, new Vector3(0, 0, 0), Quaternion.identity);
        timer = 5f;
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            timer = 5f;
            Instantiate(makeBoost(), new Vector3(Random.Range(-5f, 5f), transform.position.y, 0), Quaternion.identity).SetActive(true);
        }
    }

    private GameObject makeBoost()
    {
        type = Random.Range(0,2);

        if (type == 0)
        {
            return healthBoost;
        }
        else if (type == 1)
        {
            return speedBoost;
        }
        else
        {
            return dmgBoost;
        }
    }
}
