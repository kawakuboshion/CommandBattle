using UnityEngine;

[System.Serializable]
public class Status
{
    [SerializeField, Tooltip("–¼‘O")] public string Name;
    [SerializeField, Tooltip("Œ»İ‚ÌHP")] public float Hp;
    [SerializeField, Tooltip("HP‚ÌÅ‘å’l")] public float MaxHp;
    [SerializeField, Tooltip("UŒ‚—Í")] public float Power;

    public enum State
    {
        None,
        Bounce
    }

    /// <summary>
    /// €‚ñ‚Å‚¢‚é‚©Šm‚©‚ß‚é
    /// </summary>
    /// <returns>€‚ñ‚Å‚¢‚é‚©</returns>
    public bool IsDead()
    {
        return Hp <= 0;
    }
}
