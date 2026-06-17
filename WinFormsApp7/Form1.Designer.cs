using System.Windows.Forms;

namespace WinFormsApp7
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageCalculator = new System.Windows.Forms.TabPage();
            this.buttonClear = new System.Windows.Forms.Button();
            this.buttonEquals = new System.Windows.Forms.Button();
            this.buttonDivide = new System.Windows.Forms.Button();
            this.buttonMultiply = new System.Windows.Forms.Button();
            this.buttonSubtract = new System.Windows.Forms.Button();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button0 = new System.Windows.Forms.Button();
            this.textBoxDisplay = new System.Windows.Forms.TextBox();
            this.tabPageTimer = new System.Windows.Forms.TabPage();
            this.buttonResetTimer = new System.Windows.Forms.Button();
            this.buttonStopTimer = new System.Windows.Forms.Button();
            this.buttonStartTimer = new System.Windows.Forms.Button();
            this.labelTimerDisplay = new System.Windows.Forms.Label();
            this.textBoxTimerInput = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPageCalculator.SuspendLayout();
            this.tabPageTimer.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageCalculator);
            this.tabControl1.Controls.Add(this.tabPageTimer);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(400, 400);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPageCalculator
            // 
            this.tabPageCalculator.Controls.Add(this.buttonClear);
            this.tabPageCalculator.Controls.Add(this.buttonEquals);
            this.tabPageCalculator.Controls.Add(this.buttonDivide);
            this.tabPageCalculator.Controls.Add(this.buttonMultiply);
            this.tabPageCalculator.Controls.Add(this.buttonSubtract);
            this.tabPageCalculator.Controls.Add(this.buttonAdd);
            this.tabPageCalculator.Controls.Add(this.button9);
            this.tabPageCalculator.Controls.Add(this.button8);
            this.tabPageCalculator.Controls.Add(this.button7);
            this.tabPageCalculator.Controls.Add(this.button6);
            this.tabPageCalculator.Controls.Add(this.button5);
            this.tabPageCalculator.Controls.Add(this.button4);
            this.tabPageCalculator.Controls.Add(this.button3);
            this.tabPageCalculator.Controls.Add(this.button2);
            this.tabPageCalculator.Controls.Add(this.button1);
            this.tabPageCalculator.Controls.Add(this.button0);
            this.tabPageCalculator.Controls.Add(this.textBoxDisplay);
            this.tabPageCalculator.Location = new System.Drawing.Point(4, 24);
            this.tabPageCalculator.Name = "tabPageCalculator";
            this.tabPageCalculator.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageCalculator.Size = new System.Drawing.Size(392, 372);
            this.tabPageCalculator.TabIndex = 0;
            this.tabPageCalculator.Text = "Калькулятор";
            this.tabPageCalculator.UseVisualStyleBackColor = true;
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(260, 300);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(60, 40);
            this.buttonClear.TabIndex = 16;
            this.buttonClear.Text = "C";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.ButtonClear_Click);
            // 
            // buttonEquals
            // 
            this.buttonEquals.Location = new System.Drawing.Point(260, 250);
            this.buttonEquals.Name = "buttonEquals";
            this.buttonEquals.Size = new System.Drawing.Size(60, 40);
            this.buttonEquals.TabIndex = 15;
            this.buttonEquals.Text = "=";
            this.buttonEquals.UseVisualStyleBackColor = true;
            this.buttonEquals.Click += new System.EventHandler(this.ButtonEquals_Click);
            // 
            // buttonDivide
            // 
            this.buttonDivide.Location = new System.Drawing.Point(260, 200);
            this.buttonDivide.Name = "buttonDivide";
            this.buttonDivide.Size = new System.Drawing.Size(60, 40);
            this.buttonDivide.TabIndex = 14;
            this.buttonDivide.Text = "/";
            this.buttonDivide.UseVisualStyleBackColor = true;
            this.buttonDivide.Click += new System.EventHandler(this.ButtonOperator_Click);
            // 
            // buttonMultiply
            // 
            this.buttonMultiply.Location = new System.Drawing.Point(260, 150);
            this.buttonMultiply.Name = "buttonMultiply";
            this.buttonMultiply.Size = new System.Drawing.Size(60, 40);
            this.buttonMultiply.TabIndex = 13;
            this.buttonMultiply.Text = "*";
            this.buttonMultiply.UseVisualStyleBackColor = true;
            this.buttonMultiply.Click += new System.EventHandler(this.ButtonOperator_Click);
            // 
            // buttonSubtract
            // 
            this.buttonSubtract.Location = new System.Drawing.Point(260, 100);
            this.buttonSubtract.Name = "buttonSubtract";
            this.buttonSubtract.Size = new System.Drawing.Size(60, 40);
            this.buttonSubtract.TabIndex = 12;
            this.buttonSubtract.Text = "-";
            this.buttonSubtract.UseVisualStyleBackColor = true;
            this.buttonSubtract.Click += new System.EventHandler(this.ButtonOperator_Click);
            // 
            // buttonAdd
            // 
            this.buttonAdd.Location = new System.Drawing.Point(260, 50);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(60, 40);
            this.buttonAdd.TabIndex = 11;
            this.buttonAdd.Text = "+";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.ButtonOperator_Click);
            // 
            // button9
            // 
            this.button9.Location = new System.Drawing.Point(190, 300);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(60, 40);
            this.button9.TabIndex = 10;
            this.button9.Text = "9";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.ButtonDigit_Click);
            // 
            // button8
            // 
            this.button8.Location = new System.Drawing.Point(120, 300);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(60, 40);
            this.button8.TabIndex = 9;
            this.button8.Text = "8";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.ButtonDigit_Click);
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(50, 300);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(60, 40);
            this.button7.TabIndex = 8;
            this.button7.Text = "7";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.ButtonDigit_Click);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(190, 250);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(60, 40);
            this.button6.TabIndex = 7;
            this.button6.Text = "6";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.ButtonDigit_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(120, 250);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(60, 40);
            this.button5.TabIndex = 6;
            this.button5.Text = "5";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.ButtonDigit_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(50, 250);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(60, 40);
            this.button4.TabIndex = 5;
            this.button4.Text = "4";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.ButtonDigit_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(190, 200);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(60, 40);
            this.button3.TabIndex = 4;
            this.button3.Text = "3";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.ButtonDigit_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(120, 200);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(60, 40);
            this.button2.TabIndex = 3;
            this.button2.Text = "2";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.ButtonDigit_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(50, 200);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(60, 40);
            this.button1.TabIndex = 2;
            this.button1.Text = "1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.ButtonDigit_Click);
            // 
            // button0
            // 
            this.button0.Location = new System.Drawing.Point(50, 250);
            this.button0.Name = "button0";
            this.button0.Size = new System.Drawing.Size(60, 40);
            this.button0.TabIndex = 1;
            this.button0.Text = "0";
            this.button0.UseVisualStyleBackColor = true;
            this.button0.Click += new System.EventHandler(this.ButtonDigit_Click);
            // 
            // textBoxDisplay
            // 
            this.textBoxDisplay.Location = new System.Drawing.Point(50, 20);
            this.textBoxDisplay.Name = "textBoxDisplay";
            this.textBoxDisplay.ReadOnly = true;
            this.textBoxDisplay.Size = new System.Drawing.Size(270, 23);
            this.textBoxDisplay.TabIndex = 0;
            this.textBoxDisplay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.textBoxDisplay.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxDisplay_KeyPress);
            // 
            // tabPageTimer
            // 
            this.tabPageTimer.Controls.Add(this.buttonResetTimer);
            this.tabPageTimer.Controls.Add(this.buttonStopTimer);
            this.tabPageTimer.Controls.Add(this.buttonStartTimer);
            this.tabPageTimer.Controls.Add(this.labelTimerDisplay);
            this.tabPageTimer.Controls.Add(this.textBoxTimerInput);
            this.tabPageTimer.Controls.Add(this.label1);
            this.tabPageTimer.Location = new System.Drawing.Point(4, 24);
            this.tabPageTimer.Name = "tabPageTimer";
            this.tabPageTimer.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageTimer.Size = new System.Drawing.Size(392, 372);
            this.tabPageTimer.TabIndex = 1;
            this.tabPageTimer.Text = "Таймер";
            this.tabPageTimer.UseVisualStyleBackColor = true;
            // 
            // buttonResetTimer
            // 
            this.buttonResetTimer.Enabled = false;
            this.buttonResetTimer.Location = new System.Drawing.Point(250, 200);
            this.buttonResetTimer.Name = "buttonResetTimer";
            this.buttonResetTimer.Size = new System.Drawing.Size(75, 30);
            this.buttonResetTimer.TabIndex = 5;
            this.buttonResetTimer.Text = "Сброс";
            this.buttonResetTimer.UseVisualStyleBackColor = true;
            this.buttonResetTimer.Click += new System.EventHandler(this.ButtonResetTimer_Click);
            // 
            // buttonStopTimer
            // 
            this.buttonStopTimer.Enabled = false;
            this.buttonStopTimer.Location = new System.Drawing.Point(140, 200);
            this.buttonStopTimer.Name = "buttonStopTimer";
            this.buttonStopTimer.Size = new System.Drawing.Size(75, 30);
            this.buttonStopTimer.TabIndex = 4;
            this.buttonStopTimer.Text = "Стоп";
            this.buttonStopTimer.UseVisualStyleBackColor = true;
            this.buttonStopTimer.Click += new System.EventHandler(this.ButtonStopTimer_Click);
            // 
            // buttonStartTimer
            // 
            this.buttonStartTimer.Location = new System.Drawing.Point(30, 200);
            this.buttonStartTimer.Name = "buttonStartTimer";
            this.buttonStartTimer.Size = new System.Drawing.Size(75, 30);
            this.buttonStartTimer.TabIndex = 3;
            this.buttonStartTimer.Text = "Старт";
            this.buttonStartTimer.UseVisualStyleBackColor = true;
            this.buttonStartTimer.Click += new System.EventHandler(this.ButtonStartTimer_Click);
            // 
            // labelTimerDisplay
            // 
            this.labelTimerDisplay.AutoSize = true;
            this.labelTimerDisplay.Font = new System.Drawing.Font("Consolas", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.labelTimerDisplay.Location = new System.Drawing.Point(30, 80);
            this.labelTimerDisplay.Name = "labelTimerDisplay";
            this.labelTimerDisplay.Size = new System.Drawing.Size(311, 37);
            this.labelTimerDisplay.TabIndex = 2;
            this.labelTimerDisplay.Text = "00:00:00:00";
            // 
            // textBoxTimerInput
            // 
            this.textBoxTimerInput.Location = new System.Drawing.Point(30, 40);
            this.textBoxTimerInput.Name = "textBoxTimerInput";
            this.textBoxTimerInput.Size = new System.Drawing.Size(200, 23);
            this.textBoxTimerInput.TabIndex = 1;
            this.textBoxTimerInput.Text = "00:05:00:00";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(165, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Введите время (ЧЧ:ММ:СС:ММ)";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 400);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Калькулятор и Таймер";
            this.tabControl1.ResumeLayout(false);
            this.tabPageCalculator.ResumeLayout(false);
            this.tabPageCalculator.PerformLayout();
            this.tabPageTimer.ResumeLayout(false);
            this.tabPageTimer.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageCalculator;
        private System.Windows.Forms.TabPage tabPageTimer;
        private System.Windows.Forms.TextBox textBoxDisplay;
        private System.Windows.Forms.Button button0;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button buttonSubtract;
        private System.Windows.Forms.Button buttonMultiply;
        private System.Windows.Forms.Button buttonDivide;
        private System.Windows.Forms.Button buttonEquals;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxTimerInput;
        private System.Windows.Forms.Label labelTimerDisplay;
        private System.Windows.Forms.Button buttonStartTimer;
        private System.Windows.Forms.Button buttonStopTimer;
        private System.Windows.Forms.Button buttonResetTimer;
    }
}