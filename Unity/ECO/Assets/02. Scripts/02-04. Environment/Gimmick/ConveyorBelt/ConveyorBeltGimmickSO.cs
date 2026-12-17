using UnityEngine;

[CreateAssetMenu(fileName = "GimmickSO_ConveyorBelt", menuName = "Scriptable Objects/Terrain Gimmick/ConveyorBeltGimmickSO")]
public class ConveyorBeltGimmickSO : TerrainGimmickBaseSO
{
    [Tooltip("벨트 둘레가 도는 방향. 윗면에 선 플레이어를 시계방향은 오른쪽, 반시계방향은 왼쪽으로 민다. 옆면은 시계방향이면 왼쪽 옆면 위, 오른쪽 옆면 아래로 민다(반시계방향은 반대).")]
    [SerializeField]
    private EConveyorBeltDirection _direction;

    [Tooltip("쓰지 않는 칸. 벨트가 미는 속도는 지형 엔트리의 Belt Speed에서 벨트마다 정한다.")]
    [SerializeField]
    private float _speed;

    public EConveyorBeltDirection Direction => _direction;
    public float Speed => _speed;

    public override TerrainGimmickBase CreateGimmick(TerrainGimmickEntry entry)
    {
        return new ConveyorBeltGimmick(ActivationType, IsInverted, _direction, entry.BeltSpeed);
    }
}
