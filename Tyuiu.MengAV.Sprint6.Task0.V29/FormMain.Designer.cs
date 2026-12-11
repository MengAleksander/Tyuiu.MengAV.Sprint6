namespace Tyuiu.MengAV.Sprint6.Task0.V29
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
            groupBoxYslovie_MAV = new GroupBox();
            pictureBoxIzoprazenie_MAV = new PictureBox();
            labelYslovie_MAV = new Label();
            groupBoxVvod_MAV = new GroupBox();
            textBoxZnac_MAV = new TextBox();
            labelX_MAV = new Label();
            groupBoxVivod_MAV = new GroupBox();
            textBoxRez_MAV = new TextBox();
            buttonRez_MAV = new Button();
            buttonHelp_MAV = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxIzoprazenie_MAV).BeginInit();
            groupBoxVvod_MAV.SuspendLayout();
            groupBoxVivod_MAV.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxYslovie_MAV
            // 
            groupBoxYslovie_MAV.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxYslovie_MAV.Location = new Point(21, 60);
            groupBoxYslovie_MAV.Name = "groupBoxYslovie_MAV";
            groupBoxYslovie_MAV.Size = new Size(493, 203);
            groupBoxYslovie_MAV.TabIndex = 0;
            groupBoxYslovie_MAV.TabStop = false;
            groupBoxYslovie_MAV.Text = "Дано выражение вычислить его значение при x = 3, результат вывести в TextBox. Округлить до трёх знаков после запятой. Графический интерфейс оформить по шаблону из лекции.";
            // 
            // pictureBoxIzoprazenie_MAV
            // 
            pictureBoxIzoprazenie_MAV.Image = (Image)resources.GetObject("pictureBoxIzoprazenie_MAV.Image");
            pictureBoxIzoprazenie_MAV.Location = new Point(520, 60);
            pictureBoxIzoprazenie_MAV.Name = "pictureBoxIzoprazenie_MAV";
            pictureBoxIzoprazenie_MAV.Size = new Size(268, 203);
            pictureBoxIzoprazenie_MAV.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxIzoprazenie_MAV.TabIndex = 1;
            pictureBoxIzoprazenie_MAV.TabStop = false;
            // 
            // labelYslovie_MAV
            // 
            labelYslovie_MAV.AutoSize = true;
            labelYslovie_MAV.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelYslovie_MAV.Location = new Point(12, 9);
            labelYslovie_MAV.Name = "labelYslovie_MAV";
            labelYslovie_MAV.Size = new Size(175, 48);
            labelYslovie_MAV.TabIndex = 2;
            labelYslovie_MAV.Text = "Условия:";
            // 
            // groupBoxVvod_MAV
            // 
            groupBoxVvod_MAV.Controls.Add(textBoxZnac_MAV);
            groupBoxVvod_MAV.Controls.Add(labelX_MAV);
            groupBoxVvod_MAV.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxVvod_MAV.Location = new Point(21, 269);
            groupBoxVvod_MAV.Name = "groupBoxVvod_MAV";
            groupBoxVvod_MAV.Size = new Size(493, 100);
            groupBoxVvod_MAV.TabIndex = 1;
            groupBoxVvod_MAV.TabStop = false;
            groupBoxVvod_MAV.Text = "Ввод данных";
            // 
            // textBoxZnac_MAV
            // 
            textBoxZnac_MAV.Location = new Point(63, 46);
            textBoxZnac_MAV.Name = "textBoxZnac_MAV";
            textBoxZnac_MAV.Size = new Size(243, 34);
            textBoxZnac_MAV.TabIndex = 1;
            textBoxZnac_MAV.KeyPress += textBoxZnac_MAV_KeyPress;
            // 
            // labelX_MAV
            // 
            labelX_MAV.AutoSize = true;
            labelX_MAV.Location = new Point(14, 46);
            labelX_MAV.Name = "labelX_MAV";
            labelX_MAV.Size = new Size(43, 28);
            labelX_MAV.TabIndex = 0;
            labelX_MAV.Text = "X =";
            // 
            // groupBoxVivod_MAV
            // 
            groupBoxVivod_MAV.Controls.Add(textBoxRez_MAV);
            groupBoxVivod_MAV.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxVivod_MAV.Location = new Point(520, 269);
            groupBoxVivod_MAV.Name = "groupBoxVivod_MAV";
            groupBoxVivod_MAV.Size = new Size(268, 100);
            groupBoxVivod_MAV.TabIndex = 2;
            groupBoxVivod_MAV.TabStop = false;
            groupBoxVivod_MAV.Text = "Вывод данных";
            // 
            // textBoxRez_MAV
            // 
            textBoxRez_MAV.Location = new Point(6, 43);
            textBoxRez_MAV.Name = "textBoxRez_MAV";
            textBoxRez_MAV.ReadOnly = true;
            textBoxRez_MAV.Size = new Size(256, 34);
            textBoxRez_MAV.TabIndex = 2;
            // 
            // buttonRez_MAV
            // 
            buttonRez_MAV.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonRez_MAV.Location = new Point(520, 375);
            buttonRez_MAV.Name = "buttonRez_MAV";
            buttonRez_MAV.Size = new Size(268, 63);
            buttonRez_MAV.TabIndex = 3;
            buttonRez_MAV.Text = "Вычислить";
            buttonRez_MAV.UseVisualStyleBackColor = true;
            buttonRez_MAV.Click += buttonRez_MAV_Click;
            // 
            // buttonHelp_MAV
            // 
            buttonHelp_MAV.BackColor = SystemColors.Control;
            buttonHelp_MAV.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonHelp_MAV.Location = new Point(459, 375);
            buttonHelp_MAV.Name = "buttonHelp_MAV";
            buttonHelp_MAV.Size = new Size(55, 63);
            buttonHelp_MAV.TabIndex = 4;
            buttonHelp_MAV.Text = "?";
            buttonHelp_MAV.UseVisualStyleBackColor = false;
            buttonHelp_MAV.Click += this.buttonHelp_MAV_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonHelp_MAV);
            Controls.Add(buttonRez_MAV);
            Controls.Add(groupBoxVivod_MAV);
            Controls.Add(groupBoxVvod_MAV);
            Controls.Add(labelYslovie_MAV);
            Controls.Add(pictureBoxIzoprazenie_MAV);
            Controls.Add(groupBoxYslovie_MAV);
            MaximizeBox = false;
            Name = "FormMain";
            Text = "Спринт 6 | Таск 0 | Вариант 29 | Менг А. В.";
            ((System.ComponentModel.ISupportInitialize)pictureBoxIzoprazenie_MAV).EndInit();
            groupBoxVvod_MAV.ResumeLayout(false);
            groupBoxVvod_MAV.PerformLayout();
            groupBoxVivod_MAV.ResumeLayout(false);
            groupBoxVivod_MAV.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxYslovie_MAV;
        private PictureBox pictureBoxIzoprazenie_MAV;
        private Label labelYslovie_MAV;
        private GroupBox groupBoxVvod_MAV;
        private TextBox textBoxZnac_MAV;
        private Label labelX_MAV;
        private GroupBox groupBoxVivod_MAV;
        private TextBox textBoxRez_MAV;
        private Button buttonRez_MAV;
        private Button buttonHelp_MAV;
    }
}
