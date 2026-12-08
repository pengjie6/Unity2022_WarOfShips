using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniTutor : MonoBehaviour
{
    public GameObject[] tutors;

    private float timer;
    public string level;
    // Start is called before the first frame update
    void Start()
    {
        tutors[Random.Range(0, tutors.Length)].active = true;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > 2.4f){
          Application.LoadLevel(level);
        }
    }
}
