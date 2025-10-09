using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "EnemyData", menuName = "MyScriptable/Create EnemyData")]
public class EnemyData : ScriptableObject
{
    public List<EnemyStatus> _status = new();
}
