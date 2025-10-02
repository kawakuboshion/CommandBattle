using UnityEngine;
using System.Collections.Generic;
using UnityEditor.Rendering;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("カーソル")]
    [SerializeField, Tooltip("現在動かせるカーソル")] private GameObject _cursor;
    [SerializeField, Tooltip("コマンド選択用のカーソル")] private GameObject _commandCursor;
    [SerializeField, Tooltip("ターゲット選択用のカーソル")] private GameObject _targetCursor;
    [SerializeField, Tooltip("カーソルの移動量")] private float _cursorMoveAmount;
    [SerializeField, Tooltip("コマンドの数")] private int _commandNumber;
    [SerializeField, Tooltip("上から数えたカーソルの位置")] private int _cursorNumberFromTop;
    [SerializeField, Tooltip("カーソルの動ける限界")] private int _cursorLimit;


    [Header("プレイヤー")]
    [SerializeField, Tooltip("プレイヤーのデータ")] private PlayerData _playerData;
    [SerializeField, Tooltip("プレイヤーのゲームオブジェクト")] private List<GameObject> _playerList;
    [SerializeField, Tooltip("プレイヤーのステータス")] private List<Player> _playerStatus;
    [SerializeField, Tooltip("最初に生成するプレイヤーの位置")] private Vector2 _playerPosition;
    [SerializeField, Tooltip("プレイヤーとプレイヤーの間の距離")] private float _playerDistance;

    [Header("敵")]
    [SerializeField, Tooltip("敵のデータ")] private EnemyData _enemyData;
    [SerializeField, Tooltip("敵のゲームオブジェクト")] private List<GameObject> _enemyList;
    [SerializeField, Tooltip("敵のステータス")] private List<Enemy> _enemyStatus;
    [SerializeField, Tooltip("敵の数")] private int _enemyNumber;
    [SerializeField, Tooltip("最初に生成する敵の位置")] private Vector2 _enemyPosition;
    [SerializeField, Tooltip("敵と敵の間の距離")] private float _enemyDistance;

    [SerializeField, Tooltip("キャンバス")] private Canvas _canvas;
    [SerializeField, Tooltip("プレイヤーと敵のPrefub")] private GameObject _charcterPrefub;
    [SerializeField, Tooltip("ターゲット選択用のタブ")] private GameObject _targetTab;
    [SerializeField, Tooltip("ターゲット選択用のタブのText")] private TextMeshProUGUI _targetText;
    [SerializeField, Tooltip("ターン")] private int _turn = 0;
    [SerializeField, Tooltip("コマンドが選択されているか")] private bool _isCommandSelected;

    void Start()
    {
        CreatePlayer();
        CreateEnemy();
        DeActiveTargetTab();
        _playerStatus[0].Attack(_enemyStatus[0]);
    }

    private void CreatePlayer()
    {
        for(int i = 0; i < _playerData._status.Count; i++)
        {
            _playerList.Add(Instantiate(_charcterPrefub, _playerPosition + new Vector2(0, _playerDistance * i), Quaternion.identity));
            _playerStatus.Add(new Player());
            _playerStatus[i].SetStatus(_playerData._status[i]);
            StatusTexts statusTexts = _playerList[i].GetComponent<StatusTexts>();
            _playerStatus[i]._statusTexts = statusTexts;
            _playerStatus[i].SetTexts();
            _playerList[i].transform.SetParent(_canvas.transform, false);
        }
    }

    private void CreateEnemy()
    {
        for(int i = 0; i < _enemyData._status.Count; i++)
        {
            _enemyList.Add(Instantiate(_charcterPrefub, _enemyPosition + new Vector2(0, _enemyDistance * i), Quaternion.identity));
            _enemyStatus.Add(new Enemy());
            _enemyStatus[i].SetStatus(_enemyData._status[i]);
            StatusTexts statusTexts = _enemyList[i].GetComponent<StatusTexts>();
            _enemyStatus[i]._statusTexts = statusTexts;
            _enemyStatus[i].SetTexts();
            _enemyList[i].transform.SetParent(_canvas.transform, false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        CursorMove();
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (!_isCommandSelected)
            {
                switch (_cursorNumberFromTop)
                {
                    case 0:
                        ActiveTargetTab(_enemyStatus.ToArray());
                        return;
                    case 2:
                        ActiveTargetTab(_playerStatus.ToArray());
                        return;
                }
            }

            switch (_cursorNumberFromTop)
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

            DeActiveTargetTab();

            int randomTarget = Random.Range(0, _playerStatus.Count);
            _enemyStatus[_turn % _enemyStatus.Count].Attack(_playerStatus[randomTarget]);

            for (int i = 0; i < _playerStatus.Count; i++)
            {
                if (_playerStatus[i].IsDead())
                {
                    Destroy(_playerList[i]);
                }
            }

            for (int i = 0; i < _enemyStatus.Count; i++)
            {
                if (_enemyStatus[i].IsDead())
                {
                    Destroy(_enemyList[i]);
                }
            }
            _turn++;
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow) && _isCommandSelected)
        {
            DeActiveTargetTab();
        }
    }

    private void ActiveTargetTab(Status[] status)
    {
        _isCommandSelected = true;
        CursorChange(_targetCursor, status.Length);
        for(int i =0; i<status.Length; i++)
        {
            _targetText.text = status[i]._name.ToString();
        }
        _targetTab.SetActive(true);
    }

    private void DeActiveTargetTab()
    {
        _isCommandSelected = false;
        CursorChange(_commandCursor, _commandNumber);
        _targetText.text = "";
        _targetTab.SetActive(false);
    }

    private void CursorMove()
    {
        if(Input.GetKeyDown(KeyCode.DownArrow) && _cursorNumberFromTop < _cursorLimit -1)
        {
            _cursor.transform.position -= new Vector3(0, _cursorMoveAmount, 0);
            _cursorNumberFromTop++;
        }
        if(Input.GetKeyDown(KeyCode.UpArrow) && _cursorNumberFromTop > 0)
        {
            _cursor.transform.position += new Vector3(0, _cursorMoveAmount, 0);
            _cursorNumberFromTop--;
        }
    }

    private void CursorChange(GameObject cursor, int limit)
    {
        _cursor = cursor;
        _cursorLimit = limit;
    }
}
