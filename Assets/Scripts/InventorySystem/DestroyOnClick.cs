using UnityEngine;
using TMPro;

public class DestroyOnClick : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DestroyMeNow()
    {
        GameObject astro = GameObject.FindWithTag("Player");
        astro.GetComponent<Pickup>().DropItem(this.gameObject.tag);
        TextMeshProUGUI t = this.gameObject.transform.Find("Text").GetComponent<TextMeshProUGUI>();

        if(int.Parse(t.text) > 1)
        {
            t.text = "" + (int.Parse(t.text) - 1);
        }
        else
        {
            DestroyImmediate(this.gameObject,true);
        }
    }
}

