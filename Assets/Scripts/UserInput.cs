using System.Collections.Generic;
using Config;
using Shared.Model;
using UnityEngine;
using UnityEngine.UI;

public class UserInput : MonoBehaviour
{
    private int _maxCountColorsForFigure;
    private int _maxCountShapeForFigure;
    [SerializeField] private FigureChanger _mainFigure;
    [SerializeField] private List<Button> _buttonsChangeColor;
    [SerializeField] private List<Button> _buttonsChangeShape;
    private ColorEntity[] _availableColors;
    private ShapeEntity[] _availableShapes;

    public void SetMainFigureDefault()
    {
        _mainFigure.ChangeColor(_availableColors[0]);
        _mainFigure.ChangeShape(_availableShapes[0]);
    }

    public void StartSession()
    {
        SetButtonChange();
    }

    public void SetColorButtonInputEnable(int colorId)
    {
        _buttonsChangeColor[colorId].gameObject.SetActive(true);
    }

    public void SetShapeButtonInputEnable(int shapeId)
    {
        _buttonsChangeShape[shapeId].gameObject.SetActive(true);
    }
    
    public void SetColorButtonInputDisable(int colorId)
    {
        _buttonsChangeColor[colorId].gameObject.SetActive(false);
    }

    public void SetShapeButtonInputDisable(int shapeId)
    {
        _buttonsChangeShape[shapeId].gameObject.SetActive(false);
    }

    public void ChangeColor(int colorId)
    {
        _mainFigure.ChangeColor(_availableColors[colorId]);
    }
    
    public void ChangeShape(int shapeId)
    {
        _mainFigure.ChangeShape(_availableShapes[shapeId]);
    }

    public void SetSessionConfig(LevelConfig levelConfig,  ColorEntity[] availableColors, ShapeEntity[] availableShapes)
    {
        _availableShapes = availableShapes;
        _availableColors = availableColors;
    }

    private void SetButtonChange()
    {

        for (int i = 0; i < _availableColors.Length; i++)
        {
            _buttonsChangeColor[i].gameObject.SetActive(true);
        }

        for (int i = 0; i < _availableShapes.Length; i++)
        {
            _buttonsChangeShape[i].gameObject.SetActive(true);
        }
    }
}
