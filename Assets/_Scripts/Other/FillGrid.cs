using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FillGrid : MonoBehaviour
{
	public GameObject prefab; // This is our prefab object that will be exposed in the inspector
  public bool Ships;
  public bool Capitan;


	private int numberToCreate; // number of objects to create. Exposed in inspector


	void Start()
	{
		Populate();
	}

	void Update()
	{

	}

	void Populate()
	{
		GameObject newObj; // Create GameObject instance

    var GM = GameObject.Find("GameManager").GetComponent<GameManager>();

    if (Ships) numberToCreate = GM.skinShip.Length;
    if (Capitan) numberToCreate = GM.skinCapitan.Length;

		for (int i = 0; i < numberToCreate; i++)
		{
			 // Create new instances of our prefab until we've created as many as we specified
			newObj = (GameObject)Instantiate(prefab, transform);

      if (Ships){
        newObj.GetComponent<OnGridButton>().icon = GM.skinShip[i].GetComponent<OnModelShip>().Icon;
        newObj.GetComponent<OnGridButton>().price = GM.skinShip[i].GetComponent<OnModelShip>().Price;
        newObj.GetComponent<OnGridButton>().Ship = true;
        newObj.GetComponent<OnGridButton>().SetButtonElements("Ship"+i, i);
        newObj.name = "Ship"+i;

				if (i == PlayerPrefs.GetInt("CurShips")) newObj.GetComponent<Image>().color = new Color(1, 0.85f, 0.4f);
      }

      if (Capitan){
        newObj.GetComponent<OnGridButton>().icon = GM.skinCapitan[i].GetComponent<CharacterIcon>().Icon;
        newObj.GetComponent<OnGridButton>().price = GM.skinCapitan[i].GetComponent<CharacterIcon>().Price;
        newObj.GetComponent<OnGridButton>().Capitan = true;
        newObj.GetComponent<OnGridButton>().SetButtonElements("Capitan"+i, i);
        newObj.name = "Capitan"+i;
				if (i == PlayerPrefs.GetInt("CurCapitan")) newObj.GetComponent<Image>().color = new Color(1, 0.85f, 0.4f);
      }

			// Randomize the color of our image
			//newObj.GetComponent().color = Random.ColorHSV();
		}

	}
}
