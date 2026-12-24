using UnityEngine;

// 화면 비율(16:9, 4:3, 21:9)마다 디자이너가 그 비율 캔버스에 그린 x, y, w, h를 RectTransform에 넣는다.
// 값이 캔버스 좌표와 맞으려면 부모 사각형이 루트 캔버스 사각형(앵커 0~1, 오프셋 0)이어야 하고,
// 루트 Canvas Scaler가 Match 1(세로 1080 고정)이어야 한다.
public class UI_AspectRatioRect : MonoBehaviour
{
    private const float WIDTH_16X9 = 1920f;
    private const float WIDTH_4X3 = 1440f;
    private const float WIDTH_21X9 = 2560f;
    private const float REFERENCE_HEIGHT = 1080f;

    [Header("16:9 (1920 x 1080 캔버스, 왼쪽 위 기준 x, y, w, h)")]
    [SerializeField]
    [Tooltip("w나 h가 0이면 빈 칸이다. 16:9 칸도 비면 씬에 놓인 RectTransform을 그대로 쓴다.")]
    private Rect _rect16x9;

    [Header("4:3 (1440 x 1080 캔버스)")]
    [SerializeField]
    [Tooltip("w나 h가 0이면 16:9 값을 쓴다.")]
    private Rect _rect4x3;

    [Header("21:9 (2560 x 1080 캔버스)")]
    [SerializeField]
    [Tooltip("w나 h가 0이면 16:9 값을 쓴다.")]
    private Rect _rect21x9;

    private RectTransform _rectTransform;
    private Canvas.WillRenderCanvases _onPreWillRenderCanvases;
    private int _lastScreenWidth;
    private int _lastScreenHeight;

    private void Awake()
    {
        InitReferences();
    }

    private void OnEnable()
    {
        // 화면 크기는 Screen.SetResolution을 부른 프레임 끝에 바뀌고 알려 주는 이벤트가 없다.
        // preWillRenderCanvases는 매 프레임 캔버스 레이아웃 재빌드 직전에 불려(CanvasScaler도 같은 이벤트를 씀)
        // 여기서 바꾼 값이 같은 프레임에 그려진다. Update 없이, 크기가 그대로인 프레임은 int 비교 둘로 끝난다.
        Canvas.preWillRenderCanvases += _onPreWillRenderCanvases;
        RefreshLayout();
    }

    private void OnDisable()
    {
        Canvas.preWillRenderCanvases -= _onPreWillRenderCanvases;
        _lastScreenWidth = 0;
        _lastScreenHeight = 0;
    }

    private void InitReferences()
    {
        _rectTransform = (RectTransform)transform;
        _onPreWillRenderCanvases = HandlePreWillRenderCanvases;
    }

    private void HandlePreWillRenderCanvases()
    {
        if (Screen.width == _lastScreenWidth && Screen.height == _lastScreenHeight)
        {
            return;
        }

        RefreshLayout();
    }

    private void RefreshLayout()
    {
        _lastScreenWidth = Screen.width;
        _lastScreenHeight = Screen.height;
        if (_lastScreenHeight <= 0)
        {
            return;
        }

        float aspect = (float)_lastScreenWidth / _lastScreenHeight;
        Rect value = GetNearestRect(aspect, out float referenceWidth);
        if (IsEmpty(value))
        {
            value = _rect16x9;
            referenceWidth = WIDTH_16X9;
        }

        if (IsEmpty(value))
        {
            return;
        }

        SetRect(value, referenceWidth);
    }

    private Rect GetNearestRect(float aspect, out float referenceWidth)
    {
        float diff16x9 = Mathf.Abs(aspect - WIDTH_16X9 / REFERENCE_HEIGHT);
        float diff4x3 = Mathf.Abs(aspect - WIDTH_4X3 / REFERENCE_HEIGHT);
        float diff21x9 = Mathf.Abs(aspect - WIDTH_21X9 / REFERENCE_HEIGHT);

        if (diff4x3 < diff16x9 && diff4x3 <= diff21x9)
        {
            referenceWidth = WIDTH_4X3;
            return _rect4x3;
        }

        if (diff21x9 < diff16x9)
        {
            referenceWidth = WIDTH_21X9;
            return _rect21x9;
        }

        referenceWidth = WIDTH_16X9;
        return _rect16x9;
    }

    private void SetRect(Rect value, float referenceWidth)
    {
        // 값은 디자이너 그림의 왼쪽 위 기준으로 받고, 넣을 때만 가로를 가운데 앵커 기준으로 바꾼다.
        // 세 해상도에서는 왼쪽 기준과 결과가 같고, 세 비율 밖 화면이나 빈 칸을 16:9 값으로 채울 때 가운데 요소가 가운데에 남는다.
        // 피벗은 회전, 크기 연출의 중심이라 바꾸지 않고 위치 계산에만 반영한다.
        Vector2 pivot = _rectTransform.pivot;
        Vector2 topCenter = new Vector2(0.5f, 1f);
        _rectTransform.anchorMin = topCenter;
        _rectTransform.anchorMax = topCenter;
        _rectTransform.sizeDelta = new Vector2(value.width, value.height);
        _rectTransform.anchoredPosition = new Vector2(
            value.x + value.width * pivot.x - referenceWidth * 0.5f,
            -(value.y + value.height * (1f - pivot.y)));
    }

    private bool IsEmpty(Rect value)
    {
        return value.width <= 0f || value.height <= 0f;
    }
}
