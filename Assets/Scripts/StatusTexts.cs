using TMPro;
using UnityEngine;

public class StatusTexts : MonoBehaviour
{
    [SerializeField, Tooltip("名前用のText")] private TextMeshProUGUI _nameText;
    [SerializeField, Tooltip("HP用のText")] private TextMeshProUGUI _hpText;
    [SerializeField, Tooltip("SP用のText")] private TextMeshProUGUI _spText;
    [SerializeField, Tooltip("状態用のText")] private TextMeshProUGUI _stateText;

    /// <summary>
    /// 名前をtextに代入する。
    /// </summary>
    /// <param name="text">名前</param>
    public void SetNameText(string text) { _nameText.text = text; }

    /// <summary>
    /// HPとHPの最大値をtextに代入する。
    /// </summary>
    /// <param name="hp">現在のHP</param>
    /// <param name="maxHp">HPの最大値</param>
    public void SetHpText(float hp,float maxHp) {  _hpText.text = $"{hp} / {maxHp}"; }

    /// <summary>
    /// SPとSPの最大値をtextに代入する。
    /// </summary>
    /// <param name="sp">現在のSP</param>
    /// <param name="maxSp">SPの最大値</param>
    public void SetSpText(float sp,float maxSp) { _spText.text = $"{sp} / {maxSp}"; }

    /// <summary>
    /// 状態をtextに代入する。
    /// </summary>
    /// <param name="text">現在の状態</param>
    public void SetStateText(string text) { _stateText.text = text; }
}
