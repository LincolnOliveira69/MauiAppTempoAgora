using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;

namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }
               
        private async void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txt_cidade.Text))
                {
                    Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);

                    if (t != null)
                    {
                        string dados_pevisao = "";

                        dados_pevisao = $"Latitude: {t.lat} \n" + //Exibe a Latitude
                            $"Longitude:  {t.lon} \n" + //Exibe a Longitude
                            $"Nascer do Sol:  {t.sunrise} \n" + //Exibe a data/hora do Nascer do Sol
                            $"Pôr do Sol:  {t.sunset} \n" + //Exibe a data/hora do Pôr do Sol
                            $"Temperatura Máxima:  {t.temp_max} \n" + //Exibe a Temperatura Mínima
                            $"Temperatura Mínima:  {t.temp_min} \n" + //Exibe a Temperatura Máxima
                            $"Descrição do Clima: {t.description} \n" + //Exibe a Descrição do Clima
                            $"Velocidade do Vento: {t.speed} \n" + //Exibe a Velocidade do Vento
                            $"Visibilidade: {t.visibility} \n"; //Exibe a Visibilidade
                     
                        lbl_res.Text = dados_pevisao;

                    }
                    else 
                    {
                        lbl_res.Text = "Sem dados de Previsão";
                    }

                }
                else
                {
                    lbl_res.Text = "Preencha a cidade.";
                }

            }catch (Exception ex) 
            {
                await DisplayAlert("Ops", ex.Message, "OK");
            }
        }
    }

}
