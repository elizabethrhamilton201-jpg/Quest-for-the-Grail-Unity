using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class JoinableCharacterScript : MonoBehaviour
{
    public PartyMemberInfo MemberToJoin;
    [SerializeField] private GameObject interactPrompt;
    [SerializeField] private DialogueRunner DialogueRunner;
    [SerializeField] private PartyManager partyManager;
    [SerializeField] private PlayOverworldDialogue playOverworldDialogue;
    [SerializeField] GameObject nonFollowGawaine;
    [SerializeField] Transform gawaineSpawn;

    void Start()
    {
        CheckIfJoined();
    }

    public void ShowInteractPrompt(bool showPrompt)
    {
        if(showPrompt == true)
        {
            interactPrompt.SetActive(true);
        }
        else
        {
            interactPrompt.SetActive(false);
        }
    }

    public void CheckIfJoined()
    {
        List<PartyMember> currParty = GameObject.FindAnyObjectByType<PartyManager>().GetCurrentParty();
        
            for (int i = 0; i < currParty.Count; i++)
                {   
                    if(currParty[i].MemberName == MemberToJoin.MemberName)
                    {
                        Debug.Log("Member got");
                        gameObject.SetActive(false);
                        playOverworldDialogue.PlayGawaineDialogue();
                    }
                    else if(currParty.Count >= 2)
                    {
                        Destroy(nonFollowGawaine); 
                    }
                    else if(currParty.Count < 2)
                    {
                        Instantiate(nonFollowGawaine, gawaineSpawn);
                        
                    }
                }
    }
}
