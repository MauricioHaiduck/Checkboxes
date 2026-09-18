using Microsoft.Maui.Controls;

namespace Checkboxes
{
    public partial class MainPage : ContentPage
    {
        // Guarda a referência de todos os checkboxes criados,
        // para facilitar a contagem de tarefas concluídas depois.
        private List<CheckBox> listaCheckBoxes = new List<CheckBox>();

        public MainPage()
        {
            InitializeComponent();
            AtualizarContador();
        }

        private void btnAdicionar_Clicked(object sender, EventArgs e)
        {
            string texto = entryTarefa.Text;

            if (string.IsNullOrWhiteSpace(texto))
                return;

            // Cria dinamicamente o CheckBox e a Label da tarefa
            CheckBox chk = new CheckBox();
            Label lbl = new Label
            {
                Text = texto,
                VerticalOptions = LayoutOptions.Center
            };

            // Como as tarefas são criadas em tempo de execução (não dá para
            // ter chk1, chk2, chk3 fixos como no exercício anterior),
            // guardamos a Label correspondente dentro do próprio CheckBox
            // usando o BindingContext (o MAUI não tem propriedade Tag).
            // Assim o mesmo método de evento (Checkbox_CheckedChanged)
            // serve para todos os checkboxes.
            chk.BindingContext = lbl;
            chk.CheckedChanged += Checkbox_CheckedChanged;

            HorizontalStackLayout linha = new HorizontalStackLayout
            {
                Spacing = 10,
                Children = { chk, lbl }
            };

            stackTarefas.Children.Add(linha);
            listaCheckBoxes.Add(chk);

            entryTarefa.Text = string.Empty;

            AtualizarContador();
        }

        private void Checkbox_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            CheckBox chk = (CheckBox)sender;
            Label lbl = (Label)chk.BindingContext;

            if (chk.IsChecked)
            {
                lbl.TextDecorations = TextDecorations.Strikethrough;
                lbl.TextColor = Colors.Gray;
            }
            else
            {
                lbl.TextDecorations = TextDecorations.None;
                lbl.TextColor = null; // volta à cor padrão do tema
            }

            AtualizarContador();
        }

        private void AtualizarContador()
        {
            int total = listaCheckBoxes.Count;
            int concluidas = 0;

            foreach (CheckBox item in listaCheckBoxes)
            {
                if (item.IsChecked)
                    concluidas++;
            }

            lblContador.Text = $"{concluidas} de {total} tarefas concluídas";
        }
    }
}