using UnityEngine;

public class Enemy : Status
{
    [SerializeField, Tooltip("Status表示用のクラス")] private StatusTexts _statusTexts;

    public StatusTexts GetStatusTexts() { return _statusTexts; }

    private void Start()
    {
        _statusTexts.SetHpText(GetHP(), GetMaxHP());
        _statusTexts.SetNameText(GetName());
    }

    public void Attack(Player status)
    {
        if(status.GetBounceTurn() <= 0)
        {
            status.SetHP(status.GetHP() - _power);
        }
        else
        {
            SetHP(GetHP() - _power);
        }
        status.GetStatusTexts().SetHpText(status.GetHP(), status.GetMaxHP());
    }
}
