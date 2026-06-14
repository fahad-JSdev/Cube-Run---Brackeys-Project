using UnityEngine;
using UnityEngine.UI;

public class CountScript : MonoBehaviour
{
    private int count = 0;
    public Text textCount;
   public void Increment()
    {
        count++;
        textCount.text = count.ToString();
    }

    public void Decrement()
    {
        count--;
        textCount.text = count.ToString();
    }
}
