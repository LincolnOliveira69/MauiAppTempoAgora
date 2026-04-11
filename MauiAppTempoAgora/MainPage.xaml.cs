using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices.Sensors;
using System;

namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
               
        private async void Button_Clicked_Previsao(object sender, EventArgs e)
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

                        string mapa = $"https://embed.windy.com/embed.html?" +
                                      $"type=map&location=coordinates&metricRain=mm&metricTemp=°C" +
                                      $"&metricWind=km/h&zoom=5&overlay=wind&product=ecmwf&level=surface" +
                                      $"&lat={t.lat.ToString().Replace(",", ".")}&lon={t.lon.ToString().Replace(",", ".")}";
                        
                        wv_mapa.Source = mapa;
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

        private async void Button_Clicked_Localizacao(object sender, EventArgs e)
        {
            try
            {
                GeolocationRequest request = new GeolocationRequest(
                    GeolocationAccuracy.Medium,
                    TimeSpan.FromSeconds(10)
                    );

                Location? local = await Geolocation.Default.GetLocationAsync(request);

                if (local != null)
                {
                    string local_disp = $"Latitude: {local.Latitude} \n" +
                                        $"Longitude: {local.Longitude}";
                   
                    lbl_coords.Text = local_disp;

                    // Pega o nome da cidade que está nas coordenadas.
                    GetCidade(local.Latitude, local.Longitude);

                } else               
                {
                    lbl_coords.Text = "Nenhuma localização";
                }
            } 
            catch (FeatureNotSupportedException fnsEx)
            {
                await DisplayAlert("Erro: Dispositivo não suporta", fnsEx.Message, "OK");
            }
            catch (FeatureNotEnabledException fneEx)
            {
                await DisplayAlert("Erro: Localização Desabilitada", fneEx.Message, "OK");
            }
            catch (PermissionException pEx)
            {
                await DisplayAlert("Erro: Permissão de Localização", pEx.Message, "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", ex.Message, "OK");
            }

        }

        private async void GetCidade(double lat, double lon)
        {
            try
            {
                IEnumerable<Placemark> places = await Geocoding.Default.GetPlacemarksAsync(lat, lon);

                Placemark? place = places.FirstOrDefault();

                if (place != null)
                {
                    txt_cidade.Text = place.Locality;
                }
            } catch(Exception ex)
            {
                await DisplayAlert("Erro: Obtenção do nome da Cidadew", ex.Message, "OK");
            }
        }
    }

}
