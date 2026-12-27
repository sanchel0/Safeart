using Services.Exceptions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;

namespace Safeart
{
    public static class ControlHelper
    {
        public static void UpdateGrid<T>(GridView gridView, List<T> list, params string[] columnNames)
        {
            gridView.DataSource = list;
            HideGridViewColumns(gridView, columnNames);
            gridView.DataBind();
        }

        public static void HideGridViewColumns(GridView gridView, params string[] columnNames)
        {
            foreach (DataControlField column in gridView.Columns)
            {
                if (column is BoundField boundField && columnNames != null)
                {
                    if (System.Array.Exists(columnNames, name => name == boundField.DataField))
                    {
                        column.Visible = false;
                    }
                }
            }
        }

        public static void ClearGrid(GridView gridView)
        {
            gridView.DataSource = null;
            gridView.DataBind();
        }

        public static void EnableControls(params Control[] controls)
        {
            foreach (var control in controls)
            {
                if (control is WebControl webControl)
                {
                    webControl.Enabled = true;
                }
            }
        }

        public static void DisableControls(params Control[] controls)
        {
            foreach (var control in controls)
            {
                if (control is WebControl webControl)
                {
                    webControl.Enabled = false;
                }
            }
        }

        public static void ClearTextBoxes(Control container)
        {
            foreach (Control control in container.Controls)
            {
                if (control is TextBox textBox)
                {
                    textBox.Text = string.Empty;
                }
                else if (control.HasControls())
                {
                    ClearTextBoxes(control); // Recursivo para nested controls
                }
            }
        }

        /*public static void LoadComboBox<T>(DropDownList ddl, List<T> list)
        {
            ddl.DataSource = list;
            ddl.DataBind();
        }*/

        public static void LoadDdl<T>(DropDownList ddl, List<T> list)
        {
            ddl.DataSource = list;
            ddl.DataBind();
        }
        public static void LoadListBox<T>(ListBox listBox, List<T> list)
        {
            listBox.DataSource = list;
            listBox.DataBind();
        }

        public static void LoadListBox<T>(ListBox listBox, List<T> list, string textField, string valueField)
        {
            listBox.DataSource = list;
            listBox.DataTextField = textField;   // el nombre de la propiedad que quieres mostrar
            listBox.DataValueField = valueField; // el valor que quieres usar internamente
            listBox.DataBind();
        }

        public static void LoadDropDownList<T>(DropDownList ddl, List<T> list, string textField, string valueField)
        {
            ddl.DataSource = list;
            ddl.DataTextField = textField;
            ddl.DataValueField = valueField;
            ddl.DataBind();
        }

        public static void SetLabelMessage(Label lbl, string mensaje)
        {
            lbl.Text = mensaje;
        }

        public static void ValidateNotEmpty(params Control[] controls)
        {
            foreach (var control in controls)
            {
                if (control is TextBox textBox && string.IsNullOrWhiteSpace(textBox.Text))
                {
                    throw new ValidationException(ValidationErrorType.IncompleteFields);
                }
                else if (control is DropDownList dropDownList && dropDownList.SelectedItem == null)
                {
                    throw new ValidationException(ValidationErrorType.IncompleteFields);
                }
            }
        }

        public static void ValidateNumeric(params TextBox[] textBoxes)
        {
            foreach (var textbox in textBoxes)
            {
                if (!int.TryParse(textbox.Text, out _))
                {
                    throw new ValidationException(ValidationErrorType.OnlyNumbersAllowed);
                }
            }
        }

        public static void ValidateText(params TextBox[] textboxes)
        {
            foreach (var textbox in textboxes)
            {
                if (!string.IsNullOrEmpty(textbox.Text) && ContainsDigits(textbox.Text))
                {
                    throw new ValidationException(ValidationErrorType.OnlyLettersAllowed);
                }
            }
        }

        private static bool ContainsDigits(string text)
        {
            foreach (char c in text)
            {
                if (char.IsDigit(c)) return true;
            }
            return false;
        }
    }
}