using AttackingFigures;
using Config;
using Libraries;
using Shared.Model;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private int _capacirySpawnPoint;
    [SerializeField] private PoolSpawnPoint _poolSpawnPoint;
    [SerializeField] private GameObject _spawnPointPrefab;
    [SerializeField] private int _capasityTargetPoint;
    [SerializeField] private PoolTargetPoint _poolTargetPoint;
    [SerializeField] private GameObject _targetPointPrefab;
    [SerializeField] private int _capacityAttacingFigure;
    [SerializeField] private PoolAttackingFigure _poolAttackingFigure;
    [SerializeField] private GameObject _attackingFigurePrefab;
    [SerializeField] private int _distanceTarget;
    
    private int _maxCountColorsForFigure;
    private int _maxCountShapeForFigure;

    private GameObject _currentSpawnPoint;
    private Transform _targetPoint;
    private int _spawnPointNumber;
    private int _currentColorID;
    private int _currentShapeID;
    private float _elapsedTime = 0;
    private float _speedAttackingFigure;
    private float _secondsBetweenSpawn;
    private bool _onboardingMode = false;

    private PoolColor _sessionPoolColor;
    private PoolShape _sessionPoolShape;

    public void SetSessionConfig(LevelConfig levelConfig, ColorEntity[] availableColors, ShapeEntity[] availableShapes)
    {
        _sessionPoolColor = new PoolColor()
        {
            _colorsLibrary = availableColors
        };

        _sessionPoolShape = new PoolShape()
        {
            _shapeLibrary = availableShapes
        };

        _secondsBetweenSpawn = levelConfig.secondsBetweenSpawn;
        _maxCountColorsForFigure = availableColors.Length;
        _maxCountShapeForFigure = availableShapes.Length;
        _speedAttackingFigure = levelConfig.speed;
        
        _poolSpawnPoint.InitializedAndSet(_spawnPointPrefab, _capacirySpawnPoint, _distanceTarget);
        _poolAttackingFigure.Initialize(_attackingFigurePrefab, _capacityAttacingFigure, _sessionPoolShape, _sessionPoolColor);
        _poolTargetPoint.Initialize(_targetPointPrefab, _capasityTargetPoint);
    }

    private void Update()
    {
        if (!_onboardingMode)
        {
            _elapsedTime += Time.deltaTime;

            if (_elapsedTime >= _secondsBetweenSpawn)
            {
                if (_poolAttackingFigure.TryGetAttackingFigure(out GameObject attackingFigure))
                {
                    _elapsedTime = 0;

                    _spawnPointNumber = Random.Range(0, _capacirySpawnPoint);
                    _currentSpawnPoint = _poolSpawnPoint.GetSpawnPoint(_spawnPointNumber);

                    _currentColorID = Random.Range(0, _maxCountColorsForFigure);
                    _currentShapeID = Random.Range(0, _maxCountShapeForFigure);
                    var currentColor = _sessionPoolColor.GetColor(_currentColorID);
                    var currentShape = _sessionPoolShape.GetShape(_currentShapeID);
                    _targetPoint = SetTargetPoint(_currentSpawnPoint.transform);

                    if (_targetPoint != null)
                    {
                        SetAttackingFigure(attackingFigure, _currentSpawnPoint.transform, _targetPoint, currentColor,
                            currentShape);
                    }
                }
            }
        }
    }

    public void SetOnboardingMode(bool onboardingMode) => _onboardingMode = onboardingMode;

    public void RunAttackingFigure(int colorId, int shapeId)
    {
        if (_poolAttackingFigure.TryGetAttackingFigure(out GameObject attackingFigure))
        {
            _spawnPointNumber = Random.Range(0, _capacirySpawnPoint);
            _currentSpawnPoint = _poolSpawnPoint.GetSpawnPoint(_spawnPointNumber);

            var currentColor = _sessionPoolColor.GetColor(colorId);
            var currentShape = _sessionPoolShape.GetShape(shapeId);

            _targetPoint = SetTargetPoint(_currentSpawnPoint.transform);

            if (_targetPoint != null)
            {
                SetAttackingFigure(attackingFigure, _currentSpawnPoint.transform, _targetPoint, currentColor,
                    currentShape);
            }
        }
    }

    private Transform SetTargetPoint(Transform spawnPoint)
    {
        if (_poolTargetPoint.TryGetTargetPoint(out GameObject targetPoint))
        {
            targetPoint.SetActive(true);
            targetPoint.transform.position = new Vector3(-spawnPoint.position.x, -spawnPoint.position.y);
            return targetPoint.transform;
        }
        else
        {
            return null;
        }
    }

    private void SetAttackingFigure(GameObject attackingFigure, Transform spawnPoint, Transform targetPoint, ColorEntity color, ShapeEntity shape)
    {
        attackingFigure.transform.position = spawnPoint.position;
        var attackingFigureMuver = attackingFigure.GetComponent<AttackingFigureMover>();
        attackingFigureMuver.SetTarget(targetPoint);
        attackingFigureMuver.SetSpeed(_speedAttackingFigure);
        
        var figureChanger = attackingFigure.GetComponent<FigureChanger>();
        figureChanger.ChangeColor(color);
        figureChanger.ChangeShape(shape);

        attackingFigure.SetActive(true);
    }
}
