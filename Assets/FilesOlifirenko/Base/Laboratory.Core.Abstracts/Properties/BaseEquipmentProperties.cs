using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Base.Laboratory.Core.Abstracts.Properties
{
    /// <summary>
    /// Базовые свойства оборудования
    /// </summary>
    public class BaseEquipmentProperties : MonoBehaviour
    {
        /// <summary>
        /// Вещества
        /// </summary>
        public List<BaseSubstanceProperties> Substances;

        /// <summary>
        /// Координаты опорных точек
        /// </summary>
        public Vector3 SubstCoord;

        /// <summary>
        /// Масса
        /// </summary>
        public float Weight;

        /// <summary>
        /// Координаты
        /// </summary>
        public Vector3 Coord;

        /// <summary>
        /// Размеры
        /// </summary>
        public Vector3 Size;

        /// <summary>
        /// Прозрачность
        /// </summary>
        public float Alpha;

        /// <summary>
        /// Блокировка объекта
        /// </summary>
        public bool Lock;

        /// <summary>
        /// Блокировка перемещения
        /// </summary>
        public bool LockMove;

        /// <summary>
        /// Блокировка разбивания
        /// </summary>
        public bool LockBreak;

        /// <summary>
        /// Цвет
        /// </summary>
        public Color ForeColor;

        /// <summary>
        /// Имя
        /// </summary>
        public string Name;

        /// <summary>
        /// Техническое поле
        /// </summary>
        public string Tag;

        /// <summary>
        /// Подсказка
        /// </summary>
        public string Tip;

        /// <summary>
        /// Текст
        /// </summary>
        public string Text;
    }
}

