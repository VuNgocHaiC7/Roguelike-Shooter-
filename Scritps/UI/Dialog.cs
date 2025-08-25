using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Dialog : MonoBehaviour
{
    public Text tittleText;
    public Text contentText;

    public virtual void Show(bool isShow)
    {
        gameObject.SetActive(isShow);
    }

    public virtual void UpdateDialog(string title, string content)
    {
        if (tittleText != null)
        {
            tittleText.text = title;
        }

        if (contentText != null)
        {
            contentText.text = content;
        }
    }

    public virtual void Close()
    {
        Show(false);
    }
}
