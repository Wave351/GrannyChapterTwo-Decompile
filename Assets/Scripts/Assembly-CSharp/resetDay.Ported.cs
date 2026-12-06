using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/resetDay.c (Granny: Chapter Two, IL2CPP x64).
public partial class resetDay
{
	// Chapter Two: plays the close animation on every door, drawer and cabinet (loda10 included; Ghidra prints its offset as decimal 200).

	public virtual void resetDays()
	{
		door1.GetComponent<Animation>().Play("HouseDoorClose");
		door2.GetComponent<Animation>().Play("HouseDoorClose");
		door3.GetComponent<Animation>().Play("HouseDoorClose");
		door4.GetComponent<Animation>().Play("HouseDoorClose");
		door5.GetComponent<Animation>().Play("HouseDoorClose");
		door6.GetComponent<Animation>().Play("HouseDoorClose");
		door7.GetComponent<Animation>().Play("HouseDoorClose");
		door8.GetComponent<Animation>().Play("HouseDoorClose");
		door9.GetComponent<Animation>().Play("HouseDoorClose");
		door10.GetComponent<Animation>().Play("HouseDoorClose");
		door11.GetComponent<Animation>().Play("HouseDoorClose");
		door12.GetComponent<Animation>().Play("HouseDoorClose");
		loda1.GetComponent<Animation>().Play("drawerClose");
		loda2.GetComponent<Animation>().Play("drawerClose");
		loda3.GetComponent<Animation>().Play("drawerClose");
		loda4.GetComponent<Animation>().Play("drawerClose");
		loda5.GetComponent<Animation>().Play("drawerClose");
		loda6.GetComponent<Animation>().Play("drawerClose");
		loda7.GetComponent<Animation>().Play("drawerClose");
		loda8.GetComponent<Animation>().Play("drawerClose");
		loda9.GetComponent<Animation>().Play("drawerClose");
		loda10.GetComponent<Animation>().Play("drawerClose");
		loda11.GetComponent<Animation>().Play("drawerClose");
		loda12.GetComponent<Animation>().Play("drawerClose");
		garderob1.GetComponent<Animation>().Play("GarderobClose");
		garderob2.GetComponent<Animation>().Play("GarderobClose");
		garderob3.GetComponent<Animation>().Play("GarderobClose");
		cabinetDoor1.GetComponent<Animation>().Play("CabinetDoorClose");
		cabinetDoor2.GetComponent<Animation>().Play("CabinetDoorClose");
		cabinetDoor3.GetComponent<Animation>().Play("CabinetDoorClose");
		cabinetDoor4.GetComponent<Animation>().Play("CabinetDoorClose");
		cabinetDoor5.GetComponent<Animation>().Play("CabinetDoorClose");
		wardrobe1.GetComponent<Animation>().Play("WardrobeClose");
		wardrobe2.GetComponent<Animation>().Play("WardrobeClose");
		kitchenDoor1.GetComponent<Animation>().Play("KitchenDoorClose");
		kitchenDoor2.GetComponent<Animation>().Play("KitchenDoorClose");
		kitchenDoor3.GetComponent<Animation>().Play("KitchenDoorClose");
		kitchenDoor4.GetComponent<Animation>().Play("KitchenDoorClose");
		kitchenDoor5.GetComponent<Animation>().Play("KitchenDoorClose");
		kitchenDoor6.GetComponent<Animation>().Play("KitchenDoorClose");
	}
}
