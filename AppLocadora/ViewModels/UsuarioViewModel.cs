using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using AppLocadora.Models;
using AppLocadora.Services;
using Microsoft.Maui.Controls;

namespace AppLocadora.ViewModels
{
    public class UsuarioViewModel : BaseNotifyViewModel
    {
        private SQLiteConnection _connection;

        public string Nome { get; set; }
        public string Cpf { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }
        public string TipoSelecionado { get; set; }

        public UsuarioViewModel()
        {
            var dbService = new DataBaseService();
            _connection = dbService.GetConnection();
            _connection.CreateTable<Usuario>();
            _connection.CreateTable<Carro>();
            _connection.CreateTable<Locacao>();
        }

        public Command CadastrarCommand
        {
            get
            {
                return new Command(() =>
                {
                    var novoUsuario = new Usuario
                    {
                        Nome = this.Nome,
                        Cpf = this.Cpf,
                        Email = this.Email,
                        Senha = this.Senha,
                        Tipo = this.TipoSelecionado
                    };

                    _connection.Insert(novoUsuario);
                    Application.Current.MainPage.DisplayAlert("Sucesso", "Usuário cadastrado!", "OK");
                    Application.Current.MainPage.Navigation.PopAsync();
                });
            }
        }

        public Command EntrarCommand
        {
            get
            {
                return new Command(() =>
                {
                    var user = _connection.Table<Usuario>().FirstOrDefault(u => u.Email == Email && u.Senha == Senha);

                    if (user != null)
                    {
                        Sessao.Instancia.UsuarioLogado = user;

                        if (user.Tipo == "Administrador")
                            Application.Current.MainPage.Navigation.PushAsync(new Views.PgAdmin());
                        else
                            Application.Current.MainPage.Navigation.PushAsync(new Views.PgCliente());
                    }
                    else
                    {
                        Application.Current.MainPage.DisplayAlert("Erro", "E-mail ou senha inválidos.", "OK");
                    }
                });
            }
        }
    }
}
