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

    [YarnCommand("load_battle_scene")]
    public static void LoadBattleSceneCommand()
    {
        // Load the battle scene
        UnityEngine.SceneManagement.SceneManager.LoadScene("BattleScene");
    }
}
