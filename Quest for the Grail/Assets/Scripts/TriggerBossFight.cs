using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;
public class TriggerBossFight : MonoBehaviour
{
    [SerializeField] private DialogueRunner DialogueRunner;
    [SerializeField] EnemyManager enemyManager;
    [SerializeField] EncounterSystem encounterSystem;
    [SerializeField] BattleSystem battleSystem;
    [SerializeField] PartyManager partyManager;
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
        List<PartyMember> currParty = GameObject.FindAnyObjectByType<PartyManager>().GetCurrentParty();
        
        if (other.CompareTag("Player") && currParty.Count >= 2)
        {
            DialogueRunner.RunDialogue("EncounterEwaine");
            BattleSystem.isBossFight = true;
            BossTriggered();
        }
    }

    public void BossTriggered()
    {
        encounterSystem.BossTriggered();
    }
}
