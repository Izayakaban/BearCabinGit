using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StepManager : MonoBehaviour
{
    // Start is called before the first frame update
    private bool walking;
    void Start()
    {
        walking = false;
        StartCoroutine(Steps());
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D))
        {
            walking = true;
        }
        else
        {
            walking = false;
        }
    }

    IEnumerator Steps()
    {
        while (true)
        {
            if (walking)
            {
                FindObjectOfType<AudioManagement>().Play("RightFootStep");
            }
            yield return new WaitForSeconds(0.8f);
        }
    }
}
