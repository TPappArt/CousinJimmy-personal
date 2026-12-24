using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WildDevExtensions
{
    public static Color ReturnColorByRGBA(float r, float g, float b, float a)
    {
        return new Color(r / 255f, g / 255f, b / 255f, a / 255f);
    }

    public static int ReturnIntDigit(int value, int digitIndex)
    {
        while (digitIndex-- > 0)
        {
            value /= 10;
        }
        return (value % 10);
    }

    public static bool IsConectedToInternet()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            return false;
        }

        return true;
    }
}
