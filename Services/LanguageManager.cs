using BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class LanguageManager
    {
        private static LanguageManager _instance; 
        private Language currentLanguage = Language.es;
        private List<ILanguageObserver> observers = new List<ILanguageObserver>();

        // Patrón Singleton para acceso global
        public static LanguageManager Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new LanguageManager();
                return _instance;
            }
        }

        private LanguageManager() { }
        public void RegisterObserver(ILanguageObserver observer)
        {
            observers.Add(observer);
        }

        public void RemoveObserver(ILanguageObserver observer)
        {
            observers.Remove(observer);
        }

        public void ChangeLanguage(Language language)
        {
            /*if (currentLanguage != language)
            {
                currentLanguage = language;
                NotifyObservers();
            }*/
            currentLanguage = language;
            NotifyObservers();
        }

        private void NotifyObservers()
        {
            foreach (var observer in observers)
            {
                observer.UpdateLanguage(currentLanguage);
            }
        }

        public string GetCurrentLanguage()
        {
            return currentLanguage.ToString();
        }
    }

}
