namespace Tyuiu.MengAV.Sprint6.Task6.V9
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            openFileDialog_MAV = new OpenFileDialog();
            buttonHelp_MAV = new Button();
            buttonRez_MAV = new Button();
            textBoxY_MAV = new TextBox();
            textBoxX_MAV = new TextBox();
            labelYslovie_MAV = new Label();
            groupBoxYslovie_MAV = new GroupBox();
            SuspendLayout();
            // 
            // openFileDialog_MAV
            // 
            openFileDialog_MAV.FileName = "openFileDialog1";
            // 
            // buttonHelp_MAV
            // 
            buttonHelp_MAV.BackColor = SystemColors.Control;
            buttonHelp_MAV.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonHelp_MAV.Location = new Point(357, 338);
            buttonHelp_MAV.Name = "buttonHelp_MAV";
            buttonHelp_MAV.Size = new Size(55, 63);
            buttonHelp_MAV.TabIndex = 9;
            buttonHelp_MAV.Text = "?";
            buttonHelp_MAV.UseVisualStyleBackColor = false;
            // 
            // buttonRez_MAV
            // 
            buttonRez_MAV.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonRez_MAV.Location = new Point(471, 338);
            buttonRez_MAV.Name = "buttonRez_MAV";
            buttonRez_MAV.Size = new Size(268, 63);
            buttonRez_MAV.TabIndex = 8;
            buttonRez_MAV.Text = "Вычислить";
            buttonRez_MAV.UseVisualStyleBackColor = true;
            buttonRez_MAV.Click += buttonRez_MAV_Click;
            // 
            // textBoxY_MAV
            // 
            textBoxY_MAV.Location = new Point(312, 185);
            textBoxY_MAV.Multiline = true;
            textBoxY_MAV.Name = "textBoxY_MAV";
            textBoxY_MAV.Size = new Size(452, 135);
            textBoxY_MAV.TabIndex = 11;
            // 
            // textBoxX_MAV
            // 
            textBoxX_MAV.Location = new Point(312, 25);
            textBoxX_MAV.Multiline = true;
            textBoxX_MAV.Name = "textBoxX_MAV";
            textBoxX_MAV.Size = new Size(452, 143);
            textBoxX_MAV.TabIndex = 10;
            // 
            // labelYslovie_MAV
            // 
            labelYslovie_MAV.AutoSize = true;
            labelYslovie_MAV.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelYslovie_MAV.Location = new Point(12, 9);
            labelYslovie_MAV.Name = "labelYslovie_MAV";
            labelYslovie_MAV.Size = new Size(175, 48);
            labelYslovie_MAV.TabIndex = 13;
            labelYslovie_MAV.Text = "Условия:";
            // 
            // groupBoxYslovie_MAV
            // 
            groupBoxYslovie_MAV.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxYslovie_MAV.Location = new Point(21, 60);
            groupBoxYslovie_MAV.Name = "groupBoxYslovie_MAV";
            groupBoxYslovie_MAV.Size = new Size(259, 388);
            groupBoxYslovie_MAV.TabIndex = 12;
            groupBoxYslovie_MAV.TabStop = false;
            groupBoxYslovie_MAV.Text = resources.GetString("groupBoxYslovie_MAV.Text");
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelYslovie_MAV);
            Controls.Add(groupBoxYslovie_MAV);
            Controls.Add(textBoxY_MAV);
            Controls.Add(textBoxX_MAV);
            Controls.Add(buttonHelp_MAV);
            Controls.Add(buttonRez_MAV);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 6 | Вариант 9 | Менг А. В.";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private OpenFileDialog openFileDialog_MAV;
        private Button buttonHelp_MAV;
        private Button buttonRez_MAV;
        private TextBox textBoxY_MAV;
        private TextBox textBoxX_MAV;
        private Label labelYslovie_MAV;
        private GroupBox groupBoxYslovie_MAV;
    }
}
