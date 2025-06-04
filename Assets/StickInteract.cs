using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class StickInteract : MonoBehaviour
{

    [SerializeField] private FrostEffect frost;
    [SerializeField] private Light fireLight;

    private int stickCount;
    private bool furnaceOn;
    private int furnaceSticks;
    // Start is called before the first frame update
    void Start()
    {
        stickCount = 0;
        furnaceSticks = 0;
        frost = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<FrostEffect>();
        StartCoroutine(frost.ManageFrost(false));

        fireLight = GameObject.FindGameObjectWithTag("FireLightTag").GetComponent<Light>();
        fireLight.intensity = 0f;
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "StickTag")
        {
            Destroy(other.gameObject);
            stickCount++;
            Debug.Log(stickCount);
        }

        if (other.gameObject.tag == "FireZoneTag" && furnaceOn)
        {
            StartCoroutine(frost.ManageFrost(true));
            Debug.Log("Should be Warming");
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
                furnaceSticks += stickCount;
                Debug.Log("Fed " + furnaceSticks + " sticks");
                stickCount -= stickCount;
                Debug.Log("Player has " + stickCount + " sticks");
                StartCoroutine(frost.ManageFrost(true));
                StartCoroutine(FurnaceOnTime());
            }
        }
    }

    IEnumerator FurnaceOnTime()
    {
        while (furnaceSticks > 0)
        {
            furnaceOn = true;
            fireLight.intensity = 0.5f * furnaceSticks;
            furnaceSticks--; 
            yield return new WaitForSeconds(4);
        }
        if (stickCount == 0)
        {
            furnaceOn = false;
        }
    }
}
