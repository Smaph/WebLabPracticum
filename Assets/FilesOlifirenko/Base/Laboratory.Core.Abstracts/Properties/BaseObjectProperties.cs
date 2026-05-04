using System.Collections.Generic;
using UnityEngine;

namespace Assets.Base.Laboratory.Core.Abstracts.Properties
{
    /// <summary>
    /// Базовые свойства объектов
    /// </summary>
    public class BaseObjectProperties : MonoBehaviour
    {
        /// <summary>
        /// Дочерние объекты
        /// </summary>
        public List<GameObject> ChildObjects;

        /// <summary>
        /// Дочерние частицы
        /// </summary>
        public List<ParticleSystem> ChildParticles;
    }
}
