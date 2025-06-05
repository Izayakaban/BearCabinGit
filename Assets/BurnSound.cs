using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BurnSound : MonoBehaviour
{
    // Start is called before the first frame update
    void Awake()
    {
        StartCoroutine(BurnSoundTimer());
    }

    IEnumerator BurnSoundTimer()
    {
        yield return new WaitForSeconds(1);
        FindObjectOfType<AudioManagement>().Play("FireSound");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
