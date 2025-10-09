using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "MyScriptable/Create PlayerData")]
public class PlayerData : ScriptableObject
{
    public List<PlayerStatus> _status = new();
}
