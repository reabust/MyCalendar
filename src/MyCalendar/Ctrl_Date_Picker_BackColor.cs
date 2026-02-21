using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace MyCalendar
{
    public class Ctrl_Date_Picker_BackColor : DateTimePicker
    {
        private Color _backDisabledColor;
        public Ctrl_Date_Picker_BackColor() : base()
        {
            base.Format = DateTimePickerFormat.Custom;
            base.CustomFormat = "yyyy-MM-dd";
            base.ShowCheckBox = false;
            base.Size = new System.Drawing.Size(95, 20);
            base.MaximumSize = new System.Drawing.Size(95, 20);
            base.MinimumSize = new System.Drawing.Size(95, 20);
            this.MinDate = new DateTime(1970, 1, 1);
            //this.MaxDate = DateTime.Now.Date.AddDays(1);    - RA date remains static on the form this is used; NOT DYNAMIC
            base.Tag = "Check_Is_Dirty";
            //this.SetStyle(ControlStyles.UserPaint, true);
            _backDisabledColor = Color.FromKnownColor(KnownColor.Control);
        }

        #region BACKCOLOR

        /// <summary>
        ///     Gets or sets the background color of the control
        /// </summary>
        [Browsable(true)]
        public override Color BackColor
        {
            get { return Color.Red; }
            set { base.BackColor = value; this.Invalidate(); }
        }

        /// <summary>
        ///     Gets or sets the background color of the control when disabled
        /// </summary>
        [Category("Appearance"), Description("The background color of the component when disabled")]
        [Browsable(true)]
        public Color BackDisabledColor
        {
            get { return _backDisabledColor; }
            set { _backDisabledColor = value; }
        }


        protected override void OnPaint(System.Windows.Forms.PaintEventArgs e)
        {
            Graphics g = this.CreateGraphics();
            //Graphics g = e.Graphics;

            //The dropDownRectangle defines position and size of dropdownbutton block, 
            //the width is fixed to 17 and height to 16. The dropdownbutton is aligned to right
            Rectangle dropDownRectangle = new Rectangle(ClientRectangle.Width - 17, 0, 17, 16);
            Brush bkgBrush;
            ComboBoxState visualState;

            //When the control is enabled the brush is set to Backcolor, 
            //otherwise to color stored in _backDisabledColor
            if (this.Enabled)
            {
                bkgBrush = new SolidBrush(this.BackColor);
                visualState = ComboBoxState.Normal;
            }
            else
            {
                bkgBrush = new SolidBrush(this._backDisabledColor);
                visualState = ComboBoxState.Disabled;
            }

            // Painting...in action

            //Filling the background
            g.FillRectangle(bkgBrush, 0, 0, ClientRectangle.Width, ClientRectangle.Height);

            //Drawing the datetime text
            if (this.ShowCheckBox)
            {
                if (!this.Checked)
                {
                    // If the checkbox is shown and not checked, we draw an empty string
                    g.DrawString(string.Empty, this.Font, Brushes.Black, 0, 2);
                }
                else
                {
                    // If the checkbox is shown and checked, we draw the formatted date value
                    g.DrawString(this.Value.ToString(this.CustomFormat), this.Font, Brushes.Black, 0, 2);
                }
            }
            else
            {
                // Otherwise, we draw the formatted date value
                g.DrawString(this.Value.ToString(this.CustomFormat), this.Font, Brushes.Black, 0, 2);
            }
            g.DrawString(this.Text, this.Font, Brushes.Black, 0, 2);

            //Drawing the dropdownbutton using ComboBoxRenderer
            ComboBoxRenderer.DrawDropDownButton(g, dropDownRectangle, visualState);

            g.Dispose();
            bkgBrush.Dispose();
         base.OnPaint(e);
      }

        #endregion BACKCOLOR

        public void Set_Date_Max_Today()
        {
            this.MaxDate = DateTime.Now.AddHours(1);
        }
        public void Set_Date_Min(int l_Days_Back)
        {
            this.MinDate = DateTime.Now.AddDays(-l_Days_Back);
        }

        public void Set_Date(object dt_Value, bool Is_Nullable = false)
        {
            bool isNull = (dt_Value is null || dt_Value is DBNull || !(dt_Value?.GetType() == typeof(System.DateTime)));
            if (!Is_Nullable && isNull)
            {
                throw new Exception("DateTime Field Is Set To Non-Nullable and Received a Non-Nullable Value FROM SQL.. CONTACT IT!!");
            }

            this.ShowCheckBox = Is_Nullable;

            if (isNull)
            {
                this.Checked = false;
            }
            else
            {
                this.Value = Convert.ToDateTime(dt_Value);
                this.Checked = true;
            }
        }

        //public System.DateTime? Get_Date => ((this.Value == null | !this.Checked) ? default : this.Value);
        public System.DateTime? Get_Date
        {
            get
            {
                if (this.Value == null | !this.Checked)
                {
                    return default;
                }
                else
                {
                    return this.Value;
                }
            }
        }

    }
}
