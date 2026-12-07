using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;
using SQLite;
using AppLocadora.Models;
using AppLocadora.Services;


namespace AppLocadora.ViewModels
{
    public class ItemViewModel : BaseNotifyViewModel
    {
        private SQLiteConnection _connection;

        public string Modelo { get; set; }
        public string Placa { get; set; }

        private ObservableCollection<Carro> _carros;
        public ObservableCollection<Carro> Carros
        {
            get { return _carros; }
            set { _carros = value; OnPropertyChanged(); }
        }

        public DateTime DataInicioLocacao { get; set; } = DateTime.Now;
        public DateTime DataFimLocacao { get; set; } = DateTime.Now.AddDays(1);

        public ItemViewModel()
        {
            var dbService = new DataBaseService();
            _connection = dbService.GetConnection();
            CarregarCarros();
        }

        public void CarregarCarros()
        {
            var lista = _connection.Table<Carro>().ToList();
            Carros = new ObservableCollection<Carro>(lista);
        }

        private ObservableCollection<string> _listaHistorico;
        public ObservableCollection<string> ListaHistorico
        {
            get { return _listaHistorico; }
            set { _listaHistorico = value; OnPropertyChanged(); }
        }

        public void CarregarHistorico()
        {
            var locacoes = _connection.Table<Locacao>().ToList();
            var historicoFormatado = new System.Collections.Generic.List<string>();

            foreach (var loc in locacoes)
            {
                if (Sessao.Instancia.UsuarioLogado.Tipo == "Cliente" && loc.UsuarioId != Sessao.Instancia.UsuarioLogado.Id)
                    continue;

                var usuario = _connection.Find<Usuario>(loc.UsuarioId);
                var carro = _connection.Find<Carro>(loc.CarroId);

                if (usuario != null && carro != null)
                {
                    string info = $"{usuario.Nome} reservou {carro.Modelo} ({carro.Placa}) - Período: {loc.DataHora}";
                }
            }

            ListaHistorico = new ObservableCollection<string>(historicoFormatado);
        }

        public Command SalvarCarroCommand
        {
            get
            {
                return new Command(() =>
                {
                    if (string.IsNullOrEmpty(Modelo) || string.IsNullOrEmpty(Placa))
                    {
                        Application.Current.MainPage.DisplayAlert("Erro", "Preencha modelo e placa.", "OK");
                        return;
                    }

                    var novoCarro = new Carro
                    {
                        Modelo = this.Modelo,
                        Placa = this.Placa,
                        Status = "Disponível"
                    };

                    _connection.Insert(novoCarro);
                    CarregarCarros();

                    Application.Current.MainPage.DisplayAlert("Sucesso", "Carro adicionado à frota!", "OK");
                });
            }
        }


        public Command<Carro> SelecionarCarroCommand
        {
            get
            {
                return new Command<Carro>(async (carroSelecionado) =>
                {
                    if (carroSelecionado == null) return;

                    bool confirma = await Application.Current.MainPage.DisplayAlert(
                        "Confirmação",
                        $"Confirmar locação de {carroSelecionado.Modelo} de {DataInicioLocacao:dd/MM} até {DataFimLocacao:dd/MM}?",
                        "Sim", "Não");

                    if (confirma)
                    {
                        var novaLocacao = new Locacao
                        {
                            UsuarioId = Sessao.Instancia.UsuarioLogado.Id,
                            CarroId = carroSelecionado.Id,
                            DataHora = $"De {DataInicioLocacao:dd/MM/yyyy} até {DataFimLocacao:dd/MM/yyyy}" // Aproveitamos o campo DataHora para salvar o período
                        };
                        _connection.Insert(novaLocacao);
                        carroSelecionado.Status = "Alugado";
                        _connection.Update(carroSelecionado);
                        CarregarCarros();

                        await Application.Current.MainPage.DisplayAlert("Sucesso", "Veículo reservado!", "OK");
                    }
                });
            }
        }
    }
}
