using UnityEngine;

[System.Serializable]
public class PlayerStatus : Status
{
    [Tooltip("Status表示用のクラス")] public StatusTexts StatusTexts;
    [SerializeField, Tooltip("bounce状態の残り回数")] public int BounceNumberOfTimes;
    [SerializeField, Tooltip("反射する確率")] public float ReflectionProbability { get; private set; } = 80;
    [SerializeField, Tooltip("現在のSP")] private float _sp;
    [SerializeField, Tooltip("SPの最大値")] private float _maxSp;
    [SerializeField, Tooltip("アイテムの所持数")] private float _item;
    [SerializeField, Tooltip("アイテムの回復量")] private float _recoveryAmount;
    [SerializeField, Tooltip("現在の状態")] private State _state;

    /// <summary>
    /// ステータスを代入する。
    /// </summary>
    /// <param name="player">代入したいステータス</param>
    public void SetStatus(PlayerStatus player)
    {
        Name = player.Name;
        Hp = player.Hp;
        MaxHp = player.MaxHp;
        Power = player.Power;
        _sp = player._sp;       
        _maxSp = player._maxSp;
        _item = player._item;
        _recoveryAmount = player._recoveryAmount;
        _state = player._state;
    }

    /// <summary>
    /// Textにステータスを代入する。
    /// </summary>
    public void SetTexts()
    {
        if (StatusTexts == null) { return; }
        StatusTexts.SetHpText(Hp,MaxHp);
        StatusTexts.SetNameText(Name);
        StatusTexts.SetSpText(_sp, _maxSp);
        StatusTexts.SetStateText(_state.ToString());
    }

    /// <summary>
    /// 攻撃する処理
    /// </summary>
    /// <param name="status">攻撃するターゲット</param>
    public void Attack(EnemyStatus status)
    {
        status.Hp -= Power;
        status.StatusTexts.SetHpText(status.Hp, status.MaxHp);
    }

    /// <summary>
    /// 能力の処理
    /// <para>3ターンの間プレイヤーが敵の攻撃を反射するようになる。</para>
    /// </summary>
    public void Skill()
    {
        //SPが0より大きいときに能力を発動する。
        if(_sp > 0)
        {
            _sp--;
            _state = State.Bounce;
            BounceNumberOfTimes = 3;
        }
        StatusTexts.SetSpText(_sp, _maxSp  );
        StatusTexts.SetStateText(_state.ToString());
    }

    /// <summary>
    /// アイテムを使用する処理
    /// </summary>
    /// <param name="status">アイテムを使用するターゲット</param>
    public void UseItem(PlayerStatus status)
    {
        //アイテムの個数が0より大きいときにアイテムを使用する。
        if (_item > 0)
        {
            _item--;
            //回復量が現在のHPを上回らないようにする。
            status.Hp = status.MaxHp < status.Hp + _recoveryAmount ? status.Hp = status.MaxHp : status.Hp + _recoveryAmount;
        }
        status.StatusTexts.SetHpText(status.Hp,status.MaxHp);
    }

    /// <summary>
    /// bounce状態が終わっているかを確認する。
    /// </summary>
    public void CheckBounceEnd()
    {
        //bounce状態の残り回数が0だったら状態をNoneにする。
        if(BounceNumberOfTimes == 0)
        {
            _state = State.None;
            StatusTexts.SetStateText(_state.ToString());
        }
    }
}
