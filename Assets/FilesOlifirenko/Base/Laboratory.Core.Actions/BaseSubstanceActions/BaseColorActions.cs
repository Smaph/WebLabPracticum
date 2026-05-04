using UnityEngine;

namespace Assets.Base.Laboratory.Core.Actions.BaseSubstanceActions
{
    /// <summary>
    /// Базовые экшны для цвета
    /// </summary>
    public static class BaseColorActions
    {
        /// <summary>
        /// Поменять цвет
        /// </summary>
        /// <param name="gameObject">Объект</param>
        /// <param name="color"></param>
        public static void ChangeColor(GameObject gameObject, Color color)
        {
            gameObject.GetComponent<Renderer>().material.color = color;
        }

        /// <summary>
        /// Поменять цвет
        /// </summary>
        /// <param name="gameObject">Объект</param>
        /// <param name="inheritGameObject">Исходный объект</param>
        public static void ChangeColor(GameObject gameObject, GameObject inheritGameObject)
        {
            gameObject.GetComponent<Renderer>().material.color = inheritGameObject.GetComponent<Renderer>().material.color;
        }

        /// <summary>
        /// Поменять цвет плавно
        /// </summary>
        /// <param name="gameObject">Объект</param>
        /// <param name="color">Цвет</param>
        /// <param name="speed">Скорость</param>
        public static void ChangeColor(GameObject gameObject, Color color, float speed)
        {
            var initiaColor = gameObject.GetComponent<Renderer>().material.color;
            gameObject.GetComponent<Renderer>().material.color = Color.Lerp(initiaColor, color, Mathf.PingPong(Time.time, speed));
        }

        
    }
}
