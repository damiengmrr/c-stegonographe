using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using SteganoVault.Services;

namespace SteganoVault.Views;

public partial class MainWindow : Window
{
    private string? _encodeImagePath;
    private string? _decodeImagePath;
    private bool _syncingTheme;

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void PickEncodeImage_OnClick(object? sender, RoutedEventArgs e)
    {
        string? path = await PickImageAsync("Choisir l'image à encoder");
        if (path is null) return;

        _encodeImagePath = path;
        EncodeImagePathText.Text = path;
        EncodePreviewImage.Source = LoadBitmap(path);
        int capacity = SteganographyService.GetCapacityCharacters(path);
        EncodeStatusText.Text = $"Image chargée. Capacité approximative : {capacity:N0} caractères UTF-8.";
    }

    private async void PickDecodeImage_OnClick(object? sender, RoutedEventArgs e)
    {
        string? path = await PickImageAsync("Choisir l'image à décoder");
        if (path is null) return;

        _decodeImagePath = path;
        DecodeImagePathText.Text = path;
        DecodePreviewImage.Source = LoadBitmap(path);
        DecodeStatusText.Text = "Image chargée. Tu peux lancer le décodage.";
    }

    private async void Encode_OnClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(_encodeImagePath))
            {
                EncodeStatusText.Text = "Sélectionne une image avant d’encoder.";
                return;
            }

            string message = MessageTextBox.Text ?? string.Empty;
            if (string.IsNullOrWhiteSpace(message))
            {
                EncodeStatusText.Text = "Écris un message avant d’encoder.";
                return;
            }

            IStorageFile? outputFile = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Exporter l'image encodée",
                SuggestedFileName = "image-encodee.png",
                DefaultExtension = "png",
                FileTypeChoices = new[]
                {
                    new FilePickerFileType("Image PNG") { Patterns = new[] { "*.png" } }
                }
            });

            if (outputFile?.TryGetLocalPath() is not string outputPath)
            {
                EncodeStatusText.Text = "Export annulé.";
                return;
            }

            SteganographyService.EncodeMessage(_encodeImagePath, outputPath, message);
            EncodeStatusText.Text = $"Message encodé avec succès. Fichier exporté : {outputPath}";
        }
        catch (Exception ex)
        {
            EncodeStatusText.Text = $"Erreur : {ex.Message}";
        }
    }

    private void Decode_OnClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(_decodeImagePath))
            {
                DecodeStatusText.Text = "Sélectionne une image avant de décoder.";
                return;
            }

            string message = SteganographyService.DecodeMessage(_decodeImagePath);
            DecodedTextBox.Text = message;
            DecodeStatusText.Text = string.IsNullOrEmpty(message)
                ? "Décodage terminé : message vide détecté."
                : "Message décodé avec succès.";
        }
        catch (Exception ex)
        {
            DecodeStatusText.Text = $"Erreur : {ex.Message}";
        }
    }

    private async void CopyDecoded_OnClick(object? sender, RoutedEventArgs e)
    {
        if (Clipboard is not null)
        {
            await Clipboard.SetTextAsync(DecodedTextBox.Text ?? string.Empty);
            DecodeStatusText.Text = "Message copié dans le presse-papiers.";
        }
    }

    private void ResetEncode_OnClick(object? sender, RoutedEventArgs e)
    {
        _encodeImagePath = null;
        EncodeImagePathText.Text = "Aucune image sélectionnée";
        MessageTextBox.Text = string.Empty;
        EncodePreviewImage.Source = null;
        EncodeStatusText.Text = "Prêt.";
    }

    private void ThemeSwitch_OnIsCheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (_syncingTheme) return;
        SetTheme(ThemeSwitch.IsChecked == true);
    }

    private void SettingsThemeSwitch_OnIsCheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (_syncingTheme) return;
        SetTheme(SettingsThemeSwitch.IsChecked == true);
    }

    private void SetTheme(bool light)
    {
        _syncingTheme = true;
        ThemeSwitch.IsChecked = light;
        SettingsThemeSwitch.IsChecked = light;
        _syncingTheme = false;

        if (Application.Current is null) return;
        Application.Current.RequestedThemeVariant = light
            ? Avalonia.Styling.ThemeVariant.Light
            : Avalonia.Styling.ThemeVariant.Dark;

        SetBrush("AppBackgroundBrush", light ? "#F4F7FB" : "#0B1020");
        SetBrush("CardBrush", light ? "#FFFFFF" : "#141B2D");
        SetBrush("PreviewBrush", light ? "#EEF2FF" : "#0F172A");
        SetBrush("BorderBrush", light ? "#CBD5E1" : "#28324A");
        SetBrush("TextPrimaryBrush", light ? "#0F172A" : "#F8FAFC");
        SetBrush("TextMutedBrush", light ? "#475569" : "#94A3B8");
        SetBrush("SecondaryButtonBrush", light ? "#E2E8F0" : "#243047");
    }

    private void SetBrush(string key, string hex)
    {
        if (Application.Current is not null)
            Application.Current.Resources[key] = new SolidColorBrush(Color.Parse(hex));
    }

    private async Task<string?> PickImageAsync(string title)
    {
        IReadOnlyList<IStorageFile> files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = title,
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("Images") { Patterns = new[] { "*.png", "*.jpg", "*.jpeg", "*.bmp" } }
            }
        });

        return files.Count > 0 ? files[0].TryGetLocalPath() : null;
    }

    private static Bitmap? LoadBitmap(string path)
    {
        try { return new Bitmap(path); }
        catch { return null; }
    }
}
