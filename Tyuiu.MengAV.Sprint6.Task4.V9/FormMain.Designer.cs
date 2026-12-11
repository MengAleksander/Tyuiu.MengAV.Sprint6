namespace Tyuiu.MengAV.Sprint6.Task4.V9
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            labelYslovie_MAV = new Label();
            textBoxRez_MAV = new TextBox();
            groupBoxVivod_MAV = new GroupBox();
            groupBoxVvod_MAV = new GroupBox();
            labelY_MAV = new Label();
            textBoxY_MAV = new TextBox();
            textBoxX_MAV = new TextBox();
            labelX_MAV = new Label();
            pictureBoxIzoprazenie_MAV = new PictureBox();
            buttonHelp_MAV = new Button();
            buttonRez_MAV = new Button();
            chartFunction_MAV = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxVivod_MAV.SuspendLayout();
            groupBoxVvod_MAV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxIzoprazenie_MAV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction_MAV).BeginInit();
            SuspendLayout();
            // 
            // labelYslovie_MAV
            // 
            labelYslovie_MAV.AutoSize = true;
            labelYslovie_MAV.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelYslovie_MAV.Location = new Point(12, 11);
            labelYslovie_MAV.Name = "labelYslovie_MAV";
            labelYslovie_MAV.Size = new Size(175, 48);
            labelYslovie_MAV.TabIndex = 21;
            labelYslovie_MAV.Text = "Условия:";
            // 
            // textBoxRez_MAV
            // 
            textBoxRez_MAV.Location = new Point(6, 33);
            textBoxRez_MAV.Multiline = true;
            textBoxRez_MAV.Name = "textBoxRez_MAV";
            textBoxRez_MAV.ReadOnly = true;
            textBoxRez_MAV.ScrollBars = ScrollBars.Vertical;
            textBoxRez_MAV.Size = new Size(180, 321);
            textBoxRez_MAV.TabIndex = 2;
            // 
            // groupBoxVivod_MAV
            // 
            groupBoxVivod_MAV.Controls.Add(textBoxRez_MAV);
            groupBoxVivod_MAV.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxVivod_MAV.Location = new Point(596, 11);
            groupBoxVivod_MAV.Name = "groupBoxVivod_MAV";
            groupBoxVivod_MAV.Size = new Size(192, 360);
            groupBoxVivod_MAV.TabIndex = 20;
            groupBoxVivod_MAV.TabStop = false;
            groupBoxVivod_MAV.Text = "Вывод данных";
            // 
            // groupBoxVvod_MAV
            // 
            groupBoxVvod_MAV.Controls.Add(labelY_MAV);
            groupBoxVvod_MAV.Controls.Add(textBoxY_MAV);
            groupBoxVvod_MAV.Controls.Add(textBoxX_MAV);
            groupBoxVvod_MAV.Controls.Add(labelX_MAV);
            groupBoxVvod_MAV.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxVvod_MAV.Location = new Point(21, 271);
            groupBoxVvod_MAV.Name = "groupBoxVvod_MAV";
            groupBoxVvod_MAV.Size = new Size(569, 100);
            groupBoxVvod_MAV.TabIndex = 18;
            groupBoxVvod_MAV.TabStop = false;
            groupBoxVvod_MAV.Text = "Ввод данных";
            // 
            // labelY_MAV
            // 
            labelY_MAV.AutoSize = true;
            labelY_MAV.Location = new Point(293, 49);
            labelY_MAV.Name = "labelY_MAV";
            labelY_MAV.Size = new Size(74, 28);
            labelY_MAV.TabIndex = 3;
            labelY_MAV.Text = "Конец:";
            // 
            // textBoxY_MAV
            // 
            textBoxY_MAV.Location = new Point(373, 46);
            textBoxY_MAV.Name = "textBoxY_MAV";
            textBoxY_MAV.Size = new Size(190, 34);
            textBoxY_MAV.TabIndex = 2;
            // 
            // textBoxX_MAV
            // 
            textBoxX_MAV.Location = new Point(97, 46);
            textBoxX_MAV.Name = "textBoxX_MAV";
            textBoxX_MAV.Size = new Size(190, 34);
            textBoxX_MAV.TabIndex = 1;
            // 
            // labelX_MAV
            // 
            labelX_MAV.AutoSize = true;
            labelX_MAV.Location = new Point(7, 49);
            labelX_MAV.Name = "labelX_MAV";
            labelX_MAV.Size = new Size(84, 28);
            labelX_MAV.TabIndex = 0;
            labelX_MAV.Text = "Начало:";
            // 
            // pictureBoxIzoprazenie_MAV
            // 
            pictureBoxIzoprazenie_MAV.Image = (Image)resources.GetObject("pictureBoxIzoprazenie_MAV.Image");
            pictureBoxIzoprazenie_MAV.Location = new Point(21, 62);
            pictureBoxIzoprazenie_MAV.Name = "pictureBoxIzoprazenie_MAV";
            pictureBoxIzoprazenie_MAV.Size = new Size(569, 203);
            pictureBoxIzoprazenie_MAV.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxIzoprazenie_MAV.TabIndex = 19;
            pictureBoxIzoprazenie_MAV.TabStop = false;
            // 
            // buttonHelp_MAV
            // 
            buttonHelp_MAV.BackColor = SystemColors.Control;
            buttonHelp_MAV.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonHelp_MAV.Location = new Point(459, 377);
            buttonHelp_MAV.Name = "buttonHelp_MAV";
            buttonHelp_MAV.Size = new Size(55, 63);
            buttonHelp_MAV.TabIndex = 23;
            buttonHelp_MAV.Text = "?";
            buttonHelp_MAV.UseVisualStyleBackColor = false;
            buttonHelp_MAV.Click += buttonHelp_MAV_Click;
            // 
            // buttonRez_MAV
            // 
            buttonRez_MAV.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonRez_MAV.Location = new Point(520, 377);
            buttonRez_MAV.Name = "buttonRez_MAV";
            buttonRez_MAV.Size = new Size(268, 63);
            buttonRez_MAV.TabIndex = 22;
            buttonRez_MAV.Text = "Вычислить";
            buttonRez_MAV.UseVisualStyleBackColor = true;
            buttonRez_MAV.Click += buttonRez_MAV_Click;
            // 
            // chartFunction_MAV
            // 
            chartArea1.Name = "ChartArea1";
            chartFunction_MAV.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartFunction_MAV.Legends.Add(legend1);
            chartFunction_MAV.Location = new Point(794, 21);
            chartFunction_MAV.Name = "chartFunction_MAV";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunction_MAV.Series.Add(series1);
            chartFunction_MAV.Size = new Size(355, 417);
            chartFunction_MAV.TabIndex = 24;
            chartFunction_MAV.Text = "chart1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1161, 450);
            Controls.Add(chartFunction_MAV);
            Controls.Add(labelYslovie_MAV);
            Controls.Add(groupBoxVivod_MAV);
            Controls.Add(groupBoxVvod_MAV);
            Controls.Add(pictureBoxIzoprazenie_MAV);
            Controls.Add(buttonHelp_MAV);
            Controls.Add(buttonRez_MAV);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 4 | Вариант 9 | Менг А. В.";
            groupBoxVivod_MAV.ResumeLayout(false);
            groupBoxVivod_MAV.PerformLayout();
            groupBoxVvod_MAV.ResumeLayout(false);
            groupBoxVvod_MAV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxIzoprazenie_MAV).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction_MAV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelYslovie_MAV;
        private TextBox textBoxRez_MAV;
        private GroupBox groupBoxVivod_MAV;
        private GroupBox groupBoxVvod_MAV;
        private Label labelY_MAV;
        private TextBox textBoxY_MAV;
        private TextBox textBoxX_MAV;
        private Label labelX_MAV;
        private PictureBox pictureBoxIzoprazenie_MAV;
        private Button buttonHelp_MAV;
        private Button buttonRez_MAV;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_MAV;
    }
}
