using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;
public class TriggerBossFight : MonoBehaviour
{
    [SerializeField] private DialogueRunner DialogueRunner;
    private bool CheckIfGawaineRecruited()
    {
        List<PartyMember> currParty = GameObject.FindAnyObjectByType<PartyManager>().GetCurrentParty();

        for (int i = 0; i < currParty.Count; i++)
        {
            if(currParty[i].MemberName == "Gawaine")
            {
                return true;
            }
        }
        return false;
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && CheckIfGawaineRecruited())
        {
            DialogueRunner.StartDialogue("EncounterEwaine");
        }
    }
}
