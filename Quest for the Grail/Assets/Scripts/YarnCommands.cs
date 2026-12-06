using UnityEngine;
using Yarn.Unity;

public class YarnCommands : MonoBehaviour
{
    [YarnCommand("load_overworld_scene")]
    public static void LoadOverworldSceneCommand()
    {
        // Load the overworld scene
        UnityEngine.SceneManagement.SceneManager.LoadScene("OverworldScene");
    }

    [YarnCommand("load_boss_scene")]
    public static void LoadBossSceneCommand()
    {
        // Load the boss scene
        UnityEngine.SceneManagement.SceneManager.LoadScene("BossScene");
    }
}
