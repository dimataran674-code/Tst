using UnityEngine;

public class Trampoline : MonoBehaviour
{
    // вошёл в триггер
    private void OnTriggerEnter(Collider other)
    {
        // Проверка игрока 
        if (other.CompareTag("Player"))
        {
            
            other.GetComponent<Jump>().jumpStrength = 10;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<Jump>().jumpStrength = 2;
        }
    }
}