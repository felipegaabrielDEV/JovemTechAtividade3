using System.Globalization;

namespace JovemTechAtividade3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var br = new CultureInfo("pt-BR");
            listBox2.Items.Clear();

            // validação mínima
            if (!decimal.TryParse(textBox1.Text, NumberStyles.Number | NumberStyles.AllowCurrencySymbol, br, out var C) ||
                !decimal.TryParse(textBox2.Text, NumberStyles.Number, br, out var taxaP) ||
                !int.TryParse(textBox3.Text, out var n) || C <= 0 || taxaP < 0 || n <= 0)
            {
                MessageBox.Show("Preencha valor, taxa(%) e parcelas corretamente. Ex.: 1500,00 | 2,5 | 12");
                return;
            }

            decimal i = taxaP / 100m;

            // parcela (Price) com caso i==0 tratado
            decimal parcela = (i == 0)
                ? Math.Round(C / n, 2, MidpointRounding.AwayFromZero)
                : Math.Round(C * i * (decimal)Math.Pow((double)(1 + i), n) /
                             ((decimal)Math.Pow((double)(1 + i), n) - 1), 2, MidpointRounding.AwayFromZero);

            listBox2.Items.Add($"Valor: {C.ToString("C2", br)} | Taxa: {taxaP.ToString("0.####", br)}% | Parc.: {n}");
            listBox2.Items.Add($"Parcela: {parcela.ToString("C2", br)}");
            listBox2.Items.Add(new string('-', 55));
            listBox2.Items.Add("Parc |   Saldo Início   |  Juros  | Amortiz. | Parcela");

            decimal saldo = C, totalJuros = 0m;

            for (int k = 1; k <= n; k++)
            {
                decimal juros = Math.Round(saldo * i, 2, MidpointRounding.AwayFromZero);
                decimal amort = (i == 0) ? parcela : parcela - juros;
                if (k == n) amort = saldo; // acerta centavos na última

                totalJuros += juros;
                listBox2.Items.Add($"{k,4} | {saldo.ToString("C2", br),15} | {juros.ToString("C2", br),7} | {amort.ToString("C2", br),8} | {parcela.ToString("C2", br),7}");
                saldo = Math.Round(saldo - amort, 2, MidpointRounding.AwayFromZero);
            }

            decimal totalPago = (i == 0) ? C : Math.Round(parcela * n, 2, MidpointRounding.AwayFromZero);
            listBox2.Items.Add(new string('-', 55));
            listBox2.Items.Add($"Total pago: {totalPago.ToString("C2", br)}");
            listBox2.Items.Add($"Total de juros: {totalJuros.ToString("C2", br)}");
        }
    }

    
}
