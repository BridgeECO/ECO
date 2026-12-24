using UnityEngine;

public abstract class UI_SettingsTabBase : MonoBehaviour
{
    public bool IsDirty { get; protected set; }

    public abstract void InitTab();
    public abstract void RefreshTab();
    public abstract void ResetTabToDefault();
    public abstract void SaveTabSettings();
    protected abstract void RestoreSavedSettings();

    public virtual bool HasUnsavedChanges()
    {
        return IsDirty;
    }

    // 탭 전환에도 변경을 유지해야 하므로 탭의 OnDisable이 아니라 설정 팝업이 닫힐 때 호출한다.
    public void DiscardUnsavedChanges()
    {
        if (!IsDirty)
        {
            return;
        }

        RestoreSavedSettings();
        IsDirty = false;
    }
}
