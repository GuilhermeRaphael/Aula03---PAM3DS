using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace AppBindingCommands.ViewModels
{
    public class UsuarioViewModel : INotifyPropertyChanged
    {
        public UsuarioViewModel()
        {
            ShowMessageCommand = new Command(ShowMessage);
            CountCommand = new Command(async () => await CountCharacters());
            CleanCommand = new Command(async () => await CleanConfirmation());
            OptionCommand = new Command(async () => await ShowOptions());
        }
        public event PropertyChangedEventHandler? PropertyChanged;

        void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            // ?. ja verifica se a opção e nula ou nao e ai realiza a ação
        }
        private string name = string.Empty;

        //clicando no tipo de variavel acima e apertando CTRL + R + E --> cria a propriedade

        //Propriedade

        // => significa return
        public string Name
        {
            get => name;
            set
            {
                name = value;
                OnPropertyChanged(nameof(Name));
                OnPropertyChanged(nameof(DisplayName));
            }
        }

        public string DisplayName => $"Nome digitado : {Name} ";

        private string displayMessage = string.Empty;
        public string DisplayMessage
        {
            get => displayMessage;
            set
            {
                if (displayMessage == value)
                    return;

                displayMessage = value;
                OnPropertyChanged(nameof(DisplayMessage));
            }
        }

        public ICommand ShowMessageCommand { get; }

        public void ShowMessage()
        {
            DateTime data = DateTime.Now;
            DisplayMessage = $"Boa Noite {Name}, hoje é {data}";
        }

        public ICommand CountCommand { get; }
        public async Task CountCharacters()
        {
            string nameLength = string.Format("Seu nome tem {0} Letras", name.Length);

            await Application.Current.MainPage.DisplayAlert("Informaçoes", nameLength, "OK");
        }

        public ICommand CleanCommand { get; }
        public async Task CleanConfirmation()
        {
            if (await Application.Current.MainPage.DisplayAlert("Confirmação", "Confirma limpeza dos dados?", "Sim", "Não"))
            {
                Name = string.Empty;
                DisplayMessage = string.Empty;
                OnPropertyChanged(Name);
                OnPropertyChanged(DisplayMessage);

                await Application.Current.MainPage.DisplayAlert("Informação", "Limpeza realizada com sucesso", "OK");
            }
        }
        public ICommand OptionCommand { get; }

        public async Task ShowOptions()
        {
            string result = await Application.Current.MainPage.DisplayActionSheet("Selecione uma opção: ", "",
                "Cancelar", "Limpar", "Contar caracteres", "Exibir Saudação");

            if (result != null)
            {
                if (result.Equals("Limpar"))
                    await CleanConfirmation();
                if (result.Equals("Contar Caracteres"))
                    await CountCharacters();
                if (result.Equals("Exibir Saudação"))
                    ShowMessage();
            }




        }
    }
}
