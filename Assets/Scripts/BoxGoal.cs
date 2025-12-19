using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BoxGoal : MonoBehaviour
{
    [SerializeField] private BoxGoalManager boxGoalManager;
    private HashSet<Push> objectsOnGoal = new HashSet<Push>();
    public string colorID; // Цвет зоны цели

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("ObjToPush"))
        {
            Push pushObject = other.GetComponent<Push>();
            // Проверяем, совпадает ли цвет бочки с цветом зоны
            if (pushObject != null && pushObject.colorID == colorID && !objectsOnGoal.Contains(pushObject))
            {
                StartCoroutine(CheckIfStopped(pushObject));
            }
        }
    }

    private IEnumerator CheckIfStopped(Push pushObject)
    {
        while (pushObject.IsMoving())
        {
            yield return null;
        }
        objectsOnGoal.Add(pushObject);
        boxGoalManager.BoxInGoal();
        
        // Меняем цвет спрайта
        SpriteRenderer spriteRenderer = pushObject.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(122 / 255f, 122 / 255f, 122 / 255f); // RGB (122, 122, 122)
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("ObjToPush"))
        {
            Push pushObject = other.GetComponent<Push>();
            if (pushObject != null && pushObject.colorID == colorID && objectsOnGoal.Contains(pushObject))
            {
                objectsOnGoal.Remove(pushObject);
                boxGoalManager.BoxOutGoal();
                
                // Возвращаем цвет спрайта в белый
                SpriteRenderer spriteRenderer = pushObject.GetComponent<SpriteRenderer>();
                if (spriteRenderer != null)
                {
                    spriteRenderer.color = new Color(255 / 255f, 255 / 255f, 255 / 255f); // RGB (255, 255, 255)
                }
            }
        }
    }
}