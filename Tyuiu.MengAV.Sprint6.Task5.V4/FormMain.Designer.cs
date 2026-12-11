namespace Tyuiu.MengAV.Sprint6.Task5.V4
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend5 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
            dataGridViewMatrics_MAV = new DataGridView();
            labelYslovie_MAV = new Label();
            groupBoxYslovie_MAV = new GroupBox();
            chartFunction_MAV = new System.Windows.Forms.DataVisualization.Charting.Chart();
            buttonRez_MAV = new Button();
            buttonHelp_MAV = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrics_MAV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction_MAV).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewMatrics_MAV
            // 
            dataGridViewMatrics_MAV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatrics_MAV.Location = new Point(21, 269);
            dataGridViewMatrics_MAV.Name = "dataGridViewMatrics_MAV";
            dataGridViewMatrics_MAV.RowHeadersWidth = 62;
            dataGridViewMatrics_MAV.Size = new Size(360, 225);
            dataGridViewMatrics_MAV.TabIndex = 0;
            // 
            // labelYslovie_MAV
            // 
            labelYslovie_MAV.AutoSize = true;
            labelYslovie_MAV.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelYslovie_MAV.Location = new Point(12, 9);
            labelYslovie_MAV.Name = "labelYslovie_MAV";
            labelYslovie_MAV.Size = new Size(175, 48);
            labelYslovie_MAV.TabIndex = 4;
            labelYslovie_MAV.Text = "Условия:";
            // 
            // groupBoxYslovie_MAV
            // 
            groupBoxYslovie_MAV.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxYslovie_MAV.Location = new Point(21, 60);
            groupBoxYslovie_MAV.Name = "groupBoxYslovie_MAV";
            groupBoxYslovie_MAV.Size = new Size(641, 203);
            groupBoxYslovie_MAV.TabIndex = 3;
            groupBoxYslovie_MAV.TabStop = false;
            groupBoxYslovie_MAV.Text = resources.GetString("groupBoxYslovie_MAV.Text");
            // 
            // chartFunction_MAV
            // 
            chartArea5.Name = "ChartArea1";
            chartFunction_MAV.ChartAreas.Add(chartArea5);
            legend5.Name = "Legend1";
            chartFunction_MAV.Legends.Add(legend5);
            chartFunction_MAV.Location = new Point(668, 9);
            chartFunction_MAV.Name = "chartFunction_MAV";
            series5.ChartArea = "ChartArea1";
            series5.Legend = "Legend1";
            series5.Name = "Series1";
            chartFunction_MAV.Series.Add(series5);
            chartFunction_MAV.Size = new Size(430, 485);
            chartFunction_MAV.TabIndex = 5;
            chartFunction_MAV.Text = "chart1";
            // 
            // buttonRez_MAV
            // 
            buttonRez_MAV.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonRez_MAV.Location = new Point(394, 296);
            buttonRez_MAV.Name = "buttonRez_MAV";
            buttonRez_MAV.Size = new Size(268, 63);
            buttonRez_MAV.TabIndex = 6;
            buttonRez_MAV.Text = "Вычислить";
            buttonRez_MAV.UseVisualStyleBackColor = true;
            buttonRez_MAV.Click += this.buttonRez_MAV_Click;
            // 
            // buttonHelp_MAV
            // 
            buttonHelp_MAV.BackColor = SystemColors.Control;
            buttonHelp_MAV.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonHelp_MAV.Location = new Point(505, 365);
            buttonHelp_MAV.Name = "buttonHelp_MAV";
            buttonHelp_MAV.Size = new Size(55, 63);
            buttonHelp_MAV.TabIndex = 7;
            buttonHelp_MAV.Text = "?";
            buttonHelp_MAV.UseVisualStyleBackColor = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1109, 506);
            Controls.Add(buttonHelp_MAV);
            Controls.Add(buttonRez_MAV);
            Controls.Add(chartFunction_MAV);
            Controls.Add(labelYslovie_MAV);
            Controls.Add(groupBoxYslovie_MAV);
            Controls.Add(dataGridViewMatrics_MAV);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 5 | Вариант 4 | Менг А. В.";
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrics_MAV).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction_MAV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewMatrics_MAV;
        private Label labelYslovie_MAV;
        private GroupBox groupBoxYslovie_MAV;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_MAV;
        private Button buttonRez_MAV;
        private Button buttonHelp_MAV;
    }
}
