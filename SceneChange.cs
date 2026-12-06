using UnityEngine;
using UnityEditor.SceneManagement; // Подключаем пространство имён для работы со сценами в редакторе

public class SceneChange : MonoBehaviour
{
    // Поле для хранения имени перезапускаемой сцены
    public string sceneName;

    // Метод, который исполняется, когда игрок входит в область триггера
    private void OnTriggerEnter(Collider other)
    {
        // Перезапускаем сцену
        EditorSceneManager.LoadScene(sceneName);
    }
}