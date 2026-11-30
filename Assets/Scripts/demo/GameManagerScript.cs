using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
public class GameManagerScript : MonoBehaviour
{
   public void onButtonClicked(GameObject button)
   {
      Debug.Log(button.name + " Oui Oui!");
   }
}
