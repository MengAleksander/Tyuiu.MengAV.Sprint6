namespace Tyuiu.MengAV.Sprint6.Task3.V14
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
            dataGridViewMatrics_MAV = new DataGridView();
            labelYslovie_MAV = new Label();
            groupBoxYslovie_MAV = new GroupBox();
            buttonHelp_MAV = new Button();
            buttonRez_MAV = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrics_MAV).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewMatrics_MAV
            // 
            dataGridViewMatrics_MAV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatrics_MAV.Location = new Point(21, 175);
            dataGridViewMatrics_MAV.Name = "dataGridViewMatrics_MAV";
            dataGridViewMatrics_MAV.RowHeadersWidth = 62;
            dataGridViewMatrics_MAV.Size = new Size(388, 263);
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
            groupBoxYslovie_MAV.Size = new Size(388, 109);
            groupBoxYslovie_MAV.TabIndex = 3;
            groupBoxYslovie_MAV.TabStop = false;
            groupBoxYslovie_MAV.Text = "Дан массив 5 на 5 элементов. Заменить четные значения во второй строке на 0.";
            // 
            // buttonHelp_MAV
            // 
            buttonHelp_MAV.BackColor = SystemColors.Control;
            buttonHelp_MAV.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonHelp_MAV.Location = new Point(575, 129);
            buttonHelp_MAV.Name = "buttonHelp_MAV";
            buttonHelp_MAV.Size = new Size(55, 63);
            buttonHelp_MAV.TabIndex = 6;
            buttonHelp_MAV.Text = "?";
            buttonHelp_MAV.UseVisualStyleBackColor = false;
            buttonHelp_MAV.Click += this.buttonHelp_MAV_Click;
            // 
            // buttonRez_MAV
            // 
            buttonRez_MAV.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonRez_MAV.Location = new Point(472, 60);
            buttonRez_MAV.Name = "buttonRez_MAV";
            buttonRez_MAV.Size = new Size(268, 63);
            buttonRez_MAV.TabIndex = 5;
            buttonRez_MAV.Text = "Вычислить";
            buttonRez_MAV.UseVisualStyleBackColor = true;
            buttonRez_MAV.Click += buttonRez_MAV_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonHelp_MAV);
            Controls.Add(buttonRez_MAV);
            Controls.Add(labelYslovie_MAV);
            Controls.Add(groupBoxYslovie_MAV);
            Controls.Add(dataGridViewMatrics_MAV);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 3 | Вариант 14 | Менг А. В.";
            Load += FormMain_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrics_MAV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewMatrics_MAV;
        private Label labelYslovie_MAV;
        private GroupBox groupBoxYslovie_MAV;
        private Button buttonHelp_MAV;
        private Button buttonRez_MAV;
    }
}
