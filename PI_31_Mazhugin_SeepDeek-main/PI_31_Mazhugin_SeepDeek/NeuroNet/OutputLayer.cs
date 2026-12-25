using System.Runtime.Remoting;
using System;

namespace PI_31_Mazhugin_SeepDeek.NeuroNet
{
    internal class OutputLayer : Layer
    {
        public OutputLayer(int non, int nopn, NeuronType nt, string type) : base(non, nopn, nt, type) {}

        //прямой проход
        public override void Recognize(Network net, Layer nextLayer)
        {
            // Softmax: вычитаем максимальный логит для устойчивого вычисления.
            double max = neurons[0].Output;
            for (int i = 1; i < neurons.Length; i++)
                max = Math.Max(max, neurons[i].Output);

            double e_sum = 0;
            for (int i = 0; i < neurons.Length; i++)
            {
                net.Fact[i] = Math.Exp(neurons[i].Output - max);
                e_sum += net.Fact[i];
            }
            for (int i = 0; i < neurons.Length; i++)
                net.Fact[i] /= e_sum;
        }

        //обратный проход (Softmax и перекрестная энтропия)
        public override double[] BackwardPass(double[] errors)
        {
            double[] gr_sum = new double[numofprevneurons];
            //вычисление градиентной суммы
            for (int j = 0; j < numofprevneurons; j++)
            {
                double sum = 0;
                for(int k = 0; k < numofneurons; k++)
                    sum += neurons[k].Weights[j + 1] * errors[k];
                gr_sum[j] = sum;
            }
            //коррекция синап. весов
            for(int i = 0; i < numofneurons; i++)
            {
                for(int n = 0; n < numofprevneurons + 1; n++)
                {
                    double deltaw;
                    if (n == 0) //если порог
                        deltaw = momentum * lastdeltaweights[i, 0] + learningrate * errors[i];
                    else
                        deltaw = momentum * lastdeltaweights[i, n] + learningrate * neurons[i].Inputs[n-1] * errors[i];
                    lastdeltaweights[i,n] = deltaw;
                    neurons[i].Weights[n] += deltaw; //коррекция весов
                }
            }
            return gr_sum;
        }
    }
}
