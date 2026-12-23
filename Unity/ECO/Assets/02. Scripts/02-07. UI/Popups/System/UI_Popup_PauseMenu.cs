using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using VInspector;

public class UI_Popup_PauseMenu : UI_Popup
{
    [Foldout("Hierarchy")]
    [SerializeField]
    private Button _settingButton;

    [SerializeField]
    private Button _titleButton;

    [SerializeField]
    private Button _exitButton;

    // 같은 캔버스의 형제 팝업. UIManager 프로퍼티 경유 대신 직접 바인딩한다.
    [SerializeField]
    private UI_Popup_Settings _settingsPopup;

    [SerializeField]
    private UI_Popup_ExitConfirm _exitConfirmPopup;

    public override void InitPopup()
    {
        base.InitPopup();
    }

    public override async UniTask OpenAsync()
    {
        await base.OpenAsync();

        // 여는 연출 도중 씬 전환(ClearAllPopups)이나 ESC로 이미 닫혔다면 시간을 멈추지 않는다.
        // 그대로 멈추면 되돌릴 팝업이 없어 timeScale이 0으로 남고, 타이틀 인트로가 끝나지 않는다.
        if (this == null || !gameObject.activeSelf || IsClosing)
        {
            return;
        }

        Time.timeScale = 0f;
        SoundManager.Instance.PlayUiSfx(ESfxClip.SUI_Pause_StartPause);
    }

    public override async UniTask CloseAsync()
    {
        SoundManager.Instance.PlayUiSfx(ESfxClip.SUI_Pause_EndPause);
        await base.CloseAsync();
        Time.timeScale = 1f;
    }

    protected override void Awake()
    {
        base.Awake();
        _settingButton.onClick.AddListener(OnClickSettingBtn);
        _titleButton.onClick.AddListener(OnClickTitleBtn);
        _exitButton.onClick.AddListener(OnClickExitBtn);
    }

    private void OnDestroy()
    {
        _settingButton.onClick.RemoveListener(OnClickSettingBtn);
        _titleButton.onClick.RemoveListener(OnClickTitleBtn);
        _exitButton.onClick.RemoveListener(OnClickExitBtn);
    }

    private void OnClickSettingBtn()
    {
        SoundManager.Instance.PlayUiSfx(ESfxClip.SUI_Common_Button);
        if (_settingsPopup != null)
        {
            Handler?.OpenPopup(_settingsPopup);
        }
    }

    private void OnClickTitleBtn()
    {
        SoundManager.Instance.PlayUiSfx(ESfxClip.SUI_Common_Button);
        Time.timeScale = 1f;
        SceneTransitionManager.Instance.TransitionToNewRegionAsync(ESceneNames.TitleScene).Forget();
    }

    private void OnClickExitBtn()
    {
        SoundManager.Instance.PlayUiSfx(ESfxClip.SUI_Common_Button);
        if (_exitConfirmPopup != null)
        {
            _exitConfirmPopup.Show();
        }
    }
}
