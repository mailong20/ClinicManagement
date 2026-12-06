using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace Library.AppCore.CustomControls
{
    public static class CustomControlUtils
    {
        //Tú - Đổ data source cho combobox từ Enums
        public static void FillByEnum<TEnum>(this ComboBox objCombobox, TEnum defaultValue) where TEnum : struct, IConvertible
        {
            objCombobox.DisplayMember = "DisplayText";
            objCombobox.ValueMember = "BehideValue";
            objCombobox.DataSource = EnumToList<TEnum>();

            objCombobox.SelectedValue = Convert.ToInt32(defaultValue);

        }

        private static List<dynamic> EnumToList<TEnum>() where TEnum : struct, IConvertible
        {
            List<object> result = new List<object>();
            foreach (var @enum in Enum.GetValues(typeof(TEnum)))
            {
                MemberInfo memberInfo =
                typeof(TEnum).GetMember(@enum.ToString()).First();

                string displayText = ((TEnum)@enum).ToString();

                var descriptionAttributes =
                 memberInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);

                if (descriptionAttributes != null && descriptionAttributes.Length > 0)
                {
                    displayText = ((DescriptionAttribute)descriptionAttributes.FirstOrDefault()).Description;
                }

                result.Add(new
                {
                    DisplayText = displayText,
                    BehideValue = Convert.ToInt32(((TEnum)@enum))
                });
            }
            return result;
        }
    }
    
}
