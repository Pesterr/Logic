using ToDoList1.Models;
using System.Collections.ObjectModel;

namespace ToDoList1;

public partial class ProjectDetailsPage : ContentPage
{
    private readonly DB db = new();
    private Project currentProject;
    private ObservableCollection<Tasks> tasks;
    private List<Tag> availableTags = new List<Tag>();

    public ProjectDetailsPage(Project project)
    {
        InitializeComponent();
        currentProject = project;
        tasks = new ObservableCollection<Tasks>();
        BindingContext = this;

        LoadProjectData();
        _ = LoadTasksAsync();
        _ = LoadTagsAsync();
    }

    public Project CurrentProject => currentProject;

    public ObservableCollection<Tasks> Tasks
    {
        get => tasks;
        set
        {
            tasks = value;
            OnPropertyChanged(nameof(Tasks));
        }
    }

    private void LoadProjectData()
    {
        if (currentProject == null) return;

        ProjectTitleLabel.Text = currentProject.Name;
        ProjectDescriptionLabel.Text = currentProject.Description ?? "Нет описания";
        Title = currentProject.Name;
    }

    private async Task LoadTasksAsync()
    {
        try
        {
            var allTasks = await db.GetTasksAsync();
            var projectTasks = allTasks.Where(t => t.ProjectId == currentProject.Id).ToList();

            Tasks.Clear();
            foreach (var task in projectTasks)
            {
                Tasks.Add(task);
            }

            TasksListView.ItemsSource = Tasks;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", ex.Message, "ОК");
        }
    }

    private async Task LoadTagsAsync()
    {
        try
        {
            availableTags = await db.GetTagsAsync();

            var tagList = new List<object>();

            tagList.Add(new { Id = 0, Name = "Без тега" });

            foreach (var tag in availableTags)
            {
                tagList.Add(tag);
            }

            EditTagPicker.ItemsSource = tagList;
            EditTagPicker.ItemDisplayBinding = new Binding("Name");

            if (currentProject.TagId.HasValue)
            {
                var selectedTag = availableTags.FirstOrDefault(t => t.Id == currentProject.TagId.Value);
                if (selectedTag != null)
                {
                    EditTagPicker.SelectedItem = selectedTag;
                }
                else
                {
                    EditTagPicker.SelectedIndex = 0;
                }
            }
            else
            {
                EditTagPicker.SelectedIndex = 0;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", ex.Message, "ОК");
        }
    }

    private void EditButton_Clicked(object sender, EventArgs e)
    {
        if (currentProject == null) return;

        EditNameEntry.Text = currentProject.Name;
        EditDescEditor.Text = currentProject.Description ?? string.Empty;

        if (currentProject.TagId.HasValue)
        {
            var selectedTag = availableTags.FirstOrDefault(t => t.Id == currentProject.TagId.Value);
            if (selectedTag != null)
            {
                EditTagPicker.SelectedItem = selectedTag;
            }
            else
            {
                EditTagPicker.SelectedIndex = 0;
            }
        }
        else
        {
            EditTagPicker.SelectedIndex = 0;
        }

        ViewModeGrid.IsVisible = false;
        EditModeGrid.IsVisible = true;
        EditButton.IsVisible = false;
    }

    private async void SaveEdit_Clicked(object sender, EventArgs e)
    {
        if (currentProject == null) return;

        var name = EditNameEntry.Text?.Trim();
        if (string.IsNullOrEmpty(name))
        {
            await DisplayAlert("Ошибка", "Название обязательно", "OK");
            return;
        }

        currentProject.Name = name;
        currentProject.Description = EditDescEditor.Text?.Trim() ?? string.Empty;

        int? selectedTagId = null;
        string? selectedTagName = null;
        string? selectedTagColor = null;

        if (EditTagPicker.SelectedItem != null)
        {
            if (EditTagPicker.SelectedItem is Tag selectedTag)
            {
                selectedTagId = selectedTag.Id;
                selectedTagName = selectedTag.Name;
                selectedTagColor = selectedTag.Color;
            }
            else
            {
                var selected = EditTagPicker.SelectedItem;
                var idProperty = selected.GetType().GetProperty("Id");
                if (idProperty != null)
                {
                    var idValue = idProperty.GetValue(selected);
                    if (idValue is int id && id > 0)
                    {
                        selectedTagId = id;
                        var tag = availableTags.FirstOrDefault(t => t.Id == id);
                        if (tag != null)
                        {
                            selectedTagName = tag.Name;
                            selectedTagColor = tag.Color;
                        }
                    }
                }
            }
        }

        currentProject.TagId = selectedTagId;
        currentProject.TagName = selectedTagName;
        currentProject.TagColor = selectedTagColor;

        try
        {
            await db.UpdateProjectAsync(currentProject);
            LoadProjectData();

            OnPropertyChanged(nameof(CurrentProject));

            SwitchToViewMode();
            await DisplayAlert("Успех", "Проект обновлён", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }

    private void CancelEdit_Clicked(object sender, EventArgs e)
    {
        SwitchToViewMode();
    }

    private void SwitchToViewMode()
    {
        ViewModeGrid.IsVisible = true;
        EditModeGrid.IsVisible = false;
        EditButton.IsVisible = true;
    }

    private async void AddTask_Clicked(object sender, EventArgs e)
    {
        if (currentProject == null) return;

        var newTask = new Tasks
        {
            Id = await db.GetNextTaskIdAsync(),
            Name = "Новая задача",
            Description = "Описание задачи",
            ProjectId = currentProject.Id,
            IsCompleted = false
        };

        await db.AddTaskAsync(newTask);
        await LoadTasksAsync();
    }

    private async void EditTask_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var task = (Tasks)button.CommandParameter;

        var newName = await DisplayPromptAsync("Название", "Введите название:", initialValue: task.Name);
        if (newName == null) return;

        var newDesc = await DisplayPromptAsync("Описание", "Введите описание:", initialValue: task.Description);
        if (newDesc == null) return;

        task.Name = newName;
        task.Description = newDesc;

        await db.UpdateTaskAsync(task);
        await LoadTasksAsync();
    }

    private async void DeleteTask_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var task = (Tasks)button.CommandParameter;

        var confirm = await DisplayAlert("Удаление", $"Удалить задачу '{task.Name}'?", "Да", "Нет");
        if (confirm)
        {
            await db.DeleteTaskAsync(task.Id);
            await LoadTasksAsync();
        }
    }

    private async void DeleteProject_Clicked(object sender, EventArgs e)
    {
        if (currentProject == null) return;

        try
        {
            var confirm = await DisplayAlert("Удаление",
                $"Удалить проект '{currentProject.Name}'?", "Да", "Нет");

            if (confirm)
            {
                await db.DeleteProjectAsync(currentProject.Id);
                await DisplayAlert("Успех", "Проект удалён", "OK");
                await Navigation.PopAsync();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }

    private async void Back_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (currentProject != null)
        {
            _ = LoadTasksAsync();
        }
    }
}