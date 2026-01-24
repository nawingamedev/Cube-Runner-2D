using CandyCoded.HapticFeedback;

public static class HapticFeedManager
{
    public static void LightFeedback()
    {
        if(MainDataManager.instance.playerMainData.settingData.isHapticOn){
            HapticFeedback.LightFeedback();
        }
    }
    public static void MediumFeedback()
    {
        if(MainDataManager.instance.playerMainData.settingData.isHapticOn){
            HapticFeedback.MediumFeedback();
        }
    }
    public static void HeavyFeedback()
    {
        if(MainDataManager.instance.playerMainData.settingData.isHapticOn){
            HapticFeedback.HeavyFeedback();
        }
    }

}
