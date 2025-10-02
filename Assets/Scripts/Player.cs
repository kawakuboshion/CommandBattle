using UnityEngine;

[System.Serializable]
public class Player : Status
{
    [Tooltip("Status表示用のクラス")] public StatusTexts _statusTexts;
    [SerializeField, Tooltip("現在のSP")] private float _sp;
    [SerializeField, Tooltip("SPの最大値")] private float _maxSp;
    [SerializeField, Tooltip("アイテムの所持数")] private float _item;
    [SerializeField, Tooltip("アイテムの回復量")] private float _recoveryAmount;
    [SerializeField, Tooltip("反射する確率")] private float _reflectionProbability;
    [SerializeField, Tooltip("現在の状態")] private State _state;
    [SerializeField, Tooltip("bounce状態が続くターン数")] private int _bounceTurn;

    public int GetBounceTurn() { return _bounceTurn; }

    public void SetStatus(Player player)
    {
        _name = player._name;
        _hp = player._hp;
        _maxHp = player._maxHp;
        _power = player._power;
        _sp = player._sp;       
        _maxSp = player._maxSp;
        _item = player._item;
        _recoveryAmount = player._recoveryAmount;
        _reflectionProbability = player._reflectionProbability;
        _state = player._state;
    }

    public void SetTexts()
    {
        if (_statusTexts == null) { return; }
        _statusTexts.SetHpText(_hp,_maxHp);
        _statusTexts.SetNameText(_name);
        _statusTexts.SetSpText(_sp, _maxSp);
        _statusTexts.SetStateText(_state.ToString());
    }

    public void Attack(Enemy status)
    {
        status._hp -= _power;
        status._statusTexts.SetHpText(status._hp, status._maxHp);
    }

    public void Skill()
    {
        if(_sp < 0)
        {
            _sp--;
            _state = State.Bounce;
            _bounceTurn = 3;
        }
        _statusTexts.SetSpText(_sp, _maxSp  );
        _statusTexts.SetStateText(_state.ToString());
    }

    public void UseItem(Player status)
    {
        if (_item > 0)
        {
            _item--;
            if (status._maxHp < status._hp + _recoveryAmount)
            {
                status._hp = status._maxHp;
            }
            else
            {
                status._hp = status._hp + _recoveryAmount;
            }
        }
        status._statusTexts.SetHpText(status._hp,status._maxHp);
    }
}
