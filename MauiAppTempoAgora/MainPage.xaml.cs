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

                        dados_pevisao = $"Latitude: {t.lat} \n" +
                            $"Longitude:  {t.lon} \n" +
                            $"Nascer do Sol:  {t.sunrise} \n" +
                            $"Por do Sol:  {t.sunset} \n" +
                            $"Temperatura Máxima:  {t.temp_max} \n" +
                            $"Temperatura Mínima:  {t.temp_min} \n";
                     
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
