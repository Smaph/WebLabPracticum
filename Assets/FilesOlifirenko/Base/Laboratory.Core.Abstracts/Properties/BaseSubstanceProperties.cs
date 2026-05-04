using System.Collections.Generic;
using Laboratory.Core.Laboratory.Core.Enums;
using UnityEngine;

namespace Assets.Base.Laboratory.Core.Abstracts.Properties
{
    /// <summary>
    /// Базовый класс вещества
    /// </summary>
    public class BaseSubstanceProperties : MonoBehaviour
    {
        /// <summary>
        /// Цвет
        /// </summary>
        public Color ForeColor;

        /// <summary>
        /// Градиентный цвет
        /// </summary>
        public Gradient GardColor;

        /// <summary>
        /// HDR цвет
        /// </summary>
        [ColorUsage(true, true)]
        public Color HDRColor;

        [ColorUsage(true, true)]
        public Gradient HDRGradColor;
        /// <summary>
        /// Прозрачность
        /// </summary>
        public float Alpha;

        /// <summary>
        /// Скорость изменения цвета
        /// </summary>
        public float SpeedOfColoring;

        /// <summary>
        /// Тип
        /// </summary>
        public TypesEnum TypeSubstance;

        /// <summary>
        /// Позиция в стопке
        /// </summary>
        public int ZOrder;

        /// <summary>
        /// Общая масса, г
        /// </summary>
        public float GenWeightG;

        /// <summary>
        /// Масса растворителя
        /// </summary>
        public float WeightSoluteG;

        /// <summary>
        /// Масса растворенных веществ
        /// </summary>
        public List<float> SubstWeightG;

        /// <summary>
        /// Имя
        /// </summary>
        public string Name;

        /// <summary>
        /// Имя растворителя
        /// </summary>
        public string NameSolute;

        /// <summary>
        /// Имена растворенных веществ
        /// </summary>
        public List<string> NameSubst;

        /// <summary>
        /// Техническое поле
        /// </summary>
        public string Tag;

        /// <summary>
        /// Подсказка
        /// </summary>
        public string Tip;
    }
}
