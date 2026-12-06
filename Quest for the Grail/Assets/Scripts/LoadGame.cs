using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadGame : MonoBehaviour
{
    public void OnButtonPressed()
    {
        SceneManager.LoadScene("IntroScene");
    }
}
