using UnityEngine;

public class Status : MonoBehaviour
{
    [SerializeField, Tooltip("名前")] protected string _name;
    [SerializeField, Tooltip("現在のHP")] protected float _hp;
    [SerializeField, Tooltip("HPの最大値")] protected float _hpMax;
    [SerializeField, Tooltip("攻撃力")] protected float _power;

    public enum State
    {
        None,
        Bounce
    }

    /// <summary>
    /// 名前を参照する。
    /// </summary>
    /// <returns>名前</returns>
    public string GetName() { return _name; }

    public float GetHP() { return _hp; }

    public float GetMaxHP() { return _hpMax; }

    public float GetPower() { return _power;}

    public void SetName(string name) { _name = name; }

    public void SetHP(float hp) { _hp = hp; }

    public void SetMaxHP(float maxHp) { _hpMax = maxHp; }

    public void SetPower(float power) { _power = power; }

    public bool IsDead()
    {
        return GetHP() <= 0;
    }
}
