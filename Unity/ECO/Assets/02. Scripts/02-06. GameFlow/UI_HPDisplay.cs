using TMPro;
using UnityEngine;
using VInspector;

public class UI_HPDisplay : MonoBehaviour
{
    private const string HP_TEXT_FORMAT = "{0} / {1}";

    [Foldout("Hierarchy")]
    [SerializeField]
    private TextMeshProUGUI _hpText;

    private bool _isInitialized;

    #region Unity Lifecycle Methods
    private void OnEnable()
    {
        InitHPDisplay();
    }

    // EventManager가 있는 PersistentScene이 이 UI가 속한 씬보다 늦게 초기화되면
    // OnEnable 시점에는 EventManager가 null이다. 모든 Awake가 끝난 Start에서 한 번 더 시도한다.
    private void Start()
    {
        InitHPDisplay();
    }

    private void OnDisable()
    {
        RemoveEventListeners();
    }
    #endregion

    #region Event Handlers
    private void OnLifeChanged()
    {
        RefreshHPText();
    }
    #endregion

    #region Logic
    // OnEnable과 Start 양쪽에서 호출되므로 중복 등록을 플래그로 막는다.
    private void InitHPDisplay()
    {
        if (_isInitialized || EventManager.Instance == null)
        {
            return;
        }

        EventManager.Instance.AddEventListener(EEventType.LifeChanged, OnLifeChanged);
        _isInitialized = true;

        RefreshHPText();
    }

    // 숫자 인자를 받는 SetText는 문자열을 새로 만들지 않아 HP가 바뀔 때마다 GC가 생기지 않는다.
    private void RefreshHPText()
    {
        LifeManager lifeManager = LifeManager.Instance;
        _hpText.SetText(HP_TEXT_FORMAT, lifeManager.CurrentHP, lifeManager.MaxHP);
    }

    private void RemoveEventListeners()
    {
        if (!_isInitialized)
        {
            return;
        }

        _isInitialized = false;
        if (EventManager.HasInstance)
        {
            EventManager.Instance.RemoveEventListener(EEventType.LifeChanged, OnLifeChanged);
        }
    }
    #endregion
}
