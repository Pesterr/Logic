using ToDoList1.Models;
using System.Collections.ObjectModel;

namespace ToDoList1;

public partial class TagsPage : ContentPage
{
    private readonly DB db = new();
    private Color selectedColor = Color.FromArgb("#3498db");

    public TagsPage()
    {
        InitializeComponent();
        LoadTagsAsync();
    }

    private async Task LoadTagsAsync()
    {
        try
        {
            var loadedTags = await db.GetTagsAsync();
            TagsCollection.ItemsSource = loadedTags;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", ex.Message, "ОК");
        }
    }

    private async void AddTag_Clicked(object sender, EventArgs e)
    {
        string name = TagNameEntry.Text?.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlert("Ошибка", "Введите название тега", "OK");
            return;
        }

        try
        {
            var allTags = await db.GetTagsAsync();
            int newId = allTags.Count > 0 ? allTags.Max(t => t.Id) + 1 : 1;

            var newTag = new Tag
            {
                Id = newId,
                Name = name,
                Color = selectedColor.ToHex()
            };

            await db.AddTagAsync(newTag);
            await LoadTagsAsync();

            TagNameEntry.Text = "";
            ColorBoxView.Color = Color.FromArgb("#3498db");
            selectedColor = Color.FromArgb("#3498db");

            await DisplayAlert("Успех", "Тег добавлен", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", ex.Message, "ОК");
        }
    }

    private async void PickColor_Clicked(object sender, EventArgs e)
    {
        var colorStr = await DisplayPromptAsync("Выбор цвета",
            "Введите цвет в формате #RRGGBB:",
            initialValue: "#3498db",
            keyboard: Keyboard.Text);

        if (!string.IsNullOrWhiteSpace(colorStr))
        {
            try
            {
                selectedColor = Color.FromArgb(colorStr);
                ColorBoxView.Color = selectedColor;
            }
            catch
            {
                await DisplayAlert("Ошибка", "Некорректный формат цвета", "OK");
            }
        }
    }

    private async void DeleteTag_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var tag = (Tag)button.CommandParameter;

        var confirm = await DisplayAlert("Удаление",
            $"Удалить тег '{tag.Name}'?", "Да", "Нет");

        if (confirm)
        {
            try
            {
                await db.DeleteTagAsync(tag.Id);
                await LoadTagsAsync();  // Здесь await работает
                await DisplayAlert("Успех", "Тег удален", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }
    }

    private async void Back_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadTagsAsync();
    }
}

public static class ColorExtensions
{
    public static string ToHex(this Color color)
    {
        var red = (int)(color.Red * 255);
        var green = (int)(color.Green * 255);
        var blue = (int)(color.Blue * 255);

        return $"#{red:X2}{green:X2}{blue:X2}";
    }
}