namespace TemperatureConverter
{
    partial class Form1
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
            lblTitle = new Label();
            lblTemperature = new Label();
            txtTemperature = new TextBox();
            label1 = new Label();
            cmbConversion = new ComboBox();
            btnConvert = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(208, 33);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(318, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Temperature Converter";
            lblTitle.Click += label1_Click;
            // 
            // lblTemperature
            // 
            lblTemperature.AutoSize = true;
            lblTemperature.Location = new Point(77, 91);
            lblTemperature.Name = "lblTemperature";
            lblTemperature.Size = new Size(134, 20);
            lblTemperature.TabIndex = 1;
            lblTemperature.Text = "Enter Temperature:";
            // 
            // txtTemperature
            // 
            txtTemperature.Location = new Point(217, 91);
            txtTemperature.Name = "txtTemperature";
            txtTemperature.Size = new Size(125, 27);
            txtTemperature.TabIndex = 2;
            txtTemperature.TextChanged += txtTemperature_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(91, 131);
            label1.Name = "label1";
            label1.Size = new Size(120, 20);
            label1.TabIndex = 3;
            label1.Text = "Conversion Type:";
            // 
            // cmbConversion
            // 
            cmbConversion.FormattingEnabled = true;
            cmbConversion.Items.AddRange(new object[] { "Celsius to Fahrenheit", "Fahrenheit to Celsius", "Celsius to Kelvin", "Kelvin to Celsius" });
            cmbConversion.Location = new Point(218, 131);
            cmbConversion.Name = "cmbConversion";
            cmbConversion.Size = new Size(151, 28);
            cmbConversion.TabIndex = 4;
            cmbConversion.SelectedIndexChanged += cmbConversion_SelectedIndexChanged;
            // 
            // btnConvert
            // 
            btnConvert.Location = new Point(248, 179);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(94, 29);
            btnConvert.TabIndex = 5;
            btnConvert.Text = "Convert";
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += button1_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(159, 222);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(52, 20);
            lblResult.TabIndex = 6;
            lblResult.Text = "Result:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(btnConvert);
            Controls.Add(cmbConversion);
            Controls.Add(label1);
            Controls.Add(txtTemperature);
            Controls.Add(lblTemperature);
            Controls.Add(lblTitle);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblTemperature;
        private TextBox txtTemperature;
        private Label label1;
        private ComboBox cmbConversion;
        private Button btnConvert;
        private Label lblResult;
    }
}
