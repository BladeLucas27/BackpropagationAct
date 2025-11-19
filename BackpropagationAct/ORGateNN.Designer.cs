namespace BackpropagationAct
{
    partial class ORGateNN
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
            this.inputB = new System.Windows.Forms.TextBox();
            this.Output = new System.Windows.Forms.TextBox();
            this.inputA = new System.Windows.Forms.TextBox();
            this.TrainNet = new System.Windows.Forms.Button();
            this.Test = new System.Windows.Forms.Button();
            this.createNN = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // inputB
            // 
            this.inputB.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.inputB.Location = new System.Drawing.Point(53, 115);
            this.inputB.Name = "inputB";
            this.inputB.Size = new System.Drawing.Size(229, 38);
            this.inputB.TabIndex = 15;
            // 
            // Output
            // 
            this.Output.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.Output.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Output.Enabled = false;
            this.Output.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.Output.Location = new System.Drawing.Point(364, 78);
            this.Output.Name = "Output";
            this.Output.Size = new System.Drawing.Size(330, 38);
            this.Output.TabIndex = 14;
            // 
            // inputA
            // 
            this.inputA.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.inputA.Location = new System.Drawing.Point(53, 42);
            this.inputA.Name = "inputA";
            this.inputA.Size = new System.Drawing.Size(229, 38);
            this.inputA.TabIndex = 13;
            this.inputA.TextChanged += new System.EventHandler(this.inputA_TextChanged);
            // 
            // TrainNet
            // 
            this.TrainNet.Location = new System.Drawing.Point(291, 275);
            this.TrainNet.Name = "TrainNet";
            this.TrainNet.Size = new System.Drawing.Size(144, 64);
            this.TrainNet.TabIndex = 12;
            this.TrainNet.Text = "Train the Neural Net";
            this.TrainNet.UseVisualStyleBackColor = true;
            this.TrainNet.Click += new System.EventHandler(this.TrainNet_Click_1);
            // 
            // Test
            // 
            this.Test.Location = new System.Drawing.Point(503, 275);
            this.Test.Name = "Test";
            this.Test.Size = new System.Drawing.Size(144, 64);
            this.Test.TabIndex = 11;
            this.Test.Text = "Test";
            this.Test.UseVisualStyleBackColor = true;
            this.Test.Click += new System.EventHandler(this.Test_Click_1);
            // 
            // createNN
            // 
            this.createNN.Location = new System.Drawing.Point(82, 275);
            this.createNN.Name = "createNN";
            this.createNN.Size = new System.Drawing.Size(144, 64);
            this.createNN.TabIndex = 10;
            this.createNN.Text = "create BPNN";
            this.createNN.UseVisualStyleBackColor = true;
            this.createNN.Click += new System.EventHandler(this.createNN_Click_1);
            // 
            // ORGateNN
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.inputB);
            this.Controls.Add(this.Output);
            this.Controls.Add(this.inputA);
            this.Controls.Add(this.TrainNet);
            this.Controls.Add(this.Test);
            this.Controls.Add(this.createNN);
            this.Name = "ORGateNN";
            this.Size = new System.Drawing.Size(704, 370);
            this.Load += new System.EventHandler(this.ORGateNN_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox inputB;
        private System.Windows.Forms.TextBox Output;
        private System.Windows.Forms.TextBox inputA;
        private System.Windows.Forms.Button TrainNet;
        private System.Windows.Forms.Button Test;
        private System.Windows.Forms.Button createNN;
    }
}
