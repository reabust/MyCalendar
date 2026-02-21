using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MyCalendar
{
   internal class Ctrl_Date_Picker : System.Windows.Forms.TextBox
   {
      private static Keys[] NumberEnterCtrl_OK => new Keys[] {
            Keys.NumPad0, Keys.NumPad1, Keys.NumPad2, Keys.NumPad3, Keys.NumPad4, Keys.NumPad5
            , Keys.NumPad6, Keys.NumPad7, Keys.NumPad8, Keys.NumPad9
            , Keys.D0, Keys.D1, Keys.D2, Keys.D3, Keys.D4, Keys.D5, Keys.D6, Keys.D7, Keys.D8, Keys.D9
            , Keys.Enter, Keys.Left, Keys.Right };

      // Constructor
      public Ctrl_Date_Picker()
      {
         this.MinimumSize = new System.Drawing.Size(200, 10);
         this.MaxLength = 10; // Format: yyyy-MM-dd
         this.Text = DateTime.Now.ToString("yyyy-MM-dd");
         this.SelectionStart = 0; // Start with the caret at the beginning
         this.SelectionLength = 1;
        
      }

      // Corrected method signature for overriding OnKeyDown

      protected override void OnKeyPress(KeyPressEventArgs e)
      {
         base.OnKeyPress(e);
         //this.SelectionLength = 1;
         //// Allow only digits and '-' character
         //if (!char.IsDigit(e.KeyChar) && e.KeyChar != '-' && e.KeyChar != Tab)
         //{
         //   e.Handled = true; // Prevents the character from being entered
         //}
      }

      protected override void OnEnter(EventArgs e)
      {
         base.OnEnter(e);
         this.SelectionLength = 1; // Ensure the selection length is set to 1 when entering the control
      }
      private DateTime m_DateTime;
      protected override void OnKeyDown(KeyEventArgs e)
      {
         base.OnKeyDown(e);
         if (!NumberEnterCtrl_OK.Contains(e.KeyCode))
         {
            e.SuppressKeyPress = true; // Prevents the key from being processed further
         }
         if (DateTime.TryParse(this.Text, out DateTime parsedDate))
         {
            m_DateTime = parsedDate;
         }
         else
         {
            // If the text is not a valid date, reset to today's date
            this.Text = DateTime.Now.ToString("yyyy-MM-dd");
            this.SelectionStart = 0; // Reset caret position
         }
      }
      protected override void OnKeyUp(KeyEventArgs e)
      {
         base.OnKeyUp(e);
         int caretPosition = this.SelectionStart;
         if (caretPosition == 4 || caretPosition == 7)
         {
            if (e.KeyCode != Keys.Left)
               this.SelectionStart = caretPosition + 1; // Move caret after the inserted '-'
         } else if (caretPosition == 5 || caretPosition == 8)
         {
            if (e.KeyCode != Keys.Right)
               this.SelectionStart = caretPosition - 2; // Keep caret at the same position if left arrow is pressed
         } else if (caretPosition == 10)
         {
            this.SelectionStart = 9;
         }
         if (e.KeyCode != Keys.Left)
         {
            this.SelectionLength = 1; // Ensure the selection length is set to 1 after key up
         }
      }
      protected override void OnTextChanged(EventArgs e)
      {
         base.OnTextChanged(e);
         if (!DateTime.TryParse(this.Text, out DateTime _))
         {
            // If the text is not a valid date, reset the text to today's date
            int caretPosition = this.SelectionStart;
            this.Text = m_DateTime.ToString("yyyy-MM-dd");
            this.SelectionStart = caretPosition; // Restore caret position
         }
         this.SelectionLength = 1;
      }
   }
}
