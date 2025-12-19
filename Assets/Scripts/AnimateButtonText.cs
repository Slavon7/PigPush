using UnityEngine;

public class AnimateButtonText : MonoBehaviour
{
    public Animator textAnimator; // Animator, привязанный к тексту кнопки

    public void PlayTextAnimation()
    {
        textAnimator.SetTrigger("Play"); // Установите триггер для анимации
    }
}