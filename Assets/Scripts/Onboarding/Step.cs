using System;
using UnityEngine;
using UnityEngine.UI;

namespace Onboarding
{
    [Serializable]
    public class Step
    {
        public int StepNumber;
        public Button Button;
        public GameObject Pointer;
        public int ColorId;
        public bool IsColorStep;
        public int ShapeId;
        public bool IsShapeStep;
        public bool StepCompleted;
    }
}