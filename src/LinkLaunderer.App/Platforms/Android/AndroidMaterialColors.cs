namespace LinkLaunderer
{
    using Android.Content;
    using Google.Android.Material.Color;
    using Microsoft.Maui.Graphics;
    using AApplication = Android.App.Application;

    internal static class AndroidMaterialColors
    {
        public static void Apply(ResourceDictionary resources)
        {
            if (!DynamicColors.IsDynamicColorAvailable)
            {
                return;
            }

            Context context = AApplication.Context;

            ApplyScheme(resources, context, Resource.Style.ThemeOverlay_Material3_DynamicColors_Light, isDark: false);
            ApplyScheme(resources, context, Resource.Style.ThemeOverlay_Material3_DynamicColors_Dark, isDark: true);
        }

        private static void ApplyScheme(ResourceDictionary resources, Context context, int themeOverlay, bool isDark)
        {
            Context themedContext = DynamicColors.WrapContextIfAvailable(context, themeOverlay);

            if (isDark)
            {
                resources["PrimaryDark"] = GetColor(themedContext, Resource.Attribute.colorPrimary, 0xFFAC99EA);
                resources["PrimaryDarkText"] = GetColor(themedContext, Resource.Attribute.colorOnPrimary, 0xFF242424);
                resources["OffBlack"] = GetColor(themedContext, Resource.Attribute.colorSurface, 0xFF1F1F1F);
                resources["SurfaceContainerDark"] = GetColor(themedContext, Resource.Attribute.colorSurfaceContainer, 0xFF2B2930);
                resources["SurfaceContainerHighestDark"] = GetColor(themedContext, Resource.Attribute.colorSurfaceContainerHighest, 0xFF36343B);
                resources["OnSurfaceDark"] = GetColor(themedContext, Resource.Attribute.colorOnSurface, 0xFFE6E1E5);
                resources["OnSurfaceVariantDark"] = GetColor(themedContext, Resource.Attribute.colorOnSurfaceVariant, 0xFFCAC4D0);
                resources["OutlineDark"] = GetColor(themedContext, Resource.Attribute.colorOutline, 0xFF938F99);
                resources["OutlineVariantDark"] = GetColor(themedContext, Resource.Attribute.colorOutlineVariant, 0xFF49454F);
            }
            else
            {
                resources["Primary"] = GetColor(themedContext, Resource.Attribute.colorPrimary, 0xFF512BD4);
                resources["PrimaryText"] = GetColor(themedContext, Resource.Attribute.colorOnPrimary, 0xFFFFFFFF);
                resources["Secondary"] = GetColor(themedContext, Resource.Attribute.colorSecondaryContainer, 0xFFDFD8F7);
                resources["Tertiary"] = GetColor(themedContext, Resource.Attribute.colorTertiary, 0xFF2B0B98);
                resources["MidnightBlue"] = GetColor(themedContext, Resource.Attribute.colorOnSurface, 0xFF190649);
                resources["Magenta"] = GetColor(themedContext, Resource.Attribute.colorPrimary, 0xFFD600AA);
                resources["Surface"] = GetColor(themedContext, Resource.Attribute.colorSurface, 0xFFFFFFFF);
                resources["SurfaceContainer"] = GetColor(themedContext, Resource.Attribute.colorSurfaceContainer, 0xFFF3EDF7);
                resources["SurfaceContainerHighest"] = GetColor(themedContext, Resource.Attribute.colorSurfaceContainerHighest, 0xFFE6E0E9);
                resources["OnSurface"] = GetColor(themedContext, Resource.Attribute.colorOnSurface, 0xFF1D1B20);
                resources["OnSurfaceVariant"] = GetColor(themedContext, Resource.Attribute.colorOnSurfaceVariant, 0xFF49454F);
                resources["Outline"] = GetColor(themedContext, Resource.Attribute.colorOutline, 0xFF79747E);
                resources["OutlineVariant"] = GetColor(themedContext, Resource.Attribute.colorOutlineVariant, 0xFFCAC4D0);
            }
        }

        private static Color GetColor(Context context, int attribute, uint fallback)
        {
            int color = MaterialColors.GetColor(context, attribute, unchecked((int)fallback));
            return Color.FromInt(color);
        }
    }
}
