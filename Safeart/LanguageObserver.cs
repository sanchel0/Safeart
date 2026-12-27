using BE;
using Newtonsoft.Json;
using Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace Safeart
{
    public class LanguageObserver : ILanguageObserver
    {
        private readonly Page page;
        private Dictionary<string, string> translations = new Dictionary<string, string>();
        private static Dictionary<string, string> englishTranslationsCache;
        private static readonly object englishCacheLock = new object();

        public LanguageObserver(Page page)
        {
            this.page = page;
        }

        public void UpdateLanguage(Language language)
        {
            LoadTranslations(language);
            UpdatePageTexts();
        }

        // Agregá esto dentro de LanguageObserver.cs
        public Dictionary<string, string> GetTranslationsDictionary()
        {
            return translations;
        }

        private void LoadTranslations(Language language)
        {
            string jsonFilePath = HttpContext.Current.Server.MapPath($"~/App_Data/Languages/{language.ToString()}.json");
            string jsonContent = File.ReadAllText(jsonFilePath);

            translations = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonContent);
        }

        public string GetTranslation(string key)
        {
            return translations.TryGetValue(key, out var translated) ? translated : key;
            //Si la clave key no se encuentra en el diccionario translations,
            //el método devuelve la misma clave que se pasó como parámetro.
        }

        public string GetTranslation(Enum enumValue)
        {
            return GetTranslation(enumValue.ToString());
        }

        public Dictionary<string, string> GetEnglishTranslationsDictionary()
        {
            if (englishTranslationsCache != null)
            {
                return englishTranslationsCache;
            }

            lock (englishCacheLock)
            {
                if (englishTranslationsCache == null)
                {
                    string enPath = HttpContext.Current.Server.MapPath($"~/App_Data/Languages/{Language.en}.json");
                    if (File.Exists(enPath))
                    {
                        string jsonContent = File.ReadAllText(enPath);
                        englishTranslationsCache = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonContent)
                                                 ?? new Dictionary<string, string>();
                    }
                    else
                    {
                        englishTranslationsCache = new Dictionary<string, string>();
                    }
                }
            }

            return englishTranslationsCache;
        }

        [DebuggerStepThrough]
        private void UpdatePageTexts()
        {
            if (page.Master != null)
            {
                UpdateControlsRecursive(page.Master.Controls);
            }
            // Recorrer los controles de la página y actualizar los textos
            foreach (Control control in page.Controls)
            {
                if (control is System.Web.UI.WebControls.Label label && translations.TryGetValue(label.Text, out string labelText))
                {
                    label.Text = labelText;
                }
                else if (control is Button button && translations.TryGetValue(button.Text, out string buttonText))
                {
                    button.Text = buttonText;
                }
                else if (control is CheckBox checkBox && translations.TryGetValue(checkBox.Text, out string checkboxText))
                {
                    checkBox.Text = checkboxText;
                }
                else if (control is HyperLink hyperlink && translations.TryGetValue(hyperlink.Text.Trim(), out string hyperlinkText))
                {
                    hyperlink.Text = hyperlinkText;
                }
                else if (control is LinkButton linkButton && translations.TryGetValue(linkButton.Text.Trim(), out string linkButtonText))
                {
                    linkButton.Text = linkButtonText;
                }
                else if (control is GridView gridView)
                {
                    if (!string.IsNullOrEmpty(gridView.EmptyDataText) &&
                        translations.TryGetValue(gridView.EmptyDataText, out string emptyText))
                    {
                        gridView.EmptyDataText = emptyText;
                    }
                }
                else if (control is HtmlGenericControl html)
                {
                    string literalText = string.Concat(html.Controls.OfType<LiteralControl>().Select(lit => lit.Text)).Trim();

                    if (translations.TryGetValue(literalText, out string translatedText))
                    {
                        html.Controls.Clear();
                        html.Controls.Add(new LiteralControl(translatedText));
                    }

                }
                if (page.Header != null && page.Header.Title != null)
                {
                    string title = page.Header.Title.Trim();
                    if (translations.TryGetValue(title, out string translatedTitle))
                    {
                        page.Header.Title = translatedTitle;
                    }
                }
                if (control.HasControls())
                {
                    UpdateControlsRecursive(control.Controls);
                }
            }
        }
        [DebuggerStepThrough]
        private void UpdateControlsRecursive(ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is BaseValidator validator)
                {
                    // ErrorMessage (el que aparece en el summary o junto al control)
                    if (!string.IsNullOrEmpty(validator.ErrorMessage) &&
                        translations.TryGetValue(validator.ErrorMessage.Trim(), out string errMsg))
                    {
                        validator.ErrorMessage = errMsg;
                    }

                    // Text (si lo usás, ej: Text="*")
                    if (!string.IsNullOrEmpty(validator.Text) &&
                        translations.TryGetValue(validator.Text.Trim(), out string valText))
                    {
                        validator.Text = valText;
                    }
                }
                if (control is System.Web.UI.WebControls.Label label && translations.TryGetValue(label.Text, out string labelText))
                {
                    label.Text = labelText;
                }
                else if (control is Button button && translations.TryGetValue(button.Text, out string buttonText))
                {
                    button.Text = buttonText;
                }
                else if (control is TextBox textBox)
                {
                    // Traducir Placeholder si existe
                    if (!string.IsNullOrEmpty(textBox.Attributes["placeholder"]) &&
                        translations.TryGetValue(textBox.Attributes["placeholder"], out string placeholderText))
                    {
                        textBox.Attributes["placeholder"] = placeholderText;
                    }
                }
                else if (control is HyperLink hyperlink && translations.TryGetValue(hyperlink.Text.Trim(), out string hyperlinkText))
                {
                    hyperlink.Text = hyperlinkText;
                }
                else if (control is LinkButton linkButton && translations.TryGetValue(linkButton.Text.Trim(), out string linkButtonText))
                {
                    linkButton.Text = linkButtonText;
                }
                else if (control is DropDownList dropDownList)
                {
                    foreach (ListItem item in dropDownList.Items)
                    {
                        if (translations.TryGetValue(item.Text, out string translatedText))
                        {
                            item.Text = translatedText;
                        }
                    }
                }
                else if (control is CheckBox checkBox && translations.TryGetValue(checkBox.Text, out string checkboxText))
                {
                    checkBox.Text = checkboxText;
                }
                else if (control is GridView gridView)
                {
                    if (!string.IsNullOrEmpty(gridView.EmptyDataText) &&
                        translations.TryGetValue(gridView.EmptyDataText, out string emptyText))
                    {
                        gridView.EmptyDataText = emptyText;
                    }
                }
                else if (control is HtmlAnchor anchor && translations.TryGetValue(anchor.InnerText.Trim(), out string anchorText))
                {
                    anchor.InnerText = anchorText;
                }
                else if (control is HtmlButton htmlButton && translations.TryGetValue(htmlButton.InnerText.Trim(), out string htmlBtnText))
                {
                    htmlButton.InnerText = htmlBtnText;
                }
                else if (control is HtmlInputButton inputButton && translations.TryGetValue(inputButton.Value.Trim(), out string inputBtnText))
                {
                    inputButton.Value = inputBtnText;
                }
                else if (control is HtmlGenericControl html)
                {
                    string literalText = string.Concat(html.Controls.OfType<LiteralControl>().Select(lit => lit.Text)).Trim();

                    if (translations.TryGetValue(literalText, out string translatedText))
                    {
                        html.Controls.Clear();
                        html.Controls.Add(new LiteralControl(translatedText));
                    }

                }
                if (page.Header != null && page.Header.Title != null)
                {
                    string title = page.Header.Title.Trim();
                    if (translations.TryGetValue(title, out string translatedTitle))
                    {
                        page.Header.Title = translatedTitle;
                    }
                }
                if (control.HasControls())
                {
                    UpdateControlsRecursive(control.Controls);
                }
            }
        }
    }
}