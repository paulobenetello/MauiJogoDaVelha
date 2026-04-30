namespace MauiJogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        string vez = "X";
        int clicks = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.IsEnabled = false;
            
            clicks++;

            if(vez == "X")
            {
                btn.Text = "X";
                vez = "O";
            }
            else
            {
                btn.Text = "O";
                vez = "X";
            }

            if (btn10.Text != null && btn10.Text == btn11.Text && btn11.Text == btn12.Text) /*Verificando 1 linha*/
            {
                DisplayAlert("Parabens!", btn10.Text+" Ganhou", "OK");
                Zerar();
            }
            else if (btn20.Text != null && btn20.Text == btn21.Text && btn21.Text == btn22.Text)
            {
                DisplayAlert("Parabens!", btn10.Text + " Ganhou", "OK");
                Zerar();
            }
            else if (btn30.Text != null && btn30.Text == btn31.Text && btn31.Text == btn32.Text)
            {
                DisplayAlert("Parabens!", btn10.Text + " Ganhou", "OK");
                Zerar();
            }
            else if (btn10.Text != null && btn10.Text == btn20.Text && btn20.Text == btn30.Text)
            {
                DisplayAlert("Parabens!", btn10.Text + " Ganhou", "OK");
                Zerar();
            }
            else if (btn11.Text != null && btn11.Text == btn21.Text && btn21.Text == btn31.Text)
            {
                DisplayAlert("Parabens!", btn10.Text + " Ganhou", "OK");
                Zerar();
            }
            else if (btn12.Text != null && btn12.Text == btn22.Text && btn22.Text == btn32.Text)
            {
                DisplayAlert("Parabens!", btn10.Text + " Ganhou", "OK");
                Zerar();
            }
            else if (btn32.Text != null && btn10.Text == btn21.Text && btn21.Text == btn32.Text)
            {
                DisplayAlert("Parabens!", btn10.Text + " Ganhou", "OK");
                Zerar();
            }
            else if (btn30.Text != null && btn30.Text == btn21.Text && btn21.Text == btn12.Text)
            {
                DisplayAlert("Parabens!", btn10.Text + " Ganhou", "OK");
                Zerar();
            }

            //Verificando Velha
            if (clicks == 9)
            {
                DisplayAlert("Velha!", "Infelizmente ninguem ganhou", "OK");
                Zerar();
            }

        }

        void Zerar()
        {
            btn10.Text = null;
            btn11.Text = null;
            btn12.Text = null;
            btn20.Text = null;
            btn21.Text = null;
            btn22.Text = null;
            btn30.Text = null;
            btn31.Text = null;
            btn32.Text = null;

            btn10.IsEnabled = true;
            btn11.IsEnabled = true;
            btn12.IsEnabled = true;
            btn20.IsEnabled = true;
            btn21.IsEnabled = true;
            btn22.IsEnabled = true;
            btn30.IsEnabled = true;
            btn31.IsEnabled = true;
            btn32.IsEnabled = true;

            clicks = 0;
        }
    }
}
