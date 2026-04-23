using System;
using System.Linq;

namespace jogo_da_velha
{
    public partial class MainPage : ContentPage
    {
        string vez = "X";
        bool jogoAcabou = false;
        Random rnd = new Random();

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            if (jogoAcabou)
                return;

            Button btn = (Button)sender;

            btn.IsEnabled = false;

            if (vez == "X")
            {
                btn.Text = "X";
                vez = "O";
            }
            else
            {
                btn.Text = "O";
                vez = "X";
            }

            VerificarVencedor();

            if (!jogoAcabou && vez == "O")
            {
                JogadaIA();
                VerificarVencedor();
                vez = "X";
            }
        }

        void VerificarVencedor()
        {
            // Linhas
            if (btn10.Text == "X" && btn11.Text == "X" && btn12.Text == "X") Fim("X ganhou!");
            if (btn20.Text == "X" && btn21.Text == "X" && btn22.Text == "X") Fim("X ganhou!");
            if (btn30.Text == "X" && btn31.Text == "X" && btn32.Text == "X") Fim("X ganhou!");

            if (btn10.Text == "O" && btn11.Text == "O" && btn12.Text == "O") Fim("O ganhou!");
            if (btn20.Text == "O" && btn21.Text == "O" && btn22.Text == "O") Fim("O ganhou!");
            if (btn30.Text == "O" && btn31.Text == "O" && btn32.Text == "O") Fim("O ganhou!");

            // Colunas
            if (btn10.Text == "X" && btn20.Text == "X" && btn30.Text == "X") Fim("X ganhou!");
            if (btn11.Text == "X" && btn21.Text == "X" && btn31.Text == "X") Fim("X ganhou!");
            if (btn12.Text == "X" && btn22.Text == "X" && btn32.Text == "X") Fim("X ganhou!");

            if (btn10.Text == "O" && btn20.Text == "O" && btn30.Text == "O") Fim("O ganhou!");
            if (btn11.Text == "O" && btn21.Text == "O" && btn31.Text == "O") Fim("O ganhou!");
            if (btn12.Text == "O" && btn22.Text == "O" && btn32.Text == "O") Fim("O ganhou!");

            // Diagonais
            if (btn10.Text == "X" && btn21.Text == "X" && btn32.Text == "X") Fim("X ganhou!");
            if (btn12.Text == "X" && btn21.Text == "X" && btn30.Text == "X") Fim("X ganhou!");

            if (btn10.Text == "O" && btn21.Text == "O" && btn32.Text == "O") Fim("O ganhou!");
            if (btn12.Text == "O" && btn21.Text == "O" && btn30.Text == "O") Fim("O ganhou!");

            // Empate
            if (!jogoAcabou &&
                btn10.Text != "" && btn11.Text != "" && btn12.Text != "" &&
                btn20.Text != "" && btn21.Text != "" && btn22.Text != "" &&
                btn30.Text != "" && btn31.Text != "" && btn32.Text != "")
            {
                Fim("Deu velha!");
            }
        }

        void JogadaIA()
        {
            Button[] botoes = { btn10, btn11, btn12, btn20, btn21, btn22, btn30, btn31, btn32 };

            var livres = botoes.Where(b => b.Text == "").ToList();

            if (livres.Count > 0)
            {
                int i = rnd.Next(livres.Count);
                livres[i].Text = "O";
                livres[i].IsEnabled = false;
            }
        }

        async void Fim(string msg)
        {
            jogoAcabou = true;
            await DisplayAlert("Fim do jogo", msg, "OK");
            Zerar();
        }

        void Zerar()
        {
            Button[] botoes = { btn10, btn11, btn12, btn20, btn21, btn22, btn30, btn31, btn32 };

            foreach (var b in botoes)
            {
                b.Text = "";
                b.IsEnabled = true;
            }

            vez = "X";
            jogoAcabou = false;
        }
    }
}