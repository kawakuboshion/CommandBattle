using UnityEngine;

[System.Serializable]
public class EnemyStatus : Status
{
    [Tooltip("Status表示用のクラス")] public StatusTexts StatusTexts;

    /// <summary>
    /// ステータスを代入する。
    /// </summary>
    /// <param name="enemy">代入したいステータス</param>
    public void SetStatus(EnemyStatus enemy)
    {
        Name = enemy.Name;
        Hp = enemy.Hp;
        MaxHp = enemy.MaxHp;
        Power = enemy.Power;
    }

    /// <summary>
    /// Textにステータスを代入する。
    /// </summary>
    public void SetTexts()
    {
        if (StatusTexts == null) { return; }
        StatusTexts.SetHpText(Hp,MaxHp);
        StatusTexts.SetNameText(Name);
        StatusTexts.SetStateText("");
    }

    /// <summary>
    /// 攻撃する処理
    /// <para>攻撃する相手がbounce状態のときに確率で自分に攻撃が反射する。</para>
    /// </summary>
    /// <param name="status">攻撃するターゲット</param>
    public void Attack(PlayerStatus status)
    {
        //攻撃する相手がbounce状態のときに確率で自分に攻撃が反射する。
        if (status.BounceNumberOfTimes > 0 && status.ReflectionProbability >= Random.Range(0, 101))
        {
            Debug.Log("反射する");
            Hp -= Power;
            StatusTexts.SetHpText(Hp, MaxHp);
            status.BounceNumberOfTimes--;
            status.CheckBounceEnd();
        }
        else
        {
            Debug.Log(status.ReflectionProbability);
            status.Hp -= Power;
            status.StatusTexts.SetHpText(status.Hp, status.MaxHp);
        }
    }
}
