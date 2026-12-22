namespace FaustinaValciukaiteProject;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();

        DifficultyPicker.SelectedItem = GameSettings.Difficulty;
        PaddlePicker.SelectedItem = GameSettings.PaddleColour;
        BallPicker.SelectedItem = GameSettings.BallColour;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        //check that user has selected all settings
        if (DifficultyPicker.SelectedItem == null ||
            PaddlePicker.SelectedItem == null ||
            BallPicker.SelectedItem == null)
        {
            await DisplayAlertAsync("Error",
                "Please select all settings", "OK");

            return;
        }

        //get the selected values from pickers
        GameSettings.Difficulty =
            DifficultyPicker.SelectedItem.ToString()!;

        GameSettings.PaddleColour =
            PaddlePicker.SelectedItem.ToString()!;

        GameSettings.BallColour =
            BallPicker.SelectedItem.ToString()!;

        //update the settings in GameData
        FileService.Data.Difficulty = GameSettings.Difficulty;
        FileService.Data.PaddleColour = GameSettings.PaddleColour;
        FileService.Data.BallColour = GameSettings.BallColour;

        //save settings to the JSON file
        try
        {
            FileService.SaveData();

            await DisplayAlertAsync("Settings",
                "Settings saved successfully", "OK");

            //return to main menu
            await Navigation.PopAsync();
        }
        catch
        {
            //display and error message if save fails
            await DisplayAlertAsync("Error",
                "Unable to save settings", "OK");
        }
    }
    private async void OnChooseImageClicked(object sender, EventArgs e)
    {
        try
        {
            // Allow the user to choose an image
            var result = await FilePicker.Default.PickAsync(
                new PickOptions
                {
                    FileTypes = FilePickerFileType.Images
                });

            if (result != null)
            {
                // Copy the image into local storage
                string path = Path.Combine(
                    FileSystem.AppDataDirectory,
                    "background" + Path.GetExtension(result.FileName));

                using (var stream = await result.OpenReadAsync())
                {
                    using (var file = File.Create(path))
                    {
                        await stream.CopyToAsync(file);
                    }
                }

                // Save the image path
                FileService.Data.BackgroundImage = path;
                FileService.SaveData();

                await DisplayAlertAsync("Success",
                    "Background image saved", "OK");
            }
        }
        catch
        {
            await DisplayAlertAsync("Error",
                "Unable to save image", "OK");
        }
    }
}