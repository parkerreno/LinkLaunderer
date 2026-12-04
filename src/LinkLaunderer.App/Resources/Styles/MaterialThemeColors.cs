namespace LinkLaunderer
{
    /// <summary>
    /// Replaces the template palette with the device's Material You colors when they
    /// are available, so the app follows the user's wallpaper-based system theme.
    /// </summary>
    public class MaterialThemeColors : ResourceDictionary
    {
        public MaterialThemeColors()
        {
#if ANDROID
            AndroidMaterialColors.Apply(this);
#endif
        }
    }
}
