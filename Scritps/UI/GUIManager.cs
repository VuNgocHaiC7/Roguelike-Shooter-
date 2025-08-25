using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GUIManager : Singleton<GUIManager>
{
    [SerializeField] private GameObject _homeGUI;
    [SerializeField] private GameObject _gameGUI;

    [SerializeField] private Transform _lifreGrid;
    [SerializeField] private GameObject _lifeIconPrefab;

    [SerializeField] private ImageFilled _levelProgressBar;
    [SerializeField] private ImageFilled _hpProgressBar;

    [SerializeField] private Text _levelCountingText;
    [SerializeField] private Text _xpCountingText;
    [SerializeField] private Text _hpCountingText;
    [SerializeField] private Text _coinCountingText;
    [SerializeField] private Text _reloadStateTxt;

    [SerializeField] private Dialog _gunUpgradeDialog;
    [SerializeField] private Dialog _gameoverDialog;

    private Dialog _activeDialog;

    public Dialog ActiveDialog { get => _activeDialog; private set => _activeDialog = value; }

    protected override void Awake()
    {
        MakeSingleton(false);
    }

    public void ShowGameGUI(bool isShow)
    {
        if (_gameGUI != null)
        {
            _gameGUI.SetActive(isShow);
        }

        if (_homeGUI != null)
        {
            _homeGUI.SetActive(!isShow);
        }
    }

    private void ShowDialog(Dialog dialog)
    {
        if (dialog == null)
            return;

        _activeDialog = dialog;
        _activeDialog.Show(true);
    }

    public void ShowGunUpgradeDialog()
    {
        ShowDialog(_gunUpgradeDialog);
    }

    public void ShowGameoverDialog()
    {
        ShowDialog(_gameoverDialog);
    }

    public void UpdateLifeInfo(int life)
    {
        if (_lifreGrid == null)
            return;

        ClearLifeGrid();

        DrawLifeGrid(life);
    }

    private void DrawLifeGrid(int life)
    {
        if (_lifreGrid == null || _lifeIconPrefab == null)
            return;
        for (int i = 0; i < life; i++)
        {
            var lifeIconClone = Instantiate(_lifeIconPrefab, Vector3.zero, Quaternion.identity);

            lifeIconClone.transform.SetParent(_lifreGrid);
            lifeIconClone.transform.localPosition = Vector3.zero;
            lifeIconClone.transform.localScale = Vector3.one;
        }
    }

    private void ClearLifeGrid()
    {
        if (_lifreGrid == null)
            return;

        int lifeItemCounting = _lifreGrid.childCount;

        for (int i = 0; i < lifeItemCounting; i++)
        {
            var lifeItem = _lifreGrid.GetChild(i);
            if (lifeItem == null)
                continue;
            Destroy(lifeItem.gameObject);
        }
    }

    public void UpdateLevelInfo(int curLevel, float curXp, float levelUpXpRequired)
    {
        _levelProgressBar?.UpdateValue(curXp, levelUpXpRequired);

        if(_levelCountingText != null)
            _levelCountingText.text = $"LEVEL {curLevel.ToString("00")}";

        if (_xpCountingText != null)
        {
            _xpCountingText.text = $"{curXp.ToString("00")} / {levelUpXpRequired.ToString("00")}";
        }
    }

    public void UpdateHpInfo(float curHp, float maxHp)
    {
        _hpProgressBar?.UpdateValue(curHp, maxHp);

        if(_hpCountingText != null)
            _hpCountingText.text = $"{curHp.ToString("00")} / {maxHp.ToString("00")}";
    }

    public void UpdateCoinsCounting(int coins)
    {
        if (_coinCountingText != null)
        {
            _coinCountingText.text = coins.ToString("n0");
        }
    }

    public void ShowReloadText(bool isShow)
    {
        if (_reloadStateTxt != null)
        {
            _reloadStateTxt.gameObject.SetActive(isShow);
        }
    }
}
