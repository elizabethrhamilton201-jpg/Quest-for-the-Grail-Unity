using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;
public class LoadGame : MonoBehaviour
{
    public void OnButtonPressed()
    {
        SceneManager.LoadScene("IntroScene");
    }

}