using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "PlayerData", menuName = "MyScriptable/Create PlayerData")]
public class PlayerData : ScriptableObject
{
    public List<Player> _status = new();
}
