using UnityEngine;
using UnityEngine.UI;

public class MobileHaptics : MonoBehaviour
{
    public Toggle vibrationToggle;
    public static bool VibrationEnabled
    {
        get
        {
            return PlayerPrefs.GetInt("VibrationEnabled", 1) == 1;
        }
    }

    void OnEnable()
    {
        if (vibrationToggle !=null)
        {
            vibrationToggle.SetIsOnWithoutNotify(VibrationEnabled);
        }
    }

    public void SetVibration(bool enabled)
    {
        PlayerPrefs.SetInt("VibrationEnabled", enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void Vibrate()
    {
        if (!VibrationEnabled)
        {
            return;
        }

#if UNITY_IOS || UNITY_ANDROID
        if (SystemInfo.supportsVibration)
        {
            Handheld.Vibrate();
        }
#endif
    }
}
