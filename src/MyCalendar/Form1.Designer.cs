namespace MyCalendar
{
   partial class Form1
   {
      /// <summary>
      /// Required designer variable.
      /// </summary>
      private System.ComponentModel.IContainer components = null;

      /// <summary>
      /// Clean up any resources being used.
      /// </summary>
      /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
      protected override void Dispose(bool disposing)
      {
         if (disposing && (components != null))
         {
            components.Dispose();
         }
         base.Dispose(disposing);
      }

      #region Windows Form Designer generated code

      /// <summary>
      /// Required method for Designer support - do not modify
      /// the contents of this method with the code editor.
      /// </summary>
      private void InitializeComponent()
      {
         this.ctrl_Date_Picker1 = new MyCalendar.Ctrl_Date_Picker();
         this.SuspendLayout();
         // 
         // ctrl_Date_Picker1
         // 
         this.ctrl_Date_Picker1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F);
         this.ctrl_Date_Picker1.Location = new System.Drawing.Point(595, 130);
         this.ctrl_Date_Picker1.MaxLength = 10;
         this.ctrl_Date_Picker1.MinimumSize = new System.Drawing.Size(200, 10);
         this.ctrl_Date_Picker1.Name = "ctrl_Date_Picker1";
         this.ctrl_Date_Picker1.Size = new System.Drawing.Size(200, 36);
         this.ctrl_Date_Picker1.TabIndex = 0;
         this.ctrl_Date_Picker1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
         // 
         // Form1
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.ClientSize = new System.Drawing.Size(1759, 632);
         this.Controls.Add(this.ctrl_Date_Picker1);
         this.Name = "Form1";
         this.Text = "Form1";
         this.ResumeLayout(false);
         this.PerformLayout();

      }

      #endregion

      private Ctrl_Date_Picker ctrl_Date_Picker1;
   }
}

