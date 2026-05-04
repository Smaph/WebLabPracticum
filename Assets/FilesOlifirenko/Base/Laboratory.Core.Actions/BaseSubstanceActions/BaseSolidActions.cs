using UnityEngine;
using Assets.Base.Laboratory.Core.Abstracts.Properties;

namespace Assets.Base.Laboratory.Core.Actions.BaseSubstanceActions
{
    /// <summary>
    /// Базовые действия с твердыми веществами
    /// </summary>
    public static class BaseSolidActions
    {
        /// <summary>
        /// Рандомно переместить объект
        /// </summary>
        /// <param name="gameObject">Объект</param>
        /// <param name="range">Область рандома</param>
        /// <param name="speed">Скорость</param>
        public static void RandomMoveObject(GameObject gameObject, float range, float speed)
        {
            var randX = Random.Range(-range, range);
            var randZ = Random.Range(-range, range);
            var vector = new Vector3(randX, gameObject.transform.position.y, randZ);

            gameObject.transform.position = Vector3.MoveTowards(gameObject.transform.position, vector, Time.deltaTime / speed);
        }

        /// <summary>
        /// Переместить объект
        /// </summary>
        /// <param name="gameObject"></param>
        public static void RandomMoveObject(GameObject gameObject)
        {
            var vector = gameObject.GetComponent<BaseSolidProperties>().VectorRange;
            var speed = gameObject.GetComponent<BaseSolidProperties>().SpeedMove;
            var position = gameObject.transform.position;

            var randX = Random.Range(position.x - vector.x, position.x + vector.x);
            var randY = Random.Range(position.y - vector.y, position.y + vector.y);
            var randZ = Random.Range(position.z - vector.z, position.z + vector.z);

            var targetVector = new Vector3(randX, randY, randZ);

            gameObject.transform.position = Vector3.MoveTowards(gameObject.transform.position, targetVector, Time.deltaTime / speed);
        }

        public static void RandomMoveObject(GameObject gm, Vector3 point)
        {
            var speed = gm.GetComponent<BaseSolidProperties>().SpeedMove;
            gm.transform.position = Vector3.MoveTowards(gm.transform.position, point, Time.deltaTime / speed);

        }

        public static Vector3 GetRandTargetVector(GameObject gm,Vector3 point)
        {
            
            var vector = gm.GetComponent<BaseSolidProperties>().VectorRange;
            var randX = Random.Range(point.x - vector.x, point.x + vector.x);
            var randY = Random.Range(point.y - vector.y, point.y + vector.y);
            var randZ = Random.Range(point.z - vector.z, point.z + vector.z);
            var targetVector = new Vector3(randX, randY, randZ);
            return targetVector;
        }

        /// <summary>
        /// Появление
        /// </summary>
        /// <param name="gameObject"></param>
        public static void AppearObject(GameObject gameObject)
        {
            var transparency = gameObject.GetComponent<BaseSolidProperties>().AppearTransparency;
            var speed = gameObject.GetComponent<BaseSolidProperties>().AppearSpeed;
            var currentColor = gameObject.GetComponent<Renderer>().material.color;

            Color color = new Color(currentColor.r, currentColor.g, currentColor.b, transparency);
            BaseColorActions.ChangeColor(gameObject, color, speed);
        }

        public static void DecreaseSolid(GameObject gm)
        {
            var speedOfDecrease = gm.GetComponent<BaseSolidProperties>().SpeedOfDecrease;
            var tmpScale = gm.transform.localScale;
            if(tmpScale.x > 0)
            {
                tmpScale.x -= speedOfDecrease / 1000;
                tmpScale.y -= speedOfDecrease / 1000;
                tmpScale.z -= speedOfDecrease / 1000;
                gm.transform.localScale = tmpScale;
            }
        }
       
    }
}
