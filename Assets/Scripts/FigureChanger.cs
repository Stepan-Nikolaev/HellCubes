using Shared.Model;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class FigureChanger : MonoBehaviour
{
    private MeshRenderer _currentFigureRenderer;
    private MeshFilter _currentFigureMesh;

    private ShapeEntity _currentShape;
    private ColorEntity _currentColor;

    private void Awake()
    {
        _currentFigureRenderer = GetComponent<MeshRenderer>();
        _currentFigureMesh = GetComponent<MeshFilter>();
    }

    public void ChangeColor(ColorEntity color)
    {
        _currentColor = color;
        _currentFigureRenderer.material.color = color.Color;
    }

    public void ChangeShape(ShapeEntity shape)
    {
        _currentShape = shape;
        _currentFigureMesh.mesh = shape.Mesh;
    }

    public int GetColorId()
    {
        return _currentColor.Id;
    }

    public int GetShapeId()
    {
        return _currentShape.Id;
    }
}