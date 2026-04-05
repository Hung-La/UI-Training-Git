using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace LightDarkThemeMode
{
    class AppTheme
    {
        public static void ChangeTheme(Uri ThemeUri)
        {
            ResourceDictionary Theme = new ResourceDictionary() { Source = ThemeUri };
            var dictionaries = App.Current.Resources.MergedDictionaries;

            if (dictionaries.Count != 0)
            {
                var dictToRemove = App.Current.Resources.MergedDictionaries
                                    .FirstOrDefault(d => d.Source != null &&
                                    d.Source.OriginalString == "Themes/Dark.xaml");
                App.Current.Resources.MergedDictionaries.Remove(dictToRemove);

                dictToRemove = App.Current.Resources.MergedDictionaries
                                    .FirstOrDefault(d => d.Source != null &&
                                    d.Source.OriginalString == "Themes/Light.xaml");
                App.Current.Resources.MergedDictionaries.Remove(dictToRemove);
            }

            App.Current.Resources.Clear();

            App.Current.Resources.MergedDictionaries.Add(Theme);

        }
    }
}
