using UnityEngine;

public class WeaponVisual : MonoBehaviour
{
    [SerializeField] private AudioClip _shootingSound;
    [SerializeField] private AudioClip _reloadSound;

    public void OnShoot()
    {
        AudioController.Ins.PlaySound(_shootingSound);

        CineController.Ins.ShakeTrigger();
    }

    public void OnReLoad()
    {
        GUIManager.Ins.ShowReloadText(true);
    }

    public void OnReloadDone()
    {
        AudioController.Ins.PlaySound(_reloadSound);
        GUIManager.Ins.ShowReloadText(false);
    }
}
