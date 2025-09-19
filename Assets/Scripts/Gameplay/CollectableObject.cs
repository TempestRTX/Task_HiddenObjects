using UnityEngine;
using UnityEngine.UI;

public class CollectableObject : MonoBehaviour
{
   [SerializeField] private Image Validation;
   public void MakeCollected()
   {
      Validation.fillAmount = 1f;
   }
   
   
}
