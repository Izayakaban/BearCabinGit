using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class StickInteract : MonoBehaviour
{

    [SerializeField] private FrostEffect frost;

    private int stickCount;
    private bool furnaceOn;
    // Start is called before the first frame update
    void Start()
    {
        stickCount = 0;
        frost = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<FrostEffect>();
        StartCoroutine(frost.ManageFrost(false));
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "StickTag")
        {
            Destroy(other.gameObject);
            stickCount++;
        }

        if (other.gameObject.tag == "FireZoneTag" && furnaceOn)
        {
            StartCoroutine(frost.ManageFrost(true));
        }
    }


    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "FireZoneTag")
        {
            StartCoroutine(frost.ManageFrost(false));
        }
    }

    void OnTriggerStay(Collider other)
    {


        if (other.gameObject.tag == "FireZoneTag" && stickCount > 0)
        {
            if (Input.GetKey(KeyCode.E))
            {
                Debug.Log("Stick Dropped");
            }
        }
    }

    IEnumerator WarmTime()
    {
        while (stickCount > 0)
        {
            stickCount--;
            yield return new WaitForSeconds(4);
        }
        if (stickCount == 0)
        {
            furnaceOn = false;
        }
    }
}
