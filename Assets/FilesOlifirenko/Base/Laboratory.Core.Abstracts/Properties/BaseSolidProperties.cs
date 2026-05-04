using System.Collections.Generic;
using UnityEngine;

namespace Assets.Base.Laboratory.Core.Abstracts.Properties
{
    /// <summary>
    /// Базовый класс твердого
    /// </summary>
    public class BaseSolidProperties : MonoBehaviour
    {
        /// <summary>
        /// Область перемещения
        /// </summary>
        public Vector3 VectorRange;
        /// <summary>
        /// Скорость
        /// </summary>
        public float SpeedMove;

        /// <summary>
        /// Скорость уменьшения
        /// </summary>
        public float SpeedOfDecrease;

        /// <summary>
        /// Прозрачность при появлении
        /// </summary>
        public float AppearTransparency;

        /// <summary>
        /// Скорость при появлении
        /// </summary>
        public float AppearSpeed;
    }
}