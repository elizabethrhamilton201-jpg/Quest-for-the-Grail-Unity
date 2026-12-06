using UnityEngine;

public class Toggle : MonoBehaviour
{
    [SerializeField] GameObject objectToToggle;
    [SerializeField] GameObject objectToDisable;

    public void OnButtonPressed()
    {   
        objectToToggle.SetActive(true);
        objectToDisable.SetActive(false);
    }
}