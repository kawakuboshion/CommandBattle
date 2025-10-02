using UnityEngine;

[System.Serializable]
public class Status
{
    [SerializeField, Tooltip("–¼‘O")] public string _name;
    [SerializeField, Tooltip("Œ»İ‚ÌHP")] public float _hp;
    [SerializeField, Tooltip("HP‚ÌÅ‘å’l")] public float _maxHp;
    [SerializeField, Tooltip("UŒ‚—Í")] public float _power;

    public enum State
    {
        None,
        Bounce
    }

    public bool IsDead()
    {
        return _hp <= 0;
    }
}
