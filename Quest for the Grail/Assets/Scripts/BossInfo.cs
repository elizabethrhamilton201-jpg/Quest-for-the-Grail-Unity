using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "New Boss")]
public class BossInfo : ScriptableObject
{
    public string BossName;
    public int BaseHealth;
    public int BaseStr;
    public int BaseInitiative;
    // used in battle scene
    public GameObject EnemyVisualPrefab;
}