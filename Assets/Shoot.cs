using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shoot : MonoBehaviour
{

    public GameObject fb;
    public GameObject fb_clone;
    public bool Busy = false;

    // Start is called before the first frame update
    void Start()
    {
        fb = GameObject.Find("Fireball");        
        //fb.GetComponent<Rigidbody>().AddForce(0, 0,-200);

}

    // Update is called once per frame
    void Update()
    {
        if (!Busy)
        {
            StartCoroutine(ShootFireball());

        }

    }

    IEnumerator ShootFireball()
    {
        Busy = true;

        fb_clone = Instantiate(fb, GameObject.Find("SpawnPoint").transform.position, GameObject.Find("SpawnPoint").transform.rotation) as GameObject;
        fb_clone.GetComponent<Rigidbody>().AddForce(0, 0, -200);
        yield return new WaitForSeconds(1.0f);

        Busy = false;
    }

}
