using UnityEngine;

public class Player : Status
{
    [SerializeField, Tooltip("Status表示用のクラス")] private StatusTexts _statusTexts;
    [SerializeField, Tooltip("現在のSP")] private float _sp;
    [SerializeField, Tooltip("SPの最大値")] private float _spMax;
    [SerializeField, Tooltip("アイテムの所持数")] private float _item;
    [SerializeField, Tooltip("アイテムの回復量")] private float _recoveryAmount;
    [SerializeField, Tooltip("反射する確率")] private float _reflectionProbability;
    [SerializeField, Tooltip("現在の状態")] private State _state;
    [SerializeField, Tooltip("bounce状態が続くターン数")] private int _bounceTurn;

    public StatusTexts GetStatusTexts() { return _statusTexts; }

    public int GetBounceTurn() { return _bounceTurn; }

    private void Start()
    {
        _statusTexts.SetHpText(GetHP(),GetMaxHP());
        _statusTexts.SetNameText(GetName());
        _statusTexts.SetSpText(_sp, _spMax);
        _statusTexts.SetStateText(_state.ToString());
    }

    public void Attack(Enemy status)
    {
        status.SetHP(status.GetHP() - _power);
        status.GetStatusTexts().SetHpText(status.GetHP(), status.GetMaxHP());
    }

    public void Skill()
    {
        if(_sp < 0)
        {
            _sp--;
            _state = State.Bounce;
            _bounceTurn = 3;
        }
        _statusTexts.SetSpText(_sp, _spMax);
        _statusTexts.SetStateText(_state.ToString());
    }

    public void UseItem(Player status)
    {
        if (_item > 0)
        {
            _item--;
            if (status.GetMaxHP() < status.GetHP() + _recoveryAmount)
            {
                status.SetHP(status.GetMaxHP());
            }
            else
            {
                status.SetHP(status.GetHP() + _recoveryAmount);
            }
        }
        status.GetStatusTexts().SetHpText(status.GetHP(),status.GetMaxHP());
    }
}
