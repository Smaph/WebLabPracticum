using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonHandler : MonoBehaviour
{
    public void OpenSubMenu(GameObject subName, GameObject parant)// ‘ункци€ дл€ открыти€ подменю и закрыти€ текущего меню 
    {
        
        subName.SetActive(true);//subname = им€ объекта представл€ющего подраздел; метод активирует объект
        gameObject.SetActive(false);//скрытие объекта главного меню
    }
    public void OpenScenes(string name)// открытие сцены(перемещение в другое помещение с другими лабораторками)
    {
        SceneManager.LoadScene(name);
    }
    public void ShowNewLaba(GameObject Laba)// активаци€ новой лабы, деактиваци€ выполноненной
    {
        Laba.SetActive(true);
        gameObject.SetActive(false);
    }
}
