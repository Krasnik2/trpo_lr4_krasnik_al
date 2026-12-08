namespace CodedUITestProject1_krasnik
{
    using Microsoft.VisualStudio.TestTools.UITesting.WinControls;
    using Microsoft.VisualStudio.TestTools.UITesting.WpfControls;
    using System;
    using System.Collections.Generic;
    using System.CodeDom.Compiler;
    using Microsoft.VisualStudio.TestTools.UITest.Extension;
    using Microsoft.VisualStudio.TestTools.UITesting;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Keyboard = Microsoft.VisualStudio.TestTools.UITesting.Keyboard;
    using Mouse = Microsoft.VisualStudio.TestTools.UITesting.Mouse;
    using MouseButtons = System.Windows.Forms.MouseButtons;
    using System.Drawing;
    using System.Windows.Input;
    using System.Text.RegularExpressions;


    public partial class UIMap
    {
        public UIMap()
        {
            this.UIMainWindowWindow.UIStartButton.SearchProperties[WpfButton.PropertyNames.AutomationId] = "buttonA_krasnik";
        }
        /// <summary>
        /// SimpleAppTest_krasnik - Используйте "SimpleAppTest_krasnikParams" для передачи параметров в этот метод.
        /// </summary>
        public void ModifiedSimpleAppTest_krasnik()
        {
            #region Variable Declarations
            WinEdit uIИмяEdit = this.UIKrasnikпроводникWindow.UIItemWindow.UISimpleWPFApp_krasnikListItem.UIИмяEdit;
            WpfButton uIStartButton = this.UIMainWindowWindow.UIStartButton;
            WpfCheckBox uICheckBoxCheckBox = this.UIMainWindowWindow.UICheckBoxCheckBox;
            WinButton uIЗакрытьButton = this.UIMainWindowWindow1.UIЗакрытьButton;
            #endregion

            // Двойной щелчок "Имя" надпись
            Mouse.DoubleClick(uIИмяEdit, new Point(26, 22));

            // Щелкните "Start" кнопка
            Mouse.Click(uIStartButton, new Point(43, 19));

            uICheckBoxCheckBox.WaitForControlEnabled();

            // Выбор "CheckBox" флажок
            uICheckBoxCheckBox.Checked = this.SimpleAppTest_krasnikParams.UICheckBoxCheckBoxChecked;

            // Щелкните "Закрыть" кнопка
            Mouse.Click(uIЗакрытьButton, new Point(42, 20));
        }

        public virtual SimpleAppTest_krasnikParams SimpleAppTest_krasnikParams
        {
            get
            {
                if ((this.mSimpleAppTest_krasnikParams == null))
                {
                    this.mSimpleAppTest_krasnikParams = new SimpleAppTest_krasnikParams();
                }
                return this.mSimpleAppTest_krasnikParams;
            }
        }

        private SimpleAppTest_krasnikParams mSimpleAppTest_krasnikParams;
    }
    /// <summary>
    /// Параметры для передачи в "SimpleAppTest_krasnik"
    /// </summary>
    [GeneratedCode("Построитель кодированных тестов ИП", "16.0.32802.440")]
    public class SimpleAppTest_krasnikParams
    {

        #region Fields
        /// <summary>
        /// Выбор "CheckBox" флажок
        /// </summary>
        public bool UICheckBoxCheckBoxChecked = true;
        #endregion
    }
}
