using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class backToMenu : MonoBehaviour
{
	// Ported by hand (this file holds two classes, which write_ports.py can't split). Same as Granny 1.2.
	public virtual void Start()
	{
		Time.timeScale = 1f;
		AudioListener.volume = 1f;
	}

	public virtual void Update()
	{
	}
}
[Serializable]
public class BackToMenu : MonoBehaviour
{
	public GameObject soundHolder;

	public GameObject AreYouSureText;

	public GameObject OptionMenu;

	public bool buttonClicked;

	public Button btn1;

	// Chapter Two: UI Button (btn1.onClick -> TaskOnClick) shows the "are you sure" text and hides the option menu.
	public virtual void Start()
	{
		btn1.onClick.AddListener(TaskOnClick);
	}

	private void TaskOnClick()
	{
		AreYouSureText.SetActive(true);
		OptionMenu.SetActive(false);
		((backgroundSound)soundHolder.GetComponent(typeof(backgroundSound))).buttonClick();
	}
}
