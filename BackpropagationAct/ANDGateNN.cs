using Backprop;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BackpropagationAct
{
    public partial class ANDGateNN : UserControl
    {
        NeuralNet nn_and;
        int epochCtr;
        int epochNum;
        public ANDGateNN()
        {
            InitializeComponent();
            hiddenCountInput.Text = "2";
            epochCountInput.Text = "100";
        }

        private void createNN_Click_1(object sender, EventArgs e)
        {
            nn_and = new NeuralNet(4, Convert.ToInt16(hiddenCountInput.Text), 1);
            epochCtr = 0;
            epochCounter.Text = "0";
            epochNum = Convert.ToInt16(epochCountInput.Text);
        }

        private void TrainNet_Click_1(object sender, EventArgs e)
        {
            for (int i = 0; i < epochNum; i++)      //number of epochs
            {
                nn_and.setInputs(0, 0.0);       //1
                nn_and.setInputs(1, 0.0);
                nn_and.setInputs(2, 0.0);
                nn_and.setInputs(3, 0.0);
                nn_and.setDesiredOutput(0, 0.0);
                nn_and.learn();

                nn_and.setInputs(0, 0.0);       //2
                nn_and.setInputs(1, 0.0);
                nn_and.setInputs(2, 0.0);
                nn_and.setInputs(3, 1.0);
                nn_and.setDesiredOutput(0, 0.0);
                nn_and.learn();

                nn_and.setInputs(0, 0.0);       //3
                nn_and.setInputs(1, 0.0);
                nn_and.setInputs(2, 1.0);
                nn_and.setInputs(3, 0.0);
                nn_and.setDesiredOutput(0, 0.0);
                nn_and.learn();

                nn_and.setInputs(0, 0.0);       //4
                nn_and.setInputs(1, 1.0);
                nn_and.setInputs(2, 0.0);
                nn_and.setInputs(3, 0.0);
                nn_and.setDesiredOutput(0, 0.0);
                nn_and.learn();

                nn_and.setInputs(0, 1.0);       //5
                nn_and.setInputs(1, 0.0);
                nn_and.setInputs(2, 0.0);
                nn_and.setInputs(3, 0.0);
                nn_and.setDesiredOutput(0, 0.0);
                nn_and.learn();

                nn_and.setInputs(0, 1.0);       //6
                nn_and.setInputs(1, 0.0);
                nn_and.setInputs(2, 0.0);
                nn_and.setInputs(3, 1.0);
                nn_and.setDesiredOutput(0, 0.0);
                nn_and.learn();

                nn_and.setInputs(0, 1.0);       //7
                nn_and.setInputs(1, 0.0);
                nn_and.setInputs(2, 1.0);
                nn_and.setInputs(3, 0.0);
                nn_and.setDesiredOutput(0, 0.0);
                nn_and.learn();

                nn_and.setInputs(0, 1.0);       //8
                nn_and.setInputs(1, 1.0);
                nn_and.setInputs(2, 0.0);
                nn_and.setInputs(3, 0.0);
                nn_and.setDesiredOutput(0, 0.0);
                nn_and.learn();

                nn_and.setInputs(0, 0.0);       //9
                nn_and.setInputs(1, 1.0);
                nn_and.setInputs(2, 0.0);
                nn_and.setInputs(3, 1.0);
                nn_and.setDesiredOutput(0, 0.0);
                nn_and.learn();

                nn_and.setInputs(0, 0.0);       //10
                nn_and.setInputs(1, 1.0);
                nn_and.setInputs(2, 1.0);
                nn_and.setInputs(3, 0.0);
                nn_and.setDesiredOutput(0, 0.0);
                nn_and.learn();

                nn_and.setInputs(0, 0.0);       //11
                nn_and.setInputs(1, 0.0);
                nn_and.setInputs(2, 1.0);
                nn_and.setInputs(3, 1.0);
                nn_and.setDesiredOutput(0, 0.0);
                nn_and.learn();

                nn_and.setInputs(0, 1.0);       //12
                nn_and.setInputs(1, 0.0);
                nn_and.setInputs(2, 1.0);
                nn_and.setInputs(3, 1.0);
                nn_and.setDesiredOutput(0, 0.0);
                nn_and.learn();

                nn_and.setInputs(0, 1.0);       //13
                nn_and.setInputs(1, 1.0);
                nn_and.setInputs(2, 0.0);
                nn_and.setInputs(3, 1.0);
                nn_and.setDesiredOutput(0, 0.0);
                nn_and.learn();

                nn_and.setInputs(0, 1.0);       //14
                nn_and.setInputs(1, 1.0);
                nn_and.setInputs(2, 1.0);
                nn_and.setInputs(3, 0.0);
                nn_and.setDesiredOutput(0, 0.0);
                nn_and.learn();

                nn_and.setInputs(0, 0.0);       //15
                nn_and.setInputs(1, 1.0);
                nn_and.setInputs(2, 1.0);
                nn_and.setInputs(3, 1.0);
                nn_and.setDesiredOutput(0, 0.0);
                nn_and.learn();

                nn_and.setInputs(0, 1.0);       //16
                nn_and.setInputs(1, 1.0);
                nn_and.setInputs(2, 1.0);
                nn_and.setInputs(3, 1.0);
                nn_and.setDesiredOutput(0, 1.0);
                nn_and.learn();
            }
            epochCtr += epochNum;
            epochCounter.Text = "" + epochCtr;
        }

        private void Test_Click_1(object sender, EventArgs e)
        {
            nn_and.setInputs(0, Convert.ToDouble(inputA.Text));
            nn_and.setInputs(1, Convert.ToDouble(inputB.Text));
            nn_and.setInputs(2, Convert.ToDouble(inputC.Text));
            nn_and.setInputs(3, Convert.ToDouble(inputD.Text));
            nn_and.run();
            Output.Text = "" + nn_and.getOuputData(0);
        }
    }
}
