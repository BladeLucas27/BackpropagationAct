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
    public partial class ORGateNN : UserControl
    {
        NeuralNet nn_or;
        public ORGateNN()
        {
            InitializeComponent();
        }

        private void ORGateNN_Load(object sender, EventArgs e)
        {

        }

        private void createNN_Click_1(object sender, EventArgs e)
        {
            nn_or = new NeuralNet(2, 5, 1);
        }

        private void TrainNet_Click_1(object sender, EventArgs e)
        {
            for (int i = 0; i < 100; i++)
            {
                nn_or.setInputs(0, 0.0);
                nn_or.setInputs(1, 0.0);
                nn_or.setDesiredOutput(0, 0.0);
                nn_or.learn();

                nn_or.setInputs(0, 0.0);
                nn_or.setInputs(1, 1.0);
                nn_or.setDesiredOutput(0, 1.0);
                nn_or.learn();

                nn_or.setInputs(0, 1.0);
                nn_or.setInputs(1, 0.0);
                nn_or.setDesiredOutput(0, 1.0);
                nn_or.learn();

                nn_or.setInputs(0, 1.0);
                nn_or.setInputs(1, 1.0);
                nn_or.setDesiredOutput(0, 1.0);
                nn_or.learn();
            }
        }

        private void Test_Click_1(object sender, EventArgs e)
        {
            nn_or.setInputs(0, Convert.ToDouble(inputA.Text));
            nn_or.setInputs(1, Convert.ToDouble(inputB.Text));
            nn_or.run();
            Output.Text = "" + nn_or.getOuputData(0);
        }

        private void inputA_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
