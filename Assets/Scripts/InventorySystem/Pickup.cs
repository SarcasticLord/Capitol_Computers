// Figure 6.12 Starting file
using System. Collections;
using System. Collections. Generic;
using UnityEngine;
using TMPro;

public class Pickup : MonoBehaviour {
	
	public GameObject inventoryPanel;
	public GameObject[] inventoryIcons;
	public int count = 0;
	
	void OnTriggerEnter(Collider other)
	{
		//look through children for existing icon
		foreach(Transform child in inventoryPanel.transform)
		{
			//if item already in inventory
			if(child.gameObject.tag == other.gameObject.tag)
			{
				child. Find("Text").GetComponent<TextMeshProUGUI>().text = "" + (int. Parse(child. Find("Text").GetComponent<TextMeshProUGUI>().text) + 1);
				Destroy(other.gameObject);
				return;
			}

		}
		GameObject i;
		if(other.gameObject.tag == "cake")
		{
			 i = Instantiate(inventoryIcons[0]);
			 i.transform. SetParent(inventoryPanel.transform);
			 count++;
			 Destroy(other.gameObject);
		}
		else if(other.gameObject.tag == "donut")
		{
			 i = Instantiate(inventoryIcons[1]);
			 i.transform. SetParent(inventoryPanel.transform);
			 count++;
			 Destroy(other.gameObject);
		}
		else if(other.gameObject.tag == "hamburger")
		{
			 i = Instantiate(inventoryIcons[2]);
			 i.transform. SetParent(inventoryPanel.transform);
			 count++;
			 Destroy(other.gameObject);
		}
		else if(other.gameObject.tag == "hamegg")
		{
			 i = Instantiate(inventoryIcons[3]);
			 i.transform. SetParent(inventoryPanel.transform);
			 count++;
			 Destroy(other.gameObject);
		}
		else if(other.gameObject.tag == "icecream")
		{
			 i = Instantiate(inventoryIcons[4]);
			 i.transform. SetParent(inventoryPanel.transform);
			 count++;
			 Destroy(other.gameObject);
		}
		else if(other.gameObject.tag == "milk")
		{
			 i = Instantiate(inventoryIcons[5]);
			 i.transform. SetParent(inventoryPanel.transform);
			 count++;
			 Destroy(other.gameObject);
		}
		else if(other.gameObject.tag == "waffle")
		{
			 i = Instantiate(inventoryIcons[6]);
			 i.transform. SetParent(inventoryPanel.transform);
			 count++;
			 Destroy(other.gameObject);
		}
	}

	public void DropItem(string itemtag){
		count--;
	}

}