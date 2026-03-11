using ToDoList1.Models;

namespace ToDoList1;

public partial class MainPage : ContentPage
{
    private readonly DB db = new DB();

    public MainPage()
    {
        InitializeComponent();
        LoadData();
    }

    private async Task LoadData()
    {
        try
        {
            await db.LoadAllAsync();
            var projects = await db.GetProjectsAsync();
            ProjectsList.ItemsSource = projects;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось загрузить данные: {ex.Message}", "OK");
        }
    }

    private async void AddProject_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new NewProjectPage());
    }

    private async void OpenProject_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var project = (Project)button.CommandParameter;
        await Navigation.PushAsync(new ProjectDetailsPage(project));
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadData();
    }

    private async void DeleteProject_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var project = (Project)button.CommandParameter;

        var confirm = await DisplayAlert("Удаление",
            $"Удалить проект '{project.Name}'?", "Да", "Нет");

        if (confirm)
        {
            try
            {
                await db.DeleteProjectAsync(project.Id);
                await LoadData();
                await DisplayAlert("Успех", "Проект удален", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }
    }

    private async void TagsRedact_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TagsPage());
    }
}