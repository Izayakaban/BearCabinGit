using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;

public class StickInteract : MonoBehaviour
{

    [SerializeField] private FrostEffect frost;
    [SerializeField] private Light fireLight;

    [SerializeField] private TextMeshProUGUI eText;
    [SerializeField] private TextMeshProUGUI lText;

    private int stickCount;
    private bool furnaceOn;
    private int furnaceSticks;
    // Start is called before the first frame update
    void Start()
    {
        eText.enabled = false;
        lText.enabled = false;
        stickCount = 0;
        furnaceSticks = 0;
        frost = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<FrostEffect>();
        

        fireLight = GameObject.FindGameObjectWithTag("FireLightTag").GetComponent<Light>();
        fireLight.intensity = 0f;
    }

    void Awake()
    {
        StartCoroutine(WindDelay()); 
        StartCoroutine(frost.ManageFreeze());      
    }

    private IEnumerator WindDelay()
    {
        yield return new WaitForSeconds(1);
        FindObjectOfType<AudioManagement>().Play("Wind"); 
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "StickTag")
        {
            if (stickCount < 4)
            {
                Destroy(other.gameObject);
                stickCount++;
                FindObjectOfType<AudioManagement>().Play("StickSound");
            }
            else
            {
                //Debug.Log("LimitReached");
                StartCoroutine(stickLimit());
            }
        }
        
        if (other.gameObject.tag == "FireZoneTag")
            {
                eText.enabled = true;
            }
        
        if (other.gameObject.tag == "FireZoneTag" && furnaceOn)
        {
            StartCoroutine(frost.ManageFrost(true));
        }

    }

    private IEnumerator stickLimit()
    {
        lText.enabled = true;
        yield return new WaitForSeconds(2);
        lText.enabled = false;
    }


    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "FireZoneTag")
        {
            eText.enabled = false;
            //StartCoroutine(frost.ManageFrost(false));
        }
    }

    void OnTriggerStay(Collider other)
    {


        if (other.gameObject.tag == "FireZoneTag" && stickCount > 0)
        {
            if (Input.GetKey(KeyCode.E))
            {
                eText.enabled = false;
                furnaceSticks += stickCount;
                FindObjectOfType<AudioManagement>().Play("Feed");
                stickCount -= stickCount;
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
