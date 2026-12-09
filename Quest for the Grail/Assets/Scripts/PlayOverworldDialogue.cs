using UnityEngine;
using Yarn.Unity;

public class PlayOverworldDialogue : MonoBehaviour
{
    [SerializeField] private DialogueRunner DialogueRunner;
    private static GameObject instance;
    private static bool hasIntroRun = false;
    public static bool hasGawaineSpoke = false;

    private void Awake()
    {
        if(instance != null)
        {
            Destroy(this.gameObject);
        }
        else
        {
            instance = this.gameObject;
        }
        DontDestroyOnLoad(gameObject);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //CheckIntro();
        if(hasIntroRun == false)
        {
            PlayOverworldIntro();
        }
    }

    void PlayOverworldIntro()
    {
            DialogueRunner.RunDialogue("OverworldIntro");
            hasIntroRun = true;
    }

    public void PlayGawaineDialogue()
    {
        if(hasGawaineSpoke == false)
        {
            DialogueRunner.RunDialogue("RecruitGawaine");
            hasGawaineSpoke = true;
        }
    }
}
