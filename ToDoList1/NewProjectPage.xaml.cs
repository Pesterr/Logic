using ToDoList1.Models;

namespace ToDoList1;

public partial class NewProjectPage : ContentPage
{
    private readonly DB db = new DB();
    private List<Tag> availableTags = new List<Tag>();

    public NewProjectPage()
    {
        InitializeComponent();
        LoadTags();
    }

    private async void LoadTags()
    {
        try
        {
            availableTags = await db.GetTagsAsync();

            // список для пикера
            var tagList = new List<object>();

            // без тега
            tagList.Add(new { Id = 0, Name = "Без тега" });

            foreach (var tag in availableTags)
            {
                tagList.Add(tag);
            }

            TagPicker.ItemsSource = tagList;
            TagPicker.ItemDisplayBinding = new Binding("Name");
            TagPicker.SelectedIndex = 0; //по умолч без тега
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось загрузить теги: {ex.Message}", "OK");
        }
    }

    private async void SaveProject_Clicked(object sender, EventArgs e)
    {
        string name = ProjectNameEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlert("Ошибка", "Введите название проекта", "OK");
            return;
        }

        try
        {
            int newId = await db.GetNextProjectIdAsync();

            int? selectedTagId = null;
            string? selectedTagName = null;
            string? selectedTagColor = null;

            if (TagPicker.SelectedItem != null)
            {
                if (TagPicker.SelectedItem is Tag selectedTag)
                {
                    selectedTagId = selectedTag.Id;
                    selectedTagName = selectedTag.Name;
                    selectedTagColor = selectedTag.Color;
                }
                else
                {
                    var selected = TagPicker.SelectedItem;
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

            var newProject = new Project
            {
                Id = newId,
                Name = name,
                Description = ProjectDescEntry.Text?.Trim() ?? string.Empty,
                TagId = selectedTagId,
                TagName = selectedTagName,
                TagColor = selectedTagColor
            };

            await db.AddProjectsAsync(newProject);
            await DisplayAlert("Успех", "Проект создан!", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }
}