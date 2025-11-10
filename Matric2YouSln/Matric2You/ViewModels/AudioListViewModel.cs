using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Matric2You.Models;
using Matric2You.Services;

namespace Matric2You.ViewModels
{
    public class AudioListViewModel : INotifyPropertyChanged
    {
        private readonly AudioService _audioService;
        private bool _isLoading;
        private string _searchText = string.Empty;
        private AudioFile? _selectedAudio;

        public AudioListViewModel(AudioService audioService)
        {
            _audioService = audioService;
            AudioFiles = new ObservableCollection<AudioFile>();

            LoadAudioFilesCommand = new Command(async () => await LoadAudioFiles());
            SearchCommand = new Command(async () => await SearchAudioFiles());
            RefreshCommand = new Command(async () => await RefreshAudioFiles());
        }

        public ObservableCollection<AudioFile> AudioFiles { get; set; }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
            }
        }

        public AudioFile? SelectedAudio
        {
            get => _selectedAudio;
            set
            {
                _selectedAudio = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoadAudioFilesCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand RefreshCommand { get; }

        public async Task LoadAudioFiles()
        {
            if (IsLoading) return;

            try
            {
                IsLoading = true;
                AudioFiles.Clear();

                var audioFiles = await _audioService.GetAllAudioFiles();

                foreach (var audio in audioFiles)
                {
                    AudioFiles.Add(audio);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading audio files: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task LoadAudioFilesByLesson(int lessonId)
        {
            if (IsLoading) return;

            try
            {
                IsLoading = true;
                AudioFiles.Clear();

                var audioFiles = await _audioService.GetAudioFilesByLesson(lessonId);

                foreach (var audio in audioFiles)
                {
                    AudioFiles.Add(audio);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading audio files: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task LoadAudioFilesByTopic(int topicId)
        {
            if (IsLoading) return;

            try
            {
                IsLoading = true;
                AudioFiles.Clear();

                var audioFiles = await _audioService.GetAudioFilesByTopic(topicId);

                foreach (var audio in audioFiles)
                {
                    AudioFiles.Add(audio);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading audio files: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task LoadAudioFilesBySubject(int subjectId)
        {
            if (IsLoading) return;

            try
            {
                IsLoading = true;
                AudioFiles.Clear();

                var audioFiles = await _audioService.GetAudioFilesBySubject(subjectId);

                foreach (var audio in audioFiles)
                {
                    AudioFiles.Add(audio);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading audio files: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task SearchAudioFiles()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                await LoadAudioFiles();
                return;
            }

            try
            {
                IsLoading = true;
                AudioFiles.Clear();

                var audioFiles = await _audioService.SearchAudioFiles(SearchText);

                foreach (var audio in audioFiles)
                {
                    AudioFiles.Add(audio);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error searching audio files: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task RefreshAudioFiles()
        {
            await LoadAudioFiles();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}