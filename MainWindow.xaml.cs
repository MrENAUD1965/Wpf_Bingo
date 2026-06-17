using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.Synthesis;
using System.Windows;
using System.Windows.Controls;

namespace Wpf_Bingo
{
    public partial class MainWindow : Window
    {
        private readonly Random _rnd = new();
        private readonly List<int> _drawn = new();

        // Speech synthesizers for draw and announcer
        private readonly SpeechSynthesizer _drawSynth = new();
        private readonly SpeechSynthesizer _announcerSynth = new();

        public MainWindow()
        {
            InitializeComponent();
            LoadVoices();
        }

        private void LoadVoices()
        {
            var voices = _drawSynth.GetInstalledVoices()
                                   .Where(v => v.Enabled)
                                   .Select(v => v.VoiceInfo.Name)
                                   .ToList();

            if (voices.Count == 0)
            {
                // Optionally show a message or leave ComboBoxes empty
                return;
            }

            DrawVoiceSelector.ItemsSource = voices;
            AnnouncerVoiceSelector.ItemsSource = voices;

            DrawVoiceSelector.SelectedIndex = 0;
            AnnouncerVoiceSelector.SelectedIndex = 0;

            // Ensure synthesizers use the selected voices
            try { _drawSynth.SelectVoice(voices[0]); } catch { }
            try { _announcerSynth.SelectVoice(voices[0]); } catch { }
        }

        private void DrawButton_Click(object sender, RoutedEventArgs e)
        {
            const int maxNumbers = 75;
            if (_drawn.Count >= maxNumbers)
            {
                MessageBox.Show("All numbers have been drawn.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            int n;
            do { n = _rnd.Next(1, maxNumbers + 1); } while (_drawn.Contains(n));

            _drawn.Add(n);
            DrawnNumbersListBox.Items.Add(n);
            DrawnCount.Text = _drawn.Count.ToString();
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            _drawn.Clear();
            DrawnNumbersListBox.Items.Clear();
            DrawnCount.Text = "0";
        }

        private void DrawVoiceSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DrawVoiceSelector.SelectedItem is string name)
            {
                try { _drawSynth.SelectVoice(name); } catch { }
            }
        }

        private void DrawVolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (DrawVolumeValue != null) DrawVolumeValue.Text = ((int)e.NewValue).ToString();
        }
        private void DrawRateSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (DrawRateValue != null) DrawRateValue.Text = ((int)e.NewValue).ToString();
        }

        private void AnnouncerVoiceSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AnnouncerVoiceSelector.SelectedItem is string name)
            {
                try { _announcerSynth.SelectVoice(name); } catch { }
            }
        }

        private void AnnouncerVolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (AnnouncerVolumeValue != null) AnnouncerVolumeValue.Text = ((int)e.NewValue).ToString();
        }
        private void AnnouncerRateSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (AnnouncerRateValue != null) AnnouncerRateValue.Text = ((int)e.NewValue).ToString();
        }

        protected override void OnClosed(EventArgs e)
        {
            _drawSynth.Dispose();
            _announcerSynth.Dispose();
            base.OnClosed(e);
        }
    }
}