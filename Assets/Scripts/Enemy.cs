using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.Progress;

[System.Serializable]
public class Enemy : Status
{
    [Tooltip("Status表示用のクラス")] public StatusTexts _statusTexts;

    public void SetStatus(Enemy enemy)
    {
        _name = enemy._name;
        _hp = enemy._hp;
        _maxHp = enemy._maxHp;
        _power = enemy._power;
    }

    public void SetTexts()
    {
        if (_statusTexts == null) { return; }
        _statusTexts.SetHpText(_hp,_maxHp);
        _statusTexts.SetNameText(_name);
        _statusTexts.SetStateText("");
    }

    public void Attack(Player status)
    {
        if(status.GetBounceTurn() <= 0)
        {
            status._hp -= _power;
            status._statusTexts.SetHpText(status._hp, status._maxHp);
        }
        else
        {
            _hp -= _power;
            _statusTexts.SetHpText(_hp, _maxHp);
        }
    }
}
