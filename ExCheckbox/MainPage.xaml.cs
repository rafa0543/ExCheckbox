using System;
using System.Collections.Generic;

namespace ExCheckbox;

public partial class MainPage : ContentPage
{
    
    private List<CheckBox> checkBoxes = new List<CheckBox>();

    public MainPage()
    {
        InitializeComponent();
    }

    
    private void Adicionar_Clicked(object sender, EventArgs e)
    {
       
        string tarefa = TarefaEntry.Text;

       
        if (string.IsNullOrWhiteSpace(tarefa))
        {
            return;
        }

        
        CheckBox checkBox = new CheckBox();

       
        Label labelTarefa = new Label
        {
            Text = tarefa,
            FontSize = 18,
            VerticalOptions = LayoutOptions.Center
        };

        
        HorizontalStackLayout linha = new HorizontalStackLayout
        {
            Spacing = 10
        };

        
        linha.Children.Add(checkBox);
        linha.Children.Add(labelTarefa);

        
        ListaTarefas.Children.Add(linha);

        
        checkBoxes.Add(checkBox);

       
        checkBox.CheckedChanged += (s, args) =>
        {
            if (args.Value)
            {
               
                labelTarefa.TextDecorations = TextDecorations.Strikethrough;
                labelTarefa.TextColor = Colors.Gray;
            }
            else
            {
               
                labelTarefa.TextDecorations = TextDecorations.None;
                labelTarefa.TextColor = Colors.Black;
            }

            
            AtualizarContador();
        };

        TarefaEntry.Text = "";

        
        AtualizarContador();
    }

    
    private void AtualizarContador()
    {
        int total = checkBoxes.Count;
        int concluidas = 0;

        
        foreach (CheckBox checkBox in checkBoxes)
        {
            if (checkBox.IsChecked)
            {
                concluidas++;
            }
        }

      
        ContadorLabel.Text =
            $"{concluidas} de {total} tarefas concluídas";
    }
}