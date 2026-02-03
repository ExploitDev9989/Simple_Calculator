namespace CalculatorApp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            txtNum1 = new TextBox();
            txtNum2 = new TextBox();
            btnAdd = new Button();
            btnSub = new Button();
            btnMul = new Button();
            btnDiv = new Button();
            txtResult = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // txtNum1
            // 
            txtNum1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold);
            txtNum1.Location = new Point(12, 79);
            txtNum1.Name = "txtNum1";
            txtNum1.Size = new Size(85, 27);
            txtNum1.TabIndex = 0;
            txtNum1.TextChanged += txtNum1_TextChanged;
            // 
            // txtNum2
            // 
            txtNum2.Font = new Font("Yu Gothic", 9F, FontStyle.Bold);
            txtNum2.Location = new Point(171, 79);
            txtNum2.Name = "txtNum2";
            txtNum2.Size = new Size(91, 27);
            txtNum2.TabIndex = 1;
            txtNum2.TextChanged += txtNum2_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Yu Gothic", 9F, FontStyle.Bold);
            btnAdd.Location = new Point(12, 135);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 63);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSub
            // 
            btnSub.BackColor = Color.Transparent;
            btnSub.Font = new Font("Yu Gothic", 9F, FontStyle.Bold);
            btnSub.Location = new Point(187, 135);
            btnSub.Name = "btnSub";
            btnSub.Size = new Size(75, 63);
            btnSub.TabIndex = 3;
            btnSub.Text = "Subtract";
            btnSub.UseVisualStyleBackColor = false;
            btnSub.Click += btnSub_Click;
            // 
            // btnMul
            // 
            btnMul.Font = new Font("Yu Gothic", 9F, FontStyle.Bold);
            btnMul.Location = new Point(12, 204);
            btnMul.Name = "btnMul";
            btnMul.Size = new Size(75, 63);
            btnMul.TabIndex = 4;
            btnMul.Text = "Multiply";
            btnMul.UseVisualStyleBackColor = true;
            btnMul.Click += btnMul_Click;
            // 
            // btnDiv
            // 
            btnDiv.BackColor = Color.Transparent;
            btnDiv.Font = new Font("Yu Gothic", 9F, FontStyle.Bold);
            btnDiv.Location = new Point(187, 204);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(75, 63);
            btnDiv.TabIndex = 5;
            btnDiv.Text = "Divide";
            btnDiv.UseVisualStyleBackColor = false;
            btnDiv.Click += btnDiv_Click;
            // 
            // txtResult
            // 
            txtResult.Font = new Font("Yu Gothic", 9F, FontStyle.Bold);
            txtResult.Location = new Point(12, 30);
            txtResult.Name = "txtResult";
            txtResult.ReadOnly = true;
            txtResult.Size = new Size(234, 27);
            txtResult.TabIndex = 6;
            txtResult.TextChanged += txtResult_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold);
            label1.Location = new Point(12, 61);
            label1.Name = "label1";
            label1.Size = new Size(89, 16);
            label1.TabIndex = 7;
            label1.Text = "Input Number ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Yu Gothic", 9F, FontStyle.Bold);
            label2.Location = new Point(171, 61);
            label2.Name = "label2";
            label2.Size = new Size(96, 16);
            label2.TabIndex = 8;
            label2.Text = "Input Number 2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Yu Gothic", 9F, FontStyle.Bold);
            label3.Location = new Point(108, 9);
            label3.Name = "label3";
            label3.Size = new Size(43, 16);
            label3.TabIndex = 9;
            label3.Text = "Result";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(267, 279);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtResult);
            Controls.Add(btnDiv);
            Controls.Add(btnMul);
            Controls.Add(btnSub);
            Controls.Add(btnAdd);
            Controls.Add(txtNum2);
            Controls.Add(txtNum1);
            Name = "Form1";
            Text = "Simple Calculator";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNum1;
        private TextBox txtNum2;
        private Button btnAdd;
        private Button btnSub;
        private Button btnMul;
        private Button btnDiv;
        private TextBox txtResult;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
