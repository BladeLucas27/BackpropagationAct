namespace BackpropagationAct
{
    partial class ANDGateNN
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.inputD = new System.Windows.Forms.TextBox();
            this.inputC = new System.Windows.Forms.TextBox();
            this.inputB = new System.Windows.Forms.TextBox();
            this.Output = new System.Windows.Forms.TextBox();
            this.inputA = new System.Windows.Forms.TextBox();
            this.TrainNet = new System.Windows.Forms.Button();
            this.Test = new System.Windows.Forms.Button();
            this.createNN = new System.Windows.Forms.Button();
            this.epochCounter = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.hiddenCountInput = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.epochCountInput = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // inputD
            // 
            this.inputD.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.inputD.Location = new System.Drawing.Point(85, 221);
            this.inputD.Name = "inputD";
            this.inputD.Size = new System.Drawing.Size(105, 38);
            this.inputD.TabIndex = 25;
            // 
            // inputC
            // 
            this.inputC.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.inputC.Location = new System.Drawing.Point(85, 158);
            this.inputC.Name = "inputC";
            this.inputC.Size = new System.Drawing.Size(105, 38);
            this.inputC.TabIndex = 24;
            // 
            // inputB
            // 
            this.inputB.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.inputB.Location = new System.Drawing.Point(85, 94);
            this.inputB.Name = "inputB";
            this.inputB.Size = new System.Drawing.Size(105, 38);
            this.inputB.TabIndex = 23;
            // 
            // Output
            // 
            this.Output.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.Output.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Output.Enabled = false;
            this.Output.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.Output.Location = new System.Drawing.Point(426, 95);
            this.Output.Name = "Output";
            this.Output.Size = new System.Drawing.Size(270, 38);
            this.Output.TabIndex = 22;
            // 
            // inputA
            // 
            this.inputA.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.inputA.Location = new System.Drawing.Point(85, 29);
            this.inputA.Name = "inputA";
            this.inputA.Size = new System.Drawing.Size(105, 38);
            this.inputA.TabIndex = 21;
            // 
            // TrainNet
            // 
            this.TrainNet.Location = new System.Drawing.Point(294, 301);
            this.TrainNet.Name = "TrainNet";
            this.TrainNet.Size = new System.Drawing.Size(144, 64);
            this.TrainNet.TabIndex = 20;
            this.TrainNet.Text = "Train the Neural Net";
            this.TrainNet.UseVisualStyleBackColor = true;
            this.TrainNet.Click += new System.EventHandler(this.TrainNet_Click_1);
            // 
            // Test
            // 
            this.Test.Location = new System.Drawing.Point(506, 301);
            this.Test.Name = "Test";
            this.Test.Size = new System.Drawing.Size(144, 64);
            this.Test.TabIndex = 19;
            this.Test.Text = "Test";
            this.Test.UseVisualStyleBackColor = true;
            this.Test.Click += new System.EventHandler(this.Test_Click_1);
            // 
            // createNN
            // 
            this.createNN.Location = new System.Drawing.Point(85, 301);
            this.createNN.Name = "createNN";
            this.createNN.Size = new System.Drawing.Size(144, 64);
            this.createNN.TabIndex = 18;
            this.createNN.Text = "create BPNN";
            this.createNN.UseVisualStyleBackColor = true;
            this.createNN.Click += new System.EventHandler(this.createNN_Click_1);
            // 
            // epochCounter
            // 
            this.epochCounter.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.epochCounter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.epochCounter.Enabled = false;
            this.epochCounter.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.epochCounter.Location = new System.Drawing.Point(426, 222);
            this.epochCounter.Name = "epochCounter";
            this.epochCounter.Size = new System.Drawing.Size(270, 38);
            this.epochCounter.TabIndex = 26;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label1.Location = new System.Drawing.Point(492, 199);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(141, 20);
            this.label1.TabIndex = 27;
            this.label1.Text = "Epoch Test Count:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label3.Location = new System.Drawing.Point(533, 63);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 20);
            this.label3.TabIndex = 29;
            this.label3.Text = "Output";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label2.Location = new System.Drawing.Point(21, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 20);
            this.label2.TabIndex = 30;
            this.label2.Text = "Input A";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label4.Location = new System.Drawing.Point(21, 107);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 20);
            this.label4.TabIndex = 31;
            this.label4.Text = "Input B";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label5.Location = new System.Drawing.Point(21, 171);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 20);
            this.label5.TabIndex = 32;
            this.label5.Text = "Input C";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label6.Location = new System.Drawing.Point(21, 234);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(62, 20);
            this.label6.TabIndex = 33;
            this.label6.Text = "Input D";
            // 
            // hiddenCountInput
            // 
            this.hiddenCountInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.hiddenCountInput.Location = new System.Drawing.Point(256, 108);
            this.hiddenCountInput.Name = "hiddenCountInput";
            this.hiddenCountInput.Size = new System.Drawing.Size(105, 38);
            this.hiddenCountInput.TabIndex = 34;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label7.Location = new System.Drawing.Point(252, 42);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(112, 63);
            this.label7.TabIndex = 35;
            this.label7.Text = "Number of Hidden Neurons";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label8.Location = new System.Drawing.Point(252, 158);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(112, 63);
            this.label8.TabIndex = 36;
            this.label8.Text = "Number of Training Epochs";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // epochCountInput
            // 
            this.epochCountInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.epochCountInput.Location = new System.Drawing.Point(256, 224);
            this.epochCountInput.Name = "epochCountInput";
            this.epochCountInput.Size = new System.Drawing.Size(105, 38);
            this.epochCountInput.TabIndex = 37;
            // 
            // ANDGateNN
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.epochCountInput);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.hiddenCountInput);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.epochCounter);
            this.Controls.Add(this.inputD);
            this.Controls.Add(this.inputC);
            this.Controls.Add(this.inputB);
            this.Controls.Add(this.Output);
            this.Controls.Add(this.inputA);
            this.Controls.Add(this.TrainNet);
            this.Controls.Add(this.Test);
            this.Controls.Add(this.createNN);
            this.Name = "ANDGateNN";
            this.Size = new System.Drawing.Size(704, 389);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox inputD;
        private System.Windows.Forms.TextBox inputC;
        private System.Windows.Forms.TextBox inputB;
        private System.Windows.Forms.TextBox Output;
        private System.Windows.Forms.TextBox inputA;
        private System.Windows.Forms.Button TrainNet;
        private System.Windows.Forms.Button Test;
        private System.Windows.Forms.Button createNN;
        private System.Windows.Forms.TextBox epochCounter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox hiddenCountInput;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox epochCountInput;
    }
}
