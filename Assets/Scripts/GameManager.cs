using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField, Tooltip("プレイヤーや敵を表示するcanvas")] private Canvas _canvas;
    [SerializeField, Tooltip("リザルトを表示するText")] private TextMeshProUGUI _resultText;
    [SerializeField, Tooltip("プレイヤーと敵のPrefub")] private GameObject _charcterPrefub;
    [SerializeField, Tooltip("ターゲット選択用のタブ")] private GameObject _targetTab;
    [SerializeField, Tooltip("ターゲット選択用のタブのText")] private TextMeshProUGUI _targetText;
    [SerializeField, Tooltip("ターン")] private int _turn = 0;
    [SerializeField, Tooltip("コマンドの数")] private int _commandNumber;
    [Tooltip("コマンドが選択されているか")] private bool _isCommandSelected;

    [Header("カーソル")]
    [SerializeField, Tooltip("コマンド選択用のカーソル")] private GameObject _commandCursor;
    [SerializeField, Tooltip("ターゲット選択用のカーソル")] private GameObject _targetCursor;
    [SerializeField, Tooltip("カーソルの移動量")] private float _cursorMoveAmount;
    [Tooltip("現在動かせるカーソル")] private GameObject _cursor;
    [Tooltip("コマンド選択用のカーソルの初期位置")] private Vector3 _commandCursorStartPosition;
    [Tooltip("ターゲット選択用のカーソルの初期位置")] private Vector3 _targetCursorStartPosition;
    [Tooltip("コマンド選択用のカーソルの上から数えたカーソルの位置")] private int _commandCursorNumberFromTop;
    [Tooltip("上から数えたカーソルの位置")] private int _cursorNumberFromTop;
    [Tooltip("カーソルの動ける限界")] private int _cursorLimit;


    [Header("プレイヤー")]
    [SerializeField, Tooltip("プレイヤーのデータ")] private PlayerData _playerData;
    [SerializeField, Tooltip("最初に生成するプレイヤーの位置")] private Vector2 _playerPosition;
    [SerializeField, Tooltip("プレイヤーとプレイヤーの間の距離")] private float _playerDistance;
    [Tooltip("プレイヤーのゲームオブジェクト")] private List<GameObject> _playerList = new();
    [Tooltip("プレイヤーのステータス")] private List<PlayerStatus> _playerStatus = new();

    [Header("敵")]
    [SerializeField, Tooltip("敵のデータ")] private EnemyData _enemyData;
    [SerializeField, Tooltip("最初に生成する敵の位置")] private Vector2 _enemyPosition;
    [SerializeField, Tooltip("敵と敵の間の距離")] private float _enemyDistance;
    [Tooltip("敵のゲームオブジェクト")] private List<GameObject> _enemyList = new();
    [Tooltip("敵のステータス")] private List<EnemyStatus> _enemyStatus = new();


    void Start()
    {
        CreatePlayer();
        CreateEnemy();

        _commandCursorStartPosition = _commandCursor.transform.position;
        _targetCursorStartPosition = _targetCursor.transform.position;

        MoveToSelectCommand();

        _resultText.text = string.Empty;
    }

    /// <summary>
    /// プレイヤーをプレイヤーのデータの数だけ生成する。
    /// </summary>
    private void CreatePlayer()
    {
        for(int i = 0; i < _playerData._status.Count; i++)
        {
            _playerList.Add(Instantiate(_charcterPrefub, _playerPosition + new Vector2(_playerDistance * i, 0), Quaternion.identity));

            _playerStatus.Add(new PlayerStatus());
            _playerStatus[i].SetStatus(_playerData._status[i]);

            _playerStatus[i].StatusTexts = _playerList[i].GetComponent<StatusTexts>();
            _playerStatus[i].SetTexts();

            _playerList[i].transform.SetParent(_canvas.transform, false);
        }
    }

    /// <summary>
    /// 敵を敵のデータの数だけ生成する。
    /// </summary>
    private void CreateEnemy()
    {
        for(int i = 0; i < _enemyData._status.Count; i++)
        {
            _enemyList.Add(Instantiate(_charcterPrefub, _enemyPosition + new Vector2(_enemyDistance * i, 0), Quaternion.identity));

            _enemyStatus.Add(new EnemyStatus());
            _enemyStatus[i].SetStatus(_enemyData._status[i]);

            _enemyStatus[i].StatusTexts = _enemyList[i].GetComponent<StatusTexts>();
            _enemyStatus[i].SetTexts();

            _enemyList[i].transform.SetParent(_canvas.transform, false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        //勝敗が決まっている場合動かないようにする。
        if(_playerList.Count <= 0 || _enemyList.Count <= 0) { return; }

        CursorMove();

        //RightArrow(決定)キーが押された時に処理を実行する。
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            //ターゲットが選択されていない場合ターゲット選択に移動する。
            if (!_isCommandSelected)
            {
                _commandCursorNumberFromTop = _cursorNumberFromTop;
                //選択されているコマンドによってターゲットを変更する。
                switch (_commandCursorNumberFromTop)
                {
                    case 0:
                        MoveToSelectTarget(_enemyStatus.ToArray());
                        return;
                    case 2:
                        MoveToSelectTarget(_playerStatus.ToArray());
                        return;
                }
            }

            //選択された行動を選択されたターゲットに実行する。
            switch (_commandCursorNumberFromTop)
            {
                case 0:
                    _playerStatus[_turn % _playerStatus.Count].Attack(_enemyStatus[_cursorNumberFromTop]);
                    break;
                case 1:
                    _playerStatus[_turn % _playerStatus.Count].Skill();
                    break;
                case 2:
                    _playerStatus[_turn % _playerStatus.Count].UseItem(_playerStatus[_cursorNumberFromTop]);
                    break;
            }

            MoveToSelectCommand();

            //敵はランダムなターゲットに攻撃する。
            int randomTarget = Random.Range(0, _playerStatus.Count);
            _enemyStatus[_turn % _enemyStatus.Count].Attack(_playerStatus[randomTarget]);

            CheckPlayerDead();
            CheckEnemyDead();

            //プレイヤーが全滅したらloseを表示する。
            if (_playerStatus.Count <= 0)
            {
                _resultText.text = "lose";
                return;
            }

            //敵が全滅したらwinを表示する。
            if (_enemyStatus.Count <= 0)
            {
                _resultText.text = "win";
                return;
            }

            _turn++;
        }

        //ターゲット選択中にLeftArrowを押されたらコマンド選択に戻す。
        if (Input.GetKeyDown(KeyCode.LeftArrow) && _isCommandSelected)
        {
            MoveToSelectCommand();
        }
    }

    /// <summary>
    /// 敵が死んでいるか確認する。
    /// </summary>
    private void CheckEnemyDead()
    {
        for (int i = 0; i < _enemyStatus.Count; i++)
        {
            //敵が死んでいる場合その敵のステータスとGameObjectを削除する。
            if (_enemyStatus[i].IsDead())
            {
                _enemyStatus.RemoveAt(i);
                Destroy(_enemyList[i]);
                _enemyList.RemoveAt(i);
            }
        }
    }

    /// <summary>
    /// プレイヤーが死んでいるか確認する。
    /// </summary>
    private void CheckPlayerDead()
    {
        for (int i = 0; i < _playerStatus.Count; i++)
        {
            //プレイヤーが死んでいる場合そのプレイヤーのステータスとGameObjectを削除する。
            if (_playerStatus[i].IsDead())
            {
                _playerStatus.RemoveAt(i);
                Destroy(_playerList[i]);
                _playerList.RemoveAt(i);
            }
        }
    }

    /// <summary>
    /// ターゲット選択に移動する。
    /// </summary>
    /// <param name="status">表示するターゲット</param>
    private void MoveToSelectTarget(Status[] status)
    {
        _isCommandSelected = true;
        CursorChange(_targetCursor, status.Length, _targetCursorStartPosition);
        //ターゲットの名前をターゲット選択用のタブのTextにすべての代入する。
        for (int i =0; i<status.Length; i++)
        {
            _targetText.text += $"{status[i].Name}\n";
        }
        _targetTab.SetActive(true);
    }

    /// <summary>
    /// コマンド選択に移動する。
    /// </summary>
    private void MoveToSelectCommand()
    {
        _isCommandSelected = false;
        CursorChange(_commandCursor, _commandNumber, _commandCursorStartPosition);
        _targetText.text = "";
        _targetTab.SetActive(false);
    }

    /// <summary>
    /// カーソルの移動処理
    /// </summary>
    private void CursorMove()
    {
        //カーソルが一番下になくてDownArrowキーが押された時にカーソルを下に動かす。
        if (Input.GetKeyDown(KeyCode.DownArrow) && _cursorNumberFromTop < _cursorLimit -1)
        {
            _cursor.transform.position -= new Vector3(0, _cursorMoveAmount, 0);
            _cursorNumberFromTop++;
        }

        //カーソルが一番上になくてUpArrowキーが押された時にカーソルを上に動かす。
        if(Input.GetKeyDown(KeyCode.UpArrow) && _cursorNumberFromTop > 0)
        {
            _cursor.transform.position += new Vector3(0, _cursorMoveAmount, 0);
            _cursorNumberFromTop--;
        }
    }

    /// <summary>
    /// カーソルを変更する。
    /// </summary>
    /// <param name="cursor">変更するカーソル</param>
    /// <param name="limit">カーソルの動ける限界</param>
    /// <param name="startPosition">カーソルの最初の位置</param>
    private void CursorChange(GameObject cursor, int limit, Vector3 startPosition)
    {
        _cursor = cursor;
        _cursorLimit = limit;
        _cursor.transform.position = startPosition;
        _cursorNumberFromTop = 0;
    }
}
