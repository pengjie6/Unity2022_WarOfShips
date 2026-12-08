using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxRespawn : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject box;
    public float respawnTime;

    private GameObject boxCurrent;

    private float timer;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
      timer -= Time.deltaTime;

        if (timer < 0 && boxCurrent == null){
          boxCurrent = Instantiate(box, transform.position, box.transform.rotation);
          boxCurrent.name = "ExpBarrel";
        }

        if (boxCurrent) timer = respawnTime;
    }
}
