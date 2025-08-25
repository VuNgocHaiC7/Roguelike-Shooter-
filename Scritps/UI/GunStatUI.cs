using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GunStatUI : MonoBehaviour
{
    [SerializeField] private Text _statLabelText;
    [SerializeField] private Text _statValueText;
    [SerializeField] private Text _statUpValueText;

    public void UpdateStat(string label, string value, string upValue)
    {
        if (_statLabelText != null)
            _statLabelText.text = label;

        if (_statLabelText != null)
            _statValueText.text = value;

        if(_statUpValueText != null)
            _statUpValueText.text = upValue;
    }
}
